using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace DuplicateFilesDeleter3
{
	// Token: 0x0200000C RID: 12
	public partial class Expired : Form
	{
		// Token: 0x06000090 RID: 144 RVA: 0x000024F9 File Offset: 0x000006F9
		public Expired()
		{
			this.InitializeComponent();
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00002507 File Offset: 0x00000707
		private void getBtn_Click(object sender, EventArgs e)
		{
			Process.Start("http://www.DuplicateFilesDeleter.com/Order.php");
		}
	}
}
