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
public class frmDasaLagna : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn27")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn27;

	[AccessedThroughProperty("DataGridViewTextBoxColumn28")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn28;

	[AccessedThroughProperty("DataGridViewTextBoxColumn30")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn30;

	[AccessedThroughProperty("DataGridViewTextBoxColumn31")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn31;

	[AccessedThroughProperty("DataGridViewTextBoxColumn52")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn52;

	[AccessedThroughProperty("DataGridViewTextBoxColumn37")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn37;

	[AccessedThroughProperty("DataGridViewTextBoxColumn39")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn39;

	[AccessedThroughProperty("DataGridViewTextBoxColumn48")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn48;

	[AccessedThroughProperty("DataGridViewTextBoxColumn49")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn49;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("cmbday")]
	private ComboBox _cmbday;

	[AccessedThroughProperty("cmbMonth")]
	private ComboBox _cmbMonth;

	[AccessedThroughProperty("CmbYear")]
	private ComboBox _CmbYear;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("cmbLatSec")]
	private ComboBox _cmbLatSec;

	[AccessedThroughProperty("cmbLatMin")]
	private ComboBox _cmbLatMin;

	[AccessedThroughProperty("cmbLatDeg")]
	private ComboBox _cmbLatDeg;

	[AccessedThroughProperty("cmbLatNS")]
	private ComboBox _cmbLatNS;

	[AccessedThroughProperty("cmbLonSec")]
	private ComboBox _cmbLonSec;

	[AccessedThroughProperty("cmbLonEW")]
	private ComboBox _cmbLonEW;

	[AccessedThroughProperty("cmbLonMin")]
	private ComboBox _cmbLonMin;

	[AccessedThroughProperty("cmbLonDeg")]
	private ComboBox _cmbLonDeg;

	private double[] datesel;

	private double[] dateselA;

	private object exp;

	internal virtual DataGridView DataGridView10
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView10_CellClick);
			if (_DataGridView10 != null)
			{
				_DataGridView10.CellClick -= val;
			}
			_DataGridView10 = value;
			if (_DataGridView10 != null)
			{
				_DataGridView10.CellClick += val;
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

	internal virtual DataGridViewTextBoxColumn Column3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column3 = value;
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

	public frmDasaLagna()
	{
		((Form)this).Load += frmDasaLagna_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		datesel = new double[1001];
		dateselA = new double[1001];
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
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0214: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Expected O, but got Unknown
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Expected O, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0244: Expected O, but got Unknown
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Expected O, but got Unknown
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ef: Expected O, but got Unknown
		//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Expected O, but got Unknown
		//IL_04b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bd: Expected O, but got Unknown
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Expected O, but got Unknown
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Expected O, but got Unknown
		//IL_0f0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f16: Expected O, but got Unknown
		//IL_0fe6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff0: Expected O, but got Unknown
		//IL_10b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ba: Expected O, but got Unknown
		//IL_139a: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a4: Expected O, but got Unknown
		//IL_145c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1466: Expected O, but got Unknown
		//IL_152c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1536: Expected O, but got Unknown
		//IL_1672: Unknown result type (might be due to invalid IL or missing references)
		//IL_167c: Expected O, but got Unknown
		//IL_1734: Unknown result type (might be due to invalid IL or missing references)
		//IL_173e: Expected O, but got Unknown
		//IL_17f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1800: Expected O, but got Unknown
		//IL_18b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_18c2: Expected O, but got Unknown
		//IL_197a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1984: Expected O, but got Unknown
		//IL_1a3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a46: Expected O, but got Unknown
		//IL_1afe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b08: Expected O, but got Unknown
		//IL_1bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be6: Expected O, but got Unknown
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
		DataGridView10 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn52 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn48 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn49 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridView9 = new DataGridView();
		Column3 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		Button1 = new Button();
		DataGridView11 = new DataGridView();
		DataGridViewTextBoxColumn53 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn54 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn55 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn56 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn57 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn58 = new DataGridViewTextBoxColumn();
		cmbday = new ComboBox();
		cmbMonth = new ComboBox();
		CmbYear = new ComboBox();
		Button2 = new Button();
		cmbLatSec = new ComboBox();
		cmbLatMin = new ComboBox();
		cmbLatDeg = new ComboBox();
		cmbLatNS = new ComboBox();
		cmbLonSec = new ComboBox();
		cmbLonEW = new ComboBox();
		cmbLonMin = new ComboBox();
		cmbLonDeg = new ComboBox();
		((ISupportInitialize)DataGridView10).BeginInit();
		((ISupportInitialize)DataGridView9).BeginInit();
		((ISupportInitialize)DataGridView11).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView10.AllowUserToAddRows = false;
		DataGridView10.AllowUserToDeleteRows = false;
		DataGridView10.AllowUserToResizeRows = false;
		DataGridView10.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView10.BackgroundColor = SystemColors.ButtonHighlight;
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Control;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.WindowText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView10.ColumnHeadersDefaultCellStyle = val;
		DataGridView10.ColumnHeadersHeight = 20;
		DataGridView10.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn27,
			(DataGridViewColumn)DataGridViewTextBoxColumn28,
			(DataGridViewColumn)DataGridViewTextBoxColumn30,
			(DataGridViewColumn)DataGridViewTextBoxColumn31,
			(DataGridViewColumn)DataGridViewTextBoxColumn52,
			(DataGridViewColumn)DataGridViewTextBoxColumn37,
			(DataGridViewColumn)DataGridViewTextBoxColumn39,
			(DataGridViewColumn)DataGridViewTextBoxColumn48,
			(DataGridViewColumn)DataGridViewTextBoxColumn49,
			(DataGridViewColumn)DataGridViewTextBoxColumn2
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView10.DefaultCellStyle = val2;
		DataGridView10.EditMode = (DataGridViewEditMode)4;
		DataGridView10.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView10;
		Point location = new Point(12, 185);
		((Control)dataGridView).Location = location;
		((Control)DataGridView10).Name = "DataGridView10";
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Control;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.WindowText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = SystemColors.HighlightText;
		val3.WrapMode = (DataGridViewTriState)1;
		DataGridView10.RowHeadersDefaultCellStyle = val3;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.RowHeadersWidth = 38;
		val4.Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = Color.FromArgb(0, 0, 192);
		val4.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val4.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView10.RowsDefaultCellStyle = val4;
		DataGridView10.RowTemplate.Height = 16;
		DataGridView10.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView10.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView2 = DataGridView10;
		Size size = new Size(740, 167);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView10).TabIndex = 142;
		((Control)DataGridView10).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).FillWeight = 123.871f;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Asc DMS";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn27).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val5.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn27).DefaultCellStyle = val5;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn27).Name = "DataGridViewTextBoxColumn27";
		((DataGridViewColumn)DataGridViewTextBoxColumn28).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val6.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn28).DefaultCellStyle = val6;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn28).Name = "DataGridViewTextBoxColumn28";
		((DataGridViewColumn)DataGridViewTextBoxColumn30).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val7.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn30).DefaultCellStyle = val7;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn30).Name = "DataGridViewTextBoxColumn30";
		((DataGridViewColumn)DataGridViewTextBoxColumn31).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val8.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn31).DefaultCellStyle = val8;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn31).Name = "DataGridViewTextBoxColumn31";
		((DataGridViewColumn)DataGridViewTextBoxColumn52).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).HeaderText = "Dasa - In Days";
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Name = "DataGridViewTextBoxColumn52";
		DataGridViewTextBoxColumn52.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Width = 5;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		val9.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn37).DefaultCellStyle = val9;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).HeaderText = "Dasa - in Years";
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Name = "DataGridViewTextBoxColumn37";
		DataGridViewTextBoxColumn37.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Width = 5;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val10.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn39).DefaultCellStyle = val10;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).HeaderText = "Sign";
		((DataGridViewColumn)DataGridViewTextBoxColumn39).Name = "DataGridViewTextBoxColumn39";
		DataGridViewTextBoxColumn39.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val11.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn48).DefaultCellStyle = val11;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).HeaderText = "Das";
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Name = "DataGridViewTextBoxColumn48";
		DataGridViewTextBoxColumn48.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		val12.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn49).DefaultCellStyle = val12;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).FillWeight = 96.58986f;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Name = "DataGridViewTextBoxColumn49";
		DataGridViewTextBoxColumn49.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Ant";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.AllowUserToDeleteRows = false;
		DataGridView9.AllowUserToResizeRows = false;
		val13.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView9.AlternatingRowsDefaultCellStyle = val13;
		DataGridView9.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView9.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView9.ColumnHeadersHeight = 20;
		DataGridView9.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[5]
		{
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)DataGridViewTextBoxColumn8
		});
		val14.Alignment = (DataGridViewContentAlignment)16;
		val14.BackColor = SystemColors.Window;
		val14.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val14.ForeColor = SystemColors.ControlText;
		val14.SelectionBackColor = SystemColors.ButtonFace;
		val14.SelectionForeColor = SystemColors.Desktop;
		val14.WrapMode = (DataGridViewTriState)2;
		DataGridView9.DefaultCellStyle = val14;
		DataGridView9.EditMode = (DataGridViewEditMode)4;
		DataGridView9.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView9;
		location = new Point(12, 12);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView9).Name = "DataGridView9";
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.RowHeadersWidth = 38;
		val15.ForeColor = Color.Black;
		val15.SelectionBackColor = Color.White;
		val15.SelectionForeColor = Color.Black;
		DataGridView9.RowsDefaultCellStyle = val15;
		DataGridView9.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView9.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView9.RowTemplate.Height = 16;
		DataGridView9.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView9.ScrollBars = (ScrollBars)2;
		DataGridView9.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView9.ShowCellToolTips = false;
		DataGridView dataGridView4 = DataGridView9;
		size = new Size(410, 167);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView9).TabIndex = 143;
		((Control)DataGridView9).TabStop = false;
		((DataGridViewColumn)Column3).FillWeight = 83.56833f;
		((DataGridViewColumn)Column3).HeaderText = "Asc DMS";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column1).HeaderText = "SGL";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 53;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		val16.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val16;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).FillWeight = 48.73098f;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "DAS";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 35;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column2).HeaderText = "BHU";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 55;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).FillWeight = 142.0662f;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		Button button = Button1;
		location = new Point(780, 172);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(98, 32);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 144;
		((ButtonBase)Button1).Text = "Run";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		DataGridView11.AllowUserToAddRows = false;
		DataGridView11.AllowUserToDeleteRows = false;
		DataGridView11.AllowUserToResizeRows = false;
		DataGridView11.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView11.BackgroundColor = SystemColors.ButtonHighlight;
		val17.Alignment = (DataGridViewContentAlignment)16;
		val17.BackColor = SystemColors.Control;
		val17.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val17.ForeColor = SystemColors.WindowText;
		val17.SelectionBackColor = SystemColors.Highlight;
		val17.SelectionForeColor = SystemColors.HighlightText;
		val17.WrapMode = (DataGridViewTriState)1;
		DataGridView11.ColumnHeadersDefaultCellStyle = val17;
		DataGridView11.ColumnHeadersHeight = 20;
		DataGridView11.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn53,
			(DataGridViewColumn)DataGridViewTextBoxColumn54,
			(DataGridViewColumn)DataGridViewTextBoxColumn55,
			(DataGridViewColumn)DataGridViewTextBoxColumn56,
			(DataGridViewColumn)DataGridViewTextBoxColumn57,
			(DataGridViewColumn)DataGridViewTextBoxColumn58
		});
		val18.Alignment = (DataGridViewContentAlignment)16;
		val18.BackColor = SystemColors.Window;
		val18.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val18.ForeColor = SystemColors.ControlText;
		val18.SelectionBackColor = SystemColors.Highlight;
		val18.SelectionForeColor = SystemColors.HighlightText;
		val18.WrapMode = (DataGridViewTriState)2;
		DataGridView11.DefaultCellStyle = val18;
		DataGridView11.EditMode = (DataGridViewEditMode)4;
		DataGridView11.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView11;
		location = new Point(428, 12);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView11).Name = "DataGridView11";
		val19.Alignment = (DataGridViewContentAlignment)16;
		val19.BackColor = SystemColors.Control;
		val19.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val19.ForeColor = SystemColors.WindowText;
		val19.SelectionBackColor = SystemColors.Highlight;
		val19.SelectionForeColor = SystemColors.HighlightText;
		val19.WrapMode = (DataGridViewTriState)1;
		DataGridView11.RowHeadersDefaultCellStyle = val19;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.RowHeadersWidth = 38;
		val20.ForeColor = Color.FromArgb(0, 0, 192);
		val20.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val20.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView11.RowsDefaultCellStyle = val20;
		DataGridView11.RowTemplate.Height = 16;
		DataGridView11.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView11.ScrollBars = (ScrollBars)2;
		DataGridView11.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView6 = DataGridView11;
		size = new Size(324, 167);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView11).TabIndex = 151;
		((Control)DataGridView11).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).HeaderText = "Plants";
		((DataGridViewColumn)DataGridViewTextBoxColumn53).Name = "DataGridViewTextBoxColumn53";
		DataGridViewTextBoxColumn53.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn53).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn54).Name = "DataGridViewTextBoxColumn54";
		DataGridViewTextBoxColumn54.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn54).Width = 70;
		((DataGridViewColumn)DataGridViewTextBoxColumn55).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn55).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn55).Name = "DataGridViewTextBoxColumn55";
		DataGridViewTextBoxColumn55.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn56).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn56).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn56).Name = "DataGridViewTextBoxColumn56";
		DataGridViewTextBoxColumn56.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn57).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn57).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn57).Name = "DataGridViewTextBoxColumn57";
		DataGridViewTextBoxColumn57.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn58).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn58).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn58).Name = "DataGridViewTextBoxColumn58";
		DataGridViewTextBoxColumn58.SortMode = (DataGridViewColumnSortMode)0;
		cmbday.BackColor = Color.White;
		cmbday.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbday).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbday.ForeColor = Color.Red;
		((ListControl)cmbday).FormattingEnabled = true;
		ComboBox obj = cmbday;
		location = new Point(780, 38);
		((Control)obj).Location = location;
		((Control)cmbday).Name = "cmbday";
		ComboBox obj2 = cmbday;
		size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)cmbday).TabIndex = 152;
		cmbday.Text = "05";
		cmbMonth.BackColor = Color.White;
		cmbMonth.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonth).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbMonth.ForeColor = Color.Red;
		((ListControl)cmbMonth).FormattingEnabled = true;
		ComboBox obj3 = cmbMonth;
		location = new Point(806, 38);
		((Control)obj3).Location = location;
		((Control)cmbMonth).Name = "cmbMonth";
		ComboBox obj4 = cmbMonth;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbMonth).TabIndex = 153;
		cmbMonth.Text = "01";
		CmbYear.BackColor = Color.White;
		CmbYear.DropDownStyle = (ComboBoxStyle)0;
		CmbYear.DropDownWidth = 46;
		((Control)CmbYear).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		CmbYear.ForeColor = Color.Red;
		((ListControl)CmbYear).FormattingEnabled = true;
		CmbYear.IntegralHeight = false;
		ComboBox cmbYear = CmbYear;
		location = new Point(832, 38);
		((Control)cmbYear).Location = location;
		((Control)CmbYear).Name = "CmbYear";
		ComboBox cmbYear2 = CmbYear;
		size = new Size(46, 22);
		((Control)cmbYear2).Size = size;
		((Control)CmbYear).TabIndex = 154;
		CmbYear.Text = "1964";
		Button button3 = Button2;
		location = new Point(884, 36);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(48, 22);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 155;
		((ButtonBase)Button2).Text = "Now";
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		cmbLatSec.BackColor = Color.White;
		cmbLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLatSec.ForeColor = Color.Red;
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj5 = cmbLatSec;
		location = new Point(834, 87);
		((Control)obj5).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj6 = cmbLatSec;
		size = new Size(25, 22);
		((Control)obj6).Size = size;
		((Control)cmbLatSec).TabIndex = 158;
		cmbLatSec.Text = "00";
		cmbLatMin.BackColor = Color.White;
		cmbLatMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLatMin.ForeColor = Color.Red;
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj7 = cmbLatMin;
		location = new Point(808, 87);
		((Control)obj7).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj8 = cmbLatMin;
		size = new Size(25, 22);
		((Control)obj8).Size = size;
		((Control)cmbLatMin).TabIndex = 157;
		cmbLatMin.Text = "01";
		cmbLatDeg.BackColor = Color.White;
		cmbLatDeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLatDeg.ForeColor = Color.Red;
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj9 = cmbLatDeg;
		location = new Point(782, 87);
		((Control)obj9).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj10 = cmbLatDeg;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)cmbLatDeg).TabIndex = 156;
		cmbLatDeg.Text = "10";
		cmbLatNS.BackColor = Color.White;
		cmbLatNS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLatNS.ForeColor = Color.Red;
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj11 = cmbLatNS;
		location = new Point(860, 87);
		((Control)obj11).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj12 = cmbLatNS;
		size = new Size(22, 22);
		((Control)obj12).Size = size;
		((Control)cmbLatNS).TabIndex = 159;
		cmbLatNS.Text = "N";
		cmbLonSec.BackColor = Color.White;
		cmbLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLonSec.ForeColor = Color.Red;
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj13 = cmbLonSec;
		location = new Point(846, 115);
		((Control)obj13).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj14 = cmbLonSec;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)cmbLonSec).TabIndex = 162;
		cmbLonSec.Text = "00";
		cmbLonEW.BackColor = Color.White;
		cmbLonEW.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLonEW.ForeColor = Color.Red;
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj15 = cmbLonEW;
		location = new Point(873, 115);
		((Control)obj15).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj16 = cmbLonEW;
		size = new Size(22, 22);
		((Control)obj16).Size = size;
		((Control)cmbLonEW).TabIndex = 163;
		cmbLonEW.Text = "E";
		cmbLonMin.BackColor = Color.White;
		cmbLonMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLonMin.ForeColor = Color.Red;
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj17 = cmbLonMin;
		location = new Point(820, 115);
		((Control)obj17).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj18 = cmbLonMin;
		size = new Size(25, 22);
		((Control)obj18).Size = size;
		((Control)cmbLonMin).TabIndex = 161;
		cmbLonMin.Text = "21";
		cmbLonDeg.BackColor = Color.White;
		cmbLonDeg.DropDownHeight = 50;
		cmbLonDeg.DropDownStyle = (ComboBoxStyle)0;
		cmbLonDeg.DropDownWidth = 35;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbLonDeg.ForeColor = Color.Red;
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		cmbLonDeg.IntegralHeight = false;
		ComboBox obj19 = cmbLonDeg;
		location = new Point(784, 115);
		((Control)obj19).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj20 = cmbLonDeg;
		size = new Size(34, 22);
		((Control)obj20).Size = size;
		((Control)cmbLonDeg).TabIndex = 160;
		cmbLonDeg.Text = "77";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(944, 367);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)cmbLonSec);
		((Control)this).Controls.Add((Control)(object)cmbLonEW);
		((Control)this).Controls.Add((Control)(object)cmbLonMin);
		((Control)this).Controls.Add((Control)(object)cmbLonDeg);
		((Control)this).Controls.Add((Control)(object)cmbLatSec);
		((Control)this).Controls.Add((Control)(object)cmbLatMin);
		((Control)this).Controls.Add((Control)(object)cmbLatDeg);
		((Control)this).Controls.Add((Control)(object)cmbLatNS);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)cmbday);
		((Control)this).Controls.Add((Control)(object)cmbMonth);
		((Control)this).Controls.Add((Control)(object)CmbYear);
		((Control)this).Controls.Add((Control)(object)DataGridView11);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)DataGridView9);
		((Control)this).Controls.Add((Control)(object)DataGridView10);
		((Control)this).Name = "frmDasaLagna";
		((Form)this).Text = "frmDasaLagna";
		((ISupportInitialize)DataGridView10).EndInit();
		((ISupportInitialize)DataGridView9).EndInit();
		((ISupportInitialize)DataGridView11).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void frmDasaLagna_Load(object sender, EventArgs e)
	{
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		float num = (float)MySettingsProperty.Settings.Font_Set;
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", num, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", num, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", num, (FontStyle)0);
			modGlobal.assignGlobal_SMtamil();
		}
		else
		{
			DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", num, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", num, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("bookman old style", num, (FontStyle)0);
			modGlobal.assignGlobal();
		}
		cmbday.Text = Conversions.ToString(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthDay.Text));
		cmbMonth.Text = Conversions.ToString(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthMonth.Text));
		CmbYear.Text = Conversions.ToString(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthYear.Text));
	}

	private void panchangam_single_new()
	{
		DataGridView10.Rows.Clear();
		int num = 0;
		string text = "";
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num2 = Conversions.ToInteger(cmbday.Text);
		int iMonth = Conversions.ToInteger(cmbMonth.Text);
		int iYear = Conversions.ToInteger(CmbYear.Text);
		double[] array2 = new double[6];
		string text2 = "";
		double num3 = 0.0;
		bool flag = true;
		double num4 = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
		if (flag)
		{
			num4 = ModFunc.kp_GeoCorr(num4);
		}
		if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
		{
			num4 *= -1.0;
		}
		double num5 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
		if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
		{
			num5 *= -1.0;
		}
		int num6 = 0;
		string[] array3 = new string[41];
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		int num7 = 5;
		int num8 = 30;
		int num9 = 1;
		double ihour = (double)num7 + (double)num8 / 60.0 + (double)num9 / 3600.0;
		int num10 = 0;
		checked
		{
			int num20;
			int num17;
			do
			{
				double datevalbegin = Module1.swe_julday(iYear, iMonth, num2 + num10, ihour, 1) - 1.0;
				double num11 = ModFunc.KB_Ayanamsa(datevalbegin);
				int num12 = 0;
				int num19;
				do
				{
					int num13 = 0;
					int num18;
					do
					{
						int num14 = 0;
						int num16;
						do
						{
							ihour = (double)num12 + (double)num13 / 60.0 + (double)num14 / 3600.0;
							datevalbegin = Module1.swe_julday(iYear, iMonth, num2 + num10, ihour, 1) - 1.0;
							double[] array6 = new double[13];
							double[] array7 = new double[12];
							double[] array8 = new double[10];
							long num15 = Module1.swe_houses(datevalbegin, num4, num5, 80, ref array6[0], ref array8[0]);
							array7[0] = ModHpFunc.hp_Rnd0To360v(array6[1] - num11);
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array7[0], isDasa: false), 0.0), false) != 0)
							{
								DataGridView9.Rows.Add(new object[5]
								{
									ModHpFunc.hp_FormalDegSh(array7[0]),
									ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array7[0], isDasa: false), 0.0),
									ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array7[0], isDasa: false), 0.0),
									ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array7[0], isSubSub: false)), 0.0),
									ModFunc.kp_RevJdayWithTime(datevalbegin + 11.0 / 48.0)
								});
								datesel[num] = datevalbegin;
								num++;
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array7[0], isDasa: false), 0.0);
							num14++;
							num16 = num14;
							num17 = 60;
						}
						while (num16 <= num17);
						num13++;
						num18 = num13;
						num17 = 60;
					}
					while (num18 <= num17);
					num12++;
					num19 = num12;
					num17 = 23;
				}
				while (num19 <= num17);
				num10++;
				num20 = num10;
				num17 = 8;
			}
			while (num20 <= num17);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		((Control)this).Cursor = Cursors.WaitCursor;
		panchangam_single_new();
		((Control)this).Cursor = Cursors.Default;
	}

	private void DataGridView9_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int num = 0;
		DataGridView10.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView9.CurrentCell.RowIndex;
		double num2 = datesel[rowIndex];
		string text = "";
		double[] array = new double[6];
		string serr = "";
		bool flag = true;
		double num3 = Conversions.ToDouble(cmbLatDeg.Text) + Conversions.ToDouble(cmbLatMin.Text) / 60.0 + Conversions.ToDouble(cmbLatSec.Text) / 3600.0;
		if (flag)
		{
			num3 = ModFunc.kp_GeoCorr(num3);
		}
		if (Operators.CompareString(Strings.UCase(cmbLatNS.Text), "S", false) == 0)
		{
			num3 *= -1.0;
		}
		double num4 = Conversions.ToDouble(cmbLonDeg.Text) + Conversions.ToDouble(cmbLonMin.Text) / 60.0 + Conversions.ToDouble(cmbLonSec.Text) / 3600.0;
		if (Operators.CompareString(Strings.UCase(cmbLonEW.Text), "W", false) == 0)
		{
			num4 *= -1.0;
		}
		int num5 = 0;
		checked
		{
			int num10;
			int num11;
			do
			{
				double[] array2 = new double[13];
				double[] array3 = new double[12];
				double[] array4 = new double[10];
				long num6 = Module1.swe_houses(num2, num3, num4, 80, ref array2[0], ref array4[0]);
				double num7 = ModFunc.KB_Ayanamsa(num2);
				array3[0] = ModHpFunc.hp_Rnd0To360v(array2[1] - num7);
				long num8 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
				double num9 = array[0];
				num9 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num9 - num7));
				if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0), false) != 0)
				{
					DataGridView10.Rows.Add(new object[12]
					{
						ModHpFunc.hp_FormalDegSh(array3[0]),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: true)), 0.0),
						ModFunc.kp_RevJdayWithTime(num2 + 11.0 / 48.0),
						"",
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num9, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num9, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num9, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num9, isSubSub: true)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num9)), 0.0)
					});
					dateselA[num] = num2;
					num++;
				}
				text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0);
				num2 += 0.0001111111111111111;
				if (num2 > datesel[rowIndex + 1])
				{
					break;
				}
				num5++;
				num10 = num5;
				num11 = 2000;
			}
			while (num10 <= num11);
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView10_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		DataGridView11.Rows.Clear();
		int rowIndex = DataGridView10.CurrentCell.RowIndex;
		double num = datesel[rowIndex];
		string text = "";
		double[] array = new double[6];
		string serr = "";
		double[] array2 = new double[13];
		double[] array3 = new double[12];
		double[] array4 = new double[10];
		int[] array5 = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		num = dateselA[rowIndex];
		int num2 = 0;
		checked
		{
			int num6;
			int num7;
			long num3;
			do
			{
				num3 = Module1.swe_calc_ut(num, array5[num2], 256, ref array[0], ref serr);
				double num4 = array[0];
				double num5 = ModFunc.KB_Ayanamsa(num);
				num4 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num4 - num5));
				if ((Operators.CompareString(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(MyProject.Forms.FrmMain.pPos[num2], isDasa: false), 0.0), ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num4, isDasa: false), 0.0), false) != 0) | (Operators.CompareString(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.pPos[num2], isSubSub: false)), 0.0), ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num4, isSubSub: false)), 0.0), false) != 0) | (Operators.CompareString(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.pPos[num2], isSubSub: true)), 0.0), ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num4, isSubSub: true)), 0.0), false) != 0))
				{
					DataGridView11.Rows.Add(new object[6]
					{
						ModFunc.kp_PlanetName(num2, 0.0),
						ModHpFunc.hp_FormalDegSh(num4),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(num4, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num4, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num4, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num4, isSubSub: true)), 0.0)
					});
				}
				num2++;
				num6 = num2;
				num7 = 8;
			}
			while (num6 <= num7);
			if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
			{
				DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			}
			else
			{
				DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			}
			rowIndex = DataGridView10.CurrentCell.RowIndex;
			double num8 = 5.5;
			MyProject.Forms.FrmMain.exp = num;
			double[] array6 = new double[13];
			double[] array7 = new double[12];
			double tjd = num;
			long num9 = default(long);
			int iYear = (int)num9;
			long num10 = default(long);
			int iMonth = (int)num10;
			long num11 = default(long);
			int iDay = (int)num11;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num11 = iDay;
			num10 = iMonth;
			num9 = iYear;
			object obj = Conversion.Int(ihour);
			object obj2 = Operators.MultiplyObject(Operators.SubtractObject((object)ihour, obj), (object)60);
			double[] array8 = new double[12];
			double[] array9 = new double[12];
			int iFlag = 256;
			double num12 = ModFunc.KB_Ayanamsa(num);
			num3 = Module1.swe_calc_ut(num, 0, iFlag, ref array[0], ref serr);
			array8[0] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[0] = array[3];
			num3 = Module1.swe_calc_ut(num, 1, iFlag, ref array[0], ref serr);
			array8[1] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[1] = array[3];
			num3 = Module1.swe_calc_ut(num, 4, iFlag, ref array[0], ref serr);
			array8[2] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[2] = array[3];
			num3 = Module1.swe_calc_ut(num, 2, iFlag, ref array[0], ref serr);
			array8[3] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[3] = array[3];
			num3 = Module1.swe_calc_ut(num, 5, iFlag, ref array[0], ref serr);
			array8[4] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[4] = array[3];
			num3 = Module1.swe_calc_ut(num, 3, iFlag, ref array[0], ref serr);
			array8[5] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[5] = array[3];
			num3 = Module1.swe_calc_ut(num, 6, iFlag, ref array[0], ref serr);
			array8[6] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
			array9[6] = array[3];
			bool flag = default(bool);
			if (!flag)
			{
				num3 = Module1.swe_calc_ut(num, 10, iFlag, ref array[0], ref serr);
				array8[7] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
				array9[7] = array[3] * -1.0;
			}
			else
			{
				num3 = Module1.swe_calc_ut(num, 11, iFlag, ref array[0], ref serr);
				array8[7] = ModHpFunc.hp_Rnd0To360v(array[0] - num12);
				array9[7] = array[3] * -1.0;
			}
			array8[8] = array8[7] + 180.0;
			if (array8[8] >= 360.0)
			{
				array8[8] -= 360.0;
			}
			array9[8] = 10.0;
			MyProject.Forms.FrmLagna_dasa_Change.Show();
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		cmbday.Text = Conversions.ToString(DateAndTime.Now.Day);
		cmbMonth.Text = Conversions.ToString(DateAndTime.Now.Month);
		CmbYear.Text = Conversions.ToString(DateAndTime.Now.Year);
	}
}
