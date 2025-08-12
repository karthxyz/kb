using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace WindowsApplication1.My.Resources;

[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
[CompilerGenerated]
internal class Resource_en_EN
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("WindowsApplication1.Resource.en-EN", typeof(Resource_en_EN).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static string AL => ResourceManager.GetString("AL", resourceCulture);

	internal static string BL => ResourceManager.GetString("BL", resourceCulture);

	internal static string CS => ResourceManager.GetString("CS", resourceCulture);

	internal static string DL => ResourceManager.GetString("DL", resourceCulture);

	internal static string DMS => ResourceManager.GetString("DMS", resourceCulture);

	internal static string font => ResourceManager.GetString("font", resourceCulture);

	internal static string fsize => ResourceManager.GetString("fsize", resourceCulture);

	internal static string OC => ResourceManager.GetString("OC", resourceCulture);

	internal static string PLN => ResourceManager.GetString("PLN", resourceCulture);

	internal static string SBL => ResourceManager.GetString("SBL", resourceCulture);

	internal static string SGL => ResourceManager.GetString("SGL", resourceCulture);

	internal static string SSL => ResourceManager.GetString("SSL", resourceCulture);

	internal static string STL => ResourceManager.GetString("STL", resourceCulture);

	internal Resource_en_EN()
	{
	}
}
