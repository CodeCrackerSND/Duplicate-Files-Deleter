namespace DuplicateFilesDeleter3
{
	// Token: 0x0200000B RID: 11
	public partial class EditFilter : global::System.Windows.Forms.Form
	{
		// Token: 0x0600008E RID: 142 RVA: 0x000024DA File Offset: 0x000006DA
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000036F8 File Offset: 0x000018F8
		private void InitializeComponent()
		{
			this.maskBox = new global::System.Windows.Forms.TextBox();
			this.descripBox = new global::System.Windows.Forms.TextBox();
			this.upLabel = new global::System.Windows.Forms.Label();
			this.BAAAA = new global::System.Windows.Forms.Label();
			this.CAAA1 = new global::System.Windows.Forms.Button();
			this.rightBtn = new global::System.Windows.Forms.Button();
			base.SuspendLayout();
			this.maskBox.Location = new global::System.Drawing.Point(89, 22);
			this.maskBox.Name = "maskBox";
			this.maskBox.Size = new global::System.Drawing.Size(242, 21);
			this.maskBox.TabIndex = 0;
			this.descripBox.Location = new global::System.Drawing.Point(89, 58);
			this.descripBox.Name = "descripBox";
			this.descripBox.Size = new global::System.Drawing.Size(242, 21);
			this.descripBox.TabIndex = 1;
			this.upLabel.AutoSize = true;
			this.upLabel.Location = new global::System.Drawing.Point(54, 25);
			this.upLabel.Name = "upLabel";
			this.upLabel.Size = new global::System.Drawing.Size(29, 12);
			this.upLabel.TabIndex = 1;
			this.upLabel.Text = "Mask";
			this.upLabel.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.BAAAA.AutoSize = true;
			this.BAAAA.Location = new global::System.Drawing.Point(12, 61);
			this.BAAAA.Name = "downLabel";
			this.BAAAA.Size = new global::System.Drawing.Size(71, 12);
			this.BAAAA.TabIndex = 2;
			this.BAAAA.Text = "Description";
			this.BAAAA.TextAlign = global::System.Drawing.ContentAlignment.TopRight;
			this.CAAA1.Location = new global::System.Drawing.Point(67, 98);
			this.CAAA1.Name = "leftBtn";
			this.CAAA1.Size = new global::System.Drawing.Size(109, 27);
			this.CAAA1.TabIndex = 2;
			this.CAAA1.Text = "button1";
			this.CAAA1.UseVisualStyleBackColor = true;
			this.CAAA1.Click += new global::System.EventHandler(this.CAAA1_Click);
			this.rightBtn.Location = new global::System.Drawing.Point(186, 98);
			this.rightBtn.Name = "rightBtn";
			this.rightBtn.Size = new global::System.Drawing.Size(109, 27);
			this.rightBtn.TabIndex = 3;
			this.rightBtn.Text = "Cancel";
			this.rightBtn.UseVisualStyleBackColor = true;
			this.rightBtn.Click += new global::System.EventHandler(this.rightBtn_Click);
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 12f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(350, 137);
			base.Controls.Add(this.rightBtn);
			base.Controls.Add(this.CAAA1);
			base.Controls.Add(this.BAAAA);
			base.Controls.Add(this.upLabel);
			base.Controls.Add(this.descripBox);
			base.Controls.Add(this.maskBox);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Name = "EditFilter";
			this.Text = "EditFilter";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0400004C RID: 76
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x0400004D RID: 77
		private global::System.Windows.Forms.TextBox maskBox;

		// Token: 0x0400004E RID: 78
		private global::System.Windows.Forms.TextBox descripBox;

		// Token: 0x0400004F RID: 79
		private global::System.Windows.Forms.Label upLabel;

		// Token: 0x04000050 RID: 80
		private global::System.Windows.Forms.Label BAAAA;

		// Token: 0x04000051 RID: 81
		private global::System.Windows.Forms.Button CAAA1;

		// Token: 0x04000052 RID: 82
		private global::System.Windows.Forms.Button rightBtn;
	}
}
