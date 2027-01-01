using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;

using WeifenLuo.WinFormsUI.Docking;
using static System.Net.Mime.MediaTypeNames;

using BibleTaggingUtil.BibleVersions;
using System.Security.Cryptography.Xml;
using System.Reflection;
using System.Xml.Linq;
using System.Text.RegularExpressions;
using BibleTaggingUtil.Strongs;
using BibleTaggingUtil.Versification;

namespace BibleTaggingUtil.Editor
{
    public partial class EditorPanel : DockContent
    {
        private BibleTaggingForm container;
        private BrowserPanel browser;
        private VerseSelectionPanel verse;

        private string strongsPrefix = string.Empty;
        private TestamentEnum testament = TestamentEnum.NEW;

        private System.Timers.Timer tempTimer = null;
        private bool osis = false;

        private FixedSizeStack<string> navStackBack = new FixedSizeStack<string>(20);
        private FixedSizeStack<string> navStackForward = new FixedSizeStack<string>(20);
        public bool TargetDirty { get; set; }


        public ReferenceVersionTAGNT TAGNT
        {
            get { return dgvTOTHT.BibleNT; }
            set { dgvTOTHT.BibleNT = value; }
        }
        public ReferenceVersionTAHOT TAHOT
        {
            get { return dgvTOTHT.BibleOT; }
            set { dgvTOTHT.BibleOT = value; }
        }
        public ReferenceTopVersion TopVersion
        {
            get { return dgvTopVersion.Bible; }
            set { dgvTopVersion.Bible = value; }
        }


        public TargetVersion TargetVersion
        {
            get { return dgvTarget.Bible; }
            set { dgvTarget.Bible = value; }
        }

        public TargetOsisVersion TargetOsisVersion
        {
            get { return dgvTarget.OsisBible; }
            set { dgvTarget.OsisBible = value; }
        }

        class VerseDetails
        {
            public VerseDetails()
            {
                OldTestament = false;
            }
            public bool OldTestament { get; set; }
            public string[] VerseWords { get; set; }
            public string[] VerseTags { get; set; }
        }

        #region Constructors
        public EditorPanel()
        {
            InitializeComponent();
            this.ControlBox = false;
            this.CloseButtonVisible = false;
            this.CloseButton = false;
        }

        public EditorPanel(BibleTaggingForm container, BrowserPanel browser, VerseSelectionPanel verse)
        {
            InitializeComponent();

            this.ControlBox = false;
            this.CloseButtonVisible = false;
            this.CloseButton = false;

            picRedo.Image.RotateFlip(RotateFlipType.Rotate180FlipY);
            //picRedo.Invalidate();

            picNextVerse.Image.RotateFlip(RotateFlipType.Rotate90FlipNone);

            picPrevVerse.Image.RotateFlip(RotateFlipType.Rotate270FlipNone);

            this.container = container;
            this.browser = browser;
            this.verse = verse;

        }
        #endregion Constructors


        private void EditorPanel_Load(object sender, EventArgs e)
        {
            int tbTopVersionHeight = tbTopVersion.Height;
            int dgvTopVersionHeight = dgvTopVersion.Height;

            int tbTHHeight = tbTH.Height;
            int dgvTOTHTHeight = dgvTOTHT.Height;

            int tbTargetHeight = tbTarget.Height;
            int dgvTargetHeight = dgvTarget.Height;

            int bottomPanel = 0;
            int editorHeight = this.Size.Height;

            foreach (Control c in this.Controls)
            {
                if (c is Panel)
                {
                    bottomPanel = c.Height;
                    break;
                }
            }

            tbTH.Click += TbTH_Click;
            tbTH_Previous.Click += TbTH_Previous_Click;
            tbTH_Next.Click += TbTH_Next_Click;

            dgvTopVersion.CellContentDoubleClick += Dgv_CellContentDoubleClick;
            dgvTarget.CellContentDoubleClick += Dgv_CellContentDoubleClick;
            dgvTOTHT.CellContentDoubleClick += Dgv_CellContentDoubleClick;
            //dgvTOTHT.CellContentDoubleClick += DgvTOTHTView_CellContentDoubleClick;

            dgvTarget.VerseViewChanged += DgvTarget_VerseViewChanged;
            dgvTarget.RefernceHighlightRequest += DgvTarget_RefernceHighlightRequest;
            dgvTarget.GotoVerseRequest += DgvTarget_GotoVerseRequest;

            dgvTarget.KeyDown += DgvTarget_KeyDown;
            dgvTarget.KeyUp += DgvTarget_KeyUp;
            dgvTopVersion.KeyUp += DgvTarget_KeyUp;
            dgvTOTHT.KeyUp += DgvTarget_KeyUp;

            dgvTarget.SearchTag = cbTagToFind.Text;

            verse.VerseChanged += Verse_VerseChanged;

        }

        private void DgvTarget_GotoVerseRequest(object sender, string reference)
        {
            container.VerseSelectionPanel.GotoVerse(reference);
        }

        private void DgvTarget_VerseViewChanged(object sender, EventArgs e)
        {
            TargetDirty = true;
        }


        public string CurrentVerseRef
        {
            get { return tbCurrentReference.Text; }
        }

        public void ClearCurrentVerse()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { ClearCurrentVerse(); }));
            }
            else
            {
                tbCurrentReference.Text = string.Empty;
                dgvTarget.Rows.Clear();
                dgvTarget.ColumnCount = 0;
                dgvTopVersion.Rows.Clear();
                dgvTopVersion.ColumnCount = 0;
                if (dgvTOTHT.DataSource is DataTable)
                {
                    DataTable dt = (DataTable)dgvTOTHT.DataSource;
                    dt.Columns.Clear();
                    dt.Rows.Clear();
                }
                else
                {
                    dgvTOTHT.Rows.Clear();
                    dgvTOTHT.ColumnCount = 0;
                }
            }
        }

        public void SaveCurrentVerse()
        {
            if (!string.IsNullOrEmpty(tbCurrentReference.Text) && dgvTarget.Columns.Count > 0)
            {
                // save current target verse
                dgvTarget.SaveVerse(tbCurrentReference.Text);
            }
        }

        private bool firstEvent = true;
        private void Verse_VerseChanged(object sender, VerseChangedEventArgs e)
        {
            osis = Properties.MainSettings.Default.Osis;
            if (osis && firstEvent)
            {
                firstEvent = false;
                btnEnableEdit.Hide();

            }

            strongsPrefix = e.StrongsPrefix;
            testament = e.Testament;

            string oldReference = tbCurrentReference.Text;
            if (BackForwardClicked)
                BackForwardClicked = false;
            else
                navStackBack.Push(oldReference);
            tbCurrentReference.Text = e.VerseReference;
            dgvTarget.CurrentVerseReferece = e.VerseReference;
            string bookName = e.VerseReference.Substring(0, 3);

            string actualBookName = string.Empty;
            try
            {
                // Top Version view
                actualBookName = container.TopVersion[bookName];
                if (!string.IsNullOrEmpty(actualBookName))
                {
                    string reference = e.VerseReference.Replace(bookName, actualBookName);
                    if (container.TopVersion.Bible.ContainsKey(reference))
                        dgvTopVersion.Update(container.TopVersion.Bible[reference]);
                    else
                        dgvTopVersion.Update(null);
                }
            }
            catch (Exception ex)
            {
                var cm = System.Reflection.MethodBase.GetCurrentMethod();
                var name = cm.DeclaringType.FullName + "." + cm.Name;
                Tracing.TraceException(name, ex.Message);
            }

            Verse verseWords = null;
            Verse ancientVerse = null;
            try
            {
                ancientVerse = UpdateTOTHT(e.VerseReference);
                /*
                // TOTHT view
                if (testament == TestamentEnum.OLD) //  && container.TOTHT.Bible.ContainsKey(e.VerseReferenceAlt))
                {
                    actualBookName = container.TOTHT[bookName];
                    if (!string.IsNullOrEmpty(actualBookName))
                    {
                        string reference = e.VerseReference.Replace(bookName, actualBookName);
                        if (container.TOTHT.Bible.ContainsKey(reference))
                        {
                            verseWords = container.TOTHT.Bible[reference];
                            UpdateTOTHT(verseWords, BibleTestament.OT);
                        }
                        else
                            UpdateTOTHT(null, BibleTestament.OT);
                    }
                }
                else if (testament == TestamentEnum.NEW)// && container.TAGNT.Bible.ContainsKey(e.VerseReferenceUBS))
                {
                    actualBookName = container.TAGNT[bookName];
                    if (!string.IsNullOrEmpty(actualBookName))
                    {
                        string reference = e.VerseReference.Replace(bookName, actualBookName);
                        if (container.TAGNT.Bible.ContainsKey(reference))
                        {
                            verseWords = container.TAGNT.Bible[reference];
                            UpdateTOTHT(verseWords, BibleTestament.NT);
                        }
                        else
                            UpdateTOTHT(null, BibleTestament.NT);
                    }
                }
                else
                {
                    if (tbCurrentReference.Text.Contains("Not"))
                        tbCurrentReference.Text += ", " + tbTH.Text;
                    else
                        tbCurrentReference.Text += " Not in " + tbTarget.Text;
                }
                */
            }
            catch (Exception ex)
            {
                var cm = System.Reflection.MethodBase.GetCurrentMethod();
                var name = cm.DeclaringType.FullName + "." + cm.Name;
                Tracing.TraceException(name, ex.Message);
            }

            try
            {
                // Target view
                if (!string.IsNullOrEmpty(oldReference) && dgvTarget.Columns.Count > 0)
                {
                    if (osis)
                    {
                        // TODO handle osis save
                    }
                    else
                        dgvTarget.SaveVerse(oldReference);
                }


                actualBookName = osis ? container.OsisTarget[bookName] : container.Target[bookName];
                if (!string.IsNullOrEmpty(actualBookName))
                {
                    string reference = e.VerseReference.Replace(bookName, actualBookName);
                    //targetUpdatedVerse = Utils.GetVerseText(container.Target.Bible[targetRef], true);
                    if (tbTarget.Text.ToLower().Contains("arabic") && container.OsisTarget.Bible.ContainsKey(reference))
                        DoSepecialHandling(reference);
                    Verse v = null;
                    if (osis)
                    {
                        if (container.OsisTarget.Bible.ContainsKey(reference))
                            v = container.OsisTarget.Bible[reference];
                    }
                    else
                    {
                        if (container.Target.Bible.ContainsKey(reference))
                        {
                            v = container.Target.Bible[reference];
                        }
                    }

                    if (dgvTarget.IsCurrentTextAramaic)
                    {
                        for (int i = 0; i < v.Count; i++)
                        {
                            VerseWord vw = v[i];
                            if (vw.Strong.Count == 1 && !(vw.Strong[0].IsEmpty) && verseWords != null)
                            {
                                string st = vw.Strong[0].ToString();
                                for (int j = 0; j < verseWords.Count; j++)
                                {
                                    if (verseWords[j].Strong.ToString().Contains(st))
                                    {
                                        if (verseWords[j].Strong.Count == 2)
                                        {
                                            vw.Strong[0] = verseWords[j].Strong[1];
                                        }
                                        break;
                                    }
                                }
                            }
                        }

                    }

                    dgvTarget.Update(v);
                }
                else
                {
                    //targetVerse = e.VerseReferenceAlt + " NotFound";
                    if (tbCurrentReference.Text.Contains("Not"))
                        tbCurrentReference.Text += ", " + tbTarget.Text;
                    else
                        tbCurrentReference.Text += " Not in " + tbTarget.Text;
                }
            }
            catch (Exception ex)
            {
                var cm = System.Reflection.MethodBase.GetCurrentMethod();
                var name = cm.DeclaringType.FullName + "." + cm.Name;
                Tracing.TraceException(name, ex.Message);
            }

        }

        private Verse UpdateTOTHT(string verseReference) //Verse verseWords)//, BibleTestament testament)
        {
            string bk = string.Empty;
            string ch = string.Empty;
            string vs = string.Empty;

            string[] tParts = tbTH.Text.Split(" ");
            tbTH.Text = tParts[0];

            BibleTestament testament = Utils.GetTestament(verseReference);

            Match m = Regex.Match(verseReference, @"([1-9a-zA-Z]{1,5})\s([0-9]{1,3})\:([0-9]{1,3})");
            if (m.Success)
            {
                bk = m.Groups[1].Value.Trim();
                ch = m.Groups[2].Value.Trim();
                vs = m.Groups[3].Value.Trim();
            }
            int vsi = int.Parse(vs);

            Verse verseWords = null;
            string actualBookName = string.Empty;


            if (testament == BibleTestament.OT) actualBookName = container.TOTHT[bk];
            else actualBookName = container.TAGNT[bk];

            string current = string.Format("{0} {1}:{2}", actualBookName, ch, vsi);
            string next = string.Format("{0} {1}:{2}", actualBookName, ch, vsi + 1);
            string previous = string.Empty;
            /*if (vsi > 1)*/
            previous = string.Format("{0} {1}:{2}", actualBookName, ch, vsi - 1);

            if (testament == BibleTestament.OT)
            {
                if (container.TOTHT.Bible.ContainsKey(current))
                {
                    verseWords = container.TOTHT.Bible[current];
                }
                if (!container.TOTHT.Bible.ContainsKey(next))
                    next = string.Empty;
                if (!container.TOTHT.Bible.ContainsKey(previous))
                    previous = string.Empty;
            }
            else
            {
                if (container.TAGNT.Bible.ContainsKey(current))
                {
                    verseWords = container.TAGNT.Bible[current];
                }
                if (!container.TAGNT.Bible.ContainsKey(next))
                    next = string.Empty;
                if (!container.TAGNT.Bible.ContainsKey(previous))
                    previous = string.Empty;
            }

            tbTH.Text = tParts[0] + " " + current;
            tbTH_Next.Text = next;
            tbTH_Previous.Text = previous;

            tbTH.ForeColor = Color.White;
            tbTH_Next.ForeColor = Color.Black;
            tbTH_Previous.ForeColor = Color.Black;

            dgvTOTHT.Update(verseWords, testament);

            return verseWords;
        }

        /// <summary>
        /// Clean Arabic text
        ///     - replace ??? and 0000 tags with an empty string
        ///     - combine Psalms header words "لإِمَامِ" and "الْمُغَنِّينَ"
        ///     - join the "يَا" with the following word
        ///     
        ///     - special handling for aligner error when the first word is "«" and is assigned a strong's number
        /// </summary>
        /// <param name="verseReference"></param>
        private void DoSepecialHandling(string verseReference)
        {
            if (osis) return;

            bool changed = false;
            Verse v = container.Target.Bible[verseReference];
            //List<int> merges = new List<int>();

            if (v[0].Word == "«" && !(v[0].Strong[0].IsEmpty))
            {
                // shift all strongs to the left one position
                for (int i = v.Count - 1; i > 0; i--)
                {
                    v[i].Strong = v[i - 1].Strong;
                }
                v[0].Strong[0] = new StrongsNumber("");
                container.Target.Bible[verseReference] = v;
            }

            while (true)
            {
                for (int i = 0; i < v.Count; i++)
                {
                    VerseWord vw = v[i];
                    /*                    if (vw.Word == "*" && vw.Strong.Count == 1 && vw.Strong[0].Contains("???"))
                                        {
                                            vw.Strong[0] = "";
                                            changed = true;
                                            break;
                                        }
                                        else if (vw.Strong.Length == 1 && vw.Strong[0].Contains("0000"))
                                        {
                                            vw.Strong[0] = "";
                                            changed = true;
                                            break;
                                        }
                                        else */
                    if (i == 0 && vw.Word == "لإِمَامِ" && v[1].Word == "الْمُغَنِّينَ")
                    {
                        v.Merge(i, 2);
                        changed = true;
                        break;
                    }
                    else if (i < v.Count - 1 && vw.Word == "يَا")
                    {
                        v.Merge(i, 2);
                        changed = true;
                        break;
                    }
                    else if (i < v.Count - 1 && vw.Strong.Count == 1 && (vw.Strong[0].IsEmpty /*|| vw.Strong[0].Contains("???")*/) &&
                        (vw.Word == "مِنَ" || vw.Word == "مِنْ" || vw.Word == "إِلَى" || vw.Word == "أَمَّا"))
                    {
                        v.Merge(i, 2);
                        changed = true;
                        break;
                    }
                    //else if (i < v.Count - 1 && vw.Strong.Length == 1 && v[i+1].Strong.Length == 1 &&
                    //                            vw.Strong[0] == v[i + 1].Strong[0] && 
                    //                            vw.Word.Replace(".","") != v[i + 1].Word.Replace(".", ""))
                    //{
                    //    v.Merge(i, 2);
                    //    changed = true;
                    //    break;
                    //}

                }
                if (changed)
                {
                    container.Target.Bible[verseReference] = v;
                    TargetDirty = true;
                    changed = false;
                }
                else
                    break;
            }
        }

        private void TempTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            //            container.FindVerse(cbTagToFind.Text);
        }



        #region Reference verse events
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Dgv_CellContentDoubleClick(object sender, System.Windows.Forms.DataGridViewCellEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            string tag = string.Empty;
            var cellTag = dgv.Rows[dgv.RowCount - 1].Cells[e.ColumnIndex].Value;

            if (cellTag is string)
                tag = (String)cellTag;
            else
                tag = ((StrongsCluster)cellTag).ToStringS();

            StrongsCluster tag1 = new StrongsCluster();

            if (sender is TOHTHGridView && Control.ModifierKeys == Keys.Control)
            {
                if (dgv.SelectedCells.Count > 1)
                {
                    int rowIndex = dgv.SelectedCells[0].RowIndex;

                    bool sameRow = true;
                    foreach (DataGridViewCell cell in dgv.SelectedCells)
                    {

                        if ((cell.RowIndex != rowIndex))
                        {
                            sameRow = false;
                            break;
                        }
                    }

                    if (sameRow)
                    {
                        //bool mergeOk = true; // we only drag adjacent cells
                        int count = dgv.SelectedCells.Count;
                        int colIndex = dgv.SelectedCells[count - 1].ColumnIndex;
                        tag1 = (StrongsCluster)dgv[colIndex, rowIndex].Value;
                        for (int i = count - 2; i >= 0; i--)
                        {
                            tag1 += (StrongsCluster)dgv[dgv.SelectedCells[i].ColumnIndex, rowIndex].Value;
                            colIndex = dgv.SelectedCells[i].ColumnIndex;
                        }
                    }
                }
                else
                {
                    if (dgv.SelectedCells.Count == 1)
                    {
                        tag1 = dgv.Rows[dgv.SelectedCells[0].RowIndex].Cells[e.ColumnIndex].Value as StrongsCluster;
                    }
                    else
                    {
                        tag1 = (StrongsCluster)cellTag;
                    }
                }
                DragData data = new DragData(1, e.ColumnIndex, tag1, dgvTOTHT);
                dgvTarget.SimulateDataDrop(data);
            }
            else if (!string.IsNullOrEmpty(tag))
            {
                tag = tag.Replace("<", "").Replace(">", "").Replace(",", "").Replace(".", "").Replace(":", "");

                string[] tags = tag.Split(' ');
                if (tags.Length == 1)
                {
                    browser.NavigateToTag(/*(testament == TestamentEnum.OLD ? "H" : "G") + */tags[0]);
                }
                else
                {

                    DataGridViewCell cell = dgv[e.ColumnIndex, e.RowIndex];
                    ContextMenuStrip cms = cell.ContextMenuStrip;
                    if (cms != null)
                    {
                        cms.ItemClicked -= Cms_ItemClicked;
                        cell.ContextMenuStrip.Dispose();
                        cell.ContextMenuStrip = null;

                    }
                    cms = new ContextMenuStrip();
                    cms.ItemClicked += Cms_ItemClicked;
                    cell.ContextMenuStrip = cms;
                    for (int i = 0; i < tags.Length; i++)
                    {
                        cell.ContextMenuStrip.Items.Add(new ToolStripMenuItem(tags[i]));

                        Rectangle r = cell.DataGridView.GetCellDisplayRectangle(cell.ColumnIndex, cell.RowIndex, false);
                        Point p = new Point(r.X, r.Y + r.Height);
                        cms.Show(cell.DataGridView, p);
                    }
                }
            }

        }

        private void DgvTOTHTView_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridView dgv = (DataGridView)sender;
            string tag = string.Empty;
            var cellTag = dgv.Rows[dgv.RowCount - 1].Cells[e.ColumnIndex].Value;

            if (cellTag is string)
                tag = (String)cellTag;
            else
                tag = ((StrongsCluster)cellTag).ToStringS();

            if (Control.ModifierKeys == Keys.Alt)
            {
                DragData data = new DragData(1, e.ColumnIndex, (StrongsCluster)cellTag, dgvTOTHT);
                dgvTarget.SimulateDataDrop(data);
            }
            else if (!string.IsNullOrEmpty(tag))
            {
                tag = tag.Replace("<", "").Replace(">", "").Replace(",", "").Replace(".", "").Replace(":", "");

                string[] tags = tag.Split(' ');
                if (tags.Length == 1)
                {
                    browser.NavigateToTag((testament == TestamentEnum.OLD ? "H" : "G") + tags[0]);
                }
                else
                {

                    DataGridViewCell cell = dgv[e.ColumnIndex, e.RowIndex];
                    ContextMenuStrip cms = cell.ContextMenuStrip;
                    if (cms != null)
                    {
                        cms.ItemClicked -= Cms_ItemClicked;
                        cell.ContextMenuStrip.Dispose();
                        cell.ContextMenuStrip = null;

                    }
                    cms = new ContextMenuStrip();
                    cms.ItemClicked += Cms_ItemClicked;
                    cell.ContextMenuStrip = cms;
                    for (int i = 0; i < tags.Length; i++)
                    {
                        cell.ContextMenuStrip.Items.Add(new ToolStripMenuItem(tags[i]));

                        Rectangle r = cell.DataGridView.GetCellDisplayRectangle(cell.ColumnIndex, cell.RowIndex, false);
                        Point p = new Point(r.X, r.Y + r.Height);
                        cms.Show(cell.DataGridView, p);
                    }
                }
            }

        }

        private void Cms_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            string tag = e.ClickedItem.Text;
            if (tag[0] != 'G' && tag[0] != 'H')
                tag = (testament == TestamentEnum.OLD ? "H" : "G") + tag;
            browser.NavigateToTag(tag);
        }

        #endregion Reference verse events

        #region Higlight same tag
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="tag"></param>
        private void DgvTarget_RefernceHighlightRequest(object sender, StrongsCluster tag, StrongsCluster prevTag, StrongsCluster nextTag, bool firstHalf)
        {
            new Thread(() =>
            {
                try
                {
                    SelectReferenceTags(tag, prevTag, nextTag, firstHalf);
                }
                catch (Exception ex)
                {
                    var cm = System.Reflection.MethodBase.GetCurrentMethod();
                    var name = cm.DeclaringType.FullName + "." + cm.Name;
                    Tracing.TraceException(name, ex.Message);
                    container.HandleException(ex);
                }
            }).Start();

            new Thread(() =>
            {
                try
                {
                    SelectTargetTags(tag, prevTag, nextTag,firstHalf);
                }
                catch (Exception ex)
                {
                    var cm = System.Reflection.MethodBase.GetCurrentMethod();
                    var name = cm.DeclaringType.FullName + "." + cm.Name;
                    Tracing.TraceException(name, ex.Message);
                    container.HandleException(ex);
                }
            }).Start();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="tag"></param>
        private void SelectReferenceTags(StrongsCluster tag, StrongsCluster prevTag, StrongsCluster nextTag, bool firstHalf)
        {
            if (InvokeRequired)
            {
                Action safeWrite = delegate { SelectReferenceTags(tag, prevTag, nextTag, firstHalf); };
                Invoke(safeWrite);
            }
            else
            {
                try
                {
                    dgvTopVersion.ClearSelection();
                    dgvTOTHT.ClearSelection();

                    if (string.IsNullOrEmpty(tag.ToString()))
                    {
                        SetHighlightedCell(dgvTOTHT, null, null, null, null, firstHalf);
                        SetHighlightedCell(dgvTopVersion, null, null, null, null, firstHalf);
                        return;
                    }

                    //string[] tags = tag.ToString().Split(' ');

                    string[] tags1 = tag.ToString().Split(' ');   // dStrong + position   new string[tags.Length];
                    string[] tags2 = tag.ToStringS().Split(' ');  // sStrong new string[tags.Length];

                    string next = nextTag is not null? nextTag.ToString(): null;
                    string prev = prevTag is not null? prevTag.ToString(): null;   
                    SetHighlightedCell(dgvTOTHT, tags1, tags2, prev, next, firstHalf);
                    SetHighlightedCell(dgvTopVersion, tags1, tags2, prev, next, firstHalf);

                }
                catch (Exception ex)
                {
                    var cm = System.Reflection.MethodBase.GetCurrentMethod();
                    var name = cm.DeclaringType.FullName + "." + cm.Name;
                    Tracing.TraceException(name, ex.Message);
                }
            }
        }
        private void SelectTargetTags(StrongsCluster tag, StrongsCluster prevTag, StrongsCluster nextTag, bool firstHalf)
        {
            if (InvokeRequired)
            {
                Action safeWrite = delegate { SelectTargetTags(tag, prevTag, nextTag, firstHalf); };
                Invoke(safeWrite);
            }
            else
            {
                try
                {
                    if (dgvTarget.SelectedCells.Count == 1)
                    {
                        if (string.IsNullOrEmpty(tag.ToString()))
                        {
                            SetHighlightedCell(dgvTarget, null, null, null, null, firstHalf);
                            return;
                        }

                        //string[] tags = tag.ToString().Split(' ');
                        string[] tags1 = tag.ToString().Split(' ');   // dStrong + position   new string[tags.Length];
                        string[] tags2 = tag.ToStringS().Split(' ');  // sStrong new string[tags.Length];
                        /*                        for (int i = 0; i < tags.Length; i++)
                                                {
                                                    string t = tags[i].Replace("<", "").Replace(">", "");
                                                    // remove d strong
                                                    if (char.IsLetter(t[t.Length - 1]))
                                                        t = t.Substring(0, t.Length - 1);
                                                    tags1[i] = t;
                                                    tags2[i] = tags[i];
                                                    //while (tags2[i][1] == '0')
                                                        //tags2[i] = tags2[i].Remove(1, 1);
                                                }
                        */
                        SetHighlightedCell(dgvTarget, tags1, tags2,
                            nextTag is not null? nextTag.ToString(): null,
                            prevTag is not null? prevTag.ToString(): null,
                            firstHalf);
                    }
                }
                catch (Exception ex)
                {
                    var cm = System.Reflection.MethodBase.GetCurrentMethod();
                    var name = cm.DeclaringType.FullName + "." + cm.Name;
                    Tracing.TraceException(name, ex.Message);
                }
            }
        }

        private void SetHighlightedCell(DataGridView dgv, string[] tags1, string[] tags2, string prevTag, string nextTag, bool firstHalf)
        {
            int count = dgv.ColumnCount;
            int tagsRow = dgv.RowCount - 1;
            //List<int> cells = new List<int>();

            int selectedCellColumn = -1;
            if (dgv == dgvTarget)
            {
                selectedCellColumn = dgvTarget.SelectedCells[0].ColumnIndex;
                if (selectedCellColumn > 0)
                    CenterSelectedColumn(dgv, selectedCellColumn);
            }

            List<int> cells = new List<int>();
            // first try with dStrong + position
            if (!checkBsStrongHighlight.Checked)  // checked if we need to use only sStrong
            {
                cells = GetCellsToHighlight(dgv, tags1, prevTag, nextTag);
                if(cells.Count == 0)
                {
                    // Now try without prev and next tags
                    cells = GetCellsToHighlight(dgv, tags1, null, null);
                }
            }
            if (cells.Count == 0)
            {
                // Now try with sStrong
                cells = GetCellsToHighlight(dgv, tags2, prevTag, nextTag);
                if (cells.Count == 0)
                {
                    // Now try without prev and next tags
                    cells = GetCellsToHighlight(dgv, tags2, null, null);
                }
            }

            if (cells.Count == 1)
            {
                if (dgv != dgvTarget)
                {
                    dgv.CurrentCell = dgv.Rows[tagsRow].Cells[cells[0]];
                    CenterSelectedColumn(dgv, cells[0]);
                }
                dgv.Rows[tagsRow].Cells[cells[0]].Style.BackColor = Color.Gold;
            }
            else if (cells.Count != 0)
            {
                for (int i = 0; i < cells.Count; i++)
                {
                    dgv.Rows[tagsRow].Cells[cells[i]].Style.BackColor = Color.Gold;
                }
                // if we only have two cells, select the first one,
                // otherwise select the middle cell
                int mid = (cells.Count == 2) ? 0 : cells.Count / 2;
                CenterSelectedColumn(dgv, cells[mid]);
                //if (dgv != dgvTarget)
                //    if (firstHalf)
                //        dgv.CurrentCell = dgv.Rows[tagsRow].Cells[cells[0]];
                //    else
                //        dgv.CurrentCell = dgv.Rows[tagsRow].Cells[cells[cells.Count - 1]];
            }
            if (dgv != dgvTarget)
                dgv.ClearSelection();
        }

        /// <summary>
        /// Centers the specified column in the visible area of the DataGridView.
        /// </summary>
        /// <param name="dgv">The DataGridView to be manipulated.</param>
        /// <param name="targetColumnIndex">The index of the column to center.</param>
        private void CenterSelectedColumn(DataGridView dgv, int targetColumnIndex)
        {
            if(cbDisableAutoPosition.Checked)
                return;

            // if the target column is in the visible area of the grid, we don't need to scroll
            if (targetColumnIndex >= dgv.FirstDisplayedScrollingColumnIndex &&
                targetColumnIndex < dgv.FirstDisplayedScrollingColumnIndex + dgv.DisplayedColumnCount(false))
            {
                return;
            }
            // Condition from your requirement: check if column index is > half the total columns
            //if (targetColumnIndex <= dgv.Columns.Count / 2)
            //{
            //    // Optional default behavior: just make sure it's in view normally
            //    return;
            //}

            // Get the total display width of the DataGridView client area (excluding row headers)
            int gridWidth = dgv.ClientSize.Width - (dgv.RowHeadersVisible ? dgv.RowHeadersWidth : 0);
            int targetCenter = gridWidth / 2;

            int accumulatedWidth = 0;
            int firstVisibleColIndex = targetColumnIndex;

            // Work backwards from the selected column to find which column 
            // should be at the far-left edge so that the target column sits in the middle.
            for (int i = targetColumnIndex; i >= 0; i--)
            {
                if (dgv.Columns[i].Visible)
                {
                    // Include half of the target column's width so its true center aligns with the viewpoint center
                    if (i == targetColumnIndex)
                    {
                        accumulatedWidth += dgv.Columns[i].Width / 2;
                    }
                    else
                    {
                        accumulatedWidth += dgv.Columns[i].Width;
                    }

                    // Once the physical column widths bridge the gap to the center point, we've found our leftmost column
                    if (accumulatedWidth >= targetCenter)
                    {
                        firstVisibleColIndex = i;
                        break;
                    }
                }
            }

            // Safely assign the left-most visible column index to scroll the grid
            if (firstVisibleColIndex >= 0 && firstVisibleColIndex < dgv.Columns.Count)
            {
                dgv.FirstDisplayedScrollingColumnIndex = firstVisibleColIndex;
            }
        }


        private List<int> GetCellsToHighlight(DataGridView dgv, string[] tags, string prevTag, string nextTag)
        {
            List<int> cells = new List<int>();
            int count = dgv.ColumnCount;
            int tagsRow = dgv.RowCount - 1;
            int selectedCellColumn = -1;
            if (dgv == dgvTarget)
                selectedCellColumn = dgvTarget.SelectedCells[0].ColumnIndex;

            bool isHebrewExtended = false;
            int stgRow = -1;
            int gmrRow = -1;
            // if dgv == dgvTOTHT and ExtendedTaggingOT is true, and the language is Hebrew.
            // we needto find the row for STG and the row for GMR from column 0
            if(dgv == dgvTOTHT && 
               Properties.ReferenceBibles.Default.ExtendedTaggingOT &&
               dgv.Rows.Count > 2 &&
               dgv.Rows[1].Cells[0].Value.ToString() == "HEB")
            {
                for (int i = 0; i < dgv.RowCount; i++)
                {
                    string cellValue = dgv.Rows[i].Cells[0].Value?.ToString() ?? "";
                    if (cellValue == "STG")
                        stgRow = i;
                    else if (cellValue == "GMR")
                        gmrRow = i;
                }
                if (stgRow >= 0 && gmrRow >= 0)
                    isHebrewExtended = true;
            }

            for (int i = 0; i < count; i++)
            {
                //                if (i == selectedCellColumn)
                //                    continue; // skip target selected cell

                dgv.Rows[tagsRow].Cells[i].Style.BackColor = Color.White;
                if (dgv != dgvTarget)
                    dgv.Rows[tagsRow].Cells[i].Selected = false;

                if (tags == null)
                    continue;
                StrongsCluster refTag = (StrongsCluster)dgv.Rows[tagsRow].Cells[i].Value;

                if (refTag != null)
                {

                    for (int j = 0; j < tags.Length; j++)
                    {
                        if (refTag.ToString().Contains(tags[j]))
                        {
                            // if either nextTag or prevTag is null, set to strig.Empty
                            nextTag ??= string.Empty;
                            prevTag ??= string.Empty;
                            if (isHebrewExtended && (stgRow >= 0 && gmrRow >= 0) && (nextTag != string.Empty || prevTag != string.Empty))
                            {
                                // 1. get the STG and GMR values for this column
                                string stgValue = dgv.Rows[stgRow].Cells[i].Value?.ToString() ?? "";
                                string gmrValue = dgv.Rows[gmrRow].Cells[i].Value?.ToString() ?? "";
                                // 2. if either STG or GMR is empty,
                                //    or if both nextTag and prevTag are empty,
                                //    then simply add this column to the list of cells to highlight
                                if (string.IsNullOrEmpty(stgValue) || string.IsNullOrEmpty(gmrValue) || (nextTag == string.Empty && prevTag == string.Empty))
                                {
                                    cells.Add(i);
                                    continue;
                                }
                                // 2. if grammar does not start with HS (suffix), HR (preposition) or HC (conjunction) and either nextTag or prevTag is not null, then simply add this column to the list of cells to highlight
                                if (!gmrValue.StartsWith("HS") && !gmrValue.StartsWith("HR") && !gmrValue.StartsWith("HC"))
                                {
                                    cells.Add(i);
                                    continue;
                                }
                                // 3. grammar Starts with HS,
                                //    get the Strongs Number after the dash in STG
                                string stgStrong = "";
                                int dashIndex = stgValue.IndexOf('-');
                                if (dashIndex >= 0 && dashIndex < stgValue.Length - 1)
                                    stgStrong = stgValue.Substring(dashIndex + 1);
                                else
                                {
                                    // if there is no dash, this looks like a formatting error
                                    // we just add the cell to the list of cells to highlight
                                    cells.Add(i);
                                    continue;
                                }
                                // 4. if nextTag is not empty check if we should add this column to the cells
                                if (nextTag != string.Empty)
                                {
                                    // if nextTag is multiple tags, we need to check each tag to see if it matches the stgStrong
                                    string[] nextTags = nextTag.Split(' ');
                                    bool found = false;
                                    // if tags length is > j +1, we will check each tag to see if it matches the stgStrong
                                    if (tags.Length > j + 1)
                                    {
                                        for (int k = j + 1; k < tags.Length; k++)
                                        {
                                            string tempTag = tags[k];
                                            // if the last character of next is a letter, then we remove it
                                            if (char.IsLetter(tempTag[^1]))
                                                tempTag = tempTag.Substring(0, tempTag.Length - 1);
                                            if (stgStrong.Contains(tempTag))
                                            {
                                                found = true;
                                                cells.Add(i);
                                                break;
                                            }
                                        }
                                    }
                                    if (!found)
                                    {
                                        foreach (string tag in nextTags)
                                        {
                                            string tempTag = tag;
                                            // if the last character of next is a letter, then we remove it
                                            if (char.IsLetter(tempTag[^1]))
                                                tempTag = tempTag.Substring(0, tempTag.Length - 1);
                                            if (stgStrong.Contains(tempTag))
                                            {
                                                found = true;
                                                cells.Add(i);
                                                break;
                                            }
                                            //if not found, we will check the prevTag below
                                        }
                                    }
                                    continue;
                                }
                                // 5. nextTag did not match, let check the prevTag: if it is not empty check if we should add this column to the cells
                                if (prevTag != string.Empty && gmrValue.StartsWith("HS"))
                                {
                                    // if prevTag is multiple tags, we need to check each tag to see if it matches the stgStrong
                                    string[] prevTags = prevTag.Split(' ');
                                    foreach (string tag in prevTags)
                                    {
                                        string tempTag = tag;
                                        // if the last character of prev is a letter, then we remove it
                                        if (char.IsLetter(tempTag[^1]))
                                            tempTag = tempTag.Substring(0, tempTag.Length - 1);
                                        if (stgStrong.Contains(tempTag))
                                        {
                                            cells.Add(i);
                                            break;
                                        }
                                    }
                                }

                            }
                            else
                            {
                                cells.Add(i);
                                continue;
                            }
                        }
                    }
                }
            }
            return cells;
        }


        #endregion Higlight same tag


        private void DgvTarget_KeyDown(object sender, KeyEventArgs e)
        {
            Keys forward = Keys.Right;
            Keys back = Keys.Left;
            if (tbTarget.Text.ToLower().Contains("arabic"))
            {
                forward = Keys.Left;
                back = Keys.Right;
            }
            if (e.KeyCode == forward)
            {
                if (dgvTarget.IsLastWord)
                {
                    verse.MoveToNext();
                    e.Handled = true;
                }
            }
            else if (e.KeyCode == back)
            {
                if (dgvTarget.IsFirstWord)
                {
                    verse.MoveToPrevious();
                    e.Handled = true;
                }
            }
            else if (e.KeyCode == Keys.F3)
            {
                // ignore F3 - we don't want to sort
                e.Handled = true;
            }
        }

        private void DgvTarget_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.PageUp)
            {
                verse.MoveToPrevious();
            }
            else if (e.KeyCode == Keys.PageDown || e.KeyCode == Keys.Next)
            {
                verse.MoveToNext();
            }
            else if (e.Control)
            {
                if (e.KeyCode == Keys.S)
                {
                    if (osis)
                        container.OsisTarget.Save("");
                    else
                        container.Target.SaveUpdates();
                }
                if (e.KeyCode == Keys.Y) dgvTarget.Redo();
                if (e.KeyCode == Keys.Z) dgvTarget.Undo();
            }
            else if (e.KeyCode == Keys.F3)
            {
                // ignore F3 - we don't want to sort
                e.Handled = true;
            }
        }

        #region Buttons
        private void picPrevVerse_Click(object sender, EventArgs e)
        {
            verse.MoveToPrevious();
        }

        private void picNextVerse_Click(object sender, EventArgs e)
        {
            verse.MoveToNext();
        }

        private void picRedo_Click(object sender, EventArgs e)
        {
            dgvTarget.Redo();
        }

        private void picUndo_Click(object sender, EventArgs e)
        {
            dgvTarget.Undo();
        }


        private void picDecreaseFont_Click(object sender, EventArgs e)
        {
            System.Drawing.Font font = dgvTopVersion.DefaultCellStyle.Font;
            dgvTopVersion.DefaultCellStyle.Font = new System.Drawing.Font(font.Name, font.Size - 1);
            font = dgvTopVersion.DefaultCellStyle.Font;
            dgvTarget.DefaultCellStyle.Font = new System.Drawing.Font(font.Name, font.Size - 1);
            font = dgvTOTHT.DefaultCellStyle.Font;
            dgvTOTHT.DefaultCellStyle.Font = new System.Drawing.Font(font.Name, font.Size - 1);

        }
        private void picIncreaseFont_Click(object sender, EventArgs e)
        {
            System.Drawing.Font font = dgvTopVersion.DefaultCellStyle.Font;
            dgvTopVersion.DefaultCellStyle.Font = new System.Drawing.Font(font.Name, font.Size + 1);
            font = dgvTopVersion.DefaultCellStyle.Font;
            dgvTarget.DefaultCellStyle.Font = new System.Drawing.Font(font.Name, font.Size + 1);
            font = dgvTOTHT.DefaultCellStyle.Font;
            dgvTOTHT.DefaultCellStyle.Font = new System.Drawing.Font(font.Name, font.Size + 1);
        }

        private void picFindTagForward_Click(object sender, EventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                container.FindRepetitive();
            }
            else
            {
                dgvTOTHT.SearchTag = cbTagToFind.Text;
                dgvTarget.SearchTag = cbTagToFind.Text;
                if (Control.ModifierKeys == Keys.Alt)
                {
                    container.FindVerse(container.TOTHT, cbTagToFind.Text);
                }
                else
                {
                    if (Control.ModifierKeys == Keys.Shift)
                        container.FindVerse(container.Target, cbTagToFind.Text, true);
                    else
                        container.FindVerse(container.Target, cbTagToFind.Text);
                }
            }
        }


        #endregion Buttons

        private void tbCurrentReference_TextChanged(object sender, EventArgs e)
        {
            dgvTarget.CurrentVerseReferece = tbCurrentReference.Text;
            int b = tbCurrentReference.Text.IndexOf(' ');
            if (b > 0)
            {
                string book = tbCurrentReference.Text.Substring(0, b);
                int bookIndex = Array.IndexOf(Constants.osisNames, book);
                if (bookIndex < 0)
                {
                    bookIndex = Array.IndexOf(Constants.osisAltNames, book);
                    if (bookIndex < 0)
                        bookIndex = Array.IndexOf(Constants.ubsNames.Keys.ToArray(), book);
                }
                if (bookIndex >= 0)
                {
                    if (bookIndex > 38)
                        tbTH.Text = container.TAGNT.BibleName;
                    else
                        tbTH.Text = container.TOTHT.BibleName;
                }
            }
        }

        public string TargetBibleName
        {
            set
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { TargetBibleName = value; }));
                }
                else
                {
                    tbTarget.Text = value;
                    //if(tbTarget.Text.ToLower().Contains("arabic"))
                    //    dgvTarget.RightToLeft = RightToLeft.Yes;
                    //else 
                    //    tbTarget.RightToLeft = RightToLeft.No;
                }
            }
        }


        public string TopReferenceBibleName
        {
            set
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(() => { TopReferenceBibleName = value; }));
                }
                else
                {
                    tbTopVersion.Text = value;
                }
            }
        }
        private void cbTagToFind_SelectedIndexChanged(object sender, EventArgs e)
        {
            dgvTarget.SearchTag = cbTagToFind.Text;
            container.LastSearcReference = string.Empty;
        }

        private void picRefresh_Click(object sender, EventArgs e)
        {
            RefreshGrid(true);
        }

        public void RefreshGrid(bool save)
        {
            if (dgvTarget.CurrentCell is null)
                return;

            int savedColumn = dgvTarget.CurrentCell.ColumnIndex;
            int savedRow = dgvTarget.CurrentCell.RowIndex;

            string reference = tbCurrentReference.Text;

            int bkIndex = Utils.GetBookIndexFromReference(reference);
            string targetBook = container.Target.GetBookNameFromIndex(bkIndex);

            int space = reference.IndexOf(' ');
            string targetReference = reference.Replace(reference.Substring(0, space), targetBook);

            if (save)
                dgvTarget.SaveVerse(reference);
            Verse v = osis ? container.OsisTarget.Bible[reference] : container.Target.Bible[targetReference];

            dgvTarget.Update(v);

            dgvTarget.CurrentCell = dgvTarget[savedColumn, savedRow];
        }

        internal void EnableSaveButton(bool v)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => { EnableSaveButton(v); }));
            }
            else
            {
                btnSave.Visible = v;
            }

        }

        private void TbTH_Next_Click(object sender, EventArgs e)
        {
            UpdateThSpecial(sender);
        }

        private void TbTH_Previous_Click(object sender, EventArgs e)
        {
            UpdateThSpecial(sender);
        }

        private void TbTH_Click(object sender, EventArgs e)
        {
            UpdateThSpecial(sender);
        }

        private void UpdateThSpecial(object sender)
        {
            string reference = ((TextBox)sender).Text;
            if (string.IsNullOrEmpty(reference))
                return;

            tbTH.ForeColor = Color.Black;
            tbTH_Next.ForeColor = Color.Black;
            tbTH_Previous.ForeColor = Color.Black;
            if (sender == tbTH)
            {
                tbTH.ForeColor = Color.White;
                int idx = reference.IndexOf(' ');
                if (idx < 0) reference = string.Empty;
                else reference = reference.Substring(idx + 1).Trim();
            }
            if (sender == tbTH_Next)
            {
                tbTH_Next.ForeColor = Color.White;
            }
            if (sender == tbTH_Previous)
            {
                tbTH_Previous.ForeColor = Color.White;
            }

            BibleTestament testament = Utils.GetTestament(reference);
            if (testament == BibleTestament.OT)
            {
                if (container.TOTHT.Bible.ContainsKey(reference))
                    dgvTOTHT.Update(container.TOTHT.Bible[reference], testament);
                else
                    dgvTOTHT.Update(null, testament);
            }
            else
            {
                if (container.TAGNT.Bible.ContainsKey(reference))
                    dgvTOTHT.Update(container.TAGNT.Bible[reference], testament);
                else
                    dgvTOTHT.Update(null, testament);
            }
        }

        private void checkBsStrongHighlight_CheckedChanged(object sender, EventArgs e)
        {
            if (dgvTarget.SelectedCells.Count == 1)
            {
                try
                {
                    dgvTarget.FireRefernceHighlightRequest((StrongsCluster)dgvTarget.SelectedCells[0].Value, null, null);
                }
                catch { }
            }
        }

        private bool BackForwardClicked = false;

        public void ClearNavStack()
        {
            navStackBack.Clear();
            navStackForward.Clear();
        }
        private void picBack_Click(object sender, EventArgs e)
        {
            if (navStackBack.Count > 0)
            {
                BackForwardClicked = true;
                string currentReference = tbCurrentReference.Text;
                navStackForward.Push(currentReference);

                string prevRef = navStackBack.Pop();
                verse.GotoVerse(prevRef);
            }

        }

        private void picForward_Click(object sender, EventArgs e)
        {
            if (navStackForward.Count > 0)
            {
                BackForwardClicked = true;
                string currentReference = tbCurrentReference.Text;
                navStackBack.Push(currentReference);

                string prevRef = navStackForward.Pop();
                verse.GotoVerse(prevRef);
            }
        }
        private void btnUnused_Click(object sender, EventArgs e)
        {
            // highlight columns in the dgvTOTHT where the strong's numbers are not used in dgvTarget
            dgvTOTHT.HighlightUnusedStrongs(dgvTarget);
        }

        private void btnOverused_Click(object sender, EventArgs e)
        {
            // highlight columns in the dgvTOTHT where the strong's numbers are overused used in dgvTarget
            dgvTOTHT.HighlightOverusedStrongs(dgvTarget);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (osis)
                container.OsisTarget.Save("");
            else
            {
                if (!container.Target.SaveUpdates())
                {
                    MessageBox.Show("Error saving target file. Please check the log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnEnableEdit_Click(object sender, EventArgs e)
        {
            dgvTarget.Rows[0].ReadOnly = false;
            TargetDirty = true;
        }
    }
}
