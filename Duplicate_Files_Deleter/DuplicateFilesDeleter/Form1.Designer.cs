namespace DuplicateFilesDeleter
{
	// Token: 0x02000011 RID: 17
	public partial class Form1 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000118 RID: 280 RVA: 0x00002840 File Offset: 0x00000A40
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.B7AAA != null)
			{
				this.B7AAA.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00006C54 File Offset: 0x00004E54
		private void InitializeComponent()
		{
			this.B7AAA = new global::System.ComponentModel.Container();
			this.C7AA1 = new global::System.Windows.Forms.Button();
			this.remove = new global::System.Windows.Forms.Button();
			this.clear = new global::System.Windows.Forms.Button();
			this.label2 = new global::System.Windows.Forms.Label();
			this.label3 = new global::System.Windows.Forms.Label();
			this.inTypeChoose = new global::System.Windows.Forms.Button();
			this.exTypeChoose = new global::System.Windows.Forms.Button();
			this.checkMinSize = new global::System.Windows.Forms.CheckBox();
			this.checkMaxSize = new global::System.Windows.Forms.CheckBox();
			this.minunitBox = new global::System.Windows.Forms.ComboBox();
			this.maxunitBox = new global::System.Windows.Forms.ComboBox();
			this.treeView1 = new global::System.Windows.Forms.TreeView();
			this.B8AAA = new global::System.Windows.Forms.TabControl();
			this.C8AA1 = new global::System.Windows.Forms.TabPage();
			this.includeList = new global::System.Windows.Forms.ListBox();
			this.exclude = new global::System.Windows.Forms.TabPage();
			this.excludeList = new global::System.Windows.Forms.ListBox();
			this.listView1 = new global::DuplicateFilesDeleter.Form1.Class0();
			this.columnHeader_0 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader_1 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader_2 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader_3 = new global::System.Windows.Forms.ColumnHeader();
			this.columnHeader_4 = new global::System.Windows.Forms.ColumnHeader();
			this.CCAA1 = new global::System.Windows.Forms.ContextMenuStrip(this.B7AAA);
			this.openFile = new global::System.Windows.Forms.ToolStripMenuItem();
			this.openFileInFolder = new global::System.Windows.Forms.ToolStripMenuItem();
			this.panel2 = new global::System.Windows.Forms.Panel();
			this.panel5 = new global::System.Windows.Forms.Panel();
			this.buttonBuyFullVersion = new global::System.Windows.Forms.Button();
			this.labelTrialVersion = new global::System.Windows.Forms.Label();
			this.deselectBtn = new global::System.Windows.Forms.Button();
			this.B9AAA = new global::System.Windows.Forms.Button();
			this.C9AA1 = new global::System.Windows.Forms.Button();
			this.renameBtn = new global::System.Windows.Forms.Button();
			this.autoBtn = new global::System.Windows.Forms.Button();
			this.exportBtn = new global::System.Windows.Forms.Button();
			this.progressBar = new global::System.Windows.Forms.ProgressBar();
			this.start = new global::System.Windows.Forms.Button();
			this.clearResult = new global::System.Windows.Forms.Button();
			this.progressLabel = new global::System.Windows.Forms.Label();
			this.BBAAA = new global::System.Windows.Forms.Panel();
			this.CBAA1 = new global::System.Windows.Forms.MenuStrip();
			this.fileToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.optionsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.exitToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.settingsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.optionsToolStripMenuItem1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.licenseToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.getToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.validateToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.helpToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.aboutToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.watchVideoGdeuiToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.supportToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.BEAAA = new global::System.Windows.Forms.ToolStripSeparator();
			this.longPathToolToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.fileToolsToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.statusStrip2 = new global::System.Windows.Forms.StatusStrip();
			this.filesScannedLabel = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.BDAAA = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.CDAA1 = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.selectDetail = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.status = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.statusLabel = new global::System.Windows.Forms.ToolStripStatusLabel();
			this.timer_0 = new global::System.Windows.Forms.Timer(this.B7AAA);
			this.BCAAA = new global::System.Windows.Forms.Timer(this.B7AAA);
			this.waitingPic = new global::System.Windows.Forms.PictureBox();
			this.button1 = new global::System.Windows.Forms.Button();
			this.minsizeBox = new global::System.Windows.Forms.NumericUpDown();
			this.maxsizeBox = new global::System.Windows.Forms.NumericUpDown();
			this.groupBox1 = new global::System.Windows.Forms.GroupBox();
			this.includeFiltersBox = new global::System.Windows.Forms.ComboBox();
			this.excludeFiltersBox = new global::System.Windows.Forms.ComboBox();
			this.CEAA1 = new global::System.Windows.Forms.Button();
			this.toolStripMenuItem2 = new global::System.Windows.Forms.ToolStripSeparator();
			this.downloadLatestVersionToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.B8AAA.SuspendLayout();
			this.C8AA1.SuspendLayout();
			this.exclude.SuspendLayout();
			this.CCAA1.SuspendLayout();
			this.panel2.SuspendLayout();
			this.panel5.SuspendLayout();
			this.BBAAA.SuspendLayout();
			this.CBAA1.SuspendLayout();
			this.statusStrip2.SuspendLayout();
			((global::System.ComponentModel.ISupportInitialize)this.waitingPic).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.minsizeBox).BeginInit();
			((global::System.ComponentModel.ISupportInitialize)this.maxsizeBox).BeginInit();
			this.groupBox1.SuspendLayout();
			base.SuspendLayout();
			this.C7AA1.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.C7AA1.Location = new global::System.Drawing.Point(230, 172);
			this.C7AA1.Name = "add";
			this.C7AA1.Size = new global::System.Drawing.Size(109, 30);
			this.C7AA1.TabIndex = 6;
			this.C7AA1.Text = "Add To Scan  ==>";
			this.C7AA1.UseVisualStyleBackColor = true;
			this.C7AA1.Click += new global::System.EventHandler(this.AddToScan_Click);
			this.remove.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.remove.Location = new global::System.Drawing.Point(346, 230);
			this.remove.Name = "remove";
			this.remove.Size = new global::System.Drawing.Size(123, 30);
			this.remove.TabIndex = 7;
			this.remove.Text = "Remove From Scan";
			this.remove.UseVisualStyleBackColor = true;
			this.remove.Click += new global::System.EventHandler(this.remove_Click);
			this.clear.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.clear.Location = new global::System.Drawing.Point(475, 230);
			this.clear.Name = "clear";
			this.clear.Size = new global::System.Drawing.Size(123, 30);
			this.clear.TabIndex = 8;
			this.clear.Text = "Clear All Files";
			this.clear.UseVisualStyleBackColor = true;
			this.clear.Click += new global::System.EventHandler(this.clear_Click);
			this.label2.Location = new global::System.Drawing.Point(344, 39);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(137, 24);
			this.label2.TabIndex = 13;
			this.label2.Text = "Include Files For Scanning";
			this.label3.Location = new global::System.Drawing.Point(720, 39);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(138, 24);
			this.label3.TabIndex = 14;
			this.label3.Text = "Exclude Files From Scanning";
			this.inTypeChoose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.inTypeChoose.Location = new global::System.Drawing.Point(543, 33);
			this.inTypeChoose.Name = "inTypeChoose";
			this.inTypeChoose.Size = new global::System.Drawing.Size(157, 30);
			this.inTypeChoose.TabIndex = 17;
			this.inTypeChoose.Text = "Choose Files Masks";
			this.inTypeChoose.UseVisualStyleBackColor = true;
			this.inTypeChoose.Click += new global::System.EventHandler(this.inTypeChoose_Click);
			this.exTypeChoose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
			this.exTypeChoose.Location = new global::System.Drawing.Point(918, 33);
			this.exTypeChoose.Name = "exTypeChoose";
			this.exTypeChoose.Size = new global::System.Drawing.Size(157, 30);
			this.exTypeChoose.TabIndex = 18;
			this.exTypeChoose.Text = "Choose Files Masks";
			this.exTypeChoose.UseVisualStyleBackColor = true;
			this.exTypeChoose.Click += new global::System.EventHandler(this.exTypeChoose_Click);
			this.checkMinSize.AutoSize = true;
			this.checkMinSize.Location = new global::System.Drawing.Point(17, 26);
			this.checkMinSize.Name = "checkMinSize";
			this.checkMinSize.Size = new global::System.Drawing.Size(136, 17);
			this.checkMinSize.TabIndex = 19;
			this.checkMinSize.Text = "Ignore files smaller than";
			this.checkMinSize.UseVisualStyleBackColor = true;
			this.checkMinSize.CheckedChanged += new global::System.EventHandler(this.B2AAA);
			this.checkMaxSize.AutoSize = true;
			this.checkMaxSize.Location = new global::System.Drawing.Point(17, 92);
			this.checkMaxSize.Name = "checkMaxSize";
			this.checkMaxSize.Size = new global::System.Drawing.Size(133, 17);
			this.checkMaxSize.TabIndex = 20;
			this.checkMaxSize.Text = "Ignore files bigger than";
			this.checkMaxSize.UseVisualStyleBackColor = true;
			this.checkMaxSize.CheckedChanged += new global::System.EventHandler(this.C2AA1);
			this.minunitBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.minunitBox.FormattingEnabled = true;
			this.minunitBox.Items.AddRange(new object[] { "B", "KB", "MB", "GB" });
			this.minunitBox.Location = new global::System.Drawing.Point(157, 56);
			this.minunitBox.Name = "minunitBox";
			this.minunitBox.Size = new global::System.Drawing.Size(41, 21);
			this.minunitBox.TabIndex = 23;
			this.maxunitBox.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.maxunitBox.FormattingEnabled = true;
			this.maxunitBox.Items.AddRange(new object[] { "B", "KB", "MB", "GB" });
			this.maxunitBox.Location = new global::System.Drawing.Point(156, 120);
			this.maxunitBox.Name = "maxunitBox";
			this.maxunitBox.Size = new global::System.Drawing.Size(41, 21);
			this.maxunitBox.TabIndex = 24;
			this.treeView1.AllowDrop = true;
			this.treeView1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
			this.treeView1.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.treeView1.Location = new global::System.Drawing.Point(6, 70);
			this.treeView1.Name = "treeView1";
			this.treeView1.ShowNodeToolTips = true;
			this.treeView1.Size = new global::System.Drawing.Size(216, 670);
			this.treeView1.TabIndex = 43;
			this.treeView1.BeforeExpand += new global::System.Windows.Forms.TreeViewCancelEventHandler(this.Tree1_BeforeExpand);
			this.B8AAA.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.B8AAA.Controls.Add(this.C8AA1);
			this.B8AAA.Controls.Add(this.exclude);
			this.B8AAA.Location = new global::System.Drawing.Point(346, 96);
			this.B8AAA.Name = "tabControl1";
			this.B8AAA.SelectedIndex = 0;
			this.B8AAA.Size = new global::System.Drawing.Size(797, 128);
			this.B8AAA.TabIndex = 38;
			this.C8AA1.Controls.Add(this.includeList);
			this.C8AA1.Location = new global::System.Drawing.Point(4, 22);
			this.C8AA1.Name = "include";
			this.C8AA1.Padding = new global::System.Windows.Forms.Padding(3);
			this.C8AA1.Size = new global::System.Drawing.Size(789, 102);
			this.C8AA1.TabIndex = 0;
			this.C8AA1.Text = "Items to be scanned";
			this.C8AA1.UseVisualStyleBackColor = true;
			this.includeList.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.includeList.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.includeList.FormattingEnabled = true;
			this.includeList.Location = new global::System.Drawing.Point(-1, 0);
			this.includeList.Name = "includeList";
			this.includeList.Size = new global::System.Drawing.Size(793, 104);
			this.includeList.TabIndex = 44;
			this.exclude.Controls.Add(this.excludeList);
			this.exclude.Location = new global::System.Drawing.Point(4, 22);
			this.exclude.Name = "exclude";
			this.exclude.Padding = new global::System.Windows.Forms.Padding(3);
			this.exclude.Size = new global::System.Drawing.Size(789, 102);
			this.exclude.TabIndex = 1;
			this.exclude.Text = "Items to be SKIPPED from scan";
			this.exclude.UseVisualStyleBackColor = true;
			this.excludeList.BorderStyle = global::System.Windows.Forms.BorderStyle.None;
			this.excludeList.FormattingEnabled = true;
			this.excludeList.Location = new global::System.Drawing.Point(-1, 0);
			this.excludeList.Name = "excludeList";
			this.excludeList.Size = new global::System.Drawing.Size(495, 104);
			this.excludeList.TabIndex = 44;
			this.listView1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.listView1.BackColor = global::System.Drawing.SystemColors.Window;
			this.listView1.CheckBoxes = true;
			this.listView1.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader_0, this.columnHeader_1, this.columnHeader_2, this.columnHeader_3, this.columnHeader_4 });
			this.listView1.ContextMenuStrip = this.CCAA1;
			this.listView1.FullRowSelect = true;
			this.listView1.Location = new global::System.Drawing.Point(230, 312);
			this.listView1.Name = "listView1";
			this.listView1.Size = new global::System.Drawing.Size(1141, 432);
			this.listView1.TabIndex = 40;
			this.listView1.UseCompatibleStateImageBehavior = false;
			this.listView1.View = global::System.Windows.Forms.View.Details;
			this.listView1.ItemChecked += new global::System.Windows.Forms.ItemCheckedEventHandler(this.B0AAA);
			this.listView1.DoubleClick += new global::System.EventHandler(this.B4AAA);
			this.listView1.MouseUp += new global::System.Windows.Forms.MouseEventHandler(this.listView1_MouseUp);
			this.columnHeader_0.Text = "File Name";
			this.columnHeader_0.Width = 250;
			this.columnHeader_1.Text = "Path";
			this.columnHeader_1.Width = 380;
			this.columnHeader_2.Text = "Group";
			this.columnHeader_2.Width = 80;
			this.columnHeader_3.Text = "Size";
			this.columnHeader_3.Width = 80;
			this.columnHeader_4.Text = "Modified";
			this.columnHeader_4.Width = 120;
			this.CCAA1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.openFile, this.openFileInFolder });
			this.CCAA1.Name = "listViewContext";
			this.CCAA1.Size = new global::System.Drawing.Size(179, 48);
			this.openFile.Name = "openFile";
			this.openFile.Size = new global::System.Drawing.Size(178, 22);
			this.openFile.Text = "Open file";
			this.openFile.Click += new global::System.EventHandler(this.C4AA1);
			this.openFileInFolder.Name = "openFileInFolder";
			this.openFileInFolder.Size = new global::System.Drawing.Size(178, 22);
			this.openFileInFolder.Text = "Open source folder ";
			this.openFileInFolder.Click += new global::System.EventHandler(this.openFileInFolder_Click);
			this.panel2.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.panel2.Controls.Add(this.panel5);
			this.panel2.Location = new global::System.Drawing.Point(2, 746);
			this.panel2.Name = "panel2";
			this.panel2.Size = new global::System.Drawing.Size(1369, 45);
			this.panel2.TabIndex = 41;
			this.panel5.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.panel5.BackColor = global::System.Drawing.SystemColors.Menu;
			this.panel5.Controls.Add(this.buttonBuyFullVersion);
			this.panel5.Controls.Add(this.labelTrialVersion);
			this.panel5.Controls.Add(this.deselectBtn);
			this.panel5.Controls.Add(this.B9AAA);
			this.panel5.Controls.Add(this.C9AA1);
			this.panel5.Controls.Add(this.renameBtn);
			this.panel5.Controls.Add(this.autoBtn);
			this.panel5.Location = new global::System.Drawing.Point(0, 4);
			this.panel5.Name = "panel5";
			this.panel5.Size = new global::System.Drawing.Size(1368, 35);
			this.panel5.TabIndex = 47;
			this.buttonBuyFullVersion.Anchor = global::System.Windows.Forms.AnchorStyles.Right;
			this.buttonBuyFullVersion.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 9.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 204);
			this.buttonBuyFullVersion.Location = new global::System.Drawing.Point(1217, 1);
			this.buttonBuyFullVersion.Name = "buttonBuyFullVersion";
			this.buttonBuyFullVersion.Size = new global::System.Drawing.Size(128, 34);
			this.buttonBuyFullVersion.TabIndex = 47;
			this.buttonBuyFullVersion.Text = "Buy Full Version";
			this.buttonBuyFullVersion.UseVisualStyleBackColor = true;
			this.buttonBuyFullVersion.Click += new global::System.EventHandler(this.B5AAA);
			this.labelTrialVersion.Anchor = global::System.Windows.Forms.AnchorStyles.Right;
			this.labelTrialVersion.AutoSize = true;
			this.labelTrialVersion.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 204);
			this.labelTrialVersion.ForeColor = global::System.Drawing.Color.Red;
			this.labelTrialVersion.Location = new global::System.Drawing.Point(753, 7);
			this.labelTrialVersion.Name = "labelTrialVersion";
			this.labelTrialVersion.Size = new global::System.Drawing.Size(457, 20);
			this.labelTrialVersion.TabIndex = 47;
			this.labelTrialVersion.Text = "You are running trial version with limited functionality";
			this.deselectBtn.Location = new global::System.Drawing.Point(351, 3);
			this.deselectBtn.Name = "deselectBtn";
			this.deselectBtn.Size = new global::System.Drawing.Size(110, 29);
			this.deselectBtn.TabIndex = 42;
			this.deselectBtn.Text = "Deselect All";
			this.deselectBtn.UseVisualStyleBackColor = true;
			this.deselectBtn.Click += new global::System.EventHandler(this.deselectBtn_Click);
			this.B9AAA.Location = new global::System.Drawing.Point(235, 3);
			this.B9AAA.Name = "deleteBtn";
			this.B9AAA.Size = new global::System.Drawing.Size(110, 29);
			this.B9AAA.TabIndex = 41;
			this.B9AAA.Text = "Delete Selected";
			this.B9AAA.UseVisualStyleBackColor = true;
			this.B9AAA.Click += new global::System.EventHandler(this.B9AAA_Click);
			this.C9AA1.Location = new global::System.Drawing.Point(467, 3);
			this.C9AA1.Name = "moveBtn";
			this.C9AA1.Size = new global::System.Drawing.Size(139, 29);
			this.C9AA1.TabIndex = 40;
			this.C9AA1.Text = "Move Files To Folder";
			this.C9AA1.UseVisualStyleBackColor = true;
			this.C9AA1.Click += new global::System.EventHandler(this.C9AA1_Click);
			this.renameBtn.Location = new global::System.Drawing.Point(119, 3);
			this.renameBtn.Name = "renameBtn";
			this.renameBtn.Size = new global::System.Drawing.Size(110, 29);
			this.renameBtn.TabIndex = 39;
			this.renameBtn.Text = "Rename Selected";
			this.renameBtn.UseVisualStyleBackColor = true;
			this.renameBtn.Click += new global::System.EventHandler(this.renameBtn_Click);
			this.autoBtn.Location = new global::System.Drawing.Point(3, 3);
			this.autoBtn.Name = "autoBtn";
			this.autoBtn.Size = new global::System.Drawing.Size(110, 29);
			this.autoBtn.TabIndex = 7;
			this.autoBtn.Text = "Auto Select Files";
			this.autoBtn.UseVisualStyleBackColor = true;
			this.autoBtn.Click += new global::System.EventHandler(this.autoBtn_Click);
			this.exportBtn.Anchor = global::System.Windows.Forms.AnchorStyles.Right;
			this.exportBtn.Location = new global::System.Drawing.Point(1011, 3);
			this.exportBtn.Name = "exportBtn";
			this.exportBtn.Size = new global::System.Drawing.Size(128, 29);
			this.exportBtn.TabIndex = 46;
			this.exportBtn.Text = "Export results to file";
			this.exportBtn.UseVisualStyleBackColor = true;
			this.exportBtn.Click += new global::System.EventHandler(this.exportBtn_Click);
			this.progressBar.BackColor = global::System.Drawing.Color.FloralWhite;
			this.progressBar.ForeColor = global::System.Drawing.SystemColors.ScrollBar;
			this.progressBar.Location = new global::System.Drawing.Point(244, 6);
			this.progressBar.Name = "progressBar";
			this.progressBar.Size = new global::System.Drawing.Size(612, 26);
			this.progressBar.Step = 1;
			this.progressBar.TabIndex = 42;
			this.start.Location = new global::System.Drawing.Point(4, 3);
			this.start.Name = "start";
			this.start.Size = new global::System.Drawing.Size(96, 29);
			this.start.TabIndex = 27;
			this.start.Text = "Start Scan";
			this.start.UseVisualStyleBackColor = true;
			this.start.Click += new global::System.EventHandler(this.start_Click);
			this.clearResult.Location = new global::System.Drawing.Point(106, 3);
			this.clearResult.Name = "clearResult";
			this.clearResult.Size = new global::System.Drawing.Size(114, 29);
			this.clearResult.TabIndex = 27;
			this.clearResult.Text = "Clear Scan Results";
			this.clearResult.UseVisualStyleBackColor = true;
			this.clearResult.Click += new global::System.EventHandler(this.clearResult_Click);
			this.progressLabel.AutoSize = true;
			this.progressLabel.BackColor = global::System.Drawing.Color.Orange;
			this.progressLabel.Font = new global::System.Drawing.Font("SimSun", 10f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.progressLabel.ForeColor = global::System.Drawing.SystemColors.Control;
			this.progressLabel.Location = new global::System.Drawing.Point(530, 14);
			this.progressLabel.Name = "progressLabel";
			this.progressLabel.Size = new global::System.Drawing.Size(23, 14);
			this.progressLabel.TabIndex = 43;
			this.progressLabel.Text = "0%";
			this.BBAAA.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
			this.BBAAA.BackColor = global::System.Drawing.SystemColors.Menu;
			this.BBAAA.Controls.Add(this.progressLabel);
			this.BBAAA.Controls.Add(this.clearResult);
			this.BBAAA.Controls.Add(this.exportBtn);
			this.BBAAA.Controls.Add(this.start);
			this.BBAAA.Controls.Add(this.progressBar);
			this.BBAAA.Location = new global::System.Drawing.Point(231, 271);
			this.BBAAA.Name = "panel4";
			this.BBAAA.Size = new global::System.Drawing.Size(1154, 35);
			this.BBAAA.TabIndex = 26;
			this.CBAA1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.fileToolStripMenuItem, this.settingsToolStripMenuItem, this.licenseToolStripMenuItem, this.helpToolStripMenuItem });
			this.CBAA1.Location = new global::System.Drawing.Point(0, 0);
			this.CBAA1.Name = "menuStrip1";
			this.CBAA1.Size = new global::System.Drawing.Size(1373, 24);
			this.CBAA1.TabIndex = 44;
			this.CBAA1.Text = "menuStrip1";
			this.fileToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.optionsToolStripMenuItem, this.exitToolStripMenuItem });
			this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
			this.fileToolStripMenuItem.Size = new global::System.Drawing.Size(37, 20);
			this.fileToolStripMenuItem.Text = "File";
			this.optionsToolStripMenuItem.Name = "optionsToolStripMenuItem";
			this.optionsToolStripMenuItem.Size = new global::System.Drawing.Size(116, 22);
			this.optionsToolStripMenuItem.Text = "Options";
			this.optionsToolStripMenuItem.Click += new global::System.EventHandler(this.optionsToolStripMenuItem_Click);
			this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
			this.exitToolStripMenuItem.Size = new global::System.Drawing.Size(116, 22);
			this.exitToolStripMenuItem.Text = "Exit";
			this.exitToolStripMenuItem.Click += new global::System.EventHandler(this.exitToolStripMenuItem_Click);
			this.settingsToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.optionsToolStripMenuItem1 });
			this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
			this.settingsToolStripMenuItem.Size = new global::System.Drawing.Size(61, 20);
			this.settingsToolStripMenuItem.Text = "Settings";
			this.optionsToolStripMenuItem1.Name = "optionsToolStripMenuItem1";
			this.optionsToolStripMenuItem1.Size = new global::System.Drawing.Size(116, 22);
			this.optionsToolStripMenuItem1.Text = "Options";
			this.optionsToolStripMenuItem1.Click += new global::System.EventHandler(this.optionsToolStripMenuItem1_Click);
			this.licenseToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.getToolStripMenuItem, this.validateToolStripMenuItem });
			this.licenseToolStripMenuItem.Name = "licenseToolStripMenuItem";
			this.licenseToolStripMenuItem.Size = new global::System.Drawing.Size(58, 20);
			this.licenseToolStripMenuItem.Text = "License";
			this.getToolStripMenuItem.Name = "getToolStripMenuItem";
			this.getToolStripMenuItem.Size = new global::System.Drawing.Size(152, 22);
			this.getToolStripMenuItem.Text = "Get";
			this.getToolStripMenuItem.Click += new global::System.EventHandler(this.B3AAA);
			this.validateToolStripMenuItem.Name = "validateToolStripMenuItem";
			this.validateToolStripMenuItem.Size = new global::System.Drawing.Size(152, 22);
			this.validateToolStripMenuItem.Text = "Validate";
			this.validateToolStripMenuItem.Click += new global::System.EventHandler(this.validateToolStripMenuItem_Click);
			this.helpToolStripMenuItem.DropDownItems.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.aboutToolStripMenuItem, this.watchVideoGdeuiToolStripMenuItem, this.supportToolStripMenuItem, this.BEAAA, this.longPathToolToolStripMenuItem, this.fileToolsToolStripMenuItem, this.toolStripMenuItem2, this.downloadLatestVersionToolStripMenuItem });
			this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
			this.helpToolStripMenuItem.Size = new global::System.Drawing.Size(44, 20);
			this.helpToolStripMenuItem.Text = "Help";
			this.aboutToolStripMenuItem.Name = "aboutToolStripMenuItem";
			this.aboutToolStripMenuItem.Size = new global::System.Drawing.Size(215, 22);
			this.aboutToolStripMenuItem.Text = "About";
			this.aboutToolStripMenuItem.Click += new global::System.EventHandler(this.aboutToolStripMenuItem_Click);
			this.watchVideoGdeuiToolStripMenuItem.Name = "watchVideoGdeuiToolStripMenuItem";
			this.watchVideoGdeuiToolStripMenuItem.Size = new global::System.Drawing.Size(215, 22);
			this.watchVideoGdeuiToolStripMenuItem.Text = "Watch Video Guide";
			this.watchVideoGdeuiToolStripMenuItem.Click += new global::System.EventHandler(this.watchVideoGdeuiToolStripMenuItem_Click);
			this.supportToolStripMenuItem.Name = "supportToolStripMenuItem";
			this.supportToolStripMenuItem.Size = new global::System.Drawing.Size(215, 22);
			this.supportToolStripMenuItem.Text = "Contact Technical Support";
			this.supportToolStripMenuItem.Click += new global::System.EventHandler(this.supportToolStripMenuItem_Click);
			this.BEAAA.Name = "toolStripMenuItem1";
			this.BEAAA.Size = new global::System.Drawing.Size(212, 6);
			this.longPathToolToolStripMenuItem.Name = "longPathToolToolStripMenuItem";
			this.longPathToolToolStripMenuItem.Size = new global::System.Drawing.Size(215, 22);
			this.longPathToolToolStripMenuItem.Text = "Long Path Tool";
			this.longPathToolToolStripMenuItem.Click += new global::System.EventHandler(this.longPathToolToolStripMenuItem_Click);
			this.fileToolsToolStripMenuItem.Name = "fileToolsToolStripMenuItem";
			this.fileToolsToolStripMenuItem.Size = new global::System.Drawing.Size(215, 22);
			this.fileToolsToolStripMenuItem.Text = "File Tools";
			this.fileToolsToolStripMenuItem.Click += new global::System.EventHandler(this.C5AA1);
			this.statusStrip2.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.filesScannedLabel, this.BDAAA, this.CDAA1, this.selectDetail, this.status, this.statusLabel });
			this.statusStrip2.LayoutStyle = global::System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
			this.statusStrip2.Location = new global::System.Drawing.Point(0, 792);
			this.statusStrip2.Name = "statusStrip2";
			this.statusStrip2.Size = new global::System.Drawing.Size(1373, 24);
			this.statusStrip2.TabIndex = 45;
			this.statusStrip2.Text = "statusStrip2";
			this.filesScannedLabel.BorderSides = global::System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			this.filesScannedLabel.Name = "filesScannedLabel";
			this.filesScannedLabel.Size = new global::System.Drawing.Size(85, 19);
			this.filesScannedLabel.Text = "Files Scanned:";
			this.BDAAA.Name = "FilesScannedValueLabel";
			this.BDAAA.Size = new global::System.Drawing.Size(13, 19);
			this.BDAAA.Text = "0";
			this.CDAA1.Name = "toolStripStatusLabel1";
			this.CDAA1.Size = new global::System.Drawing.Size(80, 19);
			this.CDAA1.Text = "Files Selected:";
			this.selectDetail.Name = "selectDetail";
			this.selectDetail.Size = new global::System.Drawing.Size(13, 19);
			this.selectDetail.Text = "0";
			this.status.BorderSides = global::System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
			this.status.Name = "status";
			this.status.Size = new global::System.Drawing.Size(49, 19);
			this.status.Text = "Status: ";
			this.statusLabel.Margin = new global::System.Windows.Forms.Padding(-5, 3, 0, 2);
			this.statusLabel.Name = "statusLabel";
			this.statusLabel.Overflow = global::System.Windows.Forms.ToolStripItemOverflow.Never;
			this.statusLabel.Size = new global::System.Drawing.Size(48, 19);
			this.statusLabel.Spring = true;
			this.statusLabel.Text = "Waiting";
			this.timer_0.Tick += new global::System.EventHandler(this.timer_0_Tick);
			this.BCAAA.Tick += new global::System.EventHandler(this.BCAAA_Tick);
			this.waitingPic.BackColor = global::System.Drawing.Color.Transparent;
			this.waitingPic.Location = new global::System.Drawing.Point(469, 483);
			this.waitingPic.Name = "waitingPic";
			this.waitingPic.Size = new global::System.Drawing.Size(100, 108);
			this.waitingPic.TabIndex = 46;
			this.waitingPic.TabStop = false;
			this.button1.Location = new global::System.Drawing.Point(56, 33);
			this.button1.Name = "button1";
			this.button1.Size = new global::System.Drawing.Size(109, 30);
			this.button1.TabIndex = 12;
			this.button1.Text = "Browse ...";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new global::System.EventHandler(this.button1_Click);
			this.minsizeBox.Location = new global::System.Drawing.Point(17, 56);
			this.minsizeBox.Name = "minsizeBox";
			this.minsizeBox.Size = new global::System.Drawing.Size(120, 20);
			this.minsizeBox.TabIndex = 47;
			this.maxsizeBox.Location = new global::System.Drawing.Point(17, 120);
			this.maxsizeBox.Name = "maxsizeBox";
			this.maxsizeBox.Size = new global::System.Drawing.Size(120, 20);
			this.maxsizeBox.TabIndex = 48;
			this.groupBox1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this.groupBox1.Controls.Add(this.checkMinSize);
			this.groupBox1.Controls.Add(this.maxsizeBox);
			this.groupBox1.Controls.Add(this.checkMaxSize);
			this.groupBox1.Controls.Add(this.minsizeBox);
			this.groupBox1.Controls.Add(this.minunitBox);
			this.groupBox1.Controls.Add(this.maxunitBox);
			this.groupBox1.Location = new global::System.Drawing.Point(1149, 113);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new global::System.Drawing.Size(211, 152);
			this.groupBox1.TabIndex = 49;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Files filters";
			this.includeFiltersBox.FormattingEnabled = true;
			this.includeFiltersBox.Items.AddRange(new object[] { "*.MDB;*.ADP;*.MDA;*.MDE;*.ADE;*.XL;*.XLA;*.XLS*;*.XLT;*.XLM;*.XLC;*.XLW;*.PPS;*.PPT*;*.DOC*;*.WRI", "*.M4A;*.MP4;*.M4P;*.AAC;*.AIFF;*.APE;*.AU;*.FLAC;*.MID;*.MP3;*.OGG;*.RAW;*.WAV;*.WMA", "*.BMP;*.GIF;*.ICO;*.JNG;*.JPG;*.JPEG;*.JPE;*.JP2;*.JPC;*.J2K;*.PNG;*.TIF;*.TIFF;*.EPS;*.CLP;*.CRW;*.CR2;*.DCX;*.EXR;*.KDC;*.PCX;*.PSD;*.RAW;*.SFW;*.WMF", "*.TXT;*.RTF", "*.ASP;*.CSS;*.HTML;*.HTM;*.PHP;*.XHTML;*.JS", "*.3GP;*.SWF;*.FLA;*.FLV;*.MKV;*.MPEG;*.MPG;*.M1V;*.MP2;*.MPA;*.MPE;*.MOV;*.AVI;*.WMV;*.DIVX" });
			this.includeFiltersBox.Location = new global::System.Drawing.Point(346, 66);
			this.includeFiltersBox.Name = "includeFiltersBox";
			this.includeFiltersBox.Size = new global::System.Drawing.Size(355, 21);
			this.includeFiltersBox.TabIndex = 50;
			this.excludeFiltersBox.FormattingEnabled = true;
			this.excludeFiltersBox.Items.AddRange(new object[] { "*.MDB;*.ADP;*.MDA;*.MDE;*.ADE;*.XL;*.XLA;*.XLS*;*.XLT;*.XLM;*.XLC;*.XLW;*.PPS;*.PPT*;*.DOC*;*.WRI", "*.M4A;*.MP4;*.M4P;*.AAC;*.AIFF;*.APE;*.AU;*.FLAC;*.MID;*.MP3;*.OGG;*.RAW;*.WAV;*.WMA", "*.BMP;*.GIF;*.ICO;*.JNG;*.JPG;*.JPEG;*.JPE;*.JP2;*.JPC;*.J2K;*.PNG;*.TIF;*.TIFF;*.EPS;*.CLP;*.CRW;*.CR2;*.DCX;*.EXR;*.KDC;*.PCX;*.PSD;*.RAW;*.SFW;*.WMF", "*.TXT;*.RTF", "*.ASP;*.CSS;*.HTML;*.HTM;*.PHP;*.XHTML;*.JS", "*.3GP;*.SWF;*.FLA;*.FLV;*.MKV;*.MPEG;*.MPG;*.M1V;*.MP2;*.MPA;*.MPE;*.MOV;*.AVI;*.WMV;*.DIVX" });
			this.excludeFiltersBox.Location = new global::System.Drawing.Point(722, 66);
			this.excludeFiltersBox.Name = "excludeFiltersBox";
			this.excludeFiltersBox.Size = new global::System.Drawing.Size(355, 21);
			this.excludeFiltersBox.TabIndex = 51;
			this.CEAA1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
			this.CEAA1.Location = new global::System.Drawing.Point(1163, 26);
			this.CEAA1.Name = "buttonVideoGuide";
			this.CEAA1.Size = new global::System.Drawing.Size(204, 49);
			this.CEAA1.TabIndex = 52;
			this.CEAA1.Text = "Watch Video Guide";
			this.CEAA1.UseVisualStyleBackColor = true;
			this.CEAA1.Click += new global::System.EventHandler(this.CEAA1_Click);
			this.toolStripMenuItem2.Name = "toolStripMenuItem2";
			this.toolStripMenuItem2.Size = new global::System.Drawing.Size(212, 6);
			this.downloadLatestVersionToolStripMenuItem.Name = "downloadLatestVersionToolStripMenuItem";
			this.downloadLatestVersionToolStripMenuItem.Size = new global::System.Drawing.Size(215, 22);
			this.downloadLatestVersionToolStripMenuItem.Text = "Download Latest Version";
			this.downloadLatestVersionToolStripMenuItem.Click += new global::System.EventHandler(this.downloadLatestVersionToolStripMenuItem_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(1373, 816);
			base.Controls.Add(this.CEAA1);
			base.Controls.Add(this.excludeFiltersBox);
			base.Controls.Add(this.includeFiltersBox);
			base.Controls.Add(this.groupBox1);
			base.Controls.Add(this.waitingPic);
			base.Controls.Add(this.statusStrip2);
			base.Controls.Add(this.button1);
			base.Controls.Add(this.panel2);
			base.Controls.Add(this.treeView1);
			base.Controls.Add(this.listView1);
			base.Controls.Add(this.CBAA1);
			base.Controls.Add(this.B8AAA);
			base.Controls.Add(this.BBAAA);
			base.Controls.Add(this.clear);
			base.Controls.Add(this.remove);
			base.Controls.Add(this.C7AA1);
			base.Controls.Add(this.exTypeChoose);
			base.Controls.Add(this.inTypeChoose);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.label2);
			base.HelpButton = true;
			base.ImeMode = global::System.Windows.Forms.ImeMode.HangulFull;
			base.MainMenuStrip = this.CBAA1;
			this.MinimumSize = new global::System.Drawing.Size(320, 220);
			base.Name = "Form1";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Duplicate Files Deleter";
			base.FormClosing += new global::System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
			base.Load += new global::System.EventHandler(this.Form1_Load);
			base.SizeChanged += new global::System.EventHandler(this.C0AA1);
			this.B8AAA.ResumeLayout(false);
			this.C8AA1.ResumeLayout(false);
			this.exclude.ResumeLayout(false);
			this.CCAA1.ResumeLayout(false);
			this.panel2.ResumeLayout(false);
			this.panel5.ResumeLayout(false);
			this.panel5.PerformLayout();
			this.BBAAA.ResumeLayout(false);
			this.BBAAA.PerformLayout();
			this.CBAA1.ResumeLayout(false);
			this.CBAA1.PerformLayout();
			this.statusStrip2.ResumeLayout(false);
			this.statusStrip2.PerformLayout();
			((global::System.ComponentModel.ISupportInitialize)this.waitingPic).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.minsizeBox).EndInit();
			((global::System.ComponentModel.ISupportInitialize)this.maxsizeBox).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000093 RID: 147
		private global::System.ComponentModel.IContainer B7AAA;

		// Token: 0x04000094 RID: 148
		private global::System.Windows.Forms.Button C7AA1;

		// Token: 0x04000095 RID: 149
		private global::System.Windows.Forms.Button remove;

		// Token: 0x04000096 RID: 150
		private global::System.Windows.Forms.Button clear;

		// Token: 0x04000097 RID: 151
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000098 RID: 152
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000099 RID: 153
		private global::System.Windows.Forms.Button inTypeChoose;

		// Token: 0x0400009A RID: 154
		private global::System.Windows.Forms.Button exTypeChoose;

		// Token: 0x0400009B RID: 155
		private global::System.Windows.Forms.CheckBox checkMinSize;

		// Token: 0x0400009C RID: 156
		private global::System.Windows.Forms.CheckBox checkMaxSize;

		// Token: 0x0400009D RID: 157
		private global::System.Windows.Forms.ComboBox minunitBox;

		// Token: 0x0400009E RID: 158
		private global::System.Windows.Forms.ComboBox maxunitBox;

		// Token: 0x0400009F RID: 159
		private global::System.Windows.Forms.TabControl B8AAA;

		// Token: 0x040000A0 RID: 160
		private global::System.Windows.Forms.TabPage C8AA1;

		// Token: 0x040000A1 RID: 161
		private global::System.Windows.Forms.TabPage exclude;

		// Token: 0x040000A2 RID: 162
		private global::DuplicateFilesDeleter.Form1.Class0 listView1;

		// Token: 0x040000A3 RID: 163
		private global::System.Windows.Forms.ColumnHeader columnHeader_0;

		// Token: 0x040000A4 RID: 164
		private global::System.Windows.Forms.ColumnHeader columnHeader_1;

		// Token: 0x040000A5 RID: 165
		private global::System.Windows.Forms.ColumnHeader columnHeader_2;

		// Token: 0x040000A6 RID: 166
		private global::System.Windows.Forms.ColumnHeader columnHeader_3;

		// Token: 0x040000A7 RID: 167
		private global::System.Windows.Forms.ColumnHeader columnHeader_4;

		// Token: 0x040000A8 RID: 168
		private global::System.Windows.Forms.Panel panel2;

		// Token: 0x040000A9 RID: 169
		private global::System.Windows.Forms.Panel panel5;

		// Token: 0x040000AA RID: 170
		private global::System.Windows.Forms.Button deselectBtn;

		// Token: 0x040000AB RID: 171
		private global::System.Windows.Forms.Button B9AAA;

		// Token: 0x040000AC RID: 172
		private global::System.Windows.Forms.Button C9AA1;

		// Token: 0x040000AD RID: 173
		private global::System.Windows.Forms.Button renameBtn;

		// Token: 0x040000AE RID: 174
		private global::System.Windows.Forms.Button autoBtn;

		// Token: 0x040000AF RID: 175
		private global::System.Windows.Forms.Button exportBtn;

		// Token: 0x040000B0 RID: 176
		private global::System.Windows.Forms.TreeView treeView1;

		// Token: 0x040000B1 RID: 177
		private global::System.Windows.Forms.ListBox includeList;

		// Token: 0x040000B2 RID: 178
		private global::System.Windows.Forms.ListBox excludeList;

		// Token: 0x040000B3 RID: 179
		private global::System.Windows.Forms.ProgressBar progressBar;

		// Token: 0x040000B4 RID: 180
		private global::System.Windows.Forms.Button start;

		// Token: 0x040000B5 RID: 181
		private global::System.Windows.Forms.Button clearResult;

		// Token: 0x040000B6 RID: 182
		private global::System.Windows.Forms.Label progressLabel;

		// Token: 0x040000B7 RID: 183
		private global::System.Windows.Forms.Panel BBAAA;

		// Token: 0x040000B8 RID: 184
		private global::System.Windows.Forms.MenuStrip CBAA1;

		// Token: 0x040000B9 RID: 185
		private global::System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;

		// Token: 0x040000BA RID: 186
		private global::System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;

		// Token: 0x040000BB RID: 187
		private global::System.Windows.Forms.ToolStripMenuItem licenseToolStripMenuItem;

		// Token: 0x040000BC RID: 188
		private global::System.Windows.Forms.ToolStripMenuItem getToolStripMenuItem;

		// Token: 0x040000BD RID: 189
		private global::System.Windows.Forms.ToolStripMenuItem validateToolStripMenuItem;

		// Token: 0x040000BE RID: 190
		private global::System.Windows.Forms.StatusStrip statusStrip2;

		// Token: 0x040000BF RID: 191
		private global::System.Windows.Forms.ToolStripStatusLabel filesScannedLabel;

		// Token: 0x040000C0 RID: 192
		private global::System.Windows.Forms.ToolStripStatusLabel status;

		// Token: 0x040000C1 RID: 193
		private global::System.Windows.Forms.ToolStripStatusLabel statusLabel;

		// Token: 0x040000C2 RID: 194
		private global::System.Windows.Forms.Timer timer_0;

		// Token: 0x040000C3 RID: 195
		private global::System.Windows.Forms.Timer BCAAA;

		// Token: 0x040000C4 RID: 196
		private global::System.Windows.Forms.ContextMenuStrip CCAA1;

		// Token: 0x040000C5 RID: 197
		private global::System.Windows.Forms.ToolStripMenuItem openFile;

		// Token: 0x040000C6 RID: 198
		private global::System.Windows.Forms.ToolStripMenuItem openFileInFolder;

		// Token: 0x040000C7 RID: 199
		private global::System.Windows.Forms.PictureBox waitingPic;

		// Token: 0x040000C8 RID: 200
		private global::System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;

		// Token: 0x040000C9 RID: 201
		private global::System.Windows.Forms.ToolStripMenuItem aboutToolStripMenuItem;

		// Token: 0x040000CA RID: 202
		private global::System.Windows.Forms.ToolStripMenuItem supportToolStripMenuItem;

		// Token: 0x040000CB RID: 203
		private global::System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem;

		// Token: 0x040000CC RID: 204
		private global::System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;

		// Token: 0x040000CD RID: 205
		private global::System.Windows.Forms.ToolStripMenuItem optionsToolStripMenuItem1;

		// Token: 0x040000CE RID: 206
		private global::System.Windows.Forms.Button button1;

		// Token: 0x040000CF RID: 207
		private global::System.Windows.Forms.ToolStripStatusLabel BDAAA;

		// Token: 0x040000D0 RID: 208
		private global::System.Windows.Forms.ToolStripStatusLabel CDAA1;

		// Token: 0x040000D1 RID: 209
		private global::System.Windows.Forms.ToolStripStatusLabel selectDetail;

		// Token: 0x040000D2 RID: 210
		private global::System.Windows.Forms.NumericUpDown minsizeBox;

		// Token: 0x040000D3 RID: 211
		private global::System.Windows.Forms.NumericUpDown maxsizeBox;

		// Token: 0x040000D4 RID: 212
		private global::System.Windows.Forms.GroupBox groupBox1;

		// Token: 0x040000D5 RID: 213
		private global::System.Windows.Forms.ComboBox includeFiltersBox;

		// Token: 0x040000D6 RID: 214
		private global::System.Windows.Forms.ComboBox excludeFiltersBox;

		// Token: 0x040000D7 RID: 215
		private global::System.Windows.Forms.ToolStripMenuItem longPathToolToolStripMenuItem;

		// Token: 0x040000D8 RID: 216
		private global::System.Windows.Forms.Label labelTrialVersion;

		// Token: 0x040000D9 RID: 217
		private global::System.Windows.Forms.Button buttonBuyFullVersion;

		// Token: 0x040000DA RID: 218
		private global::System.Windows.Forms.ToolStripMenuItem fileToolsToolStripMenuItem;

		// Token: 0x040000DB RID: 219
		private global::System.Windows.Forms.ToolStripSeparator BEAAA;

		// Token: 0x040000DC RID: 220
		private global::System.Windows.Forms.Button CEAA1;

		// Token: 0x040000DD RID: 221
		private global::System.Windows.Forms.ToolStripMenuItem watchVideoGdeuiToolStripMenuItem;

		// Token: 0x040000DE RID: 222
		private global::System.Windows.Forms.ToolStripSeparator toolStripMenuItem2;

		// Token: 0x040000DF RID: 223
		private global::System.Windows.Forms.ToolStripMenuItem downloadLatestVersionToolStripMenuItem;
	}
}
