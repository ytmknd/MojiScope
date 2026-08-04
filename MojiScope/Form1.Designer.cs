namespace MojiScope
{
    partial class Form1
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
            pnlToolbar = new Panel();
            lblFont = new Label();
            cmbFont = new ComboBox();
            lblSize = new Label();
            cmbSize = new ComboBox();
            splitContainer1 = new SplitContainer();
            txtInput = new RichTextBox();
            lvResult = new ListView();
            colChar = new ColumnHeader();
            colIndex = new ColumnHeader();
            colCodePoint = new ColumnHeader();
            colName = new ColumnHeader();
            colCategory = new ColumnHeader();
            colUtf8 = new ColumnHeader();
            colUtf16 = new ColumnHeader();
            colIvs = new ColumnHeader();
            pnlToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            SuspendLayout();
            // 
            // pnlToolbar
            // 
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Height = 36;
            pnlToolbar.Padding = new Padding(4, 4, 4, 4);
            pnlToolbar.Controls.Add(cmbSize);
            pnlToolbar.Controls.Add(lblSize);
            pnlToolbar.Controls.Add(cmbFont);
            pnlToolbar.Controls.Add(lblFont);
            pnlToolbar.Name = "pnlToolbar";
            // 
            // lblFont
            // 
            lblFont.AutoSize = true;
            lblFont.Location = new Point(6, 9);
            lblFont.Name = "lblFont";
            lblFont.Text = "フォント:";
            // 
            // cmbFont
            // 
            cmbFont.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFont.Location = new Point(70, 5);
            cmbFont.Name = "cmbFont";
            cmbFont.Size = new Size(220, 24);
            cmbFont.TabIndex = 0;
            cmbFont.SelectedIndexChanged += CmbFont_SelectedIndexChanged;
            // 
            // lblSize
            // 
            lblSize.AutoSize = true;
            lblSize.Location = new Point(300, 9);
            lblSize.Name = "lblSize";
            lblSize.Text = "サイズ:";
            // 
            // cmbSize
            // 
            cmbSize.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSize.Location = new Point(360, 5);
            cmbSize.Name = "cmbSize";
            cmbSize.Size = new Size(70, 24);
            cmbSize.TabIndex = 1;
            cmbSize.SelectedIndexChanged += CmbSize_SelectedIndexChanged;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Orientation = Orientation.Horizontal;
            splitContainer1.Panel1.Controls.Add(txtInput);
            splitContainer1.Panel1MinSize = 80;
            splitContainer1.Panel2.Controls.Add(lvResult);
            splitContainer1.Panel2MinSize = 100;
            splitContainer1.Size = new Size(900, 600);
            splitContainer1.SplitterDistance = 150;
            splitContainer1.Name = "splitContainer1";
            // 
            // txtInput
            // 
            txtInput.Dock = DockStyle.Fill;
            txtInput.Font = new Font("Yu Gothic UI", 14F);
            txtInput.Location = new Point(0, 0);
            txtInput.Name = "txtInput";
            txtInput.ScrollBars = RichTextBoxScrollBars.Vertical;
            txtInput.Size = new Size(900, 150);
            txtInput.TabIndex = 0;
            txtInput.Text = "";
            txtInput.TextChanged += TxtInput_TextChanged;
            // 
            // lvResult
            // 
            lvResult.Columns.AddRange(new ColumnHeader[] { colIndex, colChar, colCodePoint, colName, colCategory, colUtf8, colUtf16, colIvs });
            lvResult.Dock = DockStyle.Fill;
            lvResult.Font = new Font("Yu Gothic UI", 10F);
            lvResult.FullRowSelect = true;
            lvResult.GridLines = true;
            lvResult.Location = new Point(0, 0);
            lvResult.Name = "lvResult";
            lvResult.Size = new Size(900, 450);
            lvResult.TabIndex = 1;
            lvResult.UseCompatibleStateImageBehavior = false;
            lvResult.View = View.Details;
            // 
            // colIndex
            // 
            colIndex.Text = "#";
            colIndex.Width = 45;
            // 
            // colChar
            // 
            colChar.Text = "文字";
            colChar.Width = 60;
            // 
            // colCodePoint
            // 
            colCodePoint.Text = "コードポイント";
            colCodePoint.Width = 130;
            // 
            // colName
            // 
            colName.Text = "Unicodeブロック";
            colName.Width = 200;
            // 
            // colCategory
            // 
            colCategory.Text = "文字カテゴリ";
            colCategory.Width = 160;
            // 
            // colUtf8
            // 
            colUtf8.Text = "UTF-8";
            colUtf8.Width = 160;
            // 
            // colUtf16
            // 
            colUtf16.Text = "UTF-16LE";
            colUtf16.Width = 130;
            // 
            // colIvs
            // 
            colIvs.Text = "IVS/備考";
            colIvs.Width = 180;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 636);
            Controls.Add(splitContainer1);
            Controls.Add(pnlToolbar);
            Name = "Form1";
            Text = "文字コード調査ツール（IVS対応）";
            Load += Form1_Load;
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlToolbar;
        private Label lblFont;
        private ComboBox cmbFont;
        private Label lblSize;
        private ComboBox cmbSize;
        private SplitContainer splitContainer1;
        private RichTextBox txtInput;
        private ListView lvResult;
        private ColumnHeader colIndex;
        private ColumnHeader colChar;
        private ColumnHeader colCodePoint;
        private ColumnHeader colName;
        private ColumnHeader colCategory;
        private ColumnHeader colUtf8;
        private ColumnHeader colUtf16;
        private ColumnHeader colIvs;
    }
}
