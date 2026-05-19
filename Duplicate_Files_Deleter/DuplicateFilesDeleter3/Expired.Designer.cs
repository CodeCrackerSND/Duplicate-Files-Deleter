namespace DuplicateFilesDeleter3
{
	// Token: 0x0200000C RID: 12
	public partial class Expired : global::System.Windows.Forms.Form
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00002514 File Offset: 0x00000714
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003A68 File Offset: 0x00001C68
		private void InitializeComponent()
		{
			this.getBtn = new global::System.Windows.Forms.Button();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.getBtn.Location = new global::System.Drawing.Point(143, 88);
			this.getBtn.Name = "getBtn";
			this.getBtn.Size = new global::System.Drawing.Size(121, 30);
			this.getBtn.TabIndex = 0;
			this.getBtn.Text = "Get License";
			this.getBtn.UseVisualStyleBackColor = true;
			this.getBtn.Click += new global::System.EventHandler(this.getBtn_Click);
			this.label1.AutoSize = true;
			this.label1.Font = new global::System.Drawing.Font("Microsoft YaHei", 11.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
			this.label1.Location = new global::System.Drawing.Point(36, 31);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(276, 40);
			this.label1.TabIndex = 1;
			this.label1.Text = "The software has expired :( \r\nPlease click the button to get license";
			this.label1.TextAlign = global::System.Drawing.ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(401, 141);
			base.Controls.Add(this.label1);
			base.Controls.Add(this.getBtn);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Name = "Expired";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Trial Expired";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000053 RID: 83
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x04000054 RID: 84
		private global::System.Windows.Forms.Button getBtn;

		// Token: 0x04000055 RID: 85
		private global::System.Windows.Forms.Label label1;
	}
}
