namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001B RID: 27
	public partial class SettingForm : global::System.Windows.Forms.Form
	{
		// Token: 0x0600015B RID: 347 RVA: 0x000029EC File Offset: 0x00000BEC
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000A280 File Offset: 0x00008480
		private void InitializeComponent()
		{
			this.tab = new global::System.Windows.Forms.TabControl();
			this.tabPage1 = new global::System.Windows.Forms.TabPage();
			this.rmEmptyFoldersChk = new global::System.Windows.Forms.CheckBox();
			this.hiddenChk = new global::System.Windows.Forms.CheckBox();
			this.scanRecycleChk = new global::System.Windows.Forms.CheckBox();
			this.scanSubdirsChk = new global::System.Windows.Forms.CheckBox();
			this.skipZerofilesChk = new global::System.Windows.Forms.CheckBox();
			this.skipCompfilesChk = new global::System.Windows.Forms.CheckBox();
			this.protectSysfolderChk = new global::System.Windows.Forms.CheckBox();
			this.protectSysfileChk = new global::System.Windows.Forms.CheckBox();
			this.skipTempChk = new global::System.Windows.Forms.CheckBox();
			this.masterModeChk = new global::System.Windows.Forms.CheckBox();
			this.B1AAA = new global::System.Windows.Forms.CheckBox();
			this.C1AA1 = new global::System.Windows.Forms.CheckBox();
			this.filenameChk = new global::System.Windows.Forms.CheckBox();
			this.musicTagsChk = new global::System.Windows.Forms.RadioButton();
			this.fastScanChk = new global::System.Windows.Forms.RadioButton();
			this.md5Chk = new global::System.Windows.Forms.RadioButton();
			this.tabPage2 = new global::System.Windows.Forms.TabPage();
			this.disableWarningChk = new global::System.Windows.Forms.CheckBox();
			this.showTipsChk = new global::System.Windows.Forms.CheckBox();
			this.B0AAA = new global::System.Windows.Forms.TabPage();
			this.logEventsGroup = new global::System.Windows.Forms.GroupBox();
			this.checkBox26 = new global::System.Windows.Forms.CheckBox();
			this.checkBox25 = new global::System.Windows.Forms.CheckBox();
			this.checkBox24 = new global::System.Windows.Forms.CheckBox();
			this.checkBox23 = new global::System.Windows.Forms.CheckBox();
			this.checkBox22 = new global::System.Windows.Forms.CheckBox();
			this.checkBox21 = new global::System.Windows.Forms.CheckBox();
			this.B2AAA = new global::System.Windows.Forms.CheckBox();
			this.loggingChk = new global::System.Windows.Forms.CheckBox();
			this.C2AA1 = new global::System.Windows.Forms.GroupBox();
			this.days = new global::System.Windows.Forms.TextBox();
			this.label2 = new global::System.Windows.Forms.Label();
			this.browseBtn = new global::System.Windows.Forms.Button();
			this.logDirectory = new global::System.Windows.Forms.TextBox();
			this.autoDeletLogChk = new global::System.Windows.Forms.CheckBox();
			this.C0AA1 = new global::System.Windows.Forms.TabPage();
			this.musicBitrateChk = new global::System.Windows.Forms.CheckBox();
			this.musicDurationChk = new global::System.Windows.Forms.CheckBox();
			this.musicGenreChk = new global::System.Windows.Forms.CheckBox();
			this.B3AAA = new global::System.Windows.Forms.CheckBox();
			this.C3AA1 = new global::System.Windows.Forms.CheckBox();
			this.musicAlbumChk = new global::System.Windows.Forms.CheckBox();
			this.musicArtistChk = new global::System.Windows.Forms.CheckBox();
			this.musicTitleChk = new global::System.Windows.Forms.CheckBox();
			this.defaultBtn = new global::System.Windows.Forms.Button();
			this.button2 = new global::System.Windows.Forms.Button();
			this.button3 = new global::System.Windows.Forms.Button();
			this.maxGuiChk = new global::System.Windows.Forms.CheckBox();
			this.updateWhenStartChk = new global::System.Windows.Forms.CheckBox();
			this.saveStateWhenStartChk = new global::System.Windows.Forms.CheckBox();
			this.tab.SuspendLayout();
			this.tabPage1.SuspendLayout();
			this.tabPage2.SuspendLayout();
			this.B0AAA.SuspendLayout();
			this.logEventsGroup.SuspendLayout();
			this.C2AA1.SuspendLayout();
			this.C0AA1.SuspendLayout();
			base.SuspendLayout();
			this.tab.Controls.Add(this.tabPage1);
			this.tab.Controls.Add(this.tabPage2);
			this.tab.Controls.Add(this.B0AAA);
			this.tab.Controls.Add(this.C0AA1);
			this.tab.Location = new global::System.Drawing.Point(12, 13);
			this.tab.Name = "tab";
			this.tab.SelectedIndex = 0;
			this.tab.Size = new global::System.Drawing.Size(449, 353);
			this.tab.TabIndex = 0;
			this.tabPage1.Controls.Add(this.rmEmptyFoldersChk);
			this.tabPage1.Controls.Add(this.hiddenChk);
			this.tabPage1.Controls.Add(this.masterModeChk);
			this.tabPage1.Controls.Add(this.scanRecycleChk);
			this.tabPage1.Controls.Add(this.B1AAA);
			this.tabPage1.Controls.Add(this.scanSubdirsChk);
			this.tabPage1.Controls.Add(this.C1AA1);
			this.tabPage1.Controls.Add(this.skipZerofilesChk);
			this.tabPage1.Controls.Add(this.filenameChk);
			this.tabPage1.Controls.Add(this.skipCompfilesChk);
			this.tabPage1.Controls.Add(this.musicTagsChk);
			this.tabPage1.Controls.Add(this.protectSysfolderChk);
			this.tabPage1.Controls.Add(this.fastScanChk);
			this.tabPage1.Controls.Add(this.protectSysfileChk);
			this.tabPage1.Controls.Add(this.skipTempChk);
			this.tabPage1.Controls.Add(this.md5Chk);
			this.tabPage1.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage1.Size = new global::System.Drawing.Size(441, 327);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "File Search";
			this.tabPage1.UseVisualStyleBackColor = true;
			this.rmEmptyFoldersChk.AutoSize = true;
			this.rmEmptyFoldersChk.Location = new global::System.Drawing.Point(32, 133);
			this.rmEmptyFoldersChk.Name = "rmEmptyFoldersChk";
			this.rmEmptyFoldersChk.Size = new global::System.Drawing.Size(135, 17);
			this.rmEmptyFoldersChk.TabIndex = 8;
			this.rmEmptyFoldersChk.Text = "Remove Empty Folders";
			this.rmEmptyFoldersChk.UseVisualStyleBackColor = true;
			this.hiddenChk.AutoSize = true;
			this.hiddenChk.Location = new global::System.Drawing.Point(32, 108);
			this.hiddenChk.Name = "hiddenChk";
			this.hiddenChk.Size = new global::System.Drawing.Size(134, 17);
			this.hiddenChk.TabIndex = 7;
			this.hiddenChk.Text = "Include Hidder Objects";
			this.hiddenChk.UseVisualStyleBackColor = true;
			this.scanRecycleChk.AutoSize = true;
			this.scanRecycleChk.Checked = true;
			this.scanRecycleChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.scanRecycleChk.Location = new global::System.Drawing.Point(32, 83);
			this.scanRecycleChk.Name = "scanRecycleChk";
			this.scanRecycleChk.Size = new global::System.Drawing.Size(152, 17);
			this.scanRecycleChk.TabIndex = 6;
			this.scanRecycleChk.Text = "Do NOT scan Recycle Bin";
			this.scanRecycleChk.UseVisualStyleBackColor = true;
			this.scanSubdirsChk.AutoSize = true;
			this.scanSubdirsChk.Checked = true;
			this.scanSubdirsChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.scanSubdirsChk.Location = new global::System.Drawing.Point(224, 34);
			this.scanSubdirsChk.Name = "scanSubdirsChk";
			this.scanSubdirsChk.Size = new global::System.Drawing.Size(119, 17);
			this.scanSubdirsChk.TabIndex = 5;
			this.scanSubdirsChk.Text = "Scan subdirectories";
			this.scanSubdirsChk.UseVisualStyleBackColor = true;
			this.skipZerofilesChk.AutoSize = true;
			this.skipZerofilesChk.Checked = true;
			this.skipZerofilesChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.skipZerofilesChk.Location = new global::System.Drawing.Point(224, 88);
			this.skipZerofilesChk.Name = "skipZerofilesChk";
			this.skipZerofilesChk.Size = new global::System.Drawing.Size(119, 17);
			this.skipZerofilesChk.TabIndex = 4;
			this.skipZerofilesChk.Text = "Skip Zero-Size Files";
			this.skipZerofilesChk.UseVisualStyleBackColor = true;
			this.skipCompfilesChk.AutoSize = true;
			this.skipCompfilesChk.Location = new global::System.Drawing.Point(224, 61);
			this.skipCompfilesChk.Name = "skipCompfilesChk";
			this.skipCompfilesChk.Size = new global::System.Drawing.Size(132, 17);
			this.skipCompfilesChk.TabIndex = 3;
			this.skipCompfilesChk.Text = "Skip Compressed Files";
			this.skipCompfilesChk.UseVisualStyleBackColor = true;
			this.protectSysfolderChk.AutoSize = true;
			this.protectSysfolderChk.Checked = true;
			this.protectSysfolderChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.protectSysfolderChk.Location = new global::System.Drawing.Point(32, 59);
			this.protectSysfolderChk.Name = "protectSysfolderChk";
			this.protectSysfolderChk.Size = new global::System.Drawing.Size(134, 17);
			this.protectSysfolderChk.TabIndex = 2;
			this.protectSysfolderChk.Text = "Protect System Folders";
			this.protectSysfolderChk.UseVisualStyleBackColor = true;
			this.protectSysfileChk.AutoSize = true;
			this.protectSysfileChk.Checked = true;
			this.protectSysfileChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.protectSysfileChk.Location = new global::System.Drawing.Point(32, 34);
			this.protectSysfileChk.Name = "protectSysfileChk";
			this.protectSysfileChk.Size = new global::System.Drawing.Size(150, 17);
			this.protectSysfileChk.TabIndex = 1;
			this.protectSysfileChk.Text = "Protect Other System Files";
			this.protectSysfileChk.UseVisualStyleBackColor = true;
			this.skipTempChk.AutoSize = true;
			this.skipTempChk.Checked = true;
			this.skipTempChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.skipTempChk.Location = new global::System.Drawing.Point(224, 116);
			this.skipTempChk.Name = "skipTempChk";
			this.skipTempChk.Size = new global::System.Drawing.Size(124, 17);
			this.skipTempChk.TabIndex = 0;
			this.skipTempChk.Text = "Skip Temporary Files";
			this.skipTempChk.UseVisualStyleBackColor = true;
			this.masterModeChk.AutoSize = true;
			this.masterModeChk.Location = new global::System.Drawing.Point(224, 272);
			this.masterModeChk.Name = "masterModeChk";
			this.masterModeChk.Size = new global::System.Drawing.Size(121, 17);
			this.masterModeChk.TabIndex = 7;
			this.masterModeChk.Text = "Master Select Mode";
			this.masterModeChk.UseVisualStyleBackColor = true;
			this.B1AAA.AutoSize = true;
			this.B1AAA.Enabled = false;
			this.B1AAA.Location = new global::System.Drawing.Point(224, 247);
			this.B1AAA.Name = "filesizeChk";
			this.B1AAA.Size = new global::System.Drawing.Size(103, 17);
			this.B1AAA.TabIndex = 6;
			this.B1AAA.Text = "Include File Size";
			this.B1AAA.UseVisualStyleBackColor = true;
			this.C1AA1.AutoSize = true;
			this.C1AA1.Checked = true;
			this.C1AA1.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.C1AA1.Enabled = false;
			this.C1AA1.Location = new global::System.Drawing.Point(224, 222);
			this.C1AA1.Name = "extensionChk";
			this.C1AA1.Size = new global::System.Drawing.Size(110, 17);
			this.C1AA1.TabIndex = 5;
			this.C1AA1.Text = "Include Extension";
			this.C1AA1.UseVisualStyleBackColor = true;
			this.filenameChk.AutoSize = true;
			this.filenameChk.Location = new global::System.Drawing.Point(224, 197);
			this.filenameChk.Name = "filenameChk";
			this.filenameChk.Size = new global::System.Drawing.Size(106, 17);
			this.filenameChk.TabIndex = 4;
			this.filenameChk.Text = "Include Filename";
			this.filenameChk.UseVisualStyleBackColor = true;
			this.musicTagsChk.AutoSize = true;
			this.musicTagsChk.Location = new global::System.Drawing.Point(32, 247);
			this.musicTagsChk.Name = "musicTagsChk";
			this.musicTagsChk.Size = new global::System.Drawing.Size(125, 17);
			this.musicTagsChk.TabIndex = 3;
			this.musicTagsChk.Text = "Compare Music Tags";
			this.musicTagsChk.UseVisualStyleBackColor = true;
			this.musicTagsChk.CheckedChanged += new global::System.EventHandler(this.musicTagsChk_CheckedChanged);
			this.fastScanChk.AutoSize = true;
			this.fastScanChk.Location = new global::System.Drawing.Point(32, 222);
			this.fastScanChk.Name = "fastScanChk";
			this.fastScanChk.Size = new global::System.Drawing.Size(143, 17);
			this.fastScanChk.TabIndex = 2;
			this.fastScanChk.Text = "Filename Only (fast scan)";
			this.fastScanChk.UseVisualStyleBackColor = true;
			this.fastScanChk.CheckedChanged += new global::System.EventHandler(this.fastScanChk_CheckedChanged);
			this.md5Chk.AutoSize = true;
			this.md5Chk.Checked = true;
			this.md5Chk.Location = new global::System.Drawing.Point(32, 197);
			this.md5Chk.Name = "md5Chk";
			this.md5Chk.Size = new global::System.Drawing.Size(149, 17);
			this.md5Chk.TabIndex = 0;
			this.md5Chk.TabStop = true;
			this.md5Chk.Text = "MD5 Checksum + FileSize";
			this.md5Chk.UseVisualStyleBackColor = true;
			this.md5Chk.CheckedChanged += new global::System.EventHandler(this.CAAA1);
			this.tabPage2.Controls.Add(this.maxGuiChk);
			this.tabPage2.Controls.Add(this.updateWhenStartChk);
			this.tabPage2.Controls.Add(this.saveStateWhenStartChk);
			this.tabPage2.Controls.Add(this.disableWarningChk);
			this.tabPage2.Controls.Add(this.showTipsChk);
			this.tabPage2.Location = new global::System.Drawing.Point(4, 22);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Padding = new global::System.Windows.Forms.Padding(3);
			this.tabPage2.Size = new global::System.Drawing.Size(441, 327);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Preference";
			this.tabPage2.UseVisualStyleBackColor = true;
			this.disableWarningChk.AutoSize = true;
			this.disableWarningChk.Checked = true;
			this.disableWarningChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.disableWarningChk.Location = new global::System.Drawing.Point(23, 55);
			this.disableWarningChk.Name = "disableWarningChk";
			this.disableWarningChk.Size = new global::System.Drawing.Size(258, 17);
			this.disableWarningChk.TabIndex = 4;
			this.disableWarningChk.Text = "Disable Warning Message for Wildcard Searches";
			this.disableWarningChk.UseVisualStyleBackColor = true;
			this.showTipsChk.AutoSize = true;
			this.showTipsChk.Checked = true;
			this.showTipsChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.showTipsChk.Location = new global::System.Drawing.Point(23, 30);
			this.showTipsChk.Name = "showTipsChk";
			this.showTipsChk.Size = new global::System.Drawing.Size(168, 17);
			this.showTipsChk.TabIndex = 3;
			this.showTipsChk.Text = "Show Quick Tips after Startup";
			this.showTipsChk.UseVisualStyleBackColor = true;
			this.B0AAA.Controls.Add(this.logEventsGroup);
			this.B0AAA.Controls.Add(this.loggingChk);
			this.B0AAA.Controls.Add(this.C2AA1);
			this.B0AAA.Location = new global::System.Drawing.Point(4, 22);
			this.B0AAA.Name = "tabPage3";
			this.B0AAA.Padding = new global::System.Windows.Forms.Padding(3);
			this.B0AAA.Size = new global::System.Drawing.Size(441, 327);
			this.B0AAA.TabIndex = 2;
			this.B0AAA.Text = "Logging";
			this.B0AAA.UseVisualStyleBackColor = true;
			this.logEventsGroup.Controls.Add(this.checkBox26);
			this.logEventsGroup.Controls.Add(this.checkBox25);
			this.logEventsGroup.Controls.Add(this.checkBox24);
			this.logEventsGroup.Controls.Add(this.checkBox23);
			this.logEventsGroup.Controls.Add(this.checkBox22);
			this.logEventsGroup.Controls.Add(this.checkBox21);
			this.logEventsGroup.Controls.Add(this.B2AAA);
			this.logEventsGroup.Enabled = false;
			this.logEventsGroup.Location = new global::System.Drawing.Point(20, 64);
			this.logEventsGroup.Name = "logEventsGroup";
			this.logEventsGroup.Size = new global::System.Drawing.Size(400, 108);
			this.logEventsGroup.TabIndex = 2;
			this.logEventsGroup.TabStop = false;
			this.logEventsGroup.Text = "Log Events";
			this.checkBox26.AutoSize = true;
			this.checkBox26.Location = new global::System.Drawing.Point(271, 47);
			this.checkBox26.Name = "checkBox26";
			this.checkBox26.Size = new global::System.Drawing.Size(97, 17);
			this.checkBox26.TabIndex = 6;
			this.checkBox26.Text = "Folder Skipped";
			this.checkBox26.UseVisualStyleBackColor = true;
			this.checkBox25.AutoSize = true;
			this.checkBox25.Location = new global::System.Drawing.Point(271, 22);
			this.checkBox25.Name = "checkBox25";
			this.checkBox25.Size = new global::System.Drawing.Size(101, 17);
			this.checkBox25.TabIndex = 5;
			this.checkBox25.Text = "Folder Scanned";
			this.checkBox25.UseVisualStyleBackColor = true;
			this.checkBox24.AutoSize = true;
			this.checkBox24.Location = new global::System.Drawing.Point(143, 47);
			this.checkBox24.Name = "checkBox24";
			this.checkBox24.Size = new global::System.Drawing.Size(82, 17);
			this.checkBox24.TabIndex = 4;
			this.checkBox24.Text = "File Deleted";
			this.checkBox24.UseVisualStyleBackColor = true;
			this.checkBox23.AutoSize = true;
			this.checkBox23.Location = new global::System.Drawing.Point(143, 22);
			this.checkBox23.Name = "checkBox23";
			this.checkBox23.Size = new global::System.Drawing.Size(78, 17);
			this.checkBox23.TabIndex = 3;
			this.checkBox23.Text = "File Moved";
			this.checkBox23.UseVisualStyleBackColor = true;
			this.checkBox22.AutoSize = true;
			this.checkBox22.Location = new global::System.Drawing.Point(22, 72);
			this.checkBox22.Name = "checkBox22";
			this.checkBox22.Size = new global::System.Drawing.Size(91, 17);
			this.checkBox22.TabIndex = 2;
			this.checkBox22.Text = "File Renamed";
			this.checkBox22.UseVisualStyleBackColor = true;
			this.checkBox21.AutoSize = true;
			this.checkBox21.Location = new global::System.Drawing.Point(22, 47);
			this.checkBox21.Name = "checkBox21";
			this.checkBox21.Size = new global::System.Drawing.Size(78, 17);
			this.checkBox21.TabIndex = 1;
			this.checkBox21.Text = "File Skiped";
			this.checkBox21.UseVisualStyleBackColor = true;
			this.B2AAA.AutoSize = true;
			this.B2AAA.Location = new global::System.Drawing.Point(22, 22);
			this.B2AAA.Name = "checkBox20";
			this.B2AAA.Size = new global::System.Drawing.Size(75, 17);
			this.B2AAA.TabIndex = 0;
			this.B2AAA.Text = "File Found";
			this.B2AAA.UseVisualStyleBackColor = true;
			this.loggingChk.AutoSize = true;
			this.loggingChk.Location = new global::System.Drawing.Point(20, 25);
			this.loggingChk.Name = "loggingChk";
			this.loggingChk.Size = new global::System.Drawing.Size(96, 17);
			this.loggingChk.TabIndex = 0;
			this.loggingChk.Text = "Enable logging";
			this.loggingChk.UseVisualStyleBackColor = true;
			this.loggingChk.CheckedChanged += new global::System.EventHandler(this.loggingChk_CheckedChanged);
			this.C2AA1.Controls.Add(this.days);
			this.C2AA1.Controls.Add(this.label2);
			this.C2AA1.Controls.Add(this.browseBtn);
			this.C2AA1.Controls.Add(this.logDirectory);
			this.C2AA1.Controls.Add(this.autoDeletLogChk);
			this.C2AA1.Enabled = false;
			this.C2AA1.Location = new global::System.Drawing.Point(20, 191);
			this.C2AA1.Name = "logDirsGroup";
			this.C2AA1.Size = new global::System.Drawing.Size(400, 108);
			this.C2AA1.TabIndex = 1;
			this.C2AA1.TabStop = false;
			this.C2AA1.Text = "Log Directory";
			this.days.Location = new global::System.Drawing.Point(283, 73);
			this.days.Name = "days";
			this.days.Size = new global::System.Drawing.Size(35, 20);
			this.days.TabIndex = 7;
			this.days.KeyPress += new global::System.Windows.Forms.KeyPressEventHandler(this.days_KeyPress);
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(320, 76);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(29, 13);
			this.label2.TabIndex = 4;
			this.label2.Text = "days";
			this.browseBtn.Location = new global::System.Drawing.Point(349, 30);
			this.browseBtn.Name = "browseBtn";
			this.browseBtn.Size = new global::System.Drawing.Size(30, 25);
			this.browseBtn.TabIndex = 3;
			this.browseBtn.Text = "...";
			this.browseBtn.UseVisualStyleBackColor = true;
			this.browseBtn.Click += new global::System.EventHandler(this.browseBtn_Click);
			this.logDirectory.Location = new global::System.Drawing.Point(11, 33);
			this.logDirectory.Name = "logDirectory";
			this.logDirectory.Size = new global::System.Drawing.Size(368, 20);
			this.logDirectory.TabIndex = 2;
			this.autoDeletLogChk.AutoSize = true;
			this.autoDeletLogChk.Location = new global::System.Drawing.Point(11, 75);
			this.autoDeletLogChk.Name = "autoDeletLogChk";
			this.autoDeletLogChk.Size = new global::System.Drawing.Size(211, 17);
			this.autoDeletLogChk.TabIndex = 0;
			this.autoDeletLogChk.Text = "Automatically delete log files older than ";
			this.autoDeletLogChk.UseVisualStyleBackColor = true;
			this.C0AA1.Controls.Add(this.musicBitrateChk);
			this.C0AA1.Controls.Add(this.musicDurationChk);
			this.C0AA1.Controls.Add(this.musicGenreChk);
			this.C0AA1.Controls.Add(this.B3AAA);
			this.C0AA1.Controls.Add(this.C3AA1);
			this.C0AA1.Controls.Add(this.musicAlbumChk);
			this.C0AA1.Controls.Add(this.musicArtistChk);
			this.C0AA1.Controls.Add(this.musicTitleChk);
			this.C0AA1.Location = new global::System.Drawing.Point(4, 22);
			this.C0AA1.Name = "tabPage4";
			this.C0AA1.Padding = new global::System.Windows.Forms.Padding(3);
			this.C0AA1.Size = new global::System.Drawing.Size(441, 327);
			this.C0AA1.TabIndex = 3;
			this.C0AA1.Text = "Music Tags";
			this.C0AA1.UseVisualStyleBackColor = true;
			this.musicBitrateChk.AutoSize = true;
			this.musicBitrateChk.Enabled = false;
			this.musicBitrateChk.Location = new global::System.Drawing.Point(186, 110);
			this.musicBitrateChk.Name = "musicBitrateChk";
			this.musicBitrateChk.Size = new global::System.Drawing.Size(59, 17);
			this.musicBitrateChk.TabIndex = 8;
			this.musicBitrateChk.Text = "Bit rate";
			this.musicBitrateChk.UseVisualStyleBackColor = true;
			this.musicDurationChk.AutoSize = true;
			this.musicDurationChk.Enabled = false;
			this.musicDurationChk.Location = new global::System.Drawing.Point(186, 85);
			this.musicDurationChk.Name = "musicDurationChk";
			this.musicDurationChk.Size = new global::System.Drawing.Size(66, 17);
			this.musicDurationChk.TabIndex = 7;
			this.musicDurationChk.Text = "Duration";
			this.musicDurationChk.UseVisualStyleBackColor = true;
			this.musicGenreChk.AutoSize = true;
			this.musicGenreChk.Enabled = false;
			this.musicGenreChk.Location = new global::System.Drawing.Point(186, 60);
			this.musicGenreChk.Name = "musicGenreChk";
			this.musicGenreChk.Size = new global::System.Drawing.Size(55, 17);
			this.musicGenreChk.TabIndex = 6;
			this.musicGenreChk.Text = "Genre";
			this.musicGenreChk.UseVisualStyleBackColor = true;
			this.B3AAA.AutoSize = true;
			this.B3AAA.Enabled = false;
			this.B3AAA.Location = new global::System.Drawing.Point(186, 35);
			this.B3AAA.Name = "musicYearChk";
			this.B3AAA.Size = new global::System.Drawing.Size(48, 17);
			this.B3AAA.TabIndex = 5;
			this.B3AAA.Text = "Year";
			this.B3AAA.UseVisualStyleBackColor = true;
			this.C3AA1.AutoSize = true;
			this.C3AA1.Enabled = false;
			this.C3AA1.Location = new global::System.Drawing.Point(38, 110);
			this.C3AA1.Name = "musicTrackChk";
			this.C3AA1.Size = new global::System.Drawing.Size(54, 17);
			this.C3AA1.TabIndex = 4;
			this.C3AA1.Text = "Track";
			this.C3AA1.UseVisualStyleBackColor = true;
			this.musicAlbumChk.AutoSize = true;
			this.musicAlbumChk.Enabled = false;
			this.musicAlbumChk.Location = new global::System.Drawing.Point(38, 85);
			this.musicAlbumChk.Name = "musicAlbumChk";
			this.musicAlbumChk.Size = new global::System.Drawing.Size(55, 17);
			this.musicAlbumChk.TabIndex = 3;
			this.musicAlbumChk.Text = "Album";
			this.musicAlbumChk.UseVisualStyleBackColor = true;
			this.musicArtistChk.AutoSize = true;
			this.musicArtistChk.Enabled = false;
			this.musicArtistChk.Location = new global::System.Drawing.Point(38, 60);
			this.musicArtistChk.Name = "musicArtistChk";
			this.musicArtistChk.Size = new global::System.Drawing.Size(49, 17);
			this.musicArtistChk.TabIndex = 2;
			this.musicArtistChk.Text = "Artist";
			this.musicArtistChk.UseVisualStyleBackColor = true;
			this.musicTitleChk.AutoSize = true;
			this.musicTitleChk.Enabled = false;
			this.musicTitleChk.Location = new global::System.Drawing.Point(38, 35);
			this.musicTitleChk.Name = "musicTitleChk";
			this.musicTitleChk.Size = new global::System.Drawing.Size(46, 17);
			this.musicTitleChk.TabIndex = 1;
			this.musicTitleChk.Text = "Title";
			this.musicTitleChk.UseVisualStyleBackColor = true;
			this.defaultBtn.Location = new global::System.Drawing.Point(97, 376);
			this.defaultBtn.Name = "defaultBtn";
			this.defaultBtn.Size = new global::System.Drawing.Size(88, 29);
			this.defaultBtn.TabIndex = 1;
			this.defaultBtn.Text = "Reset Settings";
			this.defaultBtn.UseVisualStyleBackColor = true;
			this.defaultBtn.Click += new global::System.EventHandler(this.defaultBtn_Click);
			this.button2.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.button2.Location = new global::System.Drawing.Point(191, 376);
			this.button2.Name = "button2";
			this.button2.Size = new global::System.Drawing.Size(85, 29);
			this.button2.TabIndex = 2;
			this.button2.Text = "OK";
			this.button2.UseVisualStyleBackColor = true;
			this.button2.Click += new global::System.EventHandler(this.button2_Click);
			this.button3.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.button3.Location = new global::System.Drawing.Point(282, 376);
			this.button3.Name = "button3";
			this.button3.Size = new global::System.Drawing.Size(85, 29);
			this.button3.TabIndex = 3;
			this.button3.Text = "Cancel";
			this.button3.UseVisualStyleBackColor = true;
			this.maxGuiChk.AutoSize = true;
			this.maxGuiChk.Checked = true;
			this.maxGuiChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.maxGuiChk.Location = new global::System.Drawing.Point(23, 127);
			this.maxGuiChk.Name = "maxGuiChk";
			this.maxGuiChk.Size = new global::System.Drawing.Size(140, 17);
			this.maxGuiChk.TabIndex = 7;
			this.maxGuiChk.Text = "Maximize GUI on Starup";
			this.maxGuiChk.UseVisualStyleBackColor = true;
			this.updateWhenStartChk.AutoSize = true;
			this.updateWhenStartChk.Checked = true;
			this.updateWhenStartChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.updateWhenStartChk.Location = new global::System.Drawing.Point(23, 102);
			this.updateWhenStartChk.Name = "updateWhenStartChk";
			this.updateWhenStartChk.Size = new global::System.Drawing.Size(167, 17);
			this.updateWhenStartChk.TabIndex = 6;
			this.updateWhenStartChk.Text = "Check for Updates on Startup";
			this.updateWhenStartChk.UseVisualStyleBackColor = true;
			this.saveStateWhenStartChk.AutoSize = true;
			this.saveStateWhenStartChk.Checked = true;
			this.saveStateWhenStartChk.CheckState = global::System.Windows.Forms.CheckState.Checked;
			this.saveStateWhenStartChk.Location = new global::System.Drawing.Point(23, 78);
			this.saveStateWhenStartChk.Name = "saveStateWhenStartChk";
			this.saveStateWhenStartChk.Size = new global::System.Drawing.Size(325, 17);
			this.saveStateWhenStartChk.TabIndex = 5;
			this.saveStateWhenStartChk.Text = "Save program's state when exit / Restore all settings when start";
			this.saveStateWhenStartChk.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(475, 419);
			base.Controls.Add(this.button3);
			base.Controls.Add(this.button2);
			base.Controls.Add(this.defaultBtn);
			base.Controls.Add(this.tab);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "SettingForm";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Options";
			base.Load += new global::System.EventHandler(this.SettingForm_Load);
			this.tab.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			this.tabPage1.PerformLayout();
			this.tabPage2.ResumeLayout(false);
			this.tabPage2.PerformLayout();
			this.B0AAA.ResumeLayout(false);
			this.B0AAA.PerformLayout();
			this.logEventsGroup.ResumeLayout(false);
			this.logEventsGroup.PerformLayout();
			this.C2AA1.ResumeLayout(false);
			this.C2AA1.PerformLayout();
			this.C0AA1.ResumeLayout(false);
			this.C0AA1.PerformLayout();
			base.ResumeLayout(false);
		}

		// Token: 0x040000F1 RID: 241
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x040000F2 RID: 242
		private global::System.Windows.Forms.TabControl tab;

		// Token: 0x040000F3 RID: 243
		private global::System.Windows.Forms.TabPage tabPage1;

		// Token: 0x040000F4 RID: 244
		private global::System.Windows.Forms.RadioButton musicTagsChk;

		// Token: 0x040000F5 RID: 245
		private global::System.Windows.Forms.RadioButton fastScanChk;

		// Token: 0x040000F6 RID: 246
		private global::System.Windows.Forms.RadioButton md5Chk;

		// Token: 0x040000F7 RID: 247
		private global::System.Windows.Forms.TabPage tabPage2;

		// Token: 0x040000F8 RID: 248
		private global::System.Windows.Forms.TabPage B0AAA;

		// Token: 0x040000F9 RID: 249
		private global::System.Windows.Forms.TabPage C0AA1;

		// Token: 0x040000FA RID: 250
		private global::System.Windows.Forms.CheckBox rmEmptyFoldersChk;

		// Token: 0x040000FB RID: 251
		private global::System.Windows.Forms.CheckBox hiddenChk;

		// Token: 0x040000FC RID: 252
		private global::System.Windows.Forms.CheckBox scanRecycleChk;

		// Token: 0x040000FD RID: 253
		private global::System.Windows.Forms.CheckBox scanSubdirsChk;

		// Token: 0x040000FE RID: 254
		private global::System.Windows.Forms.CheckBox skipZerofilesChk;

		// Token: 0x040000FF RID: 255
		private global::System.Windows.Forms.CheckBox skipCompfilesChk;

		// Token: 0x04000100 RID: 256
		private global::System.Windows.Forms.CheckBox protectSysfolderChk;

		// Token: 0x04000101 RID: 257
		private global::System.Windows.Forms.CheckBox protectSysfileChk;

		// Token: 0x04000102 RID: 258
		private global::System.Windows.Forms.CheckBox skipTempChk;

		// Token: 0x04000103 RID: 259
		private global::System.Windows.Forms.CheckBox masterModeChk;

		// Token: 0x04000104 RID: 260
		private global::System.Windows.Forms.CheckBox B1AAA;

		// Token: 0x04000105 RID: 261
		private global::System.Windows.Forms.CheckBox C1AA1;

		// Token: 0x04000106 RID: 262
		private global::System.Windows.Forms.CheckBox filenameChk;

		// Token: 0x04000107 RID: 263
		private global::System.Windows.Forms.CheckBox disableWarningChk;

		// Token: 0x04000108 RID: 264
		private global::System.Windows.Forms.CheckBox showTipsChk;

		// Token: 0x04000109 RID: 265
		private global::System.Windows.Forms.GroupBox logEventsGroup;

		// Token: 0x0400010A RID: 266
		private global::System.Windows.Forms.CheckBox checkBox26;

		// Token: 0x0400010B RID: 267
		private global::System.Windows.Forms.CheckBox checkBox25;

		// Token: 0x0400010C RID: 268
		private global::System.Windows.Forms.CheckBox checkBox24;

		// Token: 0x0400010D RID: 269
		private global::System.Windows.Forms.CheckBox checkBox23;

		// Token: 0x0400010E RID: 270
		private global::System.Windows.Forms.CheckBox checkBox22;

		// Token: 0x0400010F RID: 271
		private global::System.Windows.Forms.CheckBox checkBox21;

		// Token: 0x04000110 RID: 272
		private global::System.Windows.Forms.CheckBox B2AAA;

		// Token: 0x04000111 RID: 273
		private global::System.Windows.Forms.GroupBox C2AA1;

		// Token: 0x04000112 RID: 274
		private global::System.Windows.Forms.CheckBox autoDeletLogChk;

		// Token: 0x04000113 RID: 275
		private global::System.Windows.Forms.CheckBox loggingChk;

		// Token: 0x04000114 RID: 276
		private global::System.Windows.Forms.Button defaultBtn;

		// Token: 0x04000115 RID: 277
		private global::System.Windows.Forms.Button button2;

		// Token: 0x04000116 RID: 278
		private global::System.Windows.Forms.Button button3;

		// Token: 0x04000117 RID: 279
		private global::System.Windows.Forms.Button browseBtn;

		// Token: 0x04000118 RID: 280
		private global::System.Windows.Forms.TextBox logDirectory;

		// Token: 0x04000119 RID: 281
		private global::System.Windows.Forms.CheckBox musicBitrateChk;

		// Token: 0x0400011A RID: 282
		private global::System.Windows.Forms.CheckBox musicDurationChk;

		// Token: 0x0400011B RID: 283
		private global::System.Windows.Forms.CheckBox musicGenreChk;

		// Token: 0x0400011C RID: 284
		private global::System.Windows.Forms.CheckBox B3AAA;

		// Token: 0x0400011D RID: 285
		private global::System.Windows.Forms.CheckBox C3AA1;

		// Token: 0x0400011E RID: 286
		private global::System.Windows.Forms.CheckBox musicAlbumChk;

		// Token: 0x0400011F RID: 287
		private global::System.Windows.Forms.CheckBox musicArtistChk;

		// Token: 0x04000120 RID: 288
		private global::System.Windows.Forms.CheckBox musicTitleChk;

		// Token: 0x04000121 RID: 289
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000122 RID: 290
		private global::System.Windows.Forms.TextBox days;

		// Token: 0x04000123 RID: 291
		private global::System.Windows.Forms.CheckBox maxGuiChk;

		// Token: 0x04000124 RID: 292
		private global::System.Windows.Forms.CheckBox updateWhenStartChk;

		// Token: 0x04000125 RID: 293
		private global::System.Windows.Forms.CheckBox saveStateWhenStartChk;
	}
}
