using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using WinShell;

namespace DuplicateFilesDeleter
{
	// Token: 0x02000017 RID: 23
	internal class ScanFileManager
	{
		// Token: 0x06000130 RID: 304 RVA: 0x000028F4 File Offset: 0x00000AF4
		public ScanFileManager(Form frm)
		{
			this.form_0 = frm;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00002903 File Offset: 0x00000B03
		public ScanFileManager(Form frm, TextBox tx)
		{
			this.form_0 = frm;
			this.textBox_0 = tx;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00009518 File Offset: 0x00007718
		public void scan(TreeView scantree)
		{
			IntPtr intPtr;
			this.iDeskTop = API.GetDesktopFolder(out intPtr);
			TreeNode treeNode = new TreeNode("Desktop");
			treeNode.Tag = new ShellItem(intPtr, this.iDeskTop);
			treeNode.Nodes.Add("...");
			scantree.Nodes.Add(treeNode);
			treeNode.Expand();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00009574 File Offset: 0x00007774
		public void Tree1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
		{
			if (e.Node.Nodes.Count != 1)
			{
				return;
			}
			if (e.Node.FirstNode.Text != "...")
			{
				return;
			}
			e.Node.Nodes.Clear();
			ShellItem shellItem = (ShellItem)e.Node.Tag;
			IShellFolder shellFolder = shellItem.ShellFolder;
			IntPtr zero = IntPtr.Zero;
			if (shellFolder.EnumObjects(this.form_0.Handle, SHCONTF.FOLDERS, out zero) == 0)
			{
				IEnumIDList enumIDList = (IEnumIDList)Marshal.GetObjectForIUnknown(zero);
				IntPtr intPtr;
				int num;
				while (enumIDList.Next(1U, out intPtr, out num) == 0U)
				{
					if (num != 1)
					{
						break;
					}
					string nameByIShell = API.GetNameByIShell(shellFolder, intPtr);
					IShellFolder shellFolder2 = null;
					try
					{
					shellFolder.BindToObject(intPtr, IntPtr.Zero, ref Guids.IID_IShellFolder, out shellFolder2);
					}
					catch(Exception exc)
					{
					
					}
					
					TreeNode treeNode = new TreeNode(nameByIShell);
					if (shellFolder2!=null)
					treeNode.Tag = new ShellItem(intPtr, shellFolder2);
					
					treeNode.Nodes.Add("...");
					e.Node.Nodes.Add(treeNode);
				}
			}
		}

		// Token: 0x06000134 RID: 308 RVA: 0x00009678 File Offset: 0x00007878
		public string GetAbsolutePath(TreeNode currentNode)
		{
			ShellItem shellItem = (ShellItem)currentNode.Tag;
			IntPtr pidl = shellItem.PIDL;
			string text;
			if (currentNode.Parent != null)
			{
				IShellFolder shellFolder = ((ShellItem)currentNode.Parent.Tag).ShellFolder;
				text = API.GetPathByIShell(shellFolder, ((ShellItem)currentNode.Tag).PIDL);
			}
			else
			{
				text = API.GetSpecialFolderPath(this.form_0.Handle, ShellSpecialFolders.DESKTOPDIRECTORY);
			}
			if (!text.EndsWith("\\"))
			{
				text += "\\";
			}
			return text;
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00002919 File Offset: 0x00000B19
		public void shutdown(object sender, EventArgs e)
		{
			this.form_0.Close();
		}

		// Token: 0x040000E9 RID: 233
		private readonly Form form_0;

		// Token: 0x040000EA RID: 234
		public IShellFolder iDeskTop;

		// Token: 0x040000EB RID: 235
		private TextBox textBox_0;
	}
}
