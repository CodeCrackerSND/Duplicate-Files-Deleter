using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using config;

// Token: 0x02000004 RID: 4
public class IniFiles
{
	// Token: 0x0600000B RID: 11 RVA: 0x000030F0 File Offset: 0x000012F0
	public IniFiles(string AFileName)
	{
		FileInfo fileInfo = new FileInfo(AFileName);
		if (!fileInfo.Exists)
		{
			StreamWriter streamWriter = new StreamWriter(AFileName, false, Encoding.Default);
			streamWriter.Close();
		}
		this.FileName = fileInfo.FullName;
	}

	// Token: 0x0600000C RID: 12
	[DllImport("kernel32")]
	private static extern bool WritePrivateProfileString(string section, string key, string val, string filePath);

	// Token: 0x0600000D RID: 13
	[DllImport("kernel32")]
	private static extern int GetPrivateProfileString(string section, string key, string def, byte[] retVal, int size, string filePath);

	// Token: 0x0600000E RID: 14 RVA: 0x000020BE File Offset: 0x000002BE
	public void WriteBool(string Section, string Ident, bool Value)
	{
		if (!IniFiles.WritePrivateProfileString(Section, Ident, Value.ToString(), this.FileName))
		{
			throw new ApplicationException("Error to Write the config file!");
		}
	}

	// Token: 0x0600000F RID: 15 RVA: 0x000020E1 File Offset: 0x000002E1
	public void WriteString(string Section, string Ident, string Value)
	{
		if (!IniFiles.WritePrivateProfileString(Section, Ident, Value, this.FileName))
		{
			throw new ApplicationException("Error to Write the config file!");
		}
	}

	// Token: 0x06000010 RID: 16 RVA: 0x00003134 File Offset: 0x00001334
	public string ReadString(string Section, string Ident, string Default)
	{
		byte[] array = new byte[65535];
		int privateProfileString = IniFiles.GetPrivateProfileString(Section, Ident, Default, array, array.GetUpperBound(0), this.FileName);
		string text = Encoding.GetEncoding(0).GetString(array);
		text = text.Substring(0, privateProfileString);
		return text.Trim();
	}

	// Token: 0x06000011 RID: 17 RVA: 0x000020FE File Offset: 0x000002FE
	public bool ReadBool(string Section, string Ident, bool Default)
	{
		return Convert.ToBoolean(this.ReadString(Section, Ident, Default.ToString()));
	}

	// Token: 0x06000012 RID: 18 RVA: 0x00002114 File Offset: 0x00000314
	public void WriteConfig()
	{
		this.WriteFileSearchConfig("File Search");
		this.WriteSettingConfig("Setting");
		this.WriteLogginConfig("Logging");
	}

	// Token: 0x06000013 RID: 19 RVA: 0x00002137 File Offset: 0x00000337
	public void ReadConfig()
	{
		this.ReadFileSearchConfig("File Search");
		this.ReadSettingConfig("Setting");
		this.ReadLogginConfig("Logging");
	}

	// Token: 0x06000014 RID: 20 RVA: 0x00002095 File Offset: 0x00000295
	public void WriteNowScanOptions(string section)
	{
	}

	// Token: 0x06000015 RID: 21 RVA: 0x00003180 File Offset: 0x00001380
	public void WriteFileSearchConfig(string section)
	{
		this.WriteBool(section, "Md5 + File Size", FileSearchConfig.Md5FileSizeCheck);
		this.WriteBool(section, "Fast Scan", FileSearchConfig.FastScan);
		this.WriteBool(section, "Music Tags", FileSearchConfig.MusicTagsComparison);
		this.WriteBool(section, "Include Filename", FileSearchConfig.IncludeFilenames);
		this.WriteBool(section, "Include Extension", FileSearchConfig.IncludeExtension);
		this.WriteBool(section, "Include Filesize", FileSearchConfig.IncludeFileSize);
		this.WriteBool(section, "Master Select Mode", FileSearchConfig.MasterSelectMode);
		this.WriteBool(section, "Skip Temporary Files", FileSearchConfig.SkipTempFiles);
		this.WriteBool(section, "Skip Compressed Files", FileSearchConfig.SkipCompressedFiles);
		this.WriteBool(section, "Skip Zero-size Files", FileSearchConfig.SkipZeroFiles);
		this.WriteBool(section, "Protect System Files", FileSearchConfig.ProtectSystemFiles);
		this.WriteBool(section, "Protect System Folders", FileSearchConfig.ProtectSystemFolders);
		this.WriteBool(section, "Scan Subdirectories", FileSearchConfig.ScanSubdirs);
		this.WriteBool(section, "Scan Recycle Bin", FileSearchConfig.ScanRecyleBin);
		this.WriteBool(section, "Remove Empty Folders", FileSearchConfig.RemoveEmptyFolders);
		this.WriteBool(section, "Include Hidden Objects", FileSearchConfig.IncludeHidden);
		this.method_0("Music Tags");
	}

	// Token: 0x06000016 RID: 22 RVA: 0x000032A8 File Offset: 0x000014A8
	private void method_0(string string_0)
	{
		this.WriteBool(string_0, "Album", FileSearchConfig.MusicTags.ByAlbum);
		this.WriteBool(string_0, "Artist", FileSearchConfig.MusicTags.ByArtist);
		this.WriteBool(string_0, "Bitrate", FileSearchConfig.MusicTags.ByBitrate);
		this.WriteBool(string_0, "Duration", FileSearchConfig.MusicTags.ByDuration);
		this.WriteBool(string_0, "Genre", FileSearchConfig.MusicTags.ByGenre);
		this.WriteBool(string_0, "Title", FileSearchConfig.MusicTags.ByTitle);
		this.WriteBool(string_0, "Track", FileSearchConfig.MusicTags.ByTrack);
		this.WriteBool(string_0, "Year", FileSearchConfig.MusicTags.ByYear);
	}

	// Token: 0x06000017 RID: 23 RVA: 0x00003340 File Offset: 0x00001540
	public void WriteSettingConfig(string section)
	{
		this.WriteBool(section, "Show Tips", SystemSetting.ShowTipsAfterStart);
		this.WriteBool(section, "Save State", SystemSetting.SaveProgramState);
		this.WriteBool(section, "Maximize", SystemSetting.MaximizeGuiOnStart);
		this.WriteBool(section, "Check update", SystemSetting.CheckUpdateOnStart);
		this.WriteBool(section, "Disable Warning", SystemSetting.DisableWarning);
	}

	// Token: 0x06000018 RID: 24 RVA: 0x000033A4 File Offset: 0x000015A4
	public void WriteLogginConfig(string section)
	{
		this.WriteBool(section, "Show Tips", LoggingConfig.EnableLogging);
		this.WriteBool(section, "Auto Delete", LoggingConfig.AutoDeletFiles);
		this.WriteString(section, "Directory", LoggingConfig.LogDirectory);
		this.WriteString(section, "Delete Days", LoggingConfig.AutoDeleteDays);
	}

	// Token: 0x06000019 RID: 25 RVA: 0x000033F8 File Offset: 0x000015F8
	public void ReadFileSearchConfig(string section)
	{
		FileSearchConfig.Md5FileSizeCheck = this.ReadBool(section, "Md5 + File Size", true);
		FileSearchConfig.FastScan = this.ReadBool(section, "Fast Scan", false);
		FileSearchConfig.MusicTagsComparison = this.ReadBool(section, "Music Tags", false);
		FileSearchConfig.IncludeFilenames = this.ReadBool(section, "Include Filename", false);
		FileSearchConfig.IncludeExtension = this.ReadBool(section, "Include Extension", true);
		FileSearchConfig.IncludeFileSize = this.ReadBool(section, "Include Filesize", false);
		FileSearchConfig.MasterSelectMode = this.ReadBool(section, "Master Select Mode", false);
		FileSearchConfig.SkipTempFiles = this.ReadBool(section, "Skip Temporary Files", true);
		FileSearchConfig.SkipCompressedFiles = this.ReadBool(section, "Skip Compressed Files", false);
		FileSearchConfig.SkipZeroFiles = this.ReadBool(section, "Skip Zero-size Files", true);
		FileSearchConfig.ProtectSystemFiles = this.ReadBool(section, "Protect System Files", true);
		FileSearchConfig.ProtectSystemFolders = this.ReadBool(section, "Protect System Folders", true);
		FileSearchConfig.ScanSubdirs = this.ReadBool(section, "Scan Subdirectories", true);
		FileSearchConfig.ScanRecyleBin = this.ReadBool(section, "Scan Recycle Bin", true);
		FileSearchConfig.RemoveEmptyFolders = this.ReadBool(section, "Remove Empty Folders", false);
		FileSearchConfig.IncludeHidden = this.ReadBool(section, "Include Hidden Objects", false);
		this.method_1("Music Tags");
	}

	// Token: 0x0600001A RID: 26 RVA: 0x00003530 File Offset: 0x00001730
	public void ReadSettingConfig(string section)
	{
		SystemSetting.ShowTipsAfterStart = this.ReadBool(section, "Show Tips", true);
		SystemSetting.SaveProgramState = this.ReadBool(section, "Save State", true);
		SystemSetting.MaximizeGuiOnStart = this.ReadBool(section, "Maximize", true);
		SystemSetting.CheckUpdateOnStart = this.ReadBool(section, "Check update", true);
		SystemSetting.DisableWarning = this.ReadBool(section, "Disable Warning", true);
	}

	// Token: 0x0600001B RID: 27 RVA: 0x00003598 File Offset: 0x00001798
	public void ReadLogginConfig(string section)
	{
		LoggingConfig.EnableLogging = this.ReadBool(section, "Show Tips", false);
		LoggingConfig.AutoDeletFiles = this.ReadBool(section, "Auto Delete", false);
		LoggingConfig.LogDirectory = this.ReadString(section, "Directory", "");
		LoggingConfig.AutoDeleteDays = this.ReadString(section, "Delete Days", "0");
	}

	// Token: 0x0600001C RID: 28 RVA: 0x000035F8 File Offset: 0x000017F8
	private void method_1(string string_0)
	{
		FileSearchConfig.MusicTags.ByAlbum = this.ReadBool(string_0, "Album", false);
		FileSearchConfig.MusicTags.ByArtist = this.ReadBool(string_0, "Artist", false);
		FileSearchConfig.MusicTags.ByBitrate = this.ReadBool(string_0, "Bitrate", false);
		FileSearchConfig.MusicTags.ByDuration = this.ReadBool(string_0, "Duration", false);
		FileSearchConfig.MusicTags.ByGenre = this.ReadBool(string_0, "Genre", false);
		FileSearchConfig.MusicTags.ByTitle = this.ReadBool(string_0, "Title", false);
		FileSearchConfig.MusicTags.ByTrack = this.ReadBool(string_0, "Track", false);
		FileSearchConfig.MusicTags.ByYear = this.ReadBool(string_0, "Year", false);
	}

	// Token: 0x04000014 RID: 20
	public string FileName;
}
