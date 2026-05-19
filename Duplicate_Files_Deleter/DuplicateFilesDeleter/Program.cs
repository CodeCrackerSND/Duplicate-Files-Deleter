using System;
using System.Windows.Forms;

namespace DuplicateFilesDeleter
{
	// Token: 0x02000021 RID: 33
	internal static class Program
	{
		// Token: 0x06000180 RID: 384 RVA: 0x00002B5E File Offset: 0x00000D5E
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
