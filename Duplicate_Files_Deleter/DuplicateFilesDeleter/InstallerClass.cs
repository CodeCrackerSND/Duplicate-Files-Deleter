using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Diagnostics;
using System.IO;
using System.Reflection;

namespace DuplicateFilesDeleter
{
	// Token: 0x02000020 RID: 32
	[RunInstaller(true)]
	public class InstallerClass : Installer
	{
		// Token: 0x0600017A RID: 378 RVA: 0x00002B17 File Offset: 0x00000D17
		public InstallerClass()
		{
			base.Committed += this.InstallerClass_Committed;
			base.Committing += this.InstallerClass_Committing;
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00002095 File Offset: 0x00000295
		private void InstallerClass_Committing(object sender, InstallEventArgs e)
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000DD40 File Offset: 0x0000BF40
		private void InstallerClass_Committed(object sender, InstallEventArgs e)
		{
			try
			{
				Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location));
				Process.Start(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "\\Duplicate_Files_Deleter.exe");
			}
			catch
			{
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00002B43 File Offset: 0x00000D43
		public override void Install(IDictionary savedState)
		{
			base.Install(savedState);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00002B4C File Offset: 0x00000D4C
		public override void Commit(IDictionary savedState)
		{
			base.Commit(savedState);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00002B55 File Offset: 0x00000D55
		public override void Rollback(IDictionary savedState)
		{
			base.Rollback(savedState);
		}
	}
}
