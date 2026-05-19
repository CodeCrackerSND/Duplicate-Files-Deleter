using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using config;

namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001B RID: 27
	public partial class SettingForm : Form
	{
		// Token: 0x0600014D RID: 333 RVA: 0x00009AF4 File Offset: 0x00007CF4
		public SettingForm()
		{
			this.InitializeComponent();
			this.md5Chk.Checked = FileSearchConfig.Md5FileSizeCheck;
			this.fastScanChk.Checked = FileSearchConfig.FastScan;
			this.musicTagsChk.Checked = FileSearchConfig.MusicTagsComparison;
			this.filenameChk.Checked = FileSearchConfig.IncludeFilenames;
			this.C1AA1.Checked = FileSearchConfig.IncludeExtension;
			this.B1AAA.Checked = FileSearchConfig.IncludeFileSize;
			this.masterModeChk.Checked = FileSearchConfig.MasterSelectMode;
			this.skipTempChk.Checked = FileSearchConfig.SkipTempFiles;
			this.protectSysfileChk.Checked = FileSearchConfig.ProtectSystemFiles;
			this.protectSysfolderChk.Checked = FileSearchConfig.ProtectSystemFolders;
			this.skipCompfilesChk.Checked = FileSearchConfig.SkipCompressedFiles;
			this.skipZerofilesChk.Checked = FileSearchConfig.SkipZeroFiles;
			this.scanSubdirsChk.Checked = FileSearchConfig.ScanSubdirs;
			this.scanRecycleChk.Checked = FileSearchConfig.ScanRecyleBin;
			this.hiddenChk.Checked = FileSearchConfig.IncludeHidden;
			this.rmEmptyFoldersChk.Checked = FileSearchConfig.RemoveEmptyFolders;
			this.updateWhenStartChk.Checked = SystemSetting.CheckUpdateOnStart;
			this.disableWarningChk.Checked = SystemSetting.DisableWarning;
			this.maxGuiChk.Checked = SystemSetting.MaximizeGuiOnStart;
			this.saveStateWhenStartChk.Checked = SystemSetting.SaveProgramState;
			this.showTipsChk.Checked = SystemSetting.ShowTipsAfterStart;
			this.musicAlbumChk.Checked = FileSearchConfig.MusicTags.ByAlbum;
			this.musicArtistChk.Checked = FileSearchConfig.MusicTags.ByArtist;
			this.C3AA1.Checked = FileSearchConfig.MusicTags.ByTrack;
			this.musicBitrateChk.Checked = FileSearchConfig.MusicTags.ByBitrate;
			this.musicDurationChk.Checked = FileSearchConfig.MusicTags.ByDuration;
			this.musicGenreChk.Checked = FileSearchConfig.MusicTags.ByGenre;
			this.musicTitleChk.Checked = FileSearchConfig.MusicTags.ByTitle;
			this.B3AAA.Checked = FileSearchConfig.MusicTags.ByYear;
			this.loggingChk.Checked = LoggingConfig.EnableLogging;
			this.autoDeletLogChk.Checked = LoggingConfig.AutoDeletFiles;
			this.days.Text = LoggingConfig.AutoDeleteDays;
			this.logDirectory.Text = LoggingConfig.LogDirectory;
		}

		// Token: 0x0600014E RID: 334 RVA: 0x00002950 File Offset: 0x00000B50
		private void loggingChk_CheckedChanged(object sender, EventArgs e)
		{
			if (this.loggingChk.Checked)
			{
				this.C2AA1.Enabled = true;
				this.logEventsGroup.Enabled = true;
				return;
			}
			this.C2AA1.Enabled = false;
			this.logEventsGroup.Enabled = false;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00009D20 File Offset: 0x00007F20
		private void musicTagsChk_CheckedChanged(object sender, EventArgs e)
		{
			if (this.musicTagsChk.Checked)
			{
				this.filenameChk.Enabled = false;
				this.musicAlbumChk.Enabled = true;
				this.musicTitleChk.Enabled = true;
				this.musicDurationChk.Enabled = true;
				this.musicBitrateChk.Enabled = true;
				this.C3AA1.Enabled = true;
				this.musicArtistChk.Enabled = true;
				this.B3AAA.Enabled = true;
				this.musicGenreChk.Enabled = true;
				return;
			}
			this.musicAlbumChk.Enabled = false;
			this.musicTitleChk.Enabled = false;
			this.musicDurationChk.Enabled = false;
			this.musicBitrateChk.Enabled = false;
			this.C3AA1.Enabled = false;
			this.musicArtistChk.Enabled = false;
			this.B3AAA.Enabled = false;
			this.musicGenreChk.Enabled = false;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00009E08 File Offset: 0x00008008
		private void fastScanChk_CheckedChanged(object sender, EventArgs e)
		{
			if (this.fastScanChk.Checked)
			{
				this.filenameChk.Enabled = false;
				this.C1AA1.Enabled = true;
				this.B1AAA.Enabled = true;
				return;
			}
			this.filenameChk.Enabled = true;
			this.C1AA1.Enabled = false;
			this.B1AAA.Enabled = false;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00009E6C File Offset: 0x0000806C
		private void browseBtn_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				this.logDirectory.Text = folderBrowserDialog.SelectedPath;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00002990 File Offset: 0x00000B90
		private void button2_Click(object sender, EventArgs e)
		{
			this.method_1();
			this.method_0();
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00009E9C File Offset: 0x0000809C
		private void method_0()
		{
			IniFiles iniFiles = new IniFiles("config");
			iniFiles.WriteConfig();
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000299E File Offset: 0x00000B9E
		private void days_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar >= '0' && e.KeyChar <= ';')
			{
				e.Handled = false;
				return;
			}
			e.Handled = true;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000029C3 File Offset: 0x00000BC3
		private void defaultBtn_Click(object sender, EventArgs e)
		{
			this.BAAAA();
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00009EBC File Offset: 0x000080BC
		private void method_1()
		{
			FileSearchConfig.Md5FileSizeCheck = this.md5Chk.Checked;
			FileSearchConfig.FastScan = this.fastScanChk.Checked;
			FileSearchConfig.MusicTagsComparison = this.musicTagsChk.Checked;
			FileSearchConfig.IncludeFilenames = this.filenameChk.Checked;
			FileSearchConfig.IncludeExtension = this.C1AA1.Checked;
			FileSearchConfig.IncludeFileSize = this.B1AAA.Checked;
			FileSearchConfig.MasterSelectMode = this.masterModeChk.Checked;
			FileSearchConfig.SkipTempFiles = this.skipTempChk.Checked;
			FileSearchConfig.ProtectSystemFiles = this.protectSysfileChk.Checked;
			FileSearchConfig.ProtectSystemFolders = this.protectSysfolderChk.Checked;
			FileSearchConfig.SkipCompressedFiles = this.skipCompfilesChk.Checked;
			FileSearchConfig.SkipZeroFiles = this.skipZerofilesChk.Checked;
			FileSearchConfig.ScanSubdirs = this.scanSubdirsChk.Checked;
			FileSearchConfig.ScanRecyleBin = this.scanRecycleChk.Checked;
			FileSearchConfig.IncludeHidden = this.hiddenChk.Checked;
			FileSearchConfig.RemoveEmptyFolders = this.rmEmptyFoldersChk.Checked;
			SystemSetting.CheckUpdateOnStart = this.updateWhenStartChk.Checked;
			SystemSetting.DisableWarning = this.disableWarningChk.Checked;
			SystemSetting.MaximizeGuiOnStart = this.maxGuiChk.Checked;
			SystemSetting.SaveProgramState = this.saveStateWhenStartChk.Checked;
			SystemSetting.ShowTipsAfterStart = this.showTipsChk.Checked;
			FileSearchConfig.MusicTags.ByAlbum = this.musicAlbumChk.Checked;
			FileSearchConfig.MusicTags.ByArtist = this.musicArtistChk.Checked;
			FileSearchConfig.MusicTags.ByTrack = this.C3AA1.Checked;
			FileSearchConfig.MusicTags.ByBitrate = this.musicBitrateChk.Checked;
			FileSearchConfig.MusicTags.ByDuration = this.musicDurationChk.Checked;
			FileSearchConfig.MusicTags.ByGenre = this.musicGenreChk.Checked;
			FileSearchConfig.MusicTags.ByTitle = this.musicTitleChk.Checked;
			FileSearchConfig.MusicTags.ByYear = this.B3AAA.Checked;
			LoggingConfig.EnableLogging = this.loggingChk.Checked;
			LoggingConfig.AutoDeletFiles = this.autoDeletLogChk.Checked;
			LoggingConfig.AutoDeleteDays = this.days.Text.Trim();
			LoggingConfig.LogDirectory = this.logDirectory.Text;
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000A0E0 File Offset: 0x000082E0
		private void BAAAA()
		{
			this.md5Chk.Checked = true;
			this.fastScanChk.Checked = false;
			this.musicTagsChk.Checked = false;
			this.filenameChk.Checked = false;
			this.C1AA1.Checked = true;
			this.B1AAA.Checked = false;
			this.masterModeChk.Checked = false;
			this.skipTempChk.Checked = true;
			this.protectSysfileChk.Checked = true;
			this.protectSysfolderChk.Checked = true;
			this.skipCompfilesChk.Checked = false;
			this.skipZerofilesChk.Checked = true;
			this.scanSubdirsChk.Checked = true;
			this.scanRecycleChk.Checked = true;
			this.hiddenChk.Checked = false;
			this.rmEmptyFoldersChk.Checked = false;
			this.updateWhenStartChk.Checked = true;
			this.disableWarningChk.Checked = true;
			this.maxGuiChk.Checked = true;
			this.saveStateWhenStartChk.Checked = true;
			this.showTipsChk.Checked = true;
			this.musicAlbumChk.Checked = false;
			this.musicArtistChk.Checked = true;
			this.C3AA1.Checked = false;
			this.musicBitrateChk.Checked = false;
			this.musicDurationChk.Checked = false;
			this.musicGenreChk.Checked = false;
			this.musicTitleChk.Checked = true;
			this.B3AAA.Checked = false;
			this.loggingChk.Checked = false;
			this.autoDeletLogChk.Checked = false;
			this.days.Clear();
			this.logDirectory.Clear();
			this.method_1();
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000029CB File Offset: 0x00000BCB
		private void CAAA1(object sender, EventArgs e)
		{
			this.filenameChk.Enabled = true;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00002095 File Offset: 0x00000295
		private void method_2(object sender, EventArgs e)
		{
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000029D9 File Offset: 0x00000BD9
		private void SettingForm_Load(object sender, EventArgs e)
		{
			this.tab.TabPages.RemoveAt(3);
		}
	}
}
