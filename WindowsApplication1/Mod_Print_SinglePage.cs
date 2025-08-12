using System.Diagnostics;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class Mod_Print_SinglePage
{
	[AccessedThroughProperty("m_pd_A4")]
	private static PrintDocument _m_pd_A4;

	private static PrintDocument m_pd_A4
	{
		[DebuggerNonUserCode]
		get
		{
			return _m_pd_A4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			PrintPageEventHandler val = new PrintPageEventHandler(m_pd_A4_PrintPage);
			if (_m_pd_A4 != null)
			{
				_m_pd_A4.PrintPage -= val;
			}
			_m_pd_A4 = value;
			if (_m_pd_A4 != null)
			{
				_m_pd_A4.PrintPage += val;
			}
		}
	}

	private static void m_pd_A4_PrintPage(object sender, PrintPageEventArgs e)
	{
	}

	public static void PrintOut()
	{
		m_pd_A4.Print();
	}
}
