using System;
using System.Runtime.CompilerServices;

namespace DuplicateFilesDeleter.Finding
{
	// Token: 0x02000010 RID: 16
	public class FindFilters
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00002560 File Offset: 0x00000760
		// (set) Token: 0x060000AF RID: 175 RVA: 0x00002568 File Offset: 0x00000768
		public string[] IncludeFolder { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x00002571 File Offset: 0x00000771
		// (set) Token: 0x060000B1 RID: 177 RVA: 0x00002579 File Offset: 0x00000779
		public string[] ExcluedFolder { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00002582 File Offset: 0x00000782
		// (set) Token: 0x060000B3 RID: 179 RVA: 0x0000258A File Offset: 0x0000078A
		public string[] IncludeFileType { get; set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x00002593 File Offset: 0x00000793
		// (set) Token: 0x060000B5 RID: 181 RVA: 0x0000259B File Offset: 0x0000079B
		public string[] ExcludeFileType { get; set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x000025A4 File Offset: 0x000007A4
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x000025AC File Offset: 0x000007AC
		public bool IsHaveMax { get; set; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000025B5 File Offset: 0x000007B5
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x000025BD File Offset: 0x000007BD
		public bool IsHaveMin { get; set; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000BA RID: 186 RVA: 0x000025C6 File Offset: 0x000007C6
		// (set) Token: 0x060000BB RID: 187 RVA: 0x000025CE File Offset: 0x000007CE
		public long MaxSize { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BC RID: 188 RVA: 0x000025D7 File Offset: 0x000007D7
		// (set) Token: 0x060000BD RID: 189 RVA: 0x000025DF File Offset: 0x000007DF
		public long MinSize { get; set; }

		// Token: 0x04000075 RID: 117
		[CompilerGenerated]
		private string[] string_0;

		// Token: 0x04000076 RID: 118
		[CompilerGenerated]
		private string[] string_1;

		// Token: 0x04000077 RID: 119
		[CompilerGenerated]
		private string[] string_2;

		// Token: 0x04000078 RID: 120
		[CompilerGenerated]
		private string[] string_3;

		// Token: 0x04000079 RID: 121
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400007A RID: 122
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x0400007B RID: 123
		[CompilerGenerated]
		private long long_0;

		// Token: 0x0400007C RID: 124
		[CompilerGenerated]
		private long long_1;
	}
}
