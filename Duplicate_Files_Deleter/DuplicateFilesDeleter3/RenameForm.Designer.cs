namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001D RID: 29
	public partial class RenameForm : global::System.Windows.Forms.Form
	{
		// Token: 0x0600016E RID: 366 RVA: 0x00002A8C File Offset: 0x00000C8C
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600016F RID: 367 RVA: 0x0000CF48 File Offset: 0x0000B148
		private void InitializeComponent()
		{
			this.BAAAA = new global::System.Windows.Forms.Label();
			this.CAAA1 = new global::System.Windows.Forms.TextBox();
			this.prefixChoose = new global::System.Windows.Forms.RadioButton();
			this.postfixChoose = new global::System.Windows.Forms.RadioButton();
			this.label2 = new global::System.Windows.Forms.Label();
			this.warnLabel = new global::System.Windows.Forms.Label();
			this.sureBtn = new global::System.Windows.Forms.Button();
			this.cancelBtn = new global::System.Windows.Forms.Button();
			this.sampleLabel = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.BAAAA.AutoSize = true;
			this.BAAAA.Location = new global::System.Drawing.Point(20, 29);
			this.BAAAA.Name = "label1";
			this.BAAAA.Size = new global::System.Drawing.Size(167, 12);
			this.BAAAA.TabIndex = 0;
			this.BAAAA.Text = "Rename Files with a Postfix";
			this.CAAA1.Location = new global::System.Drawing.Point(20, 60);
			this.CAAA1.Name = "fixBox";
			this.CAAA1.Size = new global::System.Drawing.Size(165, 21);
			this.CAAA1.TabIndex = 1;
			this.CAAA1.Text = "_Duplicate_";
			this.CAAA1.TextChanged += new global::System.EventHandler(this.CAAA1_TextChanged);
			this.prefixChoose.AutoSize = true;
			this.prefixChoose.Checked = true;
			this.prefixChoose.Location = new global::System.Drawing.Point(229, 57);
			this.prefixChoose.Name = "prefixChoose";
			this.prefixChoose.Size = new global::System.Drawing.Size(167, 16);
			this.prefixChoose.TabIndex = 2;
			this.prefixChoose.TabStop = true;
			this.prefixChoose.Text = "Add a Prefix to Filename";
			this.prefixChoose.UseVisualStyleBackColor = true;
			this.prefixChoose.CheckedChanged += new global::System.EventHandler(this.prefixChoose_CheckedChanged);
			this.postfixChoose.AutoSize = true;
			this.postfixChoose.Location = new global::System.Drawing.Point(229, 83);
			this.postfixChoose.Name = "postfixChoose";
			this.postfixChoose.Size = new global::System.Drawing.Size(173, 16);
			this.postfixChoose.TabIndex = 3;
			this.postfixChoose.TabStop = true;
			this.postfixChoose.Text = "Add a Postfix to Filename";
			this.postfixChoose.UseVisualStyleBackColor = true;
			this.postfixChoose.CheckedChanged += new global::System.EventHandler(this.postfixChoose_CheckedChanged);
			this.label2.AutoSize = true;
			this.label2.Font = new global::System.Drawing.Font("宋体", 9f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 134);
			this.label2.Location = new global::System.Drawing.Point(20, 87);
			this.label2.Name = "label2";
			this.label2.Size = new global::System.Drawing.Size(54, 12);
			this.label2.TabIndex = 4;
			this.label2.Text = "Sample:";
			this.warnLabel.AutoSize = true;
			this.warnLabel.Location = new global::System.Drawing.Point(99, 121);
			this.warnLabel.Name = "warnLabel";
			this.warnLabel.Size = new global::System.Drawing.Size(221, 12);
			this.warnLabel.TabIndex = 5;
			this.warnLabel.Text = "Do you really want to rename 0 file?";
			this.sureBtn.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.sureBtn.Location = new global::System.Drawing.Point(116, 147);
			this.sureBtn.Name = "sureBtn";
			this.sureBtn.Size = new global::System.Drawing.Size(92, 27);
			this.sureBtn.TabIndex = 6;
			this.sureBtn.Text = "OK";
			this.sureBtn.UseVisualStyleBackColor = true;
			this.sureBtn.Click += new global::System.EventHandler(this.sureBtn_Click);
			this.cancelBtn.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
			this.cancelBtn.Location = new global::System.Drawing.Point(214, 147);
			this.cancelBtn.Name = "cancelBtn";
			this.cancelBtn.Size = new global::System.Drawing.Size(92, 27);
			this.cancelBtn.TabIndex = 7;
			this.cancelBtn.Text = "Cancel";
			this.cancelBtn.UseVisualStyleBackColor = true;
			this.cancelBtn.Click += new global::System.EventHandler(this.cancelBtn_Click);
			this.sampleLabel.AutoSize = true;
			this.sampleLabel.Location = new global::System.Drawing.Point(71, 87);
			this.sampleLabel.Name = "sampleLabel";
			this.sampleLabel.Size = new global::System.Drawing.Size(143, 12);
			this.sampleLabel.TabIndex = 8;
			this.sampleLabel.Text = "_Duplicate_Filename.ext";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.CancelButton = this.cancelBtn;
			base.ClientSize = new global::System.Drawing.Size(417, 185);
			base.Controls.Add(this.sampleLabel);
			base.Controls.Add(this.cancelBtn);
			base.Controls.Add(this.sureBtn);
			base.Controls.Add(this.warnLabel);
			base.Controls.Add(this.label2);
			base.Controls.Add(this.postfixChoose);
			base.Controls.Add(this.prefixChoose);
			base.Controls.Add(this.CAAA1);
			base.Controls.Add(this.BAAAA);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "RenameForm";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
			this.Text = "Rename duplicate files";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000131 RID: 305
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x04000132 RID: 306
		private global::System.Windows.Forms.Label BAAAA;

		// Token: 0x04000133 RID: 307
		private global::System.Windows.Forms.TextBox CAAA1;

		// Token: 0x04000134 RID: 308
		private global::System.Windows.Forms.RadioButton prefixChoose;

		// Token: 0x04000135 RID: 309
		private global::System.Windows.Forms.RadioButton postfixChoose;

		// Token: 0x04000136 RID: 310
		private global::System.Windows.Forms.Label label2;

		// Token: 0x04000137 RID: 311
		private global::System.Windows.Forms.Label warnLabel;

		// Token: 0x04000138 RID: 312
		private global::System.Windows.Forms.Button sureBtn;

		// Token: 0x04000139 RID: 313
		private global::System.Windows.Forms.Button cancelBtn;

		// Token: 0x0400013A RID: 314
		private global::System.Windows.Forms.Label sampleLabel;
	}
}
