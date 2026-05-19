using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace DuplicateFilesDeleter.Finding
{
	// Token: 0x02000012 RID: 18
	public static class FindSummary
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600011A RID: 282 RVA: 0x0000285F File Offset: 0x00000A5F
		// (set) Token: 0x0600011B RID: 283 RVA: 0x00002866 File Offset: 0x00000A66
		public static long FileScanned { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600011C RID: 284 RVA: 0x0000286E File Offset: 0x00000A6E
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00002875 File Offset: 0x00000A75
		public static long OriginalFiles { get; set; }

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600011E RID: 286 RVA: 0x0000287D File Offset: 0x00000A7D
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00002884 File Offset: 0x00000A84
		public static long DuplicatedFiles { get; set; }

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000120 RID: 288 RVA: 0x0000288C File Offset: 0x00000A8C
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00002893 File Offset: 0x00000A93
		public static long OriginalDisk { get; set; }

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000122 RID: 290 RVA: 0x0000289B File Offset: 0x00000A9B
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000028A2 File Offset: 0x00000AA2
		public static long DuplicatedDisk { get; set; }

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000124 RID: 292 RVA: 0x000028AA File Offset: 0x00000AAA
		// (set) Token: 0x06000125 RID: 293 RVA: 0x000028B1 File Offset: 0x00000AB1
		public static long SelectCounts { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000126 RID: 294 RVA: 0x000028B9 File Offset: 0x00000AB9
		// (set) Token: 0x06000127 RID: 295 RVA: 0x000028C0 File Offset: 0x00000AC0
		public static long SelectDiskSpace { get; set; }

		// Token: 0x06000128 RID: 296 RVA: 0x000093AC File Offset: 0x000075AC
		public static void Reset()
		{
			FindSummary.FileScanned = 0L;
			FindSummary.OriginalFiles = 0L;
			FindSummary.DuplicatedFiles = 0L;
			FindSummary.OriginalDisk = 0L;
			FindSummary.DuplicatedDisk = 0L;
			FindSummary.SelectCounts = 0L;
			FindSummary.SelectDiskSpace = 0L;
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000941C File Offset: 0x0000761C
		public static string RealSize(long rawSize)
		{
			string text;
			if ((double)rawSize < 1024.0)
			{
				text = rawSize + "B";
			}
			else if ((double)rawSize >= 1024.0 && rawSize < 1048576L)
			{
				text = ((double)rawSize / 1024.0).ToString("F2") + "KB";
			}
			else if (rawSize >= 1048576L && rawSize < 1073741824L)
			{
				text = ((double)rawSize / 1024.0 / 1024.0).ToString("F2") + "MB";
			}
			else
			{
				text = ((double)rawSize / 1024.0 / 1024.0 / 1024.0).ToString("F2") + "GB";
			}
			return text;
		}

		// Token: 0x040000E0 RID: 224
		public static List<string> SelectedFiles = new List<string>();

		// Token: 0x040000E1 RID: 225
		[CompilerGenerated]
		private static long long_0;

		// Token: 0x040000E2 RID: 226
		[CompilerGenerated]
		private static long long_1;

		// Token: 0x040000E3 RID: 227
		[CompilerGenerated]
		private static long long_2;

		// Token: 0x040000E4 RID: 228
		[CompilerGenerated]
		private static long long_3;

		// Token: 0x040000E5 RID: 229
		[CompilerGenerated]
		private static long long_4;

		// Token: 0x040000E6 RID: 230
		[CompilerGenerated]
		private static long long_5;

		// Token: 0x040000E7 RID: 231
		[CompilerGenerated]
		private static long long_6;
	}
}
