using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class Lagna_Dasa : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbLonSec")]
	private ComboBox _cmbLonSec;

	[AccessedThroughProperty("cmbLatSec")]
	private ComboBox _cmbLatSec;

	[AccessedThroughProperty("cmbLonEW")]
	private ComboBox _cmbLonEW;

	[AccessedThroughProperty("cmbLonMin")]
	private ComboBox _cmbLonMin;

	[AccessedThroughProperty("cmbLonDeg")]
	private ComboBox _cmbLonDeg;

	[AccessedThroughProperty("cmbday")]
	private ComboBox _cmbday;

	[AccessedThroughProperty("cmbLatMin")]
	private ComboBox _cmbLatMin;

	[AccessedThroughProperty("cmbLatDeg")]
	private ComboBox _cmbLatDeg;

	[AccessedThroughProperty("cmbLatNS")]
	private ComboBox _cmbLatNS;

	[AccessedThroughProperty("cmbSS")]
	private ComboBox _cmbSS;

	[AccessedThroughProperty("cmbMM")]
	private ComboBox _cmbMM;

	[AccessedThroughProperty("cmbHH")]
	private ComboBox _cmbHH;

	[AccessedThroughProperty("cmbMonth")]
	private ComboBox _cmbMonth;

	[AccessedThroughProperty("CmbYear")]
	private ComboBox _CmbYear;

	[AccessedThroughProperty("cmbTzMM")]
	private ComboBox _cmbTzMM;

	[AccessedThroughProperty("cmbTzHH")]
	private ComboBox _cmbTzHH;

	[AccessedThroughProperty("cmbTzPM")]
	private ComboBox _cmbTzPM;

	[AccessedThroughProperty("cmbTcPM")]
	private ComboBox _cmbTcPM;

	[AccessedThroughProperty("cmbTcMM")]
	private ComboBox _cmbTcMM;

	[AccessedThroughProperty("cmbTcHH")]
	private ComboBox _cmbTcHH;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("Lang")]
	private ComboBox _Lang;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn27")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn27;

	[AccessedThroughProperty("DataGridViewTextBoxColumn28")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn28;

	[AccessedThroughProperty("DataGridViewTextBoxColumn30")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn30;

	[AccessedThroughProperty("DataGridViewTextBoxColumn31")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn31;

	[AccessedThroughProperty("DataGridViewTextBoxColumn32")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn32;

	[AccessedThroughProperty("DataGridViewTextBoxColumn33")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn33;

	[AccessedThroughProperty("Column23")]
	private DataGridViewTextBoxColumn _Column23;

	[AccessedThroughProperty("DataGridViewTextBoxColumn23")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn23;

	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

	[AccessedThroughProperty("DataGridViewTextBoxColumn40")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn40;

	[AccessedThroughProperty("DataGridViewTextBoxColumn41")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn41;

	[AccessedThroughProperty("DataGridViewTextBoxColumn42")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn42;

	[AccessedThroughProperty("DataGridViewTextBoxColumn46")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn46;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn34")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn34;

	[AccessedThroughProperty("DataGridViewTextBoxColumn35")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn35;

	[AccessedThroughProperty("DataGridViewTextBoxColumn36")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn36;

	[AccessedThroughProperty("DataGridViewTextBoxColumn43")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn43;

	[AccessedThroughProperty("DataGridViewTextBoxColumn44")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn44;

	[AccessedThroughProperty("DataGridViewTextBoxColumn45")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn45;

	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[AccessedThroughProperty("DataGridViewTextBoxColumn21")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn22")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn22;

	[AccessedThroughProperty("DataGridViewTextBoxColumn24")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn24;

	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	[AccessedThroughProperty("DataGridViewTextBoxColumn47")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn47;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[AccessedThroughProperty("DataGridViewTextBoxColumn37")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn37;

	[AccessedThroughProperty("DataGridViewTextBoxColumn38")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn38;

	[AccessedThroughProperty("DataGridViewTextBoxColumn39")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn39;

	[AccessedThroughProperty("DataGridViewTextBoxColumn48")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn48;

	[AccessedThroughProperty("DataGridViewTextBoxColumn49")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn49;

	[AccessedThroughProperty("DataGridViewTextBoxColumn50")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn50;

	[AccessedThroughProperty("DataGridViewTextBoxColumn51")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn51;

	[AccessedThroughProperty("DataGridViewTextBoxColumn52")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn52;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn53")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn53;

	[AccessedThroughProperty("DataGridViewTextBoxColumn54")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn54;

	[AccessedThroughProperty("DataGridViewTextBoxColumn55")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn55;

	[AccessedThroughProperty("DataGridViewTextBoxColumn56")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn56;

	[AccessedThroughProperty("DataGridViewTextBoxColumn57")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn57;

	[AccessedThroughProperty("DataGridViewTextBoxColumn58")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn58;

	public double[] juldateGMT_G;

	private double[] juldateGMT_H;

	private double[] juldateGMT_I;

	private double[] juldateGMT_J;

	private double[] juldateGMT_K;

	private double[] isRe;

	private int asel;

	internal virtual ComboBox cmbLonSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLonSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLonSec = value;
		}
	}

	internal virtual ComboBox cmbLatSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatSec = value;
		}
	}

	internal virtual ComboBox cmbLonEW
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLonEW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLonEW = value;
		}
	}

	internal virtual ComboBox cmbLonMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLonMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLonMin = value;
		}
	}

	internal virtual ComboBox cmbLonDeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLonDeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLonDeg = value;
		}
	}

	internal virtual ComboBox cmbday
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbday = value;
		}
	}

	internal virtual ComboBox cmbLatMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatMin = value;
		}
	}

	internal virtual ComboBox cmbLatDeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatDeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatDeg = value;
		}
	}

	internal virtual ComboBox cmbLatNS
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatNS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatNS = value;
		}
	}

	internal virtual ComboBox cmbSS
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSS = value;
		}
	}

	internal virtual ComboBox cmbMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMM = value;
		}
	}

	internal virtual ComboBox cmbHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbHH = value;
		}
	}

	internal virtual ComboBox cmbMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMonth = value;
		}
	}

	internal virtual ComboBox CmbYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbYear = value;
		}
	}

	internal virtual ComboBox cmbTzMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTzMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTzMM = value;
		}
	}

	internal virtual ComboBox cmbTzHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTzHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTzHH = value;
		}
	}

	internal virtual ComboBox cmbTzPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTzPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTzPM = value;
		}
	}

	internal virtual ComboBox cmbTcPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTcPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTcPM = value;
		}
	}

	internal virtual ComboBox cmbTcMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTcMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTcMM = value;
		}
	}

	internal virtual ComboBox cmbTcHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTcHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTcHH = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button2_Click;
			if (_Button2 != null)
			{
				((Control)_Button2).Click -= eventHandler;
			}
			_Button2 = value;
			if (_Button2 != null)
			{
				((Control)_Button2).Click += eventHandler;
			}
		}
	}

	internal virtual DataGridView DataGridView1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView1 = value;
		}
	}

	internal virtual DataGridView DataGridView2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView2 = value;
		}
	}

	internal virtual DataGridView DataGridView3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView3 = value;
		}
	}

	internal virtual ComboBox Lang
	{
		[DebuggerNonUserCode]
		get
		{
			return _Lang;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Lang = value;
		}
	}

	internal virtual DataGridView DataGridView4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView4_CellClick);
			if (_DataGridView4 != null)
			{
				_DataGridView4.CellClick -= val;
			}
			_DataGridView4 = value;
			if (_DataGridView4 != null)
			{
				_DataGridView4.CellClick += val;
			}
		}
	}

	internal virtual DataGridView DataGridView9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView9_CellClick);
			if (_DataGridView9 != null)
			{
				_DataGridView9.CellClick -= val;
			}
			_DataGridView9 = value;
			if (_DataGridView9 != null)
			{
				_DataGridView9.CellClick += val;
			}
		}
	}

	internal virtual DataGridView DataGridView5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView5_CellClick);
			if (_DataGridView5 != null)
			{
				_DataGridView5.CellClick -= val;
			}
			_DataGridView5 = value;
			if (_DataGridView5 != null)
			{
				_DataGridView5.CellClick += val;
			}
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button1_Click_1;
			if (_Button1 != null)
			{
				((Control)_Button1).Click -= eventHandler;
			}
			_Button1 = value;
			if (_Button1 != null)
			{
				((Control)_Button1).Click += eventHandler;
			}
		}
	}

	internal virtual DataGridView DataGridView11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView11 = value;
		}
	}

	internal virtual DataGridView DataGridView6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView6_CellClick);
			EventHandler eventHandler = DataGridView6_Click;
			if (_DataGridView6 != null)
			{
				_DataGridView6.CellClick -= val;
				((Control)_DataGridView6).Click -= eventHandler;
			}
			_DataGridView6 = value;
			if (_DataGridView6 != null)
			{
				_DataGridView6.CellClick += val;
				((Control)_DataGridView6).Click += eventHandler;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn27
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn27 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn28
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn28 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn30
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn30 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn31
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn31 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn32
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn32 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn33
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn33 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column23 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn23
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn23 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn25
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn25 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn29
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn29 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn40
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn40 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn41
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn41 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn42
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn42 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn46
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn46 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn34
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn34 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn35
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn35 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn36
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn36 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn43
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn43 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn44
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn44 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn45
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn45 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn19
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn19 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn20
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn21
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn22
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn22 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn24
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn24 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn26
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn26 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn47
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn47 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn1 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn2 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn3
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn3 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn4
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn5
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn6
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn7 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn8 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn9 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn10 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn11
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn12 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn13 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn14
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn14 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn15
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn15 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn16
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn16 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn17
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn17 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn18
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn18 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn37
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn37 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn38
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn38 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn39
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn39 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn48
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn48 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn49
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn49 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn50
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn50 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn51
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn51 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn52
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn52 = value;
		}
	}

	internal virtual DataGridView DataGridView7
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView7 = value;
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button3_Click;
			if (_Button3 != null)
			{
				((Control)_Button3).Click -= eventHandler;
			}
			_Button3 = value;
			if (_Button3 != null)
			{
				((Control)_Button3).Click += eventHandler;
			}
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn53
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn53 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn54
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn54 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn55
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn55 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn56
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn56 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn57
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn57 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn58
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn58 = value;
		}
	}

	public Lagna_Dasa()
	{
		((Form)this).Load += Lagna_Dasa_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		juldateGMT_G = new double[16];
		juldateGMT_H = new double[101];
		juldateGMT_I = new double[101];
		juldateGMT_J = new double[101];
		juldateGMT_K = new double[101];
		isRe = new double[12];
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			((Form)this).Dispose(disposing);
		}
	}

	[DebuggerStepThrough]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected O, but got Unknown
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Expected O, but got Unknown
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected O, but got Unknown
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected O, but got Unknown
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected O, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Expected O, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected O, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dc: Expected O, but got Unknown
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected O, but got Unknown
		//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Expected O, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected O, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected O, but got Unknown
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected O, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Expected O, but got Unknown
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0248: Expected O, but got Unknown
		//IL_024a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected O, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_0260: Expected O, but got Unknown
		//IL_0262: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Expected O, but got Unknown
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Expected O, but got Unknown
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Expected O, but got Unknown
		//IL_0286: Unknown result type (might be due to invalid IL or missing references)
		//IL_0290: Expected O, but got Unknown
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_029c: Expected O, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected O, but got Unknown
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b4: Expected O, but got Unknown
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Expected O, but got Unknown
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Expected O, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected O, but got Unknown
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e4: Expected O, but got Unknown
		//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Expected O, but got Unknown
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected O, but got Unknown
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Expected O, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected O, but got Unknown
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0338: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected O, but got Unknown
		//IL_0352: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected O, but got Unknown
		//IL_035e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected O, but got Unknown
		//IL_036a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0374: Expected O, but got Unknown
		//IL_0376: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected O, but got Unknown
		//IL_0382: Unknown result type (might be due to invalid IL or missing references)
		//IL_038c: Expected O, but got Unknown
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Expected O, but got Unknown
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a4: Expected O, but got Unknown
		//IL_03a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b0: Expected O, but got Unknown
		//IL_03b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected O, but got Unknown
		//IL_03be: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c8: Expected O, but got Unknown
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d4: Expected O, but got Unknown
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e0: Expected O, but got Unknown
		//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Expected O, but got Unknown
		//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f8: Expected O, but got Unknown
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Expected O, but got Unknown
		//IL_0406: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Expected O, but got Unknown
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_041c: Expected O, but got Unknown
		//IL_041e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Expected O, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Expected O, but got Unknown
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_0440: Expected O, but got Unknown
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_044c: Expected O, but got Unknown
		//IL_044e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Expected O, but got Unknown
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Expected O, but got Unknown
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Expected O, but got Unknown
		//IL_0472: Unknown result type (might be due to invalid IL or missing references)
		//IL_047c: Expected O, but got Unknown
		//IL_047e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Expected O, but got Unknown
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected O, but got Unknown
		//IL_0496: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Expected O, but got Unknown
		//IL_04a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Expected O, but got Unknown
		//IL_04ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b8: Expected O, but got Unknown
		//IL_04ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Expected O, but got Unknown
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Expected O, but got Unknown
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Expected O, but got Unknown
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Expected O, but got Unknown
		//IL_04ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Expected O, but got Unknown
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected O, but got Unknown
		//IL_0502: Unknown result type (might be due to invalid IL or missing references)
		//IL_050c: Expected O, but got Unknown
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected O, but got Unknown
		//IL_051a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Expected O, but got Unknown
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Expected O, but got Unknown
		//IL_0532: Unknown result type (might be due to invalid IL or missing references)
		//IL_053c: Expected O, but got Unknown
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Expected O, but got Unknown
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Expected O, but got Unknown
		//IL_0698: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Expected O, but got Unknown
		//IL_0748: Unknown result type (might be due to invalid IL or missing references)
		//IL_0752: Expected O, but got Unknown
		//IL_07f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0802: Expected O, but got Unknown
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Expected O, but got Unknown
		//IL_0981: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Expected O, but got Unknown
		//IL_0a30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Expected O, but got Unknown
		//IL_0ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aea: Expected O, but got Unknown
		//IL_0b90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9a: Expected O, but got Unknown
		//IL_0c40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c4a: Expected O, but got Unknown
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf9: Expected O, but got Unknown
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da8: Expected O, but got Unknown
		//IL_0e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e57: Expected O, but got Unknown
		//IL_0efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f06: Expected O, but got Unknown
		//IL_0fab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb5: Expected O, but got Unknown
		//IL_105b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1065: Expected O, but got Unknown
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Expected O, but got Unknown
		//IL_11bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c5: Expected O, but got Unknown
		//IL_126a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1274: Expected O, but got Unknown
		//IL_1319: Unknown result type (might be due to invalid IL or missing references)
		//IL_1323: Expected O, but got Unknown
		//IL_13d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e3: Expected O, but got Unknown
		//IL_149d: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a7: Expected O, but got Unknown
		//IL_1572: Unknown result type (might be due to invalid IL or missing references)
		//IL_157c: Expected O, but got Unknown
		//IL_163f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1649: Expected O, but got Unknown
		//IL_19bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c5: Expected O, but got Unknown
		//IL_1a95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a9f: Expected O, but got Unknown
		//IL_1b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b6c: Expected O, but got Unknown
		//IL_1e78: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e82: Expected O, but got Unknown
		//IL_1f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f59: Expected O, but got Unknown
		//IL_2014: Unknown result type (might be due to invalid IL or missing references)
		//IL_201e: Expected O, but got Unknown
		//IL_23d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_23db: Expected O, but got Unknown
		//IL_24b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_24c0: Expected O, but got Unknown
		//IL_2580: Unknown result type (might be due to invalid IL or missing references)
		//IL_258a: Expected O, but got Unknown
		//IL_28ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_28f7: Expected O, but got Unknown
		//IL_29d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_29dc: Expected O, but got Unknown
		//IL_2a9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa6: Expected O, but got Unknown
		//IL_2e09: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e13: Expected O, but got Unknown
		//IL_2eee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ef8: Expected O, but got Unknown
		//IL_2fb5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fbf: Expected O, but got Unknown
		//IL_330f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3319: Expected O, but got Unknown
		//IL_33e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ed: Expected O, but got Unknown
		//IL_34c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d2: Expected O, but got Unknown
		//IL_3592: Unknown result type (might be due to invalid IL or missing references)
		//IL_359c: Expected O, but got Unknown
		//IL_3900: Unknown result type (might be due to invalid IL or missing references)
		//IL_390a: Expected O, but got Unknown
		//IL_39f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_39fa: Expected O, but got Unknown
		//IL_3aba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ac4: Expected O, but got Unknown
		//IL_3e7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e89: Expected O, but got Unknown
		//IL_3f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f63: Expected O, but got Unknown
		//IL_4026: Unknown result type (might be due to invalid IL or missing references)
		//IL_4030: Expected O, but got Unknown
		//IL_4334: Unknown result type (might be due to invalid IL or missing references)
		//IL_433e: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		DataGridViewCellStyle val7 = new DataGridViewCellStyle();
		DataGridViewCellStyle val8 = new DataGridViewCellStyle();
		DataGridViewCellStyle val9 = new DataGridViewCellStyle();
		DataGridViewCellStyle val10 = new DataGridViewCellStyle();
		DataGridViewCellStyle val11 = new DataGridViewCellStyle();
		DataGridViewCellStyle val12 = new DataGridViewCellStyle();
		DataGridViewCellStyle val13 = new DataGridViewCellStyle();
		DataGridViewCellStyle val14 = new DataGridViewCellStyle();
		DataGridViewCellStyle val15 = new DataGridViewCellStyle();
		DataGridViewCellStyle val16 = new DataGridViewCellStyle();
		DataGridViewCellStyle val17 = new DataGridViewCellStyle();
		DataGridViewCellStyle val18 = new DataGridViewCellStyle();
		DataGridViewCellStyle val19 = new DataGridViewCellStyle();
		DataGridViewCellStyle val20 = new DataGridViewCellStyle();
		DataGridViewCellStyle val21 = new DataGridViewCellStyle();
		DataGridViewCellStyle val22 = new DataGridViewCellStyle();
		DataGridViewCellStyle val23 = new DataGridViewCellStyle();
		DataGridViewCellStyle val24 = new DataGridViewCellStyle();
		DataGridViewCellStyle val25 = new DataGridViewCellStyle();
		DataGridViewCellStyle val26 = new DataGridViewCellStyle();
		DataGridViewCellStyle val27 = new DataGridViewCellStyle();
		DataGridViewCellStyle val28 = new DataGridViewCellStyle();
		DataGridViewCellStyle val29 = new DataGridViewCellStyle();
		DataGridViewCellStyle val30 = new DataGridViewCellStyle();
		DataGridViewCellStyle val31 = new DataGridViewCellStyle();
		DataGridViewCellStyle val32 = new DataGridViewCellStyle();
		DataGridViewCellStyle val33 = new DataGridViewCellStyle();
		DataGridViewCellStyle val34 = new DataGridViewCellStyle();
		DataGridViewCellStyle val35 = new DataGridViewCellStyle();
		DataGridViewCellStyle val36 = new DataGridViewCellStyle();
		cmbLonSec = new ComboBox();
		cmbLatSec = new ComboBox();
		cmbLonEW = new ComboBox();
		cmbLonMin = new ComboBox();
		cmbLonDeg = new ComboBox();
		cmbday = new ComboBox();
		cmbLatMin = new ComboBox();
		cmbLatDeg = new ComboBox();
		cmbLatNS = new ComboBox();
		cmbSS = new ComboBox();
		cmbMM = new ComboBox();
		cmbHH = new ComboBox();
		cmbMonth = new ComboBox();
		CmbYear = new ComboBox();
		cmbTzMM = new ComboBox();
		cmbTzHH = new ComboBox();
		cmbTzPM = new ComboBox();
		cmbTcPM = new ComboBox();
		cmbTcMM = new ComboBox();
		cmbTcHH = new ComboBox();
		Button2 = new Button();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		DataGridView3 = new DataGridView();
		DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		Lang = new ComboBox();
		DataGridView4 = new DataGridView();
		DataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn47 = new DataGridViewTextBoxColumn();
		DataGridView9 = new DataGridView();
		DataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		Column23 = new DataGridViewTextBoxColumn();
		DataGridView5 = new DataGridView();
		DataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn46 = new DataGridViewTextBoxColumn();
		Button1 = new Button();
		DataGridView11 = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn44 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
		DataGridView6 = new DataGridView();
		DataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn48 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn49 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn50 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn51 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn52 = new DataGridViewTextBoxColumn();
		DataGridView7 = new DataGridView();
		DataGridViewTextBoxColumn53 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn54 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn55 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn56 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn57 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn58 = new DataGridViewTextBoxColumn();
		Button3 = new Button();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)DataGridView3).BeginInit();
		((ISupportInitialize)DataGridView4).BeginInit();
		((ISupportInitialize)DataGridView9).BeginInit();
		((ISupportInitialize)DataGridView5).BeginInit();
		((ISupportInitialize)DataGridView11).BeginInit();
		((ISupportInitialize)DataGridView6).BeginInit();
		((ISupportInitialize)DataGridView7).BeginInit();
		((Control)this).SuspendLayout();
		cmbLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonSec.ForeColor = Color.Red;
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj = cmbLonSec;
		Point location = new Point(1087, 47);
		((Control)obj).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj2 = cmbLonSec;
		Size size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)cmbLonSec).TabIndex = 15;
		cmbLonSec.Text = "00";
		cmbLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatSec.ForeColor = Color.Red;
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj3 = cmbLatSec;
		location = new Point(990, 47);
		((Control)obj3).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj4 = cmbLatSec;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbLatSec).TabIndex = 11;
		cmbLatSec.Text = "00";
		cmbLonEW.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonEW.ForeColor = Color.Red;
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj5 = cmbLonEW;
		location = new Point(1111, 47);
		((Control)obj5).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj6 = cmbLonEW;
		size = new Size(22, 22);
		((Control)obj6).Size = size;
		((Control)cmbLonEW).TabIndex = 16;
		cmbLonEW.Text = "E";
		cmbLonMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonMin.ForeColor = Color.Red;
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj7 = cmbLonMin;
		location = new Point(1063, 47);
		((Control)obj7).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj8 = cmbLonMin;
		size = new Size(25, 22);
		((Control)obj8).Size = size;
		((Control)cmbLonMin).TabIndex = 14;
		cmbLonMin.Text = "21";
		cmbLonDeg.DropDownHeight = 50;
		cmbLonDeg.DropDownStyle = (ComboBoxStyle)0;
		cmbLonDeg.DropDownWidth = 35;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonDeg.ForeColor = Color.Red;
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		cmbLonDeg.IntegralHeight = false;
		ComboBox obj9 = cmbLonDeg;
		location = new Point(1040, 47);
		((Control)obj9).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj10 = cmbLonDeg;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)cmbLonDeg).TabIndex = 13;
		cmbLonDeg.Text = "77";
		cmbday.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbday).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbday.ForeColor = Color.Red;
		((ListControl)cmbday).FormattingEnabled = true;
		ComboBox obj11 = cmbday;
		location = new Point(942, 19);
		((Control)obj11).Location = location;
		((Control)cmbday).Name = "cmbday";
		ComboBox obj12 = cmbday;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
		((Control)cmbday).TabIndex = 0;
		cmbday.Text = "05";
		cmbLatMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatMin.ForeColor = Color.Red;
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj13 = cmbLatMin;
		location = new Point(966, 47);
		((Control)obj13).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj14 = cmbLatMin;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)cmbLatMin).TabIndex = 10;
		cmbLatMin.Text = "01";
		cmbLatDeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatDeg.ForeColor = Color.Red;
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj15 = cmbLatDeg;
		location = new Point(942, 47);
		((Control)obj15).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj16 = cmbLatDeg;
		size = new Size(25, 22);
		((Control)obj16).Size = size;
		((Control)cmbLatDeg).TabIndex = 9;
		cmbLatDeg.Text = "10";
		cmbLatNS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatNS.ForeColor = Color.Red;
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj17 = cmbLatNS;
		location = new Point(1014, 47);
		((Control)obj17).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj18 = cmbLatNS;
		size = new Size(22, 22);
		((Control)obj18).Size = size;
		((Control)cmbLatNS).TabIndex = 12;
		cmbLatNS.Text = "N";
		cmbSS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbSS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbSS.ForeColor = Color.Red;
		((ListControl)cmbSS).FormattingEnabled = true;
		ComboBox obj19 = cmbSS;
		location = new Point(1089, 18);
		((Control)obj19).Location = location;
		((Control)cmbSS).Name = "cmbSS";
		ComboBox obj20 = cmbSS;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)cmbSS).TabIndex = 5;
		cmbSS.Text = "05";
		cmbMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMM.ForeColor = Color.Red;
		((ListControl)cmbMM).FormattingEnabled = true;
		ComboBox obj21 = cmbMM;
		location = new Point(1065, 18);
		((Control)obj21).Location = location;
		((Control)cmbMM).Name = "cmbMM";
		ComboBox obj22 = cmbMM;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)cmbMM).TabIndex = 4;
		cmbMM.Text = "59";
		cmbHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbHH.ForeColor = Color.Red;
		((ListControl)cmbHH).FormattingEnabled = true;
		ComboBox obj23 = cmbHH;
		location = new Point(1041, 18);
		((Control)obj23).Location = location;
		((Control)cmbHH).Name = "cmbHH";
		ComboBox obj24 = cmbHH;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)cmbHH).TabIndex = 3;
		cmbHH.Text = "03";
		cmbMonth.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonth).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMonth.ForeColor = Color.Red;
		((ListControl)cmbMonth).FormattingEnabled = true;
		ComboBox obj25 = cmbMonth;
		location = new Point(965, 19);
		((Control)obj25).Location = location;
		((Control)cmbMonth).Name = "cmbMonth";
		ComboBox obj26 = cmbMonth;
		size = new Size(25, 22);
		((Control)obj26).Size = size;
		((Control)cmbMonth).TabIndex = 1;
		cmbMonth.Text = "01";
		CmbYear.DropDownStyle = (ComboBoxStyle)0;
		((Control)CmbYear).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		CmbYear.ForeColor = Color.Red;
		((ListControl)CmbYear).FormattingEnabled = true;
		ComboBox cmbYear = CmbYear;
		location = new Point(989, 19);
		((Control)cmbYear).Location = location;
		((Control)CmbYear).Name = "CmbYear";
		ComboBox cmbYear2 = CmbYear;
		size = new Size(46, 22);
		((Control)cmbYear2).Size = size;
		((Control)CmbYear).TabIndex = 2;
		CmbYear.Text = "1964";
		cmbTzMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzMM.ForeColor = Color.Red;
		((ListControl)cmbTzMM).FormattingEnabled = true;
		ComboBox obj27 = cmbTzMM;
		location = new Point(1183, 47);
		((Control)obj27).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj28 = cmbTzMM;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)cmbTzMM).TabIndex = 19;
		cmbTzMM.Text = "30";
		cmbTzHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzHH.ForeColor = Color.Red;
		((ListControl)cmbTzHH).FormattingEnabled = true;
		ComboBox obj29 = cmbTzHH;
		location = new Point(1159, 47);
		((Control)obj29).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj30 = cmbTzHH;
		size = new Size(25, 22);
		((Control)obj30).Size = size;
		((Control)cmbTzHH).TabIndex = 18;
		cmbTzHH.Text = "05";
		cmbTzPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzPM.ForeColor = Color.Red;
		((ListControl)cmbTzPM).FormattingEnabled = true;
		ComboBox obj31 = cmbTzPM;
		location = new Point(1138, 47);
		((Control)obj31).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj32 = cmbTzPM;
		size = new Size(22, 22);
		((Control)obj32).Size = size;
		((Control)cmbTzPM).TabIndex = 17;
		cmbTzPM.Text = "+";
		cmbTcPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcPM.ForeColor = Color.Red;
		((ListControl)cmbTcPM).FormattingEnabled = true;
		ComboBox obj33 = cmbTcPM;
		location = new Point(1138, 18);
		((Control)obj33).Location = location;
		((Control)cmbTcPM).Name = "cmbTcPM";
		ComboBox obj34 = cmbTcPM;
		size = new Size(22, 22);
		((Control)obj34).Size = size;
		((Control)cmbTcPM).TabIndex = 6;
		cmbTcPM.Text = "+";
		cmbTcMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcMM.ForeColor = Color.Red;
		((ListControl)cmbTcMM).FormattingEnabled = true;
		ComboBox obj35 = cmbTcMM;
		location = new Point(1183, 18);
		((Control)obj35).Location = location;
		((Control)cmbTcMM).Name = "cmbTcMM";
		ComboBox obj36 = cmbTcMM;
		size = new Size(25, 22);
		((Control)obj36).Size = size;
		((Control)cmbTcMM).TabIndex = 8;
		cmbTcMM.Text = "00";
		cmbTcHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcHH.ForeColor = Color.Red;
		((ListControl)cmbTcHH).FormattingEnabled = true;
		ComboBox obj37 = cmbTcHH;
		location = new Point(1159, 18);
		((Control)obj37).Location = location;
		((Control)cmbTcHH).Name = "cmbTcHH";
		ComboBox obj38 = cmbTcHH;
		size = new Size(25, 22);
		((Control)obj38).Size = size;
		((Control)cmbTcHH).TabIndex = 7;
		cmbTcHH.Text = "00";
		((ButtonBase)Button2).BackColor = Color.Green;
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		((Control)Button2).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button2).ForeColor = SystemColors.ControlLightLight;
		Button button = Button2;
		location = new Point(1040, 74);
		((Control)button).Location = location;
		((Control)Button2).Name = "Button2";
		Button button2 = Button2;
		size = new Size(93, 22);
		((Control)button2).Size = size;
		((Control)Button2).TabIndex = 21;
		((ButtonBase)Button2).Text = "Transit";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Control;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.WindowText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView1.ColumnHeadersDefaultCellStyle = val;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val2;
		DataGridView1.EditMode = (DataGridViewEditMode)4;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView1;
		location = new Point(465, 265);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Control;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.WindowText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = SystemColors.HighlightText;
		val3.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowHeadersDefaultCellStyle = val3;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 38;
		val4.ForeColor = Color.FromArgb(0, 0, 192);
		val4.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val4.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView1.RowsDefaultCellStyle = val4;
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)2;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView2 = DataGridView1;
		size = new Size(251, 422);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 112;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).FillWeight = 106.599f;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).FillWeight = 137.0558f;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		DataGridViewTextBoxColumn2.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).FillWeight = 128.5782f;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		DataGridViewTextBoxColumn3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).FillWeight = 75.92234f;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		DataGridViewTextBoxColumn4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).FillWeight = 107.1845f;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		DataGridViewTextBoxColumn5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).FillWeight = 44.66019f;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		DataGridViewTextBoxColumn6.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 40;
		DataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
		val5.Alignment = (DataGridViewContentAlignment)16;
		val5.BackColor = SystemColors.Control;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.WindowText;
		val5.SelectionBackColor = SystemColors.Highlight;
		val5.SelectionForeColor = SystemColors.HighlightText;
		val5.WrapMode = (DataGridViewTriState)1;
		DataGridView2.ColumnHeadersDefaultCellStyle = val5;
		DataGridView2.ColumnHeadersHeight = 20;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)DataGridViewTextBoxColumn10,
			(DataGridViewColumn)DataGridViewTextBoxColumn11,
			(DataGridViewColumn)DataGridViewTextBoxColumn12
		});
		val6.Alignment = (DataGridViewContentAlignment)16;
		val6.BackColor = SystemColors.Window;
		val6.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val6.ForeColor = SystemColors.ControlText;
		val6.SelectionBackColor = SystemColors.Highlight;
		val6.SelectionForeColor = SystemColors.HighlightText;
		val6.WrapMode = (DataGridViewTriState)2;
		DataGridView2.DefaultCellStyle = val6;
		DataGridView2.EditMode = (DataGridViewEditMode)4;
		DataGridView2.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView2;
		location = new Point(716, 265);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		val7.Alignment = (DataGridViewContentAlignment)16;
		val7.BackColor = SystemColors.Control;
		val7.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val7.ForeColor = SystemColors.WindowText;
		val7.SelectionBackColor = SystemColors.Highlight;
		val7.SelectionForeColor = SystemColors.HighlightText;
		val7.WrapMode = (DataGridViewTriState)1;
		DataGridView2.RowHeadersDefaultCellStyle = val7;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.RowHeadersWidth = 38;
		val8.ForeColor = Color.FromArgb(0, 0, 192);
		val8.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val8.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView2.RowsDefaultCellStyle = val8;
		DataGridView2.RowTemplate.Height = 16;
		DataGridView2.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView2.ScrollBars = (ScrollBars)2;
		DataGridView2.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView4 = DataGridView2;
		size = new Size(251, 422);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView2).TabIndex = 113;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Pla";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		DataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		DataGridViewTextBoxColumn10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		DataGridViewTextBoxColumn11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		DataGridViewTextBoxColumn12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Width = 40;
		DataGridView3.BackgroundColor = SystemColors.ButtonHighlight;
		val9.Alignment = (DataGridViewContentAlignment)16;
		val9.BackColor = SystemColors.Control;
		val9.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val9.ForeColor = SystemColors.WindowText;
		val9.SelectionBackColor = SystemColors.Highlight;
		val9.SelectionForeColor = SystemColors.HighlightText;
		val9.WrapMode = (DataGridViewTriState)1;
		DataGridView3.ColumnHeadersDefaultCellStyle = val9;
		DataGridView3.ColumnHeadersHeight = 20;
		DataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn13,
			(DataGridViewColumn)DataGridViewTextBoxColumn14,
			(DataGridViewColumn)DataGridViewTextBoxColumn15,
			(DataGridViewColumn)DataGridViewTextBoxColumn16,
			(DataGridViewColumn)DataGridViewTextBoxColumn17,
			(DataGridViewColumn)DataGridViewTextBoxColumn18
		});
		val10.Alignment = (DataGridViewContentAlignment)16;
		val10.BackColor = SystemColors.Window;
		val10.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val10.ForeColor = SystemColors.ControlText;
		val10.SelectionBackColor = SystemColors.Highlight;
		val10.SelectionForeColor = SystemColors.HighlightText;
		val10.WrapMode = (DataGridViewTriState)2;
		DataGridView3.DefaultCellStyle = val10;
		DataGridView3.EditMode = (DataGridViewEditMode)4;
		DataGridView3.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView3;
		location = new Point(967, 265);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView3).Name = "DataGridView3";
		val11.Alignment = (DataGridViewContentAlignment)16;
		val11.BackColor = SystemColors.Control;
		val11.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val11.ForeColor = SystemColors.WindowText;
		val11.SelectionBackColor = SystemColors.Highlight;
		val11.SelectionForeColor = SystemColors.HighlightText;
		val11.WrapMode = (DataGridViewTriState)1;
		DataGridView3.RowHeadersDefaultCellStyle = val11;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.RowHeadersWidth = 38;
		val12.ForeColor = Color.FromArgb(0, 0, 192);
		val12.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val12.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView3.RowsDefaultCellStyle = val12;
		DataGridView3.RowTemplate.Height = 16;
		DataGridView3.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView3.ScrollBars = (ScrollBars)2;
		DataGridView3.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView6 = DataGridView3;
		size = new Size(251, 422);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView3).TabIndex = 114;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "Pla";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		DataGridViewTextBoxColumn13.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		DataGridViewTextBoxColumn14.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		DataGridViewTextBoxColumn15.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		DataGridViewTextBoxColumn16.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		DataGridViewTextBoxColumn17.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		DataGridViewTextBoxColumn18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Width = 40;
		((ListControl)Lang).FormattingEnabled = true;
		Lang.Items.AddRange(new object[2] { "Tamil", "English" });
		ComboBox lang = Lang;
		location = new Point(1139, 75);
		((Control)lang).Location = location;
		((Control)Lang).Name = "Lang";
		ComboBox lang2 = Lang;
		size = new Size(69, 21);
		((Control)lang2).Size = size;
		((Control)Lang).TabIndex = 23;
		Lang.Text = "English";
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView4.BorderStyle = (BorderStyle)0;
		val13.Alignment = (DataGridViewContentAlignment)16;
		val13.BackColor = SystemColors.Control;
		val13.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val13.ForeColor = SystemColors.WindowText;
		val13.SelectionBackColor = SystemColors.Highlight;
		val13.SelectionForeColor = SystemColors.HighlightText;
		val13.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val13;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn19,
			(DataGridViewColumn)DataGridViewTextBoxColumn20,
			(DataGridViewColumn)DataGridViewTextBoxColumn21,
			(DataGridViewColumn)DataGridViewTextBoxColumn22,
			(DataGridViewColumn)DataGridViewTextBoxColumn24,
			(DataGridViewColumn)DataGridViewTextBoxColumn26,
			(DataGridViewColumn)DataGridViewTextBoxColumn47
		});
		val14.Alignment = (DataGridViewContentAlignment)16;
		val14.BackColor = SystemColors.Window;
		val14.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val14.ForeColor = SystemColors.ControlText;
		val14.SelectionBackColor = SystemColors.Highlight;
		val14.SelectionForeColor = SystemColors.HighlightText;
		val14.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val14;
		DataGridView4.EditMode = (DataGridViewEditMode)4;
		DataGridView4.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView7 = DataGridView4;
		location = new Point(12, 365);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		val15.Alignment = (DataGridViewContentAlignment)16;
		val15.BackColor = SystemColors.Control;
		val15.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val15.ForeColor = SystemColors.WindowText;
		val15.SelectionBackColor = SystemColors.Highlight;
		val15.SelectionForeColor = SystemColors.HighlightText;
		val15.WrapMode = (DataGridViewTriState)1;
		DataGridView4.RowHeadersDefaultCellStyle = val15;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidth = 38;
		val16.ForeColor = Color.FromArgb(0, 0, 192);
		val16.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val16.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView4.RowsDefaultCellStyle = val16;
		DataGridView4.RowTemplate.Height = 16;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)2;
		DataGridView4.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView8 = DataGridView4;
		size = new Size(447, 166);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView4).TabIndex = 119;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "Dasa";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		DataGridViewTextBoxColumn19.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		DataGridViewTextBoxColumn20.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn21).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn21).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn21).Name = "DataGridViewTextBoxColumn21";
		DataGridViewTextBoxColumn21.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn21).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn22).Name = "DataGridViewTextBoxColumn22";
		DataGridViewTextBoxColumn22.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn24).Name = "DataGridViewTextBoxColumn24";
		DataGridViewTextBoxColumn24.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn26).Name = "DataGridViewTextBoxColumn26";
		DataGridViewTextBoxColumn26.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn47).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn47).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn47).Name = "DataGridViewTextBoxColumn47";
		DataGridViewTextBoxColumn47.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn47).Width = 21;
		DataGridView9.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView9.BorderStyle = (BorderStyle)0;
		val17.Alignment = (DataGridViewContentAlignment)16;
		val17.BackColor = SystemColors.Control;
		val17.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val17.ForeColor = SystemColors.WindowText;
		val17.SelectionBackColor = SystemColors.Highlight;
		val17.SelectionForeColor = SystemColors.HighlightText;
		val17.WrapMode = (DataGridViewTriState)1;
		DataGridView9.ColumnHeadersDefaultCellStyle = val17;
		DataGridView9.ColumnHeadersHeight = 20;
		DataGridView9.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn27,
			(DataGridViewColumn)DataGridViewTextBoxColumn28,
			(DataGridViewColumn)DataGridViewTextBoxColumn30,
			(DataGridViewColumn)DataGridViewTextBoxColumn31,
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)Column23
		});
		val18.Alignment = (DataGridViewContentAlignment)16;
		val18.BackColor = SystemColors.Window;
		val18.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val18.ForeColor = SystemColors.ControlText;
		val18.SelectionBackColor = SystemColors.Highlight;
		val18.SelectionForeColor = SystemColors.HighlightText;
		val18.WrapMode = (DataGridViewTriState)2;
		DataGridView9.DefaultCellStyle = val18;
		DataGridView9.EditMode = (DataGridViewEditMode)4;
		DataGridView9.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView9 = DataGridView9;
		location = new Point(12, 187);
		((Control)dataGridView9).Location = location;
		((Control)DataGridView9).Name = "DataGridView9";
		val19.Alignment = (DataGridViewContentAlignment)16;
		val19.BackColor = SystemColors.Control;
		val19.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val19.ForeColor = SystemColors.WindowText;
		val19.SelectionBackColor = SystemColors.Highlight;
		val19.SelectionForeColor = SystemColors.HighlightText;
		val19.WrapMode = (DataGridViewTriState)1;
		DataGridView9.RowHeadersDefaultCellStyle = val19;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.RowHeadersWidth = 38;
		val20.ForeColor = Color.FromArgb(0, 0, 192);
		val20.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val20.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView9.RowsDefaultCellStyle = val20;
		DataGridView9.RowTemplate.Height = 16;
		DataGridView9.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView9.ScrollBars = (ScrollBars)2;
		DataGridView9.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView10 = DataGridView9;
		size = new Size(447, 168);
		((Control)dataGridView10).Size = size;
		((Control)DataGridView9).TabIndex = 118;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).HeaderText = "Dasa";
		((DataGridViewColumn)DataGridViewTextBoxColumn27).Name = "DataGridViewTextBoxColumn27";
		DataGridViewTextBoxColumn27.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn28).Name = "DataGridViewTextBoxColumn28";
		DataGridViewTextBoxColumn28.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn30).Name = "DataGridViewTextBoxColumn30";
		DataGridViewTextBoxColumn30.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn31).Name = "DataGridViewTextBoxColumn31";
		DataGridViewTextBoxColumn31.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Name = "DataGridViewTextBoxColumn32";
		DataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Name = "DataGridViewTextBoxColumn33";
		DataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Width = 21;
		((DataGridViewColumn)Column23).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column23).HeaderText = "Date & Time";
		((DataGridViewColumn)Column23).Name = "Column23";
		Column23.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column23).Width = 21;
		DataGridView5.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView5.BorderStyle = (BorderStyle)0;
		val21.Alignment = (DataGridViewContentAlignment)16;
		val21.BackColor = SystemColors.Control;
		val21.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val21.ForeColor = SystemColors.WindowText;
		val21.SelectionBackColor = SystemColors.Highlight;
		val21.SelectionForeColor = SystemColors.HighlightText;
		val21.WrapMode = (DataGridViewTriState)1;
		DataGridView5.ColumnHeadersDefaultCellStyle = val21;
		DataGridView5.ColumnHeadersHeight = 20;
		DataGridView5.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn23,
			(DataGridViewColumn)DataGridViewTextBoxColumn25,
			(DataGridViewColumn)DataGridViewTextBoxColumn29,
			(DataGridViewColumn)DataGridViewTextBoxColumn40,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)DataGridViewTextBoxColumn46
		});
		val22.Alignment = (DataGridViewContentAlignment)16;
		val22.BackColor = SystemColors.Window;
		val22.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val22.ForeColor = SystemColors.ControlText;
		val22.SelectionBackColor = SystemColors.Highlight;
		val22.SelectionForeColor = SystemColors.HighlightText;
		val22.WrapMode = (DataGridViewTriState)2;
		DataGridView5.DefaultCellStyle = val22;
		DataGridView5.EditMode = (DataGridViewEditMode)4;
		DataGridView5.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView11 = DataGridView5;
		location = new Point(12, 12);
		((Control)dataGridView11).Location = location;
		((Control)DataGridView5).Name = "DataGridView5";
		val23.Alignment = (DataGridViewContentAlignment)16;
		val23.BackColor = SystemColors.Control;
		val23.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val23.ForeColor = SystemColors.WindowText;
		val23.SelectionBackColor = SystemColors.Highlight;
		val23.SelectionForeColor = SystemColors.HighlightText;
		val23.WrapMode = (DataGridViewTriState)1;
		DataGridView5.RowHeadersDefaultCellStyle = val23;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.RowHeadersWidth = 38;
		val24.ForeColor = Color.FromArgb(0, 0, 192);
		val24.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val24.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView5.RowsDefaultCellStyle = val24;
		DataGridView5.RowTemplate.Height = 16;
		DataGridView5.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView5.ScrollBars = (ScrollBars)2;
		DataGridView5.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView12 = DataGridView5;
		size = new Size(447, 166);
		((Control)dataGridView12).Size = size;
		((Control)DataGridView5).TabIndex = 117;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).HeaderText = "Dasa Year";
		((DataGridViewColumn)DataGridViewTextBoxColumn23).Name = "DataGridViewTextBoxColumn23";
		DataGridViewTextBoxColumn23.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).Width = 63;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Name = "DataGridViewTextBoxColumn25";
		DataGridViewTextBoxColumn25.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).AutoSizeMode = (DataGridViewAutoSizeColumnMode)4;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Name = "DataGridViewTextBoxColumn29";
		DataGridViewTextBoxColumn29.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).AutoSizeMode = (DataGridViewAutoSizeColumnMode)4;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		DataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).AutoSizeMode = (DataGridViewAutoSizeColumnMode)4;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).AutoSizeMode = (DataGridViewAutoSizeColumnMode)4;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn46).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn46).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn46).Name = "DataGridViewTextBoxColumn46";
		DataGridViewTextBoxColumn46.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn46).Width = 71;
		((ButtonBase)Button1).BackColor = SystemColors.Info;
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = Color.Red;
		Button button3 = Button1;
		location = new Point(942, 73);
		((Control)button3).Location = location;
		((Control)Button1).Name = "Button1";
		Button button4 = Button1;
		size = new Size(94, 54);
		((Control)button4).Size = size;
		((Control)Button1).TabIndex = 20;
		((ButtonBase)Button1).Text = "Lagna Dasa";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		DataGridView11.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView11.BorderStyle = (BorderStyle)0;
		val25.Alignment = (DataGridViewContentAlignment)16;
		val25.BackColor = SystemColors.Control;
		val25.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val25.ForeColor = SystemColors.WindowText;
		val25.SelectionBackColor = SystemColors.Highlight;
		val25.SelectionForeColor = SystemColors.HighlightText;
		val25.WrapMode = (DataGridViewTriState)1;
		DataGridView11.ColumnHeadersDefaultCellStyle = val25;
		DataGridView11.ColumnHeadersHeight = 20;
		DataGridView11.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)DataGridViewTextBoxColumn35,
			(DataGridViewColumn)DataGridViewTextBoxColumn36,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)DataGridViewTextBoxColumn44,
			(DataGridViewColumn)DataGridViewTextBoxColumn45
		});
		val26.Alignment = (DataGridViewContentAlignment)16;
		val26.BackColor = SystemColors.Window;
		val26.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val26.ForeColor = SystemColors.ControlText;
		val26.SelectionBackColor = SystemColors.Highlight;
		val26.SelectionForeColor = SystemColors.HighlightText;
		val26.WrapMode = (DataGridViewTriState)2;
		DataGridView11.DefaultCellStyle = val26;
		DataGridView11.EditMode = (DataGridViewEditMode)4;
		DataGridView11.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView13 = DataGridView11;
		location = new Point(465, 12);
		((Control)dataGridView13).Location = location;
		((Control)DataGridView11).Name = "DataGridView11";
		val27.Alignment = (DataGridViewContentAlignment)16;
		val27.BackColor = SystemColors.Control;
		val27.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val27.ForeColor = SystemColors.WindowText;
		val27.SelectionBackColor = SystemColors.Highlight;
		val27.SelectionForeColor = SystemColors.HighlightText;
		val27.WrapMode = (DataGridViewTriState)1;
		DataGridView11.RowHeadersDefaultCellStyle = val27;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.RowHeadersWidth = 38;
		val28.ForeColor = Color.FromArgb(0, 0, 192);
		val28.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val28.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView11.RowsDefaultCellStyle = val28;
		DataGridView11.RowTemplate.Height = 16;
		DataGridView11.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView11.ScrollBars = (ScrollBars)2;
		DataGridView11.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView14 = DataGridView11;
		size = new Size(459, 247);
		((Control)dataGridView14).Size = size;
		((Control)DataGridView11).TabIndex = 121;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)Column1).HeaderText = "Cusp";
		((DataGridViewColumn)Column1).Name = "Column1";
		Column1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column1).Width = 37;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		DataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Width = 60;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).Name = "DataGridViewTextBoxColumn35";
		DataGridViewTextBoxColumn35.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn36).Name = "DataGridViewTextBoxColumn36";
		DataGridViewTextBoxColumn36.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).Name = "DataGridViewTextBoxColumn44";
		DataGridViewTextBoxColumn44.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).HeaderText = "Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).Name = "DataGridViewTextBoxColumn45";
		DataGridViewTextBoxColumn45.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).Width = 36;
		DataGridView6.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView6.BorderStyle = (BorderStyle)0;
		val29.Alignment = (DataGridViewContentAlignment)16;
		val29.BackColor = SystemColors.Control;
		val29.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val29.ForeColor = SystemColors.WindowText;
		val29.SelectionBackColor = SystemColors.Highlight;
		val29.SelectionForeColor = SystemColors.HighlightText;
		val29.WrapMode = (DataGridViewTriState)1;
		DataGridView6.ColumnHeadersDefaultCellStyle = val29;
		DataGridView6.ColumnHeadersHeight = 20;
		DataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[8]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn37,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn39,
			(DataGridViewColumn)DataGridViewTextBoxColumn48,
			(DataGridViewColumn)DataGridViewTextBoxColumn49,
			(DataGridViewColumn)DataGridViewTextBoxColumn50,
			(DataGridViewColumn)DataGridViewTextBoxColumn51,
			(DataGridViewColumn)DataGridViewTextBoxColumn52
		});
		val30.Alignment = (DataGridViewContentAlignment)16;
		val30.BackColor = SystemColors.Window;
		val30.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val30.ForeColor = SystemColors.ControlText;
		val30.SelectionBackColor = SystemColors.Highlight;
		val30.SelectionForeColor = SystemColors.HighlightText;
		val30.WrapMode = (DataGridViewTriState)2;
		DataGridView6.DefaultCellStyle = val30;
		DataGridView6.EditMode = (DataGridViewEditMode)4;
		DataGridView6.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView15 = DataGridView6;
		location = new Point(12, 541);
		((Control)dataGridView15).Location = location;
		((Control)DataGridView6).Name = "DataGridView6";
		val31.Alignment = (DataGridViewContentAlignment)16;
		val31.BackColor = SystemColors.Control;
		val31.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val31.ForeColor = SystemColors.WindowText;
		val31.SelectionBackColor = SystemColors.Highlight;
		val31.SelectionForeColor = SystemColors.HighlightText;
		val31.WrapMode = (DataGridViewTriState)1;
		DataGridView6.RowHeadersDefaultCellStyle = val31;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.RowHeadersWidth = 38;
		val32.ForeColor = Color.FromArgb(0, 0, 192);
		val32.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val32.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView6.RowsDefaultCellStyle = val32;
		DataGridView6.RowTemplate.Height = 16;
		DataGridView6.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView6.ScrollBars = (ScrollBars)2;
		DataGridView6.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView16 = DataGridView6;
		size = new Size(447, 146);
		((Control)dataGridView16).Size = size;
		((Control)DataGridView6).TabIndex = 122;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).HeaderText = "Dasa";
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Name = "DataGridViewTextBoxColumn37";
		DataGridViewTextBoxColumn37.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Name = "DataGridViewTextBoxColumn38";
		DataGridViewTextBoxColumn38.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn39).Name = "DataGridViewTextBoxColumn39";
		DataGridViewTextBoxColumn39.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Name = "DataGridViewTextBoxColumn48";
		DataGridViewTextBoxColumn48.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Name = "DataGridViewTextBoxColumn49";
		DataGridViewTextBoxColumn49.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).HeaderText = "SSSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Name = "DataGridViewTextBoxColumn50";
		DataGridViewTextBoxColumn50.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Name = "DataGridViewTextBoxColumn51";
		DataGridViewTextBoxColumn51.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Name = "DataGridViewTextBoxColumn52";
		DataGridViewTextBoxColumn52.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Width = 21;
		DataGridView7.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView7.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView7.BorderStyle = (BorderStyle)0;
		val33.Alignment = (DataGridViewContentAlignment)16;
		val33.BackColor = SystemColors.Control;
		val33.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val33.ForeColor = SystemColors.WindowText;
		val33.SelectionBackColor = SystemColors.Highlight;
		val33.SelectionForeColor = SystemColors.HighlightText;
		val33.WrapMode = (DataGridViewTriState)1;
		DataGridView7.ColumnHeadersDefaultCellStyle = val33;
		DataGridView7.ColumnHeadersHeight = 20;
		DataGridView7.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn53,
			(DataGridViewColumn)DataGridViewTextBoxColumn54,
			(DataGridViewColumn)DataGridViewTextBoxColumn55,
			(DataGridViewColumn)DataGridViewTextBoxColumn56,
			(DataGridViewColumn)DataGridViewTextBoxColumn57,
			(DataGridViewColumn)DataGridViewTextBoxColumn58
		});
		val34.Alignment = (DataGridViewContentAlignment)16;
		val34.BackColor = SystemColors.Window;
		val34.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val34.ForeColor = SystemColors.ControlText;
		val34.SelectionBackColor = SystemColors.Highlight;
		val34.SelectionForeColor = SystemColors.HighlightText;
		val34.WrapMode = (DataGridViewTriState)2;
		DataGridView7.DefaultCellStyle = val34;
		DataGridView7.EditMode = (DataGridViewEditMode)4;
		DataGridView7.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView17 = DataGridView7;
		location = new Point(930, 133);
		((Control)dataGridView17).Location = location;
		((Control)DataGridView7).Name = "DataGridView7";
		val35.Alignment = (DataGridViewContentAlignment)16;
		val35.BackColor = SystemColors.Control;
		val35.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val35.ForeColor = SystemColors.WindowText;
		val35.SelectionBackColor = SystemColors.Highlight;
		val35.SelectionForeColor = SystemColors.HighlightText;
		val35.WrapMode = (DataGridViewTriState)1;
		DataGridView7.RowHeadersDefaultCellStyle = val35;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.RowHeadersWidth = 38;
		val36.ForeColor = Color.FromArgb(0, 0, 192);
		val36.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val36.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView7.RowsDefaultCellStyle = val36;
		DataGridView7.RowTemplate.Height = 16;
		DataGridView7.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView7.ScrollBars = (ScrollBars)2;
		DataGridView7.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView18 = DataGridView7;
		size = new Size(288, 126);
		((Control)dataGridView18).Size = size;
		((Control)DataGridView7).TabIndex = 123;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).AutoSizeMode = (DataGridViewAutoSizeColumnMode)10;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).HeaderText = "Plants";
		((DataGridViewColumn)DataGridViewTextBoxColumn53).Name = "DataGridViewTextBoxColumn53";
		DataGridViewTextBoxColumn53.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).Width = 42;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn54).Name = "DataGridViewTextBoxColumn54";
		DataGridViewTextBoxColumn54.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).Width = 60;
		((DataGridViewColumn)DataGridViewTextBoxColumn55).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn55).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn55).Name = "DataGridViewTextBoxColumn55";
		DataGridViewTextBoxColumn55.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn55).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn56).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn56).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn56).Name = "DataGridViewTextBoxColumn56";
		DataGridViewTextBoxColumn56.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn56).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn57).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn57).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn57).Name = "DataGridViewTextBoxColumn57";
		DataGridViewTextBoxColumn57.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn57).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn58).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn58).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn58).Name = "DataGridViewTextBoxColumn58";
		DataGridViewTextBoxColumn58.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn58).Width = 40;
		((ButtonBase)Button3).BackColor = Color.Green;
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		((Control)Button3).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button3).ForeColor = SystemColors.ControlLightLight;
		Button button5 = Button3;
		location = new Point(1041, 105);
		((Control)button5).Location = location;
		((Control)Button3).Name = "Button3";
		Button button6 = Button3;
		size = new Size(93, 22);
		((Control)button6).Size = size;
		((Control)Button3).TabIndex = 22;
		((ButtonBase)Button3).Text = "Planets";
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.FromArgb(255, 192, 192);
		size = new Size(1225, 689);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Button3);
		((Control)this).Controls.Add((Control)(object)DataGridView7);
		((Control)this).Controls.Add((Control)(object)DataGridView6);
		((Control)this).Controls.Add((Control)(object)DataGridView11);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)DataGridView4);
		((Control)this).Controls.Add((Control)(object)DataGridView9);
		((Control)this).Controls.Add((Control)(object)DataGridView5);
		((Control)this).Controls.Add((Control)(object)Lang);
		((Control)this).Controls.Add((Control)(object)DataGridView3);
		((Control)this).Controls.Add((Control)(object)DataGridView2);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)cmbTzMM);
		((Control)this).Controls.Add((Control)(object)cmbTzHH);
		((Control)this).Controls.Add((Control)(object)cmbTzPM);
		((Control)this).Controls.Add((Control)(object)cmbTcPM);
		((Control)this).Controls.Add((Control)(object)cmbTcMM);
		((Control)this).Controls.Add((Control)(object)cmbTcHH);
		((Control)this).Controls.Add((Control)(object)cmbLonSec);
		((Control)this).Controls.Add((Control)(object)cmbLatSec);
		((Control)this).Controls.Add((Control)(object)cmbLonEW);
		((Control)this).Controls.Add((Control)(object)cmbLonMin);
		((Control)this).Controls.Add((Control)(object)cmbLonDeg);
		((Control)this).Controls.Add((Control)(object)cmbday);
		((Control)this).Controls.Add((Control)(object)cmbLatMin);
		((Control)this).Controls.Add((Control)(object)cmbLatDeg);
		((Control)this).Controls.Add((Control)(object)cmbLatNS);
		((Control)this).Controls.Add((Control)(object)cmbSS);
		((Control)this).Controls.Add((Control)(object)cmbMM);
		((Control)this).Controls.Add((Control)(object)cmbHH);
		((Control)this).Controls.Add((Control)(object)cmbMonth);
		((Control)this).Controls.Add((Control)(object)CmbYear);
		((Control)this).Name = "Lagna_Dasa";
		((Form)this).Text = "Lagna Dasa www.baskaraastrology.co.in";
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)DataGridView3).EndInit();
		((ISupportInitialize)DataGridView4).EndInit();
		((ISupportInitialize)DataGridView9).EndInit();
		((ISupportInitialize)DataGridView5).EndInit();
		((ISupportInitialize)DataGridView11).EndInit();
		((ISupportInitialize)DataGridView6).EndInit();
		((ISupportInitialize)DataGridView7).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void Lagna_Dasa_Load(object sender, EventArgs e)
	{
		cmbday.Text = MyProject.Forms.frmClientInput.TxtBirthDay.Text;
		cmbMonth.Text = MyProject.Forms.frmClientInput.TxtBirthMonth.Text;
		CmbYear.Text = MyProject.Forms.frmClientInput.TxtBirthYear.Text;
		cmbHH.Text = MyProject.Forms.frmClientInput.TxtBirthHour.Text;
		cmbMM.Text = MyProject.Forms.frmClientInput.TxtBirthMinute.Text;
		cmbSS.Text = MyProject.Forms.frmClientInput.TxtBirthSecond.Text;
		cmbLonDeg.Text = MyProject.Forms.frmClientInput.TxtLonDeg.Text;
		cmbLonMin.Text = MyProject.Forms.frmClientInput.TxtLonMin.Text;
		cmbLonSec.Text = MyProject.Forms.frmClientInput.TxtLonSec.Text;
		cmbLonEW.Text = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		cmbLatDeg.Text = MyProject.Forms.frmClientInput.TxtLatDeg.Text;
		cmbLatMin.Text = MyProject.Forms.frmClientInput.TxtLatMin.Text;
		cmbLatSec.Text = MyProject.Forms.frmClientInput.TxtLatSec.Text;
		cmbLatNS.Text = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		Lang.Text = MyProject.Forms.frmClientInput.CmbLang.Text;
	}

	private void panchangam_calc()
	{
		modGlobal.assignGlobal();
		int num = Conversions.ToInteger(cmbday.Text);
		int iMonth = Conversions.ToInteger(cmbMonth.Text);
		int iYear = Conversions.ToInteger(CmbYear.Text);
		int num2 = 5;
		int num3 = 30;
		int num4 = 0;
		double num5 = (double)num2 + (double)num3 / 60.0 + (double)num4 / 3600.0;
		double num6 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0;
		if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
		{
			num6 *= -1.0;
		}
		double num7 = Module1.swe_julday(iYear, iMonth, num, num5, 1);
		double num8 = Conversions.ToDouble(cmbTzHH.Text) + Conversions.ToDouble(cmbTzMM.Text) / 60.0;
		if (Operators.CompareString(cmbTzPM.Text, "-", false) == 0)
		{
			num8 *= -1.0;
		}
		double num9 = num7;
		string[] array = new string[9] { "Sun", "Mar", "Mer", "Jup", "Ven", "Sat", "Rah", "Ket", "Moo" };
		int[] array2 = new int[9] { 0, 4, 2, 5, 3, 6, 10, 10, 1 };
		double[] array3 = new double[6];
		string serr = "";
		double num10 = 0.0;
		int num11 = 0;
		string[] array4 = new string[41];
		string[,,] array5 = new string[10, 3, 31];
		string[,,,] array6 = new string[10, 3, 31, 7];
		string[] array7 = new string[41];
		string[] array8 = new string[41];
		int num12 = 0;
		checked
		{
			int num17 = default(int);
			int num28;
			int num24;
			do
			{
				int num13 = 0;
				int num27;
				do
				{
					double num14 = ModFunc.KB_Ayanamsa(num9 - 1.0);
					int num15 = Module1.swe_day_of_week(num9 - 1.0);
					double num16 = Module1.swe_sidtime(num9 - 1.0);
					array5[num12, num13, num17] = ModFunc.kp_RevJday(num9 - 1.0) + " " + modGlobal.weekDayName[num15] + " Aya " + ModHpFunc.hp_FormalDegSh(num14) + "\t\t\t";
					num17++;
					array5[num12, num13, num17] = Strings.StrDup(50, "-");
					num17++;
					array5[num12, num13, num17] = "Pla\tDeg\t\tSGL\tSTL\tSBL\tTime\t";
					num17++;
					array5[num12, num13, num17] = Strings.StrDup(50, "-");
					num7 = Module1.swe_julday(iYear, iMonth, num + num12 + num13, num5, 1);
					num9 = num7;
					long num18 = Module1.swe_calc_ut(num9 - 1.0, 1, 256, ref array3[0], ref serr);
					double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array3[0] - num14) + num10);
					string text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
					int num19 = num11;
					string text2 = "";
					num11 = 0;
					int num20 = 0;
					int num26;
					do
					{
						text = "";
						int num21 = 0;
						int num25;
						do
						{
							int num22 = 0;
							int num23;
							do
							{
								num5 = (double)num21 + (double)num22 / 60.0 + (double)num4 / 3600.0;
								num7 = Module1.swe_julday(iYear, iMonth, num + num12 + num13, num5, 1);
								num9 = num7;
								num18 = Module1.swe_calc_ut(num9 - 1.0, array2[num20], 256, ref array3[0], ref serr);
								posVal = array3[0];
								if (num20 == 7)
								{
									posVal += 180.0;
								}
								posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num14));
								if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
								{
									if (num5 == 0.0)
									{
										if (Operators.CompareString(text2, Strings.UCase(array[num20]), false) == 0)
										{
											array5[num12, num13, num17] = " \t" + ModHpFunc.hp_FormalDegSh(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t\t";
											num17++;
										}
										else
										{
											array5[num12, num13, num17] = Strings.UCase(array[num20]) + "\t" + ModHpFunc.hp_FormalDegSh(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t\t";
											num17++;
										}
									}
									else if (Operators.CompareString(text2, Strings.UCase(array[num20]), false) == 0)
									{
										array5[num12, num13, num17] = "\t" + ModHpFunc.hp_FormalDegSh(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModHpFunc.hp_FormalDegSh(num5 + num8);
										num17++;
									}
									else
									{
										array5[num12, num13, num17] = Strings.UCase(array[num20]) + "\t" + ModHpFunc.hp_FormalDegSh(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModHpFunc.hp_FormalDegSh(num5 + num8);
										num17++;
									}
								}
								text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
								text2 = Strings.UCase(array[num20]);
								num22++;
								num23 = num22;
								num24 = 60;
							}
							while (num23 <= num24);
							num21++;
							num25 = num21;
							num24 = 24;
						}
						while (num25 <= num24);
						num20++;
						num26 = num20;
						num24 = 8;
					}
					while (num26 <= num24);
					num17 = 0;
					num13++;
					num27 = num13;
					num24 = 2;
				}
				while (num27 <= num24);
				num12 += 3;
				num28 = num12;
				num24 = 1;
			}
			while (num28 <= num24);
			int num29 = 0;
			int num32;
			do
			{
				int num30 = 0;
				int num31;
				do
				{
					if (num29 + 1 <= 8)
					{
						if (num29 == 0)
						{
							DataGridView1.Rows.Add(new object[3]
							{
								array5[num29, 0, num30],
								array5[num29, 1, num30],
								array5[num29, 2, num30]
							});
						}
						else
						{
							DataGridView1.Rows.Add(new object[3]
							{
								Strings.Split(array5[num29, 0, num30], "\t", -1, (CompareMethod)0),
								array5[num29, 1, num30],
								array5[num29, 2, num30]
							});
						}
					}
					num30++;
					num31 = num30;
					num24 = 27;
				}
				while (num31 <= num24);
				num29 += 3;
				num32 = num29;
				num24 = 1;
			}
			while (num32 <= num24);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
	}

	private void panchangam_SM_TAMIL()
	{
		modGlobal.planets[0] = "Sun";
		modGlobal.planets[1] = "Moo";
		modGlobal.planets[2] = "Mar";
		modGlobal.planets[3] = "Mer";
		modGlobal.planets[4] = "Jup";
		modGlobal.planets[5] = "Ven";
		modGlobal.planets[6] = "San";
		modGlobal.planets[7] = "Rah";
		modGlobal.planets[8] = "Ket";
		modGlobal.assignGlobal_SMtamil();
		int num = Conversions.ToInteger(cmbday.Text);
		int num2 = Conversions.ToInteger(cmbMonth.Text);
		int num3 = Conversions.ToInteger(CmbYear.Text);
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
		int num4 = 5;
		int num5 = 30;
		int num6 = 0;
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num7 = Conversions.ToDouble(cmbTzHH.Text);
		double num8 = Conversions.ToDouble(cmbTcMM.Text);
		string text = cmbTcPM.Text;
		double num9 = num7 + num8 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num9 *= -1.0;
		}
		double num10 = Module1.swe_julday(num3, num2, num, ihour, 1);
		num10 -= num9 / 24.0;
		int num11 = Module1.swe_day_of_week(num10);
		checked
		{
			DateTime dateTime2 = default(DateTime);
			int num12 = (int)DateAndTime.DateDiff((DateInterval)4, dateTime, dateTime2, (FirstDayOfWeek)1, (FirstWeekOfYear)1);
			double num13 = ModFunc.KB_Ayanamsa(num10);
			double[] array = new double[6];
			string serr = "";
			double num14 = 0.0;
			ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
			num10 = Module1.swe_julday(num3, num2, num, ihour, 1);
			num10 -= num9 / 24.0;
			long num15 = Module1.swe_calc_ut(num10, 1, 256, ref array[0], ref serr);
			double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array[0] - num13) + num14);
			isRe[0] = array[3];
			string text2 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
			string text3 = "";
			text2 = "";
			int[] array2 = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
			ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
			num10 = Module1.swe_julday(num3, num2, num, ihour, 1);
			num10 -= num9 / 24.0;
			num15 = Module1.swe_calc_ut(num10 - 1.0, 1, 256, ref array[0], ref serr);
			posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array[0] - num13) + num14);
			int num16 = 0;
			int num17 = 0;
			string text4 = "";
			string text5 = Strings.Space(4);
			string[,,] array3 = new string[10, 4, 28];
			num16 = 0;
			int num27;
			int num23;
			do
			{
				int num18 = 0;
				int num26;
				do
				{
					num13 = ModFunc.KB_Ayanamsa(num10);
					array3[num16, num18, num17] = ModFunc.kp_RevJday(num10) + "\t" + modGlobal.weekDayName[num11] + "\tAya:" + ModHpFunc.hp_FormalDegSh_SM(num13) + "\tST " + ModHpFunc.hp_FormalDegSh_SM(Module1.swe_sidtime(num10 + (double)num16)) + "\t";
					num17++;
					array3[num16, num18, num17] = "Pln\tDeg\t\tSGL\tSTL\tSBL\tSSL\tTime\t";
					num17++;
					array3[num16, num18, num17] = "" + Strings.Space(41);
					num17++;
					int num19 = 0;
					int num25;
					do
					{
						int num20 = 0;
						int num24;
						do
						{
							int num21 = 0;
							int num22;
							do
							{
								ihour = (double)(num4 + num20) + (double)(num5 + num21) / 60.0 + (double)num6 / 3600.0;
								num10 = Module1.swe_julday(num3, num2, num + num16 + num18, ihour, 1);
								num10 -= num9 / 24.0;
								num15 = Module1.swe_calc_ut(num10 - 1.0, array2[num19], 256, ref array[0], ref serr);
								posVal = array[0];
								isRe[0] = array[3];
								if (num19 == 8)
								{
									posVal += 180.0;
								}
								posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num13));
								if (Operators.CompareString(text2, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
								{
									if (ihour == num9)
									{
										if (Operators.CompareString(text4, Strings.UCase(ModFunc.kp_PlanetName(num19, isRe[0])), false) == 0)
										{
											array3[num16, num18, num17] = "\t" + ModHpFunc.hp_FormalDegSh_SM(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0);
											num17++;
										}
										else
										{
											array3[num16, num18, num17] = ModFunc.kp_PlanetName(num19, isRe[0]) + "\t" + ModHpFunc.hp_FormalDegSh_SM(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0) + "\t\t";
											num17++;
										}
									}
									else if (Operators.CompareString(text4, Strings.UCase(ModFunc.kp_PlanetName(num19, isRe[0])), false) == 0)
									{
										array3[num16, num18, num17] = "\t" + ModHpFunc.hp_FormalDegSh_SM(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0) + "\t" + ModHpFunc.hp_FormalDegSh_SM(ihour);
										num17++;
									}
									else
									{
										array3[num16, num18, num17] = ModFunc.kp_PlanetName(num19, isRe[0]) + "\t" + ModHpFunc.hp_FormalDegSh_SM(posVal) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0) + "\t" + ModHpFunc.hp_FormalDegSh_SM(ihour);
										num17++;
									}
								}
								text2 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
								text4 = Strings.UCase(ModFunc.kp_PlanetName(num19, isRe[0]));
								num21++;
								num22 = num21;
								num23 = 60;
							}
							while (num22 <= num23);
							num20++;
							num24 = num20;
							num23 = 24;
						}
						while (num24 <= num23);
						text2 = "";
						num19++;
						num25 = num19;
						num23 = 8;
					}
					while (num25 <= num23);
					num17 = 0;
					num11 = Module1.swe_day_of_week(num10);
					num18++;
					num26 = num18;
					num23 = 2;
				}
				while (num26 <= num23);
				num16 += 3;
				num27 = num16;
				num23 = 9;
			}
			while (num27 <= num23);
			int num28 = num12;
			int num29 = 0;
			while (true)
			{
				int num30 = num29;
				num23 = num28;
				if (num30 > num23)
				{
					break;
				}
				int num31 = 0;
				int num32;
				do
				{
					if (num29 + 1 > num12 || num29 == 0)
					{
					}
					num31++;
					num32 = num31;
					num23 = 27;
				}
				while (num32 <= num23);
				num29 += 3;
			}
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		((Control)this).Cursor = Cursors.WaitCursor;
		if (asel < 6)
		{
			panchangam_single_01();
		}
		if ((asel >= 6) & (asel < 9))
		{
			panchangam_single_02();
		}
		if ((asel >= 7) & (asel < 9))
		{
			panchangam_single_03();
		}
		if ((asel >= 8) & (asel < 9))
		{
			panchangam_single_04();
		}
		((Control)this).Cursor = Cursors.Default;
	}

	private void panchangam_single_01()
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected O, but got Unknown
		DataGridView1.Rows.Clear();
		DataGridView2.Rows.Clear();
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num = Conversions.ToInteger(cmbday.Text);
		int num2 = Conversions.ToInteger(cmbMonth.Text);
		int num3 = Conversions.ToInteger(CmbYear.Text);
		int num4 = 5;
		int num5 = 30;
		int num6 = 0;
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num7 = Module1.swe_julday(num3, num2, num, ihour, 1);
		double[] array2 = new double[6];
		string serr = "";
		double num8 = 0.0;
		int num9 = 0;
		string[] array3 = new string[41];
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		int num10 = 0;
		checked
		{
			int num35;
			int num20;
			do
			{
				DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
				ihour = 0.0 + (double)num6 / 3600.0;
				num7 = Module1.swe_julday(num3, num2, num + num10, ihour, 1);
				double num11 = ModFunc.KB_Ayanamsa(num7);
				int num12 = Module1.swe_day_of_week(num7);
				double num13 = Module1.swe_sidtime(num7);
				num13 += 5.5;
				long num14 = Module1.swe_calc_ut(num7, 1, 320, ref array2[0], ref serr);
				double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array2[0] - num11) + num8);
				string text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
				int num15 = num9;
				string text2 = "";
				num9 = 0;
				int num16 = 0;
				int num22;
				do
				{
					text = "";
					int num17 = 0;
					int num21;
					do
					{
						int num18 = 0;
						int num19;
						do
						{
							ihour = (double)num17 + (double)num18 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 0, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num16], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num16 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
									{
										DataGridView1.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView1.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num16, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
								{
									DataGridView1.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView1.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num16, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0]));
							num18++;
							num19 = num18;
							num20 = 60;
						}
						while (num19 <= num20);
						num17++;
						num21 = num17;
						num20 = 24;
					}
					while (num21 <= num20);
					num16++;
					num22 = num16;
					num20 = 8;
				}
				while (num22 <= num20);
				int num23 = 0;
				int num28;
				do
				{
					text = "";
					int num24 = 0;
					int num27;
					do
					{
						int num25 = 0;
						int num26;
						do
						{
							ihour = (double)num24 + (double)num25 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 1, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num23], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num23 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0])), false) == 0)
									{
										DataGridView2.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView2.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num23, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0])), false) == 0)
								{
									DataGridView2.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView2.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num23, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0]));
							num25++;
							num26 = num25;
							num20 = 60;
						}
						while (num26 <= num20);
						num24++;
						num27 = num24;
						num20 = 24;
					}
					while (num27 <= num20);
					num23++;
					num28 = num23;
					num20 = 8;
				}
				while (num28 <= num20);
				int num29 = 0;
				int num34;
				do
				{
					text = "";
					int num30 = 0;
					int num33;
					do
					{
						int num31 = 0;
						int num32;
						do
						{
							ihour = (double)num30 + (double)num31 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 2, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num29], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num29 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num29, isRe[0])), false) == 0)
									{
										DataGridView3.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView3.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num29, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num29, isRe[0])), false) == 0)
								{
									DataGridView3.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView3.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num29, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num29, isRe[0]));
							num31++;
							num32 = num31;
							num20 = 60;
						}
						while (num32 <= num20);
						num30++;
						num33 = num30;
						num20 = 24;
					}
					while (num33 <= num20);
					num29++;
					num34 = num29;
					num20 = 8;
				}
				while (num34 <= num20);
				num9 = 0;
				num10++;
				num35 = num10;
				num20 = 0;
			}
			while (num35 <= num20);
		}
	}

	private void panchangam_single_02()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		DataGridView1.Rows.Clear();
		DataGridView2.Rows.Clear();
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num = Conversions.ToInteger(cmbday.Text);
		int num2 = Conversions.ToInteger(cmbMonth.Text);
		int num3 = Conversions.ToInteger(CmbYear.Text);
		int num4 = 5;
		int num5 = 30;
		int num6 = 0;
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num7 = Module1.swe_julday(num3, num2, num, ihour, 1);
		double[] array2 = new double[6];
		string serr = "";
		double num8 = 0.0;
		int num9 = 0;
		string[] array3 = new string[41];
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		int num10 = 0;
		checked
		{
			int num35;
			int num20;
			do
			{
				DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
				ihour = 0.0 + (double)num6 / 3600.0;
				num7 = Module1.swe_julday(num3, num2, num + num10, ihour, 1);
				double num11 = ModFunc.KB_Ayanamsa(num7);
				int num12 = Module1.swe_day_of_week(num7);
				double num13 = Module1.swe_sidtime(num7);
				num13 += 5.5;
				long num14 = Module1.swe_calc_ut(num7, 1, 320, ref array2[0], ref serr);
				double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array2[0] - num11) + num8);
				string text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
				int num15 = num9;
				string text2 = "";
				num9 = 0;
				int num16 = 0;
				int num22;
				do
				{
					text = "";
					int num17 = 0;
					int num21;
					do
					{
						int num18 = 0;
						int num19;
						do
						{
							ihour = (double)num17 + (double)num18 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 0, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num16], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num16 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
									{
										DataGridView1.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView1.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num16, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
								{
									DataGridView1.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView1.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num16, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0]));
							num18++;
							num19 = num18;
							num20 = 60;
						}
						while (num19 <= num20);
						num17++;
						num21 = num17;
						num20 = 24;
					}
					while (num21 <= num20);
					num16++;
					num22 = num16;
					num20 = 8;
				}
				while (num22 <= num20);
				int num23 = 0;
				int num28;
				do
				{
					text = "";
					int num24 = 0;
					int num27;
					do
					{
						int num25 = 0;
						int num26;
						do
						{
							ihour = (double)num24 + (double)num25 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 1, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num23], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num23 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0])), false) == 0)
									{
										DataGridView2.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView2.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num23, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0])), false) == 0)
								{
									DataGridView2.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView2.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num23, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0]));
							num25++;
							num26 = num25;
							num20 = 60;
						}
						while (num26 <= num20);
						num24++;
						num27 = num24;
						num20 = 24;
					}
					while (num27 <= num20);
					num23++;
					num28 = num23;
					num20 = 8;
				}
				while (num28 <= num20);
				int num29 = 0;
				int num34;
				do
				{
					text = "";
					int num30 = 0;
					int num33;
					do
					{
						int num31 = 0;
						int num32;
						do
						{
							ihour = (double)num30 + (double)num31 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 2, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num29], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num29 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num29, isRe[0])), false) == 0)
									{
										DataGridView3.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView3.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num29, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num29, isRe[0])), false) == 0)
								{
									DataGridView3.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView3.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num29, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num29, isRe[0]));
							num31++;
							num32 = num31;
							num20 = 60;
						}
						while (num32 <= num20);
						num30++;
						num33 = num30;
						num20 = 24;
					}
					while (num33 <= num20);
					num29++;
					num34 = num29;
					num20 = 8;
				}
				while (num34 <= num20);
				num9 = 0;
				num10++;
				num35 = num10;
				num20 = 0;
			}
			while (num35 <= num20);
		}
	}

	private void panchangam_single_03()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		DataGridView1.Rows.Clear();
		DataGridView2.Rows.Clear();
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num = Conversions.ToInteger(cmbday.Text);
		int num2 = Conversions.ToInteger(cmbMonth.Text);
		int num3 = Conversions.ToInteger(CmbYear.Text);
		int num4 = 5;
		int num5 = 30;
		int num6 = 0;
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num7 = Module1.swe_julday(num3, num2, num, ihour, 1);
		double[] array2 = new double[6];
		string serr = "";
		double num8 = 0.0;
		int num9 = 0;
		string[] array3 = new string[41];
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		int num10 = 0;
		checked
		{
			int num29;
			int num20;
			do
			{
				DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
				ihour = 0.0 + (double)num6 / 3600.0;
				num7 = Module1.swe_julday(num3, num2, num + num10, ihour, 1);
				double num11 = ModFunc.KB_Ayanamsa(num7);
				int num12 = Module1.swe_day_of_week(num7);
				double num13 = Module1.swe_sidtime(num7);
				num13 += 5.5;
				long num14 = Module1.swe_calc_ut(num7, 1, 320, ref array2[0], ref serr);
				double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array2[0] - num11) + num8);
				string text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
				int num15 = num9;
				string text2 = "";
				num9 = 0;
				int num16 = 0;
				int num22;
				do
				{
					text = "";
					int num17 = 0;
					int num21;
					do
					{
						int num18 = 0;
						int num19;
						do
						{
							ihour = (double)num17 + (double)num18 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 0, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num16], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num16 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
									{
										DataGridView1.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView1.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num16, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
								{
									DataGridView1.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView1.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num16, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0]));
							num18++;
							num19 = num18;
							num20 = 60;
						}
						while (num19 <= num20);
						num17++;
						num21 = num17;
						num20 = 24;
					}
					while (num21 <= num20);
					num16++;
					num22 = num16;
					num20 = 8;
				}
				while (num22 <= num20);
				int num23 = 0;
				int num28;
				do
				{
					text = "";
					int num24 = 0;
					int num27;
					do
					{
						int num25 = 0;
						int num26;
						do
						{
							ihour = (double)num24 + (double)num25 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 1, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num23], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num23 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0])), false) == 0)
									{
										DataGridView2.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView2.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num23, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0])), false) == 0)
								{
									DataGridView2.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView2.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num23, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num23, isRe[0]));
							num25++;
							num26 = num25;
							num20 = 60;
						}
						while (num26 <= num20);
						num24++;
						num27 = num24;
						num20 = 24;
					}
					while (num27 <= num20);
					num23++;
					num28 = num23;
					num20 = 8;
				}
				while (num28 <= num20);
				num9 = 0;
				num10++;
				num29 = num10;
				num20 = 0;
			}
			while (num29 <= num20);
		}
	}

	private void panchangam_single_04()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		DataGridView1.Rows.Clear();
		DataGridView2.Rows.Clear();
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView1.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView2.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView3.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num = Conversions.ToInteger(cmbday.Text);
		int num2 = Conversions.ToInteger(cmbMonth.Text);
		int num3 = Conversions.ToInteger(CmbYear.Text);
		int num4 = 5;
		int num5 = 30;
		int num6 = 0;
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num7 = Module1.swe_julday(num3, num2, num, ihour, 1);
		double[] array2 = new double[6];
		string serr = "";
		double num8 = 0.0;
		int num9 = 0;
		string[] array3 = new string[41];
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		int num10 = 0;
		checked
		{
			int num23;
			int num20;
			do
			{
				DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
				ihour = 0.0 + (double)num6 / 3600.0;
				num7 = Module1.swe_julday(num3, num2, num + num10, ihour, 1);
				double num11 = ModFunc.KB_Ayanamsa(num7);
				int num12 = Module1.swe_day_of_week(num7);
				double num13 = Module1.swe_sidtime(num7);
				num13 += 5.5;
				long num14 = Module1.swe_calc_ut(num7, 1, 320, ref array2[0], ref serr);
				double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array2[0] - num11) + num8);
				string text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
				int num15 = num9;
				string text2 = "";
				num9 = 0;
				int num16 = 0;
				int num22;
				do
				{
					text = "";
					int num17 = 0;
					int num21;
					do
					{
						int num18 = 0;
						int num19;
						do
						{
							ihour = (double)num17 + (double)num18 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + 0, ihour, 1);
							num14 = Module1.swe_calc_ut(num7, array[num16], 256, ref array2[0], ref serr);
							posVal = array2[0];
							isRe[0] = array2[3];
							if (num16 == 8)
							{
								posVal += 180.0;
							}
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num11));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
									{
										DataGridView1.Rows.Add(new object[5]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
									else
									{
										DataGridView1.Rows.Add(new object[5]
										{
											ModFunc.kp_PlanetName(num16, isRe[0]),
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0])), false) == 0)
								{
									DataGridView1.Rows.Add(new object[6]
									{
										"",
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView1.Rows.Add(new object[6]
									{
										ModFunc.kp_PlanetName(num16, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName(num16, isRe[0]));
							num18++;
							num19 = num18;
							num20 = 60;
						}
						while (num19 <= num20);
						num17++;
						num21 = num17;
						num20 = 24;
					}
					while (num21 <= num20);
					num16++;
					num22 = num16;
					num20 = 8;
				}
				while (num22 <= num20);
				num9 = 0;
				num10++;
				num23 = num10;
				num20 = 0;
			}
			while (num23 <= num20);
		}
	}

	private void panchangam_single()
	{
		double[] array = new double[16];
		int num = 0;
		string text = "";
		int[] array2 = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num2 = Conversions.ToInteger(cmbday.Text);
		int iMonth = Conversions.ToInteger(cmbMonth.Text);
		int iYear = Conversions.ToInteger(CmbYear.Text);
		int num3 = 5;
		int num4 = 30;
		int num5 = 0;
		double ihour = (double)num3 + (double)num4 / 60.0 + (double)num5 / 3600.0;
		double num6 = Module1.swe_julday(iYear, iMonth, num2, ihour, 1);
		double[] array3 = new double[6];
		string serr = "";
		double num7 = 0.0;
		int num8 = 0;
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		string[] array6 = new string[41];
		int num9 = 0;
		checked
		{
			int num18;
			int num16;
			do
			{
				num6 = Module1.swe_julday(iYear, iMonth, num2 + num9, ihour, 1);
				double num10 = ModFunc.KB_Ayanamsa(num6 - 1.0);
				int num11 = 0;
				int num17;
				do
				{
					int num12 = 0;
					int num15;
					do
					{
						ihour = (double)num11 + (double)num12 / 60.0 + (double)num5 / 3600.0;
						num6 = Module1.swe_julday(iYear, iMonth, num2 + num9, ihour, 1);
						long num13 = Module1.swe_calc_ut(num6 - 1.0, 1, 256, ref array3[0], ref serr);
						double num14 = array3[0];
						isRe[0] = array3[3];
						num14 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num14 - num10));
						if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num14, isDasa: false), 0.0), false) != 0)
						{
							DataGridView5.Rows.Add(new object[7]
							{
								"",
								ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num14, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num14, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num14, isSubSub: false)), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num14, isSubSub: true)), 0.0),
								ModHpFunc.hp_FormalDegSh(num14),
								ModFunc.kp_RevJdayWithTime(num6 - 1.0 + 11.0 / 48.0)
							});
							array[num] = num6;
							num++;
						}
						text = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num14, isDasa: false), 0.0);
						num12++;
						num15 = num12;
						num16 = 60;
					}
					while (num15 <= num16);
					num11++;
					num17 = num11;
					num16 = 23;
				}
				while (num17 <= num16);
				num9++;
				num18 = num9;
				num16 = 8;
			}
			while (num18 <= num16);
			int num19 = 0;
			int num20;
			do
			{
				juldateGMT_G[num19] = array[num19];
				num19++;
				num20 = num19;
				num16 = 15;
			}
			while (num20 <= num16);
			num8 = 0;
			int num21 = DataGridView5.Rows.Count - 1;
			int num22 = 0;
			while (true)
			{
				int num23 = num22;
				num16 = num21;
				if (num23 > num16)
				{
					break;
				}
				string text2 = Conversions.ToString(DataGridView5.Rows[num22].Cells[2].Value);
				int num12 = 0;
				int num24;
				do
				{
					string text3 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num12]];
					if (Operators.CompareString(text2, text3, false) == 0)
					{
						DataGridView5.Rows[num22].Cells[0].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.mDas[num12]);
					}
					num12++;
					num24 = num12;
					num16 = 8;
				}
				while (num24 <= num16);
				num22++;
			}
		}
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected O, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected O, but got Unknown
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Expected O, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Expected O, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Expected O, but got Unknown
		DataGridView5.Rows.Clear();
		DataGridView9.Rows.Clear();
		DataGridView4.Rows.Clear();
		DataGridView9.Rows.Clear();
		DataGridView3.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
		}
		panchangam_single();
		((Control)this).Cursor = Cursors.Default;
	}

	private void DataGridView9_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void DataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		double num = 5.5;
		int rowIndex = DataGridView5.CurrentCell.RowIndex;
		double num2 = juldateGMT_G[rowIndex];
		checked
		{
			double num3 = default(double);
			if (rowIndex != juldateGMT_G.Count() - 1)
			{
				num3 = juldateGMT_G[rowIndex + 1];
			}
			DateTime dateTime = Conversions.ToDate(ModFunc.kp_RevJday_01(num2 - 1.0 + num / 24.0));
			cmbday.Text = Strings.Format((object)dateTime.Day, "00");
			cmbMonth.Text = Strings.Format((object)dateTime.Month, "00");
			CmbYear.Text = Strings.Format((object)dateTime.Year, "0000");
			DataGridView9.Rows.Clear();
			DataGridView4.Rows.Clear();
			DataGridView11.Rows.Clear();
			((Control)this).Cursor = Cursors.WaitCursor;
			num2 = juldateGMT_G[rowIndex];
			double tjd = num2;
			long num4 = default(long);
			int iYear = (int)num4;
			long num5 = default(long);
			int iMonth = (int)num5;
			long num6 = default(long);
			int iDay = (int)num6;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num6 = iDay;
			num5 = iMonth;
			num4 = iYear;
			double num7 = Math.Abs(ihour);
			int num8 = (int)Math.Round(Conversion.Int(num7));
			double num9 = num7 - Conversion.Int(num7);
			int num10 = (int)Math.Round(Conversion.Int(num9 * 60.0));
			double num11 = num9 * 60.0 - Conversion.Int(num9 * 60.0);
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num12 = 0;
			int num13 = 0;
			int num22;
			int num20;
			do
			{
				int num14 = 0;
				int num21;
				do
				{
					int num15 = 0;
					int num19;
					do
					{
						double ihour2 = (double)(num8 + num14) + (double)(num10 + num15) / 60.0 + 0.0;
						num2 = Module1.swe_julday((int)num4, (int)num5, (int)(num6 + num13), ihour2, 1);
						long num16 = Module1.swe_calc_ut(num2 - 1.0, 1, 256, ref array[0], ref serr);
						double num17 = array[0];
						isRe[0] = array[3];
						double num18 = ModFunc.KB_Ayanamsa(num2 - 1.0);
						num17 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num17 - num18));
						if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num17, isSubSub: false)), 0.0), false) != 0)
						{
							DataGridView9.Rows.Add(new object[7]
							{
								"",
								ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num17, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num17, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num17, isSubSub: false)), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num17, isSubSub: true)), 0.0),
								ModHpFunc.hp_FormalDegSh(num17),
								ModFunc.kp_RevJdayWithTime(num2 - 1.0 + 11.0 / 48.0)
							});
							juldateGMT_H[num12] = num2;
							num12++;
						}
						text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num17, isSubSub: false)), 0.0);
						num15++;
						num19 = num15;
						num20 = 60;
					}
					while (num19 <= num20);
					num14++;
					num21 = num14;
					num20 = 23;
				}
				while (num21 <= num20);
				if (num2 > num3)
				{
					break;
				}
				num13++;
				num22 = num13;
				num20 = 1;
			}
			while (num22 <= num20);
			int num23 = DataGridView9.Rows.Count - 1;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				num20 = num23;
				if (num25 > num20)
				{
					break;
				}
				string text2 = Conversions.ToString(DataGridView9.Rows[num24].Cells[2].Value);
				string text3 = Conversions.ToString(DataGridView9.Rows[num24].Cells[3].Value);
				string text4 = Conversions.ToString(DataGridView9.Rows[num24].Cells[4].Value);
				int num26 = 0;
				int num31;
				do
				{
					string text5 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num26]];
					int num27 = 0;
					int num30;
					do
					{
						string text6 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num26, num27]];
						int num28 = 0;
						int num29;
						do
						{
							string text7 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num26, num27, num28]];
							if ((Operators.CompareString(text2, text5, false) == 0) & (Operators.CompareString(text3, text6, false) == 0) & (Operators.CompareString(text4, text7, false) == 0))
							{
								DataGridView9.Rows[num24].Cells[0].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.aDas[num26, num27, num28]);
							}
							num28++;
							num29 = num28;
							num20 = 8;
						}
						while (num29 <= num20);
						num27++;
						num30 = num27;
						num20 = 8;
					}
					while (num30 <= num20);
					num26++;
					num31 = num26;
					num20 = 8;
				}
				while (num31 <= num20);
				num24++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView9_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView4.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView9.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_H[rowIndex];
		double tjd = num2;
		checked
		{
			long num3 = default(long);
			int iYear = (int)num3;
			long num4 = default(long);
			int iMonth = (int)num4;
			long num5 = default(long);
			int iDay = (int)num5;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num5 = iDay;
			num4 = iMonth;
			num3 = iYear;
			double num6 = Math.Abs(ihour);
			int num7 = (int)Math.Round(Conversion.Int(num6));
			double num8 = num6 - Conversion.Int(num6);
			int num9 = (int)Math.Round(Conversion.Int(num8 * 60.0));
			double num10 = num8 * 60.0 - Conversion.Int(num8 * 60.0);
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num11 = 0;
			int num12 = 0;
			int num19;
			int num18;
			do
			{
				int num13 = 0;
				int num17;
				do
				{
					double ihour2 = (double)(num7 + num12) + (double)(num9 + num13) / 60.0 + 0.0;
					num2 = Module1.swe_julday((int)num3, (int)num4, (int)num5, ihour2, 1);
					long num14 = Module1.swe_calc_ut(num2 - 1.0, 1, 256, ref array[0], ref serr);
					double num15 = array[0];
					isRe[0] = array[3];
					double num16 = ModFunc.KB_Ayanamsa(num2 - 1.0);
					num15 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num15 - num16));
					if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num15, isSubSub: true)), 0.0), false) != 0)
					{
						DataGridView4.Rows.Add(new object[7]
						{
							"",
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num15, isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num15, isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num15, isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num15, isSubSub: true)), 0.0),
							ModHpFunc.hp_FormalDegSh(num15),
							ModFunc.kp_RevJdayWithTime(num2 - 1.0 + 11.0 / 48.0)
						});
						juldateGMT_I[num11] = num2;
						num11++;
					}
					text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num15, isSubSub: true)), 0.0);
					num13++;
					num17 = num13;
					num18 = 60;
				}
				while (num17 <= num18);
				num12++;
				num19 = num12;
				num18 = 2;
			}
			while (num19 <= num18);
			int num20 = DataGridView4.Rows.Count - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				num18 = num20;
				if (num22 > num18)
				{
					break;
				}
				string text2 = Conversions.ToString(DataGridView4.Rows[num21].Cells[2].Value);
				string text3 = Conversions.ToString(DataGridView4.Rows[num21].Cells[3].Value);
				string text4 = Conversions.ToString(DataGridView4.Rows[num21].Cells[4].Value);
				int num23 = 0;
				int num28;
				do
				{
					string text5 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num23]];
					int num24 = 0;
					int num27;
					do
					{
						string text6 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num23, num24]];
						int num25 = 0;
						int num26;
						do
						{
							string text7 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num23, num24, num25]];
							if ((Operators.CompareString(text2, text5, false) == 0) & (Operators.CompareString(text3, text6, false) == 0) & (Operators.CompareString(text4, text7, false) == 0))
							{
								DataGridView4.Rows[num21].Cells[0].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.aDas[num23, num24, num25]);
							}
							num25++;
							num26 = num25;
							num18 = 8;
						}
						while (num26 <= num18);
						num24++;
						num27 = num24;
						num18 = 8;
					}
					while (num27 <= num18);
					num23++;
					num28 = num23;
					num18 = 8;
				}
				while (num28 <= num18);
				num21++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView6.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView4.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_I[rowIndex];
		double tjd = num2;
		checked
		{
			long num3 = default(long);
			int iYear = (int)num3;
			long num4 = default(long);
			int iMonth = (int)num4;
			long num5 = default(long);
			int iDay = (int)num5;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num5 = iDay;
			num4 = iMonth;
			num3 = iYear;
			double num6 = Math.Abs(ihour);
			int num7 = (int)Math.Round(Conversion.Int(num6));
			double num8 = num6 - Conversion.Int(num6);
			int num9 = (int)Math.Round(Conversion.Int(num8 * 60.0));
			double num10 = num8 * 60.0 - Conversion.Int(num8 * 60.0);
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num11 = 0;
			int num12 = 0;
			int num19;
			int num18;
			do
			{
				int num13 = 0;
				int num17;
				do
				{
					double ihour2 = (double)num7 + (double)(num9 + num12) / 60.0 + (double)num13 / 3600.0;
					num2 = Module1.swe_julday((int)num3, (int)num4, (int)num5, ihour2, 1);
					long num14 = Module1.swe_calc_ut(num2 - 1.0, 1, 256, ref array[0], ref serr);
					double num15 = array[0];
					isRe[0] = array[3];
					double num16 = ModFunc.KB_Ayanamsa(num2 - 1.0);
					num15 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num15 - num16));
					if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num15)), 0.0), false) != 0)
					{
						DataGridView6.Rows.Add(new object[8]
						{
							"",
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num15, isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num15, isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num15, isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num15, isSubSub: true)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num15)), 0.0),
							ModHpFunc.hp_FormalDegSh(num15),
							ModFunc.kp_RevJdayWithTime(num2 - 1.0 + 11.0 / 48.0)
						});
						juldateGMT_J[num11] = num2;
						num11++;
					}
					text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num15)), 0.0);
					num13++;
					num17 = num13;
					num18 = 60;
				}
				while (num17 <= num18);
				num12++;
				num19 = num12;
				num18 = 40;
			}
			while (num19 <= num18);
			int num20 = 0;
			int num21 = DataGridView6.Rows.Count - 1;
			int num22 = 0;
			while (true)
			{
				int num23 = num22;
				num18 = num21;
				if (num23 > num18)
				{
					break;
				}
				string text2 = Conversions.ToString(DataGridView6.Rows[num22].Cells[2].Value);
				string text3 = Conversions.ToString(DataGridView6.Rows[num22].Cells[3].Value);
				string text4 = Conversions.ToString(DataGridView6.Rows[num22].Cells[4].Value);
				string text5 = Conversions.ToString(DataGridView6.Rows[num22].Cells[5].Value);
				int num24 = 0;
				int num31;
				do
				{
					string text6 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num24]];
					int num25 = 0;
					int num30;
					do
					{
						string text7 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num24, num25]];
						int num26 = 0;
						int num29;
						do
						{
							string text8 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num24, num25, num26]];
							int num27 = 0;
							int num28;
							do
							{
								string text9 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.sDasL[num24, num25, num26, num27]];
								if ((Operators.CompareString(text2, text6, false) == 0) & (Operators.CompareString(text3, text7, false) == 0) & (Operators.CompareString(text4, text8, false) == 0) & (Operators.CompareString(text5, text9, false) == 0))
								{
									DataGridView6.Rows[num22].Cells[0].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.sDas[num24, num25, num26, num27]);
									juldateGMT_K[num20] = MyProject.Forms.FrmMain.sDas[num24, num25, num26, num27];
									num20++;
								}
								num27++;
								num28 = num27;
								num18 = 8;
							}
							while (num28 <= num18);
							num26++;
							num29 = num26;
							num18 = 8;
						}
						while (num29 <= num18);
						num25++;
						num30 = num25;
						num18 = 8;
					}
					while (num30 <= num18);
					num24++;
					num31 = num24;
					num18 = 8;
				}
				while (num31 <= num18);
				num22++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView11.Rows.Clear();
		int rowIndex = DataGridView6.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_J[rowIndex];
		checked
		{
			double num3 = juldateGMT_J[rowIndex + 1];
			double[] array = new double[13];
			double[] array2 = new double[12];
			double[] array3 = new double[10];
			double tjd = num2 - 1.0 + num / 24.0;
			long num4 = default(long);
			int iYear = (int)num4;
			long num5 = default(long);
			int iMonth = (int)num5;
			long num6 = default(long);
			int iDay = (int)num6;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num6 = iDay;
			num5 = iMonth;
			num4 = iYear;
			object obj = Conversion.Int(ihour);
			object obj2 = Operators.MultiplyObject(Operators.SubtractObject((object)ihour, obj), (object)60);
			double[] array4 = new double[12];
			double[] array5 = new double[12];
			double[] array6 = new double[6];
			string serr = Conversions.ToString(0);
			int iFlag = 320;
			double num7 = ModFunc.KB_Ayanamsa(num2 - 1.0 + num / 24.0);
			int num8 = 0;
			int num10;
			int num11;
			do
			{
				long num9 = Module1.swe_calc_ut(num2 - 1.0 + num / 24.0, num8, iFlag, ref array6[0], ref serr);
				array4[0] = ModHpFunc.hp_Rnd0To360v(array6[0] - num7);
				array5[0] = array6[3];
				DataGridView7.Rows.Add(new object[6]
				{
					ModFunc.kp_PlanetName(num8, 0.0),
					ModHpFunc.hp_FormalDegSh(array4[0]),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array4[0], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array4[0], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array4[0], isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array4[0], isSubSub: true)), 0.0)
				});
				num8++;
				num10 = num8;
				num11 = 6;
			}
			while (num10 <= num11);
			cmbHH.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj), "00");
			cmbMM.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj2), "00");
			cmbSS.Text = Strings.Format((object)0, "00");
			double num12 = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
			bool flag = default(bool);
			if (flag)
			{
				num12 = ModFunc.kp_GeoCorr(num12);
			}
			if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
			{
				num12 *= -1.0;
			}
			double num13 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
			if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
			{
				num13 *= -1.0;
			}
			long num14 = Module1.swe_houses(num2 - 1.0, num12, num13, 80, ref array[0], ref array3[0]);
			num7 = ModFunc.KB_Ayanamsa(num2);
			int num15 = 0;
			int num16;
			do
			{
				array2[num15] = ModHpFunc.hp_Rnd0To360v(array[num15 + 1] - num7);
				DataGridView11.Rows.Add(new object[7]
				{
					Strings.Format((object)(num15 + 1), "00"),
					ModHpFunc.hp_FormalDegSh(array2[num15]),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array2[num15], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array2[num15], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num15], isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num15], isSubSub: true)), 0.0),
					ModFunc.kp_RevJdayWithTime(num2 - 1.0 + num / 24.0)
				});
				num15++;
				num16 = num15;
				num11 = 11;
			}
			while (num16 <= num11);
			double num17 = juldateGMT_K[rowIndex];
			double num18 = juldateGMT_K[rowIndex + 1];
			object obj3 = num18 - num17;
			object obj4 = Operators.DivideObject((object)(num3 - num2), obj3);
			num12 = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
			if (flag)
			{
				num12 = ModFunc.kp_GeoCorr(num12);
			}
			if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
			{
				num12 *= -1.0;
			}
			num13 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
			if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
			{
				num13 *= -1.0;
			}
			object obj5 = num2;
			object obj6 = num17;
			object obj7 = default(object);
			object obj8 = default(object);
			if (!ForLoopControl.ForLoopInitObj(obj7, (object)0, obj3, (object)1, ref obj8, ref obj7))
			{
				return;
			}
			do
			{
				num14 = Module1.swe_houses(Conversions.ToDouble(obj5), num12, num13, 80, ref array[0], ref array3[0]);
				num7 = ModFunc.KB_Ayanamsa(Conversions.ToDouble(obj5));
				DataGridView11.Rows.Add(new object[7]
				{
					"",
					"",
					"",
					"",
					"",
					"Days-" + Conversions.ToString(obj7),
					ModFunc.kp_RevJdayWithTime(Conversions.ToDouble(Operators.SubtractObject(obj6, (object)(num / 24.0))))
				});
				int num19 = 0;
				int num20;
				do
				{
					array2[num19] = ModHpFunc.hp_Rnd0To360v(array[num19 + 1] - num7);
					DataGridView11.Rows.Add(new object[7]
					{
						Strings.Format((object)(num19 + 1), "00"),
						ModHpFunc.hp_FormalDegSh(array2[num19]),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array2[num19], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array2[num19], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num19], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num19], isSubSub: true)), 0.0),
						ModFunc.kp_RevJdayWithTime(Conversions.ToDouble(Operators.AddObject(obj5, (object)(num / 24.0))))
					});
					num19++;
					num20 = num19;
					num11 = 11;
				}
				while (num20 <= num11);
				obj5 = Operators.AddObject(obj5, obj4);
				obj6 = Operators.AddObject(obj6, (object)1.0);
			}
			while (ForLoopControl.ForNextCheckObj(obj7, obj8, ref obj7));
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
	}

	private void DataGridView6_Click(object sender, EventArgs e)
	{
	}
}
