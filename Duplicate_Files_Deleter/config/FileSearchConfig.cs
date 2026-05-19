using System;
using System.Runtime.CompilerServices;

namespace config
{
	// Token: 0x02000005 RID: 5
	public class FileSearchConfig
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600001D RID: 29 RVA: 0x0000215A File Offset: 0x0000035A
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002161 File Offset: 0x00000361
		public static string[] LastIncludeFolders { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002169 File Offset: 0x00000369
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002170 File Offset: 0x00000370
		public static string[] LastExcludeFolders { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002178 File Offset: 0x00000378
		// (set) Token: 0x06000022 RID: 34 RVA: 0x0000217F File Offset: 0x0000037F
		public static bool Md5FileSizeCheck { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002187 File Offset: 0x00000387
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000218E File Offset: 0x0000038E
		public static bool FastScan { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002196 File Offset: 0x00000396
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000219D File Offset: 0x0000039D
		public static bool MusicTagsComparison { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000021A5 File Offset: 0x000003A5
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000021AC File Offset: 0x000003AC
		public static bool IncludeFilenames { get; set; }

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000029 RID: 41 RVA: 0x000021B4 File Offset: 0x000003B4
		// (set) Token: 0x0600002A RID: 42 RVA: 0x000021BB File Offset: 0x000003BB
		public static bool IncludeExtension { get; set; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002B RID: 43 RVA: 0x000021C3 File Offset: 0x000003C3
		// (set) Token: 0x0600002C RID: 44 RVA: 0x000021CA File Offset: 0x000003CA
		public static bool IncludeFileSize { get; set; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002D RID: 45 RVA: 0x000021D2 File Offset: 0x000003D2
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000021D9 File Offset: 0x000003D9
		public static bool MasterSelectMode { get; set; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000021E1 File Offset: 0x000003E1
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000021E8 File Offset: 0x000003E8
		public static bool SkipTempFiles { get; set; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000031 RID: 49 RVA: 0x000021F0 File Offset: 0x000003F0
		// (set) Token: 0x06000032 RID: 50 RVA: 0x000021F7 File Offset: 0x000003F7
		public static bool ProtectSystemFiles { get; set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000033 RID: 51 RVA: 0x000021FF File Offset: 0x000003FF
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002206 File Offset: 0x00000406
		public static bool ProtectSystemFolders { get; set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000035 RID: 53 RVA: 0x0000220E File Offset: 0x0000040E
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002215 File Offset: 0x00000415
		public static bool SkipCompressedFiles { get; set; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000221D File Offset: 0x0000041D
		// (set) Token: 0x06000038 RID: 56 RVA: 0x00002224 File Offset: 0x00000424
		public static bool SkipZeroFiles { get; set; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000222C File Offset: 0x0000042C
		// (set) Token: 0x0600003A RID: 58 RVA: 0x00002233 File Offset: 0x00000433
		public static bool ScanSubdirs { get; set; }

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600003B RID: 59 RVA: 0x0000223B File Offset: 0x0000043B
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00002242 File Offset: 0x00000442
		public static bool ScanRecyleBin { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600003D RID: 61 RVA: 0x0000224A File Offset: 0x0000044A
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00002251 File Offset: 0x00000451
		public static bool IncludeHidden { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003F RID: 63 RVA: 0x00002259 File Offset: 0x00000459
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00002260 File Offset: 0x00000460
		public static bool RemoveEmptyFolders { get; set; }

		// Token: 0x04000015 RID: 21
		[CompilerGenerated]
		private static string[] string_0;

		// Token: 0x04000016 RID: 22
		[CompilerGenerated]
		private static string[] BAAAA;

		// Token: 0x04000017 RID: 23
		[CompilerGenerated]
		private static bool CAAA1;

		// Token: 0x04000018 RID: 24
		[CompilerGenerated]
		private static bool bool_0;

		// Token: 0x04000019 RID: 25
		[CompilerGenerated]
		private static bool bool_1;

		// Token: 0x0400001A RID: 26
		[CompilerGenerated]
		private static bool bool_2;

		// Token: 0x0400001B RID: 27
		[CompilerGenerated]
		private static bool bool_3;

		// Token: 0x0400001C RID: 28
		[CompilerGenerated]
		private static bool bool_4;

		// Token: 0x0400001D RID: 29
		[CompilerGenerated]
		private static bool bool_5;

		// Token: 0x0400001E RID: 30
		[CompilerGenerated]
		private static bool bool_6;

		// Token: 0x0400001F RID: 31
		[CompilerGenerated]
		private static bool bool_7;

		// Token: 0x04000020 RID: 32
		[CompilerGenerated]
		private static bool bool_8;

		// Token: 0x04000021 RID: 33
		[CompilerGenerated]
		private static bool bool_9;

		// Token: 0x04000022 RID: 34
		[CompilerGenerated]
		private static bool B0AAA;

		// Token: 0x04000023 RID: 35
		[CompilerGenerated]
		private static bool C0AA1;

		// Token: 0x04000024 RID: 36
		[CompilerGenerated]
		private static bool bool_10;

		// Token: 0x04000025 RID: 37
		[CompilerGenerated]
		private static bool bool_11;

		// Token: 0x04000026 RID: 38
		[CompilerGenerated]
		private static bool bool_12;

		// Token: 0x02000006 RID: 6
		public static class MusicTags
		{
			// Token: 0x17000013 RID: 19
			// (get) Token: 0x06000042 RID: 66 RVA: 0x00002268 File Offset: 0x00000468
			// (set) Token: 0x06000043 RID: 67 RVA: 0x0000226F File Offset: 0x0000046F
			public static bool ByTitle { get; set; }

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x06000044 RID: 68 RVA: 0x00002277 File Offset: 0x00000477
			// (set) Token: 0x06000045 RID: 69 RVA: 0x0000227E File Offset: 0x0000047E
			public static bool ByArtist { get; set; }

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x06000046 RID: 70 RVA: 0x00002286 File Offset: 0x00000486
			// (set) Token: 0x06000047 RID: 71 RVA: 0x0000228D File Offset: 0x0000048D
			public static bool ByAlbum { get; set; }

			// Token: 0x17000016 RID: 22
			// (get) Token: 0x06000048 RID: 72 RVA: 0x00002295 File Offset: 0x00000495
			// (set) Token: 0x06000049 RID: 73 RVA: 0x0000229C File Offset: 0x0000049C
			public static bool ByTrack { get; set; }

			// Token: 0x17000017 RID: 23
			// (get) Token: 0x0600004A RID: 74 RVA: 0x000022A4 File Offset: 0x000004A4
			// (set) Token: 0x0600004B RID: 75 RVA: 0x000022AB File Offset: 0x000004AB
			public static bool ByYear { get; set; }

			// Token: 0x17000018 RID: 24
			// (get) Token: 0x0600004C RID: 76 RVA: 0x000022B3 File Offset: 0x000004B3
			// (set) Token: 0x0600004D RID: 77 RVA: 0x000022BA File Offset: 0x000004BA
			public static bool ByGenre { get; set; }

			// Token: 0x17000019 RID: 25
			// (get) Token: 0x0600004E RID: 78 RVA: 0x000022C2 File Offset: 0x000004C2
			// (set) Token: 0x0600004F RID: 79 RVA: 0x000022C9 File Offset: 0x000004C9
			public static bool ByDuration { get; set; }

			// Token: 0x1700001A RID: 26
			// (get) Token: 0x06000050 RID: 80 RVA: 0x000022D1 File Offset: 0x000004D1
			// (set) Token: 0x06000051 RID: 81 RVA: 0x000022D8 File Offset: 0x000004D8
			public static bool ByBitrate { get; set; }

			// Token: 0x04000027 RID: 39
			[CompilerGenerated]
			private static bool bool_0;

			// Token: 0x04000028 RID: 40
			[CompilerGenerated]
			private static bool bool_1;

			// Token: 0x04000029 RID: 41
			[CompilerGenerated]
			private static bool bool_2;

			// Token: 0x0400002A RID: 42
			[CompilerGenerated]
			private static bool bool_3;

			// Token: 0x0400002B RID: 43
			[CompilerGenerated]
			private static bool bool_4;

			// Token: 0x0400002C RID: 44
			[CompilerGenerated]
			private static bool bool_5;

			// Token: 0x0400002D RID: 45
			[CompilerGenerated]
			private static bool bool_6;

			// Token: 0x0400002E RID: 46
			[CompilerGenerated]
			private static bool bool_7;
		}
	}
}
