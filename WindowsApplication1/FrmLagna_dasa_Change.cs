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
public class FrmLagna_dasa_Change : Form
{
	public class clientData
	{
		public int bdate;

		public int bmonth;

		public int byear;

		public int bhour;

		public int bminute;

		public int bsecond;

		public int blatDeg;

		public int bLatmin;

		public int blonDeg;

		public int blonmin;

		public object bTChour;

		public object bTCminute;

		public object bTCPM;

		public object bTzhour;

		public object bTzminute;

		public object bTzPM;

		public string blatNS;

		public string blonEW;

		[DebuggerNonUserCode]
		public clientData()
		{
		}
	}

	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("RP")]
	private DataGridView _RP;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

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

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("DataGridView13")]
	private DataGridView _DataGridView13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn50")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn50;

	[AccessedThroughProperty("DataGridViewTextBoxColumn51")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn51;

	[AccessedThroughProperty("DataGridViewTextBoxColumn59")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn59;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn60")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn60;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("Column19")]
	private DataGridViewTextBoxColumn _Column19;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("Column20")]
	private DataGridViewTextBoxColumn _Column20;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("Column21")]
	private DataGridViewTextBoxColumn _Column21;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("Column22")]
	private DataGridViewTextBoxColumn _Column22;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("DataGridView10")]
	private DataGridView _DataGridView10;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("PrnLagnaDasa")]
	private PrintDocument _PrnLagnaDasa;

	[AccessedThroughProperty("DataGridViewTextBoxColumn26")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn26;

	[AccessedThroughProperty("DataGridViewTextBoxColumn39")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn39;

	[AccessedThroughProperty("DataGridViewTextBoxColumn48")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn48;

	[AccessedThroughProperty("DataGridViewTextBoxColumn49")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn49;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("DataGridViewTextBoxColumn37")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn37;

	[AccessedThroughProperty("DataGridViewTextBoxColumn52")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn52;

	[AccessedThroughProperty("DataGridViewTextBoxColumn27")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn27;

	[AccessedThroughProperty("DataGridViewTextBoxColumn28")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn28;

	[AccessedThroughProperty("DataGridViewTextBoxColumn30")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn30;

	[AccessedThroughProperty("DataGridViewTextBoxColumn31")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn31;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("TableLayoutPanel2")]
	private TableLayoutPanel _TableLayoutPanel2;

	[AccessedThroughProperty("TableLayoutPanel4")]
	private TableLayoutPanel _TableLayoutPanel4;

	[AccessedThroughProperty("TableLayoutPanel3")]
	private TableLayoutPanel _TableLayoutPanel3;

	[AccessedThroughProperty("TableLayoutPanel6")]
	private TableLayoutPanel _TableLayoutPanel6;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("Column26")]
	private DataGridViewTextBoxColumn _Column26;

	[AccessedThroughProperty("Column25")]
	private DataGridViewTextBoxColumn _Column25;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Sgn")]
	private DataGridViewTextBoxColumn _Sgn;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("Column23")]
	private DataGridViewTextBoxColumn _Column23;

	[AccessedThroughProperty("Column24")]
	private DataGridViewTextBoxColumn _Column24;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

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

	public double[] subsubTime;

	public string[] conSig0;

	public string[] conSig1;

	public string[] conSig2;

	public string[] conSig3;

	public string[] conSig4;

	public string[] plntWSig;

	private bool frontflg;

	private string[] cupSubSign;

	private string[] StarLord;

	private string[] StarLordSign;

	private string[] StarOc;

	private string[] subLord;

	private string[] subLordSign;

	private string[] SubOc;

	private string[] subsubLord;

	private string[] subsubLordSign;

	private string[] SubsubOc;

	private string[] ownBhava;

	private int[] posBhava;

	private int[] stLords;

	private string[] stLordsOwn;

	private int[] stLordsPos;

	private int[] sbLords;

	private string[] sbLordsOwn;

	private int[] sbLordsPos;

	private int[] stSbLords;

	private string[] stSbLordsOwn;

	private int[] stSbLordsPos;

	private string emptyBhava;

	private string noPInStar;

	private string selfCons;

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

	internal virtual DataGridView DataGridView13
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView13 = value;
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

	internal virtual DataGridViewTextBoxColumn Column19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column19 = value;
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

	internal virtual DataGridViewTextBoxColumn Column20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column20 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column13 = value;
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

	internal virtual DataGridViewTextBoxColumn Column21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column21 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column14 = value;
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

	internal virtual DataGridViewTextBoxColumn Column22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column22 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column15 = value;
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView10_CellContentClick);
			if (_DataGridView10 != null)
			{
				_DataGridView10.CellContentClick -= val;
			}
			_DataGridView10 = value;
			if (_DataGridView10 != null)
			{
				_DataGridView10.CellContentClick += val;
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

	internal virtual PrintDocument PrnLagnaDasa
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrnLagnaDasa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			PrintPageEventHandler val = new PrintPageEventHandler(PrnLagnaDasa_PrintPage);
			if (_PrnLagnaDasa != null)
			{
				_PrnLagnaDasa.PrintPage -= val;
			}
			_PrnLagnaDasa = value;
			if (_PrnLagnaDasa != null)
			{
				_PrnLagnaDasa.PrintPage += val;
			}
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

	internal virtual TableLayoutPanel TableLayoutPanel6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel6 = value;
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

	internal virtual DataGridViewTextBoxColumn Column26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column26 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column25 = value;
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

	internal virtual DataGridViewTextBoxColumn Sgn
	{
		[DebuggerNonUserCode]
		get
		{
			return _Sgn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Sgn = value;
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

	internal virtual DataGridViewTextBoxColumn Column11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column11 = value;
		}
	}

	internal virtual DataGridViewTextBoxColumn Column12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column12 = value;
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

	internal virtual DataGridViewTextBoxColumn Column24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Column24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Column24 = value;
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
			EventHandler eventHandler = Button4_Click;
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

	public FrmLagna_dasa_Change()
	{
		((Form)this).Load += FrmLagna_dasa_Change_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		hCusCur = new double[12];
		pPosCur = new double[12];
		isReCur = new double[12];
		hCusp = new double[13];
		hcus = new double[12];
		hcuspi = new double[13];
		incHouse = new int[12];
		subsubTime = new double[11];
		conSig0 = new string[12];
		conSig1 = new string[12];
		conSig2 = new string[12];
		conSig3 = new string[12];
		conSig4 = new string[12];
		plntWSig = new string[12];
		cupSubSign = new string[12];
		StarLord = new string[12];
		StarLordSign = new string[12];
		StarOc = new string[12];
		subLord = new string[12];
		subLordSign = new string[12];
		SubOc = new string[12];
		subsubLord = new string[12];
		subsubLordSign = new string[12];
		SubsubOc = new string[12];
		ownBhava = new string[9];
		posBhava = new int[9];
		stLords = new int[9];
		stLordsOwn = new string[9];
		stLordsPos = new int[9];
		sbLords = new int[9];
		sbLordsOwn = new string[9];
		sbLordsPos = new int[9];
		stSbLords = new int[9];
		stSbLordsOwn = new string[9];
		stSbLordsPos = new int[9];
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
		//IL_0045: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Expected O, but got Unknown
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_013a: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected O, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_016a: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Expected O, but got Unknown
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Expected O, but got Unknown
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Expected O, but got Unknown
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Expected O, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Expected O, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Expected O, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Expected O, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Expected O, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_0214: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Expected O, but got Unknown
		//IL_0244: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected O, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Expected O, but got Unknown
		//IL_025c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0266: Expected O, but got Unknown
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0272: Expected O, but got Unknown
		//IL_0274: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected O, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected O, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Expected O, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected O, but got Unknown
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Expected O, but got Unknown
		//IL_02b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Expected O, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c6: Expected O, but got Unknown
		//IL_02c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Expected O, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected O, but got Unknown
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ea: Expected O, but got Unknown
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Expected O, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected O, but got Unknown
		//IL_031c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0326: Expected O, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected O, but got Unknown
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Expected O, but got Unknown
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected O, but got Unknown
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0362: Expected O, but got Unknown
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_0370: Unknown result type (might be due to invalid IL or missing references)
		//IL_037a: Expected O, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected O, but got Unknown
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Expected O, but got Unknown
		//IL_0394: Unknown result type (might be due to invalid IL or missing references)
		//IL_039e: Expected O, but got Unknown
		//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Expected O, but got Unknown
		//IL_03ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Expected O, but got Unknown
		//IL_03b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c2: Expected O, but got Unknown
		//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected O, but got Unknown
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03da: Expected O, but got Unknown
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected O, but got Unknown
		//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f2: Expected O, but got Unknown
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fe: Expected O, but got Unknown
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Expected O, but got Unknown
		//IL_040c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0416: Expected O, but got Unknown
		//IL_0418: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Expected O, but got Unknown
		//IL_0424: Unknown result type (might be due to invalid IL or missing references)
		//IL_042e: Expected O, but got Unknown
		//IL_0430: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Expected O, but got Unknown
		//IL_043c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0446: Expected O, but got Unknown
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0452: Expected O, but got Unknown
		//IL_0454: Unknown result type (might be due to invalid IL or missing references)
		//IL_045e: Expected O, but got Unknown
		//IL_0460: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Expected O, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Expected O, but got Unknown
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0482: Expected O, but got Unknown
		//IL_0484: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Expected O, but got Unknown
		//IL_0490: Unknown result type (might be due to invalid IL or missing references)
		//IL_049a: Expected O, but got Unknown
		//IL_049c: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a6: Expected O, but got Unknown
		//IL_04a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b2: Expected O, but got Unknown
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04be: Expected O, but got Unknown
		//IL_04c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ca: Expected O, but got Unknown
		//IL_04cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d6: Expected O, but got Unknown
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Expected O, but got Unknown
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Expected O, but got Unknown
		//IL_04f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fa: Expected O, but got Unknown
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Expected O, but got Unknown
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_0781: Expected O, but got Unknown
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0856: Expected O, but got Unknown
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Expected O, but got Unknown
		//IL_0ba7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb1: Expected O, but got Unknown
		//IL_1167: Unknown result type (might be due to invalid IL or missing references)
		//IL_1171: Expected O, but got Unknown
		//IL_14be: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c8: Expected O, but got Unknown
		//IL_1582: Unknown result type (might be due to invalid IL or missing references)
		//IL_158c: Expected O, but got Unknown
		//IL_1646: Unknown result type (might be due to invalid IL or missing references)
		//IL_1650: Expected O, but got Unknown
		//IL_170a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1714: Expected O, but got Unknown
		//IL_17dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_17e6: Expected O, but got Unknown
		//IL_18b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bb: Expected O, but got Unknown
		//IL_1972: Unknown result type (might be due to invalid IL or missing references)
		//IL_197c: Expected O, but got Unknown
		//IL_1a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3c: Expected O, but got Unknown
		//IL_1ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1adc: Expected O, but got Unknown
		//IL_1b8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b99: Expected O, but got Unknown
		//IL_1c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c5c: Expected O, but got Unknown
		//IL_1d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d1c: Expected O, but got Unknown
		//IL_1dd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1de0: Expected O, but got Unknown
		//IL_1e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ea3: Expected O, but got Unknown
		//IL_1f59: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f63: Expected O, but got Unknown
		//IL_201d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2027: Expected O, but got Unknown
		//IL_20dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_20e7: Expected O, but got Unknown
		//IL_219c: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a6: Expected O, but got Unknown
		//IL_225d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2267: Expected O, but got Unknown
		//IL_2321: Unknown result type (might be due to invalid IL or missing references)
		//IL_232b: Expected O, but got Unknown
		//IL_23e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ee: Expected O, but got Unknown
		//IL_2577: Unknown result type (might be due to invalid IL or missing references)
		//IL_2581: Expected O, but got Unknown
		//IL_2a51: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a5b: Expected O, but got Unknown
		//IL_2ff5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fff: Expected O, but got Unknown
		//IL_3109: Unknown result type (might be due to invalid IL or missing references)
		//IL_3113: Expected O, but got Unknown
		//IL_31db: Unknown result type (might be due to invalid IL or missing references)
		//IL_31e5: Expected O, but got Unknown
		//IL_324e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3258: Expected O, but got Unknown
		//IL_37ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f9: Expected O, but got Unknown
		//IL_380b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3815: Expected O, but got Unknown
		//IL_389c: Unknown result type (might be due to invalid IL or missing references)
		//IL_38a6: Expected O, but got Unknown
		//IL_38f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3900: Expected O, but got Unknown
		//IL_39a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_39ae: Expected O, but got Unknown
		//IL_39c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_39ca: Expected O, but got Unknown
		//IL_39dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_39e6: Expected O, but got Unknown
		//IL_39f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a02: Expected O, but got Unknown
		//IL_3a4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a58: Expected O, but got Unknown
		//IL_3af8: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b02: Expected O, but got Unknown
		//IL_3b14: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b1e: Expected O, but got Unknown
		//IL_3b30: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b3a: Expected O, but got Unknown
		//IL_3b4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b56: Expected O, but got Unknown
		//IL_3ba2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bac: Expected O, but got Unknown
		//IL_3bbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3bc8: Expected O, but got Unknown
		//IL_3c4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c59: Expected O, but got Unknown
		//IL_3ca6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cb0: Expected O, but got Unknown
		//IL_3cc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ccc: Expected O, but got Unknown
		//IL_3d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_3d61: Expected O, but got Unknown
		//IL_3e7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e84: Expected O, but got Unknown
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
		RP = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column17 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Sgn = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column18 = new DataGridViewTextBoxColumn();
		Column23 = new DataGridViewTextBoxColumn();
		Column24 = new DataGridViewTextBoxColumn();
		GroupBox1 = new GroupBox();
		Button4 = new Button();
		Button3 = new Button();
		Button2 = new Button();
		Button1 = new Button();
		CmbLang = new ComboBox();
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
		DataGridView13 = new DataGridView();
		DataGridViewTextBoxColumn50 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn51 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn59 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn60 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		Column19 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		Column20 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		Column21 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		Column22 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		DataGridView10 = new DataGridView();
		DataGridViewTextBoxColumn26 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn39 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn48 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn49 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn37 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn52 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn27 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn28 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn30 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn31 = new DataGridViewTextBoxColumn();
		PrnLagnaDasa = new PrintDocument();
		Label1 = new Label();
		TableLayoutPanel1 = new TableLayoutPanel();
		TableLayoutPanel2 = new TableLayoutPanel();
		TableLayoutPanel3 = new TableLayoutPanel();
		TableLayoutPanel4 = new TableLayoutPanel();
		TableLayoutPanel6 = new TableLayoutPanel();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		Column26 = new DataGridViewTextBoxColumn();
		Column25 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)RP).BeginInit();
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((ISupportInitialize)DataGridView13).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView10).BeginInit();
		((Control)TableLayoutPanel1).SuspendLayout();
		((Control)TableLayoutPanel2).SuspendLayout();
		((Control)TableLayoutPanel3).SuspendLayout();
		((Control)TableLayoutPanel4).SuspendLayout();
		((Control)TableLayoutPanel6).SuspendLayout();
		((ISupportInitialize)DataGridView2).BeginInit();
		((Control)this).SuspendLayout();
		RP.AllowUserToAddRows = false;
		RP.AllowUserToDeleteRows = false;
		RP.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(255, 255, 128);
		RP.AlternatingRowsDefaultCellStyle = val;
		RP.BackgroundColor = SystemColors.ButtonHighlight;
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.ButtonHighlight;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = Color.FromArgb(192, 255, 255);
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		RP.ColumnHeadersDefaultCellStyle = val2;
		RP.ColumnHeadersHeight = 22;
		RP.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[16]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Sgn,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column18,
			(DataGridViewColumn)Column23,
			(DataGridViewColumn)Column24
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		val3.WrapMode = (DataGridViewTriState)2;
		RP.DefaultCellStyle = val3;
		((Control)RP).Dock = (DockStyle)5;
		RP.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView rP = RP;
		Point location = new Point(3, 91);
		((Control)rP).Location = location;
		((Control)RP).Name = "RP";
		val4.Alignment = (DataGridViewContentAlignment)16;
		val4.BackColor = Color.FromArgb(255, 192, 255);
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = Color.White;
		val4.SelectionBackColor = Color.White;
		val4.SelectionForeColor = SystemColors.ControlDarkDark;
		val4.WrapMode = (DataGridViewTriState)1;
		RP.RowHeadersDefaultCellStyle = val4;
		RP.RowHeadersVisible = false;
		RP.RowHeadersWidth = 65;
		val5.BackColor = Color.White;
		val5.ForeColor = Color.Black;
		val5.SelectionBackColor = Color.White;
		val5.SelectionForeColor = Color.Black;
		RP.RowsDefaultCellStyle = val5;
		RP.RowTemplate.DefaultCellStyle.Font = new Font("Franklin Gothic Medium", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		RP.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		RP.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		RP.RowTemplate.Height = 16;
		RP.ScrollBars = (ScrollBars)0;
		RP.SelectionMode = (DataGridViewSelectionMode)1;
		RP.ShowCellToolTips = false;
		DataGridView rP2 = RP;
		Size size = new Size(619, 434);
		((Control)rP2).Size = size;
		((Control)RP).TabIndex = 42;
		((Control)RP).TabStop = false;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column1).HeaderText = "CS";
		((DataGridViewColumn)Column1).MinimumWidth = 3;
		((DataGridViewColumn)Column1).Name = "Column1";
		Column1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column3).HeaderText = "SGN";
		((DataGridViewColumn)Column3).MinimumWidth = 4;
		((DataGridViewColumn)Column3).Name = "Column3";
		Column3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column5).HeaderText = "DSL";
		((DataGridViewColumn)Column5).MinimumWidth = 4;
		((DataGridViewColumn)Column5).Name = "Column5";
		Column5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column4).HeaderText = "BTL";
		((DataGridViewColumn)Column4).MinimumWidth = 4;
		((DataGridViewColumn)Column4).Name = "Column4";
		Column4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column6).HeaderText = "ANL";
		((DataGridViewColumn)Column6).MinimumWidth = 4;
		((DataGridViewColumn)Column6).Name = "Column6";
		Column6.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column17).HeaderText = "Pada";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 25;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		val6.Alignment = (DataGridViewContentAlignment)32;
		val6.BackColor = Color.White;
		val6.Font = new Font("Arial", 20.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((DataGridViewColumn)Column7).DefaultCellStyle = val6;
		((DataGridViewColumn)Column7).HeaderText = "Deg";
		((DataGridViewColumn)Column7).MinimumWidth = 10;
		((DataGridViewColumn)Column7).Name = "Column7";
		Column7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column7).Width = 33;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column8).HeaderText = "Plan";
		((DataGridViewColumn)Column8).MinimumWidth = 6;
		((DataGridViewColumn)Column8).Name = "Column8";
		Column8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column8).Width = 45;
		((DataGridViewColumn)Sgn).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Sgn).HeaderText = "H";
		((DataGridViewColumn)Sgn).Name = "Sgn";
		Sgn.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column10).HeaderText = "SGL";
		((DataGridViewColumn)Column10).MinimumWidth = 4;
		((DataGridViewColumn)Column10).Name = "Column10";
		Column10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column11).HeaderText = "STL";
		((DataGridViewColumn)Column11).MinimumWidth = 4;
		((DataGridViewColumn)Column11).Name = "Column11";
		Column11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column12).HeaderText = "SBL";
		((DataGridViewColumn)Column12).MinimumWidth = 4;
		((DataGridViewColumn)Column12).Name = "Column12";
		Column12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column9).HeaderText = "SSB";
		((DataGridViewColumn)Column9).Name = "Column9";
		Column9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column18).HeaderText = "Pada";
		((DataGridViewColumn)Column18).Name = "Column18";
		((DataGridViewColumn)Column18).Width = 25;
		((DataGridViewColumn)Column23).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column23).HeaderText = "Rasi";
		((DataGridViewColumn)Column23).Name = "Column23";
		((DataGridViewColumn)Column23).Width = 45;
		((DataGridViewColumn)Column24).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column24).HeaderText = "Amsa";
		((DataGridViewColumn)Column24).Name = "Column24";
		((DataGridViewColumn)Column24).Width = 45;
		((Control)GroupBox1).Controls.Add((Control)(object)Button4);
		((Control)GroupBox1).Controls.Add((Control)(object)Button3);
		((Control)GroupBox1).Controls.Add((Control)(object)Button2);
		((Control)GroupBox1).Controls.Add((Control)(object)Button1);
		((Control)GroupBox1).Controls.Add((Control)(object)CmbLang);
		GroupBox groupBox = GroupBox1;
		location = new Point(384, 3);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(232, 65);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 43;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Lang Data";
		Button button = Button4;
		location = new Point(85, 36);
		((Control)button).Location = location;
		((Control)Button4).Name = "Button4";
		Button button2 = Button4;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button4).TabIndex = 159;
		((ButtonBase)Button4).Text = "Soo Chart";
		((ButtonBase)Button4).UseVisualStyleBackColor = true;
		Button button3 = Button3;
		location = new Point(6, 38);
		((Control)button3).Location = location;
		((Control)Button3).Name = "Button3";
		Button button4 = Button3;
		size = new Size(75, 23);
		((Control)button4).Size = size;
		((Control)Button3).TabIndex = 158;
		((ButtonBase)Button3).Text = "Lagna";
		((ButtonBase)Button3).UseVisualStyleBackColor = true;
		((ButtonBase)Button2).BackColor = Color.Red;
		((Control)Button2).ForeColor = SystemColors.ButtonHighlight;
		Button button5 = Button2;
		location = new Point(161, 8);
		((Control)button5).Location = location;
		((Control)Button2).Name = "Button2";
		Button button6 = Button2;
		size = new Size(75, 29);
		((Control)button6).Size = size;
		((Control)Button2).TabIndex = 157;
		((ButtonBase)Button2).Text = "Close";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		Button button7 = Button1;
		location = new Point(82, 10);
		((Control)button7).Location = location;
		((Control)Button1).Name = "Button1";
		Button button8 = Button1;
		size = new Size(75, 25);
		((Control)button8).Size = size;
		((Control)Button1).TabIndex = 118;
		((ButtonBase)Button1).Text = "Print";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((Control)CmbLang).Enabled = false;
		((Control)CmbLang).Font = new Font("Franklin Gothic Medium", 9f);
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "English", "Tamil" });
		ComboBox cmbLang = CmbLang;
		location = new Point(8, 14);
		((Control)cmbLang).Location = location;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang2 = CmbLang;
		size = new Size(64, 24);
		((Control)cmbLang2).Size = size;
		((Control)CmbLang).TabIndex = 117;
		((Control)CmbLang).TabStop = false;
		CmbLang.Text = "Tamil";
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
		GroupBox groupBox3 = GroupBox3;
		location = new Point(3, 3);
		((Control)groupBox3).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox4 = GroupBox3;
		size = new Size(307, 70);
		((Control)groupBox4).Size = size;
		((Control)GroupBox3).TabIndex = 44;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "Cusp Data";
		txtTcMMcur.BackColor = Color.FromArgb(192, 255, 255);
		txtTcMMcur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcMMcur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcMMcur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcMMcur).FormattingEnabled = true;
		ComboBox obj = txtTcMMcur;
		location = new Point(274, 43);
		((Control)obj).Location = location;
		((Control)txtTcMMcur).Name = "txtTcMMcur";
		ComboBox obj2 = txtTcMMcur;
		size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)txtTcMMcur).TabIndex = 20;
		txtTcPMcur.BackColor = Color.FromArgb(192, 255, 255);
		txtTcPMcur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcPMcur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcPMcur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcPMcur).FormattingEnabled = true;
		ComboBox obj3 = txtTcPMcur;
		location = new Point(224, 43);
		((Control)obj3).Location = location;
		((Control)txtTcPMcur).Name = "txtTcPMcur";
		ComboBox obj4 = txtTcPMcur;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)txtTcPMcur).TabIndex = 18;
		txtTcHHcur.BackColor = Color.FromArgb(192, 255, 255);
		txtTcHHcur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcHHcur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcHHcur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcHHcur).FormattingEnabled = true;
		ComboBox obj5 = txtTcHHcur;
		location = new Point(249, 43);
		((Control)obj5).Location = location;
		((Control)txtTcHHcur).Name = "txtTcHHcur";
		ComboBox obj6 = txtTcHHcur;
		size = new Size(25, 22);
		((Control)obj6).Size = size;
		((Control)txtTcHHcur).TabIndex = 19;
		ComboBox7.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox7.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox7).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox7.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox7).FormattingEnabled = true;
		ComboBox comboBox = ComboBox7;
		location = new Point(58, 42);
		((Control)comboBox).Location = location;
		((Control)ComboBox7).Name = "ComboBox7";
		ComboBox comboBox2 = ComboBox7;
		size = new Size(25, 22);
		((Control)comboBox2).Size = size;
		((Control)ComboBox7).TabIndex = 12;
		ComboBox7.Text = "00";
		ComboBox8.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox8.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox8).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox8.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox8).FormattingEnabled = true;
		ComboBox comboBox3 = ComboBox8;
		location = new Point(170, 42);
		((Control)comboBox3).Location = location;
		((Control)ComboBox8).Name = "ComboBox8";
		ComboBox comboBox4 = ComboBox8;
		size = new Size(25, 22);
		((Control)comboBox4).Size = size;
		((Control)ComboBox8).TabIndex = 16;
		ComboBox8.Text = "00";
		txtLatNSCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatNSCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatNSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLatNSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatNSCur).FormattingEnabled = true;
		ComboBox obj7 = txtLatNSCur;
		location = new Point(83, 42);
		((Control)obj7).Location = location;
		((Control)txtLatNSCur).Name = "txtLatNSCur";
		ComboBox obj8 = txtLatNSCur;
		size = new Size(25, 22);
		((Control)obj8).Size = size;
		((Control)txtLatNSCur).TabIndex = 13;
		txtYearCur.BackColor = Color.FromArgb(192, 255, 255);
		txtYearCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtYearCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtYearCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtYearCur).FormattingEnabled = true;
		ComboBox obj9 = txtYearCur;
		location = new Point(57, 18);
		((Control)obj9).Location = location;
		((Control)txtYearCur).Name = "txtYearCur";
		ComboBox obj10 = txtYearCur;
		size = new Size(37, 22);
		((Control)obj10).Size = size;
		((Control)txtYearCur).TabIndex = 2;
		txtLatMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLatMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatMMCur).FormattingEnabled = true;
		ComboBox obj11 = txtLatMMCur;
		location = new Point(33, 42);
		((Control)obj11).Location = location;
		((Control)txtLatMMCur).Name = "txtLatMMCur";
		ComboBox obj12 = txtLatMMCur;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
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
		ComboBox obj13 = txtSSCur;
		location = new Point(165, 18);
		((Control)obj13).Location = location;
		((Control)txtSSCur).Name = "txtSSCur";
		ComboBox obj14 = txtSSCur;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)txtSSCur).TabIndex = 6;
		txtLatDDCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLatDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatDDCur).FormattingEnabled = true;
		ComboBox obj15 = txtLatDDCur;
		location = new Point(6, 42);
		((Control)obj15).Location = location;
		((Control)txtLatDDCur).Name = "txtLatDDCur";
		ComboBox obj16 = txtLatDDCur;
		size = new Size(27, 22);
		((Control)obj16).Size = size;
		((Control)txtLatDDCur).TabIndex = 10;
		txtLonEWCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonEWCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonEWCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLonEWCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonEWCur).FormattingEnabled = true;
		ComboBox obj17 = txtLonEWCur;
		location = new Point(195, 42);
		((Control)obj17).Location = location;
		((Control)txtLonEWCur).Name = "txtLonEWCur";
		ComboBox obj18 = txtLonEWCur;
		size = new Size(25, 22);
		((Control)obj18).Size = size;
		((Control)txtLonEWCur).TabIndex = 17;
		txtMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMMCur).FormattingEnabled = true;
		ComboBox obj19 = txtMMCur;
		location = new Point(140, 18);
		((Control)obj19).Location = location;
		((Control)txtMMCur).Name = "txtMMCur";
		ComboBox obj20 = txtMMCur;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)txtMMCur).TabIndex = 5;
		txtHHCur.BackColor = Color.FromArgb(192, 255, 255);
		txtHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtHHCur).FormattingEnabled = true;
		ComboBox obj21 = txtHHCur;
		location = new Point(115, 18);
		((Control)obj21).Location = location;
		((Control)txtHHCur).Name = "txtHHCur";
		ComboBox obj22 = txtHHCur;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)txtHHCur).TabIndex = 4;
		txtLonMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLonMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonMMCur).FormattingEnabled = true;
		ComboBox obj23 = txtLonMMCur;
		location = new Point(145, 42);
		((Control)obj23).Location = location;
		((Control)txtLonMMCur).Name = "txtLonMMCur";
		ComboBox obj24 = txtLonMMCur;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)txtLonMMCur).TabIndex = 15;
		txtMonthCur.BackColor = Color.FromArgb(192, 255, 255);
		txtMonthCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMonthCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtMonthCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMonthCur).FormattingEnabled = true;
		ComboBox obj25 = txtMonthCur;
		location = new Point(31, 18);
		((Control)obj25).Location = location;
		((Control)txtMonthCur).Name = "txtMonthCur";
		ComboBox obj26 = txtMonthCur;
		size = new Size(25, 22);
		((Control)obj26).Size = size;
		((Control)txtMonthCur).TabIndex = 1;
		txtDayCur.BackColor = Color.FromArgb(192, 255, 255);
		txtDayCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtDayCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtDayCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtDayCur).FormattingEnabled = true;
		ComboBox obj27 = txtDayCur;
		location = new Point(5, 18);
		((Control)obj27).Location = location;
		((Control)txtDayCur).Name = "txtDayCur";
		ComboBox obj28 = txtDayCur;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)txtDayCur).TabIndex = 0;
		txtLonDDCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtLonDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonDDCur).FormattingEnabled = true;
		ComboBox obj29 = txtLonDDCur;
		location = new Point(113, 42);
		((Control)obj29).Location = location;
		((Control)txtLonDDCur).Name = "txtLonDDCur";
		ComboBox obj30 = txtLonDDCur;
		size = new Size(32, 22);
		((Control)obj30).Size = size;
		((Control)txtLonDDCur).TabIndex = 14;
		txtTZMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZMMCur).FormattingEnabled = true;
		ComboBox obj31 = txtTZMMCur;
		location = new Point(274, 18);
		((Control)obj31).Location = location;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		ComboBox obj32 = txtTZMMCur;
		size = new Size(25, 22);
		((Control)obj32).Size = size;
		((Control)txtTZMMCur).TabIndex = 9;
		txtTZPMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZPMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZPMCur).FormattingEnabled = true;
		ComboBox obj33 = txtTZPMCur;
		location = new Point(224, 18);
		((Control)obj33).Location = location;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		ComboBox obj34 = txtTZPMCur;
		size = new Size(25, 22);
		((Control)obj34).Size = size;
		((Control)txtTZPMCur).TabIndex = 7;
		txtTZHHCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZHHCur).FormattingEnabled = true;
		ComboBox obj35 = txtTZHHCur;
		location = new Point(249, 18);
		((Control)obj35).Location = location;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		ComboBox obj36 = txtTZHHCur;
		size = new Size(25, 22);
		((Control)obj36).Size = size;
		((Control)txtTZHHCur).TabIndex = 8;
		DataGridView13.AllowUserToAddRows = false;
		DataGridView13.AllowUserToDeleteRows = false;
		DataGridView13.AllowUserToResizeRows = false;
		val7.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView13.AlternatingRowsDefaultCellStyle = val7;
		DataGridView13.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView13.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView13.ColumnHeadersHeight = 20;
		DataGridView13.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView13.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn50,
			(DataGridViewColumn)DataGridViewTextBoxColumn51,
			(DataGridViewColumn)DataGridViewTextBoxColumn59,
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn60,
			(DataGridViewColumn)DataGridViewTextBoxColumn2
		});
		val8.Alignment = (DataGridViewContentAlignment)16;
		val8.BackColor = SystemColors.Window;
		val8.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val8.ForeColor = SystemColors.ControlText;
		val8.SelectionBackColor = SystemColors.ButtonFace;
		val8.SelectionForeColor = SystemColors.Desktop;
		val8.WrapMode = (DataGridViewTriState)2;
		DataGridView13.DefaultCellStyle = val8;
		((Control)DataGridView13).Dock = (DockStyle)5;
		DataGridView13.EditMode = (DataGridViewEditMode)4;
		DataGridView13.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView13;
		location = new Point(3, 409);
		((Control)dataGridView).Location = location;
		((Control)DataGridView13).Name = "DataGridView13";
		DataGridView13.RowHeadersVisible = false;
		DataGridView13.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val9.ForeColor = Color.Black;
		val9.SelectionBackColor = Color.White;
		val9.SelectionForeColor = Color.Black;
		DataGridView13.RowsDefaultCellStyle = val9;
		DataGridView13.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView13.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView13.RowTemplate.Height = 16;
		DataGridView13.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView13.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView13.ShowCellToolTips = false;
		DataGridView dataGridView2 = DataGridView13;
		size = new Size(570, 233);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView13).TabIndex = 155;
		((Control)DataGridView13).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val10.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).DefaultCellStyle = val10;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).FillWeight = 50.76142f;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Name = "DataGridViewTextBoxColumn50";
		DataGridViewTextBoxColumn50.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn50).Width = 45;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).HeaderText = "1";
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Name = "DataGridViewTextBoxColumn51";
		DataGridViewTextBoxColumn51.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn51).Width = 19;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn59).HeaderText = "2";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Name = "DataGridViewTextBoxColumn59";
		((DataGridViewColumn)DataGridViewTextBoxColumn59).Width = 38;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).FillWeight = 99.42197f;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "3";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 38;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn60).HeaderText = "4";
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Name = "DataGridViewTextBoxColumn60";
		((DataGridViewColumn)DataGridViewTextBoxColumn60).Width = 38;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "5";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AllowUserToDeleteRows = false;
		DataGridView1.AllowUserToResizeRows = false;
		val11.BackColor = Color.FromArgb(255, 192, 255);
		DataGridView1.AlternatingRowsDefaultCellStyle = val11;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[12]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)Column19,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)Column20,
			(DataGridViewColumn)Column13,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)Column21,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)Column22,
			(DataGridViewColumn)Column15
		});
		val12.Alignment = (DataGridViewContentAlignment)16;
		val12.BackColor = SystemColors.Window;
		val12.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val12.ForeColor = SystemColors.ControlText;
		val12.SelectionBackColor = Color.White;
		val12.SelectionForeColor = SystemColors.Desktop;
		val12.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val12;
		((Control)DataGridView1).Dock = (DockStyle)5;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 192);
		DataGridView dataGridView3 = DataGridView1;
		location = new Point(3, 205);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val13.ForeColor = Color.Black;
		val13.SelectionBackColor = Color.White;
		val13.SelectionForeColor = Color.Black;
		DataGridView1.RowsDefaultCellStyle = val13;
		DataGridView1.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView1.ShowCellToolTips = false;
		DataGridView dataGridView4 = DataGridView1;
		size = new Size(570, 198);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView1).TabIndex = 154;
		((Control)DataGridView1).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val14.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).DefaultCellStyle = val14;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "PLN";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		DataGridViewTextBoxColumn3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 30;
		((DataGridViewColumn)Column19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column19).FillWeight = 71.42857f;
		((DataGridViewColumn)Column19).HeaderText = "PSig";
		((DataGridViewColumn)Column19).Name = "Column19";
		Column19.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column2).HeaderText = "Oc";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		DataGridViewTextBoxColumn4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 30;
		((DataGridViewColumn)Column20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column20).FillWeight = 71.42857f;
		((DataGridViewColumn)Column20).HeaderText = "SLSig";
		((DataGridViewColumn)Column20).Name = "Column20";
		Column20.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column13).FillWeight = 214.2857f;
		((DataGridViewColumn)Column13).HeaderText = "Oc";
		((DataGridViewColumn)Column13).Name = "Column13";
		Column13.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column13).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		DataGridViewTextBoxColumn5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 30;
		((DataGridViewColumn)Column21).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column21).FillWeight = 71.42857f;
		((DataGridViewColumn)Column21).HeaderText = "SBSig";
		((DataGridViewColumn)Column21).Name = "Column21";
		Column21.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column14).HeaderText = "Oc";
		((DataGridViewColumn)Column14).Name = "Column14";
		Column14.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column14).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		DataGridViewTextBoxColumn6.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 30;
		((DataGridViewColumn)Column22).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column22).FillWeight = 71.42857f;
		((DataGridViewColumn)Column22).HeaderText = "SSSig";
		((DataGridViewColumn)Column22).Name = "Column22";
		Column22.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column15).HeaderText = "Oc";
		((DataGridViewColumn)Column15).Name = "Column15";
		Column15.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column15).Width = 20;
		DataGridView10.AllowUserToAddRows = false;
		DataGridView10.AllowUserToDeleteRows = false;
		DataGridView10.AllowUserToResizeRows = false;
		DataGridView10.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView10.BackgroundColor = SystemColors.ButtonHighlight;
		val15.Alignment = (DataGridViewContentAlignment)16;
		val15.BackColor = SystemColors.Control;
		val15.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val15.ForeColor = SystemColors.WindowText;
		val15.SelectionBackColor = SystemColors.Highlight;
		val15.SelectionForeColor = SystemColors.HighlightText;
		val15.WrapMode = (DataGridViewTriState)1;
		DataGridView10.ColumnHeadersDefaultCellStyle = val15;
		DataGridView10.ColumnHeadersHeight = 20;
		DataGridView10.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn26,
			(DataGridViewColumn)DataGridViewTextBoxColumn39,
			(DataGridViewColumn)DataGridViewTextBoxColumn48,
			(DataGridViewColumn)DataGridViewTextBoxColumn49,
			(DataGridViewColumn)Column16,
			(DataGridViewColumn)DataGridViewTextBoxColumn37,
			(DataGridViewColumn)DataGridViewTextBoxColumn52,
			(DataGridViewColumn)DataGridViewTextBoxColumn27,
			(DataGridViewColumn)DataGridViewTextBoxColumn28,
			(DataGridViewColumn)DataGridViewTextBoxColumn30,
			(DataGridViewColumn)DataGridViewTextBoxColumn31
		});
		val16.Alignment = (DataGridViewContentAlignment)16;
		val16.BackColor = SystemColors.Window;
		val16.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val16.ForeColor = SystemColors.ControlText;
		val16.SelectionBackColor = SystemColors.Highlight;
		val16.SelectionForeColor = SystemColors.HighlightText;
		val16.WrapMode = (DataGridViewTriState)2;
		DataGridView10.DefaultCellStyle = val16;
		((Control)DataGridView10).Dock = (DockStyle)5;
		DataGridView10.EditMode = (DataGridViewEditMode)4;
		DataGridView10.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView10;
		location = new Point(3, 3);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView10).Name = "DataGridView10";
		val17.Alignment = (DataGridViewContentAlignment)16;
		val17.BackColor = SystemColors.Control;
		val17.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val17.ForeColor = SystemColors.WindowText;
		val17.SelectionBackColor = SystemColors.Highlight;
		val17.SelectionForeColor = SystemColors.HighlightText;
		val17.WrapMode = (DataGridViewTriState)1;
		DataGridView10.RowHeadersDefaultCellStyle = val17;
		DataGridView10.RowHeadersVisible = false;
		DataGridView10.RowHeadersWidth = 38;
		val18.Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val18.ForeColor = Color.FromArgb(0, 0, 192);
		val18.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val18.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView10.RowsDefaultCellStyle = val18;
		DataGridView10.RowTemplate.Height = 16;
		DataGridView10.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView10.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView6 = DataGridView10;
		size = new Size(570, 196);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView10).TabIndex = 156;
		((Control)DataGridView10).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn26).HeaderText = "#";
		((DataGridViewColumn)DataGridViewTextBoxColumn26).Name = "DataGridViewTextBoxColumn26";
		((DataGridViewColumn)DataGridViewTextBoxColumn26).Width = 27;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val19.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn39).DefaultCellStyle = val19;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).HeaderText = "Das";
		((DataGridViewColumn)DataGridViewTextBoxColumn39).Name = "DataGridViewTextBoxColumn39";
		DataGridViewTextBoxColumn39.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn39).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val20.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn48).DefaultCellStyle = val20;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Name = "DataGridViewTextBoxColumn48";
		DataGridViewTextBoxColumn48.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn48).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val21.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn49).DefaultCellStyle = val21;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).HeaderText = "And";
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Name = "DataGridViewTextBoxColumn49";
		DataGridViewTextBoxColumn49.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn49).Width = 35;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column16).HeaderText = "Soo";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)Column16).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val22.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn37).DefaultCellStyle = val22;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).HeaderText = "Dasa - in Years";
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Name = "DataGridViewTextBoxColumn37";
		DataGridViewTextBoxColumn37.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn37).Width = 90;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).HeaderText = "Dasa - In Days";
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Name = "DataGridViewTextBoxColumn52";
		DataGridViewTextBoxColumn52.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn52).Width = 150;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val23.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn27).DefaultCellStyle = val23;
		((DataGridViewColumn)DataGridViewTextBoxColumn27).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn27).Name = "DataGridViewTextBoxColumn27";
		((DataGridViewColumn)DataGridViewTextBoxColumn27).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val24.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn28).DefaultCellStyle = val24;
		((DataGridViewColumn)DataGridViewTextBoxColumn28).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn28).Name = "DataGridViewTextBoxColumn28";
		((DataGridViewColumn)DataGridViewTextBoxColumn28).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val25.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn30).DefaultCellStyle = val25;
		((DataGridViewColumn)DataGridViewTextBoxColumn30).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn30).Name = "DataGridViewTextBoxColumn30";
		((DataGridViewColumn)DataGridViewTextBoxColumn30).Width = 35;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val26.BackColor = Color.FromArgb(255, 224, 192);
		((DataGridViewColumn)DataGridViewTextBoxColumn31).DefaultCellStyle = val26;
		((DataGridViewColumn)DataGridViewTextBoxColumn31).HeaderText = "SSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn31).Name = "DataGridViewTextBoxColumn31";
		((DataGridViewColumn)DataGridViewTextBoxColumn31).Width = 35;
		Label1.AutoSize = true;
		Label label = Label1;
		location = new Point(482, 0);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(39, 13);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 158;
		Label1.Text = "Label1";
		((Control)Label1).Visible = false;
		TableLayoutPanel1.ColumnCount = 2;
		TableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)2, 52.01979f));
		TableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)2, 47.98021f));
		TableLayoutPanel1.Controls.Add((Control)(object)TableLayoutPanel2, 1, 0);
		TableLayoutPanel1.Controls.Add((Control)(object)TableLayoutPanel3, 0, 0);
		((Control)TableLayoutPanel1).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel = TableLayoutPanel1;
		location = new Point(0, 0);
		((Control)tableLayoutPanel).Location = location;
		((Control)TableLayoutPanel1).Name = "TableLayoutPanel1";
		TableLayoutPanel1.RowCount = 1;
		TableLayoutPanel1.RowStyles.Add(new RowStyle((SizeType)2, 21f));
		TableLayoutPanel tableLayoutPanel2 = TableLayoutPanel1;
		size = new Size(1213, 694);
		((Control)tableLayoutPanel2).Size = size;
		((Control)TableLayoutPanel1).TabIndex = 159;
		TableLayoutPanel2.ColumnCount = 1;
		TableLayoutPanel2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView10, 0, 0);
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView1, 0, 1);
		TableLayoutPanel2.Controls.Add((Control)(object)DataGridView13, 0, 2);
		((Control)TableLayoutPanel2).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel3 = TableLayoutPanel2;
		location = new Point(634, 3);
		((Control)tableLayoutPanel3).Location = location;
		((Control)TableLayoutPanel2).Name = "TableLayoutPanel2";
		TableLayoutPanel2.RowCount = 4;
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)1, 204f));
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)1, 239f));
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)1, 43f));
		TableLayoutPanel tableLayoutPanel4 = TableLayoutPanel2;
		size = new Size(576, 688);
		((Control)tableLayoutPanel4).Size = size;
		((Control)TableLayoutPanel2).TabIndex = 0;
		TableLayoutPanel3.ColumnCount = 1;
		TableLayoutPanel3.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel3.Controls.Add((Control)(object)RP, 0, 1);
		TableLayoutPanel3.Controls.Add((Control)(object)TableLayoutPanel4, 0, 0);
		TableLayoutPanel3.Controls.Add((Control)(object)TableLayoutPanel6, 0, 2);
		((Control)TableLayoutPanel3).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel5 = TableLayoutPanel3;
		location = new Point(3, 3);
		((Control)tableLayoutPanel5).Location = location;
		((Control)TableLayoutPanel3).Name = "TableLayoutPanel3";
		TableLayoutPanel3.RowCount = 4;
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)2, 16.6998f));
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)2, 83.3002f));
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)1, 122f));
		TableLayoutPanel3.RowStyles.Add(new RowStyle((SizeType)1, 37f));
		TableLayoutPanel tableLayoutPanel6 = TableLayoutPanel3;
		size = new Size(625, 688);
		((Control)tableLayoutPanel6).Size = size;
		((Control)TableLayoutPanel3).TabIndex = 1;
		TableLayoutPanel4.ColumnCount = 2;
		TableLayoutPanel4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 61.64384f));
		TableLayoutPanel4.ColumnStyles.Add(new ColumnStyle((SizeType)2, 38.35616f));
		TableLayoutPanel4.Controls.Add((Control)(object)GroupBox3, 0, 0);
		TableLayoutPanel4.Controls.Add((Control)(object)GroupBox1, 1, 0);
		((Control)TableLayoutPanel4).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel7 = TableLayoutPanel4;
		location = new Point(3, 3);
		((Control)tableLayoutPanel7).Location = location;
		((Control)TableLayoutPanel4).Name = "TableLayoutPanel4";
		TableLayoutPanel4.RowCount = 1;
		TableLayoutPanel4.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel tableLayoutPanel8 = TableLayoutPanel4;
		size = new Size(619, 82);
		((Control)tableLayoutPanel8).Size = size;
		((Control)TableLayoutPanel4).TabIndex = 158;
		TableLayoutPanel6.ColumnCount = 2;
		TableLayoutPanel6.ColumnStyles.Add(new ColumnStyle((SizeType)2, 77.38287f));
		TableLayoutPanel6.ColumnStyles.Add(new ColumnStyle((SizeType)2, 22.61712f));
		TableLayoutPanel6.Controls.Add((Control)(object)DataGridView2, 0, 0);
		TableLayoutPanel6.Controls.Add((Control)(object)Label1, 1, 0);
		((Control)TableLayoutPanel6).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel9 = TableLayoutPanel6;
		location = new Point(3, 531);
		((Control)tableLayoutPanel9).Location = location;
		((Control)TableLayoutPanel6).Name = "TableLayoutPanel6";
		TableLayoutPanel6.RowCount = 1;
		TableLayoutPanel6.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel tableLayoutPanel10 = TableLayoutPanel6;
		size = new Size(619, 116);
		((Control)tableLayoutPanel10).Size = size;
		((Control)TableLayoutPanel6).TabIndex = 159;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.AllowUserToDeleteRows = false;
		val27.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView2.AlternatingRowsDefaultCellStyle = val27;
		DataGridView2.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)6;
		DataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView2.ColumnHeadersHeight = 20;
		DataGridView2.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[4]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)Column26,
			(DataGridViewColumn)Column25
		});
		val28.Alignment = (DataGridViewContentAlignment)16;
		val28.BackColor = SystemColors.Window;
		val28.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val28.ForeColor = SystemColors.ControlText;
		val28.SelectionBackColor = SystemColors.ButtonFace;
		val28.SelectionForeColor = SystemColors.Desktop;
		val28.WrapMode = (DataGridViewTriState)2;
		DataGridView2.DefaultCellStyle = val28;
		DataGridView2.EditMode = (DataGridViewEditMode)4;
		DataGridView2.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView7 = DataGridView2;
		location = new Point(3, 3);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val29.ForeColor = Color.Black;
		val29.SelectionBackColor = Color.White;
		val29.SelectionForeColor = Color.Black;
		DataGridView2.RowsDefaultCellStyle = val29;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView2.RowTemplate.Height = 16;
		DataGridView2.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView2.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView2.ShowCellToolTips = false;
		DataGridView dataGridView8 = DataGridView2;
		size = new Size(472, 110);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView2).TabIndex = 161;
		((Control)DataGridView2).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val30.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val30;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).FillWeight = 50.76142f;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 45;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Cuspal Sig";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 63;
		((DataGridViewColumn)Column26).HeaderText = "Cusp Star";
		((DataGridViewColumn)Column26).Name = "Column26";
		((DataGridViewColumn)Column26).Width = 78;
		((DataGridViewColumn)Column25).HeaderText = "Planet Con";
		((DataGridViewColumn)Column25).Name = "Column25";
		((DataGridViewColumn)Column25).Width = 84;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1213, 694);
		((Form)this).ClientSize = size;
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)TableLayoutPanel1);
		((Control)this).Name = "FrmLagna_dasa_Change";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Lagna Dasa Change";
		((ISupportInitialize)RP).EndInit();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((ISupportInitialize)DataGridView13).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView10).EndInit();
		((Control)TableLayoutPanel1).ResumeLayout(false);
		((Control)TableLayoutPanel2).ResumeLayout(false);
		((Control)TableLayoutPanel3).ResumeLayout(false);
		((Control)TableLayoutPanel4).ResumeLayout(false);
		((Control)TableLayoutPanel6).ResumeLayout(false);
		((Control)TableLayoutPanel6).PerformLayout();
		((ISupportInitialize)DataGridView2).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void FrmLagna_dasa_Change_Load(object sender, EventArgs e)
	{
		SubSubChange();
		CurrentDBA();
		Dgv_PadaConnection();
	}

	private void Dgv_PadaConnection()
	{
		DataGridView2.Rows.Clear();
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				string text = CuspPadaConnection(num + 1);
				string text2 = CuspPadaStarConnection(num + 1);
				string text3 = PlanetPadaConnection(num + 1);
				DataGridView2.Rows.Add(new object[4]
				{
					Conversions.ToString(num + 1),
					text,
					text2,
					text3
				});
				num++;
				num2 = num;
				num3 = 3;
			}
			while (num2 <= num3);
		}
	}

	private string CuspPadaConnection(int PadaInt)
	{
		string text = "";
		int num = 0;
		checked
		{
			int num3;
			int num4;
			do
			{
				int num2 = ModFunc.kp_StarPada(hCusCur[num]);
				if (PadaInt == num2)
				{
					text = text + Conversions.ToString(num + 1) + modGlobal.cammasign;
				}
				num++;
				num3 = num;
				num4 = 11;
			}
			while (num3 <= num4);
			return text;
		}
	}

	private string CuspPadaStarConnection(int PadaInt)
	{
		string text = "";
		int num = 0;
		int num3;
		int num4;
		do
		{
			int num2 = ModFunc.kp_StarPada(hCusCur[num]);
			if (PadaInt == num2)
			{
				text = text + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num], isDasa: false), 0.0) + modGlobal.cammasign;
			}
			num = checked(num + 1);
			num3 = num;
			num4 = 11;
		}
		while (num3 <= num4);
		return text;
	}

	private string PlanetPadaConnection(int PadaInt)
	{
		string text = "";
		int num = 0;
		int num3;
		int num4;
		do
		{
			int num2 = ModFunc.kp_StarPada(pPosCur[num]);
			if (PadaInt == num2)
			{
				text = text + ModFunc.kp_PlanetName(num, 0.0) + modGlobal.cammasign;
			}
			num = checked(num + 1);
			num3 = num;
			num4 = 8;
		}
		while (num3 <= num4);
		return text;
	}

	public void LoadSooTable(clientData clientdata, bool front)
	{
		txtDayCur.Text = Conversions.ToString(clientdata.bdate);
		txtMonthCur.Text = Conversions.ToString(clientdata.bmonth);
		txtYearCur.Text = Conversions.ToString(clientdata.byear);
		txtHHCur.Text = Conversions.ToString(clientdata.bhour);
		txtMMCur.Text = Conversions.ToString(clientdata.bminute);
		txtSSCur.Text = Conversions.ToString(clientdata.bsecond);
		txtTZPMCur.Text = Conversions.ToString(clientdata.bTzPM);
		txtTZHHCur.Text = Conversions.ToString(clientdata.bTzhour);
		txtTZMMCur.Text = Conversions.ToString(clientdata.bTzminute);
		txtTcPMcur.Text = Conversions.ToString(clientdata.bTCPM);
		txtTcHHcur.Text = Conversions.ToString(clientdata.bTChour);
		txtTcMMcur.Text = Conversions.ToString(clientdata.bTCminute);
		txtLonDDCur.Text = Conversions.ToString(clientdata.blonDeg);
		txtLonMMCur.Text = Conversions.ToString(clientdata.blonmin);
		txtLonEWCur.Text = clientdata.blonEW;
		txtLatDDCur.Text = Conversions.ToString(clientdata.blatDeg);
		txtLatMMCur.Text = Conversions.ToString(clientdata.bLatmin);
		txtLatNSCur.Text = clientdata.blatNS;
		CmbLang.Text = MyProject.Forms.frmClientInput.CmbLang.Text;
		if (front)
		{
			frontflg = true;
		}
		else
		{
			frontflg = false;
		}
		A00_calcCurrent();
		C02_RulPlanets();
		A06_calcSig();
		load_conv_sig();
		A07_calc4StepSig();
		PlanetSignificator();
		LoadSigData();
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
		isGeo = true;
		isTru = true;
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
		if (isGeo)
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
		int num18 = 0;
		checked
		{
			int num19 = DataGridView10.RowCount - 1;
			int num20 = 0;
			while (true)
			{
				int num21 = num20;
				int num22 = num19;
				if (num21 > num22)
				{
					break;
				}
				Color backColor = DataGridView10.RowsDefaultCellStyle.BackColor;
				if (backColor == Color.Yellow)
				{
					num18 = num20;
				}
				num20++;
			}
			int num23 = (frontflg ? num18 : DataGridView10.CurrentCell.RowIndex);
			double tjd_ut = subsubTime[num23 + 1];
			Label1.Text = ModFunc.kp_RevJdayWithTime(tjd_ut);
			double num24 = ModFunc.KB_Ayanamsa(num17);
			double[] array = new double[13];
			double[] array2 = new double[12];
			double[] array3 = new double[10];
			if (MyProject.Forms.FrmMain.isHorary)
			{
				double firstCusNir = ModFunc.kp_Sub249Hor(MyProject.Forms.FrmMain.sNo249Hor);
				array = MyProject.Forms.FrmMain.kp_Horar(num17, firstCusNir, num13, num24);
			}
			else
			{
				long num25 = Module1.swe_houses(num17, num13, num14, 80, ref array[0], ref array3[0]);
			}
			byte b = 0;
			byte num26;
			byte b2;
			do
			{
				array2[b] = ModHpFunc.hp_Rnd0To360v(array[b + 1] - num24);
				b = (byte)unchecked((uint)(b + 1));
				num26 = b;
				b2 = 11;
			}
			while (unchecked((uint)num26 <= (uint)b2));
			byte b3 = 0;
			byte num27;
			do
			{
				hCusCur[b3] = array2[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num27 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num27 <= (uint)b2));
			double[] array4 = new double[12];
			double[] array5 = new double[12];
			double[] array6 = new double[6];
			string serr = Conversions.ToString(0);
			plntFlg = 320L;
			long num28 = Module1.swe_calc_ut(tjd_ut, 0, (int)plntFlg, ref array6[0], ref serr);
			array4[0] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[0] = array6[3];
			num28 = Module1.swe_calc_ut(tjd_ut, 1, (int)plntFlg, ref array6[0], ref serr);
			array4[1] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[1] = array6[3];
			num28 = Module1.swe_calc_ut_d(ref tjd_ut, 4, (int)plntFlg, ref array6[0], ref serr);
			array4[2] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[2] = array6[3];
			num28 = Module1.swe_calc_ut(tjd_ut, 2, (int)plntFlg, ref array6[0], ref serr);
			array4[3] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[3] = array6[3];
			num28 = Module1.swe_calc_ut(tjd_ut, 5, (int)plntFlg, ref array6[0], ref serr);
			array4[4] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[4] = array6[3];
			num28 = Module1.swe_calc_ut(tjd_ut, 3, (int)plntFlg, ref array6[0], ref serr);
			array4[5] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[5] = array6[3];
			num28 = Module1.swe_calc_ut(tjd_ut, 6, (int)plntFlg, ref array6[0], ref serr);
			array4[6] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[6] = array6[3];
			if (!isTru)
			{
				num28 = Module1.swe_calc_ut(tjd_ut, 10, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
				array5[7] = array6[3] * -1.0;
			}
			else
			{
				num28 = Module1.swe_calc_ut(tjd_ut, 11, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
				array5[7] = array6[3] * -1.0;
			}
			array4[8] = array4[7] + 180.0;
			if (array4[8] >= 360.0)
			{
				array4[8] -= 360.0;
			}
			array5[8] = 10.0;
			num28 = Module1.swe_calc_ut(tjd_ut, 7, (int)plntFlg, ref array6[0], ref serr);
			array4[9] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
			array5[9] = array6[3];
			num28 = Module1.swe_calc_ut(tjd_ut, 8, (int)plntFlg, ref array6[0], ref serr);
			array4[10] = ModHpFunc.hp_Rnd0To360v(array6[0] - num24);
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
			byte num29;
			do
			{
				pPosCur[b4] = array4[b4];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num29 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num29 <= (uint)b2));
			byte b5 = 0;
			byte num30;
			do
			{
				isReCur[b5] = array5[b5];
				b5 = (byte)unchecked((uint)(b5 + 1));
				num30 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num30 <= (uint)b2));
			double[] array7 = new double[3] { num14, num13, 0.0 };
			double[] array8 = new double[3];
			string serr2 = Conversions.ToString(0);
			string starname = null;
			long num31 = Module1.swe_rise_trans(num17, 0, ref starname, 0, 1, ref array7[0], 0.0, 0.0, ref array8[0], ref serr2);
			double tjd = array8[0] + num12 / 24.0;
			long num32 = default(long);
			int iYear2 = (int)num32;
			long num33 = default(long);
			int iMonth2 = (int)num33;
			long num34 = default(long);
			int iDay2 = (int)num34;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear2, ref iMonth2, ref iDay2, ref ihour);
			num34 = iDay2;
			num33 = iMonth2;
			num32 = iYear2;
			int num35 = Module1.swe_day_of_week(num16);
			if (ihour <= num10)
			{
				int num36 = Module1.swe_day_of_week(num16);
			}
			else
			{
				int num36 = Module1.swe_day_of_week(num16 - 1.0);
			}
			byte b6 = 0;
			byte num37;
			do
			{
				hcuspi[b6 + 1] = hCusCur[b6];
				hCusp[b6 + 1] = hCusCur[b6];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num37 = b6;
				b2 = 11;
			}
			while (unchecked((uint)num37 <= (uint)b2));
			byte b7 = 0;
			byte num38;
			do
			{
				incHouse[b7] = kp_IncludedHouse(pPosCur[b7]);
				b7 = (byte)unchecked((uint)(b7 + 1));
				num38 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num38 <= (uint)b2));
		}
	}

	private void C02_RulPlanets()
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		}
		else
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
		}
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
			RP.Rows.Clear();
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
						RP.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num7],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num7], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num7], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: true)))),
							Conversions.ToString(ModFunc.kp_StarPada(hCusCur[num7])),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num6]))
						});
					}
					else
					{
						num7 -= 12;
						RP.Rows.Add(new object[16]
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
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num7], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num7], isSubSub: true)), 0.0),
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
						RP.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num10],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num10], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num10], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: true)))),
							Conversions.ToString(ModFunc.kp_StarPada(hCusCur[num10])),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num6]))
						});
					}
					else
					{
						num10 -= 12;
						RP.Rows.Add(new object[16]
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
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num10], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num10], isSubSub: true)), 0.0),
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

	private void A06_calcSig()
	{
		checked
		{
			Array.Clear(conSig0, 0, conSig0.Length - 1);
			string[] array = new string[12];
			int[] array2 = new int[12];
			byte b = 0;
			byte num;
			byte b2;
			do
			{
				array2[b] = ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[b], isSubSub: false));
				array[b] = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[b], isSubSub: false)), 0.0);
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
			while (unchecked((uint)num <= (uint)b2));
			byte b3 = 0;
			byte num2;
			do
			{
				conSig0[b3] = array[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num2 <= (uint)b2));
			Array.Clear(conSig1, 0, conSig1.Length - 1);
			Array.Clear(conSig4, 0, conSig4.Length - 1);
			string[] array3 = new string[12];
			int[] array4 = new int[12];
			byte b4 = 0;
			byte num3;
			do
			{
				array4[b4] = ModFunc.kp_StarLordInt(pPosCur[b4], isDasa: false);
				b4 = (byte)unchecked((uint)(b4 + 1));
				num3 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num3 <= (uint)b2));
			byte b5 = 0;
			byte num5;
			do
			{
				byte b6 = 0;
				byte num4;
				do
				{
					if (array2[b5] == array4[b6])
					{
						array3[b5] = array3[b5] + modGlobal.planetName1Tr[b6] + " ";
					}
					b6 = (byte)unchecked((uint)(b6 + 1));
					num4 = b6;
					b2 = 8;
				}
				while (unchecked((uint)num4 <= (uint)b2));
				b5 = (byte)unchecked((uint)(b5 + 1));
				num5 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			string[] array5 = new string[12];
			int[] array6 = new int[12];
			b4 = 0;
			byte num6;
			do
			{
				array6[b4] = ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[b4], isSubSub: false));
				b4 = (byte)unchecked((uint)(b4 + 1));
				num6 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num6 <= (uint)b2));
			b5 = 0;
			byte num8;
			do
			{
				byte b6 = 0;
				byte num7;
				do
				{
					if (array2[b5] == array6[b6])
					{
						array5[b5] = array5[b5] + modGlobal.planetName1Tr[b6] + " ";
					}
					b6 = (byte)unchecked((uint)(b6 + 1));
					num7 = b6;
					b2 = 8;
				}
				while (unchecked((uint)num7 <= (uint)b2));
				b5 = (byte)unchecked((uint)(b5 + 1));
				num8 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num8 <= (uint)b2));
			byte b7 = 0;
			byte num9;
			do
			{
				conSig1[b7] = array3[b7];
				b7 = (byte)unchecked((uint)(b7 + 1));
				num9 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num9 <= (uint)b2));
			b7 = 0;
			byte num10;
			do
			{
				conSig4[b7] = array5[b7];
				b7 = (byte)unchecked((uint)(b7 + 1));
				num10 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num10 <= (uint)b2));
			Array.Clear(conSig2, 0, conSig2.Length - 1);
			string[] array7 = new string[12];
			int[] array8 = new int[12];
			byte b8 = 0;
			byte num11;
			do
			{
				array8[b8] = kp_IncludedHouse(pPosCur[b8]) - 1;
				b8 = (byte)unchecked((uint)(b8 + 1));
				num11 = b8;
				b2 = 11;
			}
			while (unchecked((uint)num11 <= (uint)b2));
			byte b9 = 0;
			byte num13;
			do
			{
				byte b10 = 0;
				byte num12;
				do
				{
					if (array8[b10] == b9)
					{
						array7[b9] = array7[b9] + modGlobal.planetName1Tr[b10] + " ";
					}
					b10 = (byte)unchecked((uint)(b10 + 1));
					num12 = b10;
					b2 = 8;
				}
				while (unchecked((uint)num12 <= (uint)b2));
				b9 = (byte)unchecked((uint)(b9 + 1));
				num13 = b9;
				b2 = 11;
			}
			while (unchecked((uint)num13 <= (uint)b2));
			byte b11 = 0;
			byte num14;
			do
			{
				conSig2[b11] = array7[b11];
				b11 = (byte)unchecked((uint)(b11 + 1));
				num14 = b11;
				b2 = 11;
			}
			while (unchecked((uint)num14 <= (uint)b2));
			Array.Clear(conSig3, 0, conSig3.Length - 1);
			string[] array9 = new string[12];
			byte b12 = 0;
			byte num18;
			do
			{
				string[] array10 = Strings.Split(array7[b12], " ", -1, (CompareMethod)0);
				byte b13 = 0;
				byte num17;
				do
				{
					if (Information.UBound((Array)array10, 1) > 0)
					{
						byte num15 = (byte)Information.LBound((Array)array10, 1);
						byte b14 = (byte)Information.UBound((Array)array10, 1);
						byte b15 = num15;
						while (true)
						{
							byte num16 = b15;
							b2 = b14;
							if (unchecked((uint)num16 > (uint)b2))
							{
								break;
							}
							if (Operators.CompareString(modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(pPosCur[b13], isDasa: false)], array10[b15], false) == 0)
							{
								array9[b12] = array9[b12] + modGlobal.planetName1Tr[b13] + " ";
							}
							b15 = (byte)unchecked((uint)(b15 + 1));
						}
					}
					b13 = (byte)unchecked((uint)(b13 + 1));
					num17 = b13;
					b2 = 8;
				}
				while (unchecked((uint)num17 <= (uint)b2));
				b12 = (byte)unchecked((uint)(b12 + 1));
				num18 = b12;
				b2 = 11;
			}
			while (unchecked((uint)num18 <= (uint)b2));
			byte b16 = 0;
			byte num19;
			do
			{
				conSig3[b16] = array9[b16];
				b16 = (byte)unchecked((uint)(b16 + 1));
				num19 = b16;
				b2 = 11;
			}
			while (unchecked((uint)num19 <= (uint)b2));
			Array.Clear(plntWSig, 0, plntWSig.Length - 1);
			string[] array11 = new string[12];
			string[] array12 = new string[12];
			byte b17 = 0;
			byte num20;
			do
			{
				array12[b17] = array9[b17] + array7[b17] + array3[b17] + array[b17];
				b17 = (byte)unchecked((uint)(b17 + 1));
				num20 = b17;
				b2 = 11;
			}
			while (unchecked((uint)num20 <= (uint)b2));
			byte b18 = 0;
			byte num24;
			do
			{
				string[] array13 = Strings.Split(array12[b18], " ", -1, (CompareMethod)0);
				byte b19 = 0;
				byte num23;
				do
				{
					byte num21 = (byte)Information.LBound((Array)array13, 1);
					byte b20 = (byte)Information.UBound((Array)array13, 1);
					byte b21 = num21;
					while (true)
					{
						byte num22 = b21;
						b2 = b20;
						if (unchecked((uint)num22 > (uint)b2))
						{
							break;
						}
						if (Operators.CompareString(modGlobal.planetName1Tr[b19], array13[b21], false) == 0)
						{
							array11[b19] = array11[b19] + Conversions.ToString(b18 + 1) + " ";
						}
						b21 = (byte)unchecked((uint)(b21 + 1));
					}
					b19 = (byte)unchecked((uint)(b19 + 1));
					num23 = b19;
					b2 = 11;
				}
				while (unchecked((uint)num23 <= (uint)b2));
				b18 = (byte)unchecked((uint)(b18 + 1));
				num24 = b18;
				b2 = 11;
			}
			while (unchecked((uint)num24 <= (uint)b2));
			byte b22 = 0;
			byte num25;
			do
			{
				plntWSig[b22] = array11[b22];
				b22 = (byte)unchecked((uint)(b22 + 1));
				num25 = b22;
				b2 = 11;
			}
			while (unchecked((uint)num25 <= (uint)b2));
		}
	}

	private void load_conv_sig()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			DataGridView13.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			DataGridView13.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
		}
		DataGridView13.Rows.Clear();
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			checked
			{
				DataGridView13.Rows.Add(new object[6]
				{
					Strings.Format((object)(b + 1), "00"),
					conSig0[b],
					conSig1[b],
					conSig4[b],
					conSig2[b],
					conSig3[b]
				});
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
		}
		while ((uint)num <= (uint)b2);
	}

	private void LoadSigData()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
		}
		DataGridView1.Rows.Clear();
		int num = 0;
		int num2;
		int num3;
		do
		{
			DataGridView1.Rows.Add(new object[12]
			{
				ModFunc.kp_PlanetName(num, 0.0),
				cupSubSign[num],
				incHouse[num],
				StarLord[num],
				StarLordSign[num],
				StarOc[num],
				subLord[num],
				subLordSign[num],
				SubOc[num],
				subsubLord[num],
				subsubLordSign[num],
				SubsubOc[num]
			});
			num = checked(num + 1);
			num2 = num;
			num3 = 8;
		}
		while (num2 <= num3);
	}

	private void A07_calc4StepSig()
	{
		byte b = 0;
		checked
		{
			byte num2;
			byte b3;
			do
			{
				byte b2 = 0;
				byte num;
				do
				{
					if (b == ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[b2], isSubSub: false)))
					{
						ownBhava[b] = ownBhava[b] + Conversions.ToString(b2 + 1) + " ";
					}
					b2 = (byte)unchecked((uint)(b2 + 1));
					num = b2;
					b3 = 11;
				}
				while (unchecked((uint)num <= (uint)b3));
				b = (byte)unchecked((uint)(b + 1));
				num2 = b;
				b3 = 8;
			}
			while (unchecked((uint)num2 <= (uint)b3));
			Array.Clear(posBhava, 0, posBhava.Length - 1);
			byte b4 = 0;
			byte num3;
			do
			{
				posBhava[b4] = kp_IncludedHouse(pPosCur[modGlobal.planet2Int[b4]]);
				b4 = (byte)unchecked((uint)(b4 + 1));
				num3 = b4;
				b3 = 8;
			}
			while (unchecked((uint)num3 <= (uint)b3));
			Array.Clear(stLords, 0, stLords.Length - 1);
			Array.Clear(stLordsOwn, 0, stLordsOwn.Length - 1);
			Array.Clear(stLordsPos, 0, stLordsPos.Length - 1);
			byte b5 = 0;
			byte num4;
			do
			{
				stLords[b5] = ModFunc.kp_StarLordInt(pPosCur[modGlobal.planet2Int[b5]], isDasa: true);
				b5 = (byte)unchecked((uint)(b5 + 1));
				num4 = b5;
				b3 = 8;
			}
			while (unchecked((uint)num4 <= (uint)b3));
			byte b6 = 0;
			byte num5;
			do
			{
				stLordsOwn[b6] = ownBhava[stLords[b6]];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num5 = b6;
				b3 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b3));
			byte b7 = 0;
			byte num6;
			do
			{
				stLordsPos[b7] = posBhava[stLords[b7]];
				b7 = (byte)unchecked((uint)(b7 + 1));
				num6 = b7;
				b3 = 8;
			}
			while (unchecked((uint)num6 <= (uint)b3));
			Array.Clear(sbLords, 0, sbLords.Length - 1);
			Array.Clear(sbLordsOwn, 0, sbLordsOwn.Length - 1);
			Array.Clear(sbLordsPos, 0, stLordsPos.Length - 1);
			byte b8 = 0;
			byte num7;
			do
			{
				sbLords[b8] = ModFunc.kp_SubLord(pPosCur[modGlobal.planet2Int[b8]], isSubSub: false);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num7 = b8;
				b3 = 8;
			}
			while (unchecked((uint)num7 <= (uint)b3));
			byte b9 = 0;
			byte num8;
			do
			{
				sbLordsOwn[b9] = ownBhava[sbLords[b9]];
				b9 = (byte)unchecked((uint)(b9 + 1));
				num8 = b9;
				b3 = 8;
			}
			while (unchecked((uint)num8 <= (uint)b3));
			byte b10 = 0;
			byte num9;
			do
			{
				sbLordsPos[b10] = posBhava[sbLords[b10]];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num9 = b10;
				b3 = 8;
			}
			while (unchecked((uint)num9 <= (uint)b3));
			Array.Clear(stSbLords, 0, stSbLords.Length - 1);
			Array.Clear(stSbLordsOwn, 0, stSbLordsOwn.Length - 1);
			Array.Clear(stSbLordsPos, 0, stSbLordsPos.Length - 1);
			byte b11 = 0;
			byte num10;
			do
			{
				stSbLords[b11] = stLords[sbLords[b11]];
				b11 = (byte)unchecked((uint)(b11 + 1));
				num10 = b11;
				b3 = 8;
			}
			while (unchecked((uint)num10 <= (uint)b3));
			byte b12 = 0;
			byte num11;
			do
			{
				stSbLordsOwn[b12] = ownBhava[stSbLords[b12]];
				b12 = (byte)unchecked((uint)(b12 + 1));
				num11 = b12;
				b3 = 8;
			}
			while (unchecked((uint)num11 <= (uint)b3));
			byte b13 = 0;
			byte num12;
			do
			{
				stSbLordsPos[b13] = posBhava[stSbLords[b13]];
				b13 = (byte)unchecked((uint)(b13 + 1));
				num12 = b13;
				b3 = 8;
			}
			while (unchecked((uint)num12 <= (uint)b3));
			byte b14 = 1;
			byte num15;
			do
			{
				int num13 = 0;
				byte b15 = 0;
				byte num14;
				do
				{
					if (b14 == posBhava[b15])
					{
						num13++;
					}
					b15 = (byte)unchecked((uint)(b15 + 1));
					num14 = b15;
					b3 = 8;
				}
				while (unchecked((uint)num14 <= (uint)b3));
				if (num13 < 1)
				{
					emptyBhava = emptyBhava + Conversions.ToString(b14) + " ";
				}
				b14 = (byte)unchecked((uint)(b14 + 1));
				num15 = b14;
				b3 = 12;
			}
			while (unchecked((uint)num15 <= (uint)b3));
			byte b16 = 0;
			byte num18;
			do
			{
				int num16 = 0;
				byte b17 = 0;
				byte num17;
				do
				{
					if (b16 == stLords[b17])
					{
						num16++;
					}
					b17 = (byte)unchecked((uint)(b17 + 1));
					num17 = b17;
					b3 = 8;
				}
				while (unchecked((uint)num17 <= (uint)b3));
				if (num16 < 1)
				{
					noPInStar = noPInStar + modGlobal.planetName2Tr[b16] + " ";
				}
				b16 = (byte)unchecked((uint)(b16 + 1));
				num18 = b16;
				b3 = 8;
			}
			while (unchecked((uint)num18 <= (uint)b3));
			byte b18 = 0;
			byte num19;
			do
			{
				if (b18 == stLords[b18])
				{
					selfCons = selfCons + modGlobal.planetName2Tr[b18] + " ";
				}
				b18 = (byte)unchecked((uint)(b18 + 1));
				num19 = b18;
				b3 = 8;
			}
			while (unchecked((uint)num19 <= (uint)b3));
		}
	}

	private void PlanetSignificator()
	{
		checked
		{
			Array.Clear(cupSubSign, 0, cupSubSign.Length - 1);
			byte b = 0;
			byte num2;
			byte b3;
			do
			{
				byte b2 = 0;
				byte num;
				do
				{
					if (b == ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[b2], isSubSub: false)))
					{
						cupSubSign[b] = cupSubSign[b] + Conversions.ToString(b2 + 1) + " ";
					}
					b2 = (byte)unchecked((uint)(b2 + 1));
					num = b2;
					b3 = 11;
				}
				while (unchecked((uint)num <= (uint)b3));
				b = (byte)unchecked((uint)(b + 1));
				num2 = b;
				b3 = 8;
			}
			while (unchecked((uint)num2 <= (uint)b3));
			int num3 = 0;
			int num4;
			int num5;
			do
			{
				StarLord[num3] = modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(pPosCur[num3], isDasa: false)];
				num3++;
				num4 = num3;
				num5 = 8;
			}
			while (num4 <= num5);
			Array.Clear(subLord, 0, subLord.Length - 1);
			Array.Clear(StarLordSign, 0, StarLordSign.Length - 1);
			Array.Clear(StarOc, 0, StarOc.Length - 1);
			int num6 = 0;
			int num9;
			do
			{
				string text = modGlobal.planetName1Tr[ModFunc.kp_StarLordInt(pPosCur[num6], isDasa: false)];
				int num7 = 0;
				int num8;
				do
				{
					string text2 = modGlobal.planetName1Tr[num7];
					if (Operators.CompareString(text2, text, false) == 0)
					{
						StarLordSign[num6] = cupSubSign[num7];
						StarOc[num6] = Conversions.ToString(incHouse[num7]);
					}
					num7++;
					num8 = num7;
					num5 = 8;
				}
				while (num8 <= num5);
				num6++;
				num9 = num6;
				num5 = 8;
			}
			while (num9 <= num5);
			int num10 = 0;
			int num11;
			do
			{
				subLord[num10] = modGlobal.planetName1Tr[ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num10], isSubSub: false))];
				num10++;
				num11 = num10;
				num5 = 8;
			}
			while (num11 <= num5);
			Array.Clear(subsubLord, 0, subsubLord.Length - 1);
			Array.Clear(subLordSign, 0, subLordSign.Length - 1);
			Array.Clear(SubOc, 0, SubOc.Length - 1);
			int num12 = 0;
			int num15;
			do
			{
				string text3 = modGlobal.planetName1Tr[ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num12], isSubSub: false))];
				int num13 = 0;
				int num14;
				do
				{
					string text4 = modGlobal.planetName1Tr[num13];
					if (Operators.CompareString(text4, text3, false) == 0)
					{
						subLordSign[num12] = cupSubSign[num13];
						SubOc[num12] = Conversions.ToString(incHouse[num13]);
					}
					num13++;
					num14 = num13;
					num5 = 8;
				}
				while (num14 <= num5);
				num12++;
				num15 = num12;
				num5 = 8;
			}
			while (num15 <= num5);
			int num16 = 0;
			int num17;
			do
			{
				subsubLord[num16] = modGlobal.planetName1Tr[ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num16], isSubSub: true))];
				num16++;
				num17 = num16;
				num5 = 8;
			}
			while (num17 <= num5);
			Array.Clear(subsubLord, 0, subsubLord.Length - 1);
			Array.Clear(subsubLordSign, 0, subsubLordSign.Length - 1);
			Array.Clear(SubsubOc, 0, SubsubOc.Length - 1);
			int num18 = 0;
			int num21;
			do
			{
				string text5 = modGlobal.planetName1Tr[ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num18], isSubSub: true))];
				int num19 = 0;
				int num20;
				do
				{
					string text6 = modGlobal.planetName1Tr[num19];
					if (Operators.CompareString(text6, text5, false) == 0)
					{
						subsubLordSign[num18] = cupSubSign[num19];
						SubsubOc[num18] = Conversions.ToString(incHouse[num19]);
					}
					num19++;
					num20 = num19;
					num5 = 8;
				}
				while (num20 <= num5);
				num18++;
				num21 = num18;
				num5 = 8;
			}
			while (num21 <= num5);
		}
	}

	public void SubSubChange()
	{
		//IL_04ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Expected O, but got Unknown
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_051e: Expected O, but got Unknown
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cd: Expected O, but got Unknown
		//IL_06e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ea: Expected O, but got Unknown
		//IL_082b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Expected O, but got Unknown
		//IL_0848: Unknown result type (might be due to invalid IL or missing references)
		//IL_0852: Expected O, but got Unknown
		//IL_097a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Expected O, but got Unknown
		//IL_0997: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a1: Expected O, but got Unknown
		//IL_0a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3b: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		//IL_0362: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Expected O, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Expected O, but got Unknown
		DataGridView10.Rows.Clear();
		if (Operators.CompareString(MyProject.Forms.frmClientInput.CmbLang.Text, "English", false) == 0)
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			DataGridView rP = RP;
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			rP.Columns[0].HeaderText = "CS";
			rP.Columns[1].HeaderText = "Sgl";
			rP.Columns[2].HeaderText = "Das";
			rP.Columns[3].HeaderText = "Bhu";
			rP.Columns[4].HeaderText = "Ant";
			rP.Columns[5].HeaderText = "Pada";
			rP.Columns[6].HeaderText = "D.M.S";
			rP.Columns[7].HeaderText = "Plan";
			rP.Columns[8].HeaderText = "Oc";
			rP.Columns[9].HeaderText = "Sgl";
			rP.Columns[10].HeaderText = "Stl";
			rP.Columns[11].HeaderText = "Sbl";
			rP.Columns[12].HeaderText = "Ssl";
			rP.Columns[13].HeaderText = "Pada";
			rP = null;
			DataGridView dataGridView = DataGridView1;
			dataGridView.DefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			dataGridView.Columns[0].HeaderText = "Plnt";
			dataGridView.Columns[1].HeaderText = "SIGN";
			dataGridView.Columns[2].HeaderText = "Oc";
			dataGridView.Columns[3].HeaderText = "STL";
			dataGridView.Columns[4].HeaderText = "SIGN";
			dataGridView.Columns[5].HeaderText = "Oc";
			dataGridView.Columns[6].HeaderText = "SBL";
			dataGridView.Columns[7].HeaderText = "SIGN";
			dataGridView.Columns[8].HeaderText = "Oc";
			dataGridView.Columns[9].HeaderText = "SSL";
			dataGridView.Columns[10].HeaderText = "SIGN";
			dataGridView.Columns[11].HeaderText = "Oc";
			dataGridView = null;
			DataGridView dataGridView2 = DataGridView10;
			dataGridView2.DefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			dataGridView2.Columns[0].HeaderText = "#";
			dataGridView2.Columns[1].HeaderText = "Das";
			dataGridView2.Columns[2].HeaderText = "Bhu";
			dataGridView2.Columns[3].HeaderText = "Ant";
			dataGridView2.Columns[4].HeaderText = "Soo";
			dataGridView2.Columns[5].HeaderText = "Dasa-In Years";
			dataGridView2.Columns[6].HeaderText = "Dasa-In Days";
			dataGridView2.Columns[7].HeaderText = "Sgn";
			dataGridView2.Columns[8].HeaderText = "Stl";
			dataGridView2.Columns[9].HeaderText = "Sbl";
			dataGridView2.Columns[10].HeaderText = "Ssl";
			dataGridView2 = null;
			CmbLang.Text = "English";
			DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
		}
		else
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView rP2 = RP;
			rP2.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP2.Columns[0].HeaderText = "gh";
			rP2.Columns[1].HeaderText = "tPL";
			rP2.Columns[2].HeaderText = "jrh";
			rP2.Columns[3].HeaderText = "Gj;";
			rP2.Columns[4].HeaderText = "me;";
			rP2.Columns[5].HeaderText = "gh";
			rP2.Columns[6].HeaderText = "gh.f.tp";
			rP2.Columns[7].HeaderText = "fpuf";
			rP2.Columns[8].HeaderText = ",U";
			rP2.Columns[9].HeaderText = "tPL";
			rP2.Columns[10].HeaderText = "el;";
			rP2.Columns[11].HeaderText = "cg";
			rP2.Columns[12].HeaderText = "cc";
			rP2.Columns[13].HeaderText = "gh";
			rP2.Columns[14].HeaderText = "et";
			rP2.Columns[15].HeaderText = "Mc";
			rP2 = null;
			DataGridView dataGridView3 = DataGridView1;
			dataGridView3.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView3.Columns[0].HeaderText = "fpuf";
			dataGridView3.Columns[1].HeaderText = "Fwpfhl;b";
			dataGridView3.Columns[2].HeaderText = ",";
			dataGridView3.Columns[3].HeaderText = "el;";
			dataGridView3.Columns[4].HeaderText = "Fwpfhl;b";
			dataGridView3.Columns[5].HeaderText = ",";
			dataGridView3.Columns[6].HeaderText = "Gj;";
			dataGridView3.Columns[7].HeaderText = "Fwpfhl;b";
			dataGridView3.Columns[8].HeaderText = ",";
			dataGridView3.Columns[9].HeaderText = "cc";
			dataGridView3.Columns[10].HeaderText = "Fwpfhl;b";
			dataGridView3.Columns[11].HeaderText = ",";
			dataGridView3 = null;
			DataGridView dataGridView4 = DataGridView10;
			dataGridView4.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView4.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView4.Columns[0].HeaderText = "t.v";
			dataGridView4.Columns[1].HeaderText = "jir";
			dataGridView4.Columns[2].HeaderText = "Gj;jp";
			dataGridView4.Columns[3].HeaderText = "me;j;";
			dataGridView4.Columns[4].HeaderText = "#r;";
			dataGridView4.Columns[5].HeaderText = "jir.M.Nj";
			dataGridView4.Columns[6].HeaderText = "yf;.M.Nj";
			dataGridView4.Columns[7].HeaderText = "uhrp";
			dataGridView4.Columns[8].HeaderText = "el;";
			dataGridView4.Columns[9].HeaderText = "cg";
			dataGridView4.Columns[10].HeaderText = "c.c";
			dataGridView4 = null;
			DataGridView dataGridView5 = DataGridView2;
			dataGridView5.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView5.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView5.Columns[0].HeaderText = "ghjk;";
			dataGridView5.Columns[1].HeaderText = "njh.nfh. ghtk;";
			dataGridView5.Columns[2].HeaderText = "njh.nfh. ghtk; el;rj;jpuk;";
			dataGridView5.Columns[3].HeaderText = "njh.nfh. fpufk;";
			dataGridView5 = null;
			CmbLang.Text = "Tamil";
			DataGridView10.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		((Control)this).Cursor = Cursors.WaitCursor;
		int num = -1;
		checked
		{
			int num2 = MyProject.Forms.FrmMain.DataGridView10.RowCount - 1;
			int num3 = 0;
			int num5;
			while (true)
			{
				int num4 = num3;
				num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				Color backColor = MyProject.Forms.FrmMain.DataGridView10.Rows[num3].DefaultCellStyle.BackColor;
				if (backColor == Color.Yellow)
				{
					num = num3;
				}
				num3++;
			}
			if (num == -1)
			{
				num = MyProject.Forms.FrmMain.DataGridView10.CurrentCell.RowIndex;
			}
			double num6 = (double)GlobalVariables.BirthTzHH + (double)GlobalVariables.BirthTzMM / 60.0;
			if (Operators.CompareString(GlobalVariables.BirthTzPM, "-", false) == 0)
			{
				num6 *= -1.0;
			}
			double num7 = Mod_GlobalValuesvb.juldateGMT_K[num];
			double num8 = Mod_GlobalValuesvb.juldateGMT_K[num + 1];
			if (num8 == 0.0)
			{
				num8 = num7 + 1.0;
			}
			double tjd = num7;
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
			double num12 = Math.Abs(ihour);
			int num13 = (int)Math.Round(Conversion.Int(num12));
			double num14 = num12 - Conversion.Int(num12);
			int num15 = (int)Math.Round(Conversion.Int(num14 * 60.0));
			double num16 = num14 * 60.0 - Conversion.Int(num14 * 60.0);
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num17 = 0;
			int num18 = 0;
			double[] array2 = new double[13];
			double[] array3 = new double[12];
			double[] array4 = new double[10];
			int num19 = 1;
			int birthLongitudeDegee = GlobalVariables.BirthLongitudeDegee;
			int birthLongitudeMinute = GlobalVariables.BirthLongitudeMinute;
			string text2 = Strings.Trim(GlobalVariables.BirthLongitudeEastWest);
			int birthLatitudeDegee = GlobalVariables.BirthLatitudeDegee;
			int birthLatitudeMinute = GlobalVariables.BirthLatitudeMinute;
			string text3 = Strings.Trim(GlobalVariables.BirthLatitudeNorthSouth);
			bool flag = true;
			double num20 = (double)birthLatitudeDegee + (double)birthLatitudeMinute / 60.0;
			if (flag)
			{
				num20 = ModFunc.kp_GeoCorr(num20);
			}
			if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
			{
				num20 *= -1.0;
			}
			double num21 = (double)birthLongitudeDegee + (double)birthLongitudeMinute / 60.0;
			if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
			{
				num21 *= -1.0;
			}
			int num22 = 0;
			int num27;
			do
			{
				double ihour2 = (double)num13 + (double)(num15 + num22) / 60.0 + 0.0;
				num7 = Module1.swe_julday((int)num9, (int)num10, (int)num11, ihour2, 1) + 0.0001;
				long num23 = Module1.swe_calc_ut(num7, 1, 256, ref array[0], ref serr);
				long num24 = Module1.swe_houses(num7, num20, num21, 80, ref array2[0], ref array4[0]);
				double num25 = array[0];
				double num26 = ModFunc.KB_Ayanamsa(num7);
				array3[0] = ModHpFunc.hp_Rnd0To360v(array2[1] - num26);
				num25 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num25 - num26));
				if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num25)), 0.0), false) != 0)
				{
					DataGridView10.Rows.Add(new object[11]
					{
						num19,
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num25, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num25, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num25, isSubSub: true)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num25)), 0.0),
						"",
						ModFunc.kp_RevJdayWithTime(num7 + num6 / 24.0),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: true)), 0.0)
					});
					subsubTime[num19] = num7;
					num19++;
				}
				text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num25)), 0.0);
				if (unchecked(num7 > num8 || num19 >= 11))
				{
					break;
				}
				num22++;
				num27 = num22;
				num5 = 2000;
			}
			while (num27 <= num5);
			int num28 = 0;
			int num29 = DataGridView10.Rows.Count - 1;
			int num30 = 0;
			while (true)
			{
				int num31 = num30;
				num5 = num29;
				if (num31 > num5)
				{
					break;
				}
				string text4 = Conversions.ToString(DataGridView10.Rows[num30].Cells[1].Value);
				string text5 = Conversions.ToString(DataGridView10.Rows[num30].Cells[2].Value);
				string text6 = Conversions.ToString(DataGridView10.Rows[num30].Cells[3].Value);
				string text7 = Conversions.ToString(DataGridView10.Rows[num30].Cells[4].Value);
				int num32 = 0;
				int num39;
				do
				{
					string text8 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num32]];
					int num33 = 0;
					int num38;
					do
					{
						string text9 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num32, num33]];
						int num34 = 0;
						int num37;
						do
						{
							string text10 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num32, num33, num34]];
							int num35 = 0;
							int num36;
							do
							{
								string text11 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.sDasL[num32, num33, num34, num35]];
								if ((Operators.CompareString(text4, text8, false) == 0) & (Operators.CompareString(text5, text9, false) == 0) & (Operators.CompareString(text6, text10, false) == 0) & (Operators.CompareString(text7, text11, false) == 0))
								{
									DataGridView10.Rows[num30].Cells[5].Value = ModFunc.kp_RevJday(MyProject.Forms.FrmMain.sDas[num32, num33, num34, num35]);
								}
								num35++;
								num36 = num35;
								num5 = 8;
							}
							while (num36 <= num5);
							num34++;
							num37 = num34;
							num5 = 8;
						}
						while (num37 <= num5);
						num33++;
						num38 = num33;
						num5 = 8;
					}
					while (num38 <= num5);
					num32++;
					num39 = num32;
					num5 = 8;
				}
				while (num39 <= num5);
				num30++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView10_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		RP.Rows.Clear();
		int rowIndex = DataGridView10.CurrentCell.RowIndex;
		string text = "";
		double num = 0.0;
		string jDSooDasaStart = Conversions.ToString(DataGridView10.Rows[rowIndex].Cells[5].Value);
		clientData clientData = new clientData();
		clientData.bdate = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthDay.Text);
		clientData.bmonth = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthMonth.Text);
		clientData.byear = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthYear.Text);
		clientData.bhour = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthHour.Text);
		clientData.bminute = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthMinute.Text);
		clientData.bsecond = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtBirthSecond.Text);
		clientData.bTCPM = MyProject.Forms.frmClientInput.TxtTcPM.Text;
		clientData.bTChour = MyProject.Forms.frmClientInput.TxtTcHH.Text;
		clientData.bTCminute = MyProject.Forms.frmClientInput.TxtTcMM.Text;
		clientData.bTzPM = MyProject.Forms.frmClientInput.TxtTzPM.Text;
		clientData.bTzhour = MyProject.Forms.frmClientInput.TxtTzHH.Text;
		clientData.bTzminute = MyProject.Forms.frmClientInput.TxtTzMM.Text;
		clientData.blatNS = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		clientData.blatDeg = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatDeg.Text);
		clientData.bLatmin = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatMin.Text);
		clientData.blonEW = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		clientData.blonDeg = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonDeg.Text);
		clientData.blonmin = Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonMin.Text);
		LoadSooTable(clientData, front: false);
		checked
		{
			MyProject.Forms.frmLagnaDasaNew_TransitSoochma.JDSooStart = subsubTime[rowIndex + 1];
			MyProject.Forms.frmLagnaDasaNew_TransitSoochma.JDSooEnd = subsubTime[rowIndex + 2];
			if (DataGridView10.CurrentCell.RowIndex == 8)
			{
				text = Conversions.ToString(DataGridView10.Rows[rowIndex].Cells[5].Value);
				num = subsubTime[rowIndex];
			}
			else
			{
				text = Conversions.ToString(DataGridView10.Rows[rowIndex + 1].Cells[5].Value);
				num = subsubTime[rowIndex + 1];
			}
			MyProject.Forms.frmLagnaDasaNew_TransitSoochma.JDSooDasaStart = jDSooDasaStart;
			MyProject.Forms.frmLagnaDasaNew_TransitSoochma.JDSooDasaEnd = text;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		PrnLagnaDasa.DefaultPageSettings.Landscape = false;
		PrnLagnaDasa.DefaultPageSettings.Margins = new Margins(20, 0, 0, 0);
		PrnLagnaDasa.OriginAtMargins = true;
		PrnLagnaDasa.Print();
	}

	private void PrnLagnaDasa_PrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Expected O, but got Unknown
		//IL_048d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0497: Expected O, but got Unknown
		//IL_04aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Expected O, but got Unknown
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ec: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Expected O, but got Unknown
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_045d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0464: Expected O, but got Unknown
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ff: Expected O, but got Unknown
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0611: Expected O, but got Unknown
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Expected O, but got Unknown
		//IL_062d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0634: Expected O, but got Unknown
		//IL_0639: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Expected O, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Expected O, but got Unknown
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Expected O, but got Unknown
		//IL_0733: Unknown result type (might be due to invalid IL or missing references)
		//IL_0767: Expected O, but got Unknown
		//IL_07c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Expected O, but got Unknown
		//IL_07dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Expected O, but got Unknown
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Expected O, but got Unknown
		//IL_0829: Unknown result type (might be due to invalid IL or missing references)
		//IL_082f: Expected O, but got Unknown
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_088b: Expected O, but got Unknown
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a12: Expected O, but got Unknown
		//IL_0c06: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0d: Expected O, but got Unknown
		//IL_0a7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a80: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8a: Invalid comparison between Unknown and I4
		//IL_0c97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Invalid comparison between Unknown and I4
		//IL_0a8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a90: Invalid comparison between Unknown and I4
		//IL_0ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cac: Invalid comparison between Unknown and I4
		//IL_0e18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Expected O, but got Unknown
		//IL_1024: Unknown result type (might be due to invalid IL or missing references)
		//IL_102b: Expected O, but got Unknown
		//IL_0ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab9: Invalid comparison between Unknown and I4
		//IL_0e99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Invalid comparison between Unknown and I4
		//IL_10a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b3: Invalid comparison between Unknown and I4
		//IL_0cce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd5: Invalid comparison between Unknown and I4
		//IL_0abb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Invalid comparison between Unknown and I4
		//IL_0eaa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eae: Invalid comparison between Unknown and I4
		//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b9: Invalid comparison between Unknown and I4
		//IL_0cd7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdb: Invalid comparison between Unknown and I4
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_122c: Expected O, but got Unknown
		//IL_1420: Unknown result type (might be due to invalid IL or missing references)
		//IL_1427: Expected O, but got Unknown
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed7: Invalid comparison between Unknown and I4
		//IL_1295: Unknown result type (might be due to invalid IL or missing references)
		//IL_129a: Unknown result type (might be due to invalid IL or missing references)
		//IL_129d: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a4: Invalid comparison between Unknown and I4
		//IL_14a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14af: Invalid comparison between Unknown and I4
		//IL_10db: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e2: Invalid comparison between Unknown and I4
		//IL_0ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Invalid comparison between Unknown and I4
		//IL_12a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12aa: Invalid comparison between Unknown and I4
		//IL_14b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14b5: Invalid comparison between Unknown and I4
		//IL_10e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_10e8: Invalid comparison between Unknown and I4
		//IL_1621: Unknown result type (might be due to invalid IL or missing references)
		//IL_1628: Expected O, but got Unknown
		//IL_12cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d3: Invalid comparison between Unknown and I4
		//IL_1691: Unknown result type (might be due to invalid IL or missing references)
		//IL_1696: Unknown result type (might be due to invalid IL or missing references)
		//IL_1699: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a0: Invalid comparison between Unknown and I4
		//IL_14d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_14de: Invalid comparison between Unknown and I4
		//IL_12d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_12d9: Invalid comparison between Unknown and I4
		//IL_16a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a6: Invalid comparison between Unknown and I4
		//IL_14e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e4: Invalid comparison between Unknown and I4
		//IL_16c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_16cf: Invalid comparison between Unknown and I4
		//IL_16d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_16d5: Invalid comparison between Unknown and I4
		SolidBrush val = new SolidBrush(Color.FromArgb(224, 224, 224));
		StringFormat val2 = new StringFormat();
		Font val3 = new Font("Bookmn Old Style", 18f, (FontStyle)1);
		Font val4 = new Font("Bookmn Old Style", 18f, (FontStyle)0);
		Font val5 = new Font("SM-TAMIL-17", 18f, (FontStyle)1);
		Font val6 = new Font("SM-TAMIL-17", 18f, (FontStyle)0);
		Font val7 = new Font("Bookmn Old Style", 10f, (FontStyle)0);
		Font val8 = new Font("Bookmn Old Style", 10f, (FontStyle)1);
		Font val9 = new Font("Bookmn Old Style", 9f, (FontStyle)0);
		Font val10 = new Font("Arial", 9f, (FontStyle)1);
		Font val11 = new Font("Bookmn Old Style", 12f, (FontStyle)1);
		Font val12 = new Font("Bookmn Old Style", 12f, (FontStyle)0);
		Font val13 = new Font("Bookmn Old Style", 14f, (FontStyle)0);
		Font val14 = new Font("SM-TAMIL-17", 14f, (FontStyle)0);
		Font val15 = new Font("Bookmn Old Style", 14f, (FontStyle)1);
		Font val16 = new Font("SM-TAMIL-17", 14f, (FontStyle)1);
		Font val17 = new Font("Bookmn Old Style", 8f, (FontStyle)1);
		Font val18 = new Font("Bookmn Old Style", 8f, (FontStyle)0);
		Font val19 = new Font("Bookmn Old Style", 11f, (FontStyle)1);
		Font val20 = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			DataGridView dataGridView = MyProject.Forms.dasatable.DataGridView22;
			dataGridView.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView.Columns[0].HeaderText = "gh";
			dataGridView.Columns[1].HeaderText = "tPL";
			dataGridView.Columns[2].HeaderText = "jrh";
			dataGridView.Columns[3].HeaderText = "Gj;";
			dataGridView.Columns[4].HeaderText = "me;";
			dataGridView.Columns[5].HeaderText = "gh.f.tp";
			dataGridView.Columns[6].HeaderText = "fpuf";
			dataGridView.Columns[7].HeaderText = ",U";
			dataGridView.Columns[8].HeaderText = "tPL";
			dataGridView.Columns[9].HeaderText = "el;";
			dataGridView.Columns[10].HeaderText = "cg";
			dataGridView.Columns[11].HeaderText = "cc";
			dataGridView = null;
			DataGridView dataGridView2 = MyProject.Forms.dasatable.DataGridView23;
			dataGridView2.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView2.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			dataGridView2.Columns[0].HeaderText = "fpuf";
			dataGridView2.Columns[1].HeaderText = "Fwpfhl;b";
			dataGridView2.Columns[2].HeaderText = "el;";
			dataGridView2.Columns[3].HeaderText = "Fwpfhl;b";
			dataGridView2.Columns[4].HeaderText = ",";
			dataGridView2.Columns[5].HeaderText = "Gj;";
			dataGridView2.Columns[6].HeaderText = "Fwpfhl;b";
			dataGridView2.Columns[7].HeaderText = ",";
			dataGridView2.Columns[8].HeaderText = "cc";
			dataGridView2.Columns[9].HeaderText = "Fwpfhl;b";
			dataGridView2.Columns[10].HeaderText = ",";
			dataGridView2 = null;
			val20 = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			DataGridView dataGridView3 = MyProject.Forms.dasatable.DataGridView22;
			dataGridView3.ColumnHeadersDefaultCellStyle.Font = new Font("Bookmn Old Style", 8f, (FontStyle)0);
			dataGridView3.DefaultCellStyle.Font = new Font("Bookmn Old Style", 8f, (FontStyle)0);
			dataGridView3.Columns[0].HeaderText = "CS";
			dataGridView3.Columns[1].HeaderText = "Sgl";
			dataGridView3.Columns[2].HeaderText = "Das";
			dataGridView3.Columns[3].HeaderText = "Bhu";
			dataGridView3.Columns[4].HeaderText = "Ant";
			dataGridView3.Columns[5].HeaderText = "D.M.S";
			dataGridView3.Columns[6].HeaderText = "Plan";
			dataGridView3.Columns[7].HeaderText = "Oc";
			dataGridView3.Columns[8].HeaderText = "Sgl";
			dataGridView3.Columns[9].HeaderText = "Stl";
			dataGridView3.Columns[10].HeaderText = "Sbl";
			dataGridView3.Columns[11].HeaderText = "Ssl";
			dataGridView3 = null;
			val20 = new Font("Bookmn Old Style", 8f);
		}
		Font val21 = new Font("Bookmn Old Style", 12f, (FontStyle)1);
		Font val22 = new Font("SM-TAMIL-17", 14f, (FontStyle)1);
		Font val23 = new Font("Bookmn Old Style", 10f);
		Font val24 = new Font("Bookmn Old Style", 12f, (FontStyle)1);
		SolidBrush val25 = new SolidBrush(Color.Black);
		int num = 30;
		StringFormat val26 = new StringFormat((StringFormatFlags)8192);
		val26.LineAlignment = (StringAlignment)1;
		val26.Trimming = (StringTrimming)3;
		int num2 = 50;
		int num3 = 0;
		Pen val27 = new Pen(Color.FromArgb(224, 224, 224), 1f);
		int num4 = -25;
		int num5 = 50;
		int num6 = 100;
		int num7 = 100;
		string text = Conversions.ToString(Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)"yf;d jir khw;wk;", (object)"LAGNA DASA CHANGE"));
		string text2 = "#";
		checked
		{
			e.Graphics.DrawString(text2, val15, (Brush)(object)val25, (float)(e.MarginBounds.Left + 35), (float)(e.MarginBounds.Top + 40), val2);
			e.Graphics.DrawString(text, (Font)Interaction.IIf(Operators.CompareString(CmbLang.Text, "Tamil", false) == 0, (object)val16, (object)val15), (Brush)(object)val25, (float)(e.MarginBounds.Left + 50), (float)(e.MarginBounds.Top + 40), val2);
			e.Graphics.DrawLine(Pens.DarkBlue, e.MarginBounds.Top + 45, e.MarginBounds.Left + 45, e.MarginBounds.Top + 700, e.MarginBounds.Left + 45);
			StringFormat val28 = new StringFormat();
			val28.Alignment = (StringAlignment)1;
			val28.LineAlignment = (StringAlignment)1;
			StringFormat val29 = new StringFormat();
			val29.Alignment = (StringAlignment)2;
			val29.LineAlignment = (StringAlignment)2;
			string text3 = "Baskara Kalarathna - Balaji Rajan";
			string text4 = "Edapalayam , Chennai - 600052 , Ph No.:7010716718 / 9952132166";
			Color color = Color.FromArgb(224, 224, 224);
			Brush val30 = (Brush)new SolidBrush(color);
			Color blue = Color.Blue;
			Brush val31 = (Brush)new SolidBrush(blue);
			Pen darkGray = Pens.DarkGray;
			int num8 = 0;
			bool flag = true;
			num2 = 100 - num;
			Rectangle rectangle;
			if (flag)
			{
				DataGridViewRow val32 = RP.Rows[num8];
				int num9 = num4 + 100;
				foreach (DataGridViewCell item in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val33 = item;
					if (val33.Visible)
					{
						rectangle = new Rectangle(num9, num2, val33.Size.Width, val33.Size.Height);
						e.Graphics.FillRectangle((Brush)(object)val, rectangle);
						e.Graphics.DrawRectangle(val27, rectangle);
						val26.Alignment = (StringAlignment)0;
						rectangle.Offset(2, 0);
						e.Graphics.DrawString(RP.Columns[val33.ColumnIndex].HeaderText, val20, Brushes.Black, (RectangleF)rectangle, val26);
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num10 = num8;
			int num11 = RP.RowCount - 1;
			int num12 = num10;
			while (true)
			{
				int num13 = num12;
				int num14 = num11;
				if (num13 > num14 || RP.Rows[num12].IsNewRow)
				{
					break;
				}
				DataGridViewRow val32 = RP.Rows[num12];
				int num9 = num4 + 100;
				num3 = 0;
				num9 = num4 + 100;
				foreach (DataGridViewCell item2 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val34 = item2;
					if (val34.Visible)
					{
						rectangle = new Rectangle(num9, num2, val34.Size.Width, val34.Size.Height);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment = RP.Columns[val34.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment == 1024 || (int)alignment == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment == 512 || (int)alignment == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(val34.FormattedValue.ToString(), val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
				num8 = num12 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num12++;
			}
			flag = true;
			num8 = 0;
			num2 = 520 - num;
			if (flag)
			{
				DataGridViewRow val32 = DataGridView10.Rows[num8];
				int num9 = num4 + 100;
				foreach (DataGridViewCell item3 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val35 = item3;
					if (val35.Visible)
					{
						rectangle = new Rectangle(num9, num2, (int)Math.Round((double)val35.Size.Width * 1.05), val35.Size.Height);
						e.Graphics.FillRectangle((Brush)(object)val, rectangle);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment2 = DataGridView10.Columns[val35.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment2 == 1024 || (int)alignment2 == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment2 == 512 || (int)alignment2 == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(DataGridView10.Columns[val35.ColumnIndex].HeaderText, val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num15 = num8;
			int num16 = DataGridView10.RowCount - 1;
			num12 = num15;
			while (true)
			{
				int num17 = num12;
				int num14 = num16;
				if (num17 > num14 || DataGridView10.Rows[num12].IsNewRow)
				{
					break;
				}
				DataGridViewRow val32 = DataGridView10.Rows[num12];
				int num9 = num4 + 100;
				num3 = 0;
				num9 = num4 + 100;
				foreach (DataGridViewCell item4 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val36 = item4;
					if (val36.Visible)
					{
						rectangle = new Rectangle(num9, num2, (int)Math.Round((double)val36.Size.Width * 1.05), val36.Size.Height);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment3 = DataGridView10.Columns[val36.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment3 == 1024 || (int)alignment3 == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment3 == 512 || (int)alignment3 == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(val36.FormattedValue.ToString(), val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
				num8 = num12 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num12++;
			}
			flag = true;
			num8 = 0;
			num2 = 720 - num;
			if (flag)
			{
				DataGridViewRow val32 = DataGridView13.Rows[num8];
				int num9 = num4 + 100;
				foreach (DataGridViewCell item5 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val37 = item5;
					if (val37.Visible)
					{
						rectangle = new Rectangle(num9, num2, val37.Size.Width, val37.Size.Height);
						e.Graphics.FillRectangle((Brush)(object)val, rectangle);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment4 = DataGridView13.Columns[val37.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment4 == 1024 || (int)alignment4 == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment4 == 512 || (int)alignment4 == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(DataGridView13.Columns[val37.ColumnIndex].HeaderText, val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num18 = num8;
			int num19 = DataGridView13.RowCount - 1;
			num12 = num18;
			while (true)
			{
				int num20 = num12;
				int num14 = num19;
				if (num20 > num14 || DataGridView13.Rows[num12].IsNewRow)
				{
					break;
				}
				DataGridViewRow val32 = DataGridView13.Rows[num12];
				int num9 = num4 + 100;
				num3 = 0;
				num9 = num4 + 100;
				foreach (DataGridViewCell item6 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val38 = item6;
					if (val38.Visible)
					{
						rectangle = new Rectangle(num9, num2, val38.Size.Width, val38.Size.Height);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment5 = DataGridView13.Columns[val38.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment5 == 1024 || (int)alignment5 == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment5 == 512 || (int)alignment5 == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(val38.FormattedValue.ToString(), val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
				num8 = num12 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num12++;
			}
			flag = true;
			num8 = 0;
			num2 = 950 - num;
			if (flag)
			{
				DataGridViewRow val32 = DataGridView1.Rows[num8];
				int num9 = num4 + 100;
				foreach (DataGridViewCell item7 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val39 = item7;
					if (val39.Visible)
					{
						rectangle = new Rectangle(num9, num2, val39.Size.Width, val39.Size.Height);
						e.Graphics.FillRectangle((Brush)(object)val, rectangle);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment6 = DataGridView1.Columns[val39.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment6 == 1024 || (int)alignment6 == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment6 == 512 || (int)alignment6 == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(DataGridView1.Columns[val39.ColumnIndex].HeaderText, val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num21 = num8;
			int num22 = DataGridView1.RowCount - 1;
			num12 = num21;
			while (true)
			{
				int num23 = num12;
				int num14 = num22;
				if (num23 > num14 || DataGridView1.Rows[num12].IsNewRow)
				{
					break;
				}
				DataGridViewRow val32 = DataGridView1.Rows[num12];
				int num9 = num4 + 100;
				num3 = 0;
				num9 = num4 + 100;
				foreach (DataGridViewCell item8 in (BaseCollection)val32.Cells)
				{
					DataGridViewCell val40 = item8;
					if (val40.Visible)
					{
						rectangle = new Rectangle(num9, num2, val40.Size.Width, val40.Size.Height);
						e.Graphics.DrawRectangle(val27, rectangle);
						DataGridViewContentAlignment alignment7 = DataGridView1.Columns[val40.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment7 == 1024 || (int)alignment7 == 64)
							{
								val26.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment7 == 512 || (int)alignment7 == 32)
							{
								val26.Alignment = (StringAlignment)1;
							}
							else
							{
								val26.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(val40.FormattedValue.ToString(), val20, Brushes.Black, (RectangleF)rectangle, val26);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
				num8 = num12 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num12++;
			}
			e.Graphics.DrawLine(Pens.DarkBlue, e.MarginBounds.Top + 45, e.MarginBounds.Bottom - 45, e.MarginBounds.Top + 700, e.MarginBounds.Bottom - 45);
			e.Graphics.DrawString("Software Developed by:Baskara Astrology research Institute chennai Ph.9443475219 / 9688915219", val17, (Brush)(object)val25, 150f, (float)(e.MarginBounds.Bottom - 40), val2);
		}
	}

	public void CurrentDBA()
	{
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(DateAndTime.Today));
		int num = 0;
		checked
		{
			int num2 = default(int);
			int num3;
			int num4;
			do
			{
				if (num + 1 >= 9)
				{
					num2 = 8;
					break;
				}
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[num])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[num + 1]))) <= 0))
				{
					num2 = num;
					break;
				}
				num++;
				num3 = num;
				num4 = 8;
			}
			while (num3 <= num4);
			int num5 = 0;
			int num6 = default(int);
			int num7;
			do
			{
				if (num5 + 1 >= 9)
				{
					num6 = 8;
					break;
				}
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num2, num5])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num2, num5 + 1]))) <= 0))
				{
					num6 = num5;
					break;
				}
				num5++;
				num7 = num5;
				num4 = 8;
			}
			while (num7 <= num4);
			int num8 = 0;
			int num9 = default(int);
			int num10;
			do
			{
				if (num8 + 1 >= 9)
				{
					num9 = 8;
					break;
				}
				DateTime t = Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.aDas[num2, num6, num8]));
				DateTime t2 = Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.aDas[num2, num6, num8 + 1]));
				if ((DateTime.Compare(t, dateTime) <= 0) & (DateTime.Compare(dateTime, t2) <= 0))
				{
					num9 = num8;
					break;
				}
				num8++;
				num10 = num8;
				num4 = 8;
			}
			while (num10 <= num4);
			int num11 = 0;
			int num12 = default(int);
			int num13;
			do
			{
				if (num11 + 1 >= 9)
				{
					num12 = 8;
					break;
				}
				if ((DateTime.Compare(Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.sDas[num2, num6, num9, num11])), dateTime) <= 0) & (DateTime.Compare(dateTime, Conversions.ToDate(ModFunc.kp_RevJday(MyProject.Forms.FrmMain.sDas[num2, num6, num9, num11 + 1]))) <= 0))
				{
					num12 = num11;
					break;
				}
				num11++;
				num13 = num11;
				num4 = 8;
			}
			while (num13 <= num4);
			string text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num2]];
			string text2 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num2, num6]];
			string text3 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num2, num6, num9]];
			string text4 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.sDasL[num2, num6, num9, num12]];
			int num14 = DataGridView10.Rows.Count - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				string text5 = Conversions.ToString(DataGridView10.Rows[num15].Cells[1].Value);
				string text6 = Conversions.ToString(DataGridView10.Rows[num15].Cells[2].Value);
				string text7 = Conversions.ToString(DataGridView10.Rows[num15].Cells[3].Value);
				string text8 = Conversions.ToString(DataGridView10.Rows[num15].Cells[4].Value);
				if (Operators.CompareString(text + text2 + text3 + text4, text5 + text6 + text7 + text8, false) == 0)
				{
					DataGridView10.Rows[num15].DefaultCellStyle.BackColor = Color.Yellow;
					if (DataGridView10.FirstDisplayedScrollingRowIndex != 0)
					{
						DataGridView10.FirstDisplayedScrollingRowIndex = num15 - 2;
					}
					else
					{
						DataGridView10.FirstDisplayedScrollingRowIndex = num15;
					}
					break;
				}
				num15++;
			}
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		((Control)this).Hide();
	}

	public void Show(bool getData = false)
	{
		SubSubChange();
		CurrentDBA();
		Dgv_PadaConnection();
		((Control)this).Show();
	}

	private object Store_Achi_ucham_neecham(double hcus, int i)
	{
		return MyProject.Forms.frmUtchaNeecha.findAchiUtchamStr(hcus, i);
	}

	private int Navamsa_from_Long(double longitude)
	{
		double num = 3.3333333333333335;
		double num2 = 12.0 * num;
		double num3 = longitude / num2;
		double num4 = num3 % 1.0;
		return checked((int)Math.Round(Conversion.Int(num4 * 12.0)));
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		((Control)MyProject.Forms.frmLagnadasaRP).Show();
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		((Control)MyProject.Forms.frmLagnaDasaNew_TransitSoochma).Show();
	}
}
