using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using config;

namespace DuplicateFilesDeleter3
{
	// Token: 0x0200001C RID: 28
	public partial class FilterTypesForm : Form
	{
		// Token: 0x0600015D RID: 349 RVA: 0x0000C320 File Offset: 0x0000A520
		public FilterTypesForm(string title)
		{
			this.InitializeComponent();
			this.editBtn.Enabled = false;
			this.delBtn.Enabled = false;
			this.bool_0 = true;
			this.Mask = "";
			this.Text = title;
			if (FileSearchConfig.MusicTagsComparison)
			{
				this.addBtn.Enabled = false;
				this.maskListView.Clear();
				this.maskListView.Items.Add(new ListViewItem("iTunes|*.M4A"));
				this.maskListView.Items.Add(new ListViewItem("mp3Pro|*.MP3PRO"));
				this.maskListView.Items.Add(new ListViewItem("MPEG Audio Player II|*.MP2"));
				this.maskListView.Items.Add(new ListViewItem("MPEG Audio Player III|*.MP3"));
				this.maskListView.Items.Add(new ListViewItem("MPEG-4|*.MP4"));
				this.maskListView.Items.Add(new ListViewItem("Ogg vorbis|*.OGG"));
				this.maskListView.Items.Add(new ListViewItem("Windows Media Audio|*.WMA"));
			}
			if (title == "Please select file masks")
			{
				this.maskListView.Items.Add(new ListViewItem("Any File|*.*"));
				return;
			}
			this.maskListView.Items.Add(new ListViewItem("None"));
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000C48C File Offset: 0x0000A68C
		private void addBtn_Click(object sender, EventArgs e)
		{
			EditFilter editFilter = new EditFilter("Add File Mask", "Add");
			editFilter.StartPosition = FormStartPosition.CenterParent;
			editFilter.ShowDialog();
			if (editFilter.MaskText != "")
			{
				if (editFilter.DescripText != "")
				{
					this.maskListView.Items.Add(new ListViewItem(editFilter.DescripText + "|" + editFilter.MaskText.ToUpper()));
					return;
				}
				this.maskListView.Items.Add(new ListViewItem(editFilter.MaskText.ToUpper()));
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000C530 File Offset: 0x0000A730
		private void editBtn_Click(object sender, EventArgs e)
		{
			EditFilter editFilter = new EditFilter("Edit File Mask", "Save");
			editFilter.StartPosition = FormStartPosition.CenterParent;
			string[] array = this.maskListView.SelectedItems[0].Text.Split(new char[] { '|' });
			if (array.Length == 2)
			{
				editFilter.MaskText = array[1];
				editFilter.DescripText = array[0];
			}
			if (array.Length == 1)
			{
				editFilter.MaskText = array[0];
				editFilter.DescripText = "";
			}
			editFilter.ShowDialog();
			if (editFilter.MaskText != "")
			{
				if (editFilter.DescripText != "")
				{
					this.maskListView.SelectedItems[0].Text = editFilter.DescripText + "|" + editFilter.MaskText.ToUpper();
					return;
				}
				this.maskListView.SelectedItems[0].Text = editFilter.MaskText.ToUpper();
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000C630 File Offset: 0x0000A830
		private void maskListView_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
		{
			if (!FileSearchConfig.MusicTagsComparison)
			{
				if (this.maskListView.SelectedItems.Count == 0)
				{
					this.editBtn.Enabled = false;
					this.delBtn.Enabled = false;
					return;
				}
				this.editBtn.Enabled = true;
				this.delBtn.Enabled = true;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00002A0B File Offset: 0x00000C0B
		private void delBtn_Click(object sender, EventArgs e)
		{
			this.maskListView.Items.Remove(this.maskListView.SelectedItems[0]);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x0000C688 File Offset: 0x0000A888
		private void maskListView_ItemChecked(object sender, ItemCheckedEventArgs e)
		{
			string text = this.method_0(e.Item.Text);
			if (text == "*.*")
			{
				foreach (object obj in this.maskListView.CheckedItems)
				{
					ListViewItem listViewItem = (ListViewItem)obj;
					if (listViewItem != e.Item)
					{
						listViewItem.Checked = false;
					}
				}
				this.bool_0 = true;
				return;
			}
			if (this.bool_0)
			{
				foreach (object obj2 in this.maskListView.CheckedItems)
				{
					ListViewItem listViewItem2 = (ListViewItem)obj2;
					if (this.method_0(listViewItem2.Text) == "*.*")
					{
						listViewItem2.Checked = false;
						e.Item.Checked = true;
						this.bool_0 = false;
					}
				}
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		private string method_0(string string_0)
		{
			if (string_0.Contains('|'))
			{
				return string_0.Split(new char[] { '|' })[1];
			}
			return string_0;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000C7D4 File Offset: 0x0000A9D4
		private void CAAA1_Click(object sender, EventArgs e)
		{
			foreach (object obj in this.maskListView.CheckedItems)
			{
				ListViewItem listViewItem = (ListViewItem)obj;
				if (!listViewItem.Text.Contains("|"))
				{
					if (!(listViewItem.Text == "None"))
					{
						this.Mask += listViewItem.Text;
					}
				}
				else
				{
					this.Mask = this.Mask + listViewItem.Text.Split(new char[] { '|' })[1] + ";";
				}
			}
			base.Close();
		}

		// Token: 0x04000126 RID: 294
		public string Mask;

		// Token: 0x04000127 RID: 295
		private bool bool_0;
	}
}
