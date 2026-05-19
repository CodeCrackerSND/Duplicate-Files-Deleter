using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using DuplicateFilesDeleter3;

namespace DuplicateFilesDeleter
{
	// Token: 0x02000002 RID: 2
	public partial class Form2 : Form
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002B88 File Offset: 0x00000D88
		public Form2()
		{
			this.InitializeComponent();
			this.name.Text = "Duplicate Files Deleter";
			this.version.Text = "5.8.5";
			this.BAAAA.Text = "http://www.DuplicateFilesDeleter.com";
			this.copyright.Text = SiteInfo.Copyright;
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002088 File Offset: 0x00000288
		private void BAAAA_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("http://www.DuplicateFilesDeleter.com");
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002088 File Offset: 0x00000288
		private void method_0(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start("http://www.DuplicateFilesDeleter.com");
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002095 File Offset: 0x00000295
		private void contextMenuStrip1_Opened(object sender, EventArgs e)
		{
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002095 File Offset: 0x00000295
		private void copyToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002095 File Offset: 0x00000295
		private void selectAllToolStripMenuItem_Click(object sender, EventArgs e)
		{
		}
	}
}
