using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DuplicateFilesDeleter3
{
	// Token: 0x0200000B RID: 11
	public partial class EditFilter : Form
	{
		// Token: 0x06000087 RID: 135 RVA: 0x0000246F File Offset: 0x0000066F
		public EditFilter(string title, string left)
		{
			this.InitializeComponent();
			this.Text = title;
			this.CAAA1.Text = left;
			this.string_1 = "";
			this.string_0 = "";
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000024A6 File Offset: 0x000006A6
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000024AE File Offset: 0x000006AE
		public string MaskText
		{
			get
			{
				return this.string_1;
			}
			set
			{
				this.maskBox.Text = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000024BC File Offset: 0x000006BC
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000024C4 File Offset: 0x000006C4
		public string DescripText
		{
			get
			{
				return this.string_0;
			}
			set
			{
				this.descripBox.Text = value;
			}
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003698 File Offset: 0x00001898
		private void CAAA1_Click(object sender, EventArgs e)
		{
			if (this.maskBox.Text == "")
			{
				MessageBox.Show("Please add one or more symbols to the mask", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				return;
			}
			this.string_1 = this.maskBox.Text;
			this.string_0 = this.descripBox.Text;
			base.Close();
		}

		// Token: 0x0600008D RID: 141 RVA: 0x000024D2 File Offset: 0x000006D2
		private void rightBtn_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0400004A RID: 74
		private string string_0;

		// Token: 0x0400004B RID: 75
		private string string_1;
	}
}
