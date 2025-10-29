namespace Lab02_Bai07
{
    partial class Bai07
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            treeView = new TreeView();
            splitContainer1 = new SplitContainer();
            groupBox_FileContent = new GroupBox();
            pictureBox = new PictureBox();
            richTextBox = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            groupBox_FileContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            SuspendLayout();
            // 
            // treeView
            // 
            treeView.Location = new Point(3, 3);
            treeView.Name = "treeView";
            treeView.Size = new Size(311, 548);
            treeView.TabIndex = 0;
            treeView.BeforeExpand += treeView_BeforeExpand;
            treeView.AfterSelect += treeView_AfterSelect;
            treeView.NodeMouseDoubleClick += treeView_NodeMouseDoubleClick;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeView);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(groupBox_FileContent);
            splitContainer1.Size = new Size(950, 554);
            splitContainer1.SplitterDistance = 316;
            splitContainer1.TabIndex = 1;
            // 
            // groupBox_FileContent
            // 
            groupBox_FileContent.Controls.Add(pictureBox);
            groupBox_FileContent.Controls.Add(richTextBox);
            groupBox_FileContent.Location = new Point(3, 3);
            groupBox_FileContent.Name = "groupBox_FileContent";
            groupBox_FileContent.Size = new Size(625, 548);
            groupBox_FileContent.TabIndex = 0;
            groupBox_FileContent.TabStop = false;
            groupBox_FileContent.Text = "File Nội Dung";
            groupBox_FileContent.Enter += groupBox_FileContent_Enter;
            // 
            // pictureBox
            // 
            pictureBox.Dock = DockStyle.Fill;
            pictureBox.Location = new Point(3, 19);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(619, 526);
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            pictureBox.Click += pictureBox_Click;
            // 
            // richTextBox
            // 
            richTextBox.Dock = DockStyle.Fill;
            richTextBox.Location = new Point(3, 19);
            richTextBox.Name = "richTextBox";
            richTextBox.Size = new Size(619, 526);
            richTextBox.TabIndex = 0;
            richTextBox.Text = "";
            richTextBox.TextChanged += richTextBox_TextChanged;
            // 
            // Bai07
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(950, 554);
            Controls.Add(splitContainer1);
            Name = "Bai07";
            Text = "Bai07";
            Load += Bai07_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            groupBox_FileContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TreeView treeView;
        private SplitContainer splitContainer1;
        private GroupBox groupBox_FileContent;
        private PictureBox pictureBox;
        private RichTextBox richTextBox;
    }
}
