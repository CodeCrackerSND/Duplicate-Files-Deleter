namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001E RID: 30
	public partial class MoveForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00002ACB File Offset: 0x00000CCB
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000D578 File Offset: 0x0000B778
		private void InitializeComponent()
		{
			this.label1 = new global::System.Windows.Forms.Label();
			this.label2 = new global::System.Windows.Forms.Label();
			this.directoryBox = new global::System.Windows.Forms.TextBox();
			this.browseBtn = new global::System.Windows.Forms.Button();
			this.okBtn = new global::System.Windows.Forms.Button();
			this.label3 = new global::System.Windows.Forms.Label();
			this.BAAAA = new global::System.Windows.Forms.Button();
			this.CAAA1 = new global::System.Windows.Forms.CheckBox();
			base.SuspendLayout();
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(12, 21);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(107, 12);
			this.label1.TabIndex = 0;
			this.label1.Text = "Select Directory:";
			this.label2.AutoSize = true;
			this.label2.Location = new global::System.Drawing.Point(106, 103);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(197, 12);
			this.label2.TabIndex = 1;
			this.label2.Text = "Do you really want to move files";
			this.directoryBox.Location = new global::System.Drawing.Point(14, 42);
			this.directoryBox.Name = "directoryBox";
			this.directoryBox.Size = new global::System.Drawing.Size(308, 21);
			this.directoryBox.TabIndex = 2;
			this.browseBtn.Location = new global::System.Drawing.Point(328, 38);
			this.browseBtn.Name = "browseBtn";
			this.browseBtn.Size = new global::System.Drawing.Size(75, 27);
			this.browseBtn.TabIndex = 3;
			this.browseBtn.Text = "Browse";
			this.browseBtn.UseVisualStyleBackColor = true;
			this.browseBtn.Click += new global::System.EventHandler(this.browseBtn_Click);
			this.okBtn.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.okBtn.Location = new global::System.Drawing.Point(117, 170);
			this.okBtn.Name = "okBtn";
			this.okBtn.Size = new global::System.Drawing.Size(90, 27);
			this.okBtn.TabIndex = 4;
			this.okBtn.Text = "OK";
			this.okBtn.UseVisualStyleBackColor = true;
			this.label3.AutoSize = true;
			this.label3.ForeColor = global::System.Drawing.Color.Red;
			this.label3.Location = new global::System.Drawing.Point(32, 124);
			this.label3.Name = "label3";
			this.label3.Size = new global::System.Drawing.Size(347, 24);
			this.label3.TabIndex = 5;
			this.label3.Text = "Attention! \r\nThere is no option to move your files back automatically!";
			this.label3.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			this.BAAAA.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.BAAAA.Location = new global::System.Drawing.Point(213, 170);
			this.BAAAA.Name = "cancelBtn";
			this.BAAAA.Size = new global::System.Drawing.Size(90, 27);
			this.BAAAA.TabIndex = 6;
			this.BAAAA.Text = "Cancel";
			this.BAAAA.UseVisualStyleBackColor = true;
			this.CAAA1.AutoSize = true;
			this.CAAA1.Location = new global::System.Drawing.Point(14, 69);
			this.CAAA1.Name = "checkBox1";
			this.CAAA1.Size = new global::System.Drawing.Size(174, 16);
			this.CAAA1.TabIndex = 7;
			this.CAAA1.Text = "Preserve Folder Structure";
			this.CAAA1.UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(413, 208);
			base.Controls.Add(this.CAAA1);
			base.Controls.Add(this.BAAAA);
			base.Controls.Add(this.label3);
			base.Controls.Add(this.okBtn);
			base.Controls.Add(this.browseBtn);
			base.Controls.Add(this.directoryBox);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.label1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "MoveForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Move duplicate files to specified directory";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400013B RID: 315
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x0400013C RID: 316
		private global::System.Windows.Forms.Label label1;

		// Token: 0x0400013D RID: 317
		private global::System.Windows.Forms.Label label2;

		// Token: 0x0400013E RID: 318
		private global::System.Windows.Forms.TextBox directoryBox;

		// Token: 0x0400013F RID: 319
		private global::System.Windows.Forms.Button browseBtn;

		// Token: 0x04000140 RID: 320
		private global::System.Windows.Forms.Button okBtn;

		// Token: 0x04000141 RID: 321
		private global::System.Windows.Forms.Label label3;

		// Token: 0x04000142 RID: 322
		private global::System.Windows.Forms.Button BAAAA;

		// Token: 0x04000143 RID: 323
		private global::System.Windows.Forms.CheckBox CAAA1;
	}
}
