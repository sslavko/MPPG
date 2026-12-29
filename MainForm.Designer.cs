namespace MPPG
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            mainMenu = new MenuStrip();
            fileMenuItem = new ToolStripMenuItem();
            openMeasuredFileToolStripMenuItem = new ToolStripMenuItem();
            openCalculatedFileToolStripMenuItem = new ToolStripMenuItem();
            exportPDFToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();
            runToolStripMenuItem = new ToolStripMenuItem();
            optionsToolStripMenuItem = new ToolStripMenuItem();
            optionsToolStripMenuItem1 = new ToolStripMenuItem();
            setOffsetToolStripMenuItem = new ToolStripMenuItem();
            aboutToolStripMenuItem = new ToolStripMenuItem();
            tableLayoutPanel1 = new TableLayoutPanel();
            label1 = new Label();
            txtDCMStatus = new TextBox();
            label3 = new Label();
            txtDCMFile = new TextBox();
            label5 = new Label();
            label4 = new Label();
            txtASCFile = new TextBox();
            txtASCMeasurements = new TextBox();
            label2 = new Label();
            txtASCStatus = new TextBox();
            label8 = new Label();
            txtDCMOffset = new TextBox();
            drawingPanel = new TableLayoutPanel();
            txtTitle = new TextBox();
            btnLeftPageNo = new Button();
            btnRightPageNo = new Button();
            txtPageNum = new TextBox();
            mainMenu.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenu
            // 
            mainMenu.ImageScalingSize = new Size(20, 20);
            mainMenu.Items.AddRange(new ToolStripItem[] { fileMenuItem, runToolStripMenuItem, optionsToolStripMenuItem, aboutToolStripMenuItem });
            mainMenu.Location = new Point(0, 0);
            mainMenu.Name = "mainMenu";
            mainMenu.Padding = new Padding(5, 2, 0, 2);
            mainMenu.Size = new Size(1034, 24);
            mainMenu.TabIndex = 4;
            mainMenu.Text = "menuStrip1";
            // 
            // fileMenuItem
            // 
            fileMenuItem.DropDownItems.AddRange(new ToolStripItem[] { openMeasuredFileToolStripMenuItem, openCalculatedFileToolStripMenuItem, exportPDFToolStripMenuItem, toolStripSeparator1, exitToolStripMenuItem });
            fileMenuItem.Name = "fileMenuItem";
            fileMenuItem.Size = new Size(37, 20);
            fileMenuItem.Text = "&File";
            // 
            // openMeasuredFileToolStripMenuItem
            // 
            openMeasuredFileToolStripMenuItem.Name = "openMeasuredFileToolStripMenuItem";
            openMeasuredFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.M;
            openMeasuredFileToolStripMenuItem.Size = new Size(254, 22);
            openMeasuredFileToolStripMenuItem.Text = "Open &Measured Dose File";
            openMeasuredFileToolStripMenuItem.Click += OnOpenMeasuredFile;
            // 
            // openCalculatedFileToolStripMenuItem
            // 
            openCalculatedFileToolStripMenuItem.Name = "openCalculatedFileToolStripMenuItem";
            openCalculatedFileToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.D;
            openCalculatedFileToolStripMenuItem.Size = new Size(254, 22);
            openCalculatedFileToolStripMenuItem.Text = "Open &Calculated Dose File";
            openCalculatedFileToolStripMenuItem.Click += OnOpenCalculatedFile;
            // 
            // exportPDFToolStripMenuItem
            // 
            exportPDFToolStripMenuItem.Enabled = false;
            exportPDFToolStripMenuItem.Name = "exportPDFToolStripMenuItem";
            exportPDFToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.E;
            exportPDFToolStripMenuItem.Size = new Size(254, 22);
            exportPDFToolStripMenuItem.Text = "Export PDF";
            exportPDFToolStripMenuItem.Click += OnExportPDF;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(251, 6);
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(254, 22);
            exitToolStripMenuItem.Text = "&Exit";
            exitToolStripMenuItem.Click += OnExit;
            // 
            // runToolStripMenuItem
            // 
            runToolStripMenuItem.Enabled = false;
            runToolStripMenuItem.Name = "runToolStripMenuItem";
            runToolStripMenuItem.Size = new Size(40, 20);
            runToolStripMenuItem.Text = "&Run";
            runToolStripMenuItem.Click += OnRun;
            // 
            // optionsToolStripMenuItem
            // 
            optionsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { optionsToolStripMenuItem1, setOffsetToolStripMenuItem });
            optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
            optionsToolStripMenuItem.Size = new Size(61, 20);
            optionsToolStripMenuItem.Text = "&Settings";
            // 
            // optionsToolStripMenuItem1
            // 
            optionsToolStripMenuItem1.Name = "optionsToolStripMenuItem1";
            optionsToolStripMenuItem1.Size = new Size(180, 22);
            optionsToolStripMenuItem1.Text = "&Options";
            optionsToolStripMenuItem1.Click += OnOptions;
            // 
            // setOffsetToolStripMenuItem
            // 
            setOffsetToolStripMenuItem.Enabled = false;
            setOffsetToolStripMenuItem.Name = "setOffsetToolStripMenuItem";
            setOffsetToolStripMenuItem.Size = new Size(180, 22);
            setOffsetToolStripMenuItem.Text = "&Set DICOM Offset";
            setOffsetToolStripMenuItem.Click += OnSetOffset;
            // 
            // aboutToolStripMenuItem
            // 
            aboutToolStripMenuItem.Alignment = ToolStripItemAlignment.Right;
            aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
            aboutToolStripMenuItem.Size = new Size(52, 20);
            aboutToolStripMenuItem.Text = "&About";
            aboutToolStripMenuItem.Click += OnAbout;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.BackColor = SystemColors.ControlLight;
            tableLayoutPanel1.ColumnCount = 4;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 131F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 131F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(txtDCMStatus, 3, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 1);
            tableLayoutPanel1.Controls.Add(txtDCMFile, 3, 0);
            tableLayoutPanel1.Controls.Add(label5, 0, 2);
            tableLayoutPanel1.Controls.Add(label4, 2, 1);
            tableLayoutPanel1.Controls.Add(txtASCFile, 1, 0);
            tableLayoutPanel1.Controls.Add(txtASCMeasurements, 1, 2);
            tableLayoutPanel1.Controls.Add(label2, 2, 0);
            tableLayoutPanel1.Controls.Add(txtASCStatus, 1, 1);
            tableLayoutPanel1.Controls.Add(label8, 2, 2);
            tableLayoutPanel1.Controls.Add(txtDCMOffset, 3, 2);
            tableLayoutPanel1.Location = new Point(10, 23);
            tableLayoutPanel1.Margin = new Padding(3, 2, 3, 2);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.Padding = new Padding(0, 5, 0, 0);
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.Size = new Size(1013, 85);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(3, 10);
            label1.Name = "label1";
            label1.Size = new Size(109, 15);
            label1.TabIndex = 0;
            label1.Text = "Measured Dose File";
            // 
            // txtDCMStatus
            // 
            txtDCMStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDCMStatus.Enabled = false;
            txtDCMStatus.Location = new Point(640, 33);
            txtDCMStatus.Margin = new Padding(3, 2, 3, 2);
            txtDCMStatus.Name = "txtDCMStatus";
            txtDCMStatus.ReadOnly = true;
            txtDCMStatus.Size = new Size(370, 23);
            txtDCMStatus.TabIndex = 11;
            txtDCMStatus.Text = "Not Loaded";
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Left;
            label3.AutoSize = true;
            label3.Location = new Point(3, 36);
            label3.Name = "label3";
            label3.Size = new Size(39, 15);
            label3.TabIndex = 2;
            label3.Text = "Status";
            // 
            // txtDCMFile
            // 
            txtDCMFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDCMFile.Enabled = false;
            txtDCMFile.Location = new Point(640, 7);
            txtDCMFile.Margin = new Padding(3, 2, 3, 2);
            txtDCMFile.Name = "txtDCMFile";
            txtDCMFile.ReadOnly = true;
            txtDCMFile.Size = new Size(370, 23);
            txtDCMFile.TabIndex = 9;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Left;
            label5.AutoSize = true;
            label5.Location = new Point(3, 63);
            label5.Name = "label5";
            label5.Size = new Size(85, 15);
            label5.TabIndex = 4;
            label5.Text = "Measurements";
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Left;
            label4.AutoSize = true;
            label4.Location = new Point(509, 36);
            label4.Name = "label4";
            label4.Size = new Size(39, 15);
            label4.TabIndex = 10;
            label4.Text = "Status";
            // 
            // txtASCFile
            // 
            txtASCFile.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtASCFile.Enabled = false;
            txtASCFile.Location = new Point(134, 7);
            txtASCFile.Margin = new Padding(3, 2, 3, 2);
            txtASCFile.Name = "txtASCFile";
            txtASCFile.ReadOnly = true;
            txtASCFile.Size = new Size(369, 23);
            txtASCFile.TabIndex = 1;
            // 
            // txtASCMeasurements
            // 
            txtASCMeasurements.Anchor = AnchorStyles.Left;
            txtASCMeasurements.Enabled = false;
            txtASCMeasurements.Location = new Point(134, 59);
            txtASCMeasurements.Margin = new Padding(3, 2, 3, 2);
            txtASCMeasurements.Name = "txtASCMeasurements";
            txtASCMeasurements.ReadOnly = true;
            txtASCMeasurements.Size = new Size(70, 23);
            txtASCMeasurements.TabIndex = 5;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(509, 10);
            label2.Name = "label2";
            label2.Size = new Size(113, 15);
            label2.TabIndex = 8;
            label2.Text = "Calculated Dose File";
            // 
            // txtASCStatus
            // 
            txtASCStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtASCStatus.Enabled = false;
            txtASCStatus.Location = new Point(134, 33);
            txtASCStatus.Margin = new Padding(3, 2, 3, 2);
            txtASCStatus.Name = "txtASCStatus";
            txtASCStatus.ReadOnly = true;
            txtASCStatus.Size = new Size(369, 23);
            txtASCStatus.TabIndex = 3;
            txtASCStatus.Text = "Not Loaded";
            // 
            // label8
            // 
            label8.Anchor = AnchorStyles.Left;
            label8.AutoSize = true;
            label8.Location = new Point(509, 63);
            label8.Name = "label8";
            label8.Size = new Size(39, 15);
            label8.TabIndex = 14;
            label8.Text = "Offset";
            // 
            // txtDCMOffset
            // 
            txtDCMOffset.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtDCMOffset.Enabled = false;
            txtDCMOffset.Location = new Point(640, 59);
            txtDCMOffset.Margin = new Padding(3, 2, 3, 2);
            txtDCMOffset.Name = "txtDCMOffset";
            txtDCMOffset.ReadOnly = true;
            txtDCMOffset.Size = new Size(370, 23);
            txtDCMOffset.TabIndex = 15;
            // 
            // drawingPanel
            // 
            drawingPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            drawingPanel.BackColor = SystemColors.Control;
            drawingPanel.ColumnCount = 1;
            drawingPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            drawingPanel.Location = new Point(10, 176);
            drawingPanel.Margin = new Padding(3, 2, 3, 2);
            drawingPanel.Name = "drawingPanel";
            drawingPanel.RowCount = 3;
            drawingPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33333F));
            drawingPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            drawingPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333359F));
            drawingPanel.Size = new Size(1013, 342);
            drawingPanel.TabIndex = 6;
            // 
            // txtTitle
            // 
            txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTitle.BackColor = SystemColors.Control;
            txtTitle.BorderStyle = BorderStyle.None;
            txtTitle.Enabled = false;
            txtTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtTitle.Location = new Point(144, 112);
            txtTitle.Margin = new Padding(3, 2, 3, 2);
            txtTitle.Multiline = true;
            txtTitle.Name = "txtTitle";
            txtTitle.ReadOnly = true;
            txtTitle.Size = new Size(745, 59);
            txtTitle.TabIndex = 10;
            txtTitle.TextAlign = HorizontalAlignment.Center;
            // 
            // btnLeftPageNo
            // 
            btnLeftPageNo.Enabled = false;
            btnLeftPageNo.Location = new Point(10, 112);
            btnLeftPageNo.Margin = new Padding(3, 2, 3, 2);
            btnLeftPageNo.Name = "btnLeftPageNo";
            btnLeftPageNo.Size = new Size(24, 20);
            btnLeftPageNo.TabIndex = 7;
            btnLeftPageNo.Text = "<";
            btnLeftPageNo.UseVisualStyleBackColor = true;
            btnLeftPageNo.Click += OnPrevPage;
            // 
            // btnRightPageNo
            // 
            btnRightPageNo.Enabled = false;
            btnRightPageNo.Location = new Point(80, 112);
            btnRightPageNo.Margin = new Padding(3, 2, 3, 2);
            btnRightPageNo.Name = "btnRightPageNo";
            btnRightPageNo.Size = new Size(24, 20);
            btnRightPageNo.TabIndex = 9;
            btnRightPageNo.Text = ">";
            btnRightPageNo.UseVisualStyleBackColor = true;
            btnRightPageNo.Click += OnNextPage;
            // 
            // txtPageNum
            // 
            txtPageNum.Enabled = false;
            txtPageNum.Location = new Point(39, 112);
            txtPageNum.Margin = new Padding(3, 2, 3, 2);
            txtPageNum.Name = "txtPageNum";
            txtPageNum.Size = new Size(36, 23);
            txtPageNum.TabIndex = 8;
            txtPageNum.Text = "1";
            txtPageNum.TextAlign = HorizontalAlignment.Center;
            txtPageNum.TextChanged += OnPageNumChanged;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1034, 527);
            Controls.Add(txtPageNum);
            Controls.Add(btnRightPageNo);
            Controls.Add(btnLeftPageNo);
            Controls.Add(txtTitle);
            Controls.Add(tableLayoutPanel1);
            Controls.Add(drawingPanel);
            Controls.Add(mainMenu);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = mainMenu;
            Margin = new Padding(3, 2, 3, 2);
            MinimumSize = new Size(614, 460);
            Name = "MainForm";
            Text = "MPPG Compare";
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip mainMenu;
        private ToolStripMenuItem fileMenuItem;
        private ToolStripMenuItem openMeasuredFileToolStripMenuItem;
        private ToolStripMenuItem openCalculatedFileToolStripMenuItem;
        private ToolStripMenuItem exportPDFToolStripMenuItem;
        private Label label1;
        private TextBox txtDCMFile;
        private TextBox txtASCFile;
        private Label label2;
        private Label label3;
        private Label label5;
        private Label label4;
        private TextBox txtASCMeasurements;
        private TextBox txtDCMStatus;
        private TextBox txtASCStatus;
        private TextBox txtDCMOffset;
        private Label label8;
        private ToolStripMenuItem runToolStripMenuItem;
        private ToolStripMenuItem optionsToolStripMenuItem;
        private TableLayoutPanel drawingPanel;
        private TableLayoutPanel tableLayoutPanel1;
        private TextBox txtTitle;
        private Button btnLeftPageNo;
        private Button btnRightPageNo;
        private TextBox txtPageNum;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem aboutToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ToolStripMenuItem optionsToolStripMenuItem1;
        private ToolStripMenuItem setOffsetToolStripMenuItem;
    }
}
