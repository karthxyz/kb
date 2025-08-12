using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class FrmLagnaDasaNew : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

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

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Lang")]
	private ComboBox _Lang;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("DataGridViewTextBoxColumn28")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn28;

	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

	[AccessedThroughProperty("DataGridViewTextBoxColumn30")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn30;

	[AccessedThroughProperty("DataGridViewTextBoxColumn31")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn31;

	[AccessedThroughProperty("DataGridViewTextBoxColumn32")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn32;

	[AccessedThroughProperty("DataGridViewTextBoxColumn33")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn33;

	[AccessedThroughProperty("DataGridViewTextBoxColumn34")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn34;

	[AccessedThroughProperty("DataGridViewTextBoxColumn35")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn35;

	[AccessedThroughProperty("DataGridViewTextBoxColumn36")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn36;

	[AccessedThroughProperty("DataGridViewTextBoxColumn37")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn37;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn22")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn22;

	[AccessedThroughProperty("DataGridViewTextBoxColumn23")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn23;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn24")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn24;

	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	[AccessedThroughProperty("DataGridViewTextBoxColumn27")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn27;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn47")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn47;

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

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn59")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn59;

	[AccessedThroughProperty("DataGridViewTextBoxColumn60")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn60;

	[AccessedThroughProperty("DataGridViewTextBoxColumn61")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn61;

	[AccessedThroughProperty("DataGridViewTextBoxColumn62")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn62;

	[AccessedThroughProperty("DataGridViewTextBoxColumn63")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn63;

	[AccessedThroughProperty("DataGridViewTextBoxColumn64")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn64;

	[AccessedThroughProperty("DataGridView8")]
	private DataGridView _DataGridView8;

	[AccessedThroughProperty("DataGridViewTextBoxColumn65")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn65;

	[AccessedThroughProperty("DataGridViewTextBoxColumn66")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn66;

	[AccessedThroughProperty("DataGridViewTextBoxColumn67")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn67;

	[AccessedThroughProperty("DataGridViewTextBoxColumn68")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn68;

	[AccessedThroughProperty("DataGridViewTextBoxColumn69")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn69;

	[AccessedThroughProperty("DataGridViewTextBoxColumn70")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn70;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn41")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn41;

	[AccessedThroughProperty("DataGridViewTextBoxColumn42")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn42;

	[AccessedThroughProperty("DataGridViewTextBoxColumn43")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn43;

	[AccessedThroughProperty("DataGridViewTextBoxColumn44")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn44;

	[AccessedThroughProperty("DataGridViewTextBoxColumn45")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn45;

	[AccessedThroughProperty("DataGridViewTextBoxColumn46")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn46;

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

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[AccessedThroughProperty("DataGridViewTextBoxColumn21")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn38")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn38;

	[AccessedThroughProperty("DataGridViewTextBoxColumn39")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn39;

	[AccessedThroughProperty("DataGridViewTextBoxColumn40")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn40;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("TableLayoutPanel2")]
	private TableLayoutPanel _TableLayoutPanel2;

	[AccessedThroughProperty("TableLayoutPanel3")]
	private TableLayoutPanel _TableLayoutPanel3;

	[AccessedThroughProperty("TableLayoutPanel4")]
	private TableLayoutPanel _TableLayoutPanel4;

	[AccessedThroughProperty("TableLayoutPanel5")]
	private TableLayoutPanel _TableLayoutPanel5;

	private double[] juldateGMT_K;

	private double[] juldateGMT_J;

	private double[] juldateGMT_L;

	private double[] isRe;

	private int asel;

	private double[] NakshatraDuration;

	private int[] NakshatraInt;

	private double[] SubDuration;

	private double[] subLordTable;

	private double[] SubSubDuration;

	private double[] subsubLordTable;

	private double[] subsubsubDuration;

	private double[] SubSubSubLordTable;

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
			EventHandler eventHandler = Button1_Click;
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
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView4_CellClick_1);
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

	internal virtual GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView1_CellClick_1);
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellClick -= val;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellClick += val;
			}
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView2_CellClick_1);
			if (_DataGridView2 != null)
			{
				_DataGridView2.CellClick -= val;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.CellClick += val;
			}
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView3_CellClick);
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellClick -= val;
			}
			_DataGridView3 = value;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellClick += val;
			}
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
			_DataGridView5 = value;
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
			_DataGridView6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn59
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn59 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn60
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn60 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn61
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn61 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn62
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn62 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn63
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn63;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn63 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn64
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn64;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn64 = value;
		}
	}

	internal virtual DataGridView DataGridView8
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView8 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn65
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn65;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn65 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn66
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn66;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn66 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn67
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn67;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn67 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn68
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn68;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn68 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn69
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn69;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn69 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn70
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn70;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn70 = value;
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

	internal virtual DataGridViewTextBoxColumn Column2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column2 = value;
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

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel2 = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel3 = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel4 = value;
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel5 = value;
		}
	}

	public FrmLagnaDasaNew()
	{
		((Form)this).Load += FrmLagnaDasaNew_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		juldateGMT_K = new double[101];
		juldateGMT_J = new double[101];
		juldateGMT_L = new double[101];
		isRe = new double[12];
		NakshatraDuration = new double[11];
		NakshatraInt = new int[11];
		SubDuration = new double[11];
		SubSubDuration = new double[11];
		subsubsubDuration = new double[11];
		SubSubSubLordTable = new double[11];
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
		//IL_000d: Expected O, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected O, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected O, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected O, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f7: Expected O, but got Unknown
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected O, but got Unknown
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected O, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Expected O, but got Unknown
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Expected O, but got Unknown
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected O, but got Unknown
		//IL_0235: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Expected O, but got Unknown
		//IL_024d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Expected O, but got Unknown
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Expected O, but got Unknown
		//IL_0265: Unknown result type (might be due to invalid IL or missing references)
		//IL_026f: Expected O, but got Unknown
		//IL_0271: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0287: Expected O, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected O, but got Unknown
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Expected O, but got Unknown
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Expected O, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected O, but got Unknown
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Expected O, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected O, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected O, but got Unknown
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Expected O, but got Unknown
		//IL_02f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ff: Expected O, but got Unknown
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_030b: Expected O, but got Unknown
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0317: Expected O, but got Unknown
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Expected O, but got Unknown
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		//IL_032f: Expected O, but got Unknown
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_033b: Expected O, but got Unknown
		//IL_033d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Expected O, but got Unknown
		//IL_0349: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Expected O, but got Unknown
		//IL_0355: Unknown result type (might be due to invalid IL or missing references)
		//IL_035f: Expected O, but got Unknown
		//IL_0361: Unknown result type (might be due to invalid IL or missing references)
		//IL_036b: Expected O, but got Unknown
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Expected O, but got Unknown
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		//IL_0383: Expected O, but got Unknown
		//IL_0385: Unknown result type (might be due to invalid IL or missing references)
		//IL_038f: Expected O, but got Unknown
		//IL_0391: Unknown result type (might be due to invalid IL or missing references)
		//IL_039b: Expected O, but got Unknown
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Expected O, but got Unknown
		//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b3: Expected O, but got Unknown
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bf: Expected O, but got Unknown
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Expected O, but got Unknown
		//IL_03cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Expected O, but got Unknown
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		//IL_03e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ef: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected O, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0407: Expected O, but got Unknown
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected O, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Expected O, but got Unknown
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Expected O, but got Unknown
		//IL_042d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Expected O, but got Unknown
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0443: Expected O, but got Unknown
		//IL_0445: Unknown result type (might be due to invalid IL or missing references)
		//IL_044f: Expected O, but got Unknown
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Expected O, but got Unknown
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Expected O, but got Unknown
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0473: Expected O, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected O, but got Unknown
		//IL_0481: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Expected O, but got Unknown
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Expected O, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected O, but got Unknown
		//IL_04a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04af: Expected O, but got Unknown
		//IL_04b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bb: Expected O, but got Unknown
		//IL_04bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c7: Expected O, but got Unknown
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Expected O, but got Unknown
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Expected O, but got Unknown
		//IL_04e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04eb: Expected O, but got Unknown
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected O, but got Unknown
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0503: Expected O, but got Unknown
		//IL_0505: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Expected O, but got Unknown
		//IL_0511: Unknown result type (might be due to invalid IL or missing references)
		//IL_051b: Expected O, but got Unknown
		//IL_051d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0527: Expected O, but got Unknown
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_0533: Expected O, but got Unknown
		//IL_0535: Unknown result type (might be due to invalid IL or missing references)
		//IL_053f: Expected O, but got Unknown
		//IL_0541: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Expected O, but got Unknown
		//IL_054d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Expected O, but got Unknown
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0563: Expected O, but got Unknown
		//IL_0565: Unknown result type (might be due to invalid IL or missing references)
		//IL_056f: Expected O, but got Unknown
		//IL_0571: Unknown result type (might be due to invalid IL or missing references)
		//IL_057b: Expected O, but got Unknown
		//IL_057d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0587: Expected O, but got Unknown
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0593: Expected O, but got Unknown
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Expected O, but got Unknown
		//IL_05a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ab: Expected O, but got Unknown
		//IL_05ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b7: Expected O, but got Unknown
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cf: Expected O, but got Unknown
		//IL_05d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected O, but got Unknown
		//IL_05dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Expected O, but got Unknown
		//IL_05e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f3: Expected O, but got Unknown
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_060b: Expected O, but got Unknown
		//IL_060d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Expected O, but got Unknown
		//IL_0619: Unknown result type (might be due to invalid IL or missing references)
		//IL_0623: Expected O, but got Unknown
		//IL_0625: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Expected O, but got Unknown
		//IL_0631: Unknown result type (might be due to invalid IL or missing references)
		//IL_063b: Expected O, but got Unknown
		//IL_063d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0647: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected O, but got Unknown
		//IL_0655: Unknown result type (might be due to invalid IL or missing references)
		//IL_065f: Expected O, but got Unknown
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_066b: Expected O, but got Unknown
		//IL_066d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Expected O, but got Unknown
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_0683: Expected O, but got Unknown
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Expected O, but got Unknown
		//IL_0691: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Expected O, but got Unknown
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a7: Expected O, but got Unknown
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Expected O, but got Unknown
		//IL_06b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Expected O, but got Unknown
		//IL_06c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Expected O, but got Unknown
		//IL_06cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Expected O, but got Unknown
		//IL_06d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e3: Expected O, but got Unknown
		//IL_06e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ef: Expected O, but got Unknown
		//IL_06f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Expected O, but got Unknown
		//IL_06fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0707: Expected O, but got Unknown
		//IL_0709: Unknown result type (might be due to invalid IL or missing references)
		//IL_0713: Expected O, but got Unknown
		//IL_07ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f9: Expected O, but got Unknown
		//IL_08a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Expected O, but got Unknown
		//IL_0955: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Expected O, but got Unknown
		//IL_0a08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Expected O, but got Unknown
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Expected O, but got Unknown
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Expected O, but got Unknown
		//IL_0c1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c28: Expected O, but got Unknown
		//IL_0cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Expected O, but got Unknown
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Expected O, but got Unknown
		//IL_0e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3e: Expected O, but got Unknown
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f0d: Expected O, but got Unknown
		//IL_0fc0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fca: Expected O, but got Unknown
		//IL_106d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1077: Expected O, but got Unknown
		//IL_111d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1127: Expected O, but got Unknown
		//IL_11cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_11d7: Expected O, but got Unknown
		//IL_127d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1287: Expected O, but got Unknown
		//IL_132d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1337: Expected O, but got Unknown
		//IL_13dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e7: Expected O, but got Unknown
		//IL_148a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1494: Expected O, but got Unknown
		//IL_1537: Unknown result type (might be due to invalid IL or missing references)
		//IL_1541: Expected O, but got Unknown
		//IL_15f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ff: Expected O, but got Unknown
		//IL_177d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1787: Expected O, but got Unknown
		//IL_187d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1887: Expected O, but got Unknown
		//IL_1947: Unknown result type (might be due to invalid IL or missing references)
		//IL_1951: Expected O, but got Unknown
		//IL_208e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2098: Expected O, but got Unknown
		//IL_2173: Unknown result type (might be due to invalid IL or missing references)
		//IL_217d: Expected O, but got Unknown
		//IL_2245: Unknown result type (might be due to invalid IL or missing references)
		//IL_224f: Expected O, but got Unknown
		//IL_253f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2549: Expected O, but got Unknown
		//IL_2647: Unknown result type (might be due to invalid IL or missing references)
		//IL_2651: Expected O, but got Unknown
		//IL_271d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2727: Expected O, but got Unknown
		//IL_2bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bcd: Expected O, but got Unknown
		//IL_2ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cd5: Expected O, but got Unknown
		//IL_2da1: Unknown result type (might be due to invalid IL or missing references)
		//IL_2dab: Expected O, but got Unknown
		//IL_3247: Unknown result type (might be due to invalid IL or missing references)
		//IL_3251: Expected O, but got Unknown
		//IL_335b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3365: Expected O, but got Unknown
		//IL_3431: Unknown result type (might be due to invalid IL or missing references)
		//IL_343b: Expected O, but got Unknown
		//IL_393e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3948: Expected O, but got Unknown
		//IL_3a18: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a22: Expected O, but got Unknown
		//IL_3aee: Unknown result type (might be due to invalid IL or missing references)
		//IL_3af8: Expected O, but got Unknown
		//IL_3d80: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d8a: Expected O, but got Unknown
		//IL_3e5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e64: Expected O, but got Unknown
		//IL_3f30: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f3a: Expected O, but got Unknown
		//IL_4249: Unknown result type (might be due to invalid IL or missing references)
		//IL_4253: Expected O, but got Unknown
		//IL_4323: Unknown result type (might be due to invalid IL or missing references)
		//IL_432d: Expected O, but got Unknown
		//IL_43f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4403: Expected O, but got Unknown
		//IL_4712: Unknown result type (might be due to invalid IL or missing references)
		//IL_471c: Expected O, but got Unknown
		//IL_47ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_47f6: Expected O, but got Unknown
		//IL_48be: Unknown result type (might be due to invalid IL or missing references)
		//IL_48c8: Expected O, but got Unknown
		//IL_4c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_4c41: Expected O, but got Unknown
		//IL_4d0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d14: Expected O, but got Unknown
		//IL_4dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_4dc5: Expected O, but got Unknown
		//IL_4dd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_4de1: Expected O, but got Unknown
		//IL_4e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_4e72: Expected O, but got Unknown
		//IL_4ec2: Unknown result type (might be due to invalid IL or missing references)
		//IL_4ecc: Expected O, but got Unknown
		//IL_4f85: Unknown result type (might be due to invalid IL or missing references)
		//IL_4f8f: Expected O, but got Unknown
		//IL_4fa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fab: Expected O, but got Unknown
		//IL_4fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fc7: Expected O, but got Unknown
		//IL_4fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fe3: Expected O, but got Unknown
		//IL_502f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5039: Expected O, but got Unknown
		//IL_50dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_50e7: Expected O, but got Unknown
		//IL_50f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_5103: Expected O, but got Unknown
		//IL_5115: Unknown result type (might be due to invalid IL or missing references)
		//IL_511f: Expected O, but got Unknown
		//IL_516b: Unknown result type (might be due to invalid IL or missing references)
		//IL_5175: Expected O, but got Unknown
		//IL_5187: Unknown result type (might be due to invalid IL or missing references)
		//IL_5191: Expected O, but got Unknown
		//IL_5219: Unknown result type (might be due to invalid IL or missing references)
		//IL_5223: Expected O, but got Unknown
		//IL_5273: Unknown result type (might be due to invalid IL or missing references)
		//IL_527d: Expected O, but got Unknown
		//IL_528f: Unknown result type (might be due to invalid IL or missing references)
		//IL_5299: Expected O, but got Unknown
		//IL_52ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_52b5: Expected O, but got Unknown
		//IL_5359: Unknown result type (might be due to invalid IL or missing references)
		//IL_5363: Expected O, but got Unknown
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
		DataGridViewCellStyle val37 = new DataGridViewCellStyle();
		DataGridViewCellStyle val38 = new DataGridViewCellStyle();
		DataGridViewCellStyle val39 = new DataGridViewCellStyle();
		DataGridViewCellStyle val40 = new DataGridViewCellStyle();
		DataGridViewCellStyle val41 = new DataGridViewCellStyle();
		DataGridViewCellStyle val42 = new DataGridViewCellStyle();
		DataGridViewCellStyle val43 = new DataGridViewCellStyle();
		DataGridViewCellStyle val44 = new DataGridViewCellStyle();
		DataGridViewCellStyle val45 = new DataGridViewCellStyle();
		DataGridViewCellStyle val46 = new DataGridViewCellStyle();
		DataGridViewCellStyle val47 = new DataGridViewCellStyle();
		DataGridViewCellStyle val48 = new DataGridViewCellStyle();
		DataGridViewCellStyle val49 = new DataGridViewCellStyle();
		DataGridViewCellStyle val50 = new DataGridViewCellStyle();
		DataGridViewCellStyle val51 = new DataGridViewCellStyle();
		DataGridViewCellStyle val52 = new DataGridViewCellStyle();
		DataGridViewCellStyle val53 = new DataGridViewCellStyle();
		DataGridViewCellStyle val54 = new DataGridViewCellStyle();
		DataGridViewCellStyle val55 = new DataGridViewCellStyle();
		DataGridViewCellStyle val56 = new DataGridViewCellStyle();
		DataGridViewCellStyle val57 = new DataGridViewCellStyle();
		DataGridViewCellStyle val58 = new DataGridViewCellStyle();
		DataGridViewCellStyle val59 = new DataGridViewCellStyle();
		DataGridViewCellStyle val60 = new DataGridViewCellStyle();
		DataGridViewCellStyle val61 = new DataGridViewCellStyle();
		DataGridViewCellStyle val62 = new DataGridViewCellStyle();
		DataGridViewCellStyle val63 = new DataGridViewCellStyle();
		DataGridViewCellStyle val64 = new DataGridViewCellStyle();
		DataGridViewCellStyle val65 = new DataGridViewCellStyle();
		DataGridViewCellStyle val66 = new DataGridViewCellStyle();
		DataGridViewCellStyle val67 = new DataGridViewCellStyle();
		DataGridViewCellStyle val68 = new DataGridViewCellStyle();
		DataGridViewCellStyle val69 = new DataGridViewCellStyle();
		cmbTzMM = new ComboBox();
		cmbTzHH = new ComboBox();
		cmbTzPM = new ComboBox();
		cmbTcPM = new ComboBox();
		cmbTcMM = new ComboBox();
		cmbTcHH = new ComboBox();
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
		Button1 = new Button();
		Lang = new ComboBox();
		DataGridView4 = new DataGridView();
		DataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
		GroupBox1 = new GroupBox();
		DataGridView11 = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn44 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn46 = new DataGridViewTextBoxColumn();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
		DataGridView3 = new DataGridView();
		DataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridView7 = new DataGridView();
		DataGridViewTextBoxColumn53 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn54 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn55 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn56 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn57 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn58 = new DataGridViewTextBoxColumn();
		DataGridView5 = new DataGridView();
		DataGridViewTextBoxColumn47 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn48 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn49 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn50 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn51 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn52 = new DataGridViewTextBoxColumn();
		DataGridView6 = new DataGridView();
		DataGridViewTextBoxColumn59 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn60 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn61 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn62 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn63 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn64 = new DataGridViewTextBoxColumn();
		DataGridView8 = new DataGridView();
		DataGridViewTextBoxColumn65 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn66 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn67 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn68 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn69 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn70 = new DataGridViewTextBoxColumn();
		Button2 = new Button();
		Button3 = new Button();
		TableLayoutPanel1 = new TableLayoutPanel();
		TableLayoutPanel2 = new TableLayoutPanel();
		TableLayoutPanel3 = new TableLayoutPanel();
		TableLayoutPanel4 = new TableLayoutPanel();
		TableLayoutPanel5 = new TableLayoutPanel();
		((ISupportInitialize)DataGridView4).BeginInit();
		((Control)GroupBox1).SuspendLayout();
		((ISupportInitialize)DataGridView11).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)DataGridView3).BeginInit();
		((ISupportInitialize)DataGridView7).BeginInit();
		((ISupportInitialize)DataGridView5).BeginInit();
		((ISupportInitialize)DataGridView6).BeginInit();
		((ISupportInitialize)DataGridView8).BeginInit();
		((Control)TableLayoutPanel1).SuspendLayout();
		((Control)TableLayoutPanel2).SuspendLayout();
		((Control)TableLayoutPanel3).SuspendLayout();
		((Control)TableLayoutPanel4).SuspendLayout();
		((Control)TableLayoutPanel5).SuspendLayout();
		((Control)this).SuspendLayout();
		cmbTzMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzMM.ForeColor = Color.Red;
		((ListControl)cmbTzMM).FormattingEnabled = true;
		ComboBox obj = cmbTzMM;
		Point location = new Point(281, 51);
		((Control)obj).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj2 = cmbTzMM;
		Size size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)cmbTzMM).TabIndex = 140;
		cmbTzMM.Text = "30";
		cmbTzHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzHH.ForeColor = Color.Red;
		((ListControl)cmbTzHH).FormattingEnabled = true;
		ComboBox obj3 = cmbTzHH;
		location = new Point(257, 51);
		((Control)obj3).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj4 = cmbTzHH;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbTzHH).TabIndex = 139;
		cmbTzHH.Text = "05";
		cmbTzPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzPM.ForeColor = Color.Red;
		((ListControl)cmbTzPM).FormattingEnabled = true;
		ComboBox obj5 = cmbTzPM;
		location = new Point(236, 51);
		((Control)obj5).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj6 = cmbTzPM;
		size = new Size(22, 22);
		((Control)obj6).Size = size;
		((Control)cmbTzPM).TabIndex = 138;
		cmbTzPM.Text = "+";
		cmbTcPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcPM.ForeColor = Color.Red;
		((ListControl)cmbTcPM).FormattingEnabled = true;
		ComboBox obj7 = cmbTcPM;
		location = new Point(236, 21);
		((Control)obj7).Location = location;
		((Control)cmbTcPM).Name = "cmbTcPM";
		ComboBox obj8 = cmbTcPM;
		size = new Size(22, 22);
		((Control)obj8).Size = size;
		((Control)cmbTcPM).TabIndex = 127;
		cmbTcPM.Text = "+";
		cmbTcMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcMM.ForeColor = Color.Red;
		((ListControl)cmbTcMM).FormattingEnabled = true;
		ComboBox obj9 = cmbTcMM;
		location = new Point(281, 21);
		((Control)obj9).Location = location;
		((Control)cmbTcMM).Name = "cmbTcMM";
		ComboBox obj10 = cmbTcMM;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)cmbTcMM).TabIndex = 129;
		cmbTcMM.Text = "00";
		cmbTcHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcHH.ForeColor = Color.Red;
		((ListControl)cmbTcHH).FormattingEnabled = true;
		ComboBox obj11 = cmbTcHH;
		location = new Point(257, 21);
		((Control)obj11).Location = location;
		((Control)cmbTcHH).Name = "cmbTcHH";
		ComboBox obj12 = cmbTcHH;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
		((Control)cmbTcHH).TabIndex = 128;
		cmbTcHH.Text = "00";
		cmbLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonSec.ForeColor = Color.Red;
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj13 = cmbLonSec;
		location = new Point(172, 53);
		((Control)obj13).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj14 = cmbLonSec;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)cmbLonSec).TabIndex = 136;
		cmbLonSec.Text = "00";
		cmbLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatSec.ForeColor = Color.Red;
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj15 = cmbLatSec;
		location = new Point(60, 51);
		((Control)obj15).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj16 = cmbLatSec;
		size = new Size(25, 22);
		((Control)obj16).Size = size;
		((Control)cmbLatSec).TabIndex = 132;
		cmbLatSec.Text = "00";
		cmbLonEW.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonEW.ForeColor = Color.Red;
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj17 = cmbLonEW;
		location = new Point(196, 53);
		((Control)obj17).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj18 = cmbLonEW;
		size = new Size(22, 22);
		((Control)obj18).Size = size;
		((Control)cmbLonEW).TabIndex = 137;
		cmbLonEW.Text = "E";
		cmbLonMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonMin.ForeColor = Color.Red;
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj19 = cmbLonMin;
		location = new Point(148, 53);
		((Control)obj19).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj20 = cmbLonMin;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)cmbLonMin).TabIndex = 135;
		cmbLonMin.Text = "21";
		cmbLonDeg.DropDownHeight = 50;
		cmbLonDeg.DropDownStyle = (ComboBoxStyle)0;
		cmbLonDeg.DropDownWidth = 35;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonDeg.ForeColor = Color.Red;
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		cmbLonDeg.IntegralHeight = false;
		ComboBox obj21 = cmbLonDeg;
		location = new Point(125, 53);
		((Control)obj21).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj22 = cmbLonDeg;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)cmbLonDeg).TabIndex = 134;
		cmbLonDeg.Text = "77";
		cmbday.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbday).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbday.ForeColor = Color.Red;
		((ListControl)cmbday).FormattingEnabled = true;
		ComboBox obj23 = cmbday;
		location = new Point(12, 22);
		((Control)obj23).Location = location;
		((Control)cmbday).Name = "cmbday";
		ComboBox obj24 = cmbday;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)cmbday).TabIndex = 121;
		cmbday.Text = "05";
		cmbLatMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatMin.ForeColor = Color.Red;
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj25 = cmbLatMin;
		location = new Point(36, 51);
		((Control)obj25).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj26 = cmbLatMin;
		size = new Size(25, 22);
		((Control)obj26).Size = size;
		((Control)cmbLatMin).TabIndex = 131;
		cmbLatMin.Text = "01";
		cmbLatDeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatDeg.ForeColor = Color.Red;
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj27 = cmbLatDeg;
		location = new Point(12, 51);
		((Control)obj27).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj28 = cmbLatDeg;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)cmbLatDeg).TabIndex = 130;
		cmbLatDeg.Text = "10";
		cmbLatNS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatNS.ForeColor = Color.Red;
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj29 = cmbLatNS;
		location = new Point(83, 51);
		((Control)obj29).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj30 = cmbLatNS;
		size = new Size(22, 22);
		((Control)obj30).Size = size;
		((Control)cmbLatNS).TabIndex = 133;
		cmbLatNS.Text = "N";
		cmbSS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbSS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbSS.ForeColor = Color.Red;
		((ListControl)cmbSS).FormattingEnabled = true;
		ComboBox obj31 = cmbSS;
		location = new Point(174, 23);
		((Control)obj31).Location = location;
		((Control)cmbSS).Name = "cmbSS";
		ComboBox obj32 = cmbSS;
		size = new Size(25, 22);
		((Control)obj32).Size = size;
		((Control)cmbSS).TabIndex = 126;
		cmbSS.Text = "05";
		cmbMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMM.ForeColor = Color.Red;
		((ListControl)cmbMM).FormattingEnabled = true;
		ComboBox obj33 = cmbMM;
		location = new Point(150, 23);
		((Control)obj33).Location = location;
		((Control)cmbMM).Name = "cmbMM";
		ComboBox obj34 = cmbMM;
		size = new Size(25, 22);
		((Control)obj34).Size = size;
		((Control)cmbMM).TabIndex = 125;
		cmbMM.Text = "59";
		cmbHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbHH.ForeColor = Color.Red;
		((ListControl)cmbHH).FormattingEnabled = true;
		ComboBox obj35 = cmbHH;
		location = new Point(126, 23);
		((Control)obj35).Location = location;
		((Control)cmbHH).Name = "cmbHH";
		ComboBox obj36 = cmbHH;
		size = new Size(25, 22);
		((Control)obj36).Size = size;
		((Control)cmbHH).TabIndex = 124;
		cmbHH.Text = "03";
		cmbMonth.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonth).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMonth.ForeColor = Color.Red;
		((ListControl)cmbMonth).FormattingEnabled = true;
		ComboBox obj37 = cmbMonth;
		location = new Point(35, 22);
		((Control)obj37).Location = location;
		((Control)cmbMonth).Name = "cmbMonth";
		ComboBox obj38 = cmbMonth;
		size = new Size(25, 22);
		((Control)obj38).Size = size;
		((Control)cmbMonth).TabIndex = 122;
		cmbMonth.Text = "01";
		CmbYear.DropDownStyle = (ComboBoxStyle)0;
		((Control)CmbYear).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		CmbYear.ForeColor = Color.Red;
		((ListControl)CmbYear).FormattingEnabled = true;
		ComboBox cmbYear = CmbYear;
		location = new Point(59, 22);
		((Control)cmbYear).Location = location;
		((Control)CmbYear).Name = "CmbYear";
		ComboBox cmbYear2 = CmbYear;
		size = new Size(46, 22);
		((Control)cmbYear2).Size = size;
		((Control)CmbYear).TabIndex = 123;
		CmbYear.Text = "1964";
		((ButtonBase)Button1).BackColor = SystemColors.Info;
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = Color.Black;
		Button button = Button1;
		location = new Point(422, 21);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(94, 31);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 141;
		((ButtonBase)Button1).Text = "Lagna Dasa";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		((ListControl)Lang).FormattingEnabled = true;
		Lang.Items.AddRange(new object[2] { "Tamil", "English" });
		ComboBox lang = Lang;
		location = new Point(326, 20);
		((Control)lang).Location = location;
		((Control)Lang).Name = "Lang";
		ComboBox lang2 = Lang;
		size = new Size(69, 21);
		((Control)lang2).Size = size;
		((Control)Lang).TabIndex = 143;
		Lang.Text = "Tamil";
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Control;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.WindowText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[10]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn28,
			(DataGridViewColumn)DataGridViewTextBoxColumn29,
			(DataGridViewColumn)DataGridViewTextBoxColumn30,
			(DataGridViewColumn)DataGridViewTextBoxColumn31,
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)DataGridViewTextBoxColumn35,
			(DataGridViewColumn)DataGridViewTextBoxColumn36,
			(DataGridViewColumn)DataGridViewTextBoxColumn37
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val2;
		((Control)DataGridView4).Dock = (DockStyle)5;
		DataGridView4.EditMode = (DataGridViewEditMode)4;
		DataGridView4.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView4;
		location = new Point(3, 3);
		((Control)dataGridView).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Control;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.WindowText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = SystemColors.HighlightText;
		val3.WrapMode = (DataGridViewTriState)1;
		DataGridView4.RowHeadersDefaultCellStyle = val3;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidth = 38;
		val4.ForeColor = Color.FromArgb(0, 0, 192);
		val4.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val4.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView4.RowsDefaultCellStyle = val4;
		DataGridView4.RowTemplate.Height = 16;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)2;
		DataGridView4.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView2 = DataGridView4;
		size = new Size(614, 187);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView4).TabIndex = 145;
		val5.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn28).DefaultCellStyle = val5;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn28).Name = "DataGridViewTextBoxColumn28";
		DataGridViewTextBoxColumn28.SortMode = (DataGridViewColumnSortMode)0;
		val6.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn29).DefaultCellStyle = val6;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Name = "DataGridViewTextBoxColumn29";
		DataGridViewTextBoxColumn29.SortMode = (DataGridViewColumnSortMode)0;
		val7.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn30).DefaultCellStyle = val7;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn30).Name = "DataGridViewTextBoxColumn30";
		DataGridViewTextBoxColumn30.SortMode = (DataGridViewColumnSortMode)0;
		val8.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn31).DefaultCellStyle = val8;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn31).Name = "DataGridViewTextBoxColumn31";
		DataGridViewTextBoxColumn31.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).HeaderText = "Dasa Year";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Name = "DataGridViewTextBoxColumn32";
		DataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Width = 150;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Name = "DataGridViewTextBoxColumn33";
		DataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Width = 150;
		val9.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn34).DefaultCellStyle = val9;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		val10.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn35).DefaultCellStyle = val10;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).Name = "DataGridViewTextBoxColumn35";
		val11.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn36).DefaultCellStyle = val11;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).HeaderText = "BHL";
		((DataGridViewColumn)DataGridViewTextBoxColumn36).Name = "DataGridViewTextBoxColumn36";
		val12.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn37).DefaultCellStyle = val12;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Name = "DataGridViewTextBoxColumn37";
		((Control)GroupBox1).Controls.Add((Control)(object)Button3);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTzHH);
		((Control)GroupBox1).Controls.Add((Control)(object)Button2);
		((Control)GroupBox1).Controls.Add((Control)(object)CmbYear);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbMonth);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbHH);
		((Control)GroupBox1).Controls.Add((Control)(object)Lang);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbMM);
		((Control)GroupBox1).Controls.Add((Control)(object)Button1);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbSS);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTzMM);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatNS);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatDeg);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTzPM);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatMin);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTcPM);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbday);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTcMM);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLonDeg);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTcHH);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLonMin);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLonSec);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLonEW);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatSec);
		((Control)GroupBox1).Dock = (DockStyle)5;
		GroupBox groupBox = GroupBox1;
		location = new Point(3, 3);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(654, 116);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 147;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Data Input";
		DataGridView11.AllowUserToAddRows = false;
		DataGridView11.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView11.BackgroundColor = SystemColors.ButtonHighlight;
		val13.Alignment = (DataGridViewContentAlignment)16;
		val13.BackColor = SystemColors.Control;
		val13.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val13.ForeColor = SystemColors.WindowText;
		val13.SelectionBackColor = SystemColors.Highlight;
		val13.SelectionForeColor = SystemColors.HighlightText;
		val13.WrapMode = (DataGridViewTriState)1;
		DataGridView11.ColumnHeadersDefaultCellStyle = val13;
		DataGridView11.ColumnHeadersHeight = 20;
		DataGridView11.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)DataGridViewTextBoxColumn44,
			(DataGridViewColumn)DataGridViewTextBoxColumn45,
			(DataGridViewColumn)DataGridViewTextBoxColumn46
		});
		val14.Alignment = (DataGridViewContentAlignment)16;
		val14.BackColor = SystemColors.Window;
		val14.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val14.ForeColor = SystemColors.ControlText;
		val14.SelectionBackColor = SystemColors.Highlight;
		val14.SelectionForeColor = SystemColors.HighlightText;
		val14.WrapMode = (DataGridViewTriState)2;
		DataGridView11.DefaultCellStyle = val14;
		((Control)DataGridView11).Dock = (DockStyle)5;
		DataGridView11.EditMode = (DataGridViewEditMode)4;
		DataGridView11.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView11;
		location = new Point(3, 3);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView11).Name = "DataGridView11";
		val15.Alignment = (DataGridViewContentAlignment)16;
		val15.BackColor = SystemColors.Control;
		val15.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val15.ForeColor = SystemColors.WindowText;
		val15.SelectionBackColor = SystemColors.Highlight;
		val15.SelectionForeColor = SystemColors.HighlightText;
		val15.WrapMode = (DataGridViewTriState)1;
		DataGridView11.RowHeadersDefaultCellStyle = val15;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.RowHeadersWidth = 38;
		val16.ForeColor = Color.FromArgb(0, 0, 192);
		val16.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val16.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView11.RowsDefaultCellStyle = val16;
		DataGridView11.RowTemplate.Height = 16;
		DataGridView11.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView11.ScrollBars = (ScrollBars)2;
		DataGridView11.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView4 = DataGridView11;
		size = new Size(321, 326);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView11).TabIndex = 148;
		((DataGridViewColumn)Column1).HeaderText = "Cusp";
		((DataGridViewColumn)Column1).Name = "Column1";
		Column1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Width = 90;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).Name = "DataGridViewTextBoxColumn44";
		DataGridViewTextBoxColumn44.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).Name = "DataGridViewTextBoxColumn45";
		DataGridViewTextBoxColumn45.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn46).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn46).HeaderText = "Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn46).Name = "DataGridViewTextBoxColumn46";
		DataGridViewTextBoxColumn46.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn46).Width = 130;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		val17.Alignment = (DataGridViewContentAlignment)16;
		val17.BackColor = SystemColors.Control;
		val17.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val17.ForeColor = SystemColors.WindowText;
		val17.SelectionBackColor = SystemColors.Highlight;
		val17.SelectionForeColor = SystemColors.HighlightText;
		val17.WrapMode = (DataGridViewTriState)1;
		DataGridView1.ColumnHeadersDefaultCellStyle = val17;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[10]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn13,
			(DataGridViewColumn)DataGridViewTextBoxColumn22,
			(DataGridViewColumn)DataGridViewTextBoxColumn23
		});
		val18.Alignment = (DataGridViewContentAlignment)16;
		val18.BackColor = SystemColors.Window;
		val18.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val18.ForeColor = SystemColors.ControlText;
		val18.SelectionBackColor = SystemColors.Highlight;
		val18.SelectionForeColor = SystemColors.HighlightText;
		val18.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val18;
		((Control)DataGridView1).Dock = (DockStyle)5;
		DataGridView1.EditMode = (DataGridViewEditMode)4;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView1;
		location = new Point(3, 196);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val19.Alignment = (DataGridViewContentAlignment)16;
		val19.BackColor = SystemColors.Control;
		val19.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val19.ForeColor = SystemColors.WindowText;
		val19.SelectionBackColor = SystemColors.Highlight;
		val19.SelectionForeColor = SystemColors.HighlightText;
		val19.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowHeadersDefaultCellStyle = val19;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 38;
		val20.ForeColor = Color.FromArgb(0, 0, 192);
		val20.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val20.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView1.RowsDefaultCellStyle = val20;
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)2;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView6 = DataGridView1;
		size = new Size(614, 225);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView1).TabIndex = 149;
		val21.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn1).DefaultCellStyle = val21;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		val22.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn2).DefaultCellStyle = val22;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		DataGridViewTextBoxColumn2.SortMode = (DataGridViewColumnSortMode)0;
		val23.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn3).DefaultCellStyle = val23;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		DataGridViewTextBoxColumn3.SortMode = (DataGridViewColumnSortMode)0;
		val24.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn4).DefaultCellStyle = val24;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		DataGridViewTextBoxColumn4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Dasa Year";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		DataGridViewTextBoxColumn5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 150;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		DataGridViewTextBoxColumn6.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 150;
		val25.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val25;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		val26.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn13).DefaultCellStyle = val26;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		val27.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn22).DefaultCellStyle = val27;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).HeaderText = "BHL";
		((DataGridViewColumn)DataGridViewTextBoxColumn22).Name = "DataGridViewTextBoxColumn22";
		val28.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn23).DefaultCellStyle = val28;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn23).Name = "DataGridViewTextBoxColumn23";
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
		val29.Alignment = (DataGridViewContentAlignment)16;
		val29.BackColor = SystemColors.Control;
		val29.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val29.ForeColor = SystemColors.WindowText;
		val29.SelectionBackColor = SystemColors.Highlight;
		val29.SelectionForeColor = SystemColors.HighlightText;
		val29.WrapMode = (DataGridViewTriState)1;
		DataGridView2.ColumnHeadersDefaultCellStyle = val29;
		DataGridView2.ColumnHeadersHeight = 20;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[10]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)DataGridViewTextBoxColumn10,
			(DataGridViewColumn)DataGridViewTextBoxColumn11,
			(DataGridViewColumn)DataGridViewTextBoxColumn12,
			(DataGridViewColumn)DataGridViewTextBoxColumn14,
			(DataGridViewColumn)DataGridViewTextBoxColumn24,
			(DataGridViewColumn)DataGridViewTextBoxColumn25,
			(DataGridViewColumn)DataGridViewTextBoxColumn26,
			(DataGridViewColumn)DataGridViewTextBoxColumn27
		});
		val30.Alignment = (DataGridViewContentAlignment)16;
		val30.BackColor = SystemColors.Window;
		val30.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val30.ForeColor = SystemColors.ControlText;
		val30.SelectionBackColor = SystemColors.Highlight;
		val30.SelectionForeColor = SystemColors.HighlightText;
		val30.WrapMode = (DataGridViewTriState)2;
		DataGridView2.DefaultCellStyle = val30;
		((Control)DataGridView2).Dock = (DockStyle)5;
		DataGridView2.EditMode = (DataGridViewEditMode)4;
		DataGridView2.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView7 = DataGridView2;
		location = new Point(3, 427);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		val31.Alignment = (DataGridViewContentAlignment)16;
		val31.BackColor = SystemColors.Control;
		val31.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val31.ForeColor = SystemColors.WindowText;
		val31.SelectionBackColor = SystemColors.Highlight;
		val31.SelectionForeColor = SystemColors.HighlightText;
		val31.WrapMode = (DataGridViewTriState)1;
		DataGridView2.RowHeadersDefaultCellStyle = val31;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.RowHeadersWidth = 38;
		val32.ForeColor = Color.FromArgb(0, 0, 192);
		val32.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val32.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView2.RowsDefaultCellStyle = val32;
		DataGridView2.RowTemplate.Height = 16;
		DataGridView2.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView2.ScrollBars = (ScrollBars)2;
		DataGridView2.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView8 = DataGridView2;
		size = new Size(614, 165);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView2).TabIndex = 150;
		val33.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn8).DefaultCellStyle = val33;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		val34.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn9).DefaultCellStyle = val34;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		DataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		val35.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn10).DefaultCellStyle = val35;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		DataGridViewTextBoxColumn10.SortMode = (DataGridViewColumnSortMode)0;
		val36.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn11).DefaultCellStyle = val36;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		DataGridViewTextBoxColumn11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "Dasa Year";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		DataGridViewTextBoxColumn12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Width = 150;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		DataGridViewTextBoxColumn14.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Width = 150;
		val37.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn24).DefaultCellStyle = val37;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn24).Name = "DataGridViewTextBoxColumn24";
		val38.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn25).DefaultCellStyle = val38;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Name = "DataGridViewTextBoxColumn25";
		val39.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn26).DefaultCellStyle = val39;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).HeaderText = "BHL";
		((DataGridViewColumn)DataGridViewTextBoxColumn26).Name = "DataGridViewTextBoxColumn26";
		val40.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn27).DefaultCellStyle = val40;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn27).Name = "DataGridViewTextBoxColumn27";
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView3.BackgroundColor = SystemColors.ButtonHighlight;
		val41.Alignment = (DataGridViewContentAlignment)16;
		val41.BackColor = SystemColors.Control;
		val41.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val41.ForeColor = SystemColors.WindowText;
		val41.SelectionBackColor = SystemColors.Highlight;
		val41.SelectionForeColor = SystemColors.HighlightText;
		val41.WrapMode = (DataGridViewTriState)1;
		DataGridView3.ColumnHeadersDefaultCellStyle = val41;
		DataGridView3.ColumnHeadersHeight = 20;
		DataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn15,
			(DataGridViewColumn)DataGridViewTextBoxColumn16,
			(DataGridViewColumn)DataGridViewTextBoxColumn17,
			(DataGridViewColumn)DataGridViewTextBoxColumn18,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)DataGridViewTextBoxColumn19,
			(DataGridViewColumn)DataGridViewTextBoxColumn20,
			(DataGridViewColumn)DataGridViewTextBoxColumn21,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn39,
			(DataGridViewColumn)DataGridViewTextBoxColumn40
		});
		val42.Alignment = (DataGridViewContentAlignment)16;
		val42.BackColor = SystemColors.Window;
		val42.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val42.ForeColor = SystemColors.ControlText;
		val42.SelectionBackColor = SystemColors.Highlight;
		val42.SelectionForeColor = SystemColors.HighlightText;
		val42.WrapMode = (DataGridViewTriState)2;
		DataGridView3.DefaultCellStyle = val42;
		((Control)DataGridView3).Dock = (DockStyle)5;
		DataGridView3.EditMode = (DataGridViewEditMode)4;
		DataGridView3.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView9 = DataGridView3;
		location = new Point(3, 598);
		((Control)dataGridView9).Location = location;
		((Control)DataGridView3).Name = "DataGridView3";
		val43.Alignment = (DataGridViewContentAlignment)16;
		val43.BackColor = SystemColors.Control;
		val43.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val43.ForeColor = SystemColors.WindowText;
		val43.SelectionBackColor = SystemColors.Highlight;
		val43.SelectionForeColor = SystemColors.HighlightText;
		val43.WrapMode = (DataGridViewTriState)1;
		DataGridView3.RowHeadersDefaultCellStyle = val43;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.RowHeadersWidth = 38;
		val44.ForeColor = Color.FromArgb(0, 0, 192);
		val44.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val44.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView3.RowsDefaultCellStyle = val44;
		DataGridView3.RowTemplate.Height = 16;
		DataGridView3.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView3.ScrollBars = (ScrollBars)2;
		DataGridView3.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView10 = DataGridView3;
		size = new Size(614, 154);
		((Control)dataGridView10).Size = size;
		((Control)DataGridView3).TabIndex = 151;
		val45.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn15).DefaultCellStyle = val45;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		DataGridViewTextBoxColumn15.SortMode = (DataGridViewColumnSortMode)0;
		val46.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn16).DefaultCellStyle = val46;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		DataGridViewTextBoxColumn16.SortMode = (DataGridViewColumnSortMode)0;
		val47.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn17).DefaultCellStyle = val47;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		DataGridViewTextBoxColumn17.SortMode = (DataGridViewColumnSortMode)0;
		val48.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn18).DefaultCellStyle = val48;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		DataGridViewTextBoxColumn18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val49.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)Column2).DefaultCellStyle = val49;
		((DataGridViewColumn)Column2).HeaderText = "SSSL";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "Dasa Year";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		DataGridViewTextBoxColumn19.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Width = 130;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "Date & Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		DataGridViewTextBoxColumn20.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Width = 130;
		val50.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn21).DefaultCellStyle = val50;
		((DataGridViewColumn)DataGridViewTextBoxColumn21).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn21).Name = "DataGridViewTextBoxColumn21";
		val51.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn38).DefaultCellStyle = val51;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Name = "DataGridViewTextBoxColumn38";
		val52.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn39).DefaultCellStyle = val52;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).HeaderText = "BHL";
		((DataGridViewColumn)DataGridViewTextBoxColumn39).Name = "DataGridViewTextBoxColumn39";
		val53.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn40).DefaultCellStyle = val53;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView7.BackgroundColor = SystemColors.ButtonHighlight;
		val54.Alignment = (DataGridViewContentAlignment)16;
		val54.BackColor = SystemColors.Control;
		val54.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val54.ForeColor = SystemColors.WindowText;
		val54.SelectionBackColor = SystemColors.Highlight;
		val54.SelectionForeColor = SystemColors.HighlightText;
		val54.WrapMode = (DataGridViewTriState)1;
		DataGridView7.ColumnHeadersDefaultCellStyle = val54;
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
		val55.Alignment = (DataGridViewContentAlignment)16;
		val55.BackColor = SystemColors.Window;
		val55.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val55.ForeColor = SystemColors.ControlText;
		val55.SelectionBackColor = SystemColors.Highlight;
		val55.SelectionForeColor = SystemColors.HighlightText;
		val55.WrapMode = (DataGridViewTriState)2;
		DataGridView7.DefaultCellStyle = val55;
		((Control)DataGridView7).Dock = (DockStyle)5;
		DataGridView7.EditMode = (DataGridViewEditMode)4;
		DataGridView7.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView11 = DataGridView7;
		location = new Point(330, 3);
		((Control)dataGridView11).Location = location;
		((Control)DataGridView7).Name = "DataGridView7";
		val56.Alignment = (DataGridViewContentAlignment)16;
		val56.BackColor = SystemColors.Control;
		val56.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val56.ForeColor = SystemColors.WindowText;
		val56.SelectionBackColor = SystemColors.Highlight;
		val56.SelectionForeColor = SystemColors.HighlightText;
		val56.WrapMode = (DataGridViewTriState)1;
		DataGridView7.RowHeadersDefaultCellStyle = val56;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.RowHeadersWidth = 38;
		val57.ForeColor = Color.FromArgb(0, 0, 192);
		val57.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val57.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView7.RowsDefaultCellStyle = val57;
		DataGridView7.RowTemplate.Height = 16;
		DataGridView7.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView7.ScrollBars = (ScrollBars)2;
		DataGridView7.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView12 = DataGridView7;
		size = new Size(321, 326);
		((Control)dataGridView12).Size = size;
		((Control)DataGridView7).TabIndex = 152;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).HeaderText = "Plants";
		((DataGridViewColumn)DataGridViewTextBoxColumn53).Name = "DataGridViewTextBoxColumn53";
		DataGridViewTextBoxColumn53.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn54).Name = "DataGridViewTextBoxColumn54";
		DataGridViewTextBoxColumn54.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).Width = 90;
		((DataGridViewColumn)DataGridViewTextBoxColumn55).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn55).Name = "DataGridViewTextBoxColumn55";
		DataGridViewTextBoxColumn55.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn56).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn56).Name = "DataGridViewTextBoxColumn56";
		DataGridViewTextBoxColumn56.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn57).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn57).Name = "DataGridViewTextBoxColumn57";
		DataGridViewTextBoxColumn57.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn58).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn58).Name = "DataGridViewTextBoxColumn58";
		DataGridViewTextBoxColumn58.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView5.BackgroundColor = SystemColors.ButtonHighlight;
		val58.Alignment = (DataGridViewContentAlignment)16;
		val58.BackColor = SystemColors.Control;
		val58.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val58.ForeColor = SystemColors.WindowText;
		val58.SelectionBackColor = SystemColors.Highlight;
		val58.SelectionForeColor = SystemColors.HighlightText;
		val58.WrapMode = (DataGridViewTriState)1;
		DataGridView5.ColumnHeadersDefaultCellStyle = val58;
		DataGridView5.ColumnHeadersHeight = 20;
		DataGridView5.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn47,
			(DataGridViewColumn)DataGridViewTextBoxColumn48,
			(DataGridViewColumn)DataGridViewTextBoxColumn49,
			(DataGridViewColumn)DataGridViewTextBoxColumn50,
			(DataGridViewColumn)DataGridViewTextBoxColumn51,
			(DataGridViewColumn)DataGridViewTextBoxColumn52
		});
		val59.Alignment = (DataGridViewContentAlignment)16;
		val59.BackColor = SystemColors.Window;
		val59.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val59.ForeColor = SystemColors.ControlText;
		val59.SelectionBackColor = SystemColors.Highlight;
		val59.SelectionForeColor = SystemColors.HighlightText;
		val59.WrapMode = (DataGridViewTriState)2;
		DataGridView5.DefaultCellStyle = val59;
		((Control)DataGridView5).Dock = (DockStyle)5;
		DataGridView5.EditMode = (DataGridViewEditMode)4;
		DataGridView5.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView13 = DataGridView5;
		location = new Point(464, 3);
		((Control)dataGridView13).Location = location;
		((Control)DataGridView5).Name = "DataGridView5";
		val60.Alignment = (DataGridViewContentAlignment)16;
		val60.BackColor = SystemColors.Control;
		val60.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val60.ForeColor = SystemColors.WindowText;
		val60.SelectionBackColor = SystemColors.Highlight;
		val60.SelectionForeColor = SystemColors.HighlightText;
		val60.WrapMode = (DataGridViewTriState)1;
		DataGridView5.RowHeadersDefaultCellStyle = val60;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.RowHeadersWidth = 38;
		val61.ForeColor = Color.FromArgb(0, 0, 192);
		val61.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val61.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView5.RowsDefaultCellStyle = val61;
		DataGridView5.RowTemplate.Height = 16;
		DataGridView5.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView5.ScrollBars = (ScrollBars)2;
		DataGridView5.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView14 = DataGridView5;
		size = new Size(187, 283);
		((Control)dataGridView14).Size = size;
		((Control)DataGridView5).TabIndex = 155;
		((DataGridViewColumn)DataGridViewTextBoxColumn47).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn47).HeaderText = "Pla";
		((DataGridViewColumn)DataGridViewTextBoxColumn47).Name = "DataGridViewTextBoxColumn47";
		DataGridViewTextBoxColumn47.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn47).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Name = "DataGridViewTextBoxColumn48";
		DataGridViewTextBoxColumn48.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Name = "DataGridViewTextBoxColumn49";
		DataGridViewTextBoxColumn49.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Name = "DataGridViewTextBoxColumn50";
		DataGridViewTextBoxColumn50.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Name = "DataGridViewTextBoxColumn51";
		DataGridViewTextBoxColumn51.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).HeaderText = "Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Name = "DataGridViewTextBoxColumn52";
		DataGridViewTextBoxColumn52.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Width = 40;
		DataGridView6.BackgroundColor = SystemColors.ButtonHighlight;
		val62.Alignment = (DataGridViewContentAlignment)16;
		val62.BackColor = SystemColors.Control;
		val62.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val62.ForeColor = SystemColors.WindowText;
		val62.SelectionBackColor = SystemColors.Highlight;
		val62.SelectionForeColor = SystemColors.HighlightText;
		val62.WrapMode = (DataGridViewTriState)1;
		DataGridView6.ColumnHeadersDefaultCellStyle = val62;
		DataGridView6.ColumnHeadersHeight = 20;
		DataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn59,
			(DataGridViewColumn)DataGridViewTextBoxColumn60,
			(DataGridViewColumn)DataGridViewTextBoxColumn61,
			(DataGridViewColumn)DataGridViewTextBoxColumn62,
			(DataGridViewColumn)DataGridViewTextBoxColumn63,
			(DataGridViewColumn)DataGridViewTextBoxColumn64
		});
		val63.Alignment = (DataGridViewContentAlignment)16;
		val63.BackColor = SystemColors.Window;
		val63.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val63.ForeColor = SystemColors.ControlText;
		val63.SelectionBackColor = SystemColors.Highlight;
		val63.SelectionForeColor = SystemColors.HighlightText;
		val63.WrapMode = (DataGridViewTriState)2;
		DataGridView6.DefaultCellStyle = val63;
		((Control)DataGridView6).Dock = (DockStyle)5;
		DataGridView6.EditMode = (DataGridViewEditMode)4;
		DataGridView6.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView15 = DataGridView6;
		location = new Point(229, 3);
		((Control)dataGridView15).Location = location;
		((Control)DataGridView6).Name = "DataGridView6";
		val64.Alignment = (DataGridViewContentAlignment)16;
		val64.BackColor = SystemColors.Control;
		val64.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val64.ForeColor = SystemColors.WindowText;
		val64.SelectionBackColor = SystemColors.Highlight;
		val64.SelectionForeColor = SystemColors.HighlightText;
		val64.WrapMode = (DataGridViewTriState)1;
		DataGridView6.RowHeadersDefaultCellStyle = val64;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.RowHeadersWidth = 38;
		val65.ForeColor = Color.FromArgb(0, 0, 192);
		val65.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val65.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView6.RowsDefaultCellStyle = val65;
		DataGridView6.RowTemplate.Height = 16;
		DataGridView6.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView6.ScrollBars = (ScrollBars)2;
		DataGridView6.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView16 = DataGridView6;
		size = new Size(229, 283);
		((Control)dataGridView16).Size = size;
		((Control)DataGridView6).TabIndex = 154;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).HeaderText = "Pla";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Name = "DataGridViewTextBoxColumn59";
		DataGridViewTextBoxColumn59.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Name = "DataGridViewTextBoxColumn60";
		DataGridViewTextBoxColumn60.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn61).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn61).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn61).Name = "DataGridViewTextBoxColumn61";
		DataGridViewTextBoxColumn61.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn61).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn62).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn62).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn62).Name = "DataGridViewTextBoxColumn62";
		DataGridViewTextBoxColumn62.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn62).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn63).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn63).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn63).Name = "DataGridViewTextBoxColumn63";
		DataGridViewTextBoxColumn63.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn63).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn64).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn64).HeaderText = "Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn64).Name = "DataGridViewTextBoxColumn64";
		DataGridViewTextBoxColumn64.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn64).Width = 40;
		DataGridView8.BackgroundColor = SystemColors.ButtonHighlight;
		val66.Alignment = (DataGridViewContentAlignment)16;
		val66.BackColor = SystemColors.Control;
		val66.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val66.ForeColor = SystemColors.WindowText;
		val66.SelectionBackColor = SystemColors.Highlight;
		val66.SelectionForeColor = SystemColors.HighlightText;
		val66.WrapMode = (DataGridViewTriState)1;
		DataGridView8.ColumnHeadersDefaultCellStyle = val66;
		DataGridView8.ColumnHeadersHeight = 20;
		DataGridView8.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn65,
			(DataGridViewColumn)DataGridViewTextBoxColumn66,
			(DataGridViewColumn)DataGridViewTextBoxColumn67,
			(DataGridViewColumn)DataGridViewTextBoxColumn68,
			(DataGridViewColumn)DataGridViewTextBoxColumn69,
			(DataGridViewColumn)DataGridViewTextBoxColumn70
		});
		val67.Alignment = (DataGridViewContentAlignment)16;
		val67.BackColor = SystemColors.Window;
		val67.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val67.ForeColor = SystemColors.ControlText;
		val67.SelectionBackColor = SystemColors.Highlight;
		val67.SelectionForeColor = SystemColors.HighlightText;
		val67.WrapMode = (DataGridViewTriState)2;
		DataGridView8.DefaultCellStyle = val67;
		((Control)DataGridView8).Dock = (DockStyle)5;
		DataGridView8.EditMode = (DataGridViewEditMode)4;
		DataGridView8.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView17 = DataGridView8;
		location = new Point(3, 3);
		((Control)dataGridView17).Location = location;
		((Control)DataGridView8).Name = "DataGridView8";
		val68.Alignment = (DataGridViewContentAlignment)16;
		val68.BackColor = SystemColors.Control;
		val68.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val68.ForeColor = SystemColors.WindowText;
		val68.SelectionBackColor = SystemColors.Highlight;
		val68.SelectionForeColor = SystemColors.HighlightText;
		val68.WrapMode = (DataGridViewTriState)1;
		DataGridView8.RowHeadersDefaultCellStyle = val68;
		DataGridView8.RowHeadersVisible = false;
		DataGridView8.RowHeadersWidth = 38;
		val69.ForeColor = Color.FromArgb(0, 0, 192);
		val69.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val69.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView8.RowsDefaultCellStyle = val69;
		DataGridView8.RowTemplate.Height = 16;
		DataGridView8.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView8.ScrollBars = (ScrollBars)2;
		DataGridView8.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView18 = DataGridView8;
		size = new Size(220, 283);
		((Control)dataGridView18).Size = size;
		((Control)DataGridView8).TabIndex = 153;
		((DataGridViewColumn)DataGridViewTextBoxColumn65).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn65).FillWeight = 106.599f;
		((DataGridViewColumn)DataGridViewTextBoxColumn65).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn65).Name = "DataGridViewTextBoxColumn65";
		DataGridViewTextBoxColumn65.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn65).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn66).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn66).FillWeight = 137.0558f;
		((DataGridViewColumn)DataGridViewTextBoxColumn66).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn66).Name = "DataGridViewTextBoxColumn66";
		DataGridViewTextBoxColumn66.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn66).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn67).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn67).FillWeight = 128.5782f;
		((DataGridViewColumn)DataGridViewTextBoxColumn67).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn67).Name = "DataGridViewTextBoxColumn67";
		DataGridViewTextBoxColumn67.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn67).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn68).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn68).FillWeight = 75.92234f;
		((DataGridViewColumn)DataGridViewTextBoxColumn68).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn68).Name = "DataGridViewTextBoxColumn68";
		DataGridViewTextBoxColumn68.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn68).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn69).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn69).FillWeight = 107.1845f;
		((DataGridViewColumn)DataGridViewTextBoxColumn69).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn69).Name = "DataGridViewTextBoxColumn69";
		DataGridViewTextBoxColumn69.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn69).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn70).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn70).FillWeight = 44.66019f;
		((DataGridViewColumn)DataGridViewTextBoxColumn70).HeaderText = "Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn70).Name = "DataGridViewTextBoxColumn70";
		DataGridViewTextBoxColumn70.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn70).Width = 40;
		((ButtonBase)Button2).BackColor = SystemColors.GradientActiveCaption;
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		((Control)Button2).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button2).ForeColor = Color.Black;
		Button button3 = Button2;
		location = new Point(422, 61);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(94, 31);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 156;
		((ButtonBase)Button2).Text = "Tranist";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		((ButtonBase)Button3).BackColor = Color.FromArgb(255, 192, 255);
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		((Control)Button3).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button3).ForeColor = Color.Black;
		Button button5 = Button3;
		location = new Point(539, 23);
		((Control)button5).Location = location;
		((Control)Button3).Name = "Button3";
		Button button6 = Button3;
		size = new Size(94, 31);
		((Control)button6).Size = size;
		((Control)Button3).TabIndex = 157;
		((ButtonBase)Button3).Text = "Soo Chart";
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		TableLayoutPanel1.ColumnCount = 2;
		TableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)1, 666f));
		TableLayoutPanel1.Controls.Add((Control)(object)TableLayoutPanel2, 0, 0);
		TableLayoutPanel1.Controls.Add((Control)(object)TableLayoutPanel3, 1, 0);
		((Control)TableLayoutPanel1).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel = TableLayoutPanel1;
		location = new Point(0, 0);
		((Control)tableLayoutPanel).Location = location;
		((Control)TableLayoutPanel1).Name = "TableLayoutPanel1";
		TableLayoutPanel1.RowCount = 1;
		TableLayoutPanel1.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel tableLayoutPanel2 = TableLayoutPanel1;
		size = new Size(1292, 761);
		((Control)tableLayoutPanel2).Size = size;
		((Control)TableLayoutPanel1).TabIndex = 156;
		TableLayoutPanel2.ColumnCount = 1;
		TableLayoutPanel2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView3, 0, 3);
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView1, 0, 1);
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView4, 0, 0);
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView2, 0, 2);
		((Control)TableLayoutPanel2).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel3 = TableLayoutPanel2;
		location = new Point(3, 3);
		((Control)tableLayoutPanel3).Location = location;
		((Control)TableLayoutPanel2).Name = "TableLayoutPanel2";
		TableLayoutPanel2.RowCount = 4;
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)2, 45.51887f));
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)2, 54.48113f));
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)1, 171f));
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)1, 159f));
		TableLayoutPanel tableLayoutPanel4 = TableLayoutPanel2;
		size = new Size(620, 755);
		((Control)tableLayoutPanel4).Size = size;
		((Control)TableLayoutPanel2).TabIndex = 0;
		TableLayoutPanel3.ColumnCount = 1;
		TableLayoutPanel3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel3.Controls.Add((Control)(object)GroupBox1, 0, 0);
		TableLayoutPanel3.Controls.Add((Control)(object)TableLayoutPanel4, 0, 1);
		TableLayoutPanel3.Controls.Add((Control)(object)TableLayoutPanel5, 0, 2);
		((Control)TableLayoutPanel3).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel5 = TableLayoutPanel3;
		location = new Point(629, 3);
		((Control)tableLayoutPanel5).Location = location;
		((Control)TableLayoutPanel3).Name = "TableLayoutPanel3";
		TableLayoutPanel3.RowCount = 3;
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)2, 26.52174f));
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)2, 73.47826f));
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)1, 294f));
		TableLayoutPanel tableLayoutPanel6 = TableLayoutPanel3;
		size = new Size(660, 755);
		((Control)tableLayoutPanel6).Size = size;
		((Control)TableLayoutPanel3).TabIndex = 1;
		TableLayoutPanel4.ColumnCount = 2;
		TableLayoutPanel4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel4.Controls.Add((Control)(object)DataGridView11, 0, 0);
		TableLayoutPanel4.Controls.Add((Control)(object)DataGridView7, 1, 0);
		((Control)TableLayoutPanel4).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel7 = TableLayoutPanel4;
		location = new Point(3, 125);
		((Control)tableLayoutPanel7).Location = location;
		((Control)TableLayoutPanel4).Name = "TableLayoutPanel4";
		TableLayoutPanel4.RowCount = 1;
		TableLayoutPanel4.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel tableLayoutPanel8 = TableLayoutPanel4;
		size = new Size(654, 332);
		((Control)tableLayoutPanel8).Size = size;
		((Control)TableLayoutPanel4).TabIndex = 148;
		TableLayoutPanel5.ColumnCount = 3;
		TableLayoutPanel5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 49.02386f));
		TableLayoutPanel5.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50.97614f));
		TableLayoutPanel5.ColumnStyles.Add(new ColumnStyle((SizeType)1, 192f));
		TableLayoutPanel5.Controls.Add((Control)(object)DataGridView5, 2, 0);
		TableLayoutPanel5.Controls.Add((Control)(object)DataGridView6, 1, 0);
		TableLayoutPanel5.Controls.Add((Control)(object)DataGridView8, 0, 0);
		((Control)TableLayoutPanel5).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel9 = TableLayoutPanel5;
		location = new Point(3, 463);
		((Control)tableLayoutPanel9).Location = location;
		((Control)TableLayoutPanel5).Name = "TableLayoutPanel5";
		TableLayoutPanel5.RowCount = 1;
		TableLayoutPanel5.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel tableLayoutPanel10 = TableLayoutPanel5;
		size = new Size(654, 289);
		((Control)tableLayoutPanel10).Size = size;
		((Control)TableLayoutPanel5).TabIndex = 149;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1292, 761);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)TableLayoutPanel1);
		((Control)this).Name = "FrmLagnaDasaNew";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Baskara Lagna Dasa";
		((Form)this).WindowState = (FormWindowState)2;
		((ISupportInitialize)DataGridView4).EndInit();
		((Control)GroupBox1).ResumeLayout(false);
		((ISupportInitialize)DataGridView11).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)DataGridView3).EndInit();
		((ISupportInitialize)DataGridView7).EndInit();
		((ISupportInitialize)DataGridView5).EndInit();
		((ISupportInitialize)DataGridView6).EndInit();
		((ISupportInitialize)DataGridView8).EndInit();
		((Control)TableLayoutPanel1).ResumeLayout(false);
		((Control)TableLayoutPanel2).ResumeLayout(false);
		((Control)TableLayoutPanel3).ResumeLayout(false);
		((Control)TableLayoutPanel4).ResumeLayout(false);
		((Control)TableLayoutPanel5).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (MyProject.Forms.FrmMain.mDasL.Length == 0)
		{
			Interaction.MsgBox((object)"Pl Run Main chart", (MsgBoxStyle)0, (object)null);
			return;
		}
		InitializeAll();
		((Control)this).Cursor = Cursors.WaitCursor;
		panchangam_single_new();
		((Control)this).Cursor = Cursors.Default;
	}

	private object GetLatValue()
	{
		double geoCentricLat = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
		geoCentricLat = ModFunc.kp_GeoCorr(geoCentricLat);
		if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
		{
			geoCentricLat *= -1.0;
		}
		return geoCentricLat;
	}

	private object GetLonValue()
	{
		double num = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
		if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
		{
			num *= -1.0;
		}
		return num;
	}

	private double GetGmtValue()
	{
		double num = Conversions.ToDouble(cmbTcHH.Text) + Conversions.ToDouble(cmbTcMM.Text) / 60.0;
		if (Operators.CompareString(cmbTcPM.Text, "-", false) == 0)
		{
			num *= -1.0;
		}
		return num;
	}

	private void InitializeAll()
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		DataGridView4.Rows.Clear();
		DataGridView1.Rows.Clear();
		DataGridView2.Rows.Clear();
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
		}
	}

	private void panchangam_single()
	{
		int iDay = Conversions.ToInteger(cmbday.Text);
		int iMonth = Conversions.ToInteger(cmbMonth.Text);
		int iYear = Conversions.ToInteger(CmbYear.Text);
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		double ihour = (double)num + (double)num2 / 60.0 + (double)num3 / 3600.0;
		double num4 = Module1.swe_julday(iYear, iMonth, iDay, ihour, 1);
		int num5 = 0;
		checked
		{
			int num11;
			int num12;
			do
			{
				double num6 = ModFunc.KB_Ayanamsa(num4);
				double posVal = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computePlanetPosition(num4, 1) - num6);
				double posVal2 = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computePlanetPosition(num4 - 1.0, 1) - num6);
				int num7 = ModFunc.kp_StarInt(posVal);
				int num8 = ModFunc.kp_StarInt(posVal);
				int num9 = ModFunc.kp_StarInt(posVal2);
				if (num8 == num9)
				{
					num7++;
					num4 += 1.0;
				}
				else if (num8 - num9 > 1)
				{
					num7 = num8 + 1;
					num4 += 0.5;
				}
				if (num7 > 26)
				{
					num7 = 0;
				}
				double xvale = (double)num7 * 13.333333333333334;
				double num10 = Conversions.ToDouble(Baskaracalc.GetNakLogRangeInterpolution(num4, 1, xvale));
				NakshatraDuration[num5] = num10 + 0.0007;
				NakshatraInt[num5] = num7;
				double latVal = Conversions.ToDouble(GetLatValue());
				double lonVal = Conversions.ToDouble(GetLonValue());
				double posVal3 = Baskaracalc.computeLagna(NakshatraDuration[num5], latVal, lonVal) - num6;
				posVal = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computePlanetPosition(NakshatraDuration[num5], 1) - num6);
				if (num5 <= 8)
				{
					DataGridView4.Rows.Add(new object[10]
					{
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
						"",
						ModFunc.kp_RevJdayWithTime(NakshatraDuration[num5] + 11.0 / 48.0),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal3, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal3, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal3, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal3, isSubSub: true)), 0.0)
					});
				}
				num4 += 1.0;
				num5++;
				num11 = num5;
				num12 = 8;
			}
			while (num11 <= num12);
			int num13 = DataGridView4.Rows.Count - 1;
			int num14 = 0;
			while (true)
			{
				int num15 = num14;
				num12 = num13;
				if (num15 > num12)
				{
					break;
				}
				string text = Conversions.ToString(DataGridView4.Rows[num14].Cells[1].Value);
				int num16 = 0;
				int num17;
				do
				{
					string text2 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num16]];
					if (Operators.CompareString(text, text2, false) == 0)
					{
						DataGridView4.Rows[num14].Cells[4].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.mDas[num16]);
					}
					num16++;
					num17 = num16;
					num12 = 8;
				}
				while (num17 <= num12);
				num14++;
			}
		}
	}

	private void panchangam_single_new()
	{
		double[] array = new double[21];
		int num = 0;
		string text = "";
		int[] array2 = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num2 = Conversions.ToInteger(cmbday.Text);
		int iMonth = Conversions.ToInteger(cmbMonth.Text);
		int iYear = Conversions.ToInteger(CmbYear.Text);
		double[] array3 = new double[6];
		string serr = "";
		double num3 = 0.0;
		int num4 = 0;
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		string[] array6 = new string[41];
		int num5 = 5;
		int num6 = 30;
		int num7 = 1;
		double ihour = (double)num5 + (double)num6 / 60.0 + (double)num7 / 3600.0;
		int num8 = 0;
		checked
		{
			int num17;
			int num15;
			do
			{
				double datevalbegin = Module1.swe_julday(iYear, iMonth, num2 + num8, ihour, 1) - 1.0;
				double num9 = ModFunc.KB_Ayanamsa(datevalbegin);
				int num10 = 0;
				int num16;
				do
				{
					int num11 = 0;
					int num14;
					do
					{
						ihour = (double)num10 + (double)num11 / 60.0 + (double)num7 / 3600.0;
						datevalbegin = Module1.swe_julday(iYear, iMonth, num2 + num8, ihour, 1) - 1.0;
						long num12 = Module1.swe_calc_ut(datevalbegin, 1, 256, ref array3[0], ref serr);
						double num13 = array3[0];
						num13 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num13 - num9));
						double latVal = Conversions.ToDouble(GetLatValue());
						double lonVal = Conversions.ToDouble(GetLonValue());
						if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num13, isDasa: false), 0.0), false) != 0)
						{
							NakshatraDuration[num] = datevalbegin;
							NakshatraInt[num] = ModFunc.kp_StarInt(num13);
							double posVal = Baskaracalc.computeLagna(NakshatraDuration[num], latVal, lonVal) - num9;
							DataGridView4.Rows.Add(new object[10]
							{
								ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num13, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num13, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num13, isSubSub: false)), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num13, isSubSub: true)), 0.0),
								"",
								ModFunc.kp_RevJdayWithTime(NakshatraDuration[num] + 11.0 / 48.0),
								ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0)
							});
							num++;
						}
						text = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num13, isDasa: false), 0.0);
						num11++;
						num14 = num11;
						num15 = 60;
					}
					while (num14 <= num15);
					num10++;
					num16 = num10;
					num15 = 23;
				}
				while (num16 <= num15);
				num8++;
				num17 = num8;
				num15 = 8;
			}
			while (num17 <= num15);
			int num18 = 0;
			int num19;
			do
			{
				Mod_GlobalValuesvb.juldateGMT_G_1[num18] = array[num18];
				num18++;
				num19 = num18;
				num15 = 15;
			}
			while (num19 <= num15);
			int num20 = DataGridView4.Rows.Count - 1;
			int num21 = 0;
			while (true)
			{
				int num22 = num21;
				num15 = num20;
				if (num22 > num15)
				{
					break;
				}
				string text2 = Conversions.ToString(DataGridView4.Rows[num21].Cells[1].Value);
				int num11 = 0;
				int num23;
				do
				{
					string text3 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num11]];
					if (Operators.CompareString(text2, text3, false) == 0)
					{
						DataGridView4.Rows[num21].Cells[4].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.mDas[num11]);
					}
					num11++;
					num23 = num11;
					num15 = 8;
				}
				while (num23 <= num15);
				num21++;
			}
		}
	}

	private void DataGridView4_CellClick_1(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView1.Rows.Clear();
		int rowIndex = DataGridView4.CurrentCell.RowIndex;
		double num = NakshatraDuration[rowIndex];
		double posVal = (double)NakshatraInt[rowIndex] * 13.333333333333334;
		subLordTable = Baskaracalc.GetSubLord(posVal);
		double gmtValue = GetGmtValue();
		int num2 = 0;
		checked
		{
			int num5;
			int num6;
			do
			{
				double num3 = ModFunc.KB_Ayanamsa(num);
				double xvale = subLordTable[num2];
				double num4 = Conversions.ToDouble(Baskaracalc.GetNakLogRangeInterpolution(num, 1, xvale));
				SubDuration[num2] = num4 + 0.0007;
				double latVal = Conversions.ToDouble(GetLatValue());
				double lonVal = Conversions.ToDouble(GetLonValue());
				double posVal2 = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computeLagna(SubDuration[num2], latVal, lonVal) - num3);
				double posVal3 = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computePlanetPosition(SubDuration[num2], 1) - num3);
				if (num2 <= 8)
				{
					DataGridView1.Rows.Add(new object[10]
					{
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal3, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal3, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal3, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal3, isSubSub: true)), 0.0),
						"",
						ModFunc.kp_RevJdayWithTime(SubDuration[num2] + 11.0 / 48.0),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal2, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal2, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal2, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal2, isSubSub: true)), 0.0)
					});
				}
				num2++;
				num5 = num2;
				num6 = 8;
			}
			while (num5 <= num6);
			int num7 = DataGridView1.Rows.Count - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				string text = Conversions.ToString(DataGridView1.Rows[num8].Cells[1].Value);
				string text2 = Conversions.ToString(DataGridView1.Rows[num8].Cells[2].Value);
				int num10 = 0;
				int num13;
				do
				{
					string text3 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num10]];
					int num11 = 0;
					int num12;
					do
					{
						string text4 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num10, num11]];
						if ((Operators.CompareString(text, text3, false) == 0) & (Operators.CompareString(text2, text4, false) == 0))
						{
							DataGridView1.Rows[num8].Cells[4].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.bDas[num10, num11]);
						}
						num11++;
						num12 = num11;
						num6 = 8;
					}
					while (num12 <= num6);
					num10++;
					num13 = num10;
					num6 = 8;
				}
				while (num13 <= num6);
				num8++;
			}
		}
	}

	private void DataGridView1_CellClick_1(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView2.Rows.Clear();
		int rowIndex = DataGridView1.CurrentCell.RowIndex;
		double num = SubDuration[rowIndex];
		subsubLordTable = Baskaracalc.GetSubSub(subLordTable[rowIndex]);
		int num2 = 0;
		checked
		{
			int num5;
			int num6;
			do
			{
				double num3 = ModFunc.KB_Ayanamsa(num);
				double xvale = subsubLordTable[num2];
				double num4 = Conversions.ToDouble(Baskaracalc.GetNakLogRangeInterpolution(num, 1, xvale));
				subsubsubDuration[num2] = num4 + 0.0007;
				double latVal = Conversions.ToDouble(GetLatValue());
				double lonVal = Conversions.ToDouble(GetLonValue());
				double posVal = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computeLagna(subsubsubDuration[num2], latVal, lonVal) - num3);
				double posVal2 = ModHpFunc.hp_Rnd0To360v(Baskaracalc.computePlanetPosition(subsubsubDuration[num2], 1) - num3);
				DataGridView2.Rows.Add(new object[10]
				{
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal2, isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal2, isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal2, isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal2, isSubSub: true)), 0.0),
					"",
					ModFunc.kp_RevJdayWithTime(subsubsubDuration[num2] + 11.0 / 48.0),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0)
				});
				num2++;
				num5 = num2;
				num6 = 8;
			}
			while (num5 <= num6);
			int num7 = DataGridView2.Rows.Count - 1;
			int num8 = 0;
			while (true)
			{
				int num9 = num8;
				num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				string text = Conversions.ToString(DataGridView2.Rows[num8].Cells[1].Value);
				string text2 = Conversions.ToString(DataGridView2.Rows[num8].Cells[2].Value);
				string text3 = Conversions.ToString(DataGridView2.Rows[num8].Cells[3].Value);
				int num10 = 0;
				int num15;
				do
				{
					string text4 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num10]];
					int num11 = 0;
					int num14;
					do
					{
						string text5 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num10, num11]];
						int num12 = 0;
						int num13;
						do
						{
							string text6 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num10, num11, num12]];
							if ((Operators.CompareString(text, text4, false) == 0) & (Operators.CompareString(text2, text5, false) == 0) & (Operators.CompareString(text3, text6, false) == 0))
							{
								DataGridView2.Rows[num8].Cells[4].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.aDas[num10, num11, num12]);
							}
							num12++;
							num13 = num12;
							num6 = 8;
						}
						while (num13 <= num6);
						num11++;
						num14 = num11;
						num6 = 8;
					}
					while (num14 <= num6);
					num10++;
					num15 = num10;
					num6 = 8;
				}
				while (num15 <= num6);
				num8++;
			}
		}
	}

	private void DataGridView2_CellClick_1(object sender, DataGridViewCellEventArgs e)
	{
		SubSubChange();
	}

	private void SubSubChange()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(MyProject.Forms.frmClientInput.CmbLang.Text, "Tamil", false) == 0)
		{
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
		}
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView2.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = subsubsubDuration[rowIndex];
		checked
		{
			double num3 = subsubsubDuration[rowIndex + 1];
			if (num3 == 0.0)
			{
				num3 = num2 + 1.0;
			}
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
			double[] array2 = new double[13];
			double[] array3 = new double[12];
			double[] array4 = new double[10];
			int num14 = 1;
			int birthLongitudeDegee = GlobalVariables.BirthLongitudeDegee;
			int birthLongitudeMinute = GlobalVariables.BirthLongitudeMinute;
			string text2 = Strings.Trim(GlobalVariables.BirthLongitudeEastWest);
			int birthLatitudeDegee = GlobalVariables.BirthLatitudeDegee;
			int birthLatitudeMinute = GlobalVariables.BirthLatitudeMinute;
			string text3 = Strings.Trim(GlobalVariables.BirthLatitudeNorthSouth);
			bool flag = true;
			double num15 = (double)birthLatitudeDegee + (double)birthLatitudeMinute / 60.0;
			if (flag)
			{
				num15 = ModFunc.kp_GeoCorr(num15);
			}
			if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
			{
				num15 *= -1.0;
			}
			double num16 = (double)birthLongitudeDegee + (double)birthLongitudeMinute / 60.0;
			if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
			{
				num16 *= -1.0;
			}
			int num17 = 0;
			int num22;
			int num23;
			do
			{
				double ihour2 = (double)num8 + (double)(num10 + num17) / 60.0 + 0.0;
				num2 = Module1.swe_julday((int)num4, (int)num5, (int)num6, ihour2, 1);
				long num18 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
				long num19 = Module1.swe_houses(num2, num15, num16, 80, ref array2[0], ref array4[0]);
				double num20 = array[0];
				double num21 = ModFunc.KB_Ayanamsa(num2);
				array3[0] = ModHpFunc.hp_Rnd0To360v(array2[1] - num21);
				num20 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num20 - num21));
				if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num20)), 0.0), false) != 0)
				{
					string text4 = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num20, isDasa: false), 0.0);
					string text5 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num20, isSubSub: false)), 0.0);
					string text6 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num20, isSubSub: true)), 0.0);
					string text7 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num20)), 0.0);
					string text8 = ModFunc.kp_RevJdayWithTime(num2 + 11.0 / 48.0);
					DataGridView3.Rows.Add(new object[11]
					{
						num14,
						text4,
						text5,
						text6,
						text7,
						"",
						text8,
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: true)), 0.0)
					});
					juldateGMT_J[num12] = num2;
					num12++;
					num14++;
				}
				text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num20)), 0.0);
				if (unchecked(num2 > num3 + 0.001 || num12 > 9))
				{
					break;
				}
				num17++;
				num22 = num17;
				num23 = 2000;
			}
			while (num22 <= num23);
			int num24 = 0;
			int num25 = DataGridView3.Rows.Count - 1;
			int num26 = 0;
			while (true)
			{
				int num27 = num26;
				num23 = num25;
				if (num27 > num23)
				{
					break;
				}
				string text9 = Conversions.ToString(DataGridView3.Rows[num26].Cells[1].Value);
				string text10 = Conversions.ToString(DataGridView3.Rows[num26].Cells[2].Value);
				string text11 = Conversions.ToString(DataGridView3.Rows[num26].Cells[3].Value);
				string text12 = Conversions.ToString(DataGridView3.Rows[num26].Cells[4].Value);
				int num28 = 0;
				int num35;
				do
				{
					string text13 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num28]];
					int num29 = 0;
					int num34;
					do
					{
						string text14 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num28, num29]];
						int num30 = 0;
						int num33;
						do
						{
							string text15 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num28, num29, num30]];
							int num31 = 0;
							int num32;
							do
							{
								string text16 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.sDasL[num28, num29, num30, num31]];
								if ((Operators.CompareString(text9, text13, false) == 0) & (Operators.CompareString(text10, text14, false) == 0) & (Operators.CompareString(text11, text15, false) == 0) & (Operators.CompareString(text12, text16, false) == 0))
								{
									DataGridView3.Rows[num26].Cells[5].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.sDas[num28, num29, num30, num31]);
								}
								num31++;
								num32 = num31;
								num23 = 8;
							}
							while (num32 <= num23);
							num30++;
							num33 = num30;
							num23 = 8;
						}
						while (num33 <= num23);
						num29++;
						num34 = num29;
						num23 = 8;
					}
					while (num34 <= num23);
					num28++;
					num35 = num28;
					num23 = 8;
				}
				while (num35 <= num23);
				num26++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView11.Rows.Clear();
		int rowIndex = DataGridView3.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_J[rowIndex];
		checked
		{
			double num3 = juldateGMT_J[rowIndex + 1];
			double[] array = new double[13];
			double[] array2 = new double[12];
			double[] array3 = new double[10];
			string text = "";
			double num4 = 0.0;
			string jDSooDasaStart = Conversions.ToString(DataGridView3.Rows[rowIndex].Cells[5].Value);
			int rowIndex2 = DataGridView2.CurrentCell.RowIndex;
			int rowIndex3 = DataGridView1.CurrentCell.RowIndex;
			MyProject.Forms.frmLagnaTransitSoochma.JDSooStart = juldateGMT_J[rowIndex];
			if (DataGridView3.CurrentCell.RowIndex == 8)
			{
				if (DataGridView2.CurrentCell.RowIndex == 8)
				{
					text = Conversions.ToString(DataGridView1.Rows[rowIndex3 + 1].Cells[4].Value);
					num4 = SubDuration[rowIndex3 + 1];
				}
				else
				{
					text = Conversions.ToString(DataGridView2.Rows[rowIndex2 + 1].Cells[4].Value);
					num4 = SubSubDuration[rowIndex3 + 1];
				}
			}
			else
			{
				text = Conversions.ToString(DataGridView3.Rows[rowIndex + 1].Cells[5].Value);
				num4 = juldateGMT_J[rowIndex + 1];
			}
			MyProject.Forms.frmLagnaTransitSoochma.JDSooDasaStart = jDSooDasaStart;
			MyProject.Forms.frmLagnaTransitSoochma.JDSooDasaEnd = text;
			MyProject.Forms.frmLagnaTransitSoochma.JDSooEnd = juldateGMT_J[rowIndex + 1];
			long num5 = default(long);
			int iYear = (int)num5;
			long num6 = default(long);
			int iMonth = (int)num6;
			long num7 = default(long);
			int iDay = (int)num7;
			double ihour = default(double);
			Module1.swe_revjul(num2, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num7 = iDay;
			num6 = iMonth;
			num5 = iYear;
			DateTime dateTime = Conversions.ToDate(ModFunc.kp_RevJday_01(num2 + num / 24.0));
			cmbday.Text = Strings.Format((object)dateTime.Day, "00");
			cmbMonth.Text = Strings.Format((object)dateTime.Month, "00");
			CmbYear.Text = Strings.Format((object)dateTime.Year, "0000");
			ihour += num;
			object obj = Conversion.Int(ihour);
			object obj2 = Operators.MultiplyObject(Operators.SubtractObject((object)ihour, obj), (object)60);
			if (Operators.ConditionalCompareObjectGreater(obj, (object)23, false))
			{
				obj = Operators.SubtractObject(obj, (object)24);
			}
			int[] array4 = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
			double[] array5 = new double[12];
			double[] array6 = new double[12];
			double[] array7 = new double[6];
			string serr = Conversions.ToString(0);
			int iFlag = 256;
			double num8 = ModFunc.KB_Ayanamsa(num2);
			int num9 = 0;
			int num11;
			int num12;
			do
			{
				long num10 = Module1.swe_calc_ut(num2, array4[num9], iFlag, ref array7[0], ref serr);
				array5[0] = ModHpFunc.hp_Rnd0To360v(array7[0] - num8);
				array6[0] = array7[3];
				if (num9 == 8)
				{
					array5[num9] += 180.0;
				}
				array5[num9] = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array5[num9] - num8));
				DataGridView7.Rows.Add(new object[6]
				{
					ModFunc.kp_PlanetName(num9, array6[num9]),
					ModHpFunc.hp_FormalDegSh(array5[0]),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array5[0], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array5[0], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array5[0], isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array5[0], isSubSub: true)), 0.0)
				});
				num9++;
				num11 = num9;
				num12 = 8;
			}
			while (num11 <= num12);
			cmbHH.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj), "00");
			cmbMM.Text = Strings.Format(RuntimeHelpers.GetObjectValue(obj2), "00");
			cmbSS.Text = Strings.Format((object)0, "00");
			double num13 = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
			bool flag = default(bool);
			if (flag)
			{
				num13 = ModFunc.kp_GeoCorr(num13);
			}
			if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
			{
				num13 *= -1.0;
			}
			double num14 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
			if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
			{
				num14 *= -1.0;
			}
			long num15 = Module1.swe_houses(num2 - 1.0, num13, num14, 80, ref array[0], ref array3[0]);
			num8 = ModFunc.KB_Ayanamsa(num2);
			int num16 = 0;
			int num17;
			do
			{
				array2[num16] = ModHpFunc.hp_Rnd0To360v(array[num16 + 1] - num8);
				DataGridView11.Rows.Add(new object[7]
				{
					Strings.Format((object)(num16 + 1), "00"),
					ModHpFunc.hp_FormalDegSh(array2[num16]),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array2[num16], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array2[num16], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num16], isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num16], isSubSub: true)), 0.0),
					ModFunc.kp_RevJdayWithTime(num2 - 1.0 + num / 24.0)
				});
				num16++;
				num17 = num16;
				num12 = 11;
			}
			while (num17 <= num12);
			double num18 = juldateGMT_K[rowIndex];
			double num19 = juldateGMT_K[rowIndex + 1];
			object obj3 = num19 - num18;
			object obj4 = Operators.DivideObject((object)(num3 - num2), obj3);
			num13 = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
			if (flag)
			{
				num13 = ModFunc.kp_GeoCorr(num13);
			}
			if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
			{
				num13 *= -1.0;
			}
			num14 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
			if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
			{
				num14 *= -1.0;
			}
			int num20 = 0;
			object obj5 = num2;
			object obj6 = num18;
			object obj7 = default(object);
			object obj8 = default(object);
			if (!ForLoopControl.ForLoopInitObj(obj7, (object)0, obj3, (object)1, ref obj8, ref obj7))
			{
				return;
			}
			do
			{
				num15 = Module1.swe_houses(Conversions.ToDouble(obj5), num13, num14, 80, ref array[0], ref array3[0]);
				num8 = ModFunc.KB_Ayanamsa(Conversions.ToDouble(obj5));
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
				int num21 = 0;
				int num22;
				do
				{
					array2[num21] = ModHpFunc.hp_Rnd0To360v(array[num21 + 1] - num8);
					DataGridView11.Rows.Add(new object[7]
					{
						Strings.Format((object)(num21 + 1), "00"),
						ModHpFunc.hp_FormalDegSh(array2[num21]),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array2[num21], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array2[num21], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num21], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array2[num21], isSubSub: true)), 0.0),
						ModFunc.kp_RevJdayWithTime(Conversions.ToDouble(Operators.AddObject(obj5, (object)(num / 24.0))))
					});
					num21++;
					num22 = num21;
					num12 = 11;
				}
				while (num22 <= num12);
				obj5 = Operators.AddObject(obj5, obj4);
				obj6 = Operators.AddObject(obj6, (object)1.0);
			}
			while (ForLoopControl.ForNextCheckObj(obj7, obj8, ref obj7));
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
		DataGridView8.Rows.Clear();
		DataGridView6.Rows.Clear();
		DataGridView5.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 11, 11 };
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
										DataGridView8.Rows.Add(new object[5]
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
										DataGridView8.Rows.Add(new object[5]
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
									DataGridView8.Rows.Add(new object[6]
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
									DataGridView8.Rows.Add(new object[6]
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
										DataGridView6.Rows.Add(new object[5]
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
										DataGridView6.Rows.Add(new object[5]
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
									DataGridView6.Rows.Add(new object[6]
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
									DataGridView6.Rows.Add(new object[6]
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
										DataGridView5.Rows.Add(new object[5]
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
										DataGridView5.Rows.Add(new object[5]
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
									DataGridView5.Rows.Add(new object[6]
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
									DataGridView5.Rows.Add(new object[6]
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
		DataGridView8.Rows.Clear();
		DataGridView6.Rows.Clear();
		DataGridView5.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 11, 11 };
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
										DataGridView8.Rows.Add(new object[5]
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
										DataGridView8.Rows.Add(new object[5]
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
									DataGridView8.Rows.Add(new object[6]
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
									DataGridView8.Rows.Add(new object[6]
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
										DataGridView6.Rows.Add(new object[5]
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
										DataGridView6.Rows.Add(new object[5]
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
									DataGridView6.Rows.Add(new object[6]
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
									DataGridView6.Rows.Add(new object[6]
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
										DataGridView5.Rows.Add(new object[5]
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
										DataGridView5.Rows.Add(new object[5]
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
									DataGridView5.Rows.Add(new object[6]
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
									DataGridView5.Rows.Add(new object[6]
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
		DataGridView8.Rows.Clear();
		DataGridView5.Rows.Clear();
		DataGridView6.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 11, 11 };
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
										DataGridView8.Rows.Add(new object[5]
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
										DataGridView8.Rows.Add(new object[5]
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
									DataGridView8.Rows.Add(new object[6]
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
									DataGridView8.Rows.Add(new object[6]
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
										DataGridView6.Rows.Add(new object[5]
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
										DataGridView6.Rows.Add(new object[5]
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
									DataGridView6.Rows.Add(new object[6]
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
									DataGridView6.Rows.Add(new object[6]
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
		DataGridView8.Rows.Clear();
		DataGridView6.Rows.Clear();
		DataGridView5.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView8.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView6.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView5.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 11, 11 };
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
										DataGridView8.Rows.Add(new object[5]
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
										DataGridView8.Rows.Add(new object[5]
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
									DataGridView8.Rows.Add(new object[6]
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
									DataGridView8.Rows.Add(new object[6]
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

	private void FrmLagnaDasaNew_Load(object sender, EventArgs e)
	{
		cmbday.Text = MyProject.Forms.frmClientInput.TxtBirthDay.Text;
		cmbMonth.Text = MyProject.Forms.frmClientInput.TxtBirthMonth.Text;
		CmbYear.Text = MyProject.Forms.frmClientInput.TxtBirthYear.Text;
		cmbHH.Text = MyProject.Forms.frmClientInput.TxtBirthHour.Text;
		cmbMM.Text = MyProject.Forms.frmClientInput.TxtBirthMinute.Text;
		cmbSS.Text = MyProject.Forms.frmClientInput.TxtBirthSecond.Text;
		cmbLatDeg.Text = MyProject.Forms.frmClientInput.TxtLatDeg.Text;
		cmbLatMin.Text = MyProject.Forms.frmClientInput.TxtLatMin.Text;
		cmbLatSec.Text = MyProject.Forms.frmClientInput.TxtLatSec.Text;
		cmbLatNS.Text = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		cmbLonDeg.Text = MyProject.Forms.frmClientInput.TxtLonDeg.Text;
		cmbLonMin.Text = MyProject.Forms.frmClientInput.TxtLonMin.Text;
		cmbLonSec.Text = MyProject.Forms.frmClientInput.TxtLonSec.Text;
		cmbLonEW.Text = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		cmbTzPM.Text = MyProject.Forms.frmClientInput.TxtTzPM.Text;
		cmbTzHH.Text = MyProject.Forms.frmClientInput.TxtTzHH.Text;
		cmbTzMM.Text = MyProject.Forms.frmClientInput.TxtTzMM.Text;
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		((Control)MyProject.Forms.frmLagnaTransitSoochma).Show();
	}
}
