using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frm9daysTransit : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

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

	[AccessedThroughProperty("Lang")]
	private ComboBox _Lang;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Panel9")]
	private Panel _Panel9;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Panel10")]
	private Panel _Panel10;

	[AccessedThroughProperty("Panel7")]
	private Panel _Panel7;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Panel8")]
	private Panel _Panel8;

	[AccessedThroughProperty("prdA4Portrait")]
	private PrintDocument _prdA4Portrait;

	[AccessedThroughProperty("PrintPreviewDialog1")]
	private PrintPreviewDialog _PrintPreviewDialog1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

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

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("DataGridViewTextBoxColumn66")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn66;

	[AccessedThroughProperty("DataGridViewTextBoxColumn67")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn67;

	[AccessedThroughProperty("DataGridViewTextBoxColumn68")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn68;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("KalachakramTable")]
	private DataGridView _KalachakramTable;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("txtTcMMcur")]
	private ComboBox _txtTcMMcur;

	[AccessedThroughProperty("txtTcPMcur")]
	private ComboBox _txtTcPMcur;

	[AccessedThroughProperty("txtTcHHcur")]
	private ComboBox _txtTcHHcur;

	[AccessedThroughProperty("ComboBox7")]
	private ComboBox _ComboBox7;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("txtLatNSCur")]
	private ComboBox _txtLatNSCur;

	[AccessedThroughProperty("txtYearCur")]
	private ComboBox _txtYearCur;

	[AccessedThroughProperty("txtLatMMCur")]
	private ComboBox _txtLatMMCur;

	[AccessedThroughProperty("Agenow")]
	private Label _Agenow;

	[AccessedThroughProperty("txtSSCur")]
	private ComboBox _txtSSCur;

	[AccessedThroughProperty("txtLatDDCur")]
	private ComboBox _txtLatDDCur;

	[AccessedThroughProperty("txtLonEWCur")]
	private ComboBox _txtLonEWCur;

	[AccessedThroughProperty("txtMMCur")]
	private ComboBox _txtMMCur;

	[AccessedThroughProperty("txtHHCur")]
	private ComboBox _txtHHCur;

	[AccessedThroughProperty("txtLonMMCur")]
	private ComboBox _txtLonMMCur;

	[AccessedThroughProperty("txtMonthCur")]
	private ComboBox _txtMonthCur;

	[AccessedThroughProperty("txtDayCur")]
	private ComboBox _txtDayCur;

	[AccessedThroughProperty("txtLonDDCur")]
	private ComboBox _txtLonDDCur;

	[AccessedThroughProperty("txtTZMMCur")]
	private ComboBox _txtTZMMCur;

	[AccessedThroughProperty("txtTZPMCur")]
	private ComboBox _txtTZPMCur;

	[AccessedThroughProperty("txtTZHHCur")]
	private ComboBox _txtTZHHCur;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn32")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn32;

	[AccessedThroughProperty("DataGridViewTextBoxColumn33")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn33;

	[AccessedThroughProperty("DataGridViewTextBoxColumn34")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn34;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn38")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn38;

	[AccessedThroughProperty("DataGridViewTextBoxColumn40")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn40;

	[AccessedThroughProperty("DataGridViewTextBoxColumn41")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn41;

	[AccessedThroughProperty("DataGridViewTextBoxColumn42")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn42;

	[AccessedThroughProperty("DataGridViewTextBoxColumn43")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn43;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	private double[] isRe;

	private int[] mDasL;

	private int[,] bDasL;

	private int[,,] aDasL;

	private int[,,,] sDasL;

	private double[] mDasaBor;

	private double[,] bDasaBor;

	private double[,,] aDasaBor;

	private double[,,,] sDasaBor;

	private double mlbor;

	private double[] mDas;

	private double[,] bDas;

	private double[,,] aDas;

	private double[,,,] sDas;

	private double[] juldmp;

	private bool isGeo;

	private bool isTru;

	private double julDateLocal;

	private long plntFlg;

	private double[] hCusCur;

	private double[] pPosCur;

	private double[] isReCur;

	public double[] hCusp;

	public double[] hcus;

	public double[] hcuspi;

	private int[] incHouse;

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

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button4_Click_1;
			if (_Button4 != null)
			{
				((Control)_Button4).Click -= eventHandler;
			}
			_Button4 = value;
			if (_Button4 != null)
			{
				((Control)_Button4).Click += eventHandler;
			}
		}
	}

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel1 = value;
		}
	}

	internal virtual Panel Panel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel2 = value;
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

	internal virtual Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
		}
	}

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
		}
	}

	internal virtual Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual Panel Panel9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel9 = value;
		}
	}

	internal virtual Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual Panel Panel10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel10 = value;
		}
	}

	internal virtual Panel Panel7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel7 = value;
		}
	}

	internal virtual Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual Panel Panel8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel8 = value;
		}
	}

	internal virtual PrintDocument prdA4Portrait
	{
		[DebuggerNonUserCode]
		get
		{
			return _prdA4Portrait;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			PrintPageEventHandler val = new PrintPageEventHandler(prdA4Portrait_PrintPage);
			if (_prdA4Portrait != null)
			{
				_prdA4Portrait.PrintPage -= val;
			}
			_prdA4Portrait = value;
			if (_prdA4Portrait != null)
			{
				_prdA4Portrait.PrintPage += val;
			}
		}
	}

	internal virtual PrintPreviewDialog PrintPreviewDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintPreviewDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintPreviewDialog1 = value;
		}
	}

	internal virtual TextBox TextBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox1 = value;
		}
	}

	internal virtual ComboBox ComboBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox1 = value;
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

	internal virtual DataGridViewTextBoxColumn Column10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column10 = value;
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

	internal virtual DataGridViewTextBoxColumn Column4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column4 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column8 = value;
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

	internal virtual DataGridViewTextBoxColumn Column9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column9 = value;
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

	internal virtual DataGridViewTextBoxColumn Column5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column5 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column6 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column7 = value;
		}
	}

	internal virtual DataGridView KalachakramTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _KalachakramTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KalachakramTable = value;
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual ComboBox txtTcMMcur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTcMMcur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTcMMcur = value;
		}
	}

	internal virtual ComboBox txtTcPMcur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTcPMcur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTcPMcur = value;
		}
	}

	internal virtual ComboBox txtTcHHcur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTcHHcur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTcHHcur = value;
		}
	}

	internal virtual ComboBox ComboBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox7 = value;
		}
	}

	internal virtual ComboBox ComboBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox8 = value;
		}
	}

	internal virtual ComboBox txtLatNSCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLatNSCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLatNSCur = value;
		}
	}

	internal virtual ComboBox txtYearCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtYearCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtYearCur = value;
		}
	}

	internal virtual ComboBox txtLatMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLatMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLatMMCur = value;
		}
	}

	internal virtual Label Agenow
	{
		[DebuggerNonUserCode]
		get
		{
			return _Agenow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Agenow = value;
		}
	}

	internal virtual ComboBox txtSSCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtSSCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtSSCur = value;
		}
	}

	internal virtual ComboBox txtLatDDCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLatDDCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLatDDCur = value;
		}
	}

	internal virtual ComboBox txtLonEWCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLonEWCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLonEWCur = value;
		}
	}

	internal virtual ComboBox txtMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMMCur = value;
		}
	}

	internal virtual ComboBox txtHHCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtHHCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtHHCur = value;
		}
	}

	internal virtual ComboBox txtLonMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLonMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLonMMCur = value;
		}
	}

	internal virtual ComboBox txtMonthCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtMonthCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtMonthCur = value;
		}
	}

	internal virtual ComboBox txtDayCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtDayCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtDayCur = value;
		}
	}

	internal virtual ComboBox txtLonDDCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLonDDCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLonDDCur = value;
		}
	}

	internal virtual ComboBox txtTZMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTZMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTZMMCur = value;
		}
	}

	internal virtual ComboBox txtTZPMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTZPMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTZPMCur = value;
		}
	}

	internal virtual ComboBox txtTZHHCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTZHHCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTZHHCur = value;
		}
	}

	internal virtual Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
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

	internal virtual Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	public frm9daysTransit()
	{
		((Form)this).Load += frm9daysTransit_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		isRe = new double[12];
		mDasL = new int[9];
		bDasL = new int[9, 9];
		aDasL = new int[9, 9, 9];
		sDasL = new int[9, 9, 9, 9];
		mDasaBor = new double[9];
		bDasaBor = new double[9, 9];
		aDasaBor = new double[9, 9, 9];
		sDasaBor = new double[9, 9, 9, 9];
		mDas = new double[9];
		bDas = new double[9, 9];
		aDas = new double[9, 9, 9];
		sDas = new double[9, 9, 9, 9];
		juldmp = new double[101];
		hCusCur = new double[12];
		pPosCur = new double[12];
		isReCur = new double[12];
		hCusp = new double[13];
		hcus = new double[12];
		hcuspi = new double[13];
		incHouse = new int[12];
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
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected O, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Expected O, but got Unknown
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Expected O, but got Unknown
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
		//IL_0556: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Expected O, but got Unknown
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_062d: Expected O, but got Unknown
		//IL_0792: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Expected O, but got Unknown
		//IL_085b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Expected O, but got Unknown
		//IL_08ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d8: Expected O, but got Unknown
		//IL_110b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1115: Expected O, but got Unknown
		//IL_11be: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c8: Expected O, but got Unknown
		//IL_1271: Unknown result type (might be due to invalid IL or missing references)
		//IL_127b: Expected O, but got Unknown
		//IL_1324: Unknown result type (might be due to invalid IL or missing references)
		//IL_132e: Expected O, but got Unknown
		//IL_13d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13e1: Expected O, but got Unknown
		//IL_148a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1494: Expected O, but got Unknown
		//IL_153d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1547: Expected O, but got Unknown
		//IL_15f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_15fa: Expected O, but got Unknown
		//IL_16a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16ad: Expected O, but got Unknown
		//IL_1756: Unknown result type (might be due to invalid IL or missing references)
		//IL_1760: Expected O, but got Unknown
		//IL_1825: Unknown result type (might be due to invalid IL or missing references)
		//IL_182f: Expected O, but got Unknown
		//IL_18e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ef: Expected O, but got Unknown
		//IL_1995: Unknown result type (might be due to invalid IL or missing references)
		//IL_199f: Expected O, but got Unknown
		//IL_1a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a52: Expected O, but got Unknown
		//IL_1afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b05: Expected O, but got Unknown
		//IL_1bae: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb8: Expected O, but got Unknown
		//IL_1c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6b: Expected O, but got Unknown
		//IL_1d14: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d1e: Expected O, but got Unknown
		//IL_1dc7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dd1: Expected O, but got Unknown
		//IL_1e77: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e81: Expected O, but got Unknown
		//IL_1feb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff5: Expected O, but got Unknown
		//IL_2195: Unknown result type (might be due to invalid IL or missing references)
		//IL_219f: Expected O, but got Unknown
		//IL_2336: Unknown result type (might be due to invalid IL or missing references)
		//IL_2340: Expected O, but got Unknown
		//IL_271d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2727: Expected O, but got Unknown
		//IL_27e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_27eb: Expected O, but got Unknown
		//IL_28a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28af: Expected O, but got Unknown
		//IL_2969: Unknown result type (might be due to invalid IL or missing references)
		//IL_2973: Expected O, but got Unknown
		//IL_2a3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a48: Expected O, but got Unknown
		//IL_2b13: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b1d: Expected O, but got Unknown
		//IL_2bd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2be1: Expected O, but got Unknown
		//IL_2c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ca1: Expected O, but got Unknown
		//IL_2d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d44: Expected O, but got Unknown
		//IL_2df7: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e01: Expected O, but got Unknown
		//IL_2eba: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ec4: Expected O, but got Unknown
		//IL_2f7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f88: Expected O, but got Unknown
		//IL_3042: Unknown result type (might be due to invalid IL or missing references)
		//IL_304c: Expected O, but got Unknown
		//IL_3102: Unknown result type (might be due to invalid IL or missing references)
		//IL_310c: Expected O, but got Unknown
		//IL_31c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_31cc: Expected O, but got Unknown
		//IL_3286: Unknown result type (might be due to invalid IL or missing references)
		//IL_3290: Expected O, but got Unknown
		//IL_3346: Unknown result type (might be due to invalid IL or missing references)
		//IL_3350: Expected O, but got Unknown
		//IL_3405: Unknown result type (might be due to invalid IL or missing references)
		//IL_340f: Expected O, but got Unknown
		//IL_34c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_34d3: Expected O, but got Unknown
		//IL_358d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3597: Expected O, but got Unknown
		//IL_3650: Unknown result type (might be due to invalid IL or missing references)
		//IL_365a: Expected O, but got Unknown
		//IL_3713: Unknown result type (might be due to invalid IL or missing references)
		//IL_371d: Expected O, but got Unknown
		//IL_380c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3816: Expected O, but got Unknown
		//IL_39bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_39c7: Expected O, but got Unknown
		//IL_3b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b8e: Expected O, but got Unknown
		//IL_3d54: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d5e: Expected O, but got Unknown
		//IL_3e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e2a: Expected O, but got Unknown
		//IL_3f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f6e: Expected O, but got Unknown
		//IL_4031: Unknown result type (might be due to invalid IL or missing references)
		//IL_403b: Expected O, but got Unknown
		//IL_408e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4098: Expected O, but got Unknown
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frm9daysTransit));
		DataGridViewCellStyle val22 = new DataGridViewCellStyle();
		DataGridViewCellStyle val23 = new DataGridViewCellStyle();
		DataGridViewCellStyle val24 = new DataGridViewCellStyle();
		DataGridViewCellStyle val25 = new DataGridViewCellStyle();
		DataGridView10 = new DataGridView();
		DataGridViewTextBoxColumn59 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn60 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn61 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn62 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn63 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn64 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn66 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn67 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn68 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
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
		Lang = new ComboBox();
		Button4 = new Button();
		Panel1 = new Panel();
		Label5 = new Label();
		ComboBox1 = new ComboBox();
		TextBox1 = new TextBox();
		Label1 = new Label();
		Panel2 = new Panel();
		GroupBox3 = new GroupBox();
		txtTcMMcur = new ComboBox();
		txtTcPMcur = new ComboBox();
		txtTcHHcur = new ComboBox();
		ComboBox7 = new ComboBox();
		ComboBox8 = new ComboBox();
		txtLatNSCur = new ComboBox();
		txtYearCur = new ComboBox();
		txtLatMMCur = new ComboBox();
		Agenow = new Label();
		txtSSCur = new ComboBox();
		txtLatDDCur = new ComboBox();
		txtLonEWCur = new ComboBox();
		txtMMCur = new ComboBox();
		txtHHCur = new ComboBox();
		txtLonMMCur = new ComboBox();
		txtMonthCur = new ComboBox();
		txtDayCur = new ComboBox();
		txtLonDDCur = new ComboBox();
		txtTZMMCur = new ComboBox();
		txtTZPMCur = new ComboBox();
		txtTZHHCur = new ComboBox();
		Button1 = new Button();
		Panel3 = new Panel();
		Label2 = new Label();
		Panel4 = new Panel();
		Panel9 = new Panel();
		Label4 = new Label();
		Panel10 = new Panel();
		Panel7 = new Panel();
		Label3 = new Label();
		Panel8 = new Panel();
		prdA4Portrait = new PrintDocument();
		PrintPreviewDialog1 = new PrintPreviewDialog();
		KalachakramTable = new DataGridView();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		Label6 = new Label();
		((ISupportInitialize)DataGridView10).BeginInit();
		((Control)Panel1).SuspendLayout();
		((Control)Panel2).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)Panel3).SuspendLayout();
		((Control)Panel9).SuspendLayout();
		((Control)Panel7).SuspendLayout();
		((ISupportInitialize)KalachakramTable).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView10.AllowUserToAddRows = false;
		DataGridView10.AllowUserToDeleteRows = false;
		DataGridView10.AllowUserToResizeRows = false;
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
		DataGridView10.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[19]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn59,
			(DataGridViewColumn)DataGridViewTextBoxColumn60,
			(DataGridViewColumn)DataGridViewTextBoxColumn61,
			(DataGridViewColumn)DataGridViewTextBoxColumn62,
			(DataGridViewColumn)DataGridViewTextBoxColumn63,
			(DataGridViewColumn)DataGridViewTextBoxColumn64,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)DataGridViewTextBoxColumn66,
			(DataGridViewColumn)DataGridViewTextBoxColumn67,
			(DataGridViewColumn)DataGridViewTextBoxColumn68,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.ControlLightLight;
		val2.SelectionForeColor = Color.Black;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView10.DefaultCellStyle = val2;
		DataGridView10.EditMode = (DataGridViewEditMode)4;
		DataGridView10.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView10;
		Point location = new Point(5, 143);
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
		val4.Font = new Font("Franklin Gothic Medium Cond", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = Color.Black;
		val4.SelectionForeColor = Color.Black;
		DataGridView10.RowsDefaultCellStyle = val4;
		DataGridView10.RowTemplate.Height = 16;
		DataGridView10.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView10.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView2 = DataGridView10;
		Size size = new Size(758, 448);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView10).TabIndex = 143;
		((Control)DataGridView10).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val5.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn59).DefaultCellStyle = val5;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).HeaderText = "Plnt";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Name = "DataGridViewTextBoxColumn59";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val6.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn60).DefaultCellStyle = val6;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Name = "DataGridViewTextBoxColumn60";
		DataGridViewTextBoxColumn60.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Width = 75;
		((DataGridViewColumn)DataGridViewTextBoxColumn61).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val7.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn61).DefaultCellStyle = val7;
		((DataGridViewColumn)DataGridViewTextBoxColumn61).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn61).Name = "DataGridViewTextBoxColumn61";
		DataGridViewTextBoxColumn61.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn61).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn62).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val8.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn62).DefaultCellStyle = val8;
		((DataGridViewColumn)DataGridViewTextBoxColumn62).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn62).Name = "DataGridViewTextBoxColumn62";
		DataGridViewTextBoxColumn62.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn62).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn63).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val9.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn63).DefaultCellStyle = val9;
		((DataGridViewColumn)DataGridViewTextBoxColumn63).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn63).Name = "DataGridViewTextBoxColumn63";
		DataGridViewTextBoxColumn63.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn63).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn64).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val10.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)DataGridViewTextBoxColumn64).DefaultCellStyle = val10;
		((DataGridViewColumn)DataGridViewTextBoxColumn64).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn64).Name = "DataGridViewTextBoxColumn64";
		DataGridViewTextBoxColumn64.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn64).Width = 32;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column10).HeaderText = "Pada";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).Width = 35;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val11.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)Column3).DefaultCellStyle = val11;
		((DataGridViewColumn)Column3).HeaderText = "S.Date";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).Width = 80;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val12.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)Column4).DefaultCellStyle = val12;
		((DataGridViewColumn)Column4).HeaderText = "S.Time";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 47;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val13.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)Column8).DefaultCellStyle = val13;
		((DataGridViewColumn)Column8).HeaderText = "SGN";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn66).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val14.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn66).DefaultCellStyle = val14;
		((DataGridViewColumn)DataGridViewTextBoxColumn66).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn66).Name = "DataGridViewTextBoxColumn66";
		((DataGridViewColumn)DataGridViewTextBoxColumn66).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn67).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val15.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn67).DefaultCellStyle = val15;
		((DataGridViewColumn)DataGridViewTextBoxColumn67).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn67).Name = "DataGridViewTextBoxColumn67";
		((DataGridViewColumn)DataGridViewTextBoxColumn67).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn68).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val16.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn68).DefaultCellStyle = val16;
		((DataGridViewColumn)DataGridViewTextBoxColumn68).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn68).Name = "DataGridViewTextBoxColumn68";
		((DataGridViewColumn)DataGridViewTextBoxColumn68).Width = 32;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val17.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)Column2).DefaultCellStyle = val17;
		((DataGridViewColumn)Column2).HeaderText = "SSSL";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 32;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val18.Alignment = (DataGridViewContentAlignment)32;
		((DataGridViewColumn)Column9).DefaultCellStyle = val18;
		((DataGridViewColumn)Column9).HeaderText = "R.Days";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column9).Width = 46;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).HeaderText = "SGL";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 35;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val19.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)Column5).DefaultCellStyle = val19;
		((DataGridViewColumn)Column5).HeaderText = "Das";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).Width = 35;
		((DataGridViewColumn)Column6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val20.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)Column6).DefaultCellStyle = val20;
		((DataGridViewColumn)Column6).HeaderText = "Bhu";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).Width = 35;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val21.BackColor = Color.FromArgb(192, 255, 255);
		((DataGridViewColumn)Column7).DefaultCellStyle = val21;
		((DataGridViewColumn)Column7).HeaderText = "Ant";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column7).Width = 35;
		cmbTzMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzMM.ForeColor = Color.Red;
		((ListControl)cmbTzMM).FormattingEnabled = true;
		ComboBox obj = cmbTzMM;
		location = new Point(575, 71);
		((Control)obj).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj2 = cmbTzMM;
		size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)cmbTzMM).TabIndex = 163;
		cmbTzMM.Text = "30";
		cmbTzHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzHH.ForeColor = Color.Red;
		((ListControl)cmbTzHH).FormattingEnabled = true;
		ComboBox obj3 = cmbTzHH;
		location = new Point(551, 71);
		((Control)obj3).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj4 = cmbTzHH;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbTzHH).TabIndex = 162;
		cmbTzHH.Text = "05";
		cmbTzPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzPM.ForeColor = Color.Red;
		((ListControl)cmbTzPM).FormattingEnabled = true;
		ComboBox obj5 = cmbTzPM;
		location = new Point(530, 71);
		((Control)obj5).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj6 = cmbTzPM;
		size = new Size(22, 22);
		((Control)obj6).Size = size;
		((Control)cmbTzPM).TabIndex = 161;
		cmbTzPM.Text = "+";
		cmbTcPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcPM.ForeColor = Color.Red;
		((ListControl)cmbTcPM).FormattingEnabled = true;
		ComboBox obj7 = cmbTcPM;
		location = new Point(256, 71);
		((Control)obj7).Location = location;
		((Control)cmbTcPM).Name = "cmbTcPM";
		ComboBox obj8 = cmbTcPM;
		size = new Size(22, 22);
		((Control)obj8).Size = size;
		((Control)cmbTcPM).TabIndex = 150;
		cmbTcPM.Text = "+";
		cmbTcMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcMM.ForeColor = Color.Red;
		((ListControl)cmbTcMM).FormattingEnabled = true;
		ComboBox obj9 = cmbTcMM;
		location = new Point(301, 71);
		((Control)obj9).Location = location;
		((Control)cmbTcMM).Name = "cmbTcMM";
		ComboBox obj10 = cmbTcMM;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)cmbTcMM).TabIndex = 152;
		cmbTcMM.Text = "00";
		cmbTcHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcHH.ForeColor = Color.Red;
		((ListControl)cmbTcHH).FormattingEnabled = true;
		ComboBox obj11 = cmbTcHH;
		location = new Point(277, 71);
		((Control)obj11).Location = location;
		((Control)cmbTcHH).Name = "cmbTcHH";
		ComboBox obj12 = cmbTcHH;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
		((Control)cmbTcHH).TabIndex = 151;
		cmbTcHH.Text = "00";
		cmbLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonSec.ForeColor = Color.Red;
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj13 = cmbLonSec;
		location = new Point(479, 71);
		((Control)obj13).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj14 = cmbLonSec;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)cmbLonSec).TabIndex = 159;
		cmbLonSec.Text = "00";
		cmbLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatSec.ForeColor = Color.Red;
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj15 = cmbLatSec;
		location = new Point(382, 71);
		((Control)obj15).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj16 = cmbLatSec;
		size = new Size(25, 22);
		((Control)obj16).Size = size;
		((Control)cmbLatSec).TabIndex = 155;
		cmbLatSec.Text = "00";
		cmbLonEW.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonEW.ForeColor = Color.Red;
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj17 = cmbLonEW;
		location = new Point(503, 71);
		((Control)obj17).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj18 = cmbLonEW;
		size = new Size(22, 22);
		((Control)obj18).Size = size;
		((Control)cmbLonEW).TabIndex = 160;
		cmbLonEW.Text = "E";
		cmbLonMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonMin.ForeColor = Color.Red;
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj19 = cmbLonMin;
		location = new Point(455, 71);
		((Control)obj19).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj20 = cmbLonMin;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)cmbLonMin).TabIndex = 158;
		cmbLonMin.Text = "21";
		cmbLonDeg.DropDownHeight = 50;
		cmbLonDeg.DropDownStyle = (ComboBoxStyle)0;
		cmbLonDeg.DropDownWidth = 35;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonDeg.ForeColor = Color.Red;
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		cmbLonDeg.IntegralHeight = false;
		ComboBox obj21 = cmbLonDeg;
		location = new Point(432, 71);
		((Control)obj21).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj22 = cmbLonDeg;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)cmbLonDeg).TabIndex = 157;
		cmbLonDeg.Text = "77";
		cmbday.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbday).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbday.ForeColor = Color.Red;
		((ListControl)cmbday).FormattingEnabled = true;
		ComboBox obj23 = cmbday;
		location = new Point(31, 72);
		((Control)obj23).Location = location;
		((Control)cmbday).Name = "cmbday";
		ComboBox obj24 = cmbday;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)cmbday).TabIndex = 144;
		cmbday.Text = "05";
		cmbLatMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatMin.ForeColor = Color.Red;
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj25 = cmbLatMin;
		location = new Point(358, 71);
		((Control)obj25).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj26 = cmbLatMin;
		size = new Size(25, 22);
		((Control)obj26).Size = size;
		((Control)cmbLatMin).TabIndex = 154;
		cmbLatMin.Text = "01";
		cmbLatDeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatDeg.ForeColor = Color.Red;
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj27 = cmbLatDeg;
		location = new Point(334, 71);
		((Control)obj27).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj28 = cmbLatDeg;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)cmbLatDeg).TabIndex = 153;
		cmbLatDeg.Text = "10";
		cmbLatNS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatNS.ForeColor = Color.Red;
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj29 = cmbLatNS;
		location = new Point(406, 71);
		((Control)obj29).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj30 = cmbLatNS;
		size = new Size(22, 22);
		((Control)obj30).Size = size;
		((Control)cmbLatNS).TabIndex = 156;
		cmbLatNS.Text = "N";
		cmbSS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbSS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbSS.ForeColor = Color.Red;
		((ListControl)cmbSS).FormattingEnabled = true;
		ComboBox obj31 = cmbSS;
		location = new Point(178, 71);
		((Control)obj31).Location = location;
		((Control)cmbSS).Name = "cmbSS";
		ComboBox obj32 = cmbSS;
		size = new Size(25, 22);
		((Control)obj32).Size = size;
		((Control)cmbSS).TabIndex = 149;
		cmbSS.Text = "05";
		cmbMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMM.ForeColor = Color.Red;
		((ListControl)cmbMM).FormattingEnabled = true;
		ComboBox obj33 = cmbMM;
		location = new Point(154, 71);
		((Control)obj33).Location = location;
		((Control)cmbMM).Name = "cmbMM";
		ComboBox obj34 = cmbMM;
		size = new Size(25, 22);
		((Control)obj34).Size = size;
		((Control)cmbMM).TabIndex = 148;
		cmbMM.Text = "59";
		cmbHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbHH.ForeColor = Color.Red;
		((ListControl)cmbHH).FormattingEnabled = true;
		ComboBox obj35 = cmbHH;
		location = new Point(130, 71);
		((Control)obj35).Location = location;
		((Control)cmbHH).Name = "cmbHH";
		ComboBox obj36 = cmbHH;
		size = new Size(25, 22);
		((Control)obj36).Size = size;
		((Control)cmbHH).TabIndex = 147;
		cmbHH.Text = "03";
		cmbMonth.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonth).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMonth.ForeColor = Color.Red;
		((ListControl)cmbMonth).FormattingEnabled = true;
		ComboBox obj37 = cmbMonth;
		location = new Point(54, 72);
		((Control)obj37).Location = location;
		((Control)cmbMonth).Name = "cmbMonth";
		ComboBox obj38 = cmbMonth;
		size = new Size(25, 22);
		((Control)obj38).Size = size;
		((Control)cmbMonth).TabIndex = 145;
		cmbMonth.Text = "01";
		CmbYear.DropDownStyle = (ComboBoxStyle)0;
		((Control)CmbYear).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		CmbYear.ForeColor = Color.Red;
		((ListControl)CmbYear).FormattingEnabled = true;
		ComboBox cmbYear = CmbYear;
		location = new Point(78, 72);
		((Control)cmbYear).Location = location;
		((Control)CmbYear).Name = "CmbYear";
		ComboBox cmbYear2 = CmbYear;
		size = new Size(46, 22);
		((Control)cmbYear2).Size = size;
		((Control)CmbYear).TabIndex = 146;
		CmbYear.Text = "1964";
		((ListControl)Lang).FormattingEnabled = true;
		Lang.Items.AddRange(new object[2] { "English", "Tamil" });
		ComboBox lang = Lang;
		location = new Point(682, 71);
		((Control)lang).Location = location;
		((Control)Lang).Name = "Lang";
		ComboBox lang2 = Lang;
		size = new Size(69, 21);
		((Control)lang2).Size = size;
		((Control)Lang).TabIndex = 164;
		Lang.Text = "Tamil";
		((Control)Button4).Anchor = (AnchorStyles)7;
		((ButtonBase)Button4).BackColor = SystemColors.Info;
		((ButtonBase)Button4).FlatStyle = (FlatStyle)0;
		((Control)Button4).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button4).ForeColor = Color.Blue;
		Button button = Button4;
		location = new Point(534, 24);
		((Control)button).Location = location;
		((Control)Button4).Name = "Button4";
		Button button2 = Button4;
		size = new Size(94, 23);
		((Control)button2).Size = size;
		((Control)Button4).TabIndex = 165;
		((ButtonBase)Button4).Text = "Lagna Dasa";
		((ButtonBase)Button4).UseVisualStyleBackColor = false;
		((Control)Panel1).BackColor = Color.FromArgb(192, 255, 255);
		((Control)Panel1).Controls.Add((Control)(object)Label6);
		((Control)Panel1).Controls.Add((Control)(object)Label5);
		((Control)Panel1).Controls.Add((Control)(object)ComboBox1);
		((Control)Panel1).Controls.Add((Control)(object)TextBox1);
		((Control)Panel1).Controls.Add((Control)(object)Label1);
		((Control)Panel1).Dock = (DockStyle)1;
		Panel panel = Panel1;
		location = new Point(0, 0);
		((Control)panel).Location = location;
		((Control)Panel1).Name = "Panel1";
		Panel panel2 = Panel1;
		size = new Size(1426, 56);
		((Control)panel2).Size = size;
		((Control)Panel1).TabIndex = 166;
		Label5.AutoSize = true;
		((Control)Label5).Font = new Font("Arial Unicode MS", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label5).ForeColor = Color.Blue;
		Label label = Label5;
		location = new Point(800, 14);
		((Control)label).Location = location;
		((Control)Label5).Name = "Label5";
		Label label2 = Label5;
		size = new Size(18, 25);
		((Control)label2).Size = size;
		((Control)Label5).TabIndex = 174;
		Label5.Text = " ";
		ComboBox1.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox1.Items.AddRange(new object[2] { "Sub Change", "Pada Change" });
		ComboBox comboBox = ComboBox1;
		location = new Point(551, 18);
		((Control)comboBox).Location = location;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox2 = ComboBox1;
		size = new Size(103, 21);
		((Control)comboBox2).Size = size;
		((Control)ComboBox1).TabIndex = 173;
		TextBox textBox = TextBox1;
		location = new Point(671, 19);
		((Control)textBox).Location = location;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox2 = TextBox1;
		size = new Size(100, 20);
		((Control)textBox2).Size = size;
		((Control)TextBox1).TabIndex = 173;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Arial Unicode MS", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.Blue;
		Label label3 = Label1;
		location = new Point(32, 14);
		((Control)label3).Location = location;
		((Control)Label1).Name = "Label1";
		Label label4 = Label1;
		size = new Size(254, 25);
		((Control)label4).Size = size;
		((Control)Label1).TabIndex = 0;
		Label1.Text = "■ 9 Days Transit Analysis";
		((Control)Panel2).BackColor = SystemColors.Control;
		((Control)Panel2).Controls.Add((Control)(object)GroupBox3);
		((Control)Panel2).Controls.Add((Control)(object)Button1);
		((Control)Panel2).Controls.Add((Control)(object)Button4);
		((Control)Panel2).Dock = (DockStyle)2;
		Panel panel3 = Panel2;
		location = new Point(0, 598);
		((Control)panel3).Location = location;
		((Control)Panel2).Name = "Panel2";
		Panel panel4 = Panel2;
		size = new Size(1426, 71);
		((Control)panel4).Size = size;
		((Control)Panel2).TabIndex = 167;
		((Control)GroupBox3).Controls.Add((Control)(object)txtTcMMcur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTcPMcur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTcHHcur);
		((Control)GroupBox3).Controls.Add((Control)(object)ComboBox7);
		((Control)GroupBox3).Controls.Add((Control)(object)ComboBox8);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLatNSCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtYearCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLatMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)Agenow);
		((Control)GroupBox3).Controls.Add((Control)(object)txtSSCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLatDDCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLonEWCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtHHCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLonMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtMonthCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtDayCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLonDDCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTZMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTZPMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTZHHCur);
		GroupBox3.FlatStyle = (FlatStyle)1;
		GroupBox groupBox = GroupBox3;
		location = new Point(798, 8);
		((Control)groupBox).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox2 = GroupBox3;
		size = new Size(574, 51);
		((Control)groupBox2).Size = size;
		((Control)GroupBox3).TabIndex = 167;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "Cusp Data";
		txtTcMMcur.BackColor = Color.FromArgb(192, 255, 255);
		txtTcMMcur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcMMcur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcMMcur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcMMcur).FormattingEnabled = true;
		ComboBox obj39 = txtTcMMcur;
		location = new Point(543, 19);
		((Control)obj39).Location = location;
		((Control)txtTcMMcur).Name = "txtTcMMcur";
		ComboBox obj40 = txtTcMMcur;
		size = new Size(25, 22);
		((Control)obj40).Size = size;
		((Control)txtTcMMcur).TabIndex = 20;
		txtTcPMcur.BackColor = Color.FromArgb(192, 255, 255);
		txtTcPMcur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcPMcur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcPMcur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcPMcur).FormattingEnabled = true;
		ComboBox obj41 = txtTcPMcur;
		location = new Point(493, 19);
		((Control)obj41).Location = location;
		((Control)txtTcPMcur).Name = "txtTcPMcur";
		ComboBox obj42 = txtTcPMcur;
		size = new Size(25, 22);
		((Control)obj42).Size = size;
		((Control)txtTcPMcur).TabIndex = 18;
		txtTcHHcur.BackColor = Color.FromArgb(192, 255, 255);
		txtTcHHcur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcHHcur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcHHcur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcHHcur).FormattingEnabled = true;
		ComboBox obj43 = txtTcHHcur;
		location = new Point(518, 19);
		((Control)obj43).Location = location;
		((Control)txtTcHHcur).Name = "txtTcHHcur";
		ComboBox obj44 = txtTcHHcur;
		size = new Size(25, 22);
		((Control)obj44).Size = size;
		((Control)txtTcHHcur).TabIndex = 19;
		ComboBox7.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox7.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox7).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox7.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox7).FormattingEnabled = true;
		ComboBox comboBox3 = ComboBox7;
		location = new Point(327, 18);
		((Control)comboBox3).Location = location;
		((Control)ComboBox7).Name = "ComboBox7";
		ComboBox comboBox4 = ComboBox7;
		size = new Size(25, 22);
		((Control)comboBox4).Size = size;
		((Control)ComboBox7).TabIndex = 12;
		ComboBox7.Text = "00";
		ComboBox8.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox8.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox8).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox8.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox8).FormattingEnabled = true;
		ComboBox comboBox5 = ComboBox8;
		location = new Point(439, 18);
		((Control)comboBox5).Location = location;
		((Control)ComboBox8).Name = "ComboBox8";
		ComboBox comboBox6 = ComboBox8;
		size = new Size(25, 22);
		((Control)comboBox6).Size = size;
		((Control)ComboBox8).TabIndex = 16;
		ComboBox8.Text = "00";
		txtLatNSCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatNSCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatNSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLatNSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatNSCur).FormattingEnabled = true;
		ComboBox obj45 = txtLatNSCur;
		location = new Point(352, 18);
		((Control)obj45).Location = location;
		((Control)txtLatNSCur).Name = "txtLatNSCur";
		ComboBox obj46 = txtLatNSCur;
		size = new Size(25, 22);
		((Control)obj46).Size = size;
		((Control)txtLatNSCur).TabIndex = 13;
		txtYearCur.BackColor = Color.FromArgb(192, 255, 255);
		txtYearCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtYearCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtYearCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtYearCur).FormattingEnabled = true;
		ComboBox obj47 = txtYearCur;
		location = new Point(57, 18);
		((Control)obj47).Location = location;
		((Control)txtYearCur).Name = "txtYearCur";
		ComboBox obj48 = txtYearCur;
		size = new Size(37, 22);
		((Control)obj48).Size = size;
		((Control)txtYearCur).TabIndex = 2;
		txtLatMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLatMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatMMCur).FormattingEnabled = true;
		ComboBox obj49 = txtLatMMCur;
		location = new Point(302, 18);
		((Control)obj49).Location = location;
		((Control)txtLatMMCur).Name = "txtLatMMCur";
		ComboBox obj50 = txtLatMMCur;
		size = new Size(25, 22);
		((Control)obj50).Size = size;
		((Control)txtLatMMCur).TabIndex = 11;
		Agenow.AutoSize = true;
		((Control)Agenow).Font = new Font("Franklin Gothic Medium Cond", 9.75f);
		Agenow.ImeMode = (ImeMode)0;
		Label agenow = Agenow;
		location = new Point(186, 66);
		((Control)agenow).Location = location;
		((Control)Agenow).Name = "Agenow";
		Label agenow2 = Agenow;
		size = new Size(33, 17);
		((Control)agenow2).Size = size;
		((Control)Agenow).TabIndex = 121;
		Agenow.Text = "Age  :";
		txtSSCur.BackColor = Color.FromArgb(192, 255, 255);
		txtSSCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtSSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtSSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtSSCur).FormattingEnabled = true;
		ComboBox obj51 = txtSSCur;
		location = new Point(149, 18);
		((Control)obj51).Location = location;
		((Control)txtSSCur).Name = "txtSSCur";
		ComboBox obj52 = txtSSCur;
		size = new Size(25, 22);
		((Control)obj52).Size = size;
		((Control)txtSSCur).TabIndex = 6;
		txtLatDDCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLatDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatDDCur).FormattingEnabled = true;
		ComboBox obj53 = txtLatDDCur;
		location = new Point(275, 18);
		((Control)obj53).Location = location;
		((Control)txtLatDDCur).Name = "txtLatDDCur";
		ComboBox obj54 = txtLatDDCur;
		size = new Size(27, 22);
		((Control)obj54).Size = size;
		((Control)txtLatDDCur).TabIndex = 10;
		txtLonEWCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonEWCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonEWCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLonEWCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonEWCur).FormattingEnabled = true;
		ComboBox obj55 = txtLonEWCur;
		location = new Point(464, 18);
		((Control)obj55).Location = location;
		((Control)txtLonEWCur).Name = "txtLonEWCur";
		ComboBox obj56 = txtLonEWCur;
		size = new Size(25, 22);
		((Control)obj56).Size = size;
		((Control)txtLonEWCur).TabIndex = 17;
		txtMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMMCur).FormattingEnabled = true;
		ComboBox obj57 = txtMMCur;
		location = new Point(124, 18);
		((Control)obj57).Location = location;
		((Control)txtMMCur).Name = "txtMMCur";
		ComboBox obj58 = txtMMCur;
		size = new Size(25, 22);
		((Control)obj58).Size = size;
		((Control)txtMMCur).TabIndex = 5;
		txtHHCur.BackColor = Color.FromArgb(192, 255, 255);
		txtHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtHHCur).FormattingEnabled = true;
		ComboBox obj59 = txtHHCur;
		location = new Point(99, 18);
		((Control)obj59).Location = location;
		((Control)txtHHCur).Name = "txtHHCur";
		ComboBox obj60 = txtHHCur;
		size = new Size(25, 22);
		((Control)obj60).Size = size;
		((Control)txtHHCur).TabIndex = 4;
		txtLonMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLonMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonMMCur).FormattingEnabled = true;
		ComboBox obj61 = txtLonMMCur;
		location = new Point(414, 18);
		((Control)obj61).Location = location;
		((Control)txtLonMMCur).Name = "txtLonMMCur";
		ComboBox obj62 = txtLonMMCur;
		size = new Size(25, 22);
		((Control)obj62).Size = size;
		((Control)txtLonMMCur).TabIndex = 15;
		txtMonthCur.BackColor = Color.FromArgb(192, 255, 255);
		txtMonthCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMonthCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtMonthCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMonthCur).FormattingEnabled = true;
		ComboBox obj63 = txtMonthCur;
		location = new Point(31, 18);
		((Control)obj63).Location = location;
		((Control)txtMonthCur).Name = "txtMonthCur";
		ComboBox obj64 = txtMonthCur;
		size = new Size(25, 22);
		((Control)obj64).Size = size;
		((Control)txtMonthCur).TabIndex = 1;
		txtDayCur.BackColor = Color.FromArgb(192, 255, 255);
		txtDayCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtDayCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtDayCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtDayCur).FormattingEnabled = true;
		ComboBox obj65 = txtDayCur;
		location = new Point(5, 18);
		((Control)obj65).Location = location;
		((Control)txtDayCur).Name = "txtDayCur";
		ComboBox obj66 = txtDayCur;
		size = new Size(25, 22);
		((Control)obj66).Size = size;
		((Control)txtDayCur).TabIndex = 0;
		txtLonDDCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLonDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonDDCur).FormattingEnabled = true;
		ComboBox obj67 = txtLonDDCur;
		location = new Point(382, 18);
		((Control)obj67).Location = location;
		((Control)txtLonDDCur).Name = "txtLonDDCur";
		ComboBox obj68 = txtLonDDCur;
		size = new Size(32, 22);
		((Control)obj68).Size = size;
		((Control)txtLonDDCur).TabIndex = 14;
		txtTZMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZMMCur).FormattingEnabled = true;
		ComboBox obj69 = txtTZMMCur;
		location = new Point(231, 19);
		((Control)obj69).Location = location;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		ComboBox obj70 = txtTZMMCur;
		size = new Size(25, 22);
		((Control)obj70).Size = size;
		((Control)txtTZMMCur).TabIndex = 9;
		txtTZPMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZPMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZPMCur).FormattingEnabled = true;
		ComboBox obj71 = txtTZPMCur;
		location = new Point(181, 19);
		((Control)obj71).Location = location;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		ComboBox obj72 = txtTZPMCur;
		size = new Size(25, 22);
		((Control)obj72).Size = size;
		((Control)txtTZPMCur).TabIndex = 7;
		txtTZHHCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZHHCur).FormattingEnabled = true;
		ComboBox obj73 = txtTZHHCur;
		location = new Point(206, 19);
		((Control)obj73).Location = location;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		ComboBox obj74 = txtTZHHCur;
		size = new Size(25, 22);
		((Control)obj74).Size = size;
		((Control)txtTZHHCur).TabIndex = 8;
		((Control)Button1).Anchor = (AnchorStyles)7;
		((ButtonBase)Button1).BackColor = SystemColors.Info;
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).Font = new Font("Bookman Old Style", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = Color.FromArgb(192, 0, 0);
		Button button3 = Button1;
		location = new Point(671, 24);
		((Control)button3).Location = location;
		((Control)Button1).Name = "Button1";
		Button button4 = Button1;
		size = new Size(94, 23);
		((Control)button4).Size = size;
		((Control)Button1).TabIndex = 166;
		((ButtonBase)Button1).Text = "Print";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		((Control)Panel3).BackColor = SystemColors.Info;
		Panel3.BorderStyle = (BorderStyle)1;
		((Control)Panel3).Controls.Add((Control)(object)Label2);
		((Control)Panel3).Controls.Add((Control)(object)Panel4);
		((Control)Panel3).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Panel panel5 = Panel3;
		location = new Point(5, 115);
		((Control)panel5).Location = location;
		((Control)Panel3).Name = "Panel3";
		Panel panel6 = Panel3;
		size = new Size(375, 26);
		((Control)panel6).Size = size;
		((Control)Panel3).TabIndex = 168;
		Label2.AutoSize = true;
		((Control)Label2).ForeColor = Color.Blue;
		Label label5 = Label2;
		location = new Point(147, 5);
		((Control)label5).Location = location;
		((Control)Label2).Name = "Label2";
		Label label6 = Label2;
		size = new Size(107, 13);
		((Control)label6).Size = size;
		((Control)Label2).TabIndex = 170;
		Label2.Text = "Transit of Planets";
		Panel4.BorderStyle = (BorderStyle)1;
		Panel panel7 = Panel4;
		location = new Point(375, -1);
		((Control)panel7).Location = location;
		((Control)Panel4).Name = "Panel4";
		Panel panel8 = Panel4;
		size = new Size(170, 26);
		((Control)panel8).Size = size;
		((Control)Panel4).TabIndex = 169;
		((Control)Panel9).BackColor = SystemColors.Info;
		Panel9.BorderStyle = (BorderStyle)1;
		((Control)Panel9).Controls.Add((Control)(object)Label4);
		((Control)Panel9).Controls.Add((Control)(object)Panel10);
		((Control)Panel9).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Panel panel9 = Panel9;
		location = new Point(591, 115);
		((Control)panel9).Location = location;
		((Control)Panel9).Name = "Panel9";
		Panel panel10 = Panel9;
		size = new Size(172, 26);
		((Control)panel10).Size = size;
		((Control)Panel9).TabIndex = 172;
		((Control)Label4).Anchor = (AnchorStyles)15;
		Label4.AutoSize = true;
		((Control)Label4).ForeColor = Color.FromArgb(0, 192, 0);
		Label label7 = Label4;
		location = new Point(33, 5);
		((Control)label7).Location = location;
		((Control)Label4).Name = "Label4";
		Label label8 = Label4;
		size = new Size(77, 13);
		((Control)label8).Size = size;
		((Control)Label4).TabIndex = 172;
		Label4.Text = "Asc Position";
		Panel10.BorderStyle = (BorderStyle)1;
		Panel panel11 = Panel10;
		location = new Point(375, -1);
		((Control)panel11).Location = location;
		((Control)Panel10).Name = "Panel10";
		Panel panel12 = Panel10;
		size = new Size(170, 26);
		((Control)panel12).Size = size;
		((Control)Panel10).TabIndex = 169;
		((Control)Panel7).BackColor = SystemColors.Info;
		Panel7.BorderStyle = (BorderStyle)1;
		((Control)Panel7).Controls.Add((Control)(object)Label3);
		((Control)Panel7).Controls.Add((Control)(object)Panel8);
		((Control)Panel7).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Panel panel13 = Panel7;
		location = new Point(379, 115);
		((Control)panel13).Location = location;
		((Control)Panel7).Name = "Panel7";
		Panel panel14 = Panel7;
		size = new Size(215, 26);
		((Control)panel14).Size = size;
		((Control)Panel7).TabIndex = 171;
		((Control)Label3).Anchor = (AnchorStyles)15;
		Label3.AutoSize = true;
		((Control)Label3).ForeColor = Color.Fuchsia;
		Label label9 = Label3;
		location = new Point(69, 5);
		((Control)label9).Location = location;
		((Control)Label3).Name = "Label3";
		Label label10 = Label3;
		size = new Size(87, 13);
		((Control)label10).Size = size;
		((Control)Label3).TabIndex = 171;
		Label3.Text = "Moon Position";
		Panel8.BorderStyle = (BorderStyle)1;
		Panel panel15 = Panel8;
		location = new Point(375, -1);
		((Control)panel15).Location = location;
		((Control)Panel8).Name = "Panel8";
		Panel panel16 = Panel8;
		size = new Size(170, 26);
		((Control)panel16).Size = size;
		((Control)Panel8).TabIndex = 169;
		PrintPreviewDialog printPreviewDialog = PrintPreviewDialog1;
		size = new Size(0, 0);
		printPreviewDialog.AutoScrollMargin = size;
		PrintPreviewDialog printPreviewDialog2 = PrintPreviewDialog1;
		size = new Size(0, 0);
		printPreviewDialog2.AutoScrollMinSize = size;
		PrintPreviewDialog printPreviewDialog3 = PrintPreviewDialog1;
		size = new Size(400, 300);
		((Form)printPreviewDialog3).ClientSize = size;
		PrintPreviewDialog1.Enabled = true;
		PrintPreviewDialog1.Icon = (Icon)componentResourceManager.GetObject("PrintPreviewDialog1.Icon");
		((Control)PrintPreviewDialog1).Name = "PrintPreviewDialog1";
		PrintPreviewDialog1.Visible = false;
		KalachakramTable.AllowUserToAddRows = false;
		KalachakramTable.AllowUserToDeleteRows = false;
		KalachakramTable.AllowUserToResizeColumns = false;
		KalachakramTable.AllowUserToResizeRows = false;
		val22.BackColor = Color.FromArgb(255, 255, 128);
		KalachakramTable.AlternatingRowsDefaultCellStyle = val22;
		KalachakramTable.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		KalachakramTable.BackgroundColor = SystemColors.ButtonHighlight;
		val23.Alignment = (DataGridViewContentAlignment)16;
		val23.BackColor = Color.MediumSpringGreen;
		val23.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val23.ForeColor = SystemColors.WindowText;
		val23.SelectionBackColor = SystemColors.Highlight;
		val23.SelectionForeColor = SystemColors.HighlightText;
		val23.WrapMode = (DataGridViewTriState)1;
		KalachakramTable.ColumnHeadersDefaultCellStyle = val23;
		KalachakramTable.ColumnHeadersHeight = 22;
		KalachakramTable.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[15]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn40,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)DataGridViewTextBoxColumn7
		});
		val24.Alignment = (DataGridViewContentAlignment)16;
		val24.BackColor = SystemColors.Window;
		val24.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val24.ForeColor = SystemColors.ControlText;
		val24.SelectionBackColor = Color.White;
		val24.SelectionForeColor = Color.Black;
		val24.WrapMode = (DataGridViewTriState)2;
		KalachakramTable.DefaultCellStyle = val24;
		KalachakramTable.EditMode = (DataGridViewEditMode)1;
		KalachakramTable.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView kalachakramTable = KalachakramTable;
		location = new Point(766, 71);
		((Control)kalachakramTable).Location = location;
		((Control)KalachakramTable).Name = "KalachakramTable";
		KalachakramTable.ReadOnly = true;
		KalachakramTable.RowHeadersVisible = false;
		val25.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val25.ForeColor = Color.Black;
		val25.SelectionBackColor = Color.White;
		val25.SelectionForeColor = Color.Black;
		KalachakramTable.RowsDefaultCellStyle = val25;
		KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		KalachakramTable.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		KalachakramTable.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		KalachakramTable.RowTemplate.Height = 19;
		KalachakramTable.SelectionMode = (DataGridViewSelectionMode)1;
		KalachakramTable.ShowCellToolTips = false;
		DataGridView kalachakramTable2 = KalachakramTable;
		size = new Size(601, 517);
		((Control)kalachakramTable2).Size = size;
		((Control)KalachakramTable).TabIndex = 173;
		((Control)KalachakramTable).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).FillWeight = 167.6829f;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Name = "DataGridViewTextBoxColumn32";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).ReadOnly = true;
		DataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Width = 27;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Name = "DataGridViewTextBoxColumn33";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).ReadOnly = true;
		DataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).ReadOnly = true;
		DataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "DLName";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 80;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 25;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "N.Rasi";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Name = "DataGridViewTextBoxColumn38";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).ReadOnly = true;
		DataGridViewTextBoxColumn38.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).FillWeight = 120.8372f;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).ReadOnly = true;
		DataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).ReadOnly = true;
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Width = 25;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).ReadOnly = true;
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).ReadOnly = true;
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "STName";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 80;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 25;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "N.Rasi";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "A/U/N/S";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 40;
		Label6.AutoSize = true;
		Label label11 = Label6;
		location = new Point(1277, 22);
		((Control)label11).Location = location;
		((Control)Label6).Name = "Label6";
		Label label12 = Label6;
		size = new Size(39, 13);
		((Control)label12).Size = size;
		((Control)Label6).TabIndex = 175;
		Label6.Text = "Label6";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = SystemColors.ButtonHighlight;
		size = new Size(1426, 669);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)KalachakramTable);
		((Control)this).Controls.Add((Control)(object)Panel7);
		((Control)this).Controls.Add((Control)(object)Panel9);
		((Control)this).Controls.Add((Control)(object)Panel3);
		((Control)this).Controls.Add((Control)(object)Panel2);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Control)this).Controls.Add((Control)(object)Lang);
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
		((Control)this).Controls.Add((Control)(object)DataGridView10);
		((Control)this).Name = "frm9daysTransit";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "9 Days Transit Analysis www.baskaraastrology.co.in";
		((ISupportInitialize)DataGridView10).EndInit();
		((Control)Panel1).ResumeLayout(false);
		((Control)Panel1).PerformLayout();
		((Control)Panel2).ResumeLayout(false);
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((Control)Panel3).ResumeLayout(false);
		((Control)Panel3).PerformLayout();
		((Control)Panel9).ResumeLayout(false);
		((Control)Panel9).PerformLayout();
		((Control)Panel7).ResumeLayout(false);
		((Control)Panel7).PerformLayout();
		((ISupportInitialize)KalachakramTable).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void panchangam_single_PadaChange()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		((Control)this).Cursor = Cursors.WaitCursor;
		DataGridView10.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView10.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView10.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[8] { 4, 2, 5, 3, 6, 0, 0, 0 };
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
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
		ihour = 0.0 + (double)num6 / 3600.0;
		double num10 = Conversions.ToDouble(cmbTzHH.Text) + Conversions.ToDouble(cmbTzMM.Text) / 60.0;
		if (Operators.CompareString(cmbTzPM.Text, "-", false) == 0)
		{
			num10 *= -1.0;
		}
		checked
		{
			int num11 = default(int);
			num7 = Module1.swe_julday(num3, num2, num + num11, ihour, 1);
			double num12 = ModFunc.KB_Ayanamsa(num7);
			int num13 = Module1.swe_day_of_week(num7);
			double num14 = Module1.swe_sidtime(num7);
			num14 += 5.5;
			long num15 = Module1.swe_calc_ut(num7, 1, 320, ref array2[0], ref serr);
			double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array2[0] - num12) + num8);
			string text = Conversions.ToString(ModFunc.kp_StarPada(posVal));
			int num16 = 0;
			int num17 = num9;
			string text2 = "";
			num9 = 0;
			int num18 = 0;
			int num26;
			int num23;
			do
			{
				int num19 = 0;
				int num25;
				do
				{
					text = "";
					int num20 = 0;
					int num24;
					do
					{
						int num21 = 0;
						int num22;
						do
						{
							ihour = (double)num20 + (double)num21 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + num18, ihour, 1);
							num15 = Module1.swe_calc_ut(num7, array[num19], 320, ref array2[0], ref serr);
							num12 = ModFunc.KB_Ayanamsa(num7);
							posVal = array2[0];
							isRe[0] = array2[3];
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num12));
							if (Operators.CompareString(text, Conversions.ToString(ModFunc.kp_StarPada(posVal)), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName_1(num19, isRe[0])), false) == 0)
									{
										juldmp[num16] = num7;
										num16++;
										DataGridView10.Rows.Add(new object[8]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
											Conversions.ToString(ModFunc.kp_StarPada(posVal)),
											ModFunc.kp_RevJday(num7)
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName_1(num19, isRe[0])), false) == 0)
								{
									juldmp[num16] = num7;
									num16++;
									DataGridView10.Rows.Add(new object[9]
									{
										ModFunc.kp_PlanetName_1(num19, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
										Conversions.ToString(ModFunc.kp_StarPada(posVal)),
										ModFunc.kp_RevJday(num7),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView10.Rows.Add(new object[9]
									{
										ModFunc.kp_PlanetName_1(num19, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
										Conversions.ToString(ModFunc.kp_StarPada(posVal)),
										ModFunc.kp_RevJday(num7),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = Conversions.ToString(ModFunc.kp_StarPada(posVal));
							text2 = Strings.UCase(ModFunc.kp_PlanetName_1(num19, isRe[0]));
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
					num19++;
					num25 = num19;
					num23 = 4;
				}
				while (num25 <= num23);
				num18++;
				num26 = num18;
				num23 = 8;
			}
			while (num26 <= num23);
			double[] array4 = new double[13];
			double[] array5 = new double[12];
			double[] array6 = new double[10];
			int num27 = 1;
			int num28 = Conversions.ToInteger(cmbLonDeg.Text);
			int num29 = Conversions.ToInteger(cmbLonMin.Text);
			string text3 = Strings.Trim(cmbLonEW.Text);
			int num30 = Conversions.ToInteger(cmbLatDeg.Text);
			int num31 = Conversions.ToInteger(cmbLatMin.Text);
			string text4 = Strings.Trim(cmbLatNS.Text);
			bool flag = true;
			double num32 = (double)num30 + (double)num31 / 60.0;
			if (flag)
			{
				num32 = ModFunc.kp_GeoCorr(num32);
			}
			if (Operators.CompareString(Strings.UCase(text4), "S", false) == 0)
			{
				num32 *= -1.0;
			}
			double num33 = (double)num28 + (double)num29 / 60.0;
			if (Operators.CompareString(Strings.UCase(text3), "W", false) == 0)
			{
				num33 *= -1.0;
			}
			int num34 = 0;
			double[] array7 = new double[101];
			int num35 = num16 - 1;
			int num36 = 0;
			while (true)
			{
				int num37 = num36;
				num23 = num35;
				if (num37 > num23)
				{
					break;
				}
				num15 = Module1.swe_calc_ut(juldmp[num36], 1, 256, ref array2[0], ref serr);
				long num38 = Module1.swe_houses(juldmp[num36], num32, num33, 80, ref array4[0], ref array6[0]);
				array5[0] = ModHpFunc.hp_Rnd0To360v(array4[1] - num12);
				posVal = array2[0];
				isRe[0] = array2[3];
				posVal = (array7[num34] = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num12)));
				num34++;
				DataGridView10.Rows[num36].Cells[9].Value = ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[10].Value = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[11].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
				DataGridView10.Rows[num36].Cells[12].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0);
				DataGridView10.Rows[num36].Cells[13].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(posVal)), 0.0);
				DataGridView10.Rows[num36].Cells[15].Value = ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array5[0], isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[16].Value = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array5[0], isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[17].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array5[0], isSubSub: false)), 0.0);
				DataGridView10.Rows[num36].Cells[18].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array5[0], isSubSub: true)), 0.0);
				num36++;
			}
			int num39 = DataGridView10.Rows.Count - 1;
			int num40 = 0;
			while (true)
			{
				int num41 = num40;
				num23 = num39;
				if (num41 > num23)
				{
					break;
				}
				string text5 = Conversions.ToString(DataGridView10.Rows[num40].Cells[9].Value);
				string text6 = Conversions.ToString(DataGridView10.Rows[num40].Cells[10].Value);
				string text7 = Conversions.ToString(DataGridView10.Rows[num40].Cells[11].Value);
				string text8 = Conversions.ToString(DataGridView10.Rows[num40].Cells[12].Value);
				int num42 = 0;
				int num54;
				do
				{
					string text9 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num42]];
					int num43 = 0;
					int num53;
					do
					{
						string text10 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num42, num43]];
						int num44 = 0;
						int num52;
						do
						{
							string text11 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num42, num43, num44]];
							int num45 = 0;
							int num51;
							do
							{
								string text12 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.sDasL[num42, num43, num44, num45]];
								if ((Operators.CompareString(text5, text9, false) == 0) & (Operators.CompareString(text6, text10, false) == 0) & (Operators.CompareString(text7, text11, false) == 0) & (Operators.CompareString(text8, text12, false) == 0))
								{
									string text13 = Conversions.ToString(mlbor + sDasaBor[num42, num43, num44, num45]);
									int num46 = ((num45 != 0) ? ((int)Math.Round(ModFunc.kp_DasaShesha_01(mlbor + sDasaBor[num42, num43, num44, Conversions.ToInteger(Interaction.IIf(num45 - 1 > 0, (object)(num45 - 1), (object)0))]))) : ((int)Math.Round(ModFunc.kp_DasaShesha_01(mlbor + sDasaBor[num42, num43, Conversions.ToInteger(Interaction.IIf(num44 - 1 > 0, (object)(num44 - 1), (object)0)), num45]))));
									int num47 = (int)Math.Round(ModFunc.kp_DasaShesha_01(array7[num40]) - (double)num46);
									double num48 = bDasaBor[num42, num43];
									double num49 = aDasaBor[num42, num43, num44];
									double num50 = sDasaBor[num42, num43, num44, num45];
									if (num45 < 8)
									{
										string value = ((!(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45 + 1] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47 > 0.0)) ? Conversions.ToString((double)num47 - Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45 + 1] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45])) : Conversions.ToString(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45 + 1] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47));
										DataGridView10.Rows[num40].Cells[14].Value = value;
									}
									else
									{
										string value2 = ((!(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44 + 1, 0] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47 > 0.0)) ? Conversions.ToString((double)num47 - Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44 + 1, 0] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45])) : Conversions.ToString(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44 + 1, 0] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47));
										DataGridView10.Rows[num40].Cells[14].Value = value2;
									}
								}
								num45++;
								num51 = num45;
								num23 = 8;
							}
							while (num51 <= num23);
							num44++;
							num52 = num44;
							num23 = 8;
						}
						while (num52 <= num23);
						num43++;
						num53 = num43;
						num23 = 8;
					}
					while (num53 <= num23);
					num42++;
					num54 = num42;
					num23 = 8;
				}
				while (num54 <= num23);
				num40++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void panchangam_single_SubChange()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		((Control)this).Cursor = Cursors.WaitCursor;
		DataGridView10.Rows.Clear();
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView10.RowsDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView10.RowsDefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		int[] array = new int[8] { 4, 2, 5, 3, 6, 0, 0, 0 };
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
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
		ihour = 0.0 + (double)num6 / 3600.0;
		double num10 = Conversions.ToDouble(cmbTzHH.Text) + Conversions.ToDouble(cmbTzMM.Text) / 60.0;
		if (Operators.CompareString(cmbTzPM.Text, "-", false) == 0)
		{
			num10 *= -1.0;
		}
		checked
		{
			int num11 = default(int);
			num7 = Module1.swe_julday(num3, num2, num + num11, ihour, 1);
			double num12 = ModFunc.KB_Ayanamsa(num7);
			int num13 = Module1.swe_day_of_week(num7);
			double num14 = Module1.swe_sidtime(num7);
			num14 += 5.5;
			long num15 = Module1.swe_calc_ut(num7, 1, 320, ref array2[0], ref serr);
			double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array2[0] - num12) + num8);
			string text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
			int num16 = 0;
			int num17 = num9;
			string text2 = "";
			num9 = 0;
			int num18 = 0;
			int num26;
			int num23;
			do
			{
				int num19 = 0;
				int num25;
				do
				{
					text = "";
					int num20 = 0;
					int num24;
					do
					{
						int num21 = 0;
						int num22;
						do
						{
							ihour = (double)num20 + (double)num21 / 60.0 + (double)num6 / 3600.0;
							num7 = Module1.swe_julday(num3, num2, num + num18, ihour, 1);
							num15 = Module1.swe_calc_ut(num7, array[num19], 320, ref array2[0], ref serr);
							num12 = ModFunc.KB_Ayanamsa(num7);
							posVal = array2[0];
							isRe[0] = array2[3];
							posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num12));
							if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
							{
								if (ihour == 0.0)
								{
									if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName_1(num19, isRe[0])), false) == 0)
									{
										juldmp[num16] = num7;
										num16++;
										DataGridView10.Rows.Add(new object[9]
										{
											"",
											ModHpFunc.hp_FormalDegSh(posVal),
											ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
											ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
											Conversions.ToString(ModFunc.kp_StarPada(posVal)),
											ModFunc.kp_RevJday(num7),
											""
										});
									}
								}
								else if (Operators.CompareString(text2, Strings.UCase(ModFunc.kp_PlanetName_1(num19, isRe[0])), false) == 0)
								{
									juldmp[num16] = num7;
									num16++;
									DataGridView10.Rows.Add(new object[9]
									{
										ModFunc.kp_PlanetName_1(num19, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
										Conversions.ToString(ModFunc.kp_StarPada(posVal)),
										ModFunc.kp_RevJday(num7),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
								else
								{
									DataGridView10.Rows.Add(new object[9]
									{
										ModFunc.kp_PlanetName_1(num19, isRe[0]),
										ModHpFunc.hp_FormalDegSh(posVal),
										ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
										ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0),
										Conversions.ToString(ModFunc.kp_StarPada(posVal)),
										ModFunc.kp_RevJday(num7),
										ModHpFunc.hp_FormalDegSh_01(ihour + 5.5)
									});
								}
							}
							text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
							text2 = Strings.UCase(ModFunc.kp_PlanetName_1(num19, isRe[0]));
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
					num19++;
					num25 = num19;
					num23 = 4;
				}
				while (num25 <= num23);
				num18++;
				num26 = num18;
				num23 = 8;
			}
			while (num26 <= num23);
			double[] array4 = new double[13];
			double[] array5 = new double[12];
			double[] array6 = new double[10];
			int num27 = 1;
			int num28 = Conversions.ToInteger(cmbLonDeg.Text);
			int num29 = Conversions.ToInteger(cmbLonMin.Text);
			string text3 = Strings.Trim(cmbLonEW.Text);
			int num30 = Conversions.ToInteger(cmbLatDeg.Text);
			int num31 = Conversions.ToInteger(cmbLatMin.Text);
			string text4 = Strings.Trim(cmbLatNS.Text);
			bool flag = true;
			double num32 = (double)num30 + (double)num31 / 60.0;
			if (flag)
			{
				num32 = ModFunc.kp_GeoCorr(num32);
			}
			if (Operators.CompareString(Strings.UCase(text4), "S", false) == 0)
			{
				num32 *= -1.0;
			}
			double num33 = (double)num28 + (double)num29 / 60.0;
			if (Operators.CompareString(Strings.UCase(text3), "W", false) == 0)
			{
				num33 *= -1.0;
			}
			int num34 = 0;
			double[] array7 = new double[101];
			int num35 = num16 - 1;
			int num36 = 0;
			while (true)
			{
				int num37 = num36;
				num23 = num35;
				if (num37 > num23)
				{
					break;
				}
				num15 = Module1.swe_calc_ut(juldmp[num36], 1, 256, ref array2[0], ref serr);
				long num38 = Module1.swe_houses(juldmp[num36], num32, num33, 80, ref array4[0], ref array6[0]);
				array5[0] = ModHpFunc.hp_Rnd0To360v(array4[1] - num12);
				posVal = array2[0];
				isRe[0] = array2[3];
				posVal = (array7[num34] = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(posVal - num12)));
				num34++;
				DataGridView10.Rows[num36].Cells[9].Value = ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[10].Value = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[11].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0);
				DataGridView10.Rows[num36].Cells[12].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0);
				DataGridView10.Rows[num36].Cells[13].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(posVal)), 0.0);
				DataGridView10.Rows[num36].Cells[15].Value = ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array5[0], isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[16].Value = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array5[0], isDasa: false), 0.0);
				DataGridView10.Rows[num36].Cells[17].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array5[0], isSubSub: false)), 0.0);
				DataGridView10.Rows[num36].Cells[18].Value = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array5[0], isSubSub: true)), 0.0);
				num36++;
			}
			int num39 = DataGridView10.Rows.Count - 1;
			int num40 = 0;
			while (true)
			{
				int num41 = num40;
				num23 = num39;
				if (num41 > num23)
				{
					break;
				}
				string text5 = Conversions.ToString(DataGridView10.Rows[num40].Cells[9].Value);
				string text6 = Conversions.ToString(DataGridView10.Rows[num40].Cells[10].Value);
				string text7 = Conversions.ToString(DataGridView10.Rows[num40].Cells[11].Value);
				string text8 = Conversions.ToString(DataGridView10.Rows[num40].Cells[12].Value);
				int num42 = 0;
				int num54;
				do
				{
					string text9 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num42]];
					int num43 = 0;
					int num53;
					do
					{
						string text10 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num42, num43]];
						int num44 = 0;
						int num52;
						do
						{
							string text11 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num42, num43, num44]];
							int num45 = 0;
							int num51;
							do
							{
								string text12 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.sDasL[num42, num43, num44, num45]];
								if ((Operators.CompareString(text5, text9, false) == 0) & (Operators.CompareString(text6, text10, false) == 0) & (Operators.CompareString(text7, text11, false) == 0) & (Operators.CompareString(text8, text12, false) == 0))
								{
									string text13 = Conversions.ToString(mlbor + sDasaBor[num42, num43, num44, num45]);
									int num46 = ((num45 != 0) ? ((int)Math.Round(ModFunc.kp_DasaShesha_01(mlbor + sDasaBor[num42, num43, num44, Conversions.ToInteger(Interaction.IIf(num45 - 1 > 0, (object)(num45 - 1), (object)0))]))) : ((int)Math.Round(ModFunc.kp_DasaShesha_01(mlbor + sDasaBor[num42, num43, Conversions.ToInteger(Interaction.IIf(num44 - 1 > 0, (object)(num44 - 1), (object)0)), num45]))));
									int num47 = (int)Math.Round(ModFunc.kp_DasaShesha_01(array7[num40]) - (double)num46);
									double num48 = bDasaBor[num42, num43];
									double num49 = aDasaBor[num42, num43, num44];
									double num50 = sDasaBor[num42, num43, num44, num45];
									if (num45 < 8)
									{
										string value = ((!(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45 + 1] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47 > 0.0)) ? Conversions.ToString((double)num47 - Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45 + 1] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45])) : Conversions.ToString(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45 + 1] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47));
										DataGridView10.Rows[num40].Cells[14].Value = value;
									}
									else
									{
										string value2 = ((!(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44 + 1, 0] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47 > 0.0)) ? Conversions.ToString((double)num47 - Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44 + 1, 0] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45])) : Conversions.ToString(Conversion.Int(MyProject.Forms.FrmMain.sDas[num42, num43, num44 + 1, 0] - MyProject.Forms.FrmMain.sDas[num42, num43, num44, num45]) - (double)num47));
										DataGridView10.Rows[num40].Cells[14].Value = value2;
									}
								}
								num45++;
								num51 = num45;
								num23 = 8;
							}
							while (num51 <= num23);
							num44++;
							num52 = num44;
							num23 = 8;
						}
						while (num52 <= num23);
						num43++;
						num53 = num43;
						num23 = 8;
					}
					while (num53 <= num23);
					num42++;
					num54 = num42;
					num23 = 8;
				}
				while (num54 <= num23);
				num40++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void Button4_Click_1(object sender, EventArgs e)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Array.Clear(juldmp, 0, juldmp.Length);
		if (MyProject.Forms.FrmMain.DGV_Dasa.RowCount == 0)
		{
			Interaction.MsgBox((object)"Kindly Execute the Horoscope then Run this Program", (MsgBoxStyle)16, (object)"9 Days Transit www.baskaraastrology.co.in");
			return;
		}
		A05_calcDasa();
		DataGridView10.Rows.Clear();
		if (ComboBox1.SelectedIndex == 0)
		{
			panchangam_single_SubChange();
		}
		if (ComboBox1.SelectedIndex == 1)
		{
			panchangam_single_PadaChange();
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (MyProject.Forms.FrmLagna_dasa_Change.RP.RowCount == 0)
		{
			Interaction.MsgBox((object)"Kindly Click the Table Row for Generating Transit chart then Select Print", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return;
		}
		prdA4Portrait.DefaultPageSettings.Landscape = false;
		prdA4Portrait.DefaultPageSettings.Margins = new Margins(20, 0, 0, 0);
		prdA4Portrait.OriginAtMargins = true;
		prdA4Portrait.Print();
	}

	private void prdA4Portrait_PrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_004c: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected O, but got Unknown
		//IL_0193: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0657: Expected O, but got Unknown
		//IL_066a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Expected O, but got Unknown
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Expected O, but got Unknown
		//IL_09ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f6: Expected O, but got Unknown
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b75: Expected O, but got Unknown
		//IL_0d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d70: Expected O, but got Unknown
		//IL_0be3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf2: Invalid comparison between Unknown and I4
		//IL_0bf4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Invalid comparison between Unknown and I4
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f22: Expected O, but got Unknown
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Invalid comparison between Unknown and I4
		//IL_0fa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb7: Invalid comparison between Unknown and I4
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c26: Invalid comparison between Unknown and I4
		//IL_0fb9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbd: Invalid comparison between Unknown and I4
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe5: Invalid comparison between Unknown and I4
		//IL_0fe7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0feb: Invalid comparison between Unknown and I4
		Color darkBlue = Color.DarkBlue;
		Brush val = (Brush)new SolidBrush(darkBlue);
		Font val2 = (Font)Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)new Font("SM-TAMIL-17", 10f, (FontStyle)0), (object)new Font("Bookmn Old Style", 9f, (FontStyle)0));
		Margins margins = prdA4Portrait.DefaultPageSettings.Margins;
		int left = margins.Left;
		int right = margins.Right;
		int top = margins.Top;
		int bottom = margins.Bottom;
		margins = null;
		PaperSize paperSize = prdA4Portrait.DefaultPageSettings.PaperSize;
		checked
		{
			int width = paperSize.Width - left - right;
			int num = paperSize.Height - top - bottom;
			paperSize = null;
			StringFormat val3 = new StringFormat();
			val3.Alignment = (StringAlignment)1;
			val3.LineAlignment = (StringAlignment)1;
			Font val4 = new Font("Arial", 8f, (FontStyle)1);
			Rectangle rectangle = new Rectangle(left, right - 120, width, 150);
			string text = MyProject.Forms.FrmMain.AstrologerName + "\r\n" + MyProject.Forms.FrmMain.AstrologerAddress1;
			e.Graphics.DrawString(text, val4, Brushes.Blue, (RectangleF)rectangle, val3);
			DataGridView dataGridView = DataGridView10;
			dataGridView.ColumnHeadersDefaultCellStyle.Font = (Font)Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)new Font("SM-TAMIL-17", 9f, (FontStyle)0), (object)new Font("Bookman Old", 8f, (FontStyle)0));
			dataGridView.Columns[0].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"fpuf", (object)"Pln"));
			dataGridView.Columns[1].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"gh.,", (object)"Deg"));
			dataGridView.Columns[2].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"tPL", (object)"SGL"));
			dataGridView.Columns[3].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"el;", (object)"STL"));
			dataGridView.Columns[4].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"cg", (object)"SBL"));
			dataGridView.Columns[5].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"cc", (object)"SSL"));
			dataGridView.Columns[6].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"M.Nj", (object)"S.Date"));
			dataGridView.Columns[7].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"M.Ne", (object)"S.Time"));
			dataGridView.Columns[8].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"tPL", (object)"SGN"));
			dataGridView.Columns[9].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"el;", (object)"STL"));
			dataGridView.Columns[10].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"cg", (object)"SBL"));
			dataGridView.Columns[11].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"cc", (object)"SSL"));
			dataGridView.Columns[12].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"#r;", (object)"SSSL"));
			dataGridView.Columns[13].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)",.eh", (object)"R.Days"));
			dataGridView.Columns[14].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"tPL", (object)"SGL"));
			dataGridView.Columns[15].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"jrh", (object)"Das"));
			dataGridView.Columns[16].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"Gj;", (object)"Bhu"));
			dataGridView.Columns[17].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"me;", (object)"Ant"));
			dataGridView = null;
			DataGridView rP = MyProject.Forms.FrmLagna_dasa_Change.RP;
			rP.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP.Columns[0].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"gh", (object)"CS"));
			rP.Columns[1].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"tPL", (object)"Sgl"));
			rP.Columns[2].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"jrh", (object)"Das"));
			rP.Columns[3].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"Gj;", (object)"Bhu"));
			rP.Columns[4].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"me;", (object)"Ant"));
			rP.Columns[5].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"gh.f.tp", (object)"DMS"));
			rP.Columns[6].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"fpuf", (object)"Pln"));
			rP.Columns[7].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)",U", (object)"Oc"));
			rP.Columns[8].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"tPL", (object)"Sgn"));
			rP.Columns[9].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"el;", (object)"Stl"));
			rP.Columns[10].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"cg", (object)"Sbl"));
			rP.Columns[11].HeaderText = Conversions.ToString(Interaction.IIf(Operators.CompareString(Lang.Text, "Tamil", false) == 0, (object)"cc", (object)"Ssl"));
			rP = null;
			StringFormat val5 = new StringFormat((StringFormatFlags)8192);
			val5.LineAlignment = (StringAlignment)1;
			val5.Trimming = (StringTrimming)3;
			int num2 = 50;
			int num3 = 150;
			int num4 = 0;
			Pen darkGray = Pens.DarkGray;
			int num5 = 0;
			Rectangle rectangle2;
			if (true)
			{
				DataGridViewRow val6 = DataGridView10.Rows[num5];
				num3 = 30;
				foreach (DataGridViewCell item in (BaseCollection)val6.Cells)
				{
					DataGridViewCell val7 = item;
					if (val7.Visible)
					{
						rectangle2 = new Rectangle(num3, num2, val7.Size.Width * 1, val7.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightSkyBlue, rectangle2);
						e.Graphics.DrawRectangle(Pens.LightSkyBlue, rectangle2);
						val5.Alignment = (StringAlignment)0;
						rectangle2.Offset(2, 0);
						e.Graphics.DrawString(DataGridView10.Columns[val7.ColumnIndex].HeaderText, val2, val, (RectangleF)rectangle2, val5);
						num3 += rectangle2.Width;
						num4 = Math.Max(num4, rectangle2.Height);
					}
				}
				num2 += num4;
			}
			bool flag = false;
			int num6 = num5;
			int num7 = DataGridView10.RowCount - 1;
			int num8 = num6;
			while (true)
			{
				int num9 = num8;
				int num10 = num7;
				if (num9 > num10 || DataGridView10.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val6 = DataGridView10.Rows[num8];
				num3 = 30;
				num4 = 0;
				foreach (DataGridViewCell item2 in (BaseCollection)val6.Cells)
				{
					DataGridViewCell val8 = item2;
					if (val8.Visible)
					{
						rectangle2 = new Rectangle(num3, num2, val8.Size.Width * 1, val8.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightSkyBlue, rectangle2);
						DataGridViewContentAlignment alignment = DataGridView10.Columns[val8.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment == 1024 || (int)alignment == 64)
							{
								val5.Alignment = (StringAlignment)2;
								rectangle2.Offset(-1, 0);
							}
							else if ((int)alignment == 512 || (int)alignment == 32)
							{
								val5.Alignment = (StringAlignment)1;
							}
							else
							{
								val5.Alignment = (StringAlignment)0;
								rectangle2.Offset(2, 0);
							}
							e.Graphics.DrawString(val8.FormattedValue.ToString(), val2, val, (RectangleF)rectangle2, val5);
						}
						num3 += rectangle2.Width;
						num4 = Math.Max(num4, rectangle2.Height);
					}
				}
				num2 += num4;
				num5 = num8 + 1;
				if (num2 + num4 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			num5 = 0;
			flag = true;
			num2 = 450;
			if (flag)
			{
				DataGridViewRow val6 = MyProject.Forms.FrmLagna_dasa_Change.RP.Rows[num5];
				num3 = 70;
				foreach (DataGridViewCell item3 in (BaseCollection)val6.Cells)
				{
					DataGridViewCell val9 = item3;
					if (val9.Visible)
					{
						rectangle2 = new Rectangle(num3, num2, (int)Math.Round((double)val9.Size.Width * 1.2), val9.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightSkyBlue, rectangle2);
						e.Graphics.DrawRectangle(Pens.LightSkyBlue, rectangle2);
						val5.Alignment = (StringAlignment)0;
						rectangle2.Offset(2, 0);
						e.Graphics.DrawString(MyProject.Forms.FrmLagna_dasa_Change.RP.Columns[val9.ColumnIndex].HeaderText, val2, val, (RectangleF)rectangle2, val5);
						num3 += rectangle2.Width;
						num4 = Math.Max(num4, rectangle2.Height);
					}
				}
				num2 += num4;
			}
			flag = false;
			int num11 = num5;
			int num12 = MyProject.Forms.FrmLagna_dasa_Change.RP.RowCount - 1;
			num8 = num11;
			while (true)
			{
				int num13 = num8;
				int num10 = num12;
				if (num13 > num10 || MyProject.Forms.FrmLagna_dasa_Change.RP.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val6 = MyProject.Forms.FrmLagna_dasa_Change.RP.Rows[num8];
				num4 = 0;
				num3 = 70;
				foreach (DataGridViewCell item4 in (BaseCollection)val6.Cells)
				{
					DataGridViewCell val10 = item4;
					if (val10.Visible)
					{
						rectangle2 = new Rectangle(num3, num2, (int)Math.Round((double)val10.Size.Width * 1.2), val10.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightSkyBlue, rectangle2);
						DataGridViewContentAlignment alignment2 = MyProject.Forms.FrmLagna_dasa_Change.RP.Columns[val10.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment2 == 1024 || (int)alignment2 == 64)
							{
								val5.Alignment = (StringAlignment)2;
								rectangle2.Offset(-1, 0);
							}
							else if ((int)alignment2 == 512 || (int)alignment2 == 32)
							{
								val5.Alignment = (StringAlignment)1;
							}
							else
							{
								val5.Alignment = (StringAlignment)0;
								rectangle2.Offset(2, 0);
							}
							e.Graphics.DrawString(val10.FormattedValue.ToString(), val2, val, (RectangleF)rectangle2, val5);
						}
						num3 += rectangle2.Width;
						num4 = Math.Max(num4, rectangle2.Height);
					}
				}
				num2 += num4;
				num5 = num8 + 1;
				if (num2 + num4 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = false;
					break;
				}
				num8++;
			}
		}
	}

	private void A05_calcDasa()
	{
		double num = MyProject.Forms.FrmMain.pPos[1];
		double num2 = MyProject.Forms.FrmMain.julDateLocal;
		double num3 = 1.0;
		double[,] array = new double[9, 9];
		byte b = 0;
		byte num5;
		byte b3;
		do
		{
			byte b2 = 0;
			checked
			{
				byte num4;
				do
				{
					array[b, ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b + b2)))] = modGlobal.dasaYears[b] * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b + b2)))] / 120.0);
					b2 = (byte)unchecked((uint)(b2 + 1));
					num4 = b2;
					b3 = 8;
				}
				while (unchecked((uint)num4 <= (uint)b3));
				b = (byte)unchecked((uint)(b + 1));
				num5 = b;
				b3 = 8;
			}
		}
		while ((uint)num5 <= (uint)b3);
		double[,,] array2 = new double[9, 9, 9];
		byte b4 = 0;
		byte num8;
		do
		{
			byte b5 = 0;
			checked
			{
				byte num7;
				do
				{
					byte b6 = 0;
					byte num6;
					do
					{
						array2[b4, b5, ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b5 + b6)))] = array[b4, b5] * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b5 + b6)))] / 120.0);
						b6 = (byte)unchecked((uint)(b6 + 1));
						num6 = b6;
						b3 = 8;
					}
					while (unchecked((uint)num6 <= (uint)b3));
					b5 = (byte)unchecked((uint)(b5 + 1));
					num7 = b5;
					b3 = 8;
				}
				while (unchecked((uint)num7 <= (uint)b3));
				b4 = (byte)unchecked((uint)(b4 + 1));
				num8 = b4;
				b3 = 8;
			}
		}
		while ((uint)num8 <= (uint)b3);
		double[,,,] array3 = new double[9, 9, 9, 9];
		byte b7 = 0;
		byte num12;
		do
		{
			byte b8 = 0;
			checked
			{
				byte num11;
				do
				{
					byte b9 = 0;
					byte num10;
					do
					{
						byte b10 = 0;
						byte num9;
						do
						{
							array3[b7, b8, b9, ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b9 + b10)))] = array2[b7, b8, b9] * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b9 + b10)))] / 120.0);
							b10 = (byte)unchecked((uint)(b10 + 1));
							num9 = b10;
							b3 = 8;
						}
						while (unchecked((uint)num9 <= (uint)b3));
						b9 = (byte)unchecked((uint)(b9 + 1));
						num10 = b9;
						b3 = 8;
					}
					while (unchecked((uint)num10 <= (uint)b3));
					b8 = (byte)unchecked((uint)(b8 + 1));
					num11 = b8;
					b3 = 8;
				}
				while (unchecked((uint)num11 <= (uint)b3));
				b7 = (byte)unchecked((uint)(b7 + 1));
				num12 = b7;
				b3 = 8;
			}
		}
		while ((uint)num12 <= (uint)b3);
		double[] array4 = new double[28];
		byte b11 = 0;
		byte num13;
		do
		{
			array4[b11] = 360.0 * ((double)(int)b11 / 27.0);
			checked
			{
				b11 = (byte)unchecked((uint)(b11 + 1));
				num13 = b11;
				b3 = 27;
			}
		}
		while ((uint)num13 <= (uint)b3);
		byte b12 = 0;
		double num14 = default(double);
		double num15 = default(double);
		byte num16;
		do
		{
			checked
			{
				if ((array4[b12] < num) & (num < array4[b12 + 1]))
				{
					num14 = array4[b12];
					num15 = array4[b12 + 1];
					break;
				}
				b12 = (byte)unchecked((uint)(b12 + 1));
				num16 = b12;
				b3 = 26;
			}
		}
		while ((uint)num16 <= (uint)b3);
		mlbor = num15;
		int num17 = ModFunc.kp_StarLordInt(num, isDasa: true);
		int[] array5 = new int[9];
		byte b13 = 0;
		byte num18;
		do
		{
			checked
			{
				array5[b13] = ModHpFunc.hp_Rnd0To8v(num17 + b13);
				b13 = (byte)unchecked((uint)(b13 + 1));
				num18 = b13;
				b3 = 8;
			}
		}
		while ((uint)num18 <= (uint)b3);
		int[,] array6 = new int[9, 9];
		byte b14 = 0;
		byte num20;
		do
		{
			byte b15 = 0;
			checked
			{
				byte num19;
				do
				{
					array6[b14, b15] = ModHpFunc.hp_Rnd0To8v(array5[b14] + b15);
					b15 = (byte)unchecked((uint)(b15 + 1));
					num19 = b15;
					b3 = 8;
				}
				while (unchecked((uint)num19 <= (uint)b3));
				b14 = (byte)unchecked((uint)(b14 + 1));
				num20 = b14;
				b3 = 8;
			}
		}
		while ((uint)num20 <= (uint)b3);
		int[,,] array7 = new int[9, 9, 9];
		byte b16 = 0;
		byte num23;
		do
		{
			byte b17 = 0;
			checked
			{
				byte num22;
				do
				{
					byte b18 = 0;
					byte num21;
					do
					{
						array7[b16, b17, b18] = ModHpFunc.hp_Rnd0To8v(array6[b16, b17] + b18);
						b18 = (byte)unchecked((uint)(b18 + 1));
						num21 = b18;
						b3 = 8;
					}
					while (unchecked((uint)num21 <= (uint)b3));
					b17 = (byte)unchecked((uint)(b17 + 1));
					num22 = b17;
					b3 = 8;
				}
				while (unchecked((uint)num22 <= (uint)b3));
				b16 = (byte)unchecked((uint)(b16 + 1));
				num23 = b16;
				b3 = 8;
			}
		}
		while ((uint)num23 <= (uint)b3);
		int[,,,] array8 = new int[9, 9, 9, 9];
		byte b19 = 0;
		byte num27;
		do
		{
			byte b20 = 0;
			checked
			{
				byte num26;
				do
				{
					byte b21 = 0;
					byte num25;
					do
					{
						byte b22 = 0;
						byte num24;
						do
						{
							array8[b19, b20, b21, b22] = ModHpFunc.hp_Rnd0To8v(array7[b19, b20, b21] + b22);
							b22 = (byte)unchecked((uint)(b22 + 1));
							num24 = b22;
							b3 = 8;
						}
						while (unchecked((uint)num24 <= (uint)b3));
						b21 = (byte)unchecked((uint)(b21 + 1));
						num25 = b21;
						b3 = 8;
					}
					while (unchecked((uint)num25 <= (uint)b3));
					b20 = (byte)unchecked((uint)(b20 + 1));
					num26 = b20;
					b3 = 8;
				}
				while (unchecked((uint)num26 <= (uint)b3));
				b19 = (byte)unchecked((uint)(b19 + 1));
				num27 = b19;
				b3 = 8;
			}
		}
		while ((uint)num27 <= (uint)b3);
		byte b23 = 0;
		byte num28;
		do
		{
			mDasL[b23] = array5[b23];
			checked
			{
				b23 = (byte)unchecked((uint)(b23 + 1));
				num28 = b23;
				b3 = 8;
			}
		}
		while ((uint)num28 <= (uint)b3);
		byte b24 = 0;
		byte num30;
		do
		{
			byte b25 = 0;
			checked
			{
				byte num29;
				do
				{
					bDasL[b24, b25] = array6[b24, b25];
					b25 = (byte)unchecked((uint)(b25 + 1));
					num29 = b25;
					b3 = 8;
				}
				while (unchecked((uint)num29 <= (uint)b3));
				b24 = (byte)unchecked((uint)(b24 + 1));
				num30 = b24;
				b3 = 8;
			}
		}
		while ((uint)num30 <= (uint)b3);
		byte b26 = 0;
		byte num33;
		do
		{
			byte b27 = 0;
			checked
			{
				byte num32;
				do
				{
					byte b28 = 0;
					byte num31;
					do
					{
						aDasL[b26, b27, b28] = array7[b26, b27, b28];
						b28 = (byte)unchecked((uint)(b28 + 1));
						num31 = b28;
						b3 = 8;
					}
					while (unchecked((uint)num31 <= (uint)b3));
					b27 = (byte)unchecked((uint)(b27 + 1));
					num32 = b27;
					b3 = 8;
				}
				while (unchecked((uint)num32 <= (uint)b3));
				b26 = (byte)unchecked((uint)(b26 + 1));
				num33 = b26;
				b3 = 8;
			}
		}
		while ((uint)num33 <= (uint)b3);
		byte b29 = 0;
		byte num37;
		do
		{
			byte b30 = 0;
			checked
			{
				byte num36;
				do
				{
					byte b31 = 0;
					byte num35;
					do
					{
						byte b32 = 0;
						byte num34;
						do
						{
							sDasL[b29, b30, b31, b32] = array8[b29, b30, b31, b32];
							b32 = (byte)unchecked((uint)(b32 + 1));
							num34 = b32;
							b3 = 8;
						}
						while (unchecked((uint)num34 <= (uint)b3));
						b31 = (byte)unchecked((uint)(b31 + 1));
						num35 = b31;
						b3 = 8;
					}
					while (unchecked((uint)num35 <= (uint)b3));
					b30 = (byte)unchecked((uint)(b30 + 1));
					num36 = b30;
					b3 = 8;
				}
				while (unchecked((uint)num36 <= (uint)b3));
				b29 = (byte)unchecked((uint)(b29 + 1));
				num37 = b29;
				b3 = 8;
			}
		}
		while ((uint)num37 <= (uint)b3);
		double num38 = (num - num14) / 13.3333333333333 * modGlobal.dasaYears[num17] * num3;
		double num39 = num38;
		mDasaBor[0] = num39;
		byte b33 = 1;
		byte num40;
		do
		{
			checked
			{
				mDasaBor[b33] = mDasaBor[b33 - 1] + modGlobal.dasaYears[array5[b33 - 1]] * num3;
				b33 = (byte)unchecked((uint)(b33 + 1));
				num40 = b33;
				b3 = 8;
			}
		}
		while ((uint)num40 <= (uint)b3);
		byte b34 = 0;
		byte num42;
		do
		{
			bDasaBor[b34, 0] = mDasaBor[b34];
			byte b35 = 1;
			checked
			{
				byte num41;
				do
				{
					bDasaBor[b34, b35] = bDasaBor[b34, b35 - 1] + array[array5[b34], array6[b34, b35 - 1]] * num3;
					b35 = (byte)unchecked((uint)(b35 + 1));
					num41 = b35;
					b3 = 8;
				}
				while (unchecked((uint)num41 <= (uint)b3));
				b34 = (byte)unchecked((uint)(b34 + 1));
				num42 = b34;
				b3 = 8;
			}
		}
		while ((uint)num42 <= (uint)b3);
		byte b36 = 0;
		byte num45;
		do
		{
			byte b37 = 0;
			checked
			{
				byte num44;
				do
				{
					aDasaBor[b36, b37, 0] = bDasaBor[b36, b37];
					byte b38 = 1;
					byte num43;
					do
					{
						aDasaBor[b36, b37, b38] = aDasaBor[b36, b37, b38 - 1] + array2[array5[b36], array6[b36, b37], array7[b36, b37, b38 - 1]] * num3;
						b38 = (byte)unchecked((uint)(b38 + 1));
						num43 = b38;
						b3 = 8;
					}
					while (unchecked((uint)num43 <= (uint)b3));
					b37 = (byte)unchecked((uint)(b37 + 1));
					num44 = b37;
					b3 = 8;
				}
				while (unchecked((uint)num44 <= (uint)b3));
				b36 = (byte)unchecked((uint)(b36 + 1));
				num45 = b36;
				b3 = 8;
			}
		}
		while ((uint)num45 <= (uint)b3);
		byte b39 = 0;
		byte num49;
		do
		{
			byte b40 = 0;
			checked
			{
				byte num48;
				do
				{
					byte b41 = 0;
					byte num47;
					do
					{
						sDasaBor[b39, b40, b41, 0] = aDasaBor[b39, b40, b41];
						byte b42 = 1;
						byte num46;
						do
						{
							sDasaBor[b39, b40, b41, b42] = sDasaBor[b39, b40, b41, b42 - 1] + array3[array5[b39], array6[b39, b40], array7[b39, b40, b41], array8[b39, b40, b41, b42 - 1]] * num3;
							b42 = (byte)unchecked((uint)(b42 + 1));
							num46 = b42;
							b3 = 8;
						}
						while (unchecked((uint)num46 <= (uint)b3));
						b41 = (byte)unchecked((uint)(b41 + 1));
						num47 = b41;
						b3 = 8;
					}
					while (unchecked((uint)num47 <= (uint)b3));
					b40 = (byte)unchecked((uint)(b40 + 1));
					num48 = b40;
					b3 = 8;
				}
				while (unchecked((uint)num48 <= (uint)b3));
				b39 = (byte)unchecked((uint)(b39 + 1));
				num49 = b39;
				b3 = 8;
			}
		}
		while ((uint)num49 <= (uint)b3);
		byte b43 = 0;
		byte num50;
		do
		{
			mDas[b43] = mDasaBor[b43];
			checked
			{
				b43 = (byte)unchecked((uint)(b43 + 1));
				num50 = b43;
				b3 = 8;
			}
		}
		while ((uint)num50 <= (uint)b3);
		byte b44 = 0;
		byte num52;
		do
		{
			byte b45 = 0;
			checked
			{
				byte num51;
				do
				{
					bDas[b44, b45] = bDasaBor[b44, b45];
					b45 = (byte)unchecked((uint)(b45 + 1));
					num51 = b45;
					b3 = 8;
				}
				while (unchecked((uint)num51 <= (uint)b3));
				b44 = (byte)unchecked((uint)(b44 + 1));
				num52 = b44;
				b3 = 8;
			}
		}
		while ((uint)num52 <= (uint)b3);
		byte b46 = 0;
		byte num55;
		do
		{
			byte b47 = 0;
			checked
			{
				byte num54;
				do
				{
					byte b48 = 0;
					byte num53;
					do
					{
						aDas[b46, b47, b48] = aDasaBor[b46, b47, b48];
						b48 = (byte)unchecked((uint)(b48 + 1));
						num53 = b48;
						b3 = 8;
					}
					while (unchecked((uint)num53 <= (uint)b3));
					b47 = (byte)unchecked((uint)(b47 + 1));
					num54 = b47;
					b3 = 8;
				}
				while (unchecked((uint)num54 <= (uint)b3));
				b46 = (byte)unchecked((uint)(b46 + 1));
				num55 = b46;
				b3 = 8;
			}
		}
		while ((uint)num55 <= (uint)b3);
		byte b49 = 0;
		byte num59;
		do
		{
			byte b50 = 0;
			checked
			{
				byte num58;
				do
				{
					byte b51 = 0;
					byte num57;
					do
					{
						byte b52 = 0;
						byte num56;
						do
						{
							sDas[b49, b50, b51, b52] = sDasaBor[b49, b50, b51, b52];
							b52 = (byte)unchecked((uint)(b52 + 1));
							num56 = b52;
							b3 = 8;
						}
						while (unchecked((uint)num56 <= (uint)b3));
						b51 = (byte)unchecked((uint)(b51 + 1));
						num57 = b51;
						b3 = 8;
					}
					while (unchecked((uint)num57 <= (uint)b3));
					b50 = (byte)unchecked((uint)(b50 + 1));
					num58 = b50;
					b3 = 8;
				}
				while (unchecked((uint)num58 <= (uint)b3));
				b49 = (byte)unchecked((uint)(b49 + 1));
				num59 = b49;
				b3 = 8;
			}
		}
		while ((uint)num59 <= (uint)b3);
	}

	private void frm9daysTransit_Load(object sender, EventArgs e)
	{
		ComboBox1.SelectedIndex = 0;
		Point location = new Point(50, 150);
		((Form)this).Location = location;
		cmbday.Text = MyProject.Forms.frmClientInput.TxtBirthDay.Text;
		cmbMonth.Text = MyProject.Forms.frmClientInput.TxtBirthMonth.Text;
		CmbYear.Text = MyProject.Forms.frmClientInput.TxtBirthYear.Text;
		cmbHH.Text = MyProject.Forms.frmClientInput.TxtBirthHour.Text;
		cmbMM.Text = MyProject.Forms.frmClientInput.TxtBirthMinute.Text;
		cmbSS.Text = MyProject.Forms.frmClientInput.TxtBirthSecond.Text;
		cmbTcPM.Text = MyProject.Forms.frmClientInput.TxtTcPM.Text;
		cmbTcHH.Text = MyProject.Forms.frmClientInput.TxtTcHH.Text;
		cmbTcMM.Text = MyProject.Forms.frmClientInput.TxtTcMM.Text;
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

	private void DataGridView10_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			Label2.Text = "ப\u0bbeரம\u0bcdபர\u0bbfய ஜ\u0bcbத\u0bbfட வ\u0bbfளக\u0bcdகப\u0bcdபடம\u0bcd - 3 (ப\u0bbeவம\u0bcd)";
		}
		else
		{
			Label2.Text = "Vedic Chart - 3 (Cuspal)";
		}
		LoadSooTable();
	}

	private void LoadSooTable()
	{
		txtDayCur.Text = MyProject.Forms.frmClientInput.TxtBirthDay.Text;
		txtMonthCur.Text = MyProject.Forms.frmClientInput.TxtBirthMonth.Text;
		txtYearCur.Text = MyProject.Forms.frmClientInput.TxtBirthYear.Text;
		txtHHCur.Text = MyProject.Forms.frmClientInput.TxtBirthHour.Text;
		txtMMCur.Text = MyProject.Forms.frmClientInput.TxtBirthMinute.Text;
		txtSSCur.Text = MyProject.Forms.frmClientInput.TxtBirthSecond.Text;
		txtTZPMCur.Text = MyProject.Forms.frmClientInput.TxtTzPM.Text;
		txtTZHHCur.Text = MyProject.Forms.frmClientInput.TxtTzHH.Text;
		txtTZMMCur.Text = MyProject.Forms.frmClientInput.TxtTzMM.Text;
		txtTcPMcur.Text = MyProject.Forms.frmClientInput.TxtTcPM.Text;
		txtTcHHcur.Text = MyProject.Forms.frmClientInput.TxtTcHH.Text;
		txtTcMMcur.Text = MyProject.Forms.frmClientInput.TxtTcMM.Text;
		txtLonDDCur.Text = MyProject.Forms.frmClientInput.TxtLonDeg.Text;
		txtLonMMCur.Text = MyProject.Forms.frmClientInput.TxtLonMin.Text;
		txtLonEWCur.Text = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		txtLatDDCur.Text = MyProject.Forms.frmClientInput.TxtLatDeg.Text;
		txtLatMMCur.Text = MyProject.Forms.frmClientInput.TxtLatMin.Text;
		txtLatNSCur.Text = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		Lang.Text = MyProject.Forms.frmClientInput.CmbLang.Text;
		A00_calcCurrent();
		C02_RulPlanets();
	}

	private void A00_calcCurrent()
	{
		string text = Strings.Trim(txtTZPMCur.Text);
		int num = Conversions.ToInteger(txtTZHHCur.Text);
		int num2 = Conversions.ToInteger(txtTZMMCur.Text);
		int num3 = Conversions.ToInteger(txtLonDDCur.Text);
		int num4 = Conversions.ToInteger(txtLonMMCur.Text);
		string text2 = Strings.Trim(txtLonEWCur.Text);
		int num5 = Conversions.ToInteger(txtLatDDCur.Text);
		int num6 = Conversions.ToInteger(txtLatMMCur.Text);
		string text3 = Strings.Trim(txtLatNSCur.Text);
		bool flag = true;
		bool flag2 = true;
		int iDay = Conversions.ToInteger(Conversion.Int((object)txtDayCur.Text));
		int iMonth = Conversions.ToInteger(Conversion.Int((object)txtMonthCur.Text));
		int iYear = Conversions.ToInteger(Conversion.Int((object)txtYearCur.Text));
		int num7 = Conversions.ToInteger(Conversion.Int((object)txtHHCur.Text));
		int num8 = Conversions.ToInteger(Conversion.Int((object)txtMMCur.Text));
		int num9 = Conversions.ToInteger(Conversion.Int((object)txtSSCur.Text));
		double num10 = (double)num7 + (double)num8 / 60.0 + (double)num9 / 3600.0;
		double num11 = Conversions.ToDouble(txtTcHHcur.Text) + Conversions.ToDouble(txtTcMMcur.Text) / 60.0;
		if (Operators.CompareString(txtTcPMcur.Text, "-", false) == 0)
		{
			num11 *= -1.0;
		}
		double num12 = (double)num + (double)num2 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num12 *= -1.0;
		}
		double num13 = (double)num5 + (double)num6 / 60.0;
		if (flag)
		{
			num13 = ModFunc.kp_GeoCorr(num13);
		}
		if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
		{
			num13 *= -1.0;
		}
		double num14 = (double)num3 + (double)num4 / 60.0;
		if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
		{
			num14 *= -1.0;
		}
		double num15 = num14 / 15.0;
		double num16 = (julDateLocal = Module1.swe_julday(iYear, iMonth, iDay, num10, 1));
		double num17 = num16 - num12 / 24.0 + num11 / 24.0;
		int rowIndex = DataGridView10.CurrentCell.RowIndex;
		double tjd_ut = juldmp[rowIndex];
		Label6.Text = ModFunc.kp_RevJdayWithTime(tjd_ut + num12 / 24.0);
		double num18 = ModFunc.KB_Ayanamsa(num17);
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		if (MyProject.Forms.FrmMain.isHorary)
		{
			double firstCusNir = ModFunc.kp_Sub249Hor(MyProject.Forms.FrmMain.sNo249Hor);
			array = MyProject.Forms.FrmMain.kp_Horar(num17, firstCusNir, num13, num18);
		}
		else
		{
			long num19 = Module1.swe_houses(num17, num13, num14, 80, ref array[0], ref array3[0]);
		}
		byte b = 0;
		checked
		{
			byte num20;
			byte b2;
			do
			{
				array2[b] = ModHpFunc.hp_Rnd0To360v(array[b + 1] - num18);
				b = (byte)unchecked((uint)(b + 1));
				num20 = b;
				b2 = 11;
			}
			while (unchecked((uint)num20 <= (uint)b2));
			byte b3 = 0;
			byte num21;
			do
			{
				hCusCur[b3] = array2[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num21 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num21 <= (uint)b2));
			double[] array4 = new double[12];
			double[] array5 = new double[12];
			double[] array6 = new double[6];
			string serr = Conversions.ToString(0);
			plntFlg = 320L;
			long num22 = Module1.swe_calc_ut(tjd_ut, 0, (int)plntFlg, ref array6[0], ref serr);
			array4[0] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[0] = array6[3];
			num22 = Module1.swe_calc_ut(tjd_ut, 1, (int)plntFlg, ref array6[0], ref serr);
			array4[1] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[1] = array6[3];
			num22 = Module1.swe_calc_ut_d(ref tjd_ut, 4, (int)plntFlg, ref array6[0], ref serr);
			array4[2] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[2] = array6[3];
			num22 = Module1.swe_calc_ut(tjd_ut, 2, (int)plntFlg, ref array6[0], ref serr);
			array4[3] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[3] = array6[3];
			num22 = Module1.swe_calc_ut(tjd_ut, 5, (int)plntFlg, ref array6[0], ref serr);
			array4[4] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[4] = array6[3];
			num22 = Module1.swe_calc_ut(tjd_ut, 3, (int)plntFlg, ref array6[0], ref serr);
			array4[5] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[5] = array6[3];
			num22 = Module1.swe_calc_ut(tjd_ut, 6, (int)plntFlg, ref array6[0], ref serr);
			array4[6] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[6] = array6[3];
			if (!flag2)
			{
				num22 = Module1.swe_calc_ut(tjd_ut, 10, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
				array5[7] = array6[3] * -1.0;
			}
			else
			{
				num22 = Module1.swe_calc_ut(tjd_ut, 11, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
				array5[7] = array6[3] * -1.0;
			}
			array4[8] = array4[7] + 180.0;
			if (array4[8] >= 360.0)
			{
				array4[8] -= 360.0;
			}
			array5[8] = 10.0;
			num22 = Module1.swe_calc_ut(tjd_ut, 7, (int)plntFlg, ref array6[0], ref serr);
			array4[9] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[9] = array6[3];
			num22 = Module1.swe_calc_ut(tjd_ut, 8, (int)plntFlg, ref array6[0], ref serr);
			array4[10] = ModHpFunc.hp_Rnd0To360v(array6[0] - num18);
			array5[10] = array6[3];
			array4[11] = array2[0] + array4[1] - array4[0];
			if (array4[11] < 0.0)
			{
				array4[11] += 360.0;
			}
			if (array4[11] >= 360.0)
			{
				array4[11] -= 360.0;
			}
			array5[11] = 10.0;
			byte b4 = 0;
			byte num23;
			do
			{
				pPosCur[b4] = array4[b4];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num23 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num23 <= (uint)b2));
			byte b5 = 0;
			byte num24;
			do
			{
				isReCur[b5] = array5[b5];
				b5 = (byte)unchecked((uint)(b5 + 1));
				num24 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num24 <= (uint)b2));
			double[] array7 = new double[3] { num14, num13, 0.0 };
			double[] array8 = new double[3];
			string serr2 = Conversions.ToString(0);
			string starname = null;
			long num25 = Module1.swe_rise_trans(num17, 0, ref starname, 0, 1, ref array7[0], 0.0, 0.0, ref array8[0], ref serr2);
			double tjd = array8[0] + num12 / 24.0;
			long num26 = default(long);
			int iYear2 = (int)num26;
			long num27 = default(long);
			int iMonth2 = (int)num27;
			long num28 = default(long);
			int iDay2 = (int)num28;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear2, ref iMonth2, ref iDay2, ref ihour);
			num28 = iDay2;
			num27 = iMonth2;
			num26 = iYear2;
			int num29 = Module1.swe_day_of_week(num16);
			if (ihour <= num10)
			{
				int num30 = Module1.swe_day_of_week(num16);
			}
			else
			{
				int num30 = Module1.swe_day_of_week(num16 - 1.0);
			}
			byte b6 = 0;
			byte num31;
			do
			{
				hcuspi[b6 + 1] = hCusCur[b6];
				hCusp[b6 + 1] = hCusCur[b6];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num31 = b6;
				b2 = 11;
			}
			while (unchecked((uint)num31 <= (uint)b2));
			byte b7 = 0;
			byte num32;
			do
			{
				incHouse[b7] = kp_IncludedHouse(pPosCur[b7]);
				b7 = (byte)unchecked((uint)(b7 + 1));
				num32 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num32 <= (uint)b2));
		}
	}

	private void C02_RulPlanets()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		if (Operators.CompareString(Lang.Text, "Tamil", false) == 0)
		{
			KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
		}
		KalachakramTable.Rows.Clear();
		double[] array = new double[24];
		double[] array2 = new double[24];
		byte b = 0;
		checked
		{
			byte num;
			byte b2;
			do
			{
				array[b] = hCusCur[b];
				array2[b] = hCusCur[b];
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
			while (unchecked((uint)num <= (uint)b2));
			byte b3 = 0;
			byte num2;
			do
			{
				array[b3 + 12] = pPosCur[b3];
				array2[b3 + 12] = pPosCur[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num2 <= (uint)b2));
			B01_posSort(array, 0, 23);
			int[] array3 = new int[24];
			byte b4 = 0;
			byte num4;
			do
			{
				byte b5 = 0;
				byte num3;
				do
				{
					if (Math.Abs(array[b4] - array2[b5]) < 1E-30)
					{
						array3[b4] = b5;
					}
					b5 = (byte)unchecked((uint)(b5 + 1));
					num3 = b5;
					b2 = 23;
				}
				while (unchecked((uint)num3 <= (uint)b2));
				b4 = (byte)unchecked((uint)(b4 + 1));
				num4 = b4;
				b2 = 23;
			}
			while (unchecked((uint)num4 <= (uint)b2));
			string[] array4 = new string[24];
			string[] array5 = new string[13];
			b = 0;
			byte num5;
			do
			{
				array5[b] = Conversions.ToString(Store_Achi_ucham_neecham(pPosCur[b], b));
				b = (byte)unchecked((uint)(b + 1));
				num5 = b;
				b2 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			int num6 = 0;
			int num8;
			int num9;
			do
			{
				int num7 = array3[num6];
				if (hCusCur[0] <= array[num6])
				{
					if (num7 <= 11)
					{
						KalachakramTable.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num7],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num7], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num7], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num7], isDasa: false))),
							modGlobal.starName[ModFunc.kp_StarInt(hCusCur[num7])],
							Conversions.ToString(ModFunc.kp_StarPada(hCusCur[num7])),
							ModFunc.kp_RashiLordInt_Nava(Navamsa_from_Long(hcus[num7])),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num6]))
						});
					}
					else
					{
						num7 -= 12;
						KalachakramTable.Rows.Add(new object[15]
						{
							"",
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[num7]),
							ModFunc.kp_PlanetName(num7, isReCur[num7]),
							Strings.Format((object)incHouse[num7], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num7], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[num7], isDasa: false), 0.0),
							modGlobal.starName[ModFunc.kp_StarInt(pPosCur[num7])],
							Conversions.ToString(ModFunc.kp_StarPada(pPosCur[num7])),
							ModFunc.kp_RashiLordInt_Nava(Navamsa_from_Long(pPosCur[num7])),
							array5[num7]
						});
					}
				}
				num6++;
				num8 = num6;
				num9 = 23;
			}
			while (num8 <= num9);
			num6 = 0;
			int num11;
			do
			{
				int num10 = array3[num6];
				if (hCusCur[0] > array[num6])
				{
					if (num10 <= 11)
					{
						KalachakramTable.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num10],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num10], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num10], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num10], isDasa: false))),
							modGlobal.starName[ModFunc.kp_StarInt(hCusCur[num10])],
							Conversions.ToString(ModFunc.kp_StarPada(hCusCur[num10])),
							ModFunc.kp_RashiLordInt_Nava(Navamsa_from_Long(hCusCur[num10])),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num6]))
						});
					}
					else
					{
						num10 -= 12;
						KalachakramTable.Rows.Add(new object[15]
						{
							"",
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[num10]),
							ModFunc.kp_PlanetName(num10, isReCur[num10]),
							Strings.Format((object)incHouse[num10], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num10], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[num10], isDasa: false), 0.0),
							modGlobal.starName[ModFunc.kp_StarInt(pPosCur[num10])],
							Conversions.ToString(ModFunc.kp_StarPada(pPosCur[num10])),
							ModFunc.kp_RashiLordInt_Nava(Navamsa_from_Long(pPosCur[num10])),
							array5[num10]
						});
					}
				}
				num6++;
				num11 = num6;
				num9 = 23;
			}
			while (num11 <= num9);
		}
	}

	private int kp_IncludedHouse(double planetPos)
	{
		byte b = 1;
		int result = default(int);
		byte num;
		byte b2;
		do
		{
			checked
			{
				if ((hcuspi[b] < hcuspi[b + 1]) & ((hcuspi[b] <= planetPos) & (planetPos < hcuspi[b + 1])))
				{
					result = b;
				}
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
		}
		while ((uint)num <= (uint)b2);
		if ((hcuspi[12] < hcuspi[1]) & ((hcuspi[12] <= planetPos) & (planetPos < hcuspi[1])))
		{
			result = 12;
		}
		byte b3 = 1;
		byte num2;
		do
		{
			checked
			{
				if ((hcuspi[b3] > hcuspi[b3 + 1]) & (unchecked(hcuspi[b3] <= planetPos && planetPos < 360.0) | ((0.0 <= planetPos) & (planetPos < hcuspi[b3 + 1]))))
				{
					result = b3;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 11;
			}
		}
		while ((uint)num2 <= (uint)b2);
		if ((hcuspi[12] > hcuspi[1]) & ((hcuspi[12] <= planetPos && planetPos < 360.0) | ((0.0 <= planetPos) & (planetPos < hcuspi[1]))))
		{
			result = 12;
		}
		return result;
	}

	private void B01_posSort(double[] posList, int min, int max)
	{
		checked
		{
			int num = max - 1;
			int num2 = min;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				double num5 = posList[num2];
				int num6 = num2;
				int num7 = num2 + 1;
				while (true)
				{
					int num8 = num7;
					num4 = max;
					if (num8 > num4)
					{
						break;
					}
					if (posList[num7] < num5)
					{
						num5 = posList[num7];
						num6 = num7;
					}
					num7++;
				}
				posList[num6] = posList[num2];
				posList[num2] = num5;
				num2++;
			}
		}
	}

	private int Navamsa_from_Long(double longitude)
	{
		double num = 3.3333333333333335;
		double num2 = 12.0 * num;
		double num3 = longitude / num2;
		double num4 = num3 % 1.0;
		return checked((int)Math.Round(Conversion.Int(num4 * 12.0)));
	}

	private object Store_Achi_ucham_neecham(double hcus, int i)
	{
		return MyProject.Forms.frmUtchaNeecha.findAchiUtchamStr(hcus, i);
	}
}
