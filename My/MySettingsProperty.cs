using System;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace mk152.My
{
	// Token: 0x0200000B RID: 11
	[HideModuleName]
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[StandardModule]
	internal sealed class MySettingsProperty
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000028 RID: 40 RVA: 0x0014A85C File Offset: 0x00148C5C
		[HelpKeyword("My.Settings")]
		internal static MySettings Settings
		{
			get
			{
				return MySettings.Default;
			}
		}
	}
}
