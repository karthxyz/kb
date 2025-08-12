using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmMarriageMatching : Form
{
	public class dasadata
	{
		public int[] mDasL;

		public int[,] bDasL;

		public int[,,] aDasL;

		public int[,,,] sDasL;

		public double[] mDas;

		public double[,] bDas;

		public double[,,] aDas;

		public double[,,,] sDas;

		public dasadata()
		{
			mDasL = new int[9];
			bDasL = new int[9, 9];
			aDasL = new int[9, 9, 9];
			sDasL = new int[9, 9, 9, 9];
			mDas = new double[9];
			bDas = new double[9, 9];
			aDas = new double[9, 9, 9];
			sDas = new double[9, 9, 9, 9];
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("RP")]
	private DataGridView _RP;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("TxtBoySecond")]
	private TextBox _TxtBoySecond;

	[AccessedThroughProperty("TxtBoyMinute")]
	private TextBox _TxtBoyMinute;

	[AccessedThroughProperty("TxtBoyHour")]
	private TextBox _TxtBoyHour;

	[AccessedThroughProperty("TxtWeekDay")]
	private TextBox _TxtWeekDay;

	[AccessedThroughProperty("TxtBoyYear")]
	private TextBox _TxtBoyYear;

	[AccessedThroughProperty("TxtBoyMonth")]
	private TextBox _TxtBoyMonth;

	[AccessedThroughProperty("TxtBoyDay")]
	private TextBox _TxtBoyDay;

	[AccessedThroughProperty("TxtBoyPlace")]
	private TextBox _TxtBoyPlace;

	[AccessedThroughProperty("TxtBoyTcMM")]
	private TextBox _TxtBoyTcMM;

	[AccessedThroughProperty("TxtBoyTcHH")]
	private TextBox _TxtBoyTcHH;

	[AccessedThroughProperty("TxtBoyTcPM")]
	private TextBox _TxtBoyTcPM;

	[AccessedThroughProperty("TxtBoyTzMM")]
	private TextBox _TxtBoyTzMM;

	[AccessedThroughProperty("TxtBoyTzHH")]
	private TextBox _TxtBoyTzHH;

	[AccessedThroughProperty("TxtBoyTzPM")]
	private TextBox _TxtBoyTzPM;

	[AccessedThroughProperty("TxtBoyLonEW")]
	private TextBox _TxtBoyLonEW;

	[AccessedThroughProperty("TxtBoyLonSec")]
	private TextBox _TxtBoyLonSec;

	[AccessedThroughProperty("TxtBoyLonMin")]
	private TextBox _TxtBoyLonMin;

	[AccessedThroughProperty("TxtBoyLonDeg")]
	private TextBox _TxtBoyLonDeg;

	[AccessedThroughProperty("TxtBoyLatNS")]
	private TextBox _TxtBoyLatNS;

	[AccessedThroughProperty("TxtBoyLatSec")]
	private TextBox _TxtBoyLatSec;

	[AccessedThroughProperty("TxtBoyLatMin")]
	private TextBox _TxtBoyLatMin;

	[AccessedThroughProperty("TxtBoyLatDeg")]
	private TextBox _TxtBoyLatDeg;

	[AccessedThroughProperty("CmbRot")]
	private ComboBox _CmbRot;

	[AccessedThroughProperty("cmbMF")]
	private ComboBox _cmbMF;

	[AccessedThroughProperty("txtBoyName")]
	private TextBox _txtBoyName;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("TxtGirlSec")]
	private TextBox _TxtGirlSec;

	[AccessedThroughProperty("TxtGirlMin")]
	private TextBox _TxtGirlMin;

	[AccessedThroughProperty("TxtGirlHour")]
	private TextBox _TxtGirlHour;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("TxtGirlYear")]
	private TextBox _TxtGirlYear;

	[AccessedThroughProperty("TxtGirlMonth")]
	private TextBox _TxtGirlMonth;

	[AccessedThroughProperty("TxtGirlDay")]
	private TextBox _TxtGirlDay;

	[AccessedThroughProperty("TxtGirlPlace")]
	private TextBox _TxtGirlPlace;

	[AccessedThroughProperty("TxtGirlTcMM")]
	private TextBox _TxtGirlTcMM;

	[AccessedThroughProperty("TxtGirlTcHH")]
	private TextBox _TxtGirlTcHH;

	[AccessedThroughProperty("TxtGirlTcPM")]
	private TextBox _TxtGirlTcPM;

	[AccessedThroughProperty("TxtGirlTzMM")]
	private TextBox _TxtGirlTzMM;

	[AccessedThroughProperty("TxtGirlTzHH")]
	private TextBox _TxtGirlTzHH;

	[AccessedThroughProperty("TxtGirlTzPM")]
	private TextBox _TxtGirlTzPM;

	[AccessedThroughProperty("TxtGirlLonEW")]
	private TextBox _TxtGirlLonEW;

	[AccessedThroughProperty("TxtGirlLonS")]
	private TextBox _TxtGirlLonS;

	[AccessedThroughProperty("TxtGirlLonM")]
	private TextBox _TxtGirlLonM;

	[AccessedThroughProperty("TxtGirlLonD")]
	private TextBox _TxtGirlLonD;

	[AccessedThroughProperty("TxtGirlLatNS")]
	private TextBox _TxtGirlLatNS;

	[AccessedThroughProperty("TxtGirlLatS")]
	private TextBox _TxtGirlLatS;

	[AccessedThroughProperty("TxtGirlLatM")]
	private TextBox _TxtGirlLatM;

	[AccessedThroughProperty("TxtGirlLatD")]
	private TextBox _TxtGirlLatD;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("TxtGirlName")]
	private TextBox _TxtGirlName;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("lblBoy")]
	private Label _lblBoy;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("Bhu")]
	private DataGridViewTextBoxColumn _Bhu;

	[AccessedThroughProperty("DataGridViewTextBoxColumn22")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn22;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("DataGridView12")]
	private DataGridView _DataGridView12;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridView11")]
	private DataGridView _DataGridView11;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("PrnChart")]
	private PrintDocument _PrnChart;

	[AccessedThroughProperty("PrintPreviewDialog1")]
	private PrintPreviewDialog _PrintPreviewDialog1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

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

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn44")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn44;

	[AccessedThroughProperty("DataGridViewTextBoxColumn45")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn45;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[AccessedThroughProperty("DataGridViewTextBoxColumn24")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn24;

	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn21")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn23")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn23;

	private double[] Mcusp;

	private double[] hcuspi;

	private double[] Fcusp;

	private double MMoo;

	private double FMoo;

	private double MRasi;

	private double MLagna;

	private double FRasi;

	private double FLagna;

	private double[] _2193kp;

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

	internal virtual DataGridView RP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RP = value;
		}
	}

	internal virtual GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual TextBox TxtBoySecond
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoySecond;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoySecond = value;
		}
	}

	internal virtual TextBox TxtBoyMinute
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyMinute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyMinute = value;
		}
	}

	internal virtual TextBox TxtBoyHour
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyHour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyHour = value;
		}
	}

	internal virtual TextBox TxtWeekDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtWeekDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtWeekDay = value;
		}
	}

	internal virtual TextBox TxtBoyYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyYear = value;
		}
	}

	internal virtual TextBox TxtBoyMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyMonth = value;
		}
	}

	internal virtual TextBox TxtBoyDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyDay = value;
		}
	}

	internal virtual TextBox TxtBoyPlace
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyPlace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyPlace = value;
		}
	}

	internal virtual TextBox TxtBoyTcMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyTcMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyTcMM = value;
		}
	}

	internal virtual TextBox TxtBoyTcHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyTcHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyTcHH = value;
		}
	}

	internal virtual TextBox TxtBoyTcPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyTcPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyTcPM = value;
		}
	}

	internal virtual TextBox TxtBoyTzMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyTzMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyTzMM = value;
		}
	}

	internal virtual TextBox TxtBoyTzHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyTzHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyTzHH = value;
		}
	}

	internal virtual TextBox TxtBoyTzPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyTzPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyTzPM = value;
		}
	}

	internal virtual TextBox TxtBoyLonEW
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLonEW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLonEW = value;
		}
	}

	internal virtual TextBox TxtBoyLonSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLonSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLonSec = value;
		}
	}

	internal virtual TextBox TxtBoyLonMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLonMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLonMin = value;
		}
	}

	internal virtual TextBox TxtBoyLonDeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLonDeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLonDeg = value;
		}
	}

	internal virtual TextBox TxtBoyLatNS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLatNS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLatNS = value;
		}
	}

	internal virtual TextBox TxtBoyLatSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLatSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLatSec = value;
		}
	}

	internal virtual TextBox TxtBoyLatMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLatMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLatMin = value;
		}
	}

	internal virtual TextBox TxtBoyLatDeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBoyLatDeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBoyLatDeg = value;
		}
	}

	internal virtual ComboBox CmbRot
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbRot;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbRot = value;
		}
	}

	internal virtual ComboBox cmbMF
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMF = value;
		}
	}

	internal virtual TextBox txtBoyName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtBoyName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtBoyName = value;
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
			EventHandler eventHandler = GroupBox1_Enter;
			if (_GroupBox1 != null)
			{
				((Control)_GroupBox1).Enter -= eventHandler;
			}
			_GroupBox1 = value;
			if (_GroupBox1 != null)
			{
				((Control)_GroupBox1).Enter += eventHandler;
			}
		}
	}

	internal virtual TextBox TxtGirlSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlSec = value;
		}
	}

	internal virtual TextBox TxtGirlMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlMin = value;
		}
	}

	internal virtual TextBox TxtGirlHour
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlHour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlHour = value;
		}
	}

	internal virtual TextBox TextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox4 = value;
		}
	}

	internal virtual TextBox TxtGirlYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlYear = value;
		}
	}

	internal virtual TextBox TxtGirlMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlMonth = value;
		}
	}

	internal virtual TextBox TxtGirlDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlDay = value;
		}
	}

	internal virtual TextBox TxtGirlPlace
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlPlace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlPlace = value;
		}
	}

	internal virtual TextBox TxtGirlTcMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlTcMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlTcMM = value;
		}
	}

	internal virtual TextBox TxtGirlTcHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlTcHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlTcHH = value;
		}
	}

	internal virtual TextBox TxtGirlTcPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlTcPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlTcPM = value;
		}
	}

	internal virtual TextBox TxtGirlTzMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlTzMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlTzMM = value;
		}
	}

	internal virtual TextBox TxtGirlTzHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlTzHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlTzHH = value;
		}
	}

	internal virtual TextBox TxtGirlTzPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlTzPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlTzPM = value;
		}
	}

	internal virtual TextBox TxtGirlLonEW
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLonEW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLonEW = value;
		}
	}

	internal virtual TextBox TxtGirlLonS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLonS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLonS = value;
		}
	}

	internal virtual TextBox TxtGirlLonM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLonM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLonM = value;
		}
	}

	internal virtual TextBox TxtGirlLonD
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLonD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLonD = value;
		}
	}

	internal virtual TextBox TxtGirlLatNS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLatNS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLatNS = value;
		}
	}

	internal virtual TextBox TxtGirlLatS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLatS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLatS = value;
		}
	}

	internal virtual TextBox TxtGirlLatM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLatM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLatM = value;
		}
	}

	internal virtual TextBox TxtGirlLatD
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlLatD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlLatD = value;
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

	internal virtual ComboBox ComboBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox2 = value;
		}
	}

	internal virtual TextBox TxtGirlName
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtGirlName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtGirlName = value;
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

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button6_Click;
			if (_Button6 != null)
			{
				((Control)_Button6).Click -= eventHandler;
			}
			_Button6 = value;
			if (_Button6 != null)
			{
				((Control)_Button6).Click += eventHandler;
			}
		}
	}

	internal virtual Label lblBoy
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblBoy;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblBoy = value;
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

	internal virtual DataGridViewTextBoxColumn Column18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column18 = value;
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

	internal virtual DataGridViewTextBoxColumn Column17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column17 = value;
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

	internal virtual DataGridViewTextBoxColumn Bhu
	{
		[DebuggerNonUserCode]
		get
		{
			return _Bhu;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Bhu = value;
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
			_DataGridView4 = value;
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

	internal virtual DataGridViewTextBoxColumn Column16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column16 = value;
		}
	}

	internal virtual DataGridView DataGridView12
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView12 = value;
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
			_DataGridView10 = value;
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
			_DataGridView9 = value;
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

	internal virtual ComboBox CmbLang
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbLang;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbLang = value;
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

	internal virtual PrintDocument PrnChart
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrnChart;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			PrintPageEventHandler val = new PrintPageEventHandler(PrnChart_PrintPage);
			if (_PrnChart != null)
			{
				_PrnChart.PrintPage -= val;
			}
			_PrnChart = value;
			if (_PrnChart != null)
			{
				_PrnChart.PrintPage += val;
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

	public frmMarriageMatching()
	{
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		_2193kp = new double[2194]
		{
			0.0, 0.045277778, 0.175, 0.213888889, 0.278611111, 0.324166667, 0.440833333, 0.544444444, 0.6675, 0.777777778,
			1.148055556, 1.259166667, 1.444444444, 1.574166667, 1.9075, 2.203611111, 2.555555556, 2.870277778, 3.0, 3.033333333,
			3.088888889, 3.127777778, 3.227777778, 3.316666667, 3.422222222, 3.533333333, 3.555555556, 3.683333333, 3.759166667, 3.824166667,
			3.990833333, 4.138888889, 4.314722222, 4.472222222, 4.536944444, 4.722222222, 4.777777778, 4.823055556, 4.939722222, 5.043611111,
			5.166666667, 5.276944444, 5.322222222, 5.451944444, 5.490833333, 5.555555556, 5.855555556, 6.122222222, 6.438888889, 6.722222222,
			6.838888889, 7.172222222, 7.272222222, 7.438888889, 7.555555556, 7.7925, 8.074166667, 8.325833333, 8.429722222, 8.725833333,
			8.814722222, 8.963055556, 9.066666667, 9.333333333, 9.6675, 9.966666667, 10.08972222, 10.44166667, 10.54722222, 10.72305556,
			10.84638889, 11.16305556, 11.44444444, 11.71194444, 11.82222222, 12.13694444, 12.23138889, 12.38888889, 12.49916667, 12.7825,
			13.03416667, 13.33333333, 13.70361111, 13.81472222, 14.0, 14.12972222, 14.46305556, 14.75916667, 15.11111111, 15.42583333,
			15.55555556, 15.58888889, 15.64444444, 15.68333333, 15.8, 15.87222222, 15.97777778, 16.07222222, 16.11111111, 16.22222222,
			16.31472222, 16.37972222, 16.54638889, 16.69444444, 16.87027778, 17.02777778, 17.0925, 17.27777778, 17.33333333, 17.37861111,
			17.49527778, 17.59916667, 17.72222222, 17.8325, 17.87777778, 18.0075, 18.04638889, 18.11111111, 18.41111111, 18.67777778,
			18.99444444, 19.27777778, 19.39444444, 19.72777778, 19.82777778, 19.99444444, 20.11111111, 20.34805556, 20.62972222, 20.88138889,
			20.98527778, 21.28138889, 21.37027778, 21.51861111, 21.62222222, 21.88888889, 22.22305556, 22.52222222, 22.64527778, 22.99722222,
			23.10277778, 23.27861111, 23.40194444, 23.71861111, 24.0, 24.2675, 24.37777778, 24.6925, 24.78694444, 24.94444444,
			25.05472222, 25.33805556, 25.58972222, 25.88888889, 25.93416667, 26.06388889, 26.10277778, 26.1675, 26.21305556, 26.32972222,
			26.43333333, 26.55638889, 26.66666667, 26.71666667, 26.75555556, 26.79444444, 26.89444444, 26.98333333, 27.08888889, 27.18333333,
			27.22222222, 27.33333333, 27.42583333, 27.49083333, 27.6575, 27.80555556, 27.98138889, 28.13888889, 28.20361111, 28.38888889,
			28.44444444, 28.48972222, 28.60638889, 28.71027778, 28.83333333, 28.94361111, 28.98888889, 29.11861111, 29.1575, 29.22222222,
			29.52222222, 29.78888889, 30.0, 30.10555556, 30.38888889, 30.50555556, 30.83888889, 30.93888889, 31.10555556, 31.22222222,
			31.45916667, 31.74083333, 31.9925, 32.09638889, 32.3925, 32.48138889, 32.62972222, 32.73333333, 33.0, 33.33416667,
			33.65, 33.75638889, 34.10833333, 34.21388889, 34.38972222, 34.51305556, 34.82972222, 35.11111111, 35.37861111, 35.48888889,
			35.80361111, 35.89805556, 36.05555556, 36.16583333, 36.44916667, 36.70083333, 37.0, 37.04527778, 37.175, 37.21388889,
			37.27861111, 37.32416667, 37.44083333, 37.54444444, 37.6675, 37.77777778, 38.14805556, 38.25916667, 38.44444444, 38.57416667,
			38.9075, 39.20361111, 39.55555556, 39.87027778, 40.0, 40.0925, 40.1575, 40.32416667, 40.47222222, 40.64805556,
			40.80555556, 40.87027778, 41.05555556, 41.11111111, 41.15638889, 41.27305556, 41.37694444, 41.5, 41.61027778, 41.65555556,
			41.78527778, 41.82416667, 41.88888889, 42.18888889, 42.45555556, 42.77222222, 43.05555556, 43.17222222, 43.50555556, 43.60555556,
			43.77222222, 43.88888889, 44.12583333, 44.4075, 44.65916667, 44.76305556, 45.05916667, 45.14805556, 45.29638889, 45.4,
			45.66666667, 46.00083333, 46.3, 46.42305556, 46.775, 46.88055556, 47.05638889, 47.17972222, 47.49638889, 47.77777778,
			48.04527778, 48.15555556, 48.47027778, 48.56472222, 48.72222222, 48.8325, 49.11583333, 49.3675, 49.66666667, 49.71194444,
			49.84166667, 49.88055556, 49.94527778, 49.99083333, 50.1075, 50.21111111, 50.33416667, 50.44444444, 50.81472222, 50.92583333,
			51.11111111, 51.24083333, 51.57416667, 51.87027778, 52.22222222, 52.53694444, 52.66666667, 52.7, 52.75555556, 52.79444444,
			52.89444444, 52.98333333, 53.08888889, 53.18333333, 53.22222222, 53.33333333, 53.37861111, 53.49527778, 53.59916667, 53.72222222,
			53.8325, 53.87777778, 54.0075, 54.04638889, 54.11111111, 54.41111111, 54.67777778, 54.99444444, 55.27777778, 55.39444444,
			55.72777778, 55.82777778, 55.99444444, 56.11111111, 56.34805556, 56.62972222, 56.88138889, 56.98527778, 57.28138889, 57.37027778,
			57.51861111, 57.62222222, 57.88888889, 58.22305556, 58.52222222, 58.64527778, 58.99722222, 59.10277778, 59.27861111, 59.40194444,
			59.71861111, 60.0, 60.2675, 60.37777778, 60.6925, 60.78694444, 60.94444444, 61.05472222, 61.33805556, 61.58972222,
			61.88888889, 61.93416667, 62.06388889, 62.10277778, 62.1675, 62.21305556, 62.32972222, 62.43333333, 62.55638889, 62.66666667,
			63.03694444, 63.14805556, 63.33333333, 63.46305556, 63.79638889, 64.0925, 64.44444444, 64.75916667, 64.88888889, 64.92222222,
			64.97777778, 65.01666667, 65.11666667, 65.20555556, 65.31111111, 65.40555556, 65.44444444, 65.55555556, 65.64805556, 65.71305556,
			65.87972222, 66.02777778, 66.20361111, 66.36111111, 66.42583333, 66.61111111, 66.66666667, 66.96666667, 67.23333333, 67.55,
			67.83333333, 67.95, 68.28333333, 68.38333333, 68.55, 68.66666667, 68.90361111, 69.18527778, 69.43694444, 69.54083333,
			69.83694444, 69.92583333, 70.07416667, 70.17777778, 70.44444444, 70.77861111, 71.07777778, 71.20083333, 71.55277778, 71.65833333,
			71.83416667, 71.9575, 72.27416667, 72.55555556, 72.82305556, 72.93333333, 73.24805556, 73.3425, 73.5, 73.61027778,
			73.89361111, 74.14527778, 74.44444444, 74.48972222, 74.61944444, 74.65833333, 74.72305556, 74.76861111, 74.88527778, 74.98888889,
			75.11194444, 75.22222222, 75.5925, 75.70361111, 75.88888889, 76.01861111, 76.35194444, 76.64805556, 77.0, 77.31472222,
			77.44444444, 77.47777778, 77.53333333, 77.57222222, 77.67222222, 77.76111111, 77.86666667, 77.96111111, 78.0, 78.11111111,
			78.20361111, 78.26861111, 78.43527778, 78.58333333, 78.75916667, 78.91666667, 78.98138889, 79.16666667, 79.22222222, 79.2675,
			79.38416667, 79.48805556, 79.61111111, 79.72138889, 79.76666667, 79.89638889, 79.93527778, 80.0, 80.23694444, 80.51861111,
			80.77027778, 80.87416667, 81.17027778, 81.25916667, 81.4075, 81.51111111, 81.77777778, 82.11194444, 82.41111111, 82.53416667,
			82.88611111, 82.99166667, 83.1675, 83.29083333, 83.6075, 83.88888889, 84.15638889, 84.26666667, 84.58138889, 84.67583333,
			84.83333333, 84.94361111, 85.22694444, 85.47861111, 85.77777778, 85.82305556, 85.95277778, 85.99166667, 86.05638889, 86.10194444,
			86.21861111, 86.32222222, 86.44527778, 86.55555556, 86.92583333, 87.03694444, 87.22222222, 87.35194444, 87.68527778, 87.98138889,
			88.33333333, 88.64805556, 88.77777778, 88.81111111, 88.86666667, 88.90555556, 89.00555556, 89.09444444, 89.2, 89.29444444,
			89.33333333, 89.44444444, 89.53694444, 89.60194444, 89.76861111, 89.91666667, 90.0, 90.0925, 90.25, 90.31472222,
			90.5, 90.55555556, 90.60083333, 90.7175, 90.82138889, 90.94444444, 91.05472222, 91.1, 91.22972222, 91.26861111,
			91.33333333, 91.63333333, 91.9, 92.21666667, 92.5, 92.61666667, 92.95, 93.05, 93.21666667, 93.33333333,
			93.6675, 93.96666667, 94.08972222, 94.44166667, 94.54722222, 94.72305556, 94.84638889, 95.16305556, 95.44444444, 95.71194444,
			95.82222222, 96.13694444, 96.23138889, 96.38888889, 96.49916667, 96.7825, 97.03416667, 97.33333333, 97.37861111, 97.50833333,
			97.54722222, 97.61194444, 97.6575, 97.77416667, 97.87777778, 98.00083333, 98.11111111, 98.48138889, 98.5925, 98.77777778,
			98.9075, 99.24083333, 99.53694444, 99.88888889, 100.2036111, 100.3333333, 100.3666667, 100.4222222, 100.4611111, 100.5611111,
			100.65, 100.7555556, 100.85, 100.8888889, 101.0, 101.0925, 101.1575, 101.3241667, 101.4722222, 101.6480556,
			101.8055556, 101.8702778, 102.0555556, 102.1111111, 102.1563889, 102.2730556, 102.3769444, 102.5, 102.6102778, 102.6555556,
			102.7852778, 102.8241667, 102.8888889, 103.1888889, 103.4555556, 103.7722222, 104.0555556, 104.1722222, 104.5055556, 104.6055556,
			104.7722222, 104.8888889, 105.1258333, 105.4075, 105.6591667, 105.7630556, 106.0591667, 106.1480556, 106.2963889, 106.4,
			106.6666667, 106.9341667, 107.0444444, 107.3591667, 107.4536111, 107.6111111, 107.7213889, 108.0047222, 108.2563889, 108.5555556,
			108.6008333, 108.7305556, 108.7694444, 108.8341667, 108.8797222, 108.9963889, 109.1, 109.2230556, 109.3333333, 109.7036111,
			109.8147222, 110.0, 110.1297222, 110.4630556, 110.7591667, 111.1111111, 111.4258333, 111.5555556, 111.5888889, 111.6444444,
			111.6833333, 111.7833333, 111.8722222, 111.9777778, 112.0722222, 112.1111111, 112.2222222, 112.3147222, 112.3797222, 112.5463889,
			112.6944444, 112.8702778, 113.0277778, 113.0925, 113.2777778, 113.3333333, 113.3786111, 113.4952778, 113.5991667, 113.7222222,
			113.8325, 113.8777778, 114.0075, 114.0463889, 114.1111111, 114.4111111, 114.6777778, 114.9944444, 115.2777778, 115.3944444,
			115.7277778, 115.8277778, 115.9944444, 116.1111111, 116.3480556, 116.6297222, 116.8813889, 116.9852778, 117.2813889, 117.3702778,
			117.5186111, 117.6222222, 117.8888889, 118.2230556, 118.5222222, 118.6452778, 118.9972222, 119.1027778, 119.2786111, 119.4019444,
			119.7186111, 120.0, 120.0452778, 120.175, 120.2138889, 120.2786111, 120.3241667, 120.4408333, 120.5444444, 120.6675,
			120.7777778, 121.1480556, 121.2591667, 121.4444444, 121.5741667, 121.9075, 122.2036111, 122.5555556, 122.8702778, 123.0,
			123.0333333, 123.0888889, 123.1277778, 123.2277778, 123.3166667, 123.4222222, 123.5166667, 123.5555556, 123.6666667, 123.7591667,
			123.8241667, 123.9908333, 124.1388889, 124.3147222, 124.4722222, 124.5369444, 124.7222222, 124.7777778, 124.8230556, 124.9397222,
			125.0436111, 125.1666667, 125.2769444, 125.3222222, 125.4519444, 125.4908333, 125.5555556, 125.8555556, 126.1222222, 126.4388889,
			126.7222222, 126.8388889, 127.1722222, 127.2722222, 127.4388889, 127.5555556, 127.7925, 128.0741667, 128.3258333, 128.4297222,
			128.7258333, 128.8147222, 128.9630556, 129.0666667, 129.3333333, 129.6675, 129.9666667, 130.0897222, 130.4416667, 130.5472222,
			130.7230556, 130.8463889, 131.1630556, 131.4444444, 131.7119444, 131.8222222, 132.1369444, 132.2313889, 132.3888889, 132.4991667,
			132.7825, 133.0341667, 133.3333333, 133.7036111, 133.8147222, 134.0, 134.1297222, 134.4630556, 134.7591667, 135.1111111,
			135.4258333, 135.5555556, 135.5888889, 135.6444444, 135.6833333, 135.7833333, 135.8722222, 135.9777778, 136.0722222, 136.1111111,
			136.2222222, 136.3147222, 136.3797222, 136.5463889, 136.6944444, 136.8702778, 137.0277778, 137.0925, 137.2777778, 137.3333333,
			137.3786111, 137.4952778, 137.5991667, 137.7222222, 137.8325, 137.8777778, 138.0075, 138.0463889, 138.1111111, 138.4111111,
			138.6777778, 138.9944444, 139.2777778, 139.3944444, 139.7277778, 139.8277778, 139.9944444, 140.1111111, 140.3480556, 140.6297222,
			140.8813889, 140.9852778, 141.2813889, 141.3702778, 141.5186111, 141.6222222, 141.8888889, 142.2230556, 142.5222222, 142.6452778,
			142.9972222, 143.1027778, 143.2786111, 143.4019444, 143.7186111, 144.0, 144.2675, 144.3777778, 144.6925, 144.7869444,
			144.9444444, 145.0547222, 145.3380556, 145.5897222, 145.8888889, 145.9341667, 146.0638889, 146.1027778, 146.1675, 146.2130556,
			146.3297222, 146.4333333, 146.5563889, 146.6666667, 146.7, 146.7555556, 146.7944444, 146.8944444, 146.9833333, 147.0888889,
			147.1833333, 147.2222222, 147.3333333, 147.4258333, 147.4908333, 147.6575, 147.8055556, 147.9813889, 148.1388889, 148.2036111,
			148.3888889, 148.4444444, 148.4897222, 148.6063889, 148.7102778, 148.8333333, 148.9436111, 148.9888889, 149.1186111, 149.1575,
			149.2222222, 149.5222222, 149.7888889, 150.0, 150.1055556, 150.3888889, 150.5055556, 150.8388889, 150.9388889, 151.1055556,
			151.2222222, 151.4591667, 151.7408333, 151.9925, 152.0963889, 152.3925, 152.4813889, 152.6297222, 152.7333333, 153.0,
			153.3341667, 153.6333333, 153.7563889, 154.1083333, 154.2138889, 154.3897222, 154.5130556, 154.8297222, 155.1111111, 155.3786111,
			155.4888889, 155.8036111, 155.8980556, 156.0555556, 156.1658333, 156.4491667, 156.7008333, 157.0, 157.0452778, 157.175,
			157.2138889, 157.2786111, 157.3241667, 157.4408333, 157.5444444, 157.6675, 157.7777778, 158.1480556, 158.2591667, 158.4444444,
			158.5741667, 158.9075, 159.2036111, 159.5555556, 159.8702778, 160.0, 160.0925, 160.1575, 160.3241667, 160.4722222,
			160.6480556, 160.8055556, 160.8702778, 161.0555556, 161.1111111, 161.1563889, 161.2730556, 161.3769444, 161.5, 161.6102778,
			161.6555556, 161.7852778, 161.8241667, 161.8888889, 162.1888889, 162.4555556, 162.7722222, 163.0555556, 163.1722222, 163.5055556,
			163.6055556, 163.7722222, 163.8888889, 164.1258333, 164.4075, 164.6591667, 164.7630556, 165.0591667, 165.1480556, 165.2963889,
			165.4, 165.6666667, 166.0008333, 166.3, 166.4230556, 166.775, 166.8805556, 167.0563889, 167.1797222, 167.4963889,
			167.7777778, 168.0452778, 168.1555556, 168.4702778, 168.5647222, 168.7222222, 168.8325, 169.1158333, 169.3675, 169.6666667,
			169.7119444, 169.8416667, 169.8805556, 169.9452778, 169.9908333, 170.1075, 170.2111111, 170.3341667, 170.4444444, 170.8147222,
			170.9258333, 171.1111111, 171.2408333, 171.5741667, 171.8702778, 172.2222222, 172.5369444, 172.6666667, 172.7, 172.7555556,
			172.7944444, 172.8944444, 172.9833333, 173.0888889, 173.1833333, 173.2222222, 173.3333333, 173.3786111, 173.4952778, 173.5991667,
			173.7222222, 173.8325, 173.8777778, 174.0075, 174.0463889, 174.1111111, 174.4111111, 174.6777778, 174.9944444, 175.2777778,
			175.3944444, 175.7277778, 175.8277778, 175.9944444, 176.1111111, 176.3480556, 176.6297222, 176.8813889, 176.9852778, 177.2813889,
			177.3702778, 177.5186111, 177.6222222, 177.8888889, 178.2230556, 178.5222222, 178.6452778, 178.9972222, 179.1027778, 179.2786111,
			179.4019444, 179.7186111, 180.0, 180.2675, 180.3777778, 180.6925, 180.7869444, 180.9444444, 181.0547222, 181.3380556,
			181.5897222, 181.8888889, 181.9341667, 182.0638889, 182.1027778, 182.1675, 182.2130556, 182.3297222, 182.4333333, 182.5563889,
			182.6666667, 183.0369444, 183.1480556, 183.3333333, 183.4630556, 183.7963889, 184.0925, 184.4444444, 184.7591667, 184.8888889,
			184.9222222, 184.9777778, 185.0166667, 185.1166667, 185.2055556, 185.3111111, 185.4055556, 185.4444444, 185.5555556, 185.6480556,
			185.7130556, 185.8797222, 186.0277778, 186.2036111, 186.3611111, 186.4258333, 186.6111111, 186.6666667, 186.9666667, 187.2333333,
			187.55, 187.8333333, 187.95, 188.2833333, 188.3833333, 188.55, 188.6666667, 188.9036111, 189.1852778, 189.4369444,
			189.5408333, 189.8369444, 189.9258333, 190.0741667, 190.1777778, 190.4444444, 190.7786111, 191.0777778, 191.2008333, 191.5527778,
			191.6583333, 191.8341667, 191.9575, 192.2741667, 192.5555556, 192.8230556, 192.9333333, 193.2480556, 193.3425, 193.5,
			193.6102778, 193.8936111, 194.1452778, 194.4444444, 194.4897222, 194.6194444, 194.6583333, 194.7230556, 194.7686111, 194.8852778,
			194.9888889, 195.1119444, 195.2222222, 195.5925, 195.7036111, 195.8888889, 196.0186111, 196.3519444, 196.6480556, 197.0,
			197.3147222, 197.4444444, 197.4777778, 197.5333333, 197.5722222, 197.6722222, 197.7611111, 197.8666667, 197.9611111, 198.0,
			198.1111111, 198.2036111, 198.2686111, 198.4352778, 198.5833333, 198.7591667, 198.9166667, 198.9813889, 199.1666667, 199.2222222,
			199.2675, 199.3841667, 199.4880556, 199.6111111, 199.7213889, 199.7666667, 199.8963889, 199.9352778, 200.0, 200.2369444,
			200.5186111, 200.7702778, 200.8741667, 201.1702778, 201.2591667, 201.4075, 201.5111111, 201.7777778, 202.1119444, 202.4111111,
			202.5341667, 202.8861111, 202.9916667, 203.1675, 203.2908333, 203.6075, 203.8888889, 204.1563889, 204.2666667, 204.5813889,
			204.6758333, 204.8333333, 204.9436111, 205.2269444, 205.4786111, 205.7777778, 205.8230556, 205.9527778, 205.9916667, 206.0563889,
			206.1019444, 206.2186111, 206.3222222, 206.4452778, 206.5555556, 206.9258333, 207.0369444, 207.2222222, 207.3519444, 207.6852778,
			207.9813889, 208.3333333, 208.6480556, 208.7777778, 208.8111111, 208.8666667, 208.9055556, 209.0055556, 209.0944444, 209.2,
			209.2944444, 209.3333333, 209.4444444, 209.5369444, 209.6019444, 209.7686111, 209.9166667, 210.0, 210.0925, 210.25,
			210.3147222, 210.5, 210.5555556, 210.6008333, 210.7175, 210.8213889, 210.9444444, 211.0547222, 211.1, 211.2297222,
			211.2686111, 211.3333333, 211.6333333, 211.9, 212.2166667, 212.5, 212.6166667, 212.95, 213.05, 213.2166667,
			213.3333333, 213.6675, 213.9666667, 214.0897222, 214.4416667, 214.5472222, 214.7230556, 214.8463889, 215.1630556, 215.4444444,
			215.7119444, 215.8222222, 216.1369444, 216.2313889, 216.3888889, 216.4991667, 216.7825, 217.0341667, 217.3333333, 217.3786111,
			217.5083333, 217.5472222, 217.6119444, 217.6575, 217.7741667, 217.8777778, 218.0008333, 218.1111111, 218.4813889, 218.5925,
			218.7777778, 218.9075, 219.2408333, 219.5369444, 219.8888889, 220.2036111, 220.3333333, 220.3666667, 220.4222222, 220.4611111,
			220.5611111, 220.65, 220.7555556, 220.85, 220.8888889, 221.0, 221.0925, 221.1575, 221.3241667, 221.4722222,
			221.6480556, 221.8055556, 221.8702778, 222.0555556, 222.1111111, 222.1563889, 222.2730556, 222.3769444, 222.5, 222.6102778,
			222.6555556, 222.7852778, 222.8241667, 222.8888889, 223.1888889, 223.4555556, 223.7722222, 224.0555556, 224.1722222, 224.5055556,
			224.6055556, 224.7722222, 224.8888889, 225.1258333, 225.4075, 225.6591667, 225.7630556, 226.0591667, 226.1480556, 226.2963889,
			226.4, 226.6666667, 226.9341667, 227.0444444, 227.3591667, 227.4536111, 227.6111111, 227.7213889, 228.0047222, 228.2563889,
			228.5555556, 228.6008333, 228.7305556, 228.7694444, 228.8341667, 228.8797222, 228.9963889, 229.1, 229.2230556, 229.3333333,
			229.7036111, 229.8147222, 230.0, 230.1297222, 230.4630556, 230.7591667, 231.1111111, 231.4258333, 231.5555556, 231.5888889,
			231.6444444, 231.6833333, 231.7833333, 231.8722222, 231.9777778, 232.0722222, 232.1111111, 232.2222222, 232.3147222, 232.3797222,
			232.5463889, 232.6944444, 232.8702778, 233.0277778, 233.0925, 233.2777778, 233.3333333, 233.3786111, 233.4952778, 233.5991667,
			233.7222222, 233.8325, 233.8777778, 234.0075, 234.0463889, 234.1111111, 234.4111111, 234.6777778, 234.9944444, 235.2777778,
			235.3944444, 235.7277778, 235.8277778, 235.9944444, 236.1111111, 236.3480556, 236.6297222, 236.8813889, 236.9852778, 237.2813889,
			237.3702778, 237.5186111, 237.6222222, 237.8888889, 238.2230556, 238.5222222, 238.6452778, 238.9972222, 239.1027778, 239.2786111,
			239.4019444, 239.7186111, 240.0, 240.0452778, 240.175, 240.2138889, 240.2786111, 240.3241667, 240.4408333, 240.5444444,
			240.6675, 240.7777778, 241.1480556, 241.2591667, 241.4444444, 241.5741667, 241.9075, 242.2036111, 242.5555556, 242.8702778,
			243.0, 243.0333333, 243.0888889, 243.1277778, 243.2277778, 243.3166667, 243.4222222, 243.5166667, 243.5555556, 243.6666667,
			243.7591667, 243.8241667, 243.9908333, 244.1388889, 244.3147222, 244.4722222, 244.5369444, 244.7222222, 244.7777778, 244.8230556,
			244.9397222, 245.0436111, 245.1666667, 245.2769444, 245.3222222, 245.4519444, 245.4908333, 245.5555556, 245.8555556, 246.1222222,
			246.4388889, 246.7222222, 246.8388889, 247.1722222, 247.2722222, 247.4388889, 247.5555556, 247.7925, 248.0741667, 248.3258333,
			248.4297222, 248.7258333, 248.8147222, 248.9630556, 249.0666667, 249.3333333, 249.6675, 249.9666667, 250.0897222, 250.4416667,
			250.5472222, 250.7230556, 250.8463889, 251.1630556, 251.4444444, 251.7119444, 251.8222222, 252.1369444, 252.2313889, 252.3888889,
			252.4991667, 252.7825, 253.0341667, 253.3333333, 253.7036111, 253.8147222, 254.0, 254.1297222, 254.4630556, 254.7591667,
			255.1111111, 255.4258333, 255.5555556, 255.5888889, 255.6444444, 255.6833333, 255.7833333, 255.8722222, 255.9777778, 256.0722222,
			256.1111111, 256.2222222, 256.3147222, 256.3797222, 256.5463889, 256.6944444, 256.8702778, 257.0277778, 257.0925, 257.2777778,
			257.3333333, 257.3786111, 257.4952778, 257.5991667, 257.7222222, 257.8325, 257.8777778, 258.0075, 258.0463889, 258.1111111,
			258.4111111, 258.6777778, 258.9944444, 259.2777778, 259.3944444, 259.7277778, 259.8277778, 259.9944444, 260.1111111, 260.3480556,
			260.6297222, 260.8813889, 260.9852778, 261.2813889, 261.3702778, 261.5186111, 261.6222222, 261.8888889, 262.2230556, 262.5222222,
			262.6452778, 262.9972222, 263.1027778, 263.2786111, 263.4019444, 263.7186111, 264.0, 264.2675, 264.3777778, 264.6925,
			264.7869444, 264.9444444, 265.0547222, 265.3380556, 265.5897222, 265.8888889, 265.9341667, 266.0638889, 266.1027778, 266.1675,
			266.2130556, 266.3297222, 266.4333333, 266.5563889, 266.6666667, 266.7, 266.7555556, 266.7944444, 266.8944444, 266.9833333,
			267.0888889, 267.1833333, 267.2222222, 267.3333333, 267.4258333, 267.4908333, 267.6575, 267.8055556, 267.9813889, 268.1388889,
			268.2036111, 268.3888889, 268.4444444, 268.4897222, 268.6063889, 268.7102778, 268.8333333, 268.9436111, 268.9888889, 269.1186111,
			269.1575, 269.2222222, 269.5222222, 269.7888889, 270.0, 270.1055556, 270.3888889, 270.5055556, 270.8388889, 270.9388889,
			271.1055556, 271.2222222, 271.4591667, 271.7408333, 271.9925, 272.0963889, 272.3925, 272.4813889, 272.6297222, 272.7333333,
			273.0, 273.3341667, 273.6333333, 273.7563889, 274.1083333, 274.2138889, 274.3897222, 274.5130556, 274.8297222, 275.1111111,
			275.3786111, 275.4888889, 275.8036111, 275.8980556, 276.0555556, 276.1658333, 276.4491667, 276.7008333, 277.0, 277.0452778,
			277.175, 277.2138889, 277.2786111, 277.3241667, 277.4408333, 277.5444444, 277.6675, 277.7777778, 278.1480556, 278.2591667,
			278.4444444, 278.5741667, 278.9075, 279.2036111, 279.5555556, 279.8702778, 280.0, 280.0925, 280.1575, 280.3241667,
			280.4722222, 280.6480556, 280.8055556, 280.8702778, 281.0555556, 281.1111111, 281.1563889, 281.2730556, 281.3769444, 281.5,
			281.6102778, 281.6555556, 281.7852778, 281.8241667, 281.8888889, 282.1888889, 282.4555556, 282.7722222, 283.0555556, 283.1722222,
			283.5055556, 283.6055556, 283.7722222, 283.8888889, 284.1258333, 284.4075, 284.6591667, 284.7630556, 285.0591667, 285.1480556,
			285.2963889, 285.4, 285.6666667, 286.0008333, 286.3, 286.4230556, 286.775, 286.8805556, 287.0563889, 287.1797222,
			287.4963889, 287.7777778, 288.0452778, 288.1555556, 288.4702778, 288.5647222, 288.7222222, 288.8325, 289.1158333, 289.3675,
			289.6666667, 289.7119444, 289.8416667, 289.8805556, 289.9452778, 289.9908333, 290.1075, 290.2111111, 290.3341667, 290.4444444,
			290.8147222, 290.9258333, 291.1111111, 291.2408333, 291.5741667, 291.8702778, 292.2222222, 292.5369444, 292.6666667, 292.7,
			292.7555556, 292.7944444, 292.8944444, 292.9833333, 293.0888889, 293.1833333, 293.2222222, 293.3333333, 293.3786111, 293.4952778,
			293.5991667, 293.7222222, 293.8325, 293.8777778, 294.0075, 294.0463889, 294.1111111, 294.4111111, 294.6777778, 294.9944444,
			295.2777778, 295.3944444, 295.7277778, 295.8277778, 295.9944444, 296.1111111, 296.3480556, 296.6297222, 296.8813889, 296.9852778,
			297.2813889, 297.3702778, 297.5186111, 297.6222222, 297.8888889, 298.2230556, 298.5222222, 298.6452778, 298.9972222, 299.1027778,
			299.2786111, 299.4019444, 299.7186111, 300.0, 300.2675, 300.3777778, 300.6925, 300.7869444, 300.9444444, 301.0547222,
			301.3380556, 301.5897222, 301.8888889, 301.9341667, 302.0638889, 302.1027778, 302.1675, 302.2130556, 302.3297222, 302.4333333,
			302.5563889, 302.6666667, 303.0369444, 303.1480556, 303.3333333, 303.4630556, 303.7963889, 304.0925, 304.4444444, 304.7591667,
			304.8888889, 304.9222222, 304.9777778, 305.0166667, 305.1166667, 305.2055556, 305.3111111, 305.4055556, 305.4444444, 305.5555556,
			305.6480556, 305.7130556, 305.8797222, 306.0277778, 306.2036111, 306.3611111, 306.4258333, 306.6111111, 306.6666667, 306.9666667,
			307.2333333, 307.55, 307.8333333, 307.95, 308.2833333, 308.3833333, 308.55, 308.6666667, 308.9036111, 309.1852778,
			309.4369444, 309.5408333, 309.8369444, 309.9258333, 310.0741667, 310.1777778, 310.4444444, 310.7786111, 311.0777778, 311.2008333,
			311.5527778, 311.6583333, 311.8341667, 311.9575, 312.2741667, 312.5555556, 312.8230556, 312.9333333, 313.2480556, 313.3425,
			313.5, 313.6102778, 313.8936111, 314.1452778, 314.4444444, 314.4897222, 314.6194444, 314.6583333, 314.7230556, 314.7686111,
			314.8852778, 314.9888889, 315.1119444, 315.2222222, 315.5925, 315.7036111, 315.8888889, 316.0186111, 316.3519444, 316.6480556,
			317.0, 317.3147222, 317.4444444, 317.4777778, 317.5333333, 317.5722222, 317.6722222, 317.7611111, 317.8666667, 317.9611111,
			318.0, 318.1111111, 318.2036111, 318.2686111, 318.4352778, 318.5833333, 318.7591667, 318.9166667, 318.9813889, 319.1666667,
			319.2222222, 319.2675, 319.3841667, 319.4880556, 319.6111111, 319.7213889, 319.7666667, 319.8963889, 319.9352778, 320.0,
			320.2369444, 320.5186111, 320.7702778, 320.8741667, 321.1702778, 321.2591667, 321.4075, 321.5111111, 321.7777778, 322.1119444,
			322.4111111, 322.5341667, 322.8861111, 322.9916667, 323.1675, 323.2908333, 323.6075, 323.8888889, 324.1563889, 324.2666667,
			324.5813889, 324.6758333, 324.8333333, 324.9436111, 325.2269444, 325.4786111, 325.7777778, 325.8230556, 325.9527778, 325.9916667,
			326.0563889, 326.1019444, 326.2186111, 326.3222222, 326.4452778, 326.5555556, 326.9258333, 327.0369444, 327.2222222, 327.3519444,
			327.6852778, 327.9813889, 328.3333333, 328.6480556, 328.7777778, 328.8111111, 328.8666667, 328.9055556, 329.0055556, 329.0944444,
			329.2, 329.2944444, 329.3333333, 329.4444444, 329.5369444, 329.6019444, 329.7686111, 329.9166667, 330.0, 330.0925,
			330.25, 330.3147222, 330.5, 330.5555556, 330.6008333, 330.7175, 330.8213889, 330.9444444, 331.0547222, 331.1,
			331.2297222, 331.2686111, 331.3333333, 331.6333333, 331.9, 332.2166667, 332.5, 332.6166667, 332.95, 333.05,
			333.2166667, 333.3333333, 333.6675, 333.9666667, 334.0897222, 334.4416667, 334.5472222, 334.7230556, 334.8463889, 335.1630556,
			335.4444444, 335.7119444, 335.8222222, 336.1369444, 336.2313889, 336.3888889, 336.4991667, 336.7825, 337.0341667, 337.3333333,
			337.3786111, 337.5083333, 337.5472222, 337.6119444, 337.6575, 337.7741667, 337.8777778, 338.0008333, 338.1111111, 338.4813889,
			338.5925, 338.7777778, 338.9075, 339.2408333, 339.5369444, 339.8888889, 340.2036111, 340.3333333, 340.3666667, 340.4222222,
			340.4611111, 340.5611111, 340.65, 340.7555556, 340.85, 340.8888889, 341.0, 341.0925, 341.1575, 341.3241667,
			341.4722222, 341.6480556, 341.8055556, 341.8702778, 342.0555556, 342.1111111, 342.1563889, 342.2730556, 342.3769444, 342.5,
			342.6102778, 342.6555556, 342.7852778, 342.8241667, 342.8888889, 343.1888889, 343.4555556, 343.7722222, 344.0555556, 344.1722222,
			344.5055556, 344.6055556, 344.7722222, 344.8888889, 345.1258333, 345.4075, 345.6591667, 345.7630556, 346.0591667, 346.1480556,
			346.2963889, 346.4, 346.6666667, 346.9341667, 347.0444444, 347.3591667, 347.4536111, 347.6111111, 347.7213889, 348.0047222,
			348.2563889, 348.5555556, 348.6008333, 348.7305556, 348.7694444, 348.8341667, 348.8797222, 348.9963889, 349.1, 349.2230556,
			349.3333333, 349.7036111, 349.8147222, 350.0, 350.1297222, 350.4630556, 350.7591667, 351.1111111, 351.4258333, 351.5555556,
			351.5888889, 351.6444444, 351.6833333, 351.7833333, 351.8722222, 351.9777778, 352.0722222, 352.1111111, 352.2222222, 352.3147222,
			352.3797222, 352.5463889, 352.6944444, 352.8702778, 353.0277778, 353.0925, 353.2777778, 353.3333333, 353.3786111, 353.4952778,
			353.5991667, 353.7222222, 353.8325, 353.8777778, 354.0075, 354.0463889, 354.1111111, 354.4111111, 354.6777778, 354.9944444,
			355.2777778, 355.3944444, 355.7283333, 355.8277778, 355.9944444, 356.1111111, 356.3480556, 356.6297222, 356.8813889, 356.9852778,
			357.2813889, 357.3702778, 357.5186111, 357.6222222, 357.8888889, 358.2230556, 358.5222222, 358.6452778, 358.9972222, 359.1027778,
			359.2786111, 359.4019444, 359.7186111, 360.0
		};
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
		//IL_003e: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_013a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected O, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Expected O, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected O, but got Unknown
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Expected O, but got Unknown
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Expected O, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Expected O, but got Unknown
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ec: Expected O, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Expected O, but got Unknown
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0234: Expected O, but got Unknown
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Expected O, but got Unknown
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected O, but got Unknown
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Expected O, but got Unknown
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Expected O, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_028a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected O, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Expected O, but got Unknown
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Expected O, but got Unknown
		//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected O, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected O, but got Unknown
		//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f4: Expected O, but got Unknown
		//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0300: Expected O, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected O, but got Unknown
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_031a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Expected O, but got Unknown
		//IL_0326: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Expected O, but got Unknown
		//IL_0332: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Expected O, but got Unknown
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Expected O, but got Unknown
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Expected O, but got Unknown
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected O, but got Unknown
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected O, but got Unknown
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Expected O, but got Unknown
		//IL_037a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0384: Expected O, but got Unknown
		//IL_0386: Unknown result type (might be due to invalid IL or missing references)
		//IL_0390: Expected O, but got Unknown
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Expected O, but got Unknown
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a8: Expected O, but got Unknown
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Expected O, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Expected O, but got Unknown
		//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Expected O, but got Unknown
		//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Expected O, but got Unknown
		//IL_03da: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Expected O, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f0: Expected O, but got Unknown
		//IL_03f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fc: Expected O, but got Unknown
		//IL_03fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Expected O, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Expected O, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected O, but got Unknown
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_042c: Expected O, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected O, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Expected O, but got Unknown
		//IL_0446: Unknown result type (might be due to invalid IL or missing references)
		//IL_0450: Expected O, but got Unknown
		//IL_0452: Unknown result type (might be due to invalid IL or missing references)
		//IL_045c: Expected O, but got Unknown
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected O, but got Unknown
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Expected O, but got Unknown
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_0480: Expected O, but got Unknown
		//IL_0482: Unknown result type (might be due to invalid IL or missing references)
		//IL_048c: Expected O, but got Unknown
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected O, but got Unknown
		//IL_04a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b0: Expected O, but got Unknown
		//IL_04b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected O, but got Unknown
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Expected O, but got Unknown
		//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d4: Expected O, but got Unknown
		//IL_04d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e0: Expected O, but got Unknown
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ec: Expected O, but got Unknown
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected O, but got Unknown
		//IL_04fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0504: Expected O, but got Unknown
		//IL_0506: Unknown result type (might be due to invalid IL or missing references)
		//IL_0510: Expected O, but got Unknown
		//IL_0512: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Expected O, but got Unknown
		//IL_051e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Expected O, but got Unknown
		//IL_052a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Expected O, but got Unknown
		//IL_0536: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Expected O, but got Unknown
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_054c: Expected O, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0558: Expected O, but got Unknown
		//IL_055a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Expected O, but got Unknown
		//IL_0566: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Expected O, but got Unknown
		//IL_0572: Unknown result type (might be due to invalid IL or missing references)
		//IL_057c: Expected O, but got Unknown
		//IL_057e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0588: Expected O, but got Unknown
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Expected O, but got Unknown
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Expected O, but got Unknown
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ac: Expected O, but got Unknown
		//IL_05ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Expected O, but got Unknown
		//IL_05ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Expected O, but got Unknown
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Expected O, but got Unknown
		//IL_05d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Expected O, but got Unknown
		//IL_05de: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Expected O, but got Unknown
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Expected O, but got Unknown
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected O, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_060c: Expected O, but got Unknown
		//IL_060e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Expected O, but got Unknown
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Expected O, but got Unknown
		//IL_063e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected O, but got Unknown
		//IL_064a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0654: Expected O, but got Unknown
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_066c: Expected O, but got Unknown
		//IL_066e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Expected O, but got Unknown
		//IL_067a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0684: Expected O, but got Unknown
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_0690: Expected O, but got Unknown
		//IL_0692: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Expected O, but got Unknown
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a8: Expected O, but got Unknown
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b4: Expected O, but got Unknown
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Expected O, but got Unknown
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cc: Expected O, but got Unknown
		//IL_06ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d8: Expected O, but got Unknown
		//IL_06da: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e4: Expected O, but got Unknown
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f0: Expected O, but got Unknown
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Expected O, but got Unknown
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Expected O, but got Unknown
		//IL_0a53: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a5d: Expected O, but got Unknown
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Expected O, but got Unknown
		//IL_10bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c5: Expected O, but got Unknown
		//IL_11f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fd: Expected O, but got Unknown
		//IL_12c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12cd: Expected O, but got Unknown
		//IL_1320: Unknown result type (might be due to invalid IL or missing references)
		//IL_132a: Expected O, but got Unknown
		//IL_1b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4c: Expected O, but got Unknown
		//IL_1bef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf9: Expected O, but got Unknown
		//IL_1c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ca6: Expected O, but got Unknown
		//IL_1d49: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d53: Expected O, but got Unknown
		//IL_1de9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1df3: Expected O, but got Unknown
		//IL_1e96: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea0: Expected O, but got Unknown
		//IL_1f43: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f4d: Expected O, but got Unknown
		//IL_1ff0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ffa: Expected O, but got Unknown
		//IL_209d: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a7: Expected O, but got Unknown
		//IL_214b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2155: Expected O, but got Unknown
		//IL_21f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2203: Expected O, but got Unknown
		//IL_22a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b1: Expected O, but got Unknown
		//IL_2355: Unknown result type (might be due to invalid IL or missing references)
		//IL_235f: Expected O, but got Unknown
		//IL_2403: Unknown result type (might be due to invalid IL or missing references)
		//IL_240d: Expected O, but got Unknown
		//IL_24b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_24bb: Expected O, but got Unknown
		//IL_255f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2569: Expected O, but got Unknown
		//IL_260d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2617: Expected O, but got Unknown
		//IL_26bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_26c5: Expected O, but got Unknown
		//IL_2769: Unknown result type (might be due to invalid IL or missing references)
		//IL_2773: Expected O, but got Unknown
		//IL_2817: Unknown result type (might be due to invalid IL or missing references)
		//IL_2821: Expected O, but got Unknown
		//IL_28c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_28cf: Expected O, but got Unknown
		//IL_2973: Unknown result type (might be due to invalid IL or missing references)
		//IL_297d: Expected O, but got Unknown
		//IL_2a25: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a2f: Expected O, but got Unknown
		//IL_2b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b85: Expected O, but got Unknown
		//IL_2c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c7c: Expected O, but got Unknown
		//IL_2fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd4: Expected O, but got Unknown
		//IL_307e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3088: Expected O, but got Unknown
		//IL_3132: Unknown result type (might be due to invalid IL or missing references)
		//IL_313c: Expected O, but got Unknown
		//IL_31e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_31f0: Expected O, but got Unknown
		//IL_328d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3297: Expected O, but got Unknown
		//IL_3341: Unknown result type (might be due to invalid IL or missing references)
		//IL_334b: Expected O, but got Unknown
		//IL_33f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_33ff: Expected O, but got Unknown
		//IL_34a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_34b3: Expected O, but got Unknown
		//IL_355d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3567: Expected O, but got Unknown
		//IL_3612: Unknown result type (might be due to invalid IL or missing references)
		//IL_361c: Expected O, but got Unknown
		//IL_36c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_36d1: Expected O, but got Unknown
		//IL_377c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3786: Expected O, but got Unknown
		//IL_3831: Unknown result type (might be due to invalid IL or missing references)
		//IL_383b: Expected O, but got Unknown
		//IL_38e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_38f0: Expected O, but got Unknown
		//IL_399b: Unknown result type (might be due to invalid IL or missing references)
		//IL_39a5: Expected O, but got Unknown
		//IL_3a50: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a5a: Expected O, but got Unknown
		//IL_3b05: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b0f: Expected O, but got Unknown
		//IL_3bba: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc4: Expected O, but got Unknown
		//IL_3c6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c79: Expected O, but got Unknown
		//IL_3d24: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d2e: Expected O, but got Unknown
		//IL_3dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3de3: Expected O, but got Unknown
		//IL_3e8e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e98: Expected O, but got Unknown
		//IL_3f47: Unknown result type (might be due to invalid IL or missing references)
		//IL_3f51: Expected O, but got Unknown
		//IL_409d: Unknown result type (might be due to invalid IL or missing references)
		//IL_40a7: Expected O, but got Unknown
		//IL_419b: Unknown result type (might be due to invalid IL or missing references)
		//IL_41a5: Expected O, but got Unknown
		//IL_431c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4326: Expected O, but got Unknown
		//IL_458e: Unknown result type (might be due to invalid IL or missing references)
		//IL_4598: Expected O, but got Unknown
		//IL_46ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_4709: Expected O, but got Unknown
		//IL_49fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_4a07: Expected O, but got Unknown
		//IL_4d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_4d0c: Expected O, but got Unknown
		//IL_5010: Unknown result type (might be due to invalid IL or missing references)
		//IL_501a: Expected O, but got Unknown
		//IL_50be: Unknown result type (might be due to invalid IL or missing references)
		//IL_50c8: Expected O, but got Unknown
		//IL_53cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_53d9: Expected O, but got Unknown
		//IL_56d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_56e0: Expected O, but got Unknown
		//IL_59dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_59e7: Expected O, but got Unknown
		//IL_5ceb: Unknown result type (might be due to invalid IL or missing references)
		//IL_5cf5: Expected O, but got Unknown
		//IL_5d99: Unknown result type (might be due to invalid IL or missing references)
		//IL_5da3: Expected O, but got Unknown
		//IL_6009: Unknown result type (might be due to invalid IL or missing references)
		//IL_6013: Expected O, but got Unknown
		//IL_60fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_6108: Expected O, but got Unknown
		//IL_61d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_61dd: Expected O, but got Unknown
		//IL_628c: Unknown result type (might be due to invalid IL or missing references)
		//IL_6296: Expected O, but got Unknown
		//IL_655e: Unknown result type (might be due to invalid IL or missing references)
		//IL_6568: Expected O, but got Unknown
		//IL_6617: Unknown result type (might be due to invalid IL or missing references)
		//IL_6621: Expected O, but got Unknown
		//IL_66d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_66dd: Expected O, but got Unknown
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmMarriageMatching));
		DataGridViewCellStyle val37 = new DataGridViewCellStyle();
		DataGridViewCellStyle val38 = new DataGridViewCellStyle();
		DataGridViewCellStyle val39 = new DataGridViewCellStyle();
		DataGridViewCellStyle val40 = new DataGridViewCellStyle();
		DataGridViewCellStyle val41 = new DataGridViewCellStyle();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn44 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		RP = new DataGridView();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
		GroupBox2 = new GroupBox();
		TxtBoySecond = new TextBox();
		TxtBoyMinute = new TextBox();
		TxtBoyHour = new TextBox();
		TxtWeekDay = new TextBox();
		TxtBoyYear = new TextBox();
		TxtBoyMonth = new TextBox();
		TxtBoyDay = new TextBox();
		TxtBoyPlace = new TextBox();
		TxtBoyTcMM = new TextBox();
		TxtBoyTcHH = new TextBox();
		TxtBoyTcPM = new TextBox();
		TxtBoyTzMM = new TextBox();
		TxtBoyTzHH = new TextBox();
		TxtBoyTzPM = new TextBox();
		TxtBoyLonEW = new TextBox();
		TxtBoyLonSec = new TextBox();
		TxtBoyLonMin = new TextBox();
		TxtBoyLonDeg = new TextBox();
		TxtBoyLatNS = new TextBox();
		TxtBoyLatSec = new TextBox();
		TxtBoyLatMin = new TextBox();
		TxtBoyLatDeg = new TextBox();
		CmbRot = new ComboBox();
		cmbMF = new ComboBox();
		txtBoyName = new TextBox();
		GroupBox1 = new GroupBox();
		TxtGirlSec = new TextBox();
		TxtGirlMin = new TextBox();
		TxtGirlHour = new TextBox();
		TextBox4 = new TextBox();
		TxtGirlYear = new TextBox();
		TxtGirlMonth = new TextBox();
		TxtGirlDay = new TextBox();
		TxtGirlPlace = new TextBox();
		TxtGirlTcMM = new TextBox();
		TxtGirlTcHH = new TextBox();
		TxtGirlTcPM = new TextBox();
		TxtGirlTzMM = new TextBox();
		TxtGirlTzHH = new TextBox();
		TxtGirlTzPM = new TextBox();
		TxtGirlLonEW = new TextBox();
		TxtGirlLonS = new TextBox();
		TxtGirlLonM = new TextBox();
		TxtGirlLonD = new TextBox();
		TxtGirlLatNS = new TextBox();
		TxtGirlLatS = new TextBox();
		TxtGirlLatM = new TextBox();
		TxtGirlLatD = new TextBox();
		ComboBox1 = new ComboBox();
		ComboBox2 = new ComboBox();
		TxtGirlName = new TextBox();
		Button2 = new Button();
		Button6 = new Button();
		lblBoy = new Label();
		Button3 = new Button();
		Panel1 = new Panel();
		Button1 = new Button();
		CmbLang = new ComboBox();
		DataGridView7 = new DataGridView();
		Column18 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		DataGridView6 = new DataGridView();
		Column17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		DataGridView5 = new DataGridView();
		Bhu = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
		DataGridView4 = new DataGridView();
		Column2 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		DataGridView12 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridView11 = new DataGridView();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridView10 = new DataGridView();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridView9 = new DataGridView();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		Label1 = new Label();
		PrnChart = new PrintDocument();
		PrintPreviewDialog1 = new PrintPreviewDialog();
		DataGridView1 = new DataGridView();
		Column4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn21 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn23 = new DataGridViewTextBoxColumn();
		Label2 = new Label();
		Label3 = new Label();
		Label4 = new Label();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)RP).BeginInit();
		((Control)GroupBox2).SuspendLayout();
		((Control)GroupBox1).SuspendLayout();
		((Control)Panel1).SuspendLayout();
		((ISupportInitialize)DataGridView7).BeginInit();
		((ISupportInitialize)DataGridView6).BeginInit();
		((ISupportInitialize)DataGridView5).BeginInit();
		((ISupportInitialize)DataGridView4).BeginInit();
		((ISupportInitialize)DataGridView12).BeginInit();
		((ISupportInitialize)DataGridView11).BeginInit();
		((ISupportInitialize)DataGridView10).BeginInit();
		((ISupportInitialize)DataGridView9).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.AllowUserToDeleteRows = false;
		DataGridView2.AllowUserToResizeColumns = false;
		DataGridView2.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(255, 255, 128);
		DataGridView2.AlternatingRowsDefaultCellStyle = val;
		DataGridView2.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView2.BorderStyle = (BorderStyle)0;
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = Color.MediumSpringGreen;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		DataGridView2.ColumnHeadersDefaultCellStyle = val2;
		DataGridView2.ColumnHeadersHeight = 22;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[14]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)DataGridViewTextBoxColumn35,
			(DataGridViewColumn)DataGridViewTextBoxColumn36,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn40,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)DataGridViewTextBoxColumn44,
			(DataGridViewColumn)DataGridViewTextBoxColumn45,
			(DataGridViewColumn)Column3
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		val3.WrapMode = (DataGridViewTriState)2;
		DataGridView2.DefaultCellStyle = val3;
		DataGridView2.EditMode = (DataGridViewEditMode)1;
		DataGridView2.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView2;
		Point location = new Point(10, 132);
		((Control)dataGridView).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = Color.Black;
		val4.SelectionBackColor = Color.White;
		val4.SelectionForeColor = Color.Black;
		DataGridView2.RowsDefaultCellStyle = val4;
		DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView2.RowTemplate.Height = 16;
		DataGridView2.ScrollBars = (ScrollBars)0;
		DataGridView2.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView2.ShowCellToolTips = false;
		DataGridView dataGridView2 = DataGridView2;
		Size size = new Size(506, 413);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView2).TabIndex = 153;
		((Control)DataGridView2).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).FillWeight = 315.5738f;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Name = "DataGridViewTextBoxColumn32";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).ReadOnly = true;
		DataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Name = "DataGridViewTextBoxColumn33";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).ReadOnly = true;
		DataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).ReadOnly = true;
		DataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).HeaderText = "BTL";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).Name = "DataGridViewTextBoxColumn35";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).ReadOnly = true;
		DataGridViewTextBoxColumn35.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn36).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).Name = "DataGridViewTextBoxColumn36";
		((DataGridViewColumn)DataGridViewTextBoxColumn36).ReadOnly = true;
		DataGridViewTextBoxColumn36.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column1).HeaderText = "Pada";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Name = "DataGridViewTextBoxColumn38";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).ReadOnly = true;
		DataGridViewTextBoxColumn38.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Width = 75;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).FillWeight = 101.6691f;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).ReadOnly = true;
		DataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).ReadOnly = true;
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).ReadOnly = true;
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).ReadOnly = true;
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).Name = "DataGridViewTextBoxColumn44";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).ReadOnly = true;
		DataGridViewTextBoxColumn44.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).FillWeight = 75.8619f;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).Name = "DataGridViewTextBoxColumn45";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).ReadOnly = true;
		DataGridViewTextBoxColumn45.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column3).HeaderText = "Pada";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).ReadOnly = true;
		RP.AllowUserToAddRows = false;
		RP.AllowUserToDeleteRows = false;
		RP.AllowUserToResizeColumns = false;
		RP.AllowUserToResizeRows = false;
		val5.BackColor = Color.FromArgb(255, 224, 192);
		RP.AlternatingRowsDefaultCellStyle = val5;
		RP.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		RP.BackgroundColor = SystemColors.ButtonHighlight;
		RP.BorderStyle = (BorderStyle)0;
		val6.Alignment = (DataGridViewContentAlignment)16;
		val6.BackColor = Color.MediumSpringGreen;
		val6.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val6.ForeColor = SystemColors.WindowText;
		val6.SelectionBackColor = SystemColors.Highlight;
		val6.SelectionForeColor = SystemColors.HighlightText;
		val6.WrapMode = (DataGridViewTriState)1;
		RP.ColumnHeadersDefaultCellStyle = val6;
		RP.ColumnHeadersHeight = 22;
		RP.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[14]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)DataGridViewTextBoxColumn10,
			(DataGridViewColumn)DataGridViewTextBoxColumn11,
			(DataGridViewColumn)DataGridViewTextBoxColumn12,
			(DataGridViewColumn)DataGridViewTextBoxColumn13,
			(DataGridViewColumn)DataGridViewTextBoxColumn14,
			(DataGridViewColumn)DataGridViewTextBoxColumn15,
			(DataGridViewColumn)DataGridViewTextBoxColumn16,
			(DataGridViewColumn)DataGridViewTextBoxColumn17,
			(DataGridViewColumn)DataGridViewTextBoxColumn18,
			(DataGridViewColumn)DataGridViewTextBoxColumn19,
			(DataGridViewColumn)DataGridViewTextBoxColumn20,
			(DataGridViewColumn)DataGridViewTextBoxColumn24,
			(DataGridViewColumn)DataGridViewTextBoxColumn26
		});
		val7.Alignment = (DataGridViewContentAlignment)16;
		val7.BackColor = SystemColors.Window;
		val7.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val7.ForeColor = SystemColors.ControlText;
		val7.SelectionBackColor = Color.White;
		val7.SelectionForeColor = Color.Black;
		val7.WrapMode = (DataGridViewTriState)2;
		RP.DefaultCellStyle = val7;
		RP.EditMode = (DataGridViewEditMode)1;
		RP.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView rP = RP;
		location = new Point(522, 132);
		((Control)rP).Location = location;
		((Control)RP).Name = "RP";
		RP.ReadOnly = true;
		RP.RowHeadersVisible = false;
		val8.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val8.ForeColor = Color.Black;
		val8.SelectionBackColor = Color.White;
		val8.SelectionForeColor = Color.Black;
		RP.RowsDefaultCellStyle = val8;
		RP.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		RP.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		RP.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		RP.RowTemplate.Height = 16;
		RP.ScrollBars = (ScrollBars)0;
		RP.SelectionMode = (DataGridViewSelectionMode)1;
		RP.ShowCellToolTips = false;
		DataGridView rP2 = RP;
		size = new Size(508, 413);
		((Control)rP2).Size = size;
		((Control)RP).TabIndex = 152;
		((Control)RP).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).FillWeight = 100.6098f;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).ReadOnly = true;
		DataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).ReadOnly = true;
		DataGridViewTextBoxColumn10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).ReadOnly = true;
		DataGridViewTextBoxColumn11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "BTL";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).ReadOnly = true;
		DataGridViewTextBoxColumn12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).ReadOnly = true;
		DataGridViewTextBoxColumn13.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).ReadOnly = true;
		DataGridViewTextBoxColumn15.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Width = 75;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).FillWeight = 129.5305f;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).ReadOnly = true;
		DataGridViewTextBoxColumn16.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).ReadOnly = true;
		DataGridViewTextBoxColumn17.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).ReadOnly = true;
		DataGridViewTextBoxColumn18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).ReadOnly = true;
		DataGridViewTextBoxColumn19.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).ReadOnly = true;
		DataGridViewTextBoxColumn20.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).FillWeight = 96.65108f;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn24).Name = "DataGridViewTextBoxColumn24";
		((DataGridViewColumn)DataGridViewTextBoxColumn24).ReadOnly = true;
		DataGridViewTextBoxColumn24.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn26).Name = "DataGridViewTextBoxColumn26";
		((DataGridViewColumn)DataGridViewTextBoxColumn26).ReadOnly = true;
		((Control)GroupBox2).Anchor = (AnchorStyles)15;
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoySecond);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyMinute);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyHour);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtWeekDay);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyYear);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyMonth);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyDay);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyPlace);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyTcMM);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyTcHH);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyTcPM);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyTzMM);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyTzHH);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyTzPM);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLonEW);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLonSec);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLonMin);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLonDeg);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLatNS);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLatSec);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLatMin);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtBoyLatDeg);
		((Control)GroupBox2).Controls.Add((Control)(object)CmbRot);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbMF);
		((Control)GroupBox2).Controls.Add((Control)(object)txtBoyName);
		((Control)GroupBox2).ForeColor = SystemColors.ActiveCaptionText;
		GroupBox groupBox = GroupBox2;
		location = new Point(9, 60);
		((Control)groupBox).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox2 = GroupBox2;
		size = new Size(537, 66);
		((Control)groupBox2).Size = size;
		((Control)GroupBox2).TabIndex = 154;
		GroupBox2.TabStop = false;
		((TextBoxBase)TxtBoySecond).BorderStyle = (BorderStyle)1;
		((Control)TxtBoySecond).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoySecond).ForeColor = Color.Red;
		TextBox txtBoySecond = TxtBoySecond;
		location = new Point(429, 18);
		((Control)txtBoySecond).Location = location;
		((Control)TxtBoySecond).Name = "TxtBoySecond";
		TextBox txtBoySecond2 = TxtBoySecond;
		size = new Size(25, 22);
		((Control)txtBoySecond2).Size = size;
		((Control)TxtBoySecond).TabIndex = 8;
		TxtBoySecond.Text = "25";
		TxtBoySecond.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyMinute).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyMinute).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyMinute).ForeColor = Color.Red;
		TextBox txtBoyMinute = TxtBoyMinute;
		location = new Point(405, 18);
		((Control)txtBoyMinute).Location = location;
		((Control)TxtBoyMinute).Name = "TxtBoyMinute";
		TextBox txtBoyMinute2 = TxtBoyMinute;
		size = new Size(25, 22);
		((Control)txtBoyMinute2).Size = size;
		((Control)TxtBoyMinute).TabIndex = 7;
		TxtBoyMinute.Text = "59";
		TxtBoyMinute.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyHour).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyHour).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyHour).ForeColor = Color.Red;
		TextBox txtBoyHour = TxtBoyHour;
		location = new Point(381, 18);
		((Control)txtBoyHour).Location = location;
		((Control)TxtBoyHour).Name = "TxtBoyHour";
		TextBox txtBoyHour2 = TxtBoyHour;
		size = new Size(25, 22);
		((Control)txtBoyHour2).Size = size;
		((Control)TxtBoyHour).TabIndex = 6;
		TxtBoyHour.Text = "03";
		TxtBoyHour.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtWeekDay).BorderStyle = (BorderStyle)1;
		((Control)TxtWeekDay).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtWeekDay).ForeColor = Color.Red;
		TextBox txtWeekDay = TxtWeekDay;
		location = new Point(318, 18);
		((Control)txtWeekDay).Location = location;
		((Control)TxtWeekDay).Name = "TxtWeekDay";
		TextBox txtWeekDay2 = TxtWeekDay;
		size = new Size(55, 22);
		((Control)txtWeekDay2).Size = size;
		((Control)TxtWeekDay).TabIndex = 171;
		TxtWeekDay.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyYear).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyYear).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyYear).ForeColor = Color.Red;
		TextBox txtBoyYear = TxtBoyYear;
		location = new Point(264, 18);
		((Control)txtBoyYear).Location = location;
		((Control)TxtBoyYear).Name = "TxtBoyYear";
		TextBox txtBoyYear2 = TxtBoyYear;
		size = new Size(49, 22);
		((Control)txtBoyYear2).Size = size;
		((Control)TxtBoyYear).TabIndex = 5;
		TxtBoyYear.Text = "1964";
		TxtBoyYear.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyMonth).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyMonth).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyMonth).ForeColor = Color.Red;
		TextBox txtBoyMonth = TxtBoyMonth;
		location = new Point(239, 18);
		((Control)txtBoyMonth).Location = location;
		((Control)TxtBoyMonth).Name = "TxtBoyMonth";
		TextBox txtBoyMonth2 = TxtBoyMonth;
		size = new Size(25, 22);
		((Control)txtBoyMonth2).Size = size;
		((Control)TxtBoyMonth).TabIndex = 4;
		TxtBoyMonth.Text = "01";
		TxtBoyMonth.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyDay).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyDay).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyDay).ForeColor = Color.Red;
		TextBox txtBoyDay = TxtBoyDay;
		location = new Point(214, 18);
		((Control)txtBoyDay).Location = location;
		((Control)TxtBoyDay).Name = "TxtBoyDay";
		TextBox txtBoyDay2 = TxtBoyDay;
		size = new Size(25, 22);
		((Control)txtBoyDay2).Size = size;
		((Control)TxtBoyDay).TabIndex = 3;
		TxtBoyDay.Text = "05";
		TxtBoyDay.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyPlace).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyPlace).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyPlace).ForeColor = Color.Red;
		TextBox txtBoyPlace = TxtBoyPlace;
		location = new Point(3, 42);
		((Control)txtBoyPlace).Location = location;
		((Control)TxtBoyPlace).Name = "TxtBoyPlace";
		TextBox txtBoyPlace2 = TxtBoyPlace;
		size = new Size(132, 22);
		((Control)txtBoyPlace2).Size = size;
		((Control)TxtBoyPlace).TabIndex = 10;
		TxtBoyPlace.Text = "Bodinayakkanur, TamilNadu, India";
		TxtBoyPlace.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyTcMM).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyTcMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyTcMM).ForeColor = Color.Red;
		TextBox txtBoyTcMM = TxtBoyTcMM;
		location = new Point(480, 42);
		((Control)txtBoyTcMM).Location = location;
		((Control)TxtBoyTcMM).Name = "TxtBoyTcMM";
		TextBox txtBoyTcMM2 = TxtBoyTcMM;
		size = new Size(25, 22);
		((Control)txtBoyTcMM2).Size = size;
		((Control)TxtBoyTcMM).TabIndex = 24;
		TxtBoyTcMM.Text = "00";
		TxtBoyTcMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyTcHH).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyTcHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyTcHH).ForeColor = Color.Red;
		TextBox txtBoyTcHH = TxtBoyTcHH;
		location = new Point(455, 42);
		((Control)txtBoyTcHH).Location = location;
		((Control)TxtBoyTcHH).Name = "TxtBoyTcHH";
		TextBox txtBoyTcHH2 = TxtBoyTcHH;
		size = new Size(25, 22);
		((Control)txtBoyTcHH2).Size = size;
		((Control)TxtBoyTcHH).TabIndex = 23;
		TxtBoyTcHH.Text = "00";
		TxtBoyTcHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyTcPM).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyTcPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyTcPM).ForeColor = Color.Red;
		TextBox txtBoyTcPM = TxtBoyTcPM;
		location = new Point(430, 42);
		((Control)txtBoyTcPM).Location = location;
		((Control)TxtBoyTcPM).Name = "TxtBoyTcPM";
		TextBox txtBoyTcPM2 = TxtBoyTcPM;
		size = new Size(25, 22);
		((Control)txtBoyTcPM2).Size = size;
		((Control)TxtBoyTcPM).TabIndex = 22;
		TxtBoyTcPM.Text = "+";
		TxtBoyTcPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyTzMM).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyTzMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyTzMM).ForeColor = Color.Red;
		TextBox txtBoyTzMM = TxtBoyTzMM;
		location = new Point(394, 42);
		((Control)txtBoyTzMM).Location = location;
		((Control)TxtBoyTzMM).Name = "TxtBoyTzMM";
		TextBox txtBoyTzMM2 = TxtBoyTzMM;
		size = new Size(25, 22);
		((Control)txtBoyTzMM2).Size = size;
		((Control)TxtBoyTzMM).TabIndex = 21;
		TxtBoyTzMM.Text = "30";
		TxtBoyTzMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyTzHH).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyTzHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyTzHH).ForeColor = Color.Red;
		TextBox txtBoyTzHH = TxtBoyTzHH;
		location = new Point(369, 42);
		((Control)txtBoyTzHH).Location = location;
		((Control)TxtBoyTzHH).Name = "TxtBoyTzHH";
		TextBox txtBoyTzHH2 = TxtBoyTzHH;
		size = new Size(25, 22);
		((Control)txtBoyTzHH2).Size = size;
		((Control)TxtBoyTzHH).TabIndex = 20;
		TxtBoyTzHH.Text = "05";
		TxtBoyTzHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyTzPM).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyTzPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyTzPM).ForeColor = Color.Red;
		TextBox txtBoyTzPM = TxtBoyTzPM;
		location = new Point(344, 42);
		((Control)txtBoyTzPM).Location = location;
		((Control)TxtBoyTzPM).Name = "TxtBoyTzPM";
		TextBox txtBoyTzPM2 = TxtBoyTzPM;
		size = new Size(25, 22);
		((Control)txtBoyTzPM2).Size = size;
		((Control)TxtBoyTzPM).TabIndex = 19;
		TxtBoyTzPM.Text = "+";
		TxtBoyTzPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLonEW).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLonEW).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLonEW).ForeColor = Color.Red;
		TextBox txtBoyLonEW = TxtBoyLonEW;
		location = new Point(314, 42);
		((Control)txtBoyLonEW).Location = location;
		((Control)TxtBoyLonEW).Name = "TxtBoyLonEW";
		TextBox txtBoyLonEW2 = TxtBoyLonEW;
		size = new Size(25, 22);
		((Control)txtBoyLonEW2).Size = size;
		((Control)TxtBoyLonEW).TabIndex = 18;
		TxtBoyLonEW.Text = "E";
		TxtBoyLonEW.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLonSec).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLonSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLonSec).ForeColor = Color.Red;
		TextBox txtBoyLonSec = TxtBoyLonSec;
		location = new Point(289, 42);
		((Control)txtBoyLonSec).Location = location;
		((Control)TxtBoyLonSec).Name = "TxtBoyLonSec";
		TextBox txtBoyLonSec2 = TxtBoyLonSec;
		size = new Size(25, 22);
		((Control)txtBoyLonSec2).Size = size;
		((Control)TxtBoyLonSec).TabIndex = 17;
		TxtBoyLonSec.Text = "00";
		TxtBoyLonSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLonMin).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLonMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLonMin).ForeColor = Color.Red;
		TextBox txtBoyLonMin = TxtBoyLonMin;
		location = new Point(265, 42);
		((Control)txtBoyLonMin).Location = location;
		((Control)TxtBoyLonMin).Name = "TxtBoyLonMin";
		TextBox txtBoyLonMin2 = TxtBoyLonMin;
		size = new Size(25, 22);
		((Control)txtBoyLonMin2).Size = size;
		((Control)TxtBoyLonMin).TabIndex = 16;
		TxtBoyLonMin.Text = "21";
		TxtBoyLonMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLonDeg).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLonDeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLonDeg).ForeColor = Color.Red;
		TextBox txtBoyLonDeg = TxtBoyLonDeg;
		location = new Point(240, 42);
		((Control)txtBoyLonDeg).Location = location;
		((Control)TxtBoyLonDeg).Name = "TxtBoyLonDeg";
		TextBox txtBoyLonDeg2 = TxtBoyLonDeg;
		size = new Size(25, 22);
		((Control)txtBoyLonDeg2).Size = size;
		((Control)TxtBoyLonDeg).TabIndex = 15;
		TxtBoyLonDeg.Text = "77";
		TxtBoyLonDeg.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLatNS).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLatNS).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLatNS).ForeColor = Color.Red;
		TextBox txtBoyLatNS = TxtBoyLatNS;
		location = new Point(210, 42);
		((Control)txtBoyLatNS).Location = location;
		((Control)TxtBoyLatNS).Name = "TxtBoyLatNS";
		TextBox txtBoyLatNS2 = TxtBoyLatNS;
		size = new Size(25, 22);
		((Control)txtBoyLatNS2).Size = size;
		((Control)TxtBoyLatNS).TabIndex = 14;
		TxtBoyLatNS.Text = "N";
		TxtBoyLatNS.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLatSec).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLatSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLatSec).ForeColor = Color.Red;
		TextBox txtBoyLatSec = TxtBoyLatSec;
		location = new Point(186, 42);
		((Control)txtBoyLatSec).Location = location;
		((Control)TxtBoyLatSec).Name = "TxtBoyLatSec";
		TextBox txtBoyLatSec2 = TxtBoyLatSec;
		size = new Size(24, 22);
		((Control)txtBoyLatSec2).Size = size;
		((Control)TxtBoyLatSec).TabIndex = 13;
		TxtBoyLatSec.Text = "00";
		TxtBoyLatSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLatMin).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLatMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLatMin).ForeColor = Color.Red;
		TextBox txtBoyLatMin = TxtBoyLatMin;
		location = new Point(161, 42);
		((Control)txtBoyLatMin).Location = location;
		((Control)TxtBoyLatMin).Name = "TxtBoyLatMin";
		TextBox txtBoyLatMin2 = TxtBoyLatMin;
		size = new Size(25, 22);
		((Control)txtBoyLatMin2).Size = size;
		((Control)TxtBoyLatMin).TabIndex = 12;
		TxtBoyLatMin.Text = "01";
		TxtBoyLatMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBoyLatDeg).BorderStyle = (BorderStyle)1;
		((Control)TxtBoyLatDeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBoyLatDeg).ForeColor = Color.Red;
		TextBox txtBoyLatDeg = TxtBoyLatDeg;
		location = new Point(137, 42);
		((Control)txtBoyLatDeg).Location = location;
		((Control)TxtBoyLatDeg).Name = "TxtBoyLatDeg";
		TextBox txtBoyLatDeg2 = TxtBoyLatDeg;
		size = new Size(25, 22);
		((Control)txtBoyLatDeg2).Size = size;
		((Control)TxtBoyLatDeg).TabIndex = 11;
		TxtBoyLatDeg.Text = "10";
		TxtBoyLatDeg.TextAlign = (HorizontalAlignment)2;
		CmbRot.BackColor = Color.Red;
		((Control)CmbRot).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		CmbRot.ForeColor = SystemColors.ButtonHighlight;
		((ListControl)CmbRot).FormattingEnabled = true;
		CmbRot.Items.AddRange(new object[12]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12"
		});
		ComboBox cmbRot = CmbRot;
		location = new Point(462, 18);
		((Control)cmbRot).Location = location;
		((Control)CmbRot).Name = "CmbRot";
		ComboBox cmbRot2 = CmbRot;
		size = new Size(40, 22);
		((Control)cmbRot2).Size = size;
		((Control)CmbRot).TabIndex = 9;
		CmbRot.Text = "1";
		cmbMF.BackColor = Color.White;
		cmbMF.FlatStyle = (FlatStyle)3;
		((Control)cmbMF).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbMF.ForeColor = Color.Red;
		((ListControl)cmbMF).FormattingEnabled = true;
		cmbMF.Items.AddRange(new object[3] { "M", "F", "T" });
		ComboBox obj = cmbMF;
		location = new Point(173, 18);
		((Control)obj).Location = location;
		((Control)cmbMF).Name = "cmbMF";
		ComboBox obj2 = cmbMF;
		size = new Size(37, 22);
		((Control)obj2).Size = size;
		((Control)cmbMF).TabIndex = 1;
		cmbMF.Text = "M";
		((TextBoxBase)txtBoyName).BackColor = Color.White;
		((TextBoxBase)txtBoyName).BorderStyle = (BorderStyle)1;
		((Control)txtBoyName).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)txtBoyName).ForeColor = Color.Red;
		TextBox obj3 = txtBoyName;
		location = new Point(3, 18);
		((Control)obj3).Location = location;
		((Control)txtBoyName).Name = "txtBoyName";
		TextBox obj4 = txtBoyName;
		size = new Size(166, 22);
		((Control)obj4).Size = size;
		((Control)txtBoyName).TabIndex = 0;
		txtBoyName.Text = "Baskaran S/o S.Krishnan";
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlSec);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlMin);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlHour);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox4);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlYear);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlMonth);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlDay);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlPlace);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlTcMM);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlTcHH);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlTcPM);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlTzMM);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlTzHH);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlTzPM);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLonEW);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLonS);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLonM);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLonD);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLatNS);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLatS);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLatM);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlLatD);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox1);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox2);
		((Control)GroupBox1).Controls.Add((Control)(object)TxtGirlName);
		((Control)GroupBox1).ForeColor = SystemColors.ActiveCaptionText;
		GroupBox groupBox3 = GroupBox1;
		location = new Point(518, 59);
		((Control)groupBox3).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox4 = GroupBox1;
		size = new Size(513, 63);
		((Control)groupBox4).Size = size;
		((Control)GroupBox1).TabIndex = 172;
		GroupBox1.TabStop = false;
		((TextBoxBase)TxtGirlSec).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlSec).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlSec = TxtGirlSec;
		location = new Point(432, 19);
		((Control)txtGirlSec).Location = location;
		((Control)TxtGirlSec).Name = "TxtGirlSec";
		TextBox txtGirlSec2 = TxtGirlSec;
		size = new Size(25, 22);
		((Control)txtGirlSec2).Size = size;
		((Control)TxtGirlSec).TabIndex = 8;
		TxtGirlSec.Text = "25";
		TxtGirlSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlMin).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlMin).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlMin = TxtGirlMin;
		location = new Point(408, 19);
		((Control)txtGirlMin).Location = location;
		((Control)TxtGirlMin).Name = "TxtGirlMin";
		TextBox txtGirlMin2 = TxtGirlMin;
		size = new Size(25, 22);
		((Control)txtGirlMin2).Size = size;
		((Control)TxtGirlMin).TabIndex = 7;
		TxtGirlMin.Text = "59";
		TxtGirlMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlHour).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlHour).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlHour).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlHour = TxtGirlHour;
		location = new Point(384, 19);
		((Control)txtGirlHour).Location = location;
		((Control)TxtGirlHour).Name = "TxtGirlHour";
		TextBox txtGirlHour2 = TxtGirlHour;
		size = new Size(25, 22);
		((Control)txtGirlHour2).Size = size;
		((Control)TxtGirlHour).TabIndex = 6;
		TxtGirlHour.Text = "03";
		TxtGirlHour.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TextBox4).BorderStyle = (BorderStyle)1;
		((Control)TextBox4).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TextBox4).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox textBox = TextBox4;
		location = new Point(321, 19);
		((Control)textBox).Location = location;
		((Control)TextBox4).Name = "TextBox4";
		TextBox textBox2 = TextBox4;
		size = new Size(55, 22);
		((Control)textBox2).Size = size;
		((Control)TextBox4).TabIndex = 171;
		TextBox4.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlYear).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlYear).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlYear).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlYear = TxtGirlYear;
		location = new Point(267, 19);
		((Control)txtGirlYear).Location = location;
		((Control)TxtGirlYear).Name = "TxtGirlYear";
		TextBox txtGirlYear2 = TxtGirlYear;
		size = new Size(49, 22);
		((Control)txtGirlYear2).Size = size;
		((Control)TxtGirlYear).TabIndex = 5;
		TxtGirlYear.Text = "1980";
		TxtGirlYear.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlMonth).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlMonth).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlMonth).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlMonth = TxtGirlMonth;
		location = new Point(242, 19);
		((Control)txtGirlMonth).Location = location;
		((Control)TxtGirlMonth).Name = "TxtGirlMonth";
		TextBox txtGirlMonth2 = TxtGirlMonth;
		size = new Size(25, 22);
		((Control)txtGirlMonth2).Size = size;
		((Control)TxtGirlMonth).TabIndex = 4;
		TxtGirlMonth.Text = "05";
		TxtGirlMonth.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlDay).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlDay).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlDay).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlDay = TxtGirlDay;
		location = new Point(217, 19);
		((Control)txtGirlDay).Location = location;
		((Control)TxtGirlDay).Name = "TxtGirlDay";
		TextBox txtGirlDay2 = TxtGirlDay;
		size = new Size(25, 22);
		((Control)txtGirlDay2).Size = size;
		((Control)TxtGirlDay).TabIndex = 3;
		TxtGirlDay.Text = "21";
		TxtGirlDay.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlPlace).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlPlace).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlPlace).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlPlace = TxtGirlPlace;
		location = new Point(4, 42);
		((Control)txtGirlPlace).Location = location;
		((Control)TxtGirlPlace).Name = "TxtGirlPlace";
		TextBox txtGirlPlace2 = TxtGirlPlace;
		size = new Size(132, 22);
		((Control)txtGirlPlace2).Size = size;
		((Control)TxtGirlPlace).TabIndex = 10;
		TxtGirlPlace.Text = "Bodinayakkanur, TamilNadu, India";
		TxtGirlPlace.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlTcMM).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlTcMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlTcMM).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlTcMM = TxtGirlTcMM;
		location = new Point(481, 42);
		((Control)txtGirlTcMM).Location = location;
		((Control)TxtGirlTcMM).Name = "TxtGirlTcMM";
		TextBox txtGirlTcMM2 = TxtGirlTcMM;
		size = new Size(25, 22);
		((Control)txtGirlTcMM2).Size = size;
		((Control)TxtGirlTcMM).TabIndex = 24;
		TxtGirlTcMM.Text = "00";
		TxtGirlTcMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlTcHH).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlTcHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlTcHH).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlTcHH = TxtGirlTcHH;
		location = new Point(456, 42);
		((Control)txtGirlTcHH).Location = location;
		((Control)TxtGirlTcHH).Name = "TxtGirlTcHH";
		TextBox txtGirlTcHH2 = TxtGirlTcHH;
		size = new Size(25, 22);
		((Control)txtGirlTcHH2).Size = size;
		((Control)TxtGirlTcHH).TabIndex = 23;
		TxtGirlTcHH.Text = "00";
		TxtGirlTcHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlTcPM).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlTcPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlTcPM).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlTcPM = TxtGirlTcPM;
		location = new Point(431, 42);
		((Control)txtGirlTcPM).Location = location;
		((Control)TxtGirlTcPM).Name = "TxtGirlTcPM";
		TextBox txtGirlTcPM2 = TxtGirlTcPM;
		size = new Size(25, 22);
		((Control)txtGirlTcPM2).Size = size;
		((Control)TxtGirlTcPM).TabIndex = 22;
		TxtGirlTcPM.Text = "+";
		TxtGirlTcPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlTzMM).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlTzMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlTzMM).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlTzMM = TxtGirlTzMM;
		location = new Point(395, 42);
		((Control)txtGirlTzMM).Location = location;
		((Control)TxtGirlTzMM).Name = "TxtGirlTzMM";
		TextBox txtGirlTzMM2 = TxtGirlTzMM;
		size = new Size(25, 22);
		((Control)txtGirlTzMM2).Size = size;
		((Control)TxtGirlTzMM).TabIndex = 21;
		TxtGirlTzMM.Text = "30";
		TxtGirlTzMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlTzHH).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlTzHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlTzHH).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlTzHH = TxtGirlTzHH;
		location = new Point(370, 42);
		((Control)txtGirlTzHH).Location = location;
		((Control)TxtGirlTzHH).Name = "TxtGirlTzHH";
		TextBox txtGirlTzHH2 = TxtGirlTzHH;
		size = new Size(25, 22);
		((Control)txtGirlTzHH2).Size = size;
		((Control)TxtGirlTzHH).TabIndex = 20;
		TxtGirlTzHH.Text = "05";
		TxtGirlTzHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlTzPM).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlTzPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlTzPM).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlTzPM = TxtGirlTzPM;
		location = new Point(345, 42);
		((Control)txtGirlTzPM).Location = location;
		((Control)TxtGirlTzPM).Name = "TxtGirlTzPM";
		TextBox txtGirlTzPM2 = TxtGirlTzPM;
		size = new Size(25, 22);
		((Control)txtGirlTzPM2).Size = size;
		((Control)TxtGirlTzPM).TabIndex = 19;
		TxtGirlTzPM.Text = "+";
		TxtGirlTzPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLonEW).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLonEW).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLonEW).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLonEW = TxtGirlLonEW;
		location = new Point(315, 42);
		((Control)txtGirlLonEW).Location = location;
		((Control)TxtGirlLonEW).Name = "TxtGirlLonEW";
		TextBox txtGirlLonEW2 = TxtGirlLonEW;
		size = new Size(25, 22);
		((Control)txtGirlLonEW2).Size = size;
		((Control)TxtGirlLonEW).TabIndex = 18;
		TxtGirlLonEW.Text = "E";
		TxtGirlLonEW.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLonS).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLonS).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLonS).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLonS = TxtGirlLonS;
		location = new Point(290, 42);
		((Control)txtGirlLonS).Location = location;
		((Control)TxtGirlLonS).Name = "TxtGirlLonS";
		TextBox txtGirlLonS2 = TxtGirlLonS;
		size = new Size(25, 22);
		((Control)txtGirlLonS2).Size = size;
		((Control)TxtGirlLonS).TabIndex = 17;
		TxtGirlLonS.Text = "00";
		TxtGirlLonS.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLonM).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLonM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLonM).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLonM = TxtGirlLonM;
		location = new Point(266, 42);
		((Control)txtGirlLonM).Location = location;
		((Control)TxtGirlLonM).Name = "TxtGirlLonM";
		TextBox txtGirlLonM2 = TxtGirlLonM;
		size = new Size(25, 22);
		((Control)txtGirlLonM2).Size = size;
		((Control)TxtGirlLonM).TabIndex = 16;
		TxtGirlLonM.Text = "21";
		TxtGirlLonM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLonD).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLonD).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLonD).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLonD = TxtGirlLonD;
		location = new Point(241, 42);
		((Control)txtGirlLonD).Location = location;
		((Control)TxtGirlLonD).Name = "TxtGirlLonD";
		TextBox txtGirlLonD2 = TxtGirlLonD;
		size = new Size(25, 22);
		((Control)txtGirlLonD2).Size = size;
		((Control)TxtGirlLonD).TabIndex = 15;
		TxtGirlLonD.Text = "77";
		TxtGirlLonD.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLatNS).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLatNS).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLatNS).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLatNS = TxtGirlLatNS;
		location = new Point(211, 42);
		((Control)txtGirlLatNS).Location = location;
		((Control)TxtGirlLatNS).Name = "TxtGirlLatNS";
		TextBox txtGirlLatNS2 = TxtGirlLatNS;
		size = new Size(25, 22);
		((Control)txtGirlLatNS2).Size = size;
		((Control)TxtGirlLatNS).TabIndex = 14;
		TxtGirlLatNS.Text = "N";
		TxtGirlLatNS.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLatS).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLatS).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLatS).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLatS = TxtGirlLatS;
		location = new Point(187, 42);
		((Control)txtGirlLatS).Location = location;
		((Control)TxtGirlLatS).Name = "TxtGirlLatS";
		TextBox txtGirlLatS2 = TxtGirlLatS;
		size = new Size(24, 22);
		((Control)txtGirlLatS2).Size = size;
		((Control)TxtGirlLatS).TabIndex = 13;
		TxtGirlLatS.Text = "00";
		TxtGirlLatS.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLatM).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLatM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLatM).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLatM = TxtGirlLatM;
		location = new Point(162, 42);
		((Control)txtGirlLatM).Location = location;
		((Control)TxtGirlLatM).Name = "TxtGirlLatM";
		TextBox txtGirlLatM2 = TxtGirlLatM;
		size = new Size(25, 22);
		((Control)txtGirlLatM2).Size = size;
		((Control)TxtGirlLatM).TabIndex = 12;
		TxtGirlLatM.Text = "01";
		TxtGirlLatM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtGirlLatD).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlLatD).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlLatD).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlLatD = TxtGirlLatD;
		location = new Point(138, 42);
		((Control)txtGirlLatD).Location = location;
		((Control)TxtGirlLatD).Name = "TxtGirlLatD";
		TextBox txtGirlLatD2 = TxtGirlLatD;
		size = new Size(25, 22);
		((Control)txtGirlLatD2).Size = size;
		((Control)TxtGirlLatD).TabIndex = 11;
		TxtGirlLatD.Text = "10";
		TxtGirlLatD.TextAlign = (HorizontalAlignment)2;
		ComboBox1.BackColor = Color.Red;
		((Control)ComboBox1).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox1.ForeColor = SystemColors.ButtonHighlight;
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox1.Items.AddRange(new object[12]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12"
		});
		ComboBox comboBox = ComboBox1;
		location = new Point(465, 19);
		((Control)comboBox).Location = location;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox2 = ComboBox1;
		size = new Size(40, 22);
		((Control)comboBox2).Size = size;
		((Control)ComboBox1).TabIndex = 9;
		ComboBox1.Text = "1";
		ComboBox2.BackColor = Color.White;
		ComboBox2.FlatStyle = (FlatStyle)3;
		((Control)ComboBox2).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox2.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox2).FormattingEnabled = true;
		ComboBox2.Items.AddRange(new object[3] { "M", "F", "T" });
		ComboBox comboBox3 = ComboBox2;
		location = new Point(176, 19);
		((Control)comboBox3).Location = location;
		((Control)ComboBox2).Name = "ComboBox2";
		ComboBox comboBox4 = ComboBox2;
		size = new Size(37, 22);
		((Control)comboBox4).Size = size;
		((Control)ComboBox2).TabIndex = 1;
		ComboBox2.Text = "M";
		((TextBoxBase)TxtGirlName).BackColor = Color.White;
		((TextBoxBase)TxtGirlName).BorderStyle = (BorderStyle)1;
		((Control)TxtGirlName).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtGirlName).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtGirlName = TxtGirlName;
		location = new Point(4, 19);
		((Control)txtGirlName).Location = location;
		((Control)TxtGirlName).Name = "TxtGirlName";
		TextBox txtGirlName2 = TxtGirlName;
		size = new Size(168, 22);
		((Control)txtGirlName2).Size = size;
		((Control)TxtGirlName).TabIndex = 0;
		TxtGirlName.Text = "Baskaran S/o S.Krishnan";
		Button button = Button2;
		location = new Point(113, 4);
		((Control)button).Location = location;
		((Control)Button2).Name = "Button2";
		Button button2 = Button2;
		size = new Size(89, 28);
		((Control)button2).Size = size;
		((Control)Button2).TabIndex = 176;
		((ButtonBase)Button2).Text = "Run Chart";
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		Button button3 = Button6;
		location = new Point(16, 4);
		((Control)button3).Location = location;
		((Control)Button6).Name = "Button6";
		Button button4 = Button6;
		size = new Size(89, 31);
		((Control)button4).Size = size;
		((Control)Button6).TabIndex = 178;
		((ButtonBase)Button6).Text = "Choose Place";
		((ButtonBase)Button6).UseVisualStyleBackColor = true;
		((Control)lblBoy).Font = new Font("Microsoft Sans Serif", 14f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label obj5 = lblBoy;
		location = new Point(12, 39);
		((Control)obj5).Location = location;
		((Control)lblBoy).Name = "lblBoy";
		Label obj6 = lblBoy;
		size = new Size(504, 24);
		((Control)obj6).Size = size;
		((Control)lblBoy).TabIndex = 182;
		lblBoy.Text = "Boy Chart";
		lblBoy.TextAlign = (ContentAlignment)32;
		Button button5 = Button3;
		location = new Point(210, 4);
		((Control)button5).Location = location;
		((Control)Button3).Name = "Button3";
		Button button6 = Button3;
		size = new Size(113, 28);
		((Control)button6).Size = size;
		((Control)Button3).TabIndex = 0;
		((ButtonBase)Button3).Text = "Lagna Matching";
		((ButtonBase)Button3).UseVisualStyleBackColor = true;
		((Control)Panel1).BackColor = Color.FromArgb(192, 255, 255);
		((Control)Panel1).Controls.Add((Control)(object)Button1);
		((Control)Panel1).Controls.Add((Control)(object)CmbLang);
		((Control)Panel1).Controls.Add((Control)(object)Button3);
		((Control)Panel1).Controls.Add((Control)(object)Button2);
		((Control)Panel1).Controls.Add((Control)(object)Button6);
		((Control)Panel1).Dock = (DockStyle)1;
		Panel panel = Panel1;
		location = new Point(0, 0);
		((Control)panel).Location = location;
		((Control)Panel1).Name = "Panel1";
		Panel panel2 = Panel1;
		size = new Size(1312, 37);
		((Control)panel2).Size = size;
		((Control)Panel1).TabIndex = 184;
		Button button7 = Button1;
		location = new Point(331, 4);
		((Control)button7).Location = location;
		((Control)Button1).Name = "Button1";
		Button button8 = Button1;
		size = new Size(97, 30);
		((Control)button8).Size = size;
		((Control)Button1).TabIndex = 180;
		((ButtonBase)Button1).Text = "Print Preview";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((Control)CmbLang).Font = new Font("Franklin Gothic Medium", 9f);
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "English", "Tamil" });
		ComboBox cmbLang = CmbLang;
		location = new Point(464, 7);
		((Control)cmbLang).Location = location;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang2 = CmbLang;
		size = new Size(75, 24);
		((Control)cmbLang2).Size = size;
		((Control)CmbLang).TabIndex = 179;
		((Control)CmbLang).TabStop = false;
		CmbLang.Text = "Tamil";
		DataGridView7.AllowUserToAddRows = false;
		DataGridView7.AllowUserToDeleteRows = false;
		DataGridView7.AllowUserToResizeColumns = false;
		DataGridView7.AllowUserToResizeRows = false;
		DataGridView7.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView7.BorderStyle = (BorderStyle)0;
		DataGridView7.ColumnHeadersHeight = 20;
		DataGridView7.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column18,
			(DataGridViewColumn)DataGridViewTextBoxColumn29
		});
		val9.Alignment = (DataGridViewContentAlignment)16;
		val9.BackColor = SystemColors.Window;
		val9.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val9.ForeColor = SystemColors.ControlText;
		val9.SelectionBackColor = SystemColors.ButtonFace;
		val9.SelectionForeColor = SystemColors.Desktop;
		val9.WrapMode = (DataGridViewTriState)2;
		DataGridView7.DefaultCellStyle = val9;
		DataGridView7.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView7;
		location = new Point(376, 567);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView7).Name = "DataGridView7";
		DataGridView7.ReadOnly = true;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.RowHeadersWidth = 38;
		val10.ForeColor = Color.Black;
		val10.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val10.SelectionForeColor = Color.White;
		DataGridView7.RowsDefaultCellStyle = val10;
		DataGridView7.RowTemplate.Height = 16;
		DataGridView7.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView7.ScrollBars = (ScrollBars)0;
		DataGridView7.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView7.ShowCellToolTips = false;
		DataGridView dataGridView4 = DataGridView7;
		size = new Size(106, 163);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView7).TabIndex = 188;
		((Control)DataGridView7).TabStop = false;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val11.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column18).DefaultCellStyle = val11;
		((DataGridViewColumn)Column18).HeaderText = "Soo";
		((DataGridViewColumn)Column18).Name = "Column18";
		((DataGridViewColumn)Column18).ReadOnly = true;
		Column18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column18).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Name = "DataGridViewTextBoxColumn29";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).ReadOnly = true;
		DataGridViewTextBoxColumn29.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView6.AllowUserToAddRows = false;
		DataGridView6.AllowUserToDeleteRows = false;
		DataGridView6.AllowUserToResizeColumns = false;
		DataGridView6.AllowUserToResizeRows = false;
		DataGridView6.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView6.BorderStyle = (BorderStyle)0;
		DataGridView6.ColumnHeadersHeight = 20;
		DataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)DataGridViewTextBoxColumn25
		});
		val12.Alignment = (DataGridViewContentAlignment)16;
		val12.BackColor = SystemColors.Window;
		val12.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val12.ForeColor = SystemColors.ControlText;
		val12.SelectionBackColor = SystemColors.ButtonFace;
		val12.SelectionForeColor = SystemColors.Desktop;
		val12.WrapMode = (DataGridViewTriState)2;
		DataGridView6.DefaultCellStyle = val12;
		DataGridView6.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView6;
		location = new Point(268, 567);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView6).Name = "DataGridView6";
		DataGridView6.ReadOnly = true;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.RowHeadersWidth = 38;
		val13.ForeColor = Color.Black;
		val13.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val13.SelectionForeColor = Color.White;
		DataGridView6.RowsDefaultCellStyle = val13;
		DataGridView6.RowTemplate.Height = 16;
		DataGridView6.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView6.ScrollBars = (ScrollBars)0;
		DataGridView6.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView6.ShowCellToolTips = false;
		DataGridView dataGridView6 = DataGridView6;
		size = new Size(105, 163);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView6).TabIndex = 187;
		((Control)DataGridView6).TabStop = false;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val14.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column17).DefaultCellStyle = val14;
		((DataGridViewColumn)Column17).HeaderText = "Ant";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).ReadOnly = true;
		Column17.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column17).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Name = "DataGridViewTextBoxColumn25";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).ReadOnly = true;
		DataGridViewTextBoxColumn25.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.AllowUserToDeleteRows = false;
		DataGridView5.AllowUserToResizeColumns = false;
		DataGridView5.AllowUserToResizeRows = false;
		DataGridView5.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView5.BorderStyle = (BorderStyle)0;
		DataGridView5.ColumnHeadersHeight = 20;
		DataGridView5.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Bhu,
			(DataGridViewColumn)DataGridViewTextBoxColumn22
		});
		val15.Alignment = (DataGridViewContentAlignment)16;
		val15.BackColor = SystemColors.Window;
		val15.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val15.ForeColor = SystemColors.ControlText;
		val15.SelectionBackColor = SystemColors.ButtonFace;
		val15.SelectionForeColor = SystemColors.Desktop;
		val15.WrapMode = (DataGridViewTriState)2;
		DataGridView5.DefaultCellStyle = val15;
		DataGridView5.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView7 = DataGridView5;
		location = new Point(161, 567);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView5).Name = "DataGridView5";
		DataGridView5.ReadOnly = true;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.RowHeadersWidth = 38;
		val16.ForeColor = Color.Black;
		val16.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val16.SelectionForeColor = Color.White;
		DataGridView5.RowsDefaultCellStyle = val16;
		DataGridView5.RowTemplate.Height = 16;
		DataGridView5.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView5.ScrollBars = (ScrollBars)0;
		DataGridView5.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView5.ShowCellToolTips = false;
		DataGridView dataGridView8 = DataGridView5;
		size = new Size(104, 163);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView5).TabIndex = 186;
		((Control)DataGridView5).TabStop = false;
		((DataGridViewColumn)Bhu).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val17.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Bhu).DefaultCellStyle = val17;
		((DataGridViewColumn)Bhu).HeaderText = "Bhu";
		((DataGridViewColumn)Bhu).Name = "Bhu";
		((DataGridViewColumn)Bhu).ReadOnly = true;
		Bhu.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Bhu).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).HeaderText = "Start-Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn22).Name = "DataGridViewTextBoxColumn22";
		((DataGridViewColumn)DataGridViewTextBoxColumn22).ReadOnly = true;
		DataGridViewTextBoxColumn22.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.AllowUserToDeleteRows = false;
		DataGridView4.AllowUserToResizeColumns = false;
		DataGridView4.AllowUserToResizeRows = false;
		val18.BackColor = Color.FromArgb(192, 255, 192);
		val18.ForeColor = Color.Black;
		DataGridView4.AlternatingRowsDefaultCellStyle = val18;
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView4.BorderStyle = (BorderStyle)0;
		val19.Alignment = (DataGridViewContentAlignment)16;
		val19.BackColor = Color.FromArgb(192, 255, 192);
		val19.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val19.ForeColor = SystemColors.WindowText;
		val19.SelectionBackColor = SystemColors.Highlight;
		val19.SelectionForeColor = SystemColors.HighlightText;
		val19.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val19;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column16
		});
		val20.Alignment = (DataGridViewContentAlignment)16;
		val20.BackColor = SystemColors.Window;
		val20.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val20.ForeColor = SystemColors.ControlText;
		val20.SelectionBackColor = SystemColors.ButtonFace;
		val20.SelectionForeColor = SystemColors.Desktop;
		val20.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val20;
		DataGridView4.EditMode = (DataGridViewEditMode)4;
		DataGridView4.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView9 = DataGridView4;
		location = new Point(54, 567);
		((Control)dataGridView9).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		DataGridView4.ReadOnly = true;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidth = 38;
		val21.ForeColor = Color.Black;
		val21.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val21.SelectionForeColor = Color.White;
		DataGridView4.RowsDefaultCellStyle = val21;
		DataGridView4.RowTemplate.Height = 16;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)0;
		DataGridView4.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView4.ShowCellToolTips = false;
		DataGridView dataGridView10 = DataGridView4;
		size = new Size(105, 163);
		((Control)dataGridView10).Size = size;
		((Control)DataGridView4).TabIndex = 185;
		((Control)DataGridView4).TabStop = false;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val22.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column2).DefaultCellStyle = val22;
		((DataGridViewColumn)Column2).HeaderText = "Das";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).ReadOnly = true;
		Column2.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column2).Width = 33;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column16).HeaderText = "Start Date";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)Column16).ReadOnly = true;
		Column16.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView12.AllowUserToAddRows = false;
		DataGridView12.AllowUserToDeleteRows = false;
		DataGridView12.AllowUserToResizeColumns = false;
		DataGridView12.AllowUserToResizeRows = false;
		DataGridView12.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView12.BorderStyle = (BorderStyle)0;
		DataGridView12.ColumnHeadersHeight = 20;
		DataGridView12.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2
		});
		val23.Alignment = (DataGridViewContentAlignment)16;
		val23.BackColor = SystemColors.Window;
		val23.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val23.ForeColor = SystemColors.ControlText;
		val23.SelectionBackColor = SystemColors.ButtonFace;
		val23.SelectionForeColor = SystemColors.Desktop;
		val23.WrapMode = (DataGridViewTriState)2;
		DataGridView12.DefaultCellStyle = val23;
		DataGridView12.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView11 = DataGridView12;
		location = new Point(871, 567);
		((Control)dataGridView11).Location = location;
		((Control)DataGridView12).Name = "DataGridView12";
		DataGridView12.ReadOnly = true;
		DataGridView12.RowHeadersVisible = false;
		DataGridView12.RowHeadersWidth = 38;
		val24.ForeColor = Color.Black;
		val24.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val24.SelectionForeColor = Color.White;
		DataGridView12.RowsDefaultCellStyle = val24;
		DataGridView12.RowTemplate.Height = 16;
		DataGridView12.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView12.ScrollBars = (ScrollBars)0;
		DataGridView12.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView12.ShowCellToolTips = false;
		DataGridView dataGridView12 = DataGridView12;
		size = new Size(106, 163);
		((Control)dataGridView12).Size = size;
		((Control)DataGridView12).TabIndex = 192;
		((Control)DataGridView12).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val25.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn1).DefaultCellStyle = val25;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Soo";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).ReadOnly = true;
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).ReadOnly = true;
		DataGridViewTextBoxColumn2.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView11.AllowUserToAddRows = false;
		DataGridView11.AllowUserToDeleteRows = false;
		DataGridView11.AllowUserToResizeColumns = false;
		DataGridView11.AllowUserToResizeRows = false;
		DataGridView11.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView11.BorderStyle = (BorderStyle)0;
		DataGridView11.ColumnHeadersHeight = 20;
		DataGridView11.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4
		});
		val26.Alignment = (DataGridViewContentAlignment)16;
		val26.BackColor = SystemColors.Window;
		val26.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val26.ForeColor = SystemColors.ControlText;
		val26.SelectionBackColor = SystemColors.ButtonFace;
		val26.SelectionForeColor = SystemColors.Desktop;
		val26.WrapMode = (DataGridViewTriState)2;
		DataGridView11.DefaultCellStyle = val26;
		DataGridView11.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView13 = DataGridView11;
		location = new Point(767, 567);
		((Control)dataGridView13).Location = location;
		((Control)DataGridView11).Name = "DataGridView11";
		DataGridView11.ReadOnly = true;
		DataGridView11.RowHeadersVisible = false;
		DataGridView11.RowHeadersWidth = 38;
		val27.ForeColor = Color.Black;
		val27.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val27.SelectionForeColor = Color.White;
		DataGridView11.RowsDefaultCellStyle = val27;
		DataGridView11.RowTemplate.Height = 16;
		DataGridView11.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView11.ScrollBars = (ScrollBars)0;
		DataGridView11.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView11.ShowCellToolTips = false;
		DataGridView dataGridView14 = DataGridView11;
		size = new Size(105, 163);
		((Control)dataGridView14).Size = size;
		((Control)DataGridView11).TabIndex = 191;
		((Control)DataGridView11).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val28.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn3).DefaultCellStyle = val28;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "Ant";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).ReadOnly = true;
		DataGridViewTextBoxColumn3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).ReadOnly = true;
		DataGridViewTextBoxColumn4.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView10.AllowUserToAddRows = false;
		DataGridView10.AllowUserToDeleteRows = false;
		DataGridView10.AllowUserToResizeColumns = false;
		DataGridView10.AllowUserToResizeRows = false;
		DataGridView10.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView10.BorderStyle = (BorderStyle)0;
		DataGridView10.ColumnHeadersHeight = 20;
		DataGridView10.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6
		});
		val29.Alignment = (DataGridViewContentAlignment)16;
		val29.BackColor = SystemColors.Window;
		val29.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val29.ForeColor = SystemColors.ControlText;
		val29.SelectionBackColor = SystemColors.ButtonFace;
		val29.SelectionForeColor = SystemColors.Desktop;
		val29.WrapMode = (DataGridViewTriState)2;
		DataGridView10.DefaultCellStyle = val29;
		DataGridView10.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView15 = DataGridView10;
		location = new Point(663, 567);
		((Control)dataGridView15).Location = location;
		((Control)DataGridView10).Name = "DataGridView10";
		DataGridView10.ReadOnly = true;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.RowHeadersWidth = 38;
		val30.ForeColor = Color.Black;
		val30.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val30.SelectionForeColor = Color.White;
		DataGridView10.RowsDefaultCellStyle = val30;
		DataGridView10.RowTemplate.Height = 16;
		DataGridView10.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView10.ScrollBars = (ScrollBars)0;
		DataGridView10.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView10.ShowCellToolTips = false;
		DataGridView dataGridView16 = DataGridView10;
		size = new Size(104, 163);
		((Control)dataGridView16).Size = size;
		((Control)DataGridView10).TabIndex = 190;
		((Control)DataGridView10).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val31.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn5).DefaultCellStyle = val31;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).ReadOnly = true;
		DataGridViewTextBoxColumn5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Start-Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).ReadOnly = true;
		DataGridViewTextBoxColumn6.SortMode = (DataGridViewColumnSortMode)0;
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.AllowUserToDeleteRows = false;
		DataGridView9.AllowUserToResizeColumns = false;
		DataGridView9.AllowUserToResizeRows = false;
		val32.BackColor = Color.FromArgb(192, 255, 192);
		val32.ForeColor = Color.Black;
		DataGridView9.AlternatingRowsDefaultCellStyle = val32;
		DataGridView9.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView9.BorderStyle = (BorderStyle)0;
		val33.Alignment = (DataGridViewContentAlignment)16;
		val33.BackColor = Color.FromArgb(192, 255, 192);
		val33.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val33.ForeColor = SystemColors.WindowText;
		val33.SelectionBackColor = SystemColors.Highlight;
		val33.SelectionForeColor = SystemColors.HighlightText;
		val33.WrapMode = (DataGridViewTriState)1;
		DataGridView9.ColumnHeadersDefaultCellStyle = val33;
		DataGridView9.ColumnHeadersHeight = 20;
		DataGridView9.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8
		});
		val34.Alignment = (DataGridViewContentAlignment)16;
		val34.BackColor = SystemColors.Window;
		val34.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val34.ForeColor = SystemColors.ControlText;
		val34.SelectionBackColor = SystemColors.ButtonFace;
		val34.SelectionForeColor = SystemColors.Desktop;
		val34.WrapMode = (DataGridViewTriState)2;
		DataGridView9.DefaultCellStyle = val34;
		DataGridView9.EditMode = (DataGridViewEditMode)4;
		DataGridView9.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView17 = DataGridView9;
		location = new Point(559, 567);
		((Control)dataGridView17).Location = location;
		((Control)DataGridView9).Name = "DataGridView9";
		DataGridView9.ReadOnly = true;
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.RowHeadersWidth = 38;
		val35.ForeColor = Color.Black;
		val35.SelectionBackColor = Color.FromArgb(0, 192, 0);
		val35.SelectionForeColor = Color.White;
		DataGridView9.RowsDefaultCellStyle = val35;
		DataGridView9.RowTemplate.Height = 16;
		DataGridView9.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView9.ScrollBars = (ScrollBars)0;
		DataGridView9.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView9.ShowCellToolTips = false;
		DataGridView dataGridView18 = DataGridView9;
		size = new Size(105, 163);
		((Control)dataGridView18).Size = size;
		((Control)DataGridView9).TabIndex = 189;
		((Control)DataGridView9).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val36.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val36;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Das";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).ReadOnly = true;
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).ReadOnly = true;
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 14f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label1;
		location = new Point(520, 38);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(510, 24);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 193;
		Label1.Text = "Girl Chart";
		Label1.TextAlign = (ContentAlignment)32;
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
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AllowUserToDeleteRows = false;
		val37.ForeColor = Color.Black;
		val37.WrapMode = (DataGridViewTriState)1;
		DataGridView1.AlternatingRowsDefaultCellStyle = val37;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.AutoSizeRowsMode = (DataGridViewAutoSizeRowsMode)7;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView1.BorderStyle = (BorderStyle)0;
		val38.Alignment = (DataGridViewContentAlignment)16;
		val38.BackColor = Color.FromArgb(192, 255, 192);
		val38.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val38.ForeColor = SystemColors.WindowText;
		val38.SelectionBackColor = SystemColors.Highlight;
		val38.SelectionForeColor = SystemColors.HighlightText;
		val38.WrapMode = (DataGridViewTriState)1;
		DataGridView1.ColumnHeadersDefaultCellStyle = val38;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[3]
		{
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)DataGridViewTextBoxColumn21,
			(DataGridViewColumn)DataGridViewTextBoxColumn23
		});
		val39.Alignment = (DataGridViewContentAlignment)16;
		val39.BackColor = SystemColors.Window;
		val39.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val39.ForeColor = SystemColors.ControlText;
		val39.SelectionBackColor = SystemColors.ButtonFace;
		val39.SelectionForeColor = SystemColors.Desktop;
		val39.WrapMode = (DataGridViewTriState)1;
		DataGridView1.DefaultCellStyle = val39;
		DataGridView1.EditMode = (DataGridViewEditMode)4;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView19 = DataGridView1;
		location = new Point(1036, 89);
		((Control)dataGridView19).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.ReadOnly = true;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 38;
		val40.ForeColor = Color.Black;
		val40.SelectionBackColor = SystemColors.ButtonHighlight;
		val40.SelectionForeColor = Color.Black;
		val40.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowsDefaultCellStyle = val40;
		DataGridView1.RowTemplate.DefaultCellStyle.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)2;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView1.ShowCellToolTips = false;
		DataGridView dataGridView20 = DataGridView1;
		size = new Size(270, 577);
		((Control)dataGridView20).Size = size;
		((Control)DataGridView1).TabIndex = 194;
		((Control)DataGridView1).TabStop = false;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column4).HeaderText = "#";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).ReadOnly = true;
		((DataGridViewColumn)Column4).Width = 30;
		val41.WrapMode = (DataGridViewTriState)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn21).DefaultCellStyle = val41;
		((DataGridViewColumn)DataGridViewTextBoxColumn21).HeaderText = "Matching";
		((DataGridViewColumn)DataGridViewTextBoxColumn21).Name = "DataGridViewTextBoxColumn21";
		((DataGridViewColumn)DataGridViewTextBoxColumn21).ReadOnly = true;
		DataGridViewTextBoxColumn21.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).HeaderText = "Yes / No";
		((DataGridViewColumn)DataGridViewTextBoxColumn23).Name = "DataGridViewTextBoxColumn23";
		((DataGridViewColumn)DataGridViewTextBoxColumn23).ReadOnly = true;
		DataGridViewTextBoxColumn23.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn23).Width = 80;
		((Control)Label2).BackColor = Color.FromArgb(255, 192, 255);
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label3 = Label2;
		location = new Point(56, 545);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(426, 21);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 195;
		Label2.Text = "# Boy Dasa #";
		Label2.TextAlign = (ContentAlignment)32;
		((Control)Label3).BackColor = Color.FromArgb(192, 192, 255);
		((Control)Label3).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label5 = Label3;
		location = new Point(559, 548);
		((Control)label5).Location = location;
		((Control)Label3).Name = "Label3";
		Label label6 = Label3;
		size = new Size(416, 21);
		((Control)label6).Size = size;
		((Control)Label3).TabIndex = 196;
		Label3.Text = "$ Girl Dasa $";
		Label3.TextAlign = (ContentAlignment)32;
		((Control)Label4).BackColor = Color.FromArgb(255, 192, 192);
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label7 = Label4;
		location = new Point(1036, 65);
		((Control)label7).Location = location;
		((Control)Label4).Name = "Label4";
		Label label8 = Label4;
		size = new Size(270, 21);
		((Control)label8).Size = size;
		((Control)Label4).TabIndex = 197;
		Label4.Text = "< Matching >";
		Label4.TextAlign = (ContentAlignment)32;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1312, 742);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)DataGridView12);
		((Control)this).Controls.Add((Control)(object)DataGridView11);
		((Control)this).Controls.Add((Control)(object)DataGridView10);
		((Control)this).Controls.Add((Control)(object)DataGridView9);
		((Control)this).Controls.Add((Control)(object)DataGridView7);
		((Control)this).Controls.Add((Control)(object)DataGridView6);
		((Control)this).Controls.Add((Control)(object)DataGridView5);
		((Control)this).Controls.Add((Control)(object)DataGridView4);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Control)this).Controls.Add((Control)(object)lblBoy);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Controls.Add((Control)(object)GroupBox2);
		((Control)this).Controls.Add((Control)(object)DataGridView2);
		((Control)this).Controls.Add((Control)(object)RP);
		((Control)this).Name = "frmMarriageMatching";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Baskara Marriage Matching";
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)RP).EndInit();
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox2).PerformLayout();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)Panel1).ResumeLayout(false);
		((ISupportInitialize)DataGridView7).EndInit();
		((ISupportInitialize)DataGridView6).EndInit();
		((ISupportInitialize)DataGridView5).EndInit();
		((ISupportInitialize)DataGridView4).EndInit();
		((ISupportInitialize)DataGridView12).EndInit();
		((ISupportInitialize)DataGridView11).EndInit();
		((ISupportInitialize)DataGridView10).EndInit();
		((ISupportInitialize)DataGridView9).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Expected O, but got Unknown
		//IL_0802: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Expected O, but got Unknown
		//IL_0828: Unknown result type (might be due to invalid IL or missing references)
		//IL_0832: Expected O, but got Unknown
		//IL_084e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0858: Expected O, but got Unknown
		//IL_0874: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Expected O, but got Unknown
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a4: Expected O, but got Unknown
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Expected O, but got Unknown
		//IL_0917: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Expected O, but got Unknown
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0979: Expected O, but got Unknown
		//IL_09c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d1: Expected O, but got Unknown
		//IL_0a20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Expected O, but got Unknown
		//IL_0a46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a50: Expected O, but got Unknown
		//IL_0a6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a76: Expected O, but got Unknown
		//IL_0a92: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a9c: Expected O, but got Unknown
		//IL_0ab8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac2: Expected O, but got Unknown
		//IL_0add: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae7: Expected O, but got Unknown
		//IL_0b35: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3f: Expected O, but got Unknown
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b97: Expected O, but got Unknown
		//IL_0be5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bef: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Expected O, but got Unknown
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected O, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Expected O, but got Unknown
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Expected O, but got Unknown
		//IL_0316: Unknown result type (might be due to invalid IL or missing references)
		//IL_0320: Expected O, but got Unknown
		//IL_033b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Expected O, but got Unknown
		//IL_04d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Expected O, but got Unknown
		//IL_04f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fc: Expected O, but got Unknown
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Expected O, but got Unknown
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d1: Expected O, but got Unknown
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0729: Expected O, but got Unknown
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Expected O, but got Unknown
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView dataGridView = DataGridView4;
			dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView.Columns[0].HeaderText = "jrh";
			dataGridView.Columns[1].HeaderText = "M.Njjp";
			dataGridView = null;
			DataGridView dataGridView2 = DataGridView5;
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView2.Columns[0].HeaderText = "Gj;";
			dataGridView2.Columns[1].HeaderText = "M.Njjp";
			dataGridView2 = null;
			DataGridView dataGridView3 = DataGridView6;
			dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView3.Columns[0].HeaderText = "me;";
			dataGridView3.Columns[1].HeaderText = "M.Njjp";
			dataGridView3 = null;
			DataGridView dataGridView4 = DataGridView7;
			dataGridView4.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView4.Columns[0].HeaderText = "#r;";
			dataGridView4.Columns[1].HeaderText = "M.Njjp";
			dataGridView4 = null;
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView12.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView dataGridView5 = DataGridView2;
			dataGridView5.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView5.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView5.Columns[0].HeaderText = "gh";
			dataGridView5.Columns[1].HeaderText = "tPL";
			dataGridView5.Columns[2].HeaderText = "jrh";
			dataGridView5.Columns[3].HeaderText = "Gj;";
			dataGridView5.Columns[4].HeaderText = "me;";
			dataGridView5.Columns[5].HeaderText = "me;";
			dataGridView5.Columns[6].HeaderText = "gh.f.tp";
			dataGridView5.Columns[7].HeaderText = "fpuf";
			dataGridView5.Columns[8].HeaderText = ",U";
			dataGridView5.Columns[9].HeaderText = "tPL";
			dataGridView5.Columns[10].HeaderText = "el;";
			dataGridView5.Columns[11].HeaderText = "cg";
			dataGridView5.Columns[12].HeaderText = "cc";
			dataGridView5.Columns[13].HeaderText = "me;";
			dataGridView5 = null;
			DataGridView rP = RP;
			rP.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP.Columns[0].HeaderText = "gh";
			rP.Columns[1].HeaderText = "tPL";
			rP.Columns[2].HeaderText = "jrh";
			rP.Columns[3].HeaderText = "Gj;";
			rP.Columns[4].HeaderText = "me;";
			rP.Columns[5].HeaderText = "me;";
			rP.Columns[6].HeaderText = "gh.f.tp";
			rP.Columns[7].HeaderText = "fpuf";
			rP.Columns[8].HeaderText = ",U";
			rP.Columns[9].HeaderText = "tPL";
			rP.Columns[10].HeaderText = "el;";
			rP.Columns[11].HeaderText = "cg";
			rP.Columns[12].HeaderText = "cc";
			rP.Columns[13].HeaderText = "cc";
			rP = null;
			DataGridView dataGridView6 = DataGridView9;
			dataGridView6.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView6.Columns[0].HeaderText = "jrh";
			dataGridView6.Columns[1].HeaderText = "M.Njjp";
			dataGridView6 = null;
			DataGridView dataGridView7 = DataGridView10;
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView7.Columns[0].HeaderText = "Gj;";
			dataGridView7.Columns[1].HeaderText = "M.Njjp";
			dataGridView7 = null;
			DataGridView dataGridView8 = DataGridView11;
			dataGridView8.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView8.Columns[0].HeaderText = "me;";
			dataGridView8.Columns[1].HeaderText = "M.Njjp";
			dataGridView8 = null;
			DataGridView dataGridView9 = DataGridView12;
			dataGridView9.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 8f, (FontStyle)0);
			dataGridView9.Columns[0].HeaderText = "#r;";
			dataGridView9.Columns[1].HeaderText = "M.Njjp";
			dataGridView9 = null;
		}
		else
		{
			modGlobal.assignGlobal();
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView dataGridView10 = DataGridView4;
			dataGridView10.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView10.Columns[0].HeaderText = "Das";
			dataGridView10.Columns[1].HeaderText = "Start Date";
			dataGridView10 = null;
			DataGridView dataGridView11 = DataGridView5;
			dataGridView11.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView11.Columns[0].HeaderText = "Bhu";
			dataGridView11.Columns[1].HeaderText = "Start Date";
			dataGridView11 = null;
			DataGridView dataGridView12 = DataGridView6;
			dataGridView12.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView12.Columns[0].HeaderText = "Ant";
			dataGridView12.Columns[1].HeaderText = "Start Date";
			dataGridView12 = null;
			DataGridView dataGridView13 = DataGridView7;
			dataGridView13.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView13.Columns[0].HeaderText = "Soo";
			dataGridView13.Columns[1].HeaderText = "Start Date";
			dataGridView13 = null;
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView11.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView12.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 8f, (FontStyle)0);
			DataGridView dataGridView14 = DataGridView9;
			dataGridView14.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView14.Columns[0].HeaderText = "Das";
			dataGridView14.Columns[1].HeaderText = "Start Date";
			dataGridView14 = null;
			DataGridView dataGridView15 = DataGridView10;
			dataGridView15.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView15.Columns[0].HeaderText = "Bhu";
			dataGridView15.Columns[1].HeaderText = "Start Date";
			dataGridView15 = null;
			DataGridView dataGridView16 = DataGridView11;
			dataGridView16.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView16.Columns[0].HeaderText = "Ant";
			dataGridView16.Columns[1].HeaderText = "Start Date";
			dataGridView16 = null;
			DataGridView dataGridView17 = DataGridView12;
			dataGridView17.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView17.Columns[0].HeaderText = "Soo";
			dataGridView17.Columns[1].HeaderText = "Start Date";
			dataGridView17 = null;
		}
		DataGridView2.Rows.Clear();
		ChartCalculator chartCalculator = new ChartCalculator();
		chartCalculator.SetLon(Conversions.ToInteger(TxtBoyLonDeg.Text), Conversions.ToInteger(TxtBoyLonMin.Text), Conversions.ToInteger(TxtBoyLonSec.Text), TxtBoyLonEW.Text);
		chartCalculator.SetLat(Conversions.ToInteger(TxtBoyLatDeg.Text), Conversions.ToInteger(TxtBoyLatMin.Text), Conversions.ToInteger(TxtBoyLatSec.Text), TxtBoyLatNS.Text);
		chartCalculator.SetGMT(Conversions.ToInteger(TxtBoyTzHH.Text), Conversions.ToInteger(TxtBoyTzMM.Text), TxtBoyTzPM.Text);
		chartCalculator.SetTC(Conversions.ToInteger(TxtBoyTcHH.Text), Conversions.ToInteger(TxtBoyTcMM.Text), TxtBoyTcPM.Text);
		chartCalculator.SetDate(Conversions.ToInteger(TxtBoyDay.Text), Conversions.ToInteger(TxtBoyMonth.Text), Conversions.ToInteger(TxtBoyYear.Text));
		chartCalculator.SetTime(Conversions.ToInteger(TxtBoyHour.Text), Conversions.ToInteger(TxtBoyMinute.Text), Conversions.ToInteger(TxtBoySecond.Text));
		chartCalculator.A01_calcKPNatal();
		chartCalculator.A97_printRTF_eng(DataGridView2);
		chartCalculator.A05_calcDasa();
		dba_current_Male(chartCalculator);
		MRasi = chartCalculator.pPos[1];
		MLagna = chartCalculator.hcus[0];
		RP.Rows.Clear();
		ChartCalculator chartCalculator2 = new ChartCalculator();
		chartCalculator2.SetDate(Conversions.ToInteger(TxtGirlDay.Text), Conversions.ToInteger(TxtGirlMonth.Text), Conversions.ToInteger(TxtGirlYear.Text));
		chartCalculator2.SetTime(Conversions.ToInteger(TxtGirlHour.Text), Conversions.ToInteger(TxtGirlMin.Text), Conversions.ToInteger(TxtGirlSec.Text));
		chartCalculator2.SetLon(Conversions.ToInteger(TxtGirlLonD.Text), Conversions.ToInteger(TxtGirlLonM.Text), Conversions.ToInteger(TxtGirlLonS.Text), TxtGirlLonEW.Text);
		chartCalculator2.SetLat(Conversions.ToInteger(TxtGirlLatD.Text), Conversions.ToInteger(TxtGirlLatM.Text), Conversions.ToInteger(TxtGirlLatS.Text), TxtGirlLatNS.Text);
		chartCalculator2.SetGMT(Conversions.ToInteger(TxtGirlTzHH.Text), Conversions.ToInteger(TxtGirlTzMM.Text), TxtGirlTzPM.Text);
		chartCalculator2.SetTC(Conversions.ToInteger(TxtGirlTcHH.Text), Conversions.ToInteger(TxtGirlTcMM.Text), TxtGirlTcPM.Text);
		chartCalculator2.A01_calcKPNatal();
		chartCalculator2.A97_printRTF_eng(RP);
		chartCalculator2.A05_calcDasa();
		dba_current_Girl(chartCalculator2);
		FRasi = chartCalculator2.pPos[1];
		FLagna = chartCalculator2.hcus[0];
		Marriage_Matching(chartCalculator.hcus, chartCalculator2.hcus, chartCalculator.pPos, chartCalculator2.pPos, chartCalculator.mDas, chartCalculator2.mDas, chartCalculator.mDasL, chartCalculator2.mDasL);
	}

	private void Marriage_Matching_Dasa(double[] m_dasaMale, double[] m_dasaFeMale, int[] mDasL_ma, int[] mDasL_fe)
	{
		int num = FindRunningDasa(m_dasaMale);
		int num2 = FindRunningDasa(m_dasaFeMale);
		int num3 = FindPlanetID(modGlobal.planetName2Tr[mDasL_ma[num]]);
		DataGridView1.Rows.Add(new object[3] { "", "elg;G jir", "" });
		DataGridView1.Rows.Add(new object[3]
		{
			"21",
			"M.elg;G jir-" + modGlobal.planetName2Tr[mDasL_ma[num]],
			""
		});
		DataGridView1.Rows.Add(new object[3]
		{
			"22",
			"ng.elg;G jir-" + modGlobal.planetName2Tr[mDasL_fe[num2]],
			""
		});
	}

	private void Marriage_Matching(double[] m_MaleCusp, double[] m_FeMaleCusp, double[] m_MalePlanet, double[] m_FeMalePlanet, double[] m_dasaMale, double[] m_dasaFeMale, int[] mDasL_ma, int[] mDasL_fe)
	{
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Expected O, but got Unknown
		//IL_0652: Unknown result type (might be due to invalid IL or missing references)
		//IL_065c: Expected O, but got Unknown
		int num = ModFunc.kp_StarPada(m_MaleCusp[0]);
		int num2 = ModFunc.kp_StarLordInt(m_MaleCusp[0], isDasa: false);
		int num3 = ModFunc.kp_StarPada(m_MaleCusp[0]);
		int num4 = ModFunc.kp_StarLordInt(m_MaleCusp[0], isDasa: false);
		int num5 = ModFunc.kp_StarPada(m_FeMaleCusp[0]);
		int num6 = ModFunc.kp_StarLordInt(m_FeMaleCusp[0], isDasa: false);
		int num7 = ModFunc.kp_StarLordInt(m_MalePlanet[num2], isDasa: false);
		int num8 = ModFunc.kp_StarLordInt(m_MalePlanet[num2], isDasa: false);
		int num9 = ModFunc.kp_StarLordInt(m_FeMalePlanet[num6], isDasa: false);
		int num10 = ModFunc.kp_StarPada(m_FeMaleCusp[3]);
		int num11 = ModFunc.kp_StarPada(m_FeMaleCusp[5]);
		int num12 = ModFunc.kp_StarPada(m_FeMaleCusp[9]);
		int num13 = ModFunc.kp_StarPada(m_FeMaleCusp[11]);
		int num14 = ModFunc.kp_StarLordInt(m_FeMaleCusp[3], isDasa: false);
		int num15 = ModFunc.kp_StarLordInt(m_FeMaleCusp[5], isDasa: false);
		int num16 = ModFunc.kp_StarLordInt(m_FeMaleCusp[9], isDasa: false);
		int num17 = ModFunc.kp_StarLordInt(m_FeMaleCusp[11], isDasa: false);
		int num18 = ModFunc.kp_StarLordInt(m_FeMaleCusp[3], isDasa: false);
		int num19 = ModFunc.kp_StarLordInt(m_FeMaleCusp[5], isDasa: false);
		int num20 = ModFunc.kp_StarLordInt(m_FeMaleCusp[9], isDasa: false);
		int num21 = ModFunc.kp_StarLordInt(m_FeMaleCusp[11], isDasa: false);
		string text = ((!((num % 2 == num10 % 2) | (num % 2 == num11 % 2) | (num % 2 == num11 % 2) | (num % 2 == num11 % 2))) ? "cz;L" : ",y;iy");
		string text2 = ((!(num2 == num14 || num2 == num15 || num2 == num16 || num2 == num17)) ? "cz;L" : ",y;iy");
		string text3 = ((!(num7 == num14 || num7 == num15 || num7 == num16 || num7 == num17)) ? "cz;L" : ",y;iy");
		double planetPos = m_MaleCusp[0];
		int num22 = FindIncludedHouse(planetPos, m_FeMaleCusp);
		string text4 = ((!(num22 == 4 || num22 == 8 || num22 == 12)) ? "cz;L " : ",y;iy ");
		string text5 = ((!((num2 > 5 && num7 == num14) || num7 == num16)) ? "cz;L" : ",y;iy");
		string text6 = ((!((num6 > 5 && num9 == num18) || num9 == num20)) ? "cz;L" : ",y;iy");
		int num23 = ModFunc.kp_StarPada(m_MaleCusp[7]);
		int num24 = ModFunc.kp_StarLordInt(m_MaleCusp[7], isDasa: false);
		int num25 = ModFunc.kp_StarLordInt(m_MalePlanet[num24], isDasa: false);
		string text7 = ((!((num23 % 2 == num10 % 2) | (num23 % 2 == num11 % 2) | (num23 % 2 == num11 % 2) | (num23 % 2 == num11 % 2))) ? "cz;L" : ",y;iy");
		string text8 = ((!(num24 == num14 || num24 == num15 || num24 == num16 || num24 == num17)) ? "cz;L" : ",y;iy");
		string text9 = ((!(num25 == num14 || num25 == num15 || num25 == num16 || num25 == num17)) ? "cz;L" : ",y;iy");
		double planetPos2 = m_MaleCusp[7];
		num22 = FindIncludedHouse(planetPos2, m_FeMaleCusp);
		string text10 = ((!(num22 == 4 || num22 == 8 || num22 == 12)) ? "cz;L " : ",y;iy ");
		string text11 = ((!((num3 % 2 == num10 % 2) | (num3 % 2 == num11 % 2) | (num3 % 2 == num11 % 2) | (num3 % 2 == num11 % 2))) ? "cz;L" : ",y;iy");
		string text12 = ((!(num4 == num14 || num4 == num15 || num4 == num16 || num4 == num17)) ? "cz;L" : ",y;iy");
		string text13 = ((!(num8 == num14 || num8 == num15 || num8 == num16 || num8 == num17)) ? "cz;L" : ",y;iy");
		double planetPos3 = m_MaleCusp[4];
		num22 = FindIncludedHouse(planetPos3, m_FeMaleCusp);
		string text14 = ((!(num22 == 4 || num22 == 8 || num22 == 12)) ? "cz;L " : ",y;iy ");
		string text15 = "";
		string text16 = "";
		int num26 = 0;
		checked
		{
			int num27;
			int num28;
			do
			{
				if (true & ((30.0 <= m_MalePlanet[num26]) & (m_MalePlanet[num26] < 60.0)))
				{
					text15 = text15 + ">" + modGlobal.planetName1Tr[num26];
				}
				num26++;
				num27 = num26;
				num28 = 8;
			}
			while (num27 <= num28);
			int num29 = 0;
			int num30;
			do
			{
				if (true & ((30.0 <= m_FeMalePlanet[num29]) & (m_FeMalePlanet[num29] < 60.0)))
				{
					text16 = text16 + ">" + modGlobal.planetName1Tr[num29];
				}
				num29++;
				num30 = num29;
				num28 = 8;
			}
			while (num30 <= num28);
			string text17 = "";
			string text18 = "";
			int num31 = 0;
			int num32;
			do
			{
				if (true & ((210.0 <= m_MalePlanet[num31]) & (m_MalePlanet[num31] < 240.0)))
				{
					text17 = text17 + "," + modGlobal.planetName1Tr[num31];
				}
				num31++;
				num32 = num31;
				num28 = 8;
			}
			while (num32 <= num28);
			int num33 = 0;
			int num34;
			do
			{
				if (true & ((210.0 <= m_FeMalePlanet[num33]) & (m_FeMalePlanet[num33] < 240.0)))
				{
					text18 = text18 + "," + modGlobal.planetName1Tr[num33];
				}
				num33++;
				num34 = num33;
				num28 = 8;
			}
			while (num34 <= num28);
			string text19 = "";
			string text20 = "";
			int num35 = 0;
			int num36;
			do
			{
				if (true & ((180.0 <= m_MalePlanet[num35]) & (m_MalePlanet[num35] < 210.0)))
				{
					text19 = text19 + "," + modGlobal.planetName1Tr[num35];
				}
				num35++;
				num36 = num35;
				num28 = 8;
			}
			while (num36 <= num28);
			int num37 = 0;
			int num38;
			do
			{
				if (true & ((180.0 <= m_FeMalePlanet[num37]) & (m_FeMalePlanet[num37] < 210.0)))
				{
					text20 = text20 + "," + modGlobal.planetName1Tr[num37];
				}
				num37++;
				num38 = num37;
				num28 = 8;
			}
			while (num38 <= num28);
			DataGridViewCellStyle val = new DataGridViewCellStyle();
			val.Font = new Font(DataGridView1.RowTemplate.DefaultCellStyle.Font, (FontStyle)0);
			val.ForeColor = Color.Blue;
			int num39 = FindRunningDasa(m_dasaMale);
			int num40 = FindRunningDasa(m_dasaFeMale);
			string text21 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[0], isSubSub: false)), 0.0);
			string text22 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[1], isSubSub: false)), 0.0);
			string text23 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[5], isSubSub: false)), 0.0);
			string text24 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[6], isSubSub: false)), 0.0);
			string text25 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[7], isSubSub: false)), 0.0);
			string text26 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[11], isSubSub: false)), 0.0);
			string text27 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[0], isSubSub: false)), 0.0);
			string text28 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[1], isSubSub: false)), 0.0);
			string text29 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[5], isSubSub: false)), 0.0);
			string text30 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[6], isSubSub: false)), 0.0);
			string text31 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[7], isSubSub: false)), 0.0);
			string text32 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[11], isSubSub: false)), 0.0);
			string text33 = ((!((Operators.CompareString(text21, text24, false) == 0) & (Operators.CompareString(text21, text22, false) == 0) & (Operators.CompareString(text21, text25, false) == 0))) ? ",y;iy " : "Mk; ");
			string text34 = ((!((Operators.CompareString(text27, text30, false) == 0) & (Operators.CompareString(text27, text28, false) == 0) & (Operators.CompareString(text27, text31, false) == 0))) ? ",y;iy " : "Mk; ");
			string text35 = ((!((Operators.CompareString(text23, text24, false) == 0) & (Operators.CompareString(text23, text26, false) == 0))) ? ",y;iy " : "Mk; ");
			string text36 = ((!((Operators.CompareString(text29, text30, false) == 0) & (Operators.CompareString(text29, text32, false) == 0))) ? ",y;iy " : "Mk; ");
			string text37 = ((!((Operators.CompareString(text23, text24, false) == 0) & (Operators.CompareString(text23, text25, false) == 0))) ? ",y;iy " : "Mk; ");
			string text38 = ((!((Operators.CompareString(text29, text30, false) == 0) & (Operators.CompareString(text29, text31, false) == 0))) ? ",y;iy " : "Mk; ");
			string text39 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_MaleCusp[8], isSubSub: false)), 0.0);
			string text40 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(m_FeMaleCusp[8], isSubSub: false)), 0.0);
			string text41 = ((!((Operators.CompareString(text23, text24, false) == 0) & (Operators.CompareString(text23, text39, false) == 0) & (Operators.CompareString(text23, text26, false) == 0))) ? ",y;iy " : "Mk; ");
			string text42 = ((!((Operators.CompareString(text29, text30, false) == 0) & (Operators.CompareString(text29, text40, false) == 0) & (Operators.CompareString(text29, text32, false) == 0))) ? ",y;iy " : "Mk; ");
			int num41 = FindPlanetID(text24);
			int num42 = FindPlanetID(text30);
			string text43 = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(m_MalePlanet[num41], isDasa: false), 0.0);
			string text44 = ModFunc.kp_PlanetName(ModFunc.kp_SubLord(m_MalePlanet[num41], isSubSub: false), 0.0);
			string text45 = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(m_FeMalePlanet[num42], isDasa: false), 0.0);
			string text46 = ModFunc.kp_PlanetName(ModFunc.kp_SubLord(m_FeMalePlanet[num42], isSubSub: false), 0.0);
			string text47 = ((!(((Operators.CompareString(text24, text21, false) == 0) | (Operators.CompareString(text43, text21, false) == 0) | (Operators.CompareString(text44, text21, false) == 0)) & ((Operators.CompareString(text24, text22, false) == 0) | (Operators.CompareString(text43, text22, false) == 0) | (Operators.CompareString(text44, text22, false) == 0)) & ((Operators.CompareString(text24, text25, false) == 0) | (Operators.CompareString(text43, text25, false) == 0) | (Operators.CompareString(text44, text25, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text48 = ((!(((Operators.CompareString(text30, text27, false) == 0) | (Operators.CompareString(text45, text27, false) == 0) | (Operators.CompareString(text46, text27, false) == 0)) & ((Operators.CompareString(text30, text28, false) == 0) | (Operators.CompareString(text45, text28, false) == 0) | (Operators.CompareString(text46, text28, false) == 0)) & ((Operators.CompareString(text30, text31, false) == 0) | (Operators.CompareString(text45, text31, false) == 0) | (Operators.CompareString(text46, text31, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text49 = modGlobal.planetName2Tr[mDasL_ma[num39]];
			string text50 = modGlobal.planetName2Tr[mDasL_fe[num40]];
			string text51 = ((!((Operators.CompareString(text24, text49, false) == 0) | (Operators.CompareString(text43, text49, false) == 0) | (Operators.CompareString(text44, text49, false) == 0) | ((Operators.CompareString(text24, text21, false) == 0) | (Operators.CompareString(text43, text21, false) == 0) | (Operators.CompareString(text44, text21, false) == 0)) | ((Operators.CompareString(text24, text22, false) == 0) | (Operators.CompareString(text43, text22, false) == 0) | (Operators.CompareString(text44, text22, false) == 0)) | ((Operators.CompareString(text24, text25, false) == 0) | (Operators.CompareString(text43, text25, false) == 0) | (Operators.CompareString(text44, text25, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text52 = ((!((Operators.CompareString(text30, text50, false) == 0) | (Operators.CompareString(text43, text50, false) == 0) | (Operators.CompareString(text46, text50, false) == 0) | ((Operators.CompareString(text30, text27, false) == 0) | (Operators.CompareString(text45, text27, false) == 0) | (Operators.CompareString(text46, text27, false) == 0)) | ((Operators.CompareString(text30, text28, false) == 0) | (Operators.CompareString(text45, text28, false) == 0) | (Operators.CompareString(text46, text28, false) == 0)) | ((Operators.CompareString(text30, text31, false) == 0) | (Operators.CompareString(text45, text31, false) == 0) | (Operators.CompareString(text46, text31, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text53 = ((!(((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0)) & ((Operators.CompareString(text24, text26, false) == 0) | (Operators.CompareString(text43, text26, false) == 0) | (Operators.CompareString(text44, text26, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text54 = ((!(((Operators.CompareString(text30, text29, false) == 0) | (Operators.CompareString(text45, text29, false) == 0) | (Operators.CompareString(text46, text29, false) == 0)) & ((Operators.CompareString(text30, text32, false) == 0) | (Operators.CompareString(text45, text32, false) == 0) | (Operators.CompareString(text46, text32, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text55 = ((!((Operators.CompareString(text24, text49, false) == 0) | (Operators.CompareString(text43, text49, false) == 0) | (Operators.CompareString(text44, text49, false) == 0) | ((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0)) | ((Operators.CompareString(text24, text26, false) == 0) | (Operators.CompareString(text43, text26, false) == 0) | (Operators.CompareString(text44, text26, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text56 = ((!((Operators.CompareString(text30, text50, false) == 0) | (Operators.CompareString(text45, text50, false) == 0) | (Operators.CompareString(text46, text50, false) == 0) | ((Operators.CompareString(text30, text29, false) == 0) | (Operators.CompareString(text45, text29, false) == 0) | (Operators.CompareString(text46, text29, false) == 0)) | ((Operators.CompareString(text30, text32, false) == 0) | (Operators.CompareString(text45, text32, false) == 0) | (Operators.CompareString(text46, text32, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text57 = ((!(((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0)) & ((Operators.CompareString(text24, text25, false) == 0) | (Operators.CompareString(text43, text25, false) == 0) | (Operators.CompareString(text44, text25, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text58 = ((!(((Operators.CompareString(text30, text29, false) == 0) | (Operators.CompareString(text45, text29, false) == 0) | (Operators.CompareString(text46, text29, false) == 0)) & ((Operators.CompareString(text30, text31, false) == 0) | (Operators.CompareString(text45, text31, false) == 0) | (Operators.CompareString(text46, text31, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text59 = ((!((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0) | ((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0)) | ((Operators.CompareString(text24, text25, false) == 0) | (Operators.CompareString(text43, text25, false) == 0) | (Operators.CompareString(text44, text25, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text60 = ((!((Operators.CompareString(text30, text29, false) == 0) | (Operators.CompareString(text45, text29, false) == 0) | (Operators.CompareString(text46, text29, false) == 0) | ((Operators.CompareString(text30, text31, false) == 0) | (Operators.CompareString(text45, text31, false) == 0) | (Operators.CompareString(text46, text31, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text61 = ((!(((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0)) & ((Operators.CompareString(text24, text39, false) == 0) | (Operators.CompareString(text43, text39, false) == 0) | (Operators.CompareString(text44, text39, false) == 0)) & ((Operators.CompareString(text24, text26, false) == 0) | (Operators.CompareString(text43, text26, false) == 0) | (Operators.CompareString(text44, text26, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text62 = ((!(((Operators.CompareString(text30, text29, false) == 0) | (Operators.CompareString(text45, text29, false) == 0) | (Operators.CompareString(text46, text29, false) == 0)) & ((Operators.CompareString(text30, text40, false) == 0) | (Operators.CompareString(text45, text40, false) == 0) | (Operators.CompareString(text46, text40, false) == 0)) & ((Operators.CompareString(text30, text32, false) == 0) | (Operators.CompareString(text45, text32, false) == 0) | (Operators.CompareString(text46, text32, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text63 = ((!((Operators.CompareString(text24, text49, false) == 0) | (Operators.CompareString(text43, text49, false) == 0) | (Operators.CompareString(text44, text49, false) == 0) | ((Operators.CompareString(text24, text23, false) == 0) | (Operators.CompareString(text43, text23, false) == 0) | (Operators.CompareString(text44, text23, false) == 0)) | ((Operators.CompareString(text24, text39, false) == 0) | (Operators.CompareString(text43, text39, false) == 0) | (Operators.CompareString(text44, text39, false) == 0)) | ((Operators.CompareString(text24, text26, false) == 0) | (Operators.CompareString(text43, text26, false) == 0) | (Operators.CompareString(text44, text26, false) == 0)))) ? ",y;iy " : "Mk; ");
			string text64 = ((!((Operators.CompareString(text30, text50, false) == 0) | (Operators.CompareString(text45, text50, false) == 0) | (Operators.CompareString(text46, text50, false) == 0) | ((Operators.CompareString(text30, text29, false) == 0) | (Operators.CompareString(text45, text29, false) == 0) | (Operators.CompareString(text46, text29, false) == 0)) | ((Operators.CompareString(text30, text40, false) == 0) | (Operators.CompareString(text45, text40, false) == 0) | (Operators.CompareString(text46, text40, false) == 0)) | ((Operators.CompareString(text30, text32, false) == 0) | (Operators.CompareString(text45, text32, false) == 0) | (Operators.CompareString(text46, text32, false) == 0)))) ? ",y;iy " : "Mk; ");
			DataGridView1.Rows.Clear();
			DataGridView1.Rows.Add(new object[3] { "", "yf;dk; ", "" });
			DataGridView1.Rows[0].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "1", "ghh;it nghUj;jk; ", text });
			DataGridView1.Rows.Add(new object[3] { "2", "el;rj;jpu nghUj;jk", text2 });
			DataGridView1.Rows.Add(new object[3] { "3", "el;rj;jpu njhlh;G nghUj;jk;", text3 });
			DataGridView1.Rows.Add(new object[3] { "4", "mkh;T nghUj;jk;", text4 });
			DataGridView1.Rows.Add(new object[3] { "", "jhk;gj;jpa cwtpy; ehl;lk; ", "" });
			DataGridView1.Rows[5].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "5", "Mz;", text5 });
			DataGridView1.Rows.Add(new object[3] { "6", "ngz;", text6 });
			DataGridView1.Rows.Add(new object[3] { "", "5Mk; ghtk; ", "" });
			DataGridView1.Rows[8].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "7", "ghh;it nghUj;jk; ", text11 });
			DataGridView1.Rows.Add(new object[3] { "8", "el;rj;jpu nghUj;jk", text12 });
			DataGridView1.Rows.Add(new object[3] { "9", "el;rj;jpu njhlh;G nghUj;jk;", text13 });
			DataGridView1.Rows.Add(new object[3] { "10", "mkh;T nghUj;jk;", text14 });
			DataGridView1.Rows.Add(new object[3] { "", "8Mk;.ght ", "" });
			DataGridView1.Rows[13].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "11", "ghh;it nghUj;jk; ", text7 });
			DataGridView1.Rows.Add(new object[3] { "12", "el;rj;jpu nghUj;jk ", text8 });
			DataGridView1.Rows.Add(new object[3] { "13", "el;rj;jpu njhlh;G nghUj;jk; ", text9 });
			DataGridView1.Rows.Add(new object[3] { "14", "mkh;T nghUj;jk; ", text10 });
			DataGridView1.Rows.Add(new object[3] { "", "elg;G jir nghUj;jk;", "" });
			DataGridView1.Rows[18].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3]
			{
				"15",
				"M.elg;G jir-" + modGlobal.planetName2Tr[mDasL_ma[num39]],
				DasaConnectivitycheck(m_FeMaleCusp, modGlobal.planetName2Tr[mDasL_ma[num39]])
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"16",
				"ng.elg;G jir-" + modGlobal.planetName2Tr[mDasL_fe[num40]],
				DasaConnectivitycheck(m_MaleCusp, modGlobal.planetName2Tr[mDasL_fe[num40]])
			});
			string text65 = Conversions.ToString(Operators.AddObject(Operators.AddObject(Operators.AddObject(Operators.AddObject((object)text15, Interaction.IIf(Operators.CompareString(text15, "", false) == 0, (object)"", (object)">")), (object)text17), Interaction.IIf(Operators.CompareString(text17, "", false) == 0, (object)"", (object)">")), (object)text19));
			DataGridView1.Rows.Add(new object[3] { "", "hp\\>tpU>Jyh m.fpufq;fs;", "" });
			DataGridView1.Rows[21].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "17", "M.hp\\>Jyh>tpU m.fp.-", text65 });
			DataGridView1.Rows.Add(new object[4]
			{
				"18",
				"M.nrt;>Rf;>rdp>uhF>re; jir njhlh;G",
				DasaCheck(modGlobal.planetName2Tr[mDasL_ma[num39]], text65),
				""
			});
			string text66 = text16 + ">" + text18 + ">" + text20;
			DataGridView1.Rows.Add(new object[3] { "19", "ng.hp\\>Jyh>tpU m.fp.-", text66 });
			DataGridView1.Rows.Add(new object[3]
			{
				"20",
				"ng.nrt;>Rf;>rdp>uhF>re; jir njhlh;G",
				DasaCheck(modGlobal.planetName2Tr[mDasL_fe[num40]], text66)
			});
			DataGridView1.Rows.Add(new object[3] { "", "$l;L tpisT njhlh;G", "" });
			DataGridView1.Rows[26].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "21", "Mz; 1>2>7>8 Mk; ghtk; xNu fpufkh?", text33 });
			DataGridView1.Rows.Add(new object[3] { "22", "ngz;; 1>2>7>8 Mk; ghtk; xNu fpufkh?", text34 });
			DataGridView1.Rows.Add(new object[3] { "23", "Mz; 6>7>12 Mk; ghtk; xNu fpufkh?", text35 });
			DataGridView1.Rows.Add(new object[3] { "24", "ngz;; 6>7>12 Mk; ghtk; xNu fpufkh?", text36 });
			DataGridView1.Rows.Add(new object[3] { "25", "Mz; 6>7>8 Mk; ghtk; xNu fpufkh?", text37 });
			DataGridView1.Rows.Add(new object[3] { "26", "ngz;; 6>7>8 Mk; ghtk; xNu fpufkh?", text38 });
			DataGridView1.Rows.Add(new object[3] { "27", "Mz; 6>7>9>12 Mk; ghtk; xNu fpufkh?", text41 });
			DataGridView1.Rows.Add(new object[3] { "28", "ngz;; 6>7>9>12 Mk; ghtk; xNu fpufkh?", text42 });
			DataGridView1.Rows.Add(new object[3] { "", "jdpj;j tpisT njhlh;G", "" });
			DataGridView1.Rows[35].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3] { "29", "Mz; 1>2>7>8 Mk; njhlh;gh?", text47 });
			DataGridView1.Rows.Add(new object[3] { "30", "ngz;; 1>2>7>8 Mk; njhlh;gh?", text48 });
			DataGridView1.Rows.Add(new object[3] { "31", "Mz; 6>7>12 Mk; njhlh;gh?", text53 });
			DataGridView1.Rows.Add(new object[3] { "32", "ngz;; 6>7>12 Mk; njhlh;gh?", text54 });
			DataGridView1.Rows.Add(new object[3] { "33", "Mz; 6>7>8 Mk; njhlh;gh?", text57 });
			DataGridView1.Rows.Add(new object[3] { "34", "ngz;; 6>7>8 Mk; njhlh;gh?", text58 });
			DataGridView1.Rows.Add(new object[3] { "35", "Mz; 6>7>9>12 Mk; njhlh;gh?", text61 });
			DataGridView1.Rows.Add(new object[3] { "36", "ngz;; 6>7>9>12 Mk; njhlh;gh?", text62 });
			DataGridView1.Rows.Add(new object[3] { "", "jir ght njhlh;G - $l;L tpisT", "" });
			DataGridView1.Rows[44].DefaultCellStyle = val;
			DataGridView1.Rows.Add(new object[3]
			{
				"37",
				"Mz; 1>2>7>8 Mk; njhlh;gh? (" + text49 + ")",
				text51
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"38",
				"ngz;; 1>2>7>8 Mk; njhlh;gh? (" + text50 + ")",
				text52
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"39",
				"Mz; 6>7>12 Mk; njhlh;gh? (" + text49 + ")",
				text55
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"40",
				"ngz;; 6>7>12 Mk; njhlh;gh? (" + text50 + ")",
				text56
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"41",
				"Mz; 6>7>8 Mk; njhlh;gh? (" + text49 + ")",
				text59
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"42",
				"ngz;; 6>7>8 Mk; njhlh;gh? (" + text50 + ")",
				text60
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"43",
				"Mz; 6>7>9>12 Mk; njhlh;gh? (" + text49 + ")",
				text63
			});
			DataGridView1.Rows.Add(new object[3]
			{
				"44",
				"ngz;; 6>7>9>12 Mk; njhlh;gh? (" + text50 + ")",
				text64
			});
		}
	}

	private string DasaConnectivitycheck(double[] cusp, string PlnStr)
	{
		checked
		{
			int num = cusp.Length - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if ((Operators.CompareString(PlnStr, modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(cusp[3], isDasa: false)], false) == 0) | (Operators.CompareString(PlnStr, modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(cusp[5], isDasa: false)], false) == 0) | (Operators.CompareString(PlnStr, modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(cusp[7], isDasa: false)], false) == 0) | (Operators.CompareString(PlnStr, modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(cusp[11], isDasa: false)], false) == 0))
				{
					return ",y;iy ";
				}
				num2++;
			}
			return "cz;L";
		}
	}

	private string DasaCheck(string dasa, string Planets)
	{
		string[] array = Strings.Split(Planets, ">", -1, (CompareMethod)0);
		checked
		{
			int num = array.Length - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (Operators.CompareString(array[num2], dasa, false) == 0 && ((Operators.CompareString(dasa, modGlobal.planetName2Tr[2], false) == 0) | (Operators.CompareString(dasa, modGlobal.planetName2Tr[5], false) == 0) | (Operators.CompareString(dasa, modGlobal.planetName2Tr[6], false) == 0) | (Operators.CompareString(dasa, modGlobal.planetName2Tr[7], false) == 0) | (Operators.CompareString(dasa, modGlobal.planetName2Tr[1], false) == 0)))
				{
					return ",y;iy ";
				}
				num2++;
			}
			return "cz;L";
		}
	}

	private int FindRunningDasa(double[] mDas)
	{
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(DateAndTime.Today));
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				if (num + 1 >= 9)
				{
					return 8;
				}
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(mDas[num])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(mDas[num + 1]))) <= 0))
				{
					return num;
				}
				num++;
				num2 = num;
				num3 = 8;
			}
			while (num2 <= num3);
			int result = default(int);
			return result;
		}
	}

	private int FindIncludedHouse(double planetPos, double[] hcuspi)
	{
		byte b = 0;
		int result = default(int);
		byte num;
		byte b2;
		do
		{
			checked
			{
				if ((hcuspi[b] < hcuspi[b + 1]) & ((hcuspi[b] <= planetPos) & (planetPos < hcuspi[b + 1])))
				{
					result = b + 1;
				}
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 10;
			}
		}
		while ((uint)num <= (uint)b2);
		if ((hcuspi[11] < hcuspi[0]) & ((hcuspi[11] <= planetPos) & (planetPos < hcuspi[0])))
		{
			result = 12;
		}
		byte b3 = 0;
		byte num2;
		do
		{
			checked
			{
				if ((hcuspi[b3] > hcuspi[b3 + 1]) & (unchecked(hcuspi[b3] <= planetPos && planetPos < 360.0) | ((0.0 <= planetPos) & (planetPos < hcuspi[b3 + 1]))))
				{
					result = b3 + 1;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 10;
			}
		}
		while ((uint)num2 <= (uint)b2);
		if ((hcuspi[11] > hcuspi[0]) & ((hcuspi[11] <= planetPos && planetPos < 360.0) | ((0.0 <= planetPos) & (planetPos < hcuspi[0]))))
		{
			result = 12;
		}
		return result;
	}

	private int FindPlanetID(string PlanetStr)
	{
		int num = 0;
		int result = default(int);
		int num2;
		int num3;
		do
		{
			if (Operators.CompareString(modGlobal.planetName2Tr[num], PlanetStr, false) == 0)
			{
				result = num;
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 8;
		}
		while (num2 <= num3);
		return result;
	}

	public int Nak_pada(double Ppos)
	{
		double num = 0.075;
		double num2 = Ppos * num;
		int num5;
		checked
		{
			int num3 = (int)Math.Round(Conversion.Int(num2));
			double num4 = num2 - (double)num3;
			num5 = (int)Math.Round(num4 * 800.0);
		}
		int result = default(int);
		if (num5 >= 0 && num5 <= 200)
		{
			result = 1;
		}
		if (num5 > 200 && num5 <= 400)
		{
			result = 2;
		}
		if (num5 > 400 && num5 <= 600)
		{
			result = 3;
		}
		if (num5 > 600 && num5 <= 800)
		{
			result = 4;
		}
		return result;
	}

	private void dba_current_Male(ChartCalculator ccMale)
	{
		DataGridView4.Rows.Clear();
		DataGridView5.Rows.Clear();
		DataGridView6.Rows.Clear();
		DataGridView7.Rows.Clear();
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(DateAndTime.Today));
		int num = 0;
		checked
		{
			int num2 = default(int);
			int num4;
			while (num + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.mDas[num])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.mDas[num + 1]))) < 0))
				{
					num2 = num;
					break;
				}
				num++;
				int num3 = num;
				num4 = 8;
				if (num3 > num4)
				{
					break;
				}
			}
			int num5 = 0;
			int num6 = default(int);
			while (num5 + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.bDas[num2, num5])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.bDas[num2, num5 + 1]))) < 0))
				{
					num6 = num5;
					break;
				}
				num5++;
				int num7 = num5;
				num4 = 8;
				if (num7 > num4)
				{
					break;
				}
			}
			int num8 = 0;
			int num9 = default(int);
			while (num8 + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.aDas[num2, num6, num8])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.aDas[num2, num6, num8 + 1]))) < 0))
				{
					num9 = num8;
					break;
				}
				num8++;
				int num10 = num8;
				num4 = 8;
				if (num10 > num4)
				{
					break;
				}
			}
			int num11 = 0;
			int num12 = default(int);
			while (num11 + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.sDas[num2, num6, num9, num11])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.sDas[num2, num6, num9, num11 + 1]))) < 0))
				{
					num12 = num11;
					break;
				}
				num11++;
				int num13 = num11;
				num4 = 8;
				if (num13 > num4)
				{
					break;
				}
			}
			int num14 = 0;
			int num15;
			do
			{
				DataGridView4.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.mDasL[num14]],
					ModFunc.kp_RevJday(ccMale.mDas[num14])
				});
				num14++;
				num15 = num14;
				num4 = 8;
			}
			while (num15 <= num4);
			DataGridView4.Rows[num2].DefaultCellStyle.BackColor = Color.Yellow;
			int num16 = 0;
			int num17;
			do
			{
				DataGridView5.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.bDasL[num2, num16]],
					ModFunc.kp_RevJday(ccMale.bDas[num2, num16])
				});
				num16++;
				num17 = num16;
				num4 = 8;
			}
			while (num17 <= num4);
			DataGridView5.Rows[num6].DefaultCellStyle.BackColor = Color.Yellow;
			int num18 = 0;
			int num19;
			do
			{
				DataGridView6.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.aDasL[num2, num6, num18]],
					ModFunc.kp_RevJday(ccMale.aDas[num2, num6, num18])
				});
				num18++;
				num19 = num18;
				num4 = 8;
			}
			while (num19 <= num4);
			DataGridView6.Rows[num9].DefaultCellStyle.BackColor = Color.Yellow;
			int num20 = 0;
			int num21;
			do
			{
				DataGridView7.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.sDasL[num2, num6, num9, num20]],
					ModFunc.kp_RevJday(ccMale.sDas[num2, num6, num9, num20])
				});
				num20++;
				num21 = num20;
				num4 = 8;
			}
			while (num21 <= num4);
			DataGridView7.Rows[num12].DefaultCellStyle.BackColor = Color.Yellow;
		}
	}

	private void dba_current_Girl(ChartCalculator ccMale)
	{
		DataGridView9.Rows.Clear();
		DataGridView10.Rows.Clear();
		DataGridView11.Rows.Clear();
		DataGridView12.Rows.Clear();
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(DateAndTime.Today));
		int num = 0;
		checked
		{
			int num2 = default(int);
			int num4;
			while (num + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.mDas[num])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.mDas[num + 1]))) < 0))
				{
					num2 = num;
					break;
				}
				num++;
				int num3 = num;
				num4 = 8;
				if (num3 > num4)
				{
					break;
				}
			}
			int num5 = 0;
			int num6 = default(int);
			while (num5 + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.bDas[num2, num5])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.bDas[num2, num5 + 1]))) < 0))
				{
					num6 = num5;
					break;
				}
				num5++;
				int num7 = num5;
				num4 = 8;
				if (num7 > num4)
				{
					break;
				}
			}
			int num8 = 0;
			int num9 = default(int);
			while (num8 + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.aDas[num2, num6, num8])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.aDas[num2, num6, num8 + 1]))) < 0))
				{
					num9 = num8;
					break;
				}
				num8++;
				int num10 = num8;
				num4 = 8;
				if (num10 > num4)
				{
					break;
				}
			}
			int num11 = 0;
			int num12 = default(int);
			while (num11 + 1 < 9)
			{
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(ccMale.sDas[num2, num6, num9, num11])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(ccMale.sDas[num2, num6, num9, num11 + 1]))) < 0))
				{
					num12 = num11;
					break;
				}
				num11++;
				int num13 = num11;
				num4 = 8;
				if (num13 > num4)
				{
					break;
				}
			}
			int num14 = 0;
			int num15;
			do
			{
				DataGridView9.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.mDasL[num14]],
					ModFunc.kp_RevJday(ccMale.mDas[num14])
				});
				num14++;
				num15 = num14;
				num4 = 8;
			}
			while (num15 <= num4);
			DataGridView9.Rows[num2].DefaultCellStyle.BackColor = Color.Yellow;
			int num16 = 0;
			int num17;
			do
			{
				DataGridView10.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.bDasL[num2, num16]],
					ModFunc.kp_RevJday(ccMale.bDas[num2, num16])
				});
				num16++;
				num17 = num16;
				num4 = 8;
			}
			while (num17 <= num4);
			DataGridView10.Rows[num6].DefaultCellStyle.BackColor = Color.Yellow;
			int num18 = 0;
			int num19;
			do
			{
				DataGridView11.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.aDasL[num2, num6, num18]],
					ModFunc.kp_RevJday(ccMale.aDas[num2, num6, num18])
				});
				num18++;
				num19 = num18;
				num4 = 8;
			}
			while (num19 <= num4);
			DataGridView11.Rows[num9].DefaultCellStyle.BackColor = Color.Yellow;
			int num20 = 0;
			int num21;
			do
			{
				DataGridView12.Rows.Add(new object[2]
				{
					modGlobal.planetName2Tr[ccMale.sDasL[num2, num6, num9, num20]],
					ModFunc.kp_RevJday(ccMale.sDas[num2, num6, num9, num20])
				});
				num20++;
				num21 = num20;
				num4 = 8;
			}
			while (num21 <= num4);
			DataGridView12.Rows[num12].DefaultCellStyle.BackColor = Color.Yellow;
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		run_LagnaMatch();
		run_MoonMatch();
	}

	public void run_LagnaMatch()
	{
		//IL_0315: Unknown result type (might be due to invalid IL or missing references)
		//IL_031f: Expected O, but got Unknown
		modGlobal.assignGlobal_SMtamil();
		ChartCalculator chartCalculator = new ChartCalculator();
		chartCalculator.SetLon(Conversions.ToInteger(TxtBoyLonDeg.Text), Conversions.ToInteger(TxtBoyLonMin.Text), Conversions.ToInteger(TxtBoyLonSec.Text), TxtBoyLonEW.Text);
		chartCalculator.SetLat(Conversions.ToInteger(TxtBoyLatDeg.Text), Conversions.ToInteger(TxtBoyLatMin.Text), Conversions.ToInteger(TxtBoyLatSec.Text), TxtBoyLatNS.Text);
		chartCalculator.SetGMT(Conversions.ToInteger(TxtBoyTzHH.Text), Conversions.ToInteger(TxtBoyTzMM.Text), TxtBoyTzPM.Text);
		chartCalculator.SetTC(Conversions.ToInteger(TxtBoyTcHH.Text), Conversions.ToInteger(TxtBoyTcMM.Text), TxtBoyTcPM.Text);
		chartCalculator.SetDate(Conversions.ToInteger(TxtBoyDay.Text), Conversions.ToInteger(TxtBoyMonth.Text), Conversions.ToInteger(TxtBoyYear.Text));
		chartCalculator.SetTime(Conversions.ToInteger(TxtBoyHour.Text), Conversions.ToInteger(TxtBoyMinute.Text), Conversions.ToInteger(TxtBoySecond.Text));
		chartCalculator.A01_calcKPNatal();
		Mcusp = chartCalculator.hcus;
		hcuspi = chartCalculator.hcuspi;
		ChartCalculator chartCalculator2 = new ChartCalculator();
		chartCalculator2.SetDate(Conversions.ToInteger(TxtGirlDay.Text), Conversions.ToInteger(TxtGirlMonth.Text), Conversions.ToInteger(TxtGirlYear.Text));
		chartCalculator2.SetTime(Conversions.ToInteger(TxtGirlHour.Text), Conversions.ToInteger(TxtGirlMin.Text), Conversions.ToInteger(TxtGirlSec.Text));
		chartCalculator2.SetLon(Conversions.ToInteger(TxtGirlLonD.Text), Conversions.ToInteger(TxtGirlLonM.Text), Conversions.ToInteger(TxtGirlLonS.Text), TxtGirlLonEW.Text);
		chartCalculator2.SetLat(Conversions.ToInteger(TxtGirlLatD.Text), Conversions.ToInteger(TxtGirlLatM.Text), Conversions.ToInteger(TxtGirlLatS.Text), TxtGirlLatNS.Text);
		chartCalculator2.SetGMT(Conversions.ToInteger(TxtGirlTzHH.Text), Conversions.ToInteger(TxtGirlTzMM.Text), TxtGirlTzPM.Text);
		chartCalculator2.SetTC(Conversions.ToInteger(TxtGirlTcHH.Text), Conversions.ToInteger(TxtGirlTcMM.Text), TxtGirlTcPM.Text);
		chartCalculator2.A01_calcKPNatal();
		Fcusp = chartCalculator2.hcus;
		MyProject.Forms.frmMarriageMatchingResult.DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		A97_printRTF_Cusp(MyProject.Forms.frmMarriageMatchingResult.DataGridView2, Mcusp, Fcusp);
		((Control)MyProject.Forms.frmMarriageMatchingResult).Show();
	}

	public void run_MoonMatch()
	{
		//IL_03d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e3: Expected O, but got Unknown
		modGlobal.assignGlobal_SMtamil();
		dasadata dasadata = new dasadata();
		ChartCalculator chartCalculator = new ChartCalculator();
		chartCalculator.SetLon(Conversions.ToInteger(TxtBoyLonDeg.Text), Conversions.ToInteger(TxtBoyLonMin.Text), Conversions.ToInteger(TxtBoyLonSec.Text), TxtBoyLonEW.Text);
		chartCalculator.SetLat(Conversions.ToInteger(TxtBoyLatDeg.Text), Conversions.ToInteger(TxtBoyLatMin.Text), Conversions.ToInteger(TxtBoyLatSec.Text), TxtBoyLatNS.Text);
		chartCalculator.SetGMT(Conversions.ToInteger(TxtBoyTzHH.Text), Conversions.ToInteger(TxtBoyTzMM.Text), TxtBoyTzPM.Text);
		chartCalculator.SetTC(Conversions.ToInteger(TxtBoyTcHH.Text), Conversions.ToInteger(TxtBoyTcMM.Text), TxtBoyTcPM.Text);
		chartCalculator.SetDate(Conversions.ToInteger(TxtBoyDay.Text), Conversions.ToInteger(TxtBoyMonth.Text), Conversions.ToInteger(TxtBoyYear.Text));
		chartCalculator.SetTime(Conversions.ToInteger(TxtBoyHour.Text), Conversions.ToInteger(TxtBoyMinute.Text), Conversions.ToInteger(TxtBoySecond.Text));
		chartCalculator.A01_calcKPNatal();
		chartCalculator.A05_calcDasa();
		dasadata.mDas = chartCalculator.mDas;
		dasadata.bDas = chartCalculator.bDas;
		dasadata.aDas = chartCalculator.aDas;
		dasadata.sDas = chartCalculator.sDas;
		search_Current_Moon(dasadata);
		Mcusp = chartCalculator.hcus;
		hcuspi = chartCalculator.hcuspi;
		MMoo = chartCalculator.pPos[1];
		double mMoo = MMoo;
		checked
		{
			int num = arrayFind(_2193kp, mMoo) - 1;
			ChartCalculator chartCalculator2 = new ChartCalculator();
			chartCalculator2.SetDate(Conversions.ToInteger(TxtGirlDay.Text), Conversions.ToInteger(TxtGirlMonth.Text), Conversions.ToInteger(TxtGirlYear.Text));
			chartCalculator2.SetTime(Conversions.ToInteger(TxtGirlHour.Text), Conversions.ToInteger(TxtGirlMin.Text), Conversions.ToInteger(TxtGirlSec.Text));
			chartCalculator2.SetLon(Conversions.ToInteger(TxtGirlLonD.Text), Conversions.ToInteger(TxtGirlLonM.Text), Conversions.ToInteger(TxtGirlLonS.Text), TxtGirlLonEW.Text);
			chartCalculator2.SetLat(Conversions.ToInteger(TxtGirlLatD.Text), Conversions.ToInteger(TxtGirlLatM.Text), Conversions.ToInteger(TxtGirlLatS.Text), TxtGirlLatNS.Text);
			chartCalculator2.SetGMT(Conversions.ToInteger(TxtGirlTzHH.Text), Conversions.ToInteger(TxtGirlTzMM.Text), TxtGirlTzPM.Text);
			chartCalculator2.SetTC(Conversions.ToInteger(TxtGirlTcHH.Text), Conversions.ToInteger(TxtGirlTcMM.Text), TxtGirlTcPM.Text);
			chartCalculator2.A01_calcKPNatal();
			chartCalculator2.A05_calcDasa();
			double[] array = new double[14];
			Fcusp = chartCalculator2.hcus;
			FMoo = chartCalculator2.pPos[1];
			int num2 = 0;
			int num3;
			int num4;
			do
			{
				array[num2] = Fcusp[num2];
				num2++;
				num3 = num2;
				num4 = 11;
			}
			while (num3 <= num4);
			array[12] = MMoo;
			array[13] = FMoo;
			MyProject.Forms.frmMarriageMatchingResult.DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			A97_printRTF_Moon(MyProject.Forms.frmMarriageMatchingResult.DataGridView1, Mcusp, array);
			((Control)MyProject.Forms.frmMarriageMatchingResult).Show();
		}
	}

	public void search_Current_Moon(dasadata dasadt)
	{
		int day = DateAndTime.Now.Day;
		int month = DateAndTime.Now.Month;
		int year = DateAndTime.Now.Year;
		int hour = DateAndTime.Now.Hour;
		int minute = DateAndTime.Now.Minute;
		int second = DateAndTime.Now.Second;
		double ihour = (double)hour + (double)minute / 60.0 + (double)second / 3600.0;
		double num = Module1.swe_julday(year, month, day, ihour, 1);
		int num2 = 0;
		checked
		{
			int num9;
			int num7;
			do
			{
				if ((num >= dasadt.mDas[num2]) & (num <= dasadt.mDas[num2 + 1]))
				{
					int num3 = 0;
					int num8;
					do
					{
						if ((num >= dasadt.bDas[num2, num3]) & (num <= dasadt.bDas[num2, num3 + 1]))
						{
							int num4 = 0;
							int num6;
							do
							{
								if ((num >= dasadt.aDas[num2, num3, num4]) & (num <= dasadt.aDas[num2, num3, num4 + 1]))
								{
									int num5 = num4;
								}
								num4++;
								num6 = num4;
								num7 = 7;
							}
							while (num6 <= num7);
						}
						num3++;
						num8 = num3;
						num7 = 7;
					}
					while (num8 <= num7);
				}
				num2++;
				num9 = num2;
				num7 = 7;
			}
			while (num9 <= num7);
		}
	}

	public void A97_printRTF_Cusp(DataGridView Dgv1, double[] hcus, double[] pPos)
	{
		int[] array = new int[12];
		byte b = 0;
		checked
		{
			byte num;
			byte b2;
			do
			{
				array[b] = kp_IncludedHouse(pPos[b]);
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
			while (unchecked((uint)num <= (uint)b2));
			double[] array2 = new double[24];
			double[] array3 = new double[24];
			byte b3 = 0;
			byte num2;
			do
			{
				array2[b3] = hcus[b3];
				array3[b3] = hcus[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num2 <= (uint)b2));
			byte b4 = 0;
			byte num3;
			do
			{
				array2[b4 + 12] = pPos[b4];
				array3[b4 + 12] = pPos[b4];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num3 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num3 <= (uint)b2));
			B01_posSort(array2, 0, 23);
			int[] array4 = new int[24];
			byte b5 = 0;
			byte num5;
			do
			{
				byte b6 = 0;
				byte num4;
				do
				{
					if (Math.Abs(array2[b5] - array3[b6]) < 1E-30)
					{
						array4[b5] = b6;
					}
					b6 = (byte)unchecked((uint)(b6 + 1));
					num4 = b6;
					b2 = 23;
				}
				while (unchecked((uint)num4 <= (uint)b2));
				b5 = (byte)unchecked((uint)(b5 + 1));
				num5 = b5;
				b2 = 23;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			string[] array5 = new string[24];
			int num6 = 0;
			int num8;
			int num9;
			do
			{
				int num7 = array4[num6];
				if (hcus[0] <= array2[num6])
				{
					if (num7 <= 11)
					{
						Dgv1.Rows.Add(new object[6]
						{
							modGlobal.arToRom[num7],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num7], isDasa: false), ModFunc.kp_RashiLordInt(hcus[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num7], isDasa: false), ModFunc.kp_StarLordInt(hcus[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num7], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num7], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num7], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num7], isSubSub: true)))),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array2[num6]))
						});
					}
					else
					{
						num7 -= 12;
						Dgv1.Rows.Add(new object[11]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPos[num7]),
							Conversions.ToString(num7 + 1),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPos[num7], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPos[num7], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num7], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num7], isSubSub: true)), 0.0)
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
				int num10 = array4[num6];
				if (hcus[0] > array2[num6])
				{
					if (num10 <= 11)
					{
						Dgv1.Rows.Add(new object[6]
						{
							modGlobal.arToRom[num10],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num10], isDasa: false), ModFunc.kp_RashiLordInt(hcus[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num10], isDasa: false), ModFunc.kp_StarLordInt(hcus[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num10], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num10], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num10], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num10], isSubSub: true)))),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array2[num6]))
						});
					}
					else
					{
						num10 -= 12;
						Dgv1.Rows.Add(new object[11]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPos[num10]),
							Conversions.ToString(num10 + 1),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPos[num10], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPos[num10], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num10], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num10], isSubSub: true)), 0.0)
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

	public void A97_printRTF_Moon(DataGridView Dgv1, double[] hcus, double[] mpPos)
	{
		string[] array = new string[14]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12", "MMoo", "FMoo"
		};
		int[] array2 = new int[12];
		double[] array3 = new double[26];
		double[] array4 = new double[26];
		byte b = 0;
		checked
		{
			byte num;
			byte b2;
			do
			{
				array3[b] = hcus[b];
				array4[b] = hcus[b];
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
			while (unchecked((uint)num <= (uint)b2));
			byte b3 = 0;
			byte num2;
			do
			{
				array3[b3 + 12] = mpPos[b3];
				array4[b3 + 12] = mpPos[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 13;
			}
			while (unchecked((uint)num2 <= (uint)b2));
			B01_posSort(array3, 0, 25);
			int[] array5 = new int[26];
			byte b4 = 0;
			byte num4;
			do
			{
				byte b5 = 0;
				byte num3;
				do
				{
					if (Math.Abs(array3[b4] - array4[b5]) < 1E-30)
					{
						array5[b4] = b5;
					}
					b5 = (byte)unchecked((uint)(b5 + 1));
					num3 = b5;
					b2 = 25;
				}
				while (unchecked((uint)num3 <= (uint)b2));
				b4 = (byte)unchecked((uint)(b4 + 1));
				num4 = b4;
				b2 = 25;
			}
			while (unchecked((uint)num4 <= (uint)b2));
			string[] array6 = new string[26];
			int num5 = 0;
			int num7;
			int num8;
			do
			{
				int num6 = array5[num5];
				if (hcus[0] <= array3[num5])
				{
					if (num6 <= 11)
					{
						Dgv1.Rows.Add(new object[6]
						{
							modGlobal.arToRom[num6],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num6], isDasa: false), ModFunc.kp_RashiLordInt(hcus[num6], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num6], isDasa: false), ModFunc.kp_StarLordInt(hcus[num6], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: true)))),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array3[num5]))
						});
					}
					else
					{
						num6 -= 12;
						Dgv1.Rows.Add(new object[11]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(mpPos[num6]),
							array[num6],
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(mpPos[num6], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(mpPos[num6], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(mpPos[num6], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(mpPos[num6], isSubSub: true)), 0.0)
						});
					}
				}
				num5++;
				num7 = num5;
				num8 = 25;
			}
			while (num7 <= num8);
			num5 = 0;
			int num10;
			do
			{
				int num9 = array5[num5];
				if (hcus[0] > array3[num5])
				{
					if (num9 <= 11)
					{
						Dgv1.Rows.Add(new object[6]
						{
							modGlobal.arToRom[num9],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num9], isDasa: false), ModFunc.kp_RashiLordInt(hcus[num9], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num9], isDasa: false), ModFunc.kp_StarLordInt(hcus[num9], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: true)))),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array3[num5]))
						});
					}
					else
					{
						num9 -= 12;
						Dgv1.Rows.Add(new object[11]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(mpPos[num9]),
							array[num9],
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(mpPos[num9], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(mpPos[num9], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(mpPos[num9], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(mpPos[num9], isSubSub: true)), 0.0)
						});
					}
				}
				num5++;
				num10 = num5;
				num8 = 24;
			}
			while (num10 <= num8);
		}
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

	public int arrayFind(double[] theArray, double target)
	{
		int num = 0;
		int num2 = Information.UBound((Array)theArray, 1);
		checked
		{
			int num3 = default(int);
			int num4 = default(int);
			while (num <= num2)
			{
				num3 = (int)Math.Round((double)(num + num2) / 2.0);
				if (target == theArray[num3])
				{
					num4 = num3;
					break;
				}
				if (target < theArray[num3])
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			if (~num4 != 0)
			{
				num4 = num3;
			}
			return num4;
		}
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		((Control)MyProject.Forms.frmLocationSearchMarriageMatching).Show();
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected O, but got Unknown
		PrnChart.DefaultPageSettings.Landscape = false;
		PrnChart.DefaultPageSettings.PaperSize = (from PaperSize s in (IEnumerable)PrnChart.PrinterSettings.PaperSizes
			where s.RawKind == 9
			select s).FirstOrDefault();
		PrnChart.DefaultPageSettings.Margins = new Margins(20, 0, 0, 0);
		PrnChart.OriginAtMargins = true;
		PrintPreviewDialog1.Document = PrnChart;
		((Control)PrintPreviewDialog1).Show();
	}

	private void PrnChart_PrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0430: Expected O, but got Unknown
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Expected O, but got Unknown
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0486: Expected O, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b1: Expected O, but got Unknown
		//IL_04de: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Expected O, but got Unknown
		//IL_04f8: Expected O, but got Unknown
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_050f: Expected O, but got Unknown
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Expected O, but got Unknown
		//IL_07f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Expected O, but got Unknown
		//IL_0824: Unknown result type (might be due to invalid IL or missing references)
		//IL_083b: Expected O, but got Unknown
		//IL_0868: Unknown result type (might be due to invalid IL or missing references)
		//IL_0878: Unknown result type (might be due to invalid IL or missing references)
		//IL_0882: Expected O, but got Unknown
		//IL_0882: Expected O, but got Unknown
		//IL_0882: Unknown result type (might be due to invalid IL or missing references)
		//IL_0899: Expected O, but got Unknown
		//IL_08cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e6: Expected O, but got Unknown
		//IL_08e6: Expected O, but got Unknown
		//IL_08e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ec: Expected O, but got Unknown
		//IL_08f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Expected O, but got Unknown
		//IL_094b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0952: Expected O, but got Unknown
		//IL_0ade: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae5: Expected O, but got Unknown
		//IL_0ce9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf0: Expected O, but got Unknown
		//IL_0b62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b71: Invalid comparison between Unknown and I4
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b77: Invalid comparison between Unknown and I4
		//IL_0e71: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e78: Expected O, but got Unknown
		//IL_106b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1072: Expected O, but got Unknown
		//IL_0b99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba0: Invalid comparison between Unknown and I4
		//IL_0ee7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef6: Invalid comparison between Unknown and I4
		//IL_0ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Invalid comparison between Unknown and I4
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Invalid comparison between Unknown and I4
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f6: Expected O, but got Unknown
		//IL_13e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ef: Expected O, but got Unknown
		//IL_0f1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Invalid comparison between Unknown and I4
		//IL_1264: Unknown result type (might be due to invalid IL or missing references)
		//IL_1269: Unknown result type (might be due to invalid IL or missing references)
		//IL_126c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1273: Invalid comparison between Unknown and I4
		//IL_0f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2b: Invalid comparison between Unknown and I4
		//IL_1275: Unknown result type (might be due to invalid IL or missing references)
		//IL_1279: Invalid comparison between Unknown and I4
		//IL_156c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1573: Expected O, but got Unknown
		//IL_1768: Unknown result type (might be due to invalid IL or missing references)
		//IL_176f: Expected O, but got Unknown
		//IL_129b: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a2: Invalid comparison between Unknown and I4
		//IL_15e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f0: Invalid comparison between Unknown and I4
		//IL_12a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a8: Invalid comparison between Unknown and I4
		//IL_15f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f6: Invalid comparison between Unknown and I4
		//IL_18ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f6: Expected O, but got Unknown
		//IL_1aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af2: Expected O, but got Unknown
		//IL_1618: Unknown result type (might be due to invalid IL or missing references)
		//IL_161f: Invalid comparison between Unknown and I4
		//IL_1964: Unknown result type (might be due to invalid IL or missing references)
		//IL_1969: Unknown result type (might be due to invalid IL or missing references)
		//IL_196c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1973: Invalid comparison between Unknown and I4
		//IL_1621: Unknown result type (might be due to invalid IL or missing references)
		//IL_1625: Invalid comparison between Unknown and I4
		//IL_1975: Unknown result type (might be due to invalid IL or missing references)
		//IL_1979: Invalid comparison between Unknown and I4
		//IL_1c72: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c79: Expected O, but got Unknown
		//IL_1e6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e75: Expected O, but got Unknown
		//IL_199b: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a2: Invalid comparison between Unknown and I4
		//IL_1ce7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf6: Invalid comparison between Unknown and I4
		//IL_19a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_19a8: Invalid comparison between Unknown and I4
		//IL_1cf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cfc: Invalid comparison between Unknown and I4
		//IL_1ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ffc: Expected O, but got Unknown
		//IL_21f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f8: Expected O, but got Unknown
		//IL_1d1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d25: Invalid comparison between Unknown and I4
		//IL_206a: Unknown result type (might be due to invalid IL or missing references)
		//IL_206f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2072: Unknown result type (might be due to invalid IL or missing references)
		//IL_2079: Invalid comparison between Unknown and I4
		//IL_1d27: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d2b: Invalid comparison between Unknown and I4
		//IL_207b: Unknown result type (might be due to invalid IL or missing references)
		//IL_207f: Invalid comparison between Unknown and I4
		//IL_2378: Unknown result type (might be due to invalid IL or missing references)
		//IL_237f: Expected O, but got Unknown
		//IL_2574: Unknown result type (might be due to invalid IL or missing references)
		//IL_257b: Expected O, but got Unknown
		//IL_20a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20a8: Invalid comparison between Unknown and I4
		//IL_23ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_23f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_23fc: Invalid comparison between Unknown and I4
		//IL_20aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_20ae: Invalid comparison between Unknown and I4
		//IL_23fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2402: Invalid comparison between Unknown and I4
		//IL_2c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c3b: Expected O, but got Unknown
		//IL_2c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c42: Expected O, but got Unknown
		//IL_26fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2702: Expected O, but got Unknown
		//IL_28f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_28fe: Expected O, but got Unknown
		//IL_2424: Unknown result type (might be due to invalid IL or missing references)
		//IL_242b: Invalid comparison between Unknown and I4
		//IL_2770: Unknown result type (might be due to invalid IL or missing references)
		//IL_2775: Unknown result type (might be due to invalid IL or missing references)
		//IL_2778: Unknown result type (might be due to invalid IL or missing references)
		//IL_277f: Invalid comparison between Unknown and I4
		//IL_242d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2431: Invalid comparison between Unknown and I4
		//IL_2781: Unknown result type (might be due to invalid IL or missing references)
		//IL_2785: Invalid comparison between Unknown and I4
		//IL_2a7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a85: Expected O, but got Unknown
		//IL_27a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_27ae: Invalid comparison between Unknown and I4
		//IL_2af3: Unknown result type (might be due to invalid IL or missing references)
		//IL_2af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b02: Invalid comparison between Unknown and I4
		//IL_27b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_27b4: Invalid comparison between Unknown and I4
		//IL_2b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b08: Invalid comparison between Unknown and I4
		//IL_2b2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b31: Invalid comparison between Unknown and I4
		//IL_2b33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b37: Invalid comparison between Unknown and I4
		Graphics graphics = e.Graphics;
		Font val = new Font("Bookmn Old Style", 12f, (FontStyle)1);
		Color darkGreen = Color.DarkGreen;
		Brush val2 = (Brush)new SolidBrush(darkGreen);
		StringFormat val3 = new StringFormat();
		val3.Alignment = (StringAlignment)1;
		val3.LineAlignment = (StringAlignment)1;
		Pen val4 = new Pen(Color.Gray, 1f);
		Rectangle rectangle = new Rectangle(30, 50, 365, 30);
		e.Graphics.DrawString("BOY CHART", val, val2, (RectangleF)rectangle, val3);
		e.Graphics.DrawRectangle(val4, 30, 50, 365, 30);
		Rectangle rectangle2 = new Rectangle(430, 50, 365, 30);
		e.Graphics.DrawString("GIRL CHART", val, val2, (RectangleF)rectangle2, val3);
		e.Graphics.DrawRectangle(val4, 430, 50, 365, 30);
		string text = Conversions.ToString(Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)"uh.mjp :", (object)"Rasi Lord :"));
		string text2 = Conversions.ToString(Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)"e.mjp :", (object)"Star :"));
		string text3 = Conversions.ToString(Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)"-ghj", (object)"-Pada"));
		string text4 = txtBoyName.Text + " / " + TxtBoyDay.Text + "-" + TxtBoyMonth.Text + "-" + TxtBoyYear.Text + " / " + TxtBoyHour.Text + ":" + TxtBoyMinute.Text + ":" + TxtBoySecond.Text;
		string text5 = TxtBoyPlace.Text;
		string text6 = "Lat:" + TxtBoyLatDeg.Text + " " + TxtBoyLatNS.Text + " " + TxtBoyLatMin.Text + " / Lon:" + TxtBoyLonDeg.Text + " " + TxtBoyLonEW.Text + " " + TxtBoyLonMin.Text + "/TZ:" + TxtBoyTzPM.Text + " " + TxtBoyTzHH.Text + " " + TxtBoyTzMM.Text + "TC:" + TxtBoyTcPM.Text + " " + TxtBoyTcHH.Text + " " + TxtBoyTcMM.Text;
		string text7 = text + modGlobal.rashiNameTr[ModFunc.kp_RashiInt(MRasi)] + " " + text2 + modGlobal.starName[ModFunc.kp_StarInt(MRasi)] + " " + Conversions.ToString(ModFunc.kp_StarPada(MRasi)) + text3 + "\r\n";
		SolidBrush val5 = new SolidBrush(Color.Black);
		int num = 80;
		e.Graphics.DrawString(text4, new Font("Bookman Old", 9f, (FontStyle)1), (Brush)(object)val5, 30f, (float)num);
		checked
		{
			e.Graphics.DrawString(text5, new Font("Bookman Old", 9f, (FontStyle)1), (Brush)(object)val5, 30f, (float)(num + 20));
			e.Graphics.DrawString(text6, new Font("Bookman Old", 9f, (FontStyle)1), (Brush)(object)val5, 30f, (float)(num + 40));
			e.Graphics.DrawString(text7, (Font)Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)new Font("SM-TAMIL-17", 9f, (FontStyle)1), (object)new Font("Bookman Old", 9f, (FontStyle)1)), (Brush)(object)val5, 30f, (float)(num + 60));
			string text8 = TxtGirlName.Text + " / " + TxtGirlDay.Text + "-" + TxtGirlMonth.Text + "-" + TxtGirlYear.Text + " / " + TxtGirlHour.Text + ":" + TxtGirlMin.Text + ":" + TxtGirlSec.Text;
			string text9 = TxtGirlPlace.Text;
			string text10 = "Lat:" + TxtGirlLatD.Text + " " + TxtGirlLatNS.Text + " " + TxtGirlLatM.Text + " / Lon:" + TxtGirlLonD.Text + " " + TxtGirlLonEW.Text + " " + TxtGirlLonM.Text + "/TZ:" + TxtGirlTzPM.Text + " " + TxtGirlTzHH.Text + " " + TxtGirlTzMM.Text + "T.Cor:" + TxtGirlTcPM.Text + " " + TxtGirlTcHH.Text + " " + TxtGirlTcMM.Text;
			string text11 = text + modGlobal.rashiNameTr[ModFunc.kp_RashiInt(FRasi)] + " " + text2 + modGlobal.starName[ModFunc.kp_StarInt(FRasi)] + " " + Conversions.ToString(ModFunc.kp_StarPada(FRasi)) + text3 + "\r\n";
			e.Graphics.DrawString(text8, new Font("Bookman Old", 9f, (FontStyle)1), (Brush)(object)val5, 430f, (float)num);
			e.Graphics.DrawString(text9, new Font("Bookman Old", 9f, (FontStyle)1), (Brush)(object)val5, 430f, (float)(num + 20));
			e.Graphics.DrawString(text10, new Font("Bookman Old", 9f, (FontStyle)1), (Brush)(object)val5, 430f, (float)(num + 40));
			e.Graphics.DrawString(text11, (Font)Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)new Font("SM-TAMIL-17", 9f, (FontStyle)1), (object)new Font("Bookman Old", 9f, (FontStyle)1)), (Brush)(object)val5, 430f, (float)(num + 60));
			int num2 = 120;
			int num3 = 0;
			int num4 = 180;
			bool flag = true;
			Font val6 = (Font)Interaction.IIf(Operators.CompareString(CmbLang.Text, "English", false) == 0, (object)new Font("Arial", 9f), (object)new Font("SM-TAMIL-17", 8f));
			StringFormat val7 = new StringFormat((StringFormatFlags)8192);
			val7.LineAlignment = (StringAlignment)1;
			val7.Trimming = (StringTrimming)3;
			num2 = num4;
			Rectangle rectangle3;
			int num5 = default(int);
			if (flag)
			{
				DataGridViewRow val8 = DataGridView2.Rows[num5];
				num = 30;
				foreach (DataGridViewCell item in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val9 = item;
					if (val9.Visible)
					{
						rectangle3 = new Rectangle(num, num2, (int)Math.Round((double)val9.Size.Width - 10.5), val9.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView2.Columns[val9.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num6 = num5;
			int num7 = DataGridView2.RowCount - 1;
			int num8 = num6;
			while (true)
			{
				int num9 = num8;
				int num10 = num7;
				if (num9 > num10 || DataGridView2.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView2.Rows[num8];
				num3 = 0;
				num = 30;
				foreach (DataGridViewCell item2 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val10 = item2;
					if (val10.Visible)
					{
						rectangle3 = new Rectangle(num, num2, (int)Math.Round((double)val10.Size.Width - 10.5), val10.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment = DataGridView2.Columns[val10.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment == 1024 || (int)alignment == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment == 512 || (int)alignment == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val10.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 180;
			if (flag)
			{
				DataGridViewRow val8 = RP.Rows[num5];
				num = 430;
				foreach (DataGridViewCell item3 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val11 = item3;
					if (val11.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val11.Size.Width - 12, val11.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(RP.Columns[val11.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num11 = num5;
			int num12 = RP.RowCount - 1;
			num8 = num11;
			while (true)
			{
				int num13 = num8;
				int num10 = num12;
				if (num13 > num10 || RP.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = RP.Rows[num8];
				num3 = 0;
				num = 430;
				foreach (DataGridViewCell item4 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val12 = item4;
					if (val12.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val12.Size.Width - 12, val12.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment2 = RP.Columns[val12.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment2 == 1024 || (int)alignment2 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment2 == 512 || (int)alignment2 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val12.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView4.Rows[num5];
				num = 30;
				foreach (DataGridViewCell item5 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val13 = item5;
					if (val13.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val13.Size.Width - 5, val13.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView4.Columns[val13.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num14 = num5;
			int num15 = DataGridView4.RowCount - 1;
			num8 = num14;
			while (true)
			{
				int num16 = num8;
				int num10 = num15;
				if (num16 > num10 || DataGridView4.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView4.Rows[num8];
				num3 = 0;
				num = 30;
				foreach (DataGridViewCell item6 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val14 = item6;
					if (val14.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val14.Size.Width - 5, val14.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment3 = DataGridView4.Columns[val14.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment3 == 1024 || (int)alignment3 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment3 == 512 || (int)alignment3 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val14.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView5.Rows[num5];
				num = 125;
				foreach (DataGridViewCell item7 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val15 = item7;
					if (val15.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val15.Size.Width - 5, val15.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView5.Columns[val15.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num17 = num5;
			int num18 = DataGridView5.RowCount - 1;
			num8 = num17;
			while (true)
			{
				int num19 = num8;
				int num10 = num18;
				if (num19 > num10 || DataGridView5.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView5.Rows[num8];
				num3 = 0;
				num = 125;
				foreach (DataGridViewCell item8 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val16 = item8;
					if (val16.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val16.Size.Width - 5, val16.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment4 = DataGridView5.Columns[val16.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment4 == 1024 || (int)alignment4 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment4 == 512 || (int)alignment4 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val16.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView6.Rows[num5];
				num = 220;
				foreach (DataGridViewCell item9 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val17 = item9;
					if (val17.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val17.Size.Width - 5, val17.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView6.Columns[val17.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num20 = num5;
			int num21 = DataGridView6.RowCount - 1;
			num8 = num20;
			while (true)
			{
				int num22 = num8;
				int num10 = num21;
				if (num22 > num10 || DataGridView6.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView6.Rows[num8];
				num3 = 0;
				num = 220;
				foreach (DataGridViewCell item10 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val18 = item10;
					if (val18.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val18.Size.Width - 5, val18.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment5 = DataGridView6.Columns[val18.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment5 == 1024 || (int)alignment5 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment5 == 512 || (int)alignment5 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val18.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView7.Rows[num5];
				num = 320;
				foreach (DataGridViewCell item11 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val19 = item11;
					if (val19.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val19.Size.Width - 5, val19.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView7.Columns[val19.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num23 = num5;
			int num24 = DataGridView7.RowCount - 1;
			num8 = num23;
			while (true)
			{
				int num25 = num8;
				int num10 = num24;
				if (num25 > num10 || DataGridView7.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView7.Rows[num8];
				num3 = 0;
				num = 320;
				foreach (DataGridViewCell item12 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val20 = item12;
					if (val20.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val20.Size.Width - 5, val20.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment6 = DataGridView7.Columns[val20.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment6 == 1024 || (int)alignment6 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment6 == 512 || (int)alignment6 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val20.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView9.Rows[num5];
				num = 430;
				foreach (DataGridViewCell item13 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val21 = item13;
					if (val21.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val21.Size.Width - 5, val21.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView9.Columns[val21.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num26 = num5;
			int num27 = DataGridView9.RowCount - 1;
			num8 = num26;
			while (true)
			{
				int num28 = num8;
				int num10 = num27;
				if (num28 > num10 || DataGridView9.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView9.Rows[num8];
				num3 = 0;
				num = 430;
				foreach (DataGridViewCell item14 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val22 = item14;
					if (val22.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val22.Size.Width - 5, val22.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment7 = DataGridView9.Columns[val22.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment7 == 1024 || (int)alignment7 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment7 == 512 || (int)alignment7 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val22.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView10.Rows[num5];
				num = 525;
				foreach (DataGridViewCell item15 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val23 = item15;
					if (val23.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val23.Size.Width - 5, val23.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView10.Columns[val23.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num29 = num5;
			int num30 = DataGridView10.RowCount - 1;
			num8 = num29;
			while (true)
			{
				int num31 = num8;
				int num10 = num30;
				if (num31 > num10 || DataGridView10.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView10.Rows[num8];
				num3 = 0;
				num = 525;
				foreach (DataGridViewCell item16 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val24 = item16;
					if (val24.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val24.Size.Width - 5, val24.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment8 = DataGridView10.Columns[val24.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment8 == 1024 || (int)alignment8 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment8 == 512 || (int)alignment8 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val24.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView11.Rows[num5];
				num = 620;
				foreach (DataGridViewCell item17 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val25 = item17;
					if (val25.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val25.Size.Width - 5, val25.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView11.Columns[val25.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num32 = num5;
			int num33 = DataGridView11.RowCount - 1;
			num8 = num32;
			while (true)
			{
				int num34 = num8;
				int num10 = num33;
				if (num34 > num10 || DataGridView11.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView11.Rows[num8];
				num3 = 0;
				num = 620;
				foreach (DataGridViewCell item18 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val26 = item18;
					if (val26.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val26.Size.Width - 5, val26.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment9 = DataGridView11.Columns[val26.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment9 == 1024 || (int)alignment9 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment9 == 512 || (int)alignment9 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val26.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			flag = true;
			num5 = 0;
			num2 = 600;
			if (flag)
			{
				DataGridViewRow val8 = DataGridView12.Rows[num5];
				num = 720;
				foreach (DataGridViewCell item19 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val27 = item19;
					if (val27.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val27.Size.Width - 5, val27.Size.Height);
						e.Graphics.FillRectangle(Brushes.LightGray, rectangle3);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						val7.Alignment = (StringAlignment)0;
						rectangle3.Offset(2, 0);
						e.Graphics.DrawString(DataGridView12.Columns[val27.ColumnIndex].HeaderText, val6, Brushes.Black, (RectangleF)rectangle3, val7);
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num35 = num5;
			int num36 = DataGridView12.RowCount - 1;
			num8 = num35;
			while (true)
			{
				int num37 = num8;
				int num10 = num36;
				if (num37 > num10 || DataGridView12.Rows[num8].IsNewRow)
				{
					break;
				}
				DataGridViewRow val8 = DataGridView12.Rows[num8];
				num3 = 0;
				num = 720;
				foreach (DataGridViewCell item20 in (BaseCollection)val8.Cells)
				{
					DataGridViewCell val28 = item20;
					if (val28.Visible)
					{
						rectangle3 = new Rectangle(num, num2, val28.Size.Width - 5, val28.Size.Height);
						e.Graphics.DrawRectangle(Pens.LightGray, rectangle3);
						DataGridViewContentAlignment alignment10 = DataGridView12.Columns[val28.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment10 == 1024 || (int)alignment10 == 64)
							{
								val7.Alignment = (StringAlignment)2;
								rectangle3.Offset(-1, 0);
							}
							else if ((int)alignment10 == 512 || (int)alignment10 == 32)
							{
								val7.Alignment = (StringAlignment)1;
							}
							else
							{
								val7.Alignment = (StringAlignment)0;
								rectangle3.Offset(2, 0);
							}
							e.Graphics.DrawString(val28.FormattedValue.ToString(), val6, Brushes.Black, (RectangleF)rectangle3, val7);
						}
						num += rectangle3.Width;
						num3 = Math.Max(num3, rectangle3.Height);
					}
				}
				num2 += num3;
				num5 = num8 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num8++;
			}
			Font val29 = new Font("Bookmn Old Style", 8f, (FontStyle)1);
			StringFormat val30 = new StringFormat();
			e.Graphics.DrawString("Software Developed by:Baskara Astrology research Institute chennai Ph.9443475219 / 9688915219", val29, (Brush)(object)val5, 150f, (float)(e.MarginBounds.Bottom - 40), val30);
		}
	}

	private void GroupBox1_Enter(object sender, EventArgs e)
	{
	}
}
