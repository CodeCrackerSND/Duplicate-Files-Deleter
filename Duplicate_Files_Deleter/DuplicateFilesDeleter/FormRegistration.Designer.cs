namespace DuplicateFilesDeleter
{
	// Token: 0x0200001F RID: 31
	public partial class FormRegistration : global::System.Windows.Forms.Form
	{
		// Token: 0x06000178 RID: 376 RVA: 0x00002AF8 File Offset: 0x00000CF8
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.icontainer_0 != null)
			{
				this.icontainer_0.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000DAC8 File Offset: 0x0000BCC8
		private void InitializeComponent()
		{
			this.buttonGetLicense = new global::System.Windows.Forms.Button();
			this.buttonValidate = new global::System.Windows.Forms.Button();
			this.textBoxLicense = new global::System.Windows.Forms.TextBox();
			this.label1 = new global::System.Windows.Forms.Label();
			base.SuspendLayout();
			this.buttonGetLicense.Location = new global::System.Drawing.Point(248, 69);
			this.buttonGetLicense.Name = "buttonGetLicense";
			this.buttonGetLicense.Size = new global::System.Drawing.Size(97, 23);
			this.buttonGetLicense.TabIndex = 7;
			this.buttonGetLicense.Text = "Get License Key";
			this.buttonGetLicense.UseVisualStyleBackColor = true;
			this.buttonGetLicense.Click += new global::System.EventHandler(this.buttonGetLicense_Click);
			this.buttonValidate.Location = new global::System.Drawing.Point(54, 70);
			this.buttonValidate.Name = "buttonValidate";
			this.buttonValidate.Size = new global::System.Drawing.Size(161, 23);
			this.buttonValidate.TabIndex = 6;
			this.buttonValidate.Text = "Please Validate Your Key";
			this.buttonValidate.UseVisualStyleBackColor = true;
			this.buttonValidate.Click += new global::System.EventHandler(this.buttonValidate_Click);
			this.textBoxLicense.Location = new global::System.Drawing.Point(124, 32);
			this.textBoxLicense.Name = "textBoxLicense";
			this.textBoxLicense.Size = new global::System.Drawing.Size(221, 20);
			this.textBoxLicense.TabIndex = 5;
			this.label1.AutoSize = true;
			this.label1.Location = new global::System.Drawing.Point(51, 32);
			this.label1.Name = "label1";
			this.label1.Size = new global::System.Drawing.Size(67, 13);
			this.label1.TabIndex = 4;
			this.label1.Text = "License key:";
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(418, 126);
			base.Controls.Add(this.buttonGetLicense);
			base.Controls.Add(this.buttonValidate);
			base.Controls.Add(this.textBoxLicense);
			base.Controls.Add(this.label1);
			base.Name = "FormRegistration";
			base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "License Key Validation";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x04000145 RID: 325
		private global::System.ComponentModel.IContainer icontainer_0;

		// Token: 0x04000146 RID: 326
		private global::System.Windows.Forms.Button buttonGetLicense;

		// Token: 0x04000147 RID: 327
		private global::System.Windows.Forms.Button buttonValidate;

		// Token: 0x04000148 RID: 328
		private global::System.Windows.Forms.TextBox textBoxLicense;

		// Token: 0x04000149 RID: 329
		private global::System.Windows.Forms.Label label1;
	}
}
