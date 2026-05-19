using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001D RID: 29
	public partial class RenameForm : Form
	{
		// Token: 0x06000167 RID: 359 RVA: 0x0000CD78 File Offset: 0x0000AF78
		public RenameForm(int n)
		{
			this.InitializeComponent();
			this.int_0 = n;
			this.FixName = new string[2];
			this.prefixChoose.Checked = true;
			this.warnLabel.Text = "Do you really want to rename " + n + " file? ";
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00002A4D File Offset: 0x00000C4D
		private void prefixChoose_CheckedChanged(object sender, EventArgs e)
		{
			if (this.prefixChoose.Checked)
			{
				this.BAAAA.Text = "Rename Files with a Prefix:";
				this.sampleLabel.Text = this.CAAA1.Text + "Filename.ext";
			}
		}

		// Token: 0x06000169 RID: 361 RVA: 0x0000CDD0 File Offset: 0x0000AFD0
		private void postfixChoose_CheckedChanged(object sender, EventArgs e)
		{
			if (this.postfixChoose.Checked)
			{
				this.BAAAA.Text = "Rename Files with a Postfix:";
				this.sampleLabel.Text = "Filename" + this.CAAA1.Text + ".ext";
			}
		}

		// Token: 0x0600016A RID: 362 RVA: 0x0000CE20 File Offset: 0x0000B020
		private void CAAA1_TextChanged(object sender, EventArgs e)
		{
			if (this.prefixChoose.Checked)
			{
				this.sampleLabel.Text = this.CAAA1.Text + "Filename.ext";
			}
			if (this.postfixChoose.Checked)
			{
				this.sampleLabel.Text = "Filename" + this.CAAA1.Text + ".ext";
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000024D2 File Offset: 0x000006D2
		private void cancelBtn_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		// Token: 0x0600016C RID: 364 RVA: 0x0000CE8C File Offset: 0x0000B08C
		private string method_0(string string_0)
		{
			string text = "";
			if (this.prefixChoose.Checked)
			{
				text = this.CAAA1.Text + string_0;
			}
			if (this.postfixChoose.Checked)
			{
				text = "Filename" + this.CAAA1.Text + ".ext";
			}
			return text;
		}

		// Token: 0x0600016D RID: 365 RVA: 0x0000CEEC File Offset: 0x0000B0EC
		private void sureBtn_Click(object sender, EventArgs e)
		{
			string[] array = new string[2];
			array[0] = this.CAAA1.Text;
			if (this.prefixChoose.Checked)
			{
				array[1] = "pre";
			}
			if (this.postfixChoose.Checked)
			{
				array[1] = "post";
			}
			this.FixName = array;
			base.Close();
		}

		// Token: 0x0400012F RID: 303
		public string[] FixName;

		// Token: 0x04000130 RID: 304
		private int int_0;
	}
}
