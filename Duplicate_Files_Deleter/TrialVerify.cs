using System;
using Microsoft.Win32;

// Token: 0x02000019 RID: 25
public class TrialVerify
{
	// Token: 0x06000146 RID: 326 RVA: 0x0000991C File Offset: 0x00007B1C
	private bool method_0(string string_0)
	{
		RegistryKey currentUser = Registry.CurrentUser;
		RegistryKey registryKey = currentUser.OpenSubKey("SOFTWARE", true);
		string[] subKeyNames = registryKey.GetSubKeyNames();
		foreach (string text in subKeyNames)
		{
			if (text == string_0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000147 RID: 327 RVA: 0x00009974 File Offset: 0x00007B74
	private bool method_1(string string_0)
	{
		RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE", true).OpenSubKey(TrialVerify.appdir, true);
		string[] valueNames = registryKey.GetValueNames();
		foreach (string text in valueNames)
		{
			if (text == string_0)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000148 RID: 328 RVA: 0x000099D0 File Offset: 0x00007BD0
	public bool TrialValidate()
	{
		if (!this.method_0(TrialVerify.appdir))
		{
			Registry.CurrentUser.OpenSubKey("SOFTWARE", true).CreateSubKey(TrialVerify.appdir);
		}
		if (!this.method_1("first"))
		{
			Registry.CurrentUser.OpenSubKey("SOFTWARE", true).OpenSubKey(TrialVerify.appdir, true).SetValue("first", DateTime.Now);
		}
		string text = (string)Registry.CurrentUser.OpenSubKey("SOFTWARE", true).OpenSubKey(TrialVerify.appdir, true).GetValue("first");
		TimeSpan timeSpan = DateTime.Now - DateTime.Parse(text);
		if (timeSpan.Days >= this.int_0)
		{
			return false;
		}
		this.RemainDays = this.int_0 - timeSpan.Days;
		return true;
	}

	// Token: 0x040000EE RID: 238
	public int RemainDays;

	// Token: 0x040000EF RID: 239
	public static string appdir = "bnmnmnbvcbcbvcbvc";

	// Token: 0x040000F0 RID: 240
	private int int_0 = 5;
}
