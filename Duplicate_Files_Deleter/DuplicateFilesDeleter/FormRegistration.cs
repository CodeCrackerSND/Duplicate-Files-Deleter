using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DuplicateFilesDeleter
{
	// Token: 0x0200001F RID: 31
	public partial class FormRegistration : Form
	{
		// Token: 0x06000175 RID: 373 RVA: 0x00002AEA File Offset: 0x00000CEA
		public FormRegistration()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00002507 File Offset: 0x00000707
		private void buttonGetLicense_Click(object sender, EventArgs e)
		{
			Process.Start("http://www.DuplicateFilesDeleter.com/Order.php");
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000DA40 File Offset: 0x0000BC40
		private void buttonValidate_Click(object sender, EventArgs e)
		{
			if (!Validator.IsValid(this.textBoxLicense.Text))
			{
				MessageBox.Show("Key license is not valid", "Validation failed", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				base.Close();
				return;
			}
			FormRegistration.licensed = true;
			MessageBox.Show("Thank you for licensing! Enjoy", "Validation performed", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			Registry.CurrentUser.OpenSubKey("SOFTWARE", true).OpenSubKey(TrialVerify.appdir, true).SetValue("key", this.textBoxLicense.Text);
			base.Close();
		}

		// Token: 0x04000144 RID: 324
		public static bool licensed;
	}
}
