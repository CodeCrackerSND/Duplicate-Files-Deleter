namespace DuplicateFilesDeleter
{
	// Token: 0x02000002 RID: 2
	public partial class Form2 : global::System.Windows.Forms.Form
	{
		// Token: 0x06000007 RID: 7 RVA: 0x00002097 File Offset: 0x00000297
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002BE4 File Offset: 0x00000DE4
		private void InitializeComponent()
		{
			this.icontainer_0 = new global::System.ComponentModel.Container();
			this.name = new global::System.Windows.Forms.Label();
			this.version = new global::System.Windows.Forms.Label();
			this.copyright = new global::System.Windows.Forms.Label();
			this.contextMenuStrip1 = new global::System.Windows.Forms.ContextMenuStrip(this.icontainer_0);
			this.CAAA1 = new global::System.Windows.Forms.ToolStripMenuItem();
			this.cutToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.copyToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.pasteToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.selectAllToolStripMenuItem = new global::System.Windows.Forms.ToolStripMenuItem();
			this.BAAAA = new global::System.Windows.Forms.LinkLabel();
			this.contextMenuStrip1.SuspendLayout();
			base.SuspendLayout();
			this.name.AutoSize = true;
			this.name.Location = new global::System.Drawing.Point(12, 9);
			this.name.Name = "name";
			this.name.Size = new global::System.Drawing.Size(97, 13);
			this.name.TabIndex = 1;
			this.name.Text = "DuplicateFileFinder";
			this.version.AutoSize = true;
			this.version.Location = new global::System.Drawing.Point(12, 31);
			this.version.Name = "version";
			this.version.Size = new global::System.Drawing.Size(77, 13);
			this.version.TabIndex = 2;
			this.version.Text = "version:1.0.0.1";
			this.copyright.AutoSize = true;
			this.copyright.Location = new global::System.Drawing.Point(12, 53);
			this.copyright.Name = "copyright";
			this.copyright.Size = new global::System.Drawing.Size(74, 13);
			this.copyright.TabIndex = 3;
			this.copyright.Text = "Copyright:*****";
			this.contextMenuStrip1.Items.AddRange(new global::System.Windows.Forms.ToolStripItem[] { this.CAAA1, this.cutToolStripMenuItem, this.copyToolStripMenuItem, this.pasteToolStripMenuItem, this.selectAllToolStripMenuItem });
			this.contextMenuStrip1.Name = "contextMenuStrip1";
			this.contextMenuStrip1.Size = new global::System.Drawing.Size(123, 114);
			this.contextMenuStrip1.Opened += new global::System.EventHandler(this.contextMenuStrip1_Opened);
			this.CAAA1.Enabled = false;
			this.CAAA1.Name = "undo";
			this.CAAA1.Size = new global::System.Drawing.Size(122, 22);
			this.CAAA1.Text = "Undo";
			this.cutToolStripMenuItem.Enabled = false;
			this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
			this.cutToolStripMenuItem.Size = new global::System.Drawing.Size(122, 22);
			this.cutToolStripMenuItem.Text = "Cut";
			this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
			this.copyToolStripMenuItem.Size = new global::System.Drawing.Size(122, 22);
			this.copyToolStripMenuItem.Text = "Copy";
			this.copyToolStripMenuItem.Click += new global::System.EventHandler(this.copyToolStripMenuItem_Click);
			this.pasteToolStripMenuItem.Enabled = false;
			this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
			this.pasteToolStripMenuItem.Size = new global::System.Drawing.Size(122, 22);
			this.pasteToolStripMenuItem.Text = "Paste";
			this.selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
			this.selectAllToolStripMenuItem.Size = new global::System.Drawing.Size(122, 22);
			this.selectAllToolStripMenuItem.Text = "Select All";
			this.selectAllToolStripMenuItem.Click += new global::System.EventHandler(this.selectAllToolStripMenuItem_Click);
			this.BAAAA.AutoSize = true;
			this.BAAAA.Location = new global::System.Drawing.Point(12, 79);
			this.BAAAA.Name = "website";
			this.BAAAA.Size = new global::System.Drawing.Size(87, 13);
			this.BAAAA.TabIndex = 6;
			this.BAAAA.TabStop = true;
			this.BAAAA.Text = "http://baidu.com";
			this.BAAAA.LinkClicked += new global::System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.BAAAA_LinkClicked);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			this.AutoSize = true;
			base.ClientSize = new global::System.Drawing.Size(248, 125);
			base.Controls.Add(this.name);
			base.Controls.Add(this.BAAAA);
			base.Controls.Add(this.copyright);
			base.Controls.Add(this.version);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedToolWindow;
			base.Name = "Form2";
			this.Text = "About";
			this.contextMenuStrip1.ResumeLayout(false);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000001 RID: 1
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x04000002 RID: 2
		private global::System.Windows.Forms.Label name;

		// Token: 0x04000003 RID: 3
		private global::System.Windows.Forms.Label version;

		// Token: 0x04000004 RID: 4
		private global::System.Windows.Forms.Label copyright;

		// Token: 0x04000005 RID: 5
		private global::System.Windows.Forms.LinkLabel BAAAA;

		// Token: 0x04000006 RID: 6
		private global::System.Windows.Forms.ToolStripMenuItem CAAA1;

		// Token: 0x04000007 RID: 7
		private global::System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;

		// Token: 0x04000008 RID: 8
		private global::System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;

		// Token: 0x04000009 RID: 9
		private global::System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;

		// Token: 0x0400000A RID: 10
		private global::System.Windows.Forms.ToolStripMenuItem selectAllToolStripMenuItem;

		// Token: 0x0400000B RID: 11
		private global::System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
	}
}
