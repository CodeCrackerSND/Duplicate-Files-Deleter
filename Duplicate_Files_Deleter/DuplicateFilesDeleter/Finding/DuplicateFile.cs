using System;
using System.Drawing;
using System.Runtime.CompilerServices;

namespace DuplicateFilesDeleter.Finding
{
	// Token: 0x0200000A RID: 10
	public class DuplicateFile
	{
		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000075 RID: 117 RVA: 0x000023D0 File Offset: 0x000005D0
		// (set) Token: 0x06000076 RID: 118 RVA: 0x000023D8 File Offset: 0x000005D8
		public string Name { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000077 RID: 119 RVA: 0x000023E1 File Offset: 0x000005E1
		// (set) Token: 0x06000078 RID: 120 RVA: 0x000023E9 File Offset: 0x000005E9
		public string Path { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000079 RID: 121 RVA: 0x000023F2 File Offset: 0x000005F2
		// (set) Token: 0x0600007A RID: 122 RVA: 0x000023FA File Offset: 0x000005FA
		public int GroupID { get; set; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00002403 File Offset: 0x00000603
		// (set) Token: 0x0600007C RID: 124 RVA: 0x0000240B File Offset: 0x0000060B
		public string Directory { get; set; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600007D RID: 125 RVA: 0x00002414 File Offset: 0x00000614
		public Color GroupColor
		{
			get
			{
				if (this.GroupID % 2 == 0)
				{
					return Color.Yellow;
				}
				return Color.SpringGreen;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600007E RID: 126 RVA: 0x0000242B File Offset: 0x0000062B
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002433 File Offset: 0x00000633
		public long Size { get; set; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000080 RID: 128 RVA: 0x0000243C File Offset: 0x0000063C
		// (set) Token: 0x06000081 RID: 129 RVA: 0x00002444 File Offset: 0x00000644
		public DateTime Modified { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000244D File Offset: 0x0000064D
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002455 File Offset: 0x00000655
		public bool IsSelected { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000084 RID: 132 RVA: 0x0000245E File Offset: 0x0000065E
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002466 File Offset: 0x00000666
		public string md5 { get; set; }

		// Token: 0x04000042 RID: 66
		[CompilerGenerated]
		private string string_0;

		// Token: 0x04000043 RID: 67
		[CompilerGenerated]
		private string string_1;

		// Token: 0x04000044 RID: 68
		[CompilerGenerated]
		private int int_0;

		// Token: 0x04000045 RID: 69
		[CompilerGenerated]
		private string string_2;

		// Token: 0x04000046 RID: 70
		[CompilerGenerated]
		private long long_0;

		// Token: 0x04000047 RID: 71
		[CompilerGenerated]
		private DateTime dateTime_0;

		// Token: 0x04000048 RID: 72
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x04000049 RID: 73
		[CompilerGenerated]
		private string string_3;
	}
}
