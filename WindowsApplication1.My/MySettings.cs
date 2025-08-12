using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1.My;

[CompilerGenerated]
[EditorBrowsable(EditorBrowsableState.Advanced)]
[GeneratedCode("Microsoft.VisualStudio.Editors.SettingsDesigner.SettingsSingleFileGenerator", "9.0.0.0")]
internal sealed class MySettings : ApplicationSettingsBase
{
	private static MySettings defaultInstance = (MySettings)(object)SettingsBase.Synchronized((SettingsBase)(object)new MySettings());

	private static bool addedHandler;

	private static object addedHandlerLockObject = RuntimeHelpers.GetObjectValue(new object());

	public static MySettings Default
	{
		get
		{
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Expected O, but got Unknown
			if (!addedHandler)
			{
				object obj = addedHandlerLockObject;
				ObjectFlowControl.CheckForSyncLockOnValueType(obj);
				Monitor.Enter(obj);
				try
				{
					if (!addedHandler)
					{
						((WindowsFormsApplicationBase)MyProject.Application).Shutdown += (ShutdownEventHandler)([DebuggerNonUserCode] [EditorBrowsable(EditorBrowsableState.Advanced)] (object sender, EventArgs e) =>
						{
							if (((WindowsFormsApplicationBase)MyProject.Application).SaveMySettingsOnExit)
							{
								((ApplicationSettingsBase)MySettingsProperty.Settings).Save();
							}
						});
						addedHandler = true;
					}
				}
				finally
				{
					Monitor.Exit(obj);
				}
			}
			return defaultInstance;
		}
	}

	[DefaultSettingValue("data source=\"C:\\Users\\Baskara\\Documents\\Visual Studio 2008\\Projects\\WindowsApplication2\\WindowsApplication2\\bin\\Debug\\filesplaces.sqlite3\"")]
	[ApplicationScopedSetting]
	[SpecialSetting(/*Could not decode attribute arguments.*/)]
	[DebuggerNonUserCode]
	public string filesplacesConnectionString => Conversions.ToString(((ApplicationSettingsBase)this)["filesplacesConnectionString"]);

	[DebuggerNonUserCode]
	[ApplicationScopedSetting]
	[DefaultSettingValue("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\\Baskara.accdb")]
	[SpecialSetting(/*Could not decode attribute arguments.*/)]
	public string BaskaraConnectionString => Conversions.ToString(((ApplicationSettingsBase)this)["BaskaraConnectionString"]);

	[DefaultSettingValue("16")]
	[DebuggerNonUserCode]
	[UserScopedSetting]
	public int height
	{
		get
		{
			return Conversions.ToInteger(((ApplicationSettingsBase)this)["height"]);
		}
		set
		{
			((ApplicationSettingsBase)this)["height"] = value;
		}
	}

	[DefaultSettingValue("1.5")]
	[DebuggerNonUserCode]
	[UserScopedSetting]
	public double FontRatio
	{
		get
		{
			return Conversions.ToDouble(((ApplicationSettingsBase)this)["FontRatio"]);
		}
		set
		{
			((ApplicationSettingsBase)this)["FontRatio"] = value;
		}
	}

	[UserScopedSetting]
	[DefaultSettingValue("6")]
	[DebuggerNonUserCode]
	public double Font_Set
	{
		get
		{
			return Conversions.ToDouble(((ApplicationSettingsBase)this)["Font_Set"]);
		}
		set
		{
			((ApplicationSettingsBase)this)["Font_Set"] = value;
		}
	}

	[UserScopedSetting]
	[DefaultSettingValue("")]
	[DebuggerNonUserCode]
	public string MyLic
	{
		get
		{
			return Conversions.ToString(((ApplicationSettingsBase)this)["MyLic"]);
		}
		set
		{
			((ApplicationSettingsBase)this)["MyLic"] = value;
		}
	}

	[DebuggerNonUserCode]
	public MySettings()
	{
	}

	[DebuggerNonUserCode]
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	private static void AutoSaveSettings(object sender, EventArgs e)
	{
		if (((WindowsFormsApplicationBase)MyProject.Application).SaveMySettingsOnExit)
		{
			((ApplicationSettingsBase)MySettingsProperty.Settings).Save();
		}
	}
}
