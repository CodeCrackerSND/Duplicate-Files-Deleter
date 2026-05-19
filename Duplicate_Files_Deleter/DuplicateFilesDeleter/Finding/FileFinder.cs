using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using config;
using TagLib;

namespace DuplicateFilesDeleter.Finding
{
	// Token: 0x0200000E RID: 14
	public class FileFinder
	{
		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002533 File Offset: 0x00000733
		// (set) Token: 0x06000099 RID: 153 RVA: 0x0000253B File Offset: 0x0000073B
		public long HaveScannedCounts { get; set; }

		// Token: 0x0600009A RID: 154 RVA: 0x00003C1C File Offset: 0x00001E1C
		public void Find(FindFilters filters)
		{
			if (filters == null)
			{
				throw new ArgumentNullException("filters");
			}
			bool fastScan = FileSearchConfig.FastScan;
			this.waitFlag = true;
			this.progressbarFlag = false;
			this.int_0 = 0;
			this.bool_1 = LoggingConfig.EnableLogging;
			try
			{
				string text = DateTime.Today.ToString("yyyy-M-d");
				string text2 = LoggingConfig.LogDirectory + "\\" + text + ".txt";
				this.streamWriter_0 = new StreamWriter(text2, true, Encoding.Default);
			}
			catch (Exception)
			{
			}
			this.findFilters_0 = filters;
			this.method_4();
			this.method_7();
			this.method_6();
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003CC8 File Offset: 0x00001EC8
		private void method_0()
		{
			if (FileSearchConfig.Md5FileSizeCheck)
			{
				int num = this.long_0.Length + 1;
				this.dictionary_1 = new Dictionary<string, long>[num];
				for (int i = 0; i < num; i++)
				{
					this.dictionary_1[i] = new Dictionary<string, long>();
				}
				return;
			}
			if (FileSearchConfig.FastScan)
			{
				this.dictionary_1 = new Dictionary<string, long>[27];
				for (int j = 0; j < 27; j++)
				{
					this.dictionary_1[j] = new Dictionary<string, long>();
				}
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003D3C File Offset: 0x00001F3C
		private void method_1(string string_5, long long_5)
		{
			if (long_5 <= this.long_0[0])
			{
				try
				{
					this.dictionary_1[0].Add(string_5, long_5);
					return;
				}
				catch
				{
					return;
				}
			}
			if (long_5 > this.long_0[this.long_0.Length - 1])
			{
				this.dictionary_1[this.long_0.Length].Add(string_5, long_5);
				return;
			}
			for (int i = 1; i < this.long_0.Length; i++)
			{
				if (long_5 <= this.long_0[i] && long_5 > this.long_0[i - 1])
				{
					try
					{
						this.dictionary_1[i].Add(string_5, long_5);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003DF0 File Offset: 0x00001FF0
		private void SorGroups(Dictionary<string, long> dict)
		{
			if (Form1.stopFlag)
			{
				return;
			}
			IOrderedEnumerable<KeyValuePair<string, long>> orderedEnumerable = dict.OrderBy((KeyValuePair<string, long> entry) => entry.Value);
			bool flag = false;
			string text = null;
			string text2 = null;
			long num = -1L;
			string text3 = null;
			foreach (KeyValuePair<string, long> keyValuePair in orderedEnumerable)
			{
				if (Form1.stopFlag)
				{
					break;
				}
				Form1.StatusText = "Comparing \"" + keyValuePair.Key + "\"";
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(keyValuePair.Key);
				string text4 = this.BAAAA(keyValuePair.Key);
				try
				{
					this.HaveScannedCounts += 1L;
					if (keyValuePair.Value == num)
					{
						if (text3 == text4)
						{
							if (FileSearchConfig.IncludeFilenames)
							{
								if (fileNameWithoutExtension == text2)
								{
									if (Form1.stopFlag)
									{
										break;
									}
									if (flag)
									{
										this.int_0++;
										this.InsertListView(this.method_3(this.int_0, num, text));
										flag = false;
										FindSummary.OriginalFiles += 1L;
										FindSummary.OriginalDisk += num;
									}
									this.InsertListView(this.method_3(this.int_0, keyValuePair.Value, keyValuePair.Key));
									FindSummary.DuplicatedFiles += 1L;
									FindSummary.DuplicatedDisk += keyValuePair.Value;
								}
								else
								{
									text = keyValuePair.Key;
									num = keyValuePair.Value;
									text2 = fileNameWithoutExtension;
									text3 = text4;
									flag = true;
								}
							}
							else
							{
								if (Form1.stopFlag)
								{
									break;
								}
								if (flag)
								{
									this.int_0++;
									this.InsertListView(this.method_3(this.int_0, num, text));
									flag = false;
									FindSummary.OriginalFiles += 1L;
									FindSummary.OriginalDisk += num;
								}
								this.InsertListView(this.method_3(this.int_0, keyValuePair.Value, keyValuePair.Key));
								FindSummary.DuplicatedFiles += 1L;
								FindSummary.DuplicatedDisk += keyValuePair.Value;
							}
						}
						else
						{
							text = keyValuePair.Key;
							num = keyValuePair.Value;
							text2 = fileNameWithoutExtension;
							text3 = text4;
							flag = true;
						}
					}
					else
					{
						text = keyValuePair.Key;
						num = keyValuePair.Value;
						text2 = fileNameWithoutExtension;
						text3 = text4;
						flag = true;
					}
				}
				catch (Exception ex)
				{
					if (!this.bool_2)
					{
						MessageBox.Show(ex.Message);
					}
				}
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000040F4 File Offset: 0x000022F4
		private void SorGroupsFilenameOnly(Dictionary<string, long> dict)
		{
			bool flag = false;
			string text = null;
			long num = -1L;
			string text2 = null;
			string text3 = null;
			IOrderedEnumerable<KeyValuePair<string, long>> orderedEnumerable = dict.OrderBy((KeyValuePair<string, long> entry) => entry.Key.Split(new char[] { '\\' }).Last<string>());
			foreach (KeyValuePair<string, long> keyValuePair in orderedEnumerable)
			{
				if (Form1.stopFlag)
				{
					break;
				}
				this.HaveScannedCounts += 1L;
				Form1.StatusText = "Comparing \"" + keyValuePair.Key + "\"";
				string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(keyValuePair.Key);
				string extension = Path.GetExtension(keyValuePair.Key);
				try
				{
					if (fileNameWithoutExtension == text2)
					{
						if (FileSearchConfig.IncludeExtension)
						{
							if (extension == text3)
							{
								if (FileSearchConfig.IncludeFileSize)
								{
									if (keyValuePair.Value == num)
									{
										if (flag)
										{
											this.int_0++;
											this.InsertListView(this.method_3(this.int_0, num, text));
											flag = false;
											FindSummary.OriginalFiles += 1L;
											FindSummary.OriginalDisk += num;
										}
										this.InsertListView(this.method_3(this.int_0, keyValuePair.Value, keyValuePair.Key));
										FindSummary.DuplicatedFiles += 1L;
										FindSummary.DuplicatedDisk += keyValuePair.Value;
									}
									else
									{
										flag = true;
										text2 = fileNameWithoutExtension;
										text3 = extension;
										num = keyValuePair.Value;
										text = keyValuePair.Key;
									}
								}
								else
								{
									if (flag)
									{
										this.int_0++;
										this.InsertListView(this.method_3(this.int_0, num, text));
										flag = false;
										FindSummary.OriginalFiles += 1L;
										FindSummary.OriginalDisk += num;
									}
									this.InsertListView(this.method_3(this.int_0, keyValuePair.Value, keyValuePair.Key));
									FindSummary.DuplicatedFiles += 1L;
									FindSummary.DuplicatedDisk += keyValuePair.Value;
								}
							}
							else
							{
								flag = true;
								text2 = fileNameWithoutExtension;
								text3 = extension;
								num = keyValuePair.Value;
								text = keyValuePair.Key;
							}
						}
						else if (FileSearchConfig.IncludeFileSize)
						{
							if (keyValuePair.Value == num)
							{
								if (flag)
								{
									this.int_0++;
									this.InsertListView(this.method_3(this.int_0, num, text));
									flag = false;
									FindSummary.OriginalFiles += 1L;
									FindSummary.OriginalDisk += num;
								}
								this.InsertListView(this.method_3(this.int_0, keyValuePair.Value, keyValuePair.Key));
								FindSummary.DuplicatedFiles += 1L;
								FindSummary.DuplicatedDisk += keyValuePair.Value;
							}
							else
							{
								flag = true;
								text2 = fileNameWithoutExtension;
								text3 = extension;
								num = keyValuePair.Value;
								text = keyValuePair.Key;
							}
						}
						else
						{
							if (flag)
							{
								this.int_0++;
								this.InsertListView(this.method_3(this.int_0, num, text));
								flag = false;
								FindSummary.OriginalFiles += 1L;
								FindSummary.OriginalDisk += num;
							}
							this.InsertListView(this.method_3(this.int_0, keyValuePair.Value, keyValuePair.Key));
							FindSummary.DuplicatedFiles += 1L;
							FindSummary.DuplicatedDisk += keyValuePair.Value;
						}
					}
					else
					{
						flag = true;
						text2 = fileNameWithoutExtension;
						text3 = extension;
						num = keyValuePair.Value;
						text = keyValuePair.Key;
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00002544 File Offset: 0x00000744
		private void SortMusic(Dictionary<string, List<string>> dict)
		{
			bool byArtist = FileSearchConfig.MusicTags.ByArtist;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x0000453C File Offset: 0x0000273C
		private DuplicateFile method_2(int int_1, string string_5)
		{
			DuplicateFile duplicateFile = new DuplicateFile();
			FileInfo fileInfo = new FileInfo(string_5);
			duplicateFile.Path = fileInfo.FullName;
			if (fileInfo.DirectoryName.EndsWith("\\"))
			{
				duplicateFile.Directory = fileInfo.DirectoryName;
			}
			else
			{
				duplicateFile.Directory = fileInfo.DirectoryName + "\\";
			}
			duplicateFile.GroupID = int_1;
			duplicateFile.Name = fileInfo.Name;
			duplicateFile.Size = fileInfo.Length;
			duplicateFile.Modified = fileInfo.LastWriteTime;
			return duplicateFile;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000045C4 File Offset: 0x000027C4
		private DuplicateFile method_3(int int_1, long long_5, string string_5)
		{
			DuplicateFile duplicateFile = new DuplicateFile();
			FileInfo fileInfo = new FileInfo(string_5);
			duplicateFile.Path = fileInfo.FullName;
			if (fileInfo.DirectoryName.EndsWith("\\"))
			{
				duplicateFile.Directory = fileInfo.DirectoryName;
			}
			else
			{
				duplicateFile.Directory = fileInfo.DirectoryName + "\\";
			}
			duplicateFile.GroupID = int_1;
			duplicateFile.Name = fileInfo.Name;
			duplicateFile.Size = long_5;
			duplicateFile.Modified = fileInfo.LastWriteTime;
			return duplicateFile;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004648 File Offset: 0x00002848
		private void method_4()
		{
			this.method_0();
			this.string_2 = this.findFilters_0.IncludeFolder;
			this.string_0 = this.findFilters_0.ExcluedFolder;
			this.B0AAA = this.findFilters_0.IncludeFileType;
			this.string_1 = this.findFilters_0.ExcludeFileType;
			this.long_2 = this.findFilters_0.MinSize;
			this.long_1 = this.findFilters_0.MaxSize;
			this.bool_0 = this.findFilters_0.IsHaveMin;
			this.C0AA1 = this.findFilters_0.IsHaveMax;
			this.long_3 = 0L;
			this.dictionary_0 = new Dictionary<string, List<string>>();
			foreach (string text in this.string_2)
			{
				if (Form1.stopFlag)
				{
					return;
				}
				this.string_4 = text;
				Form1.StatusText = "Scan \"" + this.string_4 + "\"... ";
				this.FindAllFiles(text);
			}
			if (this.long_3 == 0L)
			{
				return;
			}
			this.waitFlag = false;
			if (!FileSearchConfig.MusicTagsComparison)
			{
				foreach (Dictionary<string, long> dictionary in this.dictionary_1)
				{
					if (Form1.stopFlag)
					{
						return;
					}
					if (dictionary.Count != 0)
					{
						try
						{
							if (FileSearchConfig.Md5FileSizeCheck)
							{
								this.SorGroups(dictionary);
							}
							if (FileSearchConfig.FastScan)
							{
								this.SorGroupsFilenameOnly(dictionary);
							}
						}
						catch
						{
						}
					}
				}
			}
			this.progressbarFlag = false;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000047D8 File Offset: 0x000029D8
		public void FindAllFiles(string directory)
		{
			if (Form1.stopFlag)
			{
				return;
			}
			if (this.string_0 != null && Array.IndexOf<string>(this.string_0, directory) != -1)
			{
				return;
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(directory);
			if (FileSearchConfig.ProtectSystemFolders && (directoryInfo.Attributes & FileAttributes.System) == FileAttributes.System && directory.Length != 3)
			{
				return;
			}
			this.method_8(FileFinder.Enum0.FolderScanned, directory);
			if (FileSearchConfig.ScanSubdirs)
			{
				DirectoryInfo[] array = null;
				try
				{
					array = directoryInfo.GetDirectories();
				}
				catch
				{
					this.method_8(FileFinder.Enum0.FolderSkipped, directory);
					return;
				}
				foreach (DirectoryInfo directoryInfo2 in array)
				{
					if (Form1.stopFlag)
					{
						return;
					}
					try
					{
						this.FindAllFiles(directoryInfo + directoryInfo2.ToString() + "\\");
					}
					catch
					{
					}
				}
			}
			this.method_5(directory);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000048B0 File Offset: 0x00002AB0
		private void method_5(string string_5)
		{
			if (Form1.stopFlag)
			{
				return;
			}
			FileInfo[] array = null;
			DirectoryInfo directoryInfo = new DirectoryInfo(string_5);
			try
			{
				array = directoryInfo.GetFiles("*.*");
			}
			catch
			{
				return;
			}
			foreach (FileInfo fileInfo in array)
			{
				if (Form1.stopFlag)
				{
					return;
				}
				if ((!FileSearchConfig.SkipTempFiles || (fileInfo.Attributes & FileAttributes.Temporary) != FileAttributes.Temporary) && (!FileSearchConfig.ProtectSystemFiles || (fileInfo.Attributes & FileAttributes.System) != FileAttributes.System) && (FileSearchConfig.IncludeHidden || (fileInfo.Attributes & FileAttributes.Hidden) != FileAttributes.Hidden) && (!FileSearchConfig.SkipZeroFiles || fileInfo.Length != 0L) && (!FileSearchConfig.SkipCompressedFiles || (fileInfo.Attributes & FileAttributes.Compressed) != FileAttributes.Compressed) && (!FileSearchConfig.MusicTagsComparison || Array.IndexOf<string>(this.string_3, fileInfo.Extension.ToUpper()) != -1) && (!this.bool_0 || fileInfo.Length >= this.long_2) && (!this.C0AA1 || fileInfo.Length <= this.long_1) && ((this.B0AAA != null && this.B0AAA.Length == 1 && this.B0AAA[0] == ".") || this.B0AAA == null || Array.IndexOf<string>(this.B0AAA, fileInfo.Extension.ToUpper()) != -1) && ((this.string_1 != null && this.string_1.Length == 1 && this.string_1[0] == ".") || this.string_1 == null || Array.IndexOf<string>(this.string_1, fileInfo.Extension.ToUpper()) == -1))
				{
					if (FileSearchConfig.FastScan)
					{
						this.method_9(fileInfo.FullName, fileInfo.Length);
					}
					if (FileSearchConfig.Md5FileSizeCheck)
					{
						this.method_1(fileInfo.FullName, fileInfo.Length);
					}
					if (FileSearchConfig.MusicTagsComparison)
					{
						global::TagLib.File file = global::TagLib.File.Create(fileInfo.FullName);
						string title = file.Tag.Title;
						string joinedArtists = file.Tag.JoinedArtists;
						string title2 = file.Tag.Title;
						file.Tag.Track.ToString();
						file.Tag.Year.ToString();
						List<string> list;
						if (this.dictionary_0.TryGetValue(joinedArtists, out list))
						{
							list.Add(fileInfo.FullName);
						}
						else
						{
							list = new List<string>(1);
							list.Add(fileInfo.FullName);
							this.dictionary_0.Add(joinedArtists, list);
						}
					}
					this.method_8(FileFinder.Enum0.FileFound, fileInfo.FullName);
					this.long_3 += 1L;
					Form1.StatusText = string.Concat(new object[] { "Scan \"", this.string_4, "\"... ", this.long_3, " Files" });
				}
			}
			FindSummary.FileScanned = this.long_3;
			if (this.long_3 != 0L)
			{
				this.progressbarFlag = true;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00002095 File Offset: 0x00000295
		private void method_6()
		{
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002095 File Offset: 0x00000295
		private void method_7()
		{
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004C04 File Offset: 0x00002E04
		private string BAAAA(string string_5)
		{
			string text = "";
			MD5CryptoServiceProvider md5CryptoServiceProvider = new MD5CryptoServiceProvider();
			try
			{
				FileStream fileStream = this.CAAA1(string_5);
				byte[] array = md5CryptoServiceProvider.ComputeHash(fileStream);
				fileStream.Close();
				string text2 = BitConverter.ToString(array);
				text2 = text2.Replace("-", "");
				text = text2;
			}
			catch (Exception)
			{
			}
			return text;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x0000254C File Offset: 0x0000074C
		private FileStream CAAA1(string string_5)
		{
			return new FileStream(string_5, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004C70 File Offset: 0x00002E70
		private void method_8(FileFinder.Enum0 enum0_0, string string_5)
		{
			if (this.bool_1)
			{
				string text = DateTime.Now.ToLongTimeString();
				switch (enum0_0)
				{
				case FileFinder.Enum0.FolderScanned:
					this.streamWriter_0.WriteLine(text + "    Folder Scanned    " + string_5);
					return;
				case FileFinder.Enum0.FolderSkipped:
					this.streamWriter_0.WriteLine(text + "    Folder Skipped    " + string_5);
					return;
				case FileFinder.Enum0.FileFound:
				{
					FileInfo fileInfo = new FileInfo(string_5);
					this.streamWriter_0.WriteLine(string.Concat(new string[]
					{
						text,
						"    File Found        ",
						string_5,
						"    [Size: ",
						FindSummary.RealSize(fileInfo.Length),
						"]"
					}));
					return;
				}
				case FileFinder.Enum0.FileSkipped:
					this.streamWriter_0.WriteLine(text + "    File Skipped    " + string_5);
					break;
				default:
					return;
				}
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00004D4C File Offset: 0x00002F4C
		private void method_9(string string_5, long long_5)
		{
			string text = string_5.Split(new char[] { '\\' }).Last<string>().ToLower();
			switch (text[0])
			{
			case 'a':
				this.dictionary_1[0].Add(string_5, long_5);
				return;
			case 'b':
				this.dictionary_1[1].Add(string_5, long_5);
				return;
			case 'c':
				this.dictionary_1[2].Add(string_5, long_5);
				return;
			case 'd':
				this.dictionary_1[3].Add(string_5, long_5);
				return;
			case 'e':
				this.dictionary_1[4].Add(string_5, long_5);
				return;
			case 'f':
				this.dictionary_1[5].Add(string_5, long_5);
				return;
			case 'g':
				this.dictionary_1[6].Add(string_5, long_5);
				return;
			case 'h':
				this.dictionary_1[7].Add(string_5, long_5);
				return;
			case 'i':
				this.dictionary_1[8].Add(string_5, long_5);
				return;
			case 'j':
				this.dictionary_1[9].Add(string_5, long_5);
				return;
			case 'k':
				this.dictionary_1[10].Add(string_5, long_5);
				return;
			case 'l':
				this.dictionary_1[11].Add(string_5, long_5);
				return;
			case 'm':
				this.dictionary_1[12].Add(string_5, long_5);
				return;
			case 'n':
				this.dictionary_1[13].Add(string_5, long_5);
				return;
			case 'o':
				this.dictionary_1[14].Add(string_5, long_5);
				return;
			case 'p':
				this.dictionary_1[15].Add(string_5, long_5);
				return;
			case 'q':
				this.dictionary_1[16].Add(string_5, long_5);
				return;
			case 'r':
				this.dictionary_1[17].Add(string_5, long_5);
				return;
			case 's':
				this.dictionary_1[18].Add(string_5, long_5);
				return;
			case 't':
				this.dictionary_1[19].Add(string_5, long_5);
				return;
			case 'u':
				this.dictionary_1[20].Add(string_5, long_5);
				return;
			case 'v':
				this.dictionary_1[21].Add(string_5, long_5);
				return;
			case 'w':
				this.dictionary_1[22].Add(string_5, long_5);
				return;
			case 'x':
				this.dictionary_1[23].Add(string_5, long_5);
				return;
			case 'y':
				this.dictionary_1[24].Add(string_5, long_5);
				return;
			case 'z':
				this.dictionary_1[25].Add(string_5, long_5);
				return;
			default:
				this.dictionary_1[26].Add(string_5, long_5);
				return;
			}
		}

		// Token: 0x04000056 RID: 86
		private readonly long[] long_0 = new long[] { 1024L, 10240L, 102400L, 1048576L, 10485760L, 104857600L, 1073741824L };

		// Token: 0x04000057 RID: 87
		private Dictionary<string, List<string>> dictionary_0;

		// Token: 0x04000058 RID: 88
		private Dictionary<string, long>[] dictionary_1;

		// Token: 0x04000059 RID: 89
		public InsertListViewHandle InsertListView;

		// Token: 0x0400005A RID: 90
		public string StatusText;

		// Token: 0x0400005B RID: 91
		private string[] string_0;

		// Token: 0x0400005C RID: 92
		private string[] string_1;

		// Token: 0x0400005D RID: 93
		private FindFilters findFilters_0;

		// Token: 0x0400005E RID: 94
		private string[] string_2;

		// Token: 0x0400005F RID: 95
		private int int_0 = 1;

		// Token: 0x04000060 RID: 96
		private string[] B0AAA;

		// Token: 0x04000061 RID: 97
		private bool C0AA1;

		// Token: 0x04000062 RID: 98
		private bool bool_0;

		// Token: 0x04000063 RID: 99
		private long long_1;

		// Token: 0x04000064 RID: 100
		private long long_2;

		// Token: 0x04000065 RID: 101
		private string[] string_3 = new string[] { ".MP3", ".WMA", ".MP2", ".OGG", ".MP4", ".FLAC" };

		// Token: 0x04000066 RID: 102
		public bool progressbarFlag;

		// Token: 0x04000067 RID: 103
		private string string_4;

		// Token: 0x04000068 RID: 104
		private StreamWriter streamWriter_0;

		// Token: 0x04000069 RID: 105
		private long long_3;

		// Token: 0x0400006A RID: 106
		public bool waitFlag;

		// Token: 0x0400006B RID: 107
		private bool bool_1;

		// Token: 0x0400006C RID: 108
		private bool bool_2 = true;

		// Token: 0x0400006D RID: 109
		[CompilerGenerated]
		private long long_4;

		// Token: 0x0400006E RID: 110
		[CompilerGenerated]
		private static Func<KeyValuePair<string, long>, long> B1AAA;

		// Token: 0x0400006F RID: 111
		[CompilerGenerated]
		private static Func<KeyValuePair<string, long>, string> C1AA1;

		// Token: 0x0200000F RID: 15
		private enum Enum0
		{
			// Token: 0x04000071 RID: 113
			FolderScanned,
			// Token: 0x04000072 RID: 114
			FolderSkipped,
			// Token: 0x04000073 RID: 115
			FileFound,
			// Token: 0x04000074 RID: 116
			FileSkipped
		}
	}
}
