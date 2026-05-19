using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Security.Principal;
using System.Threading;
using System.Windows.Forms;
using config;
using DuplicateFilesDeleter.Finding;
using DuplicateFilesDeleter3;
using Microsoft.Win32;

namespace DuplicateFilesDeleter
{
	// Token: 0x02000011 RID: 17
	public partial class Form1 : Form
	{
		// Token: 0x060000BF RID: 191 RVA: 0x00005058 File Offset: 0x00003258
		public Form1()
		{
			this.InitializeComponent();
			this.minunitBox.SelectedIndex = 0;
			this.maxunitBox.SelectedIndex = 0;
			this.minsizeBox.Enabled = false;
			this.minunitBox.Enabled = false;
			this.maxsizeBox.Enabled = false;
			this.maxunitBox.Enabled = false;
			this.timer_0.Enabled = true;
			this.timer_0.Interval = 200;
			this.BCAAA.Interval = 1000;
			this.BCAAA.Enabled = false;
			Form1.stopFlag = true;
			FileFinder fileFinder = this.fileFinder_0;
			fileFinder.InsertListView = (InsertListViewHandle)Delegate.Combine(fileFinder.InsertListView, new InsertListViewHandle(this.method_10));
			this.method_13();
		}

		// Token: 0x1700003F RID: 63
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x000025E8 File Offset: 0x000007E8
		public static string[] FixText
		{
			set
			{
				Form1.string_0 = value;
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x000025F0 File Offset: 0x000007F0
		private static void smethod_0()
		{
			MessageBox.Show("Please buy full version to perform operation :(", "Please buy full version :(", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00002605 File Offset: 0x00000805
		private void Form1_Load(object sender, EventArgs e)
		{
			this.method_0();
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x000051B8 File Offset: 0x000033B8
		public bool IsAdmin()
		{
			WindowsPrincipal windowsPrincipal = new WindowsPrincipal(WindowsIdentity.GetCurrent());
			return windowsPrincipal.IsInRole(WindowsBuiltInRole.Administrator);
		}

		// Token: 0x060000C4 RID: 196 RVA: 0x000051DC File Offset: 0x000033DC
		private void method_0()
		{
			if (!this.IsAdmin())
			{
				this.method_17("To run Duplicate Files Deleter correctly you need to open it As Admin:" + Environment.NewLine + "Right click on the program shortcut or program .exe file, and click on Run as administrator");
			}
			this.scanFileManager_0 = new ScanFileManager(this);
			this.scanFileManager_0.scan(this.treeView1);
			IniFiles iniFiles = new IniFiles("config");
			iniFiles.ReadConfig();
			if (SystemSetting.MaximizeGuiOnStart)
			{
				base.WindowState = FormWindowState.Maximized;
			}
			this.Text = "Duplicate Files Deleter 5.8.5";
			//if (!this.method_1())
			//{
			//	this.Text += " - trial version with limited functionality";
			//}
			//else
			//{
				this.labelTrialVersion.Visible = false;
				this.buttonBuyFullVersion.Visible = false;
			//}
			this.method_25();
			this.method_2();
		}

		// Token: 0x060000C5 RID: 197 RVA: 0x00005298 File Offset: 0x00003498
		private bool method_1()
		{
			bool flag;
			try
			{
				RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE", true);
				RegistryKey registryKey2 = registryKey.OpenSubKey(TrialVerify.appdir, true);
				if (registryKey2 == null)
				{
					registryKey.CreateSubKey(TrialVerify.appdir);
					registryKey2 = registryKey.OpenSubKey(TrialVerify.appdir, true);
				}
				string text = registryKey2.GetValue("key", "").ToString();
				flag = text != null && Validator.IsValid(text);
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x0000531C File Offset: 0x0000351C
		private bool method_2()
		{
			if (this.method_1())
			{
				return true;
			}
			TrialVerify trialVerify = new TrialVerify();
			if (!trialVerify.TrialValidate())
			{
				this.method_3();
				Process.Start("http://www.DuplicateFilesDeleter.com/Order.php");
				this.bool_2 = false;
			}
			else
			{
				this.bool_2 = true;
			}
			return this.bool_2;
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x0000260D File Offset: 0x0000080D
		private static void smethod_1(TrialVerify trialVerify_0)
		{
			MessageBox.Show("Only " + trialVerify_0.RemainDays + " days left to trial :(", "Trial expiration reminder", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00002637 File Offset: 0x00000837
		private void method_3()
		{
			MessageBox.Show("The software has expired :( " + Environment.NewLine + "Please buy full version", "The software has expired", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x0000265B File Offset: 0x0000085B
		public void Tree1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
		{
			this.scanFileManager_0.Tree1_BeforeExpand(sender, e);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00005368 File Offset: 0x00003568
		private void BAAAA(int int_1)
		{
			if (base.InvokeRequired)
			{
				Form1.Delegate0 @delegate = new Form1.Delegate0(this.BAAAA);
				try
				{
					base.Invoke(@delegate, new object[] { int_1 });
					return;
				}
				catch
				{
					return;
				}
			}
			this.progressBar.Value = int_1;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000053C4 File Offset: 0x000035C4
		private void CAAA1()
		{
			base.Invoke(new Action<string>(this.method_29), new object[] { 0 + "%" });
			while (!Form1.stopFlag)
			{
				long fileScanned = FindSummary.FileScanned;
				if (fileScanned != 0L)
				{
					long haveScannedCounts = this.fileFinder_0.HaveScannedCounts;
					base.Invoke(new Action<string>(this.method_31), new object[] { haveScannedCounts.ToString() });
					int num = (int)(100L * haveScannedCounts / fileScanned);
					this.BAAAA(num);
					base.Invoke(new Action<string>(this.method_29), new object[] { num.ToString() + "%" });
					if (haveScannedCounts == fileScanned)
					{
						return;
					}
				}
			}
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000054A8 File Offset: 0x000036A8
		private void method_4()
		{
			FindSummary.Reset();
			this.findFilters_0.IncludeFolder = this.string_3;
			this.findFilters_0.ExcluedFolder = this.B6AAA;
			this.findFilters_0.IncludeFileType = this.string_2;
			this.findFilters_0.ExcludeFileType = this.string_1;
			this.findFilters_0.IsHaveMin = this.bool_1;
			this.findFilters_0.IsHaveMax = this.bool_0;
			this.findFilters_0.MinSize = this.long_1;
			this.findFilters_0.MaxSize = this.long_0;
			this.progressBarThread = new Thread(new ThreadStart(this.CAAA1));
			this.progressBarThread.IsBackground = true;
			this.progressBarThread.Start();
			try
			{
				this.fileFinder_0.Find(this.findFilters_0);
			}
			catch (Exception)
			{
			}
			base.Invoke(new Action<string>(this.method_30), new object[] { "Start Scan" });
			if (Form1.stopFlag)
			{
				Form1.StatusText = "Scan Interrupted.";
			}
			else
			{
				Form1.StatusText = "Scan Finished.";
			}
			this.BCAAA.Enabled = false;
			this.fileFinder_0.waitFlag = false;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000055F0 File Offset: 0x000037F0
		private void method_5()
		{
			int count = this.includeList.Items.Count;
			int count2 = this.excludeList.Items.Count;
			this.string_3 = new string[count];
			for (int i = 0; i < count; i++)
			{
				this.string_3[i] = this.includeList.Items[i].ToString();
			}
			this.B6AAA = new string[count2];
			for (int j = 0; j < count2; j++)
			{
				this.B6AAA[j] = this.excludeList.Items[j].ToString();
			}
		}

		// Token: 0x060000CE RID: 206 RVA: 0x0000568C File Offset: 0x0000388C
		private void method_6()
		{
			if (this.excludeFiltersBox.Text == "")
			{
				this.string_1 = null;
			}
			else
			{
				this.string_1 = this.excludeFiltersBox.Text.Split(new char[] { ';', '*' }, StringSplitOptions.RemoveEmptyEntries);
			}
			if (!(this.includeFiltersBox.Text == "*.*;") && !(this.includeFiltersBox.Text == ""))
			{
				this.string_2 = this.includeFiltersBox.Text.Split(new char[] { ';', '*' }, StringSplitOptions.RemoveEmptyEntries);
			}
			else
			{
				this.string_2 = null;
			}
			this.bool_1 = this.checkMinSize.Checked;
			this.bool_0 = this.checkMaxSize.Checked;
			this.long_1 = this.method_20(this.minsizeBox.Text, this.minunitBox.SelectedIndex);
			this.long_0 = this.method_20(this.maxsizeBox.Text, this.maxunitBox.SelectedIndex);
		}

		// Token: 0x060000CF RID: 207 RVA: 0x000057A8 File Offset: 0x000039A8
		private bool method_7()
		{
			if (this.includeList.Items.Count == 0)
			{
				return false;
			}
			if (this.findFilters_0.IsHaveMin && this.findFilters_0.IsHaveMax && this.findFilters_0.MinSize >= this.findFilters_0.MaxSize)
			{
				MessageBox.Show("The min file size must be less than the max file size!", "Not proper filters!");
				return false;
			}
			return true;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00005810 File Offset: 0x00003A10
		private void method_8()
		{
			this.int_0 = 0;
			this.BCAAA.Enabled = true;
			Form1.stopFlag = false;
			this.progressBar.Value = 0;
			this.fileFinder_0.HaveScannedCounts = 0L;
			this.listView1.Items.Clear();
			this.start.Text = "Stop";
			this.dictionary_0 = new Dictionary<int, ListViewItem>();
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x0000266A File Offset: 0x0000086A
		private void start_Click(object sender, EventArgs e)
		{
			this.method_9();
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00005884 File Offset: 0x00003A84
		private void method_9()
		{
			/*if (!this.method_2())
			{
				return;
			}*/
			try
			{
				if (this.start.Text == "Start Scan")
				{
					if (this.method_7())
					{
						if (FileSearchConfig.MusicTagsComparison && (this.includeFiltersBox.Text == null || this.includeFiltersBox.Text == ""))
						{
							MessageBox.Show("Please add one or more file mask.");
						}
						else
						{
							this.method_8();
							this.method_5();
							this.method_6();
							this.scanThread = new Thread(new ThreadStart(this.method_4));
							this.scanThread.IsBackground = true;
							this.scanThread.Start();
							Thread.Sleep(100);
						}
					}
				}
				else if (this.start.Text == "Stop")
				{
					this.start.Text = "Start Scan";
					Form1.stopFlag = true;
					this.BCAAA.Enabled = false;
					if (!this.progressBarThread.IsAlive)
					{
						this.progressBarThread.Abort();
					}
					if (!this.scanThread.IsAlive)
					{
						this.scanThread.Abort();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x000059D0 File Offset: 0x00003BD0
		private void method_10(DuplicateFile duplicateFile_0)
		{
			base.Invoke(new Action<DuplicateFile>(this.method_11), new object[] { duplicateFile_0 });
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000059FC File Offset: 0x00003BFC
		private void method_11(DuplicateFile duplicateFile_0)
		{
			string[] array = new string[]
			{
				duplicateFile_0.Name,
				duplicateFile_0.Directory,
				duplicateFile_0.GroupID.ToString(),
				FindSummary.RealSize(duplicateFile_0.Size),
				duplicateFile_0.Modified.ToString()
			};
			ListViewItem listViewItem = new ListViewItem(array);
			listViewItem.BackColor = duplicateFile_0.GroupColor;
			this.listView1.Items.Add(listViewItem);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00002672 File Offset: 0x00000872
		private void clearResult_Click(object sender, EventArgs e)
		{
			this.listView1.Items.Clear();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00005A80 File Offset: 0x00003C80
		private void B0AAA(object sender, ItemCheckedEventArgs e)
		{
			try
			{
				string text = e.Item.SubItems[1].Text + e.Item.SubItems[0].Text;
				FileInfo fileInfo = new FileInfo(text);
				if (e.Item.Checked)
				{
					FindSummary.SelectCounts += 1L;
					FindSummary.SelectDiskSpace += fileInfo.Length;
					FindSummary.SelectedFiles.Add(text);
				}
				else if (FindSummary.SelectCounts != 0L)
				{
					FindSummary.SelectCounts -= 1L;
					FindSummary.SelectDiskSpace -= fileInfo.Length;
					FindSummary.SelectedFiles.Remove(text);
				}
				this.selectDetail.Text = FindSummary.SelectCounts + " / " + FindSummary.RealSize(FindSummary.SelectDiskSpace);
				this.method_25();
				
			}
			catch
			{
			}
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00002095 File Offset: 0x00000295
		private void C0AA1(object sender, EventArgs e)
		{
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00005B8C File Offset: 0x00003D8C
		private void Form1_FormClosing(object sender, FormClosingEventArgs e)
		{
			this.method_12();
			Form1.stopFlag = true;
			try
			{
				if (this.scanThread.IsAlive)
				{
					this.scanThread.Abort();
				}
				if (this.progressBarThread.IsAlive)
				{
					this.progressBarThread.Abort();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00005BEC File Offset: 0x00003DEC
		private void method_12()
		{
			IniFiles iniFiles = new IniFiles("config");
			this.method_5();
			this.method_6();
			if (this.string_3 != null)
			{
				iniFiles.WriteString("History", "Include folders", string.Join(",", this.string_3));
			}
			if (this.B6AAA != null)
			{
				iniFiles.WriteString("History", "Exclude folders", string.Join(",", this.B6AAA));
			}
			iniFiles.WriteString("History", "Include extensions", this.includeFiltersBox.Text);
			iniFiles.WriteString("History", "Exclude extensions", this.excludeFiltersBox.Text);
			iniFiles.WriteBool("History", "Min", this.bool_1);
			iniFiles.WriteBool("History", "Max", this.bool_0);
			iniFiles.WriteString("History", "Min size", this.long_1 + "," + this.minunitBox.SelectedIndex);
			iniFiles.WriteString("History", "Max size", this.long_0 + "," + this.maxunitBox.SelectedIndex);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00005D2C File Offset: 0x00003F2C
		private void method_13()
		{
			IniFiles iniFiles = new IniFiles("config");
			string text = iniFiles.ReadString("History", "Include folders", null);
			string[] array = text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				this.includeList.Items.Add(text2);
			}
			string text3 = iniFiles.ReadString("History", "Exclude folders", null);
			string[] array3 = text3.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text4 in array3)
			{
				this.excludeList.Items.Add(text4);
			}
			this.checkMinSize.Checked = iniFiles.ReadBool("History", "Min", false);
			this.checkMaxSize.Checked = iniFiles.ReadBool("History", "Max", false);
			this.includeFiltersBox.Text = iniFiles.ReadString("History", "Include extensions", null);
			this.excludeFiltersBox.Text = iniFiles.ReadString("History", "Exclude extensions", null);
			string[] array5 = iniFiles.ReadString("History", "Min size", "0,0").Split(new char[] { ',' });
			this.minsizeBox.Text = array5[0];
			this.minunitBox.SelectedIndex = (int)Convert.ToInt16(array5[1]);
			array5 = iniFiles.ReadString("History", "Max size", "0,0").Split(new char[] { ',' });
			this.maxsizeBox.Text = array5[0];
			this.maxunitBox.SelectedIndex = (int)Convert.ToInt16(array5[1]);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00002684 File Offset: 0x00000884
		private void method_14(object sender, MouseEventArgs e)
		{
			this.method_15();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00005F08 File Offset: 0x00004108
		private void method_15()
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Include to scan";
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				string selectedPath = folderBrowserDialog.SelectedPath;
				if (!Directory.Exists(selectedPath))
				{
					return;
				}
				if (this.B8AAA.SelectedTab.Name == "include" && !this.includeList.Items.Contains(selectedPath))
				{
					this.includeList.Items.Add(selectedPath);
				}
				if (this.B8AAA.SelectedTab.Name == "exclude" && !this.excludeList.Items.Contains(selectedPath))
				{
					this.includeList.Items.Add(selectedPath);
				}
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x0000268C File Offset: 0x0000088C
		private void method_16(object sender, EventArgs e)
		{
			Form1.smethod_2();
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00005FC4 File Offset: 0x000041C4
		private static void smethod_2()
		{
			try
			{
				Process.Start("mailto:Support@KrojamSoft.com");
			}
			catch
			{
				Form1.smethod_3("If you have any questions regarding the product, purchasing, licenses etc, please don't hesitate to contact us at Support@KrojamSoft.com", "Send message to support");
			}
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00002693 File Offset: 0x00000893
		private void method_17(string string_4)
		{
			Form1.smethod_3(string_4, this.Text);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000026A1 File Offset: 0x000008A1
		private static void smethod_3(string string_4, string string_5)
		{
			MessageBox.Show(string_4, string_5, MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000026AE File Offset: 0x000008AE
		private void method_18(object sender, EventArgs e)
		{
			Form1.B1AAA();
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00006000 File Offset: 0x00004200
		private static void B1AAA()
		{
			new Form2
			{
				StartPosition = FormStartPosition.CenterScreen
			}.ShowDialog();
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000026B5 File Offset: 0x000008B5
		private void C1AA1(object sender, EventArgs e)
		{
			Form1.smethod_4();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00006024 File Offset: 0x00004224
		private static void smethod_4()
		{
			SettingForm settingForm = new SettingForm();
			settingForm.ShowDialog();
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00002095 File Offset: 0x00000295
		private void method_19(object sender, EventArgs e)
		{
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00006040 File Offset: 0x00004240
		private void AddToScan_Click(object sender, EventArgs e)
		{

			if (this.treeView1.SelectedNode!=null)
			{
			string absolutePath = this.scanFileManager_0.GetAbsolutePath(this.treeView1.SelectedNode);
			if (!Directory.Exists(absolutePath))
			{
				return;
			}
			if (this.B8AAA.SelectedTab.Name == "include" && !this.includeList.Items.Contains(absolutePath))
			{
				this.includeList.Items.Add(absolutePath);
			}
			if (this.B8AAA.SelectedTab.Name == "exclude" && !this.excludeList.Items.Contains(absolutePath))
			{
				this.excludeList.Items.Add(absolutePath);
			}
			}
			
			
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00006100 File Offset: 0x00004300
		private void remove_Click(object sender, EventArgs e)
		{
			if (this.B8AAA.SelectedTab.Name == "include")
			{
				this.includeList.Items.Remove(this.includeList.SelectedItem);
				return;
			}
			if (this.B8AAA.SelectedTab.Name == "exclude")
			{
				this.excludeList.Items.Remove(this.excludeList.SelectedItem);
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000617C File Offset: 0x0000437C
		private void clear_Click(object sender, EventArgs e)
		{
			if (this.B8AAA.SelectedTab.Name == "include")
			{
				this.includeList.Items.Clear();
				return;
			}
			if (this.B8AAA.SelectedTab.Name == "exclude")
			{
				this.excludeList.Items.Clear();
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000061E4 File Offset: 0x000043E4
		private void inTypeChoose_Click(object sender, EventArgs e)
		{
			string text;
			if (FileSearchConfig.MusicTagsComparison)
			{
				text = "File Masks";
			}
			else
			{
				text = "Please select file masks";
			}
			FilterTypesForm filterTypesForm = new FilterTypesForm(text);
			filterTypesForm.StartPosition = FormStartPosition.CenterParent;
			if (filterTypesForm.ShowDialog() == DialogResult.OK)
			{
				this.includeFiltersBox.Text = filterTypesForm.Mask;
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00006230 File Offset: 0x00004430
		private void exTypeChoose_Click(object sender, EventArgs e)
		{
			string text;
			if (FileSearchConfig.MusicTagsComparison)
			{
				text = "File Masks";
			}
			else
			{
				text = "Please select file masks";
			}
			FilterTypesForm filterTypesForm = new FilterTypesForm(text);
			filterTypesForm.StartPosition = FormStartPosition.CenterParent;
			if (filterTypesForm.ShowDialog() == DialogResult.OK)
			{
				this.excludeFiltersBox.Text = filterTypesForm.Mask;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000627C File Offset: 0x0000447C
		private long method_20(string string_4, int int_1)
		{
			long num;
			switch (int_1)
			{
			case 0:
				num = 1L;
				break;
			case 1:
				num = 1024L;
				break;
			case 2:
				num = 1048576L;
				break;
			case 3:
				num = 1073741824L;
				break;
			default:
				num = 1L;
				break;
			}
			return num * (long)Convert.ToInt32(string_4);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000026BC File Offset: 0x000008BC
		private void method_21(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000026BC File Offset: 0x000008BC
		private void method_22(object sender, KeyPressEventArgs e)
		{
			if (!char.IsDigit(e.KeyChar))
			{
				e.Handled = true;
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000026D2 File Offset: 0x000008D2
		private void B2AAA(object sender, EventArgs e)
		{
			if (!this.checkMinSize.Checked)
			{
				this.minsizeBox.Enabled = false;
				this.minunitBox.Enabled = false;
				return;
			}
			this.minsizeBox.Enabled = true;
			this.minunitBox.Enabled = true;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00002712 File Offset: 0x00000912
		private void C2AA1(object sender, EventArgs e)
		{
			if (!this.checkMaxSize.Checked)
			{
				this.maxsizeBox.Enabled = false;
				this.maxunitBox.Enabled = false;
				return;
			}
			this.maxsizeBox.Enabled = true;
			this.maxunitBox.Enabled = true;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00002752 File Offset: 0x00000952
		private void method_23(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00002752 File Offset: 0x00000952
		private void method_24(object sender, KeyPressEventArgs e)
		{
			e.Handled = true;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x000062E8 File Offset: 0x000044E8
		private void exportBtn_Click(object sender, EventArgs e)
		{
			if (!this.method_1())
			{
				Form1.smethod_0();
				return;
			}
			SaveFileDialog saveFileDialog = new SaveFileDialog();
			saveFileDialog.Filter = "Text Document(*.txt)|*.txt|All types|*.*";
			if (saveFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = saveFileDialog.FileName;
				Stream stream = File.OpenWrite(fileName);
				using (StreamWriter streamWriter = new StreamWriter(stream))
				{
					foreach (object obj in this.listView1.Items)
					{
						ListViewItem listViewItem = (ListViewItem)obj;
						streamWriter.Write(string.Concat(new string[]
						{
							listViewItem.SubItems[0].Text,
							"    ",
							listViewItem.SubItems[1].Text,
							"    ",
							listViewItem.SubItems[2].Text,
							"    ",
							listViewItem.SubItems[3].Text,
							"    ",
							listViewItem.SubItems[4].Text,
							"\n"
						}));
					}
				}
			}
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00006458 File Offset: 0x00004658
		private void deselectBtn_Click(object sender, EventArgs e)
		{
			bool flag = this.listView1.CheckedItems.Count != 0;
			foreach (object obj in this.listView1.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				listViewItem.Checked = !flag;
			}
			this.method_25();
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000064D8 File Offset: 0x000046D8
		private void method_25()
		{
			bool flag = this.listView1.CheckedItems.Count != 0;
			this.deselectBtn.Text = (flag ? "Deselect All" : "Select All");
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00006518 File Offset: 0x00004718
		private void B9AAA_Click(object sender, EventArgs e)
		{
			if (this.listView1.CheckedItems.Count == 0)
			{
				this.method_26();
				return;
			}
			foreach (object obj in this.listView1.Items)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				try
				{
					if (listViewItem.Checked)
					{
						FileInfo fileInfo = new FileInfo(listViewItem.SubItems[1].Text + listViewItem.SubItems[0].Text);
						listViewItem.Checked = false;
						fileInfo.Delete();
						listViewItem.Font = new Font(this.Font, FontStyle.Strikeout);
						listViewItem.ForeColor = Color.Red;
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000065FC File Offset: 0x000047FC
		private void renameBtn_Click(object sender, EventArgs e)
		{
			int count = this.listView1.CheckedItems.Count;
			if (count == 0)
			{
				this.method_26();
				return;
			}
			RenameForm renameForm = new RenameForm(count);
			if (renameForm.ShowDialog() == DialogResult.OK)
			{
				foreach (object obj in this.listView1.CheckedItems)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					try
					{
						string text = listViewItem.SubItems[0].Text;
						string text2 = listViewItem.SubItems[1].Text;
						string text3;
						if (renameForm.FixName[1] == "pre")
						{
							text3 = renameForm.FixName[0] + Path.GetFileNameWithoutExtension(text) + Path.GetExtension(text);
						}
						else if (renameForm.FixName[1] == "post")
						{
							text3 = Path.GetFileNameWithoutExtension(text) + renameForm.FixName[0] + Path.GetExtension(text);
						}
						else
						{
							text3 = "";
						}
						listViewItem.Checked = false;
						File.Move(text2 + text, text2 + text3);
						listViewItem.Font = new Font(this.Font, FontStyle.Strikeout);
						listViewItem.ForeColor = Color.Red;
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000275B File Offset: 0x0000095B
		private void method_26()
		{
			this.method_17("Please select at least 1 file");
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006770 File Offset: 0x00004970
		private void C9AA1_Click(object sender, EventArgs e)
		{
			if (this.listView1.CheckedItems.Count == 0)
			{
				this.method_26();
				return;
			}
			MoveForm moveForm = new MoveForm();
			if (moveForm.ShowDialog() == DialogResult.OK)
			{
				foreach (object obj in this.listView1.CheckedItems)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					try
					{
						listViewItem.Checked = false;
						string text = listViewItem.SubItems[0].Text;
						string text2 = listViewItem.SubItems[1].Text;
						if (!Directory.Exists(moveForm.NewPath))
						{
							Directory.CreateDirectory(moveForm.NewPath);
						}
						File.Move(text2 + text, moveForm.NewPath + "\\" + text);
						listViewItem.Font = new Font(this.Font, FontStyle.Strikeout);
						listViewItem.ForeColor = Color.Red;
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000024D2 File Offset: 0x000006D2
		private void exitToolStripMenuItem_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00002768 File Offset: 0x00000968
		private void B3AAA(object sender, EventArgs e)
		{
			Form1.C3AA1();
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00002507 File Offset: 0x00000707
		private static void C3AA1()
		{
			Process.Start("http://www.DuplicateFilesDeleter.com/Order.php");
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000276F File Offset: 0x0000096F
		private void validateToolStripMenuItem_Click(object sender, EventArgs e)
		{
			this.method_27();
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006890 File Offset: 0x00004A90
		private void method_27()
		{
			FormRegistration formRegistration = new FormRegistration();
			formRegistration.ShowDialog(this);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00002777 File Offset: 0x00000977
		private void method_28(ListViewItem[] listViewItem_0)
		{
			this.listView1.Items.AddRange(listViewItem_0);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000278A File Offset: 0x0000098A
		private void method_29(string string_4)
		{
			this.progressLabel.Text = string_4;
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00002798 File Offset: 0x00000998
		private void method_30(string string_4)
		{
			this.start.Text = string_4;
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000027A6 File Offset: 0x000009A6
		private void method_31(string string_4)
		{
			this.BDAAA.Text = string_4;
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00002095 File Offset: 0x00000295
		private void method_32(string string_4)
		{
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00002672 File Offset: 0x00000872
		private void method_33()
		{
			this.listView1.Items.Clear();
		}

		// Token: 0x06000104 RID: 260 RVA: 0x000027B4 File Offset: 0x000009B4
		public void setStatus(string text)
		{
			this.statusLabel.Text = text;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x000068AC File Offset: 0x00004AAC
		private void timer_0_Tick(object sender, EventArgs e)
		{
			this.setStatus(Form1.StatusText);
			this.waitingPic.Visible = false;
			if (this.fileFinder_0.waitFlag)
			{
				this.waitingPic.Parent = this.listView1;
				this.waitingPic.Location = new Point(base.Location.X + base.Width / 2 - 70, base.Location.Y + 200);
				this.waitingPic.Visible = true;
				this.waitingPic.Image = this.bitmap_0[this.C6AA1++];
				this.waitingPic.Update();
				this.waitingPic.Refresh();
				if (this.C6AA1 == 12)
				{
					this.C6AA1 = 0;
				}
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000027C2 File Offset: 0x000009C2
		private void BCAAA_Tick(object sender, EventArgs e)
		{
			this.int_0++;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006988 File Offset: 0x00004B88
		private void B4AAA(object sender, EventArgs e)
		{
			try
			{
				string text = this.listView1.SelectedItems[0].SubItems[1].Text + this.listView1.SelectedItems[0].SubItems[0].Text;
				Process.Start(text);
			}
			catch (Exception)
			{
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x000069FC File Offset: 0x00004BFC
		private void C4AA1(object sender, EventArgs e)
		{
			try
			{
				string text = this.listView1.SelectedItems[0].SubItems[1].Text + this.listView1.SelectedItems[0].SubItems[0].Text;
				Process.Start(text);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error.");
			}
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006A80 File Offset: 0x00004C80
		private void openFileInFolder_Click(object sender, EventArgs e)
		{
			try
			{
				string text = this.listView1.SelectedItems[0].SubItems[1].Text + this.listView1.SelectedItems[0].SubItems[0].Text;
				Process.Start(new ProcessStartInfo("explorer", "/select," + text));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "Error.");
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000027D2 File Offset: 0x000009D2
		private void listView1_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Right && this.listView1.SelectedItems.Count == 0)
			{
				this.CCAA1.Enabled = false;
				return;
			}
			this.CCAA1.Enabled = true;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000026AE File Offset: 0x000008AE
		private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Form1.B1AAA();
		}

		// Token: 0x0600010C RID: 268 RVA: 0x0000268C File Offset: 0x0000088C
		private void supportToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Form1.smethod_2();
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000026B5 File Offset: 0x000008B5
		private void optionsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Form1.smethod_4();
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000026B5 File Offset: 0x000008B5
		private void optionsToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			Form1.smethod_4();
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00002095 File Offset: 0x00000295
		private void method_34(object sender, LinkLabelLinkClickedEventArgs e)
		{
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00002684 File Offset: 0x00000884
		private void button1_Click(object sender, EventArgs e)
		{
			this.method_15();
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006B18 File Offset: 0x00004D18
		private void autoBtn_Click(object sender, EventArgs e)
		{
			if (!this.method_1())
			{
				Form1.smethod_0();
				return;
			}
			try
			{
				Dictionary<int, ArrayList> dictionary = new Dictionary<int, ArrayList>();
				new Dictionary<int, bool>();
				foreach (object obj in this.listView1.Items)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					int num = -1;
					int.TryParse(listViewItem.SubItems[2].Text, out num);
					if (!dictionary.ContainsKey(num))
					{
						dictionary[num] = new ArrayList();
					}
					dictionary[num].Add(listViewItem);
				}
				foreach (ArrayList arrayList in dictionary.Values)
				{
					for (int i = 0; i < arrayList.Count; i++)
					{
						if (i != arrayList.Count - 1)
						{
							((ListViewItem)arrayList[i]).Checked = true;
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000280C File Offset: 0x00000A0C
		private void longPathToolToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Process.Start("http://LongPathTool.com");
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00002768 File Offset: 0x00000968
		private void B5AAA(object sender, EventArgs e)
		{
			Form1.C3AA1();
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00002819 File Offset: 0x00000A19
		private void C5AA1(object sender, EventArgs e)
		{
			Process.Start("http://KrojamSoft.com");
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00002826 File Offset: 0x00000A26
		private void CEAA1_Click(object sender, EventArgs e)
		{
			Process.Start("http://DuplicateFilesDeleter.com/VideoGuide.php");
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00002826 File Offset: 0x00000A26
		private void watchVideoGdeuiToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Process.Start("http://DuplicateFilesDeleter.com/VideoGuide.php");
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00002833 File Offset: 0x00000A33
		private void downloadLatestVersionToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Process.Start("http://duplicatefilesdeleter.com/duplicate_files_deleter.zip");
		}

		// Token: 0x0400007D RID: 125
		public static bool stopFlag;

		// Token: 0x0400007E RID: 126
		private static string[] string_0;

		// Token: 0x0400007F RID: 127
		public static string StatusText;

		// Token: 0x04000080 RID: 128
		private readonly FindFilters findFilters_0 = new FindFilters();

		// Token: 0x04000081 RID: 129
		private readonly FileFinder fileFinder_0 = new FileFinder();

		// Token: 0x04000082 RID: 130
		private readonly Bitmap[] bitmap_0 = new Bitmap[]
		{
			Resource1._1001,
			Resource1._1002,
			Resource1._1003,
			Resource1._1004,
			Resource1._1005,
			Resource1._1006,
			Resource1._1007,
			Resource1._1008,
			Resource1._1009,
			Resource1._1010,
			Resource1._1011,
			Resource1._1012
		};

		// Token: 0x04000083 RID: 131
		private Dictionary<int, ListViewItem> dictionary_0;

		// Token: 0x04000084 RID: 132
		private string[] string_1;

		// Token: 0x04000085 RID: 133
		private string[] B6AAA;

		// Token: 0x04000086 RID: 134
		private int C6AA1;

		// Token: 0x04000087 RID: 135
		private string[] string_2;

		// Token: 0x04000088 RID: 136
		private string[] string_3;

		// Token: 0x04000089 RID: 137
		private bool bool_0;

		// Token: 0x0400008A RID: 138
		private bool bool_1;

		// Token: 0x0400008B RID: 139
		private long long_0;

		// Token: 0x0400008C RID: 140
		private long long_1;

		// Token: 0x0400008D RID: 141
		public Thread progressBarThread;

		// Token: 0x0400008E RID: 142
		private ScanFileManager scanFileManager_0;

		// Token: 0x0400008F RID: 143
		public Thread scanThread;

		// Token: 0x04000090 RID: 144
		private int int_0;

		// Token: 0x04000091 RID: 145
		private Stopwatch stopwatch_0 = new Stopwatch();

		// Token: 0x04000092 RID: 146
		private bool bool_2;

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x0600012C RID: 300
		private delegate void Delegate0(int ipos);

		// Token: 0x02000016 RID: 22
		private class Class0 : ListView
		{
			// Token: 0x0600012F RID: 303 RVA: 0x000028D4 File Offset: 0x00000AD4
			public Class0()
			{
				base.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
				base.SetStyle(ControlStyles.EnableNotifyMessage, true);
			}
		}
	}
}
