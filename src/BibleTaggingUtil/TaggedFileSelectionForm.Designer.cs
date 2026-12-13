namespace BibleTaggingUtil
{
    partial class TaggedFileSelectionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnOK = new System.Windows.Forms.Button();
            listView1 = new System.Windows.Forms.ListView();
            columnHeader1 = new System.Windows.Forms.ColumnHeader();
            splitContainer1 = new System.Windows.Forms.SplitContainer();
            menuStrip1 = new System.Windows.Forms.MenuStrip();
            iconToolStripButton1 = new FontAwesome.Sharp.IconToolStripButton();
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            iconToolStripButtonAlphaA = new FontAwesome.Sharp.IconToolStripButton();
            iconToolStripButtonAlphaD = new FontAwesome.Sharp.IconToolStripButton();
            iconToolStripButtonDateA = new FontAwesome.Sharp.IconToolStripButton();
            iconToolStripButtonDateD = new FontAwesome.Sharp.IconToolStripButton();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnOK
            // 
            btnOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            btnOK.Location = new System.Drawing.Point(12, 21);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(137, 45);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { columnHeader1 });
            listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.GridLines = true;
            listView1.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            listView1.Location = new System.Drawing.Point(0, 0);
            listView1.MultiSelect = false;
            listView1.Name = "listView1";
            listView1.Size = new System.Drawing.Size(484, 409);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = System.Windows.Forms.View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            splitContainer1.Location = new System.Drawing.Point(0, 33);
            splitContainer1.Name = "splitContainer1";
            splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(listView1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(btnOK);
            splitContainer1.Size = new System.Drawing.Size(484, 491);
            splitContainer1.SplitterDistance = 409;
            splitContainer1.TabIndex = 4;
            // 
            // menuStrip1
            // 
            menuStrip1.Dock = System.Windows.Forms.DockStyle.None;
            menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            menuStrip1.Location = new System.Drawing.Point(714, -11);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new System.Drawing.Size(202, 24);
            menuStrip1.TabIndex = 5;
            menuStrip1.Text = "menuStrip1";
            // 
            // iconToolStripButton1
            // 
            iconToolStripButton1.IconChar = FontAwesome.Sharp.IconChar.None;
            iconToolStripButton1.IconColor = System.Drawing.Color.Black;
            iconToolStripButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconToolStripButton1.Name = "iconToolStripButton1";
            iconToolStripButton1.Size = new System.Drawing.Size(23, 23);
            iconToolStripButton1.Text = "iconToolStripButton1";
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { iconToolStripButtonAlphaA, iconToolStripButtonAlphaD, iconToolStripButtonDateA, iconToolStripButtonDateD });
            toolStrip1.Location = new System.Drawing.Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new System.Drawing.Size(484, 33);
            toolStrip1.TabIndex = 6;
            toolStrip1.Text = "toolStrip1";
            // 
            // iconToolStripButtonAlphaA
            // 
            iconToolStripButtonAlphaA.Checked = true;
            iconToolStripButtonAlphaA.CheckState = System.Windows.Forms.CheckState.Checked;
            iconToolStripButtonAlphaA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            iconToolStripButtonAlphaA.IconChar = FontAwesome.Sharp.IconChar.SortAlphaAsc;
            iconToolStripButtonAlphaA.IconColor = System.Drawing.Color.Black;
            iconToolStripButtonAlphaA.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconToolStripButtonAlphaA.ImageTransparentColor = System.Drawing.Color.Magenta;
            iconToolStripButtonAlphaA.Name = "iconToolStripButtonAlphaA";
            iconToolStripButtonAlphaA.Size = new System.Drawing.Size(34, 28);
            iconToolStripButtonAlphaA.Text = "iconToolStripButton3";
            iconToolStripButtonAlphaA.ToolTipText = "Sort Names Ascending";
            iconToolStripButtonAlphaA.Click += iconToolStripButtonAlphaA_Click;
            // 
            // iconToolStripButtonAlphaD
            // 
            iconToolStripButtonAlphaD.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            iconToolStripButtonAlphaD.IconChar = FontAwesome.Sharp.IconChar.SortAlphaDownAlt;
            iconToolStripButtonAlphaD.IconColor = System.Drawing.Color.Black;
            iconToolStripButtonAlphaD.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconToolStripButtonAlphaD.ImageTransparentColor = System.Drawing.Color.Magenta;
            iconToolStripButtonAlphaD.Name = "iconToolStripButtonAlphaD";
            iconToolStripButtonAlphaD.Size = new System.Drawing.Size(34, 28);
            iconToolStripButtonAlphaD.Text = "iconToolStripButton2";
            iconToolStripButtonAlphaD.ToolTipText = "Sort Names Descending";
            iconToolStripButtonAlphaD.Click += iconToolStripButtonAlphaD_Click;
            // 
            // iconToolStripButtonDateA
            // 
            iconToolStripButtonDateA.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            iconToolStripButtonDateA.IconChar = FontAwesome.Sharp.IconChar.SortNumericAsc;
            iconToolStripButtonDateA.IconColor = System.Drawing.Color.Black;
            iconToolStripButtonDateA.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconToolStripButtonDateA.ImageTransparentColor = System.Drawing.Color.Magenta;
            iconToolStripButtonDateA.Name = "iconToolStripButtonDateA";
            iconToolStripButtonDateA.Size = new System.Drawing.Size(34, 28);
            iconToolStripButtonDateA.Text = "Sort By Date Ascending";
            iconToolStripButtonDateA.Click += iconToolStripButtonDateA_Click;
            // 
            // iconToolStripButtonDateD
            // 
            iconToolStripButtonDateD.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            iconToolStripButtonDateD.IconChar = FontAwesome.Sharp.IconChar.SortNumericDownAlt;
            iconToolStripButtonDateD.IconColor = System.Drawing.Color.Black;
            iconToolStripButtonDateD.IconFont = FontAwesome.Sharp.IconFont.Auto;
            iconToolStripButtonDateD.ImageTransparentColor = System.Drawing.Color.Magenta;
            iconToolStripButtonDateD.Name = "iconToolStripButtonDateD";
            iconToolStripButtonDateD.Size = new System.Drawing.Size(34, 28);
            iconToolStripButtonDateD.Text = "Sort By Date Descending";
            iconToolStripButtonDateD.Click += iconToolStripButtonDateD_Click;
            // 
            // TaggedFileSelectionForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(484, 524);
            Controls.Add(splitContainer1);
            Controls.Add(menuStrip1);
            Controls.Add(toolStrip1);
            MainMenuStrip = menuStrip1;
            Name = "TaggedFileSelectionForm";
            Text = "TaggedFileSelectionForm";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButton1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButtonAlphaD;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButtonAlphaA;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButtonDateA;
        private FontAwesome.Sharp.IconToolStripButton iconToolStripButtonDateD;
    }
}