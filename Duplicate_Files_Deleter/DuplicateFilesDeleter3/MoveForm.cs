using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001E RID: 30
	public partial class MoveForm : Form
	{
		// Token: 0x06000170 RID: 368 RVA: 0x00002AAB File Offset: 0x00000CAB
		public MoveForm()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000171 RID: 369 RVA: 0x00002AB9 File Offset: 0x00000CB9
		public string NewPath
		{
			get
			{
				return this.directoryBox.Text.Trim();
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000D540 File Offset: 0x0000B740
		private void browseBtn_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			folderBrowserDialog.Description = "Select directory to move files";
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				this.directoryBox.Text = folderBrowserDialog.SelectedPath;
			}
		}
	}
}
