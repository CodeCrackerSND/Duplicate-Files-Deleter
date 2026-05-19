using System;

namespace DuplicateFilesDeleter
{
	// Token: 0x0200001A RID: 26
	internal static class Validator
	{
		// Token: 0x0600014B RID: 331 RVA: 0x00009AA4 File Offset: 0x00007CA4
		public static bool IsValid(string text)
		{
			bool flag;
			try
			{
				long num = long.Parse(text);
				flag = Validator.IsValid(num);
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00009AD8 File Offset: 0x00007CD8
		public static bool IsValid(long text)
		{
			return text == 1500065545900644L;
		}
	}
}
