using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BibleTaggingUtil
{
    public partial class TaggedFileSelectionForm : Form
    {
        string[] files;
        SortOrder sortOrder = (SortOrder)Properties.TargetBibles.Default.SortOrder;
        System.IO.FileInfo[] filesInfo;
        public TaggedFileSelectionForm()
        {
            InitializeComponent();
        }

        public TaggedFileSelectionForm(string[] files)
        {
            InitializeComponent();

            //sortOrder = (SortOrder)Properties.TargetBibles.Default.SortOrder;
            SetCheckedButton();
            filesInfo = new System.IO.FileInfo[files.Length];
            for (int i = 0; i < files.Length; i++)
            {
                filesInfo[i] = new System.IO.FileInfo(files[i]);
            }
            SortAndPopulateListView();
        }

        private void SortAndPopulateListView()
        { 
            // first sort the files based on the saved sort order
            switch (sortOrder)
            {
                case SortOrder.AlphabeticalAscending:
                    Array.Sort(filesInfo, (x, y) => string.Compare(x.Name, y.Name, StringComparison.CurrentCulture));
                    break;
                case SortOrder.AlphabeticalDescending:
                    Array.Sort(filesInfo, (x, y) => string.Compare(y.Name, x.Name, StringComparison.CurrentCulture));
                    break;
                case SortOrder.DateAscending:
                    Array.Sort(filesInfo, (x, y) => DateTime.Compare(x.LastWriteTime, y.LastWriteTime));
                    break;
                case SortOrder.DateDescending:
                    Array.Sort(filesInfo, (x, y) => DateTime.Compare(y.LastWriteTime, x.LastWriteTime));
                    break;
            }

            this.files = filesInfo.Select(f => f.FullName).ToArray();
            List<string> fileNames = new List<string>();
            for (int i = 0; i < files.Length; i++)
            {
                fileNames.Add(Path.GetFileName(files[i]));
            }

            listView1.Columns[0].Width = listView1.Width;
            var newRows = new List<ListViewItem>();
            for (int i = 0; i < fileNames.Count; i++)
            {
                newRows.Add(new ListViewItem($"{fileNames[i]}"));
            }
            listView1.Items.Clear();
            listView1.Items.AddRange(newRows.ToArray());

            listView1.MouseDoubleClick -= ListView1_MouseDoubleClick;
            listView1.MouseDoubleClick += ListView1_MouseDoubleClick;
        }

        private void ListView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            // 1. Get the item that was located at the double-click coordinates
            ListViewItem clickedItem = listView1.GetItemAt(e.X, e.Y);

            // 2. Verify that the user clicked a real item, not empty space
            if (clickedItem != null)
            {
                string text = clickedItem.Text;
                int selectedIndex = clickedItem.Index;
                SelctedFile = files[selectedIndex];
            }
            this.DialogResult = DialogResult.OK;

        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedIndices.Count > 0)
            {
                int selectedIndex = listView1.SelectedIndices[0];
                SelctedFile = files[selectedIndex];
            }

        }

        private void iconToolStripButtonAlphaA_Click(object sender, EventArgs e)
        {
            sortOrder = SortOrder.AlphabeticalAscending;
            SetCheckedButton();
            SortAndPopulateListView();
        }

        private void iconToolStripButtonAlphaD_Click(object sender, EventArgs e)
        {
            sortOrder = SortOrder.AlphabeticalDescending;
            SetCheckedButton();
            SortAndPopulateListView();
        }

        private void iconToolStripButtonDateA_Click(object sender, EventArgs e)
        {
            sortOrder = SortOrder.DateAscending;
            SetCheckedButton();
            SortAndPopulateListView();
        }

        private void iconToolStripButtonDateD_Click(object sender, EventArgs e)
        {
            sortOrder = SortOrder.DateDescending;
            SetCheckedButton();
            SortAndPopulateListView();
        }

        /// <summary>
        /// Check the appropriate button based on the sort order
        /// </summary>
        private void SetCheckedButton()
        {
            foreach (ToolStripItem item in toolStrip1.Items)
            {
                if (item is ToolStripButton button)
                {
                    button.Checked = false;
                }
            }

            // check the appropriate button based on the saved sort order
            switch (sortOrder)
            {
                case SortOrder.AlphabeticalAscending:
                    iconToolStripButtonAlphaA.Checked = true;
                    break;
                case SortOrder.AlphabeticalDescending:
                    iconToolStripButtonAlphaD.Checked = true;
                    break;
                case SortOrder.DateAscending:
                    iconToolStripButtonDateA.Checked = true;
                    break;
                case SortOrder.DateDescending:
                    iconToolStripButtonDateD.Checked = true;
                    break;
            }
            // Save the selected sort order to the settings
            Properties.TargetBibles.Default.SortOrder = (int)sortOrder;
            Properties.TargetBibles.Default.Save();
        }

        public string SelctedFile { get; private set; }
    }
    public enum SortOrder
    {
        AlphabeticalAscending,
        AlphabeticalDescending,
        DateAscending,
        DateDescending
    }
}
