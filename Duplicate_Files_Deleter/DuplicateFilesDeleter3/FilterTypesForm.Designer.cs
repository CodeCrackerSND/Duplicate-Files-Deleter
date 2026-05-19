namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001C RID: 28
	public partial class FilterTypesForm : global::System.Windows.Forms.Form
	{
		// Token: 0x06000165 RID: 357 RVA: 0x00002A2E File Offset: 0x00000C2E
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.BAAAA != null)
			{
				this.BAAAA.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000166 RID: 358 RVA: 0x0000C8A4 File Offset: 0x0000AAA4
		private void InitializeComponent()
		{
			global::System.Windows.Forms.ListViewItem listViewItem = new global::System.Windows.Forms.ListViewItem("MS Office Files|*.MDB;*.ADP;*.MDA;*.MDE;*.ADE;*.XL;*.XLA;*.XLS*;*.XLT;*.XLM;*.XLC;*.XLW;*.PPS;*.PPT*;*.DOC*;*.WRI");
			global::System.Windows.Forms.ListViewItem listViewItem2 = new global::System.Windows.Forms.ListViewItem("Archive Files|*.7Z;*.ACE;*.ALZ;*.ARC;*.ARJ;*.BZ2;*.BZ2;*.CAB;*.JAR;*.LZH;*.PAK;*.RAR;*.AT3;*.TGZ;*.TAR;*.GZ;*.UHA;*.ZIP");
			global::System.Windows.Forms.ListViewItem listViewItem3 = new global::System.Windows.Forms.ListViewItem("Open Office Files|*.ODT;*.ODS;*.ODG;*.ODP;*.ODM;*.ODF");
			global::System.Windows.Forms.ListViewItem listViewItem4 = new global::System.Windows.Forms.ListViewItem("Music Files|*.M4A;*.MP4;*.M4P;*.AAC;*.AIFF;*.APE;*.AU;*.FLAC;*.MID;*.MP3;*.OGG;*.RAW;*.WAV;*.WMA");
			global::System.Windows.Forms.ListViewItem listViewItem5 = new global::System.Windows.Forms.ListViewItem("Adobe Acrobat Files|*.pdf");
			global::System.Windows.Forms.ListViewItem listViewItem6 = new global::System.Windows.Forms.ListViewItem("Photo Images|*.BMP;*.GIF;*.ICO;*.JNG;*.JPG;*.JPEG;*.JPE;*.JP2;*.JPC;*.J2K;*.PNG;*.TIF;*.TIFF;*.EPS;*.CLP;*.CRW;*.CR2;*.DCX;*.EXR;*.KDC;*.PCX;*.PSD;*.RAW;*.SFW;*.WMF");
			global::System.Windows.Forms.ListViewItem listViewItem7 = new global::System.Windows.Forms.ListViewItem("Text Files|*.TXT;*.RTF");
			global::System.Windows.Forms.ListViewItem listViewItem8 = new global::System.Windows.Forms.ListViewItem("Web Files|*.ASP;*.CSS;*.HTML;*.HTM;*.PHP;*.XHTML;*.JS");
			global::System.Windows.Forms.ListViewItem listViewItem9 = new global::System.Windows.Forms.ListViewItem("Video Files|*.3GP;*.SWF;*.FLA;*.FLV;*.MKV;*.MPEG;*.MPG;*.M1V;*.MP2;*.MPA;*.MPE;*.MOV;*.AVI;*.WMV;*.DIVX");
			this.CAAA1 = new global::System.Windows.Forms.Button();
			this.addBtn = new global::System.Windows.Forms.Button();
			this.editBtn = new global::System.Windows.Forms.Button();
			this.delBtn = new global::System.Windows.Forms.Button();
			this.maskListView = new global::System.Windows.Forms.ListView();
			this.columnHeader_0 = new global::System.Windows.Forms.ColumnHeader();
			base.SuspendLayout();
			this.CAAA1.DialogResult = global::System.Windows.Forms.DialogResult.OK;
			this.CAAA1.Location = new global::System.Drawing.Point(332, 245);
			this.CAAA1.Name = "okBtn";
			this.CAAA1.Size = new global::System.Drawing.Size(83, 30);
			this.CAAA1.TabIndex = 1;
			this.CAAA1.Text = "OK";
			this.CAAA1.UseVisualStyleBackColor = true;
			this.CAAA1.Click += new global::System.EventHandler(this.CAAA1_Click);
			this.addBtn.Location = new global::System.Drawing.Point(334, 16);
			this.addBtn.Name = "addBtn";
			this.addBtn.Size = new global::System.Drawing.Size(81, 31);
			this.addBtn.TabIndex = 2;
			this.addBtn.Text = "Add Mask";
			this.addBtn.UseVisualStyleBackColor = true;
			this.addBtn.Click += new global::System.EventHandler(this.addBtn_Click);
			this.editBtn.Location = new global::System.Drawing.Point(334, 52);
			this.editBtn.Name = "editBtn";
			this.editBtn.Size = new global::System.Drawing.Size(81, 30);
			this.editBtn.TabIndex = 3;
			this.editBtn.Text = "Edit";
			this.editBtn.UseVisualStyleBackColor = true;
			this.editBtn.Click += new global::System.EventHandler(this.editBtn_Click);
			this.delBtn.Location = new global::System.Drawing.Point(334, 87);
			this.delBtn.Name = "delBtn";
			this.delBtn.Size = new global::System.Drawing.Size(81, 30);
			this.delBtn.TabIndex = 4;
			this.delBtn.Text = "Delete";
			this.delBtn.UseVisualStyleBackColor = true;
			this.delBtn.Click += new global::System.EventHandler(this.delBtn_Click);
			this.maskListView.CheckBoxes = true;
			this.maskListView.Columns.AddRange(new global::System.Windows.Forms.ColumnHeader[] { this.columnHeader_0 });
			this.maskListView.FullRowSelect = true;
			listViewItem.StateImageIndex = 0;
			listViewItem2.StateImageIndex = 0;
			listViewItem3.StateImageIndex = 0;
			listViewItem4.StateImageIndex = 0;
			listViewItem5.StateImageIndex = 0;
			listViewItem6.StateImageIndex = 0;
			listViewItem7.StateImageIndex = 0;
			listViewItem8.StateImageIndex = 0;
			listViewItem9.StateImageIndex = 0;
			this.maskListView.Items.AddRange(new global::System.Windows.Forms.ListViewItem[] { listViewItem, listViewItem2, listViewItem3, listViewItem4, listViewItem5, listViewItem6, listViewItem7, listViewItem8, listViewItem9 });
			this.maskListView.Location = new global::System.Drawing.Point(12, 16);
			this.maskListView.Name = "maskListView";
			this.maskListView.Size = new global::System.Drawing.Size(314, 259);
			this.maskListView.TabIndex = 5;
			this.maskListView.UseCompatibleStateImageBehavior = false;
			this.maskListView.View = global::System.Windows.Forms.View.List;
			this.maskListView.ItemChecked += new global::System.Windows.Forms.ItemCheckedEventHandler(this.maskListView_ItemChecked);
			this.maskListView.ItemSelectionChanged += new global::System.Windows.Forms.ListViewItemSelectionChangedEventHandler(this.maskListView_ItemSelectionChanged);
			this.columnHeader_0.Width = 314;
			base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
			base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new global::System.Drawing.Size(427, 286);
			base.Controls.Add(this.maskListView);
			base.Controls.Add(this.delBtn);
			base.Controls.Add(this.editBtn);
			base.Controls.Add(this.addBtn);
			base.Controls.Add(this.CAAA1);
			base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedDialog;
			base.Name = "FilterTypesForm";
			base.ShowInTaskbar = false;
			this.Text = "INCLUDE items for scanning, Please select file masks";
			base.ResumeLayout(false);
		}

		// Token: 0x04000128 RID: 296
		private global::System.ComponentModel.IContainer BAAAA;

		// Token: 0x04000129 RID: 297
		private global::System.Windows.Forms.Button CAAA1;

		// Token: 0x0400012A RID: 298
		private global::System.Windows.Forms.Button addBtn;

		// Token: 0x0400012B RID: 299
		private global::System.Windows.Forms.Button editBtn;

		// Token: 0x0400012C RID: 300
		private global::System.Windows.Forms.Button delBtn;

		// Token: 0x0400012D RID: 301
		private global::System.Windows.Forms.ListView maskListView;

		// Token: 0x0400012E RID: 302
		private global::System.Windows.Forms.ColumnHeader columnHeader_0;
	}
}
