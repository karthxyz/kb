using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class Event_Fixing : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbYearCur")]
	private ComboBox _cmbYearCur;

	[AccessedThroughProperty("cmbMonthCur")]
	private ComboBox _cmbMonthCur;

	[AccessedThroughProperty("cmbDayCur")]
	private ComboBox _cmbDayCur;

	[AccessedThroughProperty("cmbSSCur")]
	private ComboBox _cmbSSCur;

	[AccessedThroughProperty("cmbMMCur")]
	private ComboBox _cmbMMCur;

	[AccessedThroughProperty("cmbHHCur")]
	private ComboBox _cmbHHCur;

	[AccessedThroughProperty("cmbTZMMCur")]
	private ComboBox _cmbTZMMCur;

	[AccessedThroughProperty("cmbTZHHCur")]
	private ComboBox _cmbTZHHCur;

	[AccessedThroughProperty("cmbTZPMCur")]
	private ComboBox _cmbTZPMCur;

	[AccessedThroughProperty("ComboBox7")]
	private ComboBox _ComboBox7;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("ComboBox9")]
	private ComboBox _ComboBox9;

	[AccessedThroughProperty("cmbLatNSCur")]
	private ComboBox _cmbLatNSCur;

	[AccessedThroughProperty("cmbLatMMCur")]
	private ComboBox _cmbLatMMCur;

	[AccessedThroughProperty("cmbLatDDCur")]
	private ComboBox _cmbLatDDCur;

	[AccessedThroughProperty("cmbLonEWCur")]
	private ComboBox _cmbLonEWCur;

	[AccessedThroughProperty("cmbLonMMCur")]
	private ComboBox _cmbLonMMCur;

	[AccessedThroughProperty("cmbLondegCur")]
	private ComboBox _cmbLondegCur;

	[AccessedThroughProperty("ComboBox22")]
	private ComboBox _ComboBox22;

	[AccessedThroughProperty("ComboBox23")]
	private ComboBox _ComboBox23;

	[AccessedThroughProperty("ComboBox24")]
	private ComboBox _ComboBox24;

	[AccessedThroughProperty("txtTZMMCur")]
	private ComboBox _txtTZMMCur;

	[AccessedThroughProperty("txtTZHHCur")]
	private ComboBox _txtTZHHCur;

	[AccessedThroughProperty("txtTZPMCur")]
	private ComboBox _txtTZPMCur;

	[AccessedThroughProperty("txtSSCur")]
	private ComboBox _txtSSCur;

	[AccessedThroughProperty("txtMMCur")]
	private ComboBox _txtMMCur;

	[AccessedThroughProperty("txtHHCur")]
	private ComboBox _txtHHCur;

	[AccessedThroughProperty("txtYearCur")]
	private ComboBox _txtYearCur;

	[AccessedThroughProperty("txtMonthCur")]
	private ComboBox _txtMonthCur;

	[AccessedThroughProperty("txtDayCur")]
	private ComboBox _txtDayCur;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("RP")]
	private DataGridView _RP;

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("cmbBSec")]
	private ComboBox _cmbBSec;

	[AccessedThroughProperty("cmbBMin")]
	private ComboBox _cmbBMin;

	[AccessedThroughProperty("cmbBdeg")]
	private ComboBox _cmbBdeg;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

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

	private bool isHorary;

	private int sNo249Hor;

	private int rotVal;

	private bool isGeo;

	private bool isTru;

	private double gmtblob;

	private string ppName;

	private string ppBDate;

	private string ppBTime;

	private string ppPlaceName;

	private string ppPlaceDetails;

	private string ppNamePdf;

	private string ppPlaceNamePdf;

	private string ppBDatePdf;

	private string ppBTimePdf;

	private string ppPlaceDetailsPdf;

	private string bNmeM;

	private string bAscM;

	private string bDateM;

	private string bTimeM;

	private string bCorrM;

	private string bPlaceM;

	private string bTzM;

	private string bAyanM;

	private double[] hCusCur;

	private double[] pPosCur;

	private double[] isReCur;

	private int stdWeekDayCur;

	private int trdWeekDayCur;

	private double rsReTimeCur;

	private double julDateLocal;

	private double[] hCusp;

	private double[] hcus;

	private double[] hcuspi;

	private double[] hcuspii;

	private double[] pPos;

	private double[] isRe;

	private int[] incHouse;

	private double kpAyan;

	private double rsReTime;

	private int stdWeekDay;

	private int trdWeekDay;

	private double[] pPost;

	private double[] pPost1;

	private double[] irdt;

	private long plntFlg;

	private string[] charDraw;

	private string[,] pdfPX;

	private string[] aspVedic;

	private string[] vedAspP;

	private string[] smeRas;

	private float[,] pToHouse;

	private float[,] pToPlanet;

	private int[] mDasL;

	private int[,] bDasL;

	private int[,,] aDasL;

	private int[,,,] sDasL;

	private double[] mDas;

	private double[,] bDas;

	private double[,,] aDas;

	private double[,,,] sDas;

	private int[] mDasLC;

	private int[,] bDasLC;

	private int[,,] aDasLC;

	private int[,,,] sDasLC;

	private double[] mDasC;

	private double[,] bDasC;

	private double[,,] aDasC;

	private double[,,,] sDasC;

	private string[] conSig0;

	private string[] conSig1;

	private string[] conSig2;

	private string[] conSig3;

	private string[] plntWSig;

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

	private string Apppath;

	private string dbprovider;

	private string dbsource;

	private int dsel;

	private int bsel;

	private int asel;

	private int ssel;

	private string dbpathandfilename;

	private OleDbConnection con;

	private DataSet ds;

	private OleDbDataAdapter da;

	private string sql;

	private double[] juldateGMT_G;

	private double[] juldateGMT_H;

	private double[] juldateGMT_I;

	internal virtual ComboBox cmbYearCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbYearCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbYearCur = value;
		}
	}

	internal virtual ComboBox cmbMonthCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMonthCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMonthCur = value;
		}
	}

	internal virtual ComboBox cmbDayCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayCur = value;
		}
	}

	internal virtual ComboBox cmbSSCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbSSCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbSSCur = value;
		}
	}

	internal virtual ComboBox cmbMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMMCur = value;
		}
	}

	internal virtual ComboBox cmbHHCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbHHCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbHHCur = value;
		}
	}

	internal virtual ComboBox cmbTZMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTZMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTZMMCur = value;
		}
	}

	internal virtual ComboBox cmbTZHHCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTZHHCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTZHHCur = value;
		}
	}

	internal virtual ComboBox cmbTZPMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTZPMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTZPMCur = value;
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

	internal virtual ComboBox ComboBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox9 = value;
		}
	}

	internal virtual ComboBox cmbLatNSCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatNSCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatNSCur = value;
		}
	}

	internal virtual ComboBox cmbLatMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatMMCur = value;
		}
	}

	internal virtual ComboBox cmbLatDDCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLatDDCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLatDDCur = value;
		}
	}

	internal virtual ComboBox cmbLonEWCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLonEWCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLonEWCur = value;
		}
	}

	internal virtual ComboBox cmbLonMMCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLonMMCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLonMMCur = value;
		}
	}

	internal virtual ComboBox cmbLondegCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbLondegCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbLondegCur = value;
		}
	}

	internal virtual ComboBox ComboBox22
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox22 = value;
		}
	}

	internal virtual ComboBox ComboBox23
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox23 = value;
		}
	}

	internal virtual ComboBox ComboBox24
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox24 = value;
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

	internal virtual ComboBox cmbBSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBSec = value;
		}
	}

	internal virtual ComboBox cmbBMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBMin = value;
		}
	}

	internal virtual ComboBox cmbBdeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbBdeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbBdeg = value;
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

	public Event_Fixing()
	{
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Expected O, but got Unknown
		((Form)this).Load += Event_Fixing_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		isGeo = true;
		isTru = true;
		hCusCur = new double[13];
		pPosCur = new double[12];
		isReCur = new double[12];
		hCusp = new double[13];
		hcus = new double[12];
		hcuspi = new double[13];
		hcuspii = new double[13];
		pPos = new double[12];
		isRe = new double[12];
		incHouse = new int[12];
		pPost = new double[24];
		pPost1 = new double[24];
		irdt = new double[24];
		charDraw = new string[37];
		pdfPX = new string[12, 8];
		aspVedic = new string[7];
		vedAspP = new string[7];
		smeRas = new string[7];
		pToHouse = new float[12, 12];
		pToPlanet = new float[12, 12];
		mDasL = new int[9];
		bDasL = new int[9, 9];
		aDasL = new int[9, 9, 9];
		sDasL = new int[9, 9, 9, 9];
		mDas = new double[9];
		bDas = new double[9, 9];
		aDas = new double[9, 9, 9];
		sDas = new double[9, 9, 9, 9];
		mDasLC = new int[9];
		bDasLC = new int[9, 9];
		aDasLC = new int[9, 9, 9];
		sDasLC = new int[9, 9, 9, 9];
		mDasC = new double[9];
		bDasC = new double[9, 9];
		aDasC = new double[9, 9, 9];
		sDasC = new double[9, 9, 9, 9];
		conSig0 = new string[12];
		conSig1 = new string[12];
		conSig2 = new string[12];
		conSig3 = new string[12];
		plntWSig = new string[12];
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
		Apppath = ((ApplicationBase)MyProject.Application).Info.DirectoryPath;
		con = new OleDbConnection();
		ds = new DataSet();
		juldateGMT_G = new double[16];
		juldateGMT_H = new double[101];
		juldateGMT_I = new double[101];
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
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected O, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected O, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected O, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected O, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Expected O, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Expected O, but got Unknown
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Expected O, but got Unknown
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Expected O, but got Unknown
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Expected O, but got Unknown
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Expected O, but got Unknown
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
		//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f7: Expected O, but got Unknown
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Expected O, but got Unknown
		//IL_0456: Unknown result type (might be due to invalid IL or missing references)
		//IL_0460: Expected O, but got Unknown
		//IL_0516: Unknown result type (might be due to invalid IL or missing references)
		//IL_0520: Expected O, but got Unknown
		//IL_05cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Expected O, but got Unknown
		//IL_0682: Unknown result type (might be due to invalid IL or missing references)
		//IL_068c: Expected O, but got Unknown
		//IL_0745: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Expected O, but got Unknown
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0805: Expected O, but got Unknown
		//IL_08b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bb: Expected O, but got Unknown
		//IL_0974: Unknown result type (might be due to invalid IL or missing references)
		//IL_097e: Expected O, but got Unknown
		//IL_0a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a35: Expected O, but got Unknown
		//IL_0adf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Expected O, but got Unknown
		//IL_0ba0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0baa: Expected O, but got Unknown
		//IL_0c57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c61: Expected O, but got Unknown
		//IL_0d0e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d18: Expected O, but got Unknown
		//IL_0dd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddc: Expected O, but got Unknown
		//IL_0e89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e93: Expected O, but got Unknown
		//IL_0f40: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Expected O, but got Unknown
		//IL_1004: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Expected O, but got Unknown
		//IL_10b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_10c2: Expected O, but got Unknown
		//IL_116c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Expected O, but got Unknown
		//IL_122c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1236: Expected O, but got Unknown
		//IL_12e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ec: Expected O, but got Unknown
		//IL_1398: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a2: Expected O, but got Unknown
		//IL_145b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1465: Expected O, but got Unknown
		//IL_1500: Unknown result type (might be due to invalid IL or missing references)
		//IL_150a: Expected O, but got Unknown
		//IL_15a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15af: Expected O, but got Unknown
		//IL_1654: Unknown result type (might be due to invalid IL or missing references)
		//IL_165e: Expected O, but got Unknown
		//IL_16f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1700: Expected O, but got Unknown
		//IL_1798: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a2: Expected O, but got Unknown
		//IL_1c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3e: Expected O, but got Unknown
		//IL_1ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf2: Expected O, but got Unknown
		//IL_1d9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da6: Expected O, but got Unknown
		//IL_219d: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a7: Expected O, but got Unknown
		//IL_22b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22bf: Expected O, but got Unknown
		//IL_2367: Unknown result type (might be due to invalid IL or missing references)
		//IL_2371: Expected O, but got Unknown
		//IL_2409: Unknown result type (might be due to invalid IL or missing references)
		//IL_2413: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		cmbYearCur = new ComboBox();
		cmbMonthCur = new ComboBox();
		cmbDayCur = new ComboBox();
		cmbSSCur = new ComboBox();
		cmbMMCur = new ComboBox();
		cmbHHCur = new ComboBox();
		cmbTZMMCur = new ComboBox();
		cmbTZHHCur = new ComboBox();
		cmbTZPMCur = new ComboBox();
		ComboBox7 = new ComboBox();
		ComboBox8 = new ComboBox();
		ComboBox9 = new ComboBox();
		cmbLatNSCur = new ComboBox();
		cmbLatMMCur = new ComboBox();
		cmbLatDDCur = new ComboBox();
		cmbLonEWCur = new ComboBox();
		cmbLonMMCur = new ComboBox();
		cmbLondegCur = new ComboBox();
		ComboBox22 = new ComboBox();
		ComboBox23 = new ComboBox();
		ComboBox24 = new ComboBox();
		txtTZMMCur = new ComboBox();
		txtTZHHCur = new ComboBox();
		txtTZPMCur = new ComboBox();
		txtSSCur = new ComboBox();
		txtMMCur = new ComboBox();
		txtHHCur = new ComboBox();
		txtYearCur = new ComboBox();
		txtMonthCur = new ComboBox();
		txtDayCur = new ComboBox();
		GroupBox1 = new GroupBox();
		Label3 = new Label();
		Label2 = new Label();
		Label1 = new Label();
		cmbBSec = new ComboBox();
		cmbBMin = new ComboBox();
		cmbBdeg = new ComboBox();
		GroupBox2 = new GroupBox();
		Button2 = new Button();
		CmbLang = new ComboBox();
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
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox2).SuspendLayout();
		((ISupportInitialize)RP).BeginInit();
		((Control)this).SuspendLayout();
		cmbYearCur.DropDownStyle = (ComboBoxStyle)0;
		cmbYearCur.FlatStyle = (FlatStyle)3;
		((Control)cmbYearCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbYearCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbYearCur).FormattingEnabled = true;
		ComboBox obj = cmbYearCur;
		Point location = new Point(147, 29);
		((Control)obj).Location = location;
		((Control)cmbYearCur).Name = "cmbYearCur";
		ComboBox obj2 = cmbYearCur;
		Size size = new Size(35, 22);
		((Control)obj2).Size = size;
		((Control)cmbYearCur).TabIndex = 2;
		cmbYearCur.Text = "1964";
		cmbMonthCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonthCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbMonthCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbMonthCur).FormattingEnabled = true;
		ComboBox obj3 = cmbMonthCur;
		location = new Point(123, 29);
		((Control)obj3).Location = location;
		((Control)cmbMonthCur).Name = "cmbMonthCur";
		ComboBox obj4 = cmbMonthCur;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbMonthCur).TabIndex = 1;
		cmbMonthCur.Text = "01";
		cmbDayCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbDayCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbDayCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbDayCur).FormattingEnabled = true;
		ComboBox obj5 = cmbDayCur;
		location = new Point(99, 29);
		((Control)obj5).Location = location;
		((Control)cmbDayCur).Name = "cmbDayCur";
		ComboBox obj6 = cmbDayCur;
		size = new Size(25, 22);
		((Control)obj6).Size = size;
		((Control)cmbDayCur).TabIndex = 0;
		cmbDayCur.Text = "05";
		cmbSSCur.DropDownStyle = (ComboBoxStyle)0;
		cmbSSCur.FlatStyle = (FlatStyle)3;
		((Control)cmbSSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbSSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbSSCur).FormattingEnabled = true;
		ComboBox obj7 = cmbSSCur;
		location = new Point(245, 28);
		((Control)obj7).Location = location;
		((Control)cmbSSCur).Name = "cmbSSCur";
		ComboBox obj8 = cmbSSCur;
		size = new Size(35, 22);
		((Control)obj8).Size = size;
		((Control)cmbSSCur).TabIndex = 5;
		cmbSSCur.Text = "05";
		cmbMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbMMCur).FormattingEnabled = true;
		ComboBox obj9 = cmbMMCur;
		location = new Point(221, 28);
		((Control)obj9).Location = location;
		((Control)cmbMMCur).Name = "cmbMMCur";
		ComboBox obj10 = cmbMMCur;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)cmbMMCur).TabIndex = 4;
		cmbMMCur.Text = "59";
		cmbHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbHHCur).FormattingEnabled = true;
		ComboBox obj11 = cmbHHCur;
		location = new Point(197, 28);
		((Control)obj11).Location = location;
		((Control)cmbHHCur).Name = "cmbHHCur";
		ComboBox obj12 = cmbHHCur;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
		((Control)cmbHHCur).TabIndex = 3;
		cmbHHCur.Text = "03";
		cmbTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		cmbTZMMCur.FlatStyle = (FlatStyle)3;
		((Control)cmbTZMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbTZMMCur).FormattingEnabled = true;
		ComboBox obj13 = cmbTZMMCur;
		location = new Point(335, 28);
		((Control)obj13).Location = location;
		((Control)cmbTZMMCur).Name = "cmbTZMMCur";
		ComboBox obj14 = cmbTZMMCur;
		size = new Size(35, 22);
		((Control)obj14).Size = size;
		((Control)cmbTZMMCur).TabIndex = 8;
		cmbTZMMCur.Text = "30";
		cmbTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTZHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbTZHHCur).FormattingEnabled = true;
		ComboBox obj15 = cmbTZHHCur;
		location = new Point(311, 28);
		((Control)obj15).Location = location;
		((Control)cmbTZHHCur).Name = "cmbTZHHCur";
		ComboBox obj16 = cmbTZHHCur;
		size = new Size(25, 22);
		((Control)obj16).Size = size;
		((Control)cmbTZHHCur).TabIndex = 7;
		cmbTZHHCur.Text = "05";
		cmbTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTZPMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbTZPMCur).FormattingEnabled = true;
		ComboBox obj17 = cmbTZPMCur;
		location = new Point(287, 28);
		((Control)obj17).Location = location;
		((Control)cmbTZPMCur).Name = "cmbTZPMCur";
		ComboBox obj18 = cmbTZPMCur;
		size = new Size(25, 22);
		((Control)obj18).Size = size;
		((Control)cmbTZPMCur).TabIndex = 6;
		cmbTZPMCur.Text = "+";
		ComboBox7.DropDownStyle = (ComboBoxStyle)0;
		ComboBox7.FlatStyle = (FlatStyle)3;
		((Control)ComboBox7).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox7.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox7).FormattingEnabled = true;
		ComboBox comboBox = ComboBox7;
		location = new Point(147, 56);
		((Control)comboBox).Location = location;
		((Control)ComboBox7).Name = "ComboBox7";
		ComboBox comboBox2 = ComboBox7;
		size = new Size(35, 22);
		((Control)comboBox2).Size = size;
		((Control)ComboBox7).TabIndex = 14;
		ComboBox7.Text = "00";
		ComboBox8.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox8).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox8.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox8).FormattingEnabled = true;
		ComboBox comboBox3 = ComboBox8;
		location = new Point(123, 56);
		((Control)comboBox3).Location = location;
		((Control)ComboBox8).Name = "ComboBox8";
		ComboBox comboBox4 = ComboBox8;
		size = new Size(25, 22);
		((Control)comboBox4).Size = size;
		((Control)ComboBox8).TabIndex = 13;
		ComboBox8.Text = "00";
		ComboBox9.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox9).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox9.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox9).FormattingEnabled = true;
		ComboBox comboBox5 = ComboBox9;
		location = new Point(99, 56);
		((Control)comboBox5).Location = location;
		((Control)ComboBox9).Name = "ComboBox9";
		ComboBox comboBox6 = ComboBox9;
		size = new Size(25, 22);
		((Control)comboBox6).Size = size;
		((Control)ComboBox9).TabIndex = 12;
		ComboBox9.Text = "+";
		cmbLatNSCur.DropDownStyle = (ComboBoxStyle)0;
		cmbLatNSCur.FlatStyle = (FlatStyle)3;
		((Control)cmbLatNSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbLatNSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatNSCur).FormattingEnabled = true;
		ComboBox obj19 = cmbLatNSCur;
		location = new Point(245, 56);
		((Control)obj19).Location = location;
		((Control)cmbLatNSCur).Name = "cmbLatNSCur";
		ComboBox obj20 = cmbLatNSCur;
		size = new Size(35, 22);
		((Control)obj20).Size = size;
		((Control)cmbLatNSCur).TabIndex = 17;
		cmbLatNSCur.Text = "N";
		cmbLatMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbLatMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatMMCur).FormattingEnabled = true;
		ComboBox obj21 = cmbLatMMCur;
		location = new Point(221, 56);
		((Control)obj21).Location = location;
		((Control)cmbLatMMCur).Name = "cmbLatMMCur";
		ComboBox obj22 = cmbLatMMCur;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)cmbLatMMCur).TabIndex = 16;
		cmbLatMMCur.Text = "01";
		cmbLatDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbLatDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatDDCur).FormattingEnabled = true;
		ComboBox obj23 = cmbLatDDCur;
		location = new Point(197, 56);
		((Control)obj23).Location = location;
		((Control)cmbLatDDCur).Name = "cmbLatDDCur";
		ComboBox obj24 = cmbLatDDCur;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)cmbLatDDCur).TabIndex = 15;
		cmbLatDDCur.Text = "10";
		cmbLonEWCur.DropDownStyle = (ComboBoxStyle)0;
		cmbLonEWCur.FlatStyle = (FlatStyle)3;
		((Control)cmbLonEWCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbLonEWCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLonEWCur).FormattingEnabled = true;
		ComboBox obj25 = cmbLonEWCur;
		location = new Point(335, 55);
		((Control)obj25).Location = location;
		((Control)cmbLonEWCur).Name = "cmbLonEWCur";
		ComboBox obj26 = cmbLonEWCur;
		size = new Size(35, 22);
		((Control)obj26).Size = size;
		((Control)cmbLonEWCur).TabIndex = 20;
		cmbLonEWCur.Text = "E";
		cmbLonMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbLonMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLonMMCur).FormattingEnabled = true;
		ComboBox obj27 = cmbLonMMCur;
		location = new Point(311, 55);
		((Control)obj27).Location = location;
		((Control)cmbLonMMCur).Name = "cmbLonMMCur";
		ComboBox obj28 = cmbLonMMCur;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)cmbLonMMCur).TabIndex = 19;
		cmbLonMMCur.Text = "21";
		cmbLondegCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLondegCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbLondegCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLondegCur).FormattingEnabled = true;
		ComboBox obj29 = cmbLondegCur;
		location = new Point(287, 55);
		((Control)obj29).Location = location;
		((Control)cmbLondegCur).Name = "cmbLondegCur";
		ComboBox obj30 = cmbLondegCur;
		size = new Size(25, 22);
		((Control)obj30).Size = size;
		((Control)cmbLondegCur).TabIndex = 18;
		cmbLondegCur.Text = "77";
		ComboBox22.DropDownStyle = (ComboBoxStyle)0;
		ComboBox22.FlatStyle = (FlatStyle)3;
		((Control)ComboBox22).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox22.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox22).FormattingEnabled = true;
		ComboBox comboBox7 = ComboBox22;
		location = new Point(56, 55);
		((Control)comboBox7).Location = location;
		((Control)ComboBox22).Name = "ComboBox22";
		ComboBox comboBox8 = ComboBox22;
		size = new Size(35, 22);
		((Control)comboBox8).Size = size;
		((Control)ComboBox22).TabIndex = 11;
		ComboBox22.Text = "00";
		ComboBox23.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox23).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox23.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox23).FormattingEnabled = true;
		ComboBox comboBox9 = ComboBox23;
		location = new Point(32, 55);
		((Control)comboBox9).Location = location;
		((Control)ComboBox23).Name = "ComboBox23";
		ComboBox comboBox10 = ComboBox23;
		size = new Size(25, 22);
		((Control)comboBox10).Size = size;
		((Control)ComboBox23).TabIndex = 10;
		ComboBox23.Text = "00";
		ComboBox24.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox24).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox24.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox24).FormattingEnabled = true;
		ComboBox comboBox11 = ComboBox24;
		location = new Point(8, 55);
		((Control)comboBox11).Location = location;
		((Control)ComboBox24).Name = "ComboBox24";
		ComboBox comboBox12 = ComboBox24;
		size = new Size(25, 22);
		((Control)comboBox12).Size = size;
		((Control)ComboBox24).TabIndex = 9;
		ComboBox24.Text = "+";
		txtTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		txtTZMMCur.FlatStyle = (FlatStyle)3;
		((Control)txtTZMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZMMCur).FormattingEnabled = true;
		ComboBox obj31 = txtTZMMCur;
		location = new Point(248, 27);
		((Control)obj31).Location = location;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		ComboBox obj32 = txtTZMMCur;
		size = new Size(35, 22);
		((Control)obj32).Size = size;
		((Control)txtTZMMCur).TabIndex = 8;
		txtTZMMCur.Text = "30";
		txtTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZHHCur).FormattingEnabled = true;
		ComboBox obj33 = txtTZHHCur;
		location = new Point(224, 27);
		((Control)obj33).Location = location;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		ComboBox obj34 = txtTZHHCur;
		size = new Size(25, 22);
		((Control)obj34).Size = size;
		((Control)txtTZHHCur).TabIndex = 7;
		txtTZHHCur.Text = "05";
		txtTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZPMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZPMCur).FormattingEnabled = true;
		ComboBox obj35 = txtTZPMCur;
		location = new Point(200, 27);
		((Control)obj35).Location = location;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		ComboBox obj36 = txtTZPMCur;
		size = new Size(25, 22);
		((Control)obj36).Size = size;
		((Control)txtTZPMCur).TabIndex = 6;
		txtTZPMCur.Text = "+";
		txtSSCur.DropDownStyle = (ComboBoxStyle)0;
		txtSSCur.FlatStyle = (FlatStyle)3;
		((Control)txtSSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtSSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtSSCur).FormattingEnabled = true;
		ComboBox obj37 = txtSSCur;
		location = new Point(154, 27);
		((Control)obj37).Location = location;
		((Control)txtSSCur).Name = "txtSSCur";
		ComboBox obj38 = txtSSCur;
		size = new Size(35, 22);
		((Control)obj38).Size = size;
		((Control)txtSSCur).TabIndex = 5;
		txtMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMMCur).FormattingEnabled = true;
		ComboBox obj39 = txtMMCur;
		location = new Point(130, 27);
		((Control)obj39).Location = location;
		((Control)txtMMCur).Name = "txtMMCur";
		ComboBox obj40 = txtMMCur;
		size = new Size(25, 22);
		((Control)obj40).Size = size;
		((Control)txtMMCur).TabIndex = 4;
		txtHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtHHCur).FormattingEnabled = true;
		ComboBox obj41 = txtHHCur;
		location = new Point(106, 27);
		((Control)obj41).Location = location;
		((Control)txtHHCur).Name = "txtHHCur";
		ComboBox obj42 = txtHHCur;
		size = new Size(25, 22);
		((Control)obj42).Size = size;
		((Control)txtHHCur).TabIndex = 3;
		txtYearCur.DropDownStyle = (ComboBoxStyle)0;
		txtYearCur.FlatStyle = (FlatStyle)3;
		((Control)txtYearCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtYearCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtYearCur).FormattingEnabled = true;
		ComboBox obj43 = txtYearCur;
		location = new Point(56, 28);
		((Control)obj43).Location = location;
		((Control)txtYearCur).Name = "txtYearCur";
		ComboBox obj44 = txtYearCur;
		size = new Size(35, 22);
		((Control)obj44).Size = size;
		((Control)txtYearCur).TabIndex = 2;
		txtMonthCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMonthCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtMonthCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMonthCur).FormattingEnabled = true;
		ComboBox obj45 = txtMonthCur;
		location = new Point(32, 28);
		((Control)obj45).Location = location;
		((Control)txtMonthCur).Name = "txtMonthCur";
		ComboBox obj46 = txtMonthCur;
		size = new Size(25, 22);
		((Control)obj46).Size = size;
		((Control)txtMonthCur).TabIndex = 1;
		txtDayCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtDayCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtDayCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtDayCur).FormattingEnabled = true;
		ComboBox obj47 = txtDayCur;
		location = new Point(8, 28);
		((Control)obj47).Location = location;
		((Control)txtDayCur).Name = "txtDayCur";
		ComboBox obj48 = txtDayCur;
		size = new Size(25, 22);
		((Control)obj48).Size = size;
		((Control)txtDayCur).TabIndex = 0;
		((Control)GroupBox1).Controls.Add((Control)(object)Label3);
		((Control)GroupBox1).Controls.Add((Control)(object)Label2);
		((Control)GroupBox1).Controls.Add((Control)(object)Label1);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbBSec);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbBMin);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLonEWCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbBdeg);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLonMMCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLondegCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatNSCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatMMCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbLatDDCur);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox7);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox8);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox9);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTZMMCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTZHHCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbTZPMCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbSSCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbMMCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbHHCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbYearCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbMonthCur);
		((Control)GroupBox1).Controls.Add((Control)(object)cmbDayCur);
		GroupBox groupBox = GroupBox1;
		location = new Point(12, 12);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(376, 97);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 0;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Cuspal Position of Birth chart";
		Label3.AutoSize = true;
		Label label = Label3;
		location = new Point(66, 32);
		((Control)label).Location = location;
		((Control)Label3).Name = "Label3";
		Label label2 = Label3;
		size = new Size(21, 13);
		((Control)label2).Size = size;
		((Control)Label3).TabIndex = 52;
		Label3.Text = "SS";
		Label2.AutoSize = true;
		Label label3 = Label2;
		location = new Point(41, 31);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(25, 13);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 51;
		Label2.Text = "MM";
		Label1.AutoSize = true;
		Label label5 = Label1;
		location = new Point(14, 31);
		((Control)label5).Location = location;
		((Control)Label1).Name = "Label1";
		Label label6 = Label1;
		size = new Size(23, 13);
		((Control)label6).Size = size;
		((Control)Label1).TabIndex = 50;
		Label1.Text = "DD";
		cmbBSec.DropDownStyle = (ComboBoxStyle)0;
		cmbBSec.FlatStyle = (FlatStyle)3;
		((Control)cmbBSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbBSec.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbBSec).FormattingEnabled = true;
		ComboBox obj49 = cmbBSec;
		location = new Point(65, 55);
		((Control)obj49).Location = location;
		((Control)cmbBSec).Name = "cmbBSec";
		ComboBox obj50 = cmbBSec;
		size = new Size(28, 22);
		((Control)obj50).Size = size;
		((Control)cmbBSec).TabIndex = 11;
		cmbBSec.Text = "00";
		cmbBMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbBMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbBMin.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbBMin).FormattingEnabled = true;
		ComboBox obj51 = cmbBMin;
		location = new Point(41, 55);
		((Control)obj51).Location = location;
		((Control)cmbBMin).Name = "cmbBMin";
		ComboBox obj52 = cmbBMin;
		size = new Size(25, 22);
		((Control)obj52).Size = size;
		((Control)cmbBMin).TabIndex = 10;
		cmbBMin.Text = "00";
		cmbBdeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbBdeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		cmbBdeg.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbBdeg).FormattingEnabled = true;
		ComboBox obj53 = cmbBdeg;
		location = new Point(6, 55);
		((Control)obj53).Location = location;
		((Control)cmbBdeg).Name = "cmbBdeg";
		ComboBox obj54 = cmbBdeg;
		size = new Size(37, 22);
		((Control)obj54).Size = size;
		((Control)cmbBdeg).TabIndex = 9;
		cmbBdeg.Text = "000";
		((Control)GroupBox2).Controls.Add((Control)(object)Button2);
		((Control)GroupBox2).Controls.Add((Control)(object)CmbLang);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox22);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox23);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox24);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZHHCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZPMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtSSCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtHHCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtYearCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtMonthCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtDayCur);
		GroupBox groupBox3 = GroupBox2;
		location = new Point(404, 12);
		((Control)groupBox3).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox4 = GroupBox2;
		size = new Size(294, 97);
		((Control)groupBox4).Size = size;
		((Control)GroupBox2).TabIndex = 1;
		GroupBox2.TabStop = false;
		GroupBox2.Text = "Planets at given Date";
		((ButtonBase)Button2).BackColor = Color.FromArgb(192, 192, 255);
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		Button button = Button2;
		location = new Point(200, 58);
		((Control)button).Location = location;
		((Control)Button2).Name = "Button2";
		Button button2 = Button2;
		size = new Size(83, 23);
		((Control)button2).Size = size;
		((Control)Button2).TabIndex = 3;
		((ButtonBase)Button2).Text = "Birth Run !!!";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "Tamil", "English" });
		ComboBox cmbLang = CmbLang;
		location = new Point(106, 58);
		((Control)cmbLang).Location = location;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang2 = CmbLang;
		size = new Size(75, 21);
		((Control)cmbLang2).Size = size;
		((Control)CmbLang).TabIndex = 12;
		CmbLang.Text = "Tamil";
		RP.AllowUserToAddRows = false;
		RP.AllowUserToDeleteRows = false;
		RP.AllowUserToResizeColumns = false;
		RP.AllowUserToResizeRows = false;
		RP.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		RP.BackgroundColor = SystemColors.ButtonHighlight;
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Control;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.WindowText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		RP.ColumnHeadersDefaultCellStyle = val;
		RP.ColumnHeadersHeight = 22;
		RP.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[12]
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
			(DataGridViewColumn)DataGridViewTextBoxColumn20
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)2;
		RP.DefaultCellStyle = val2;
		RP.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView rP = RP;
		location = new Point(11, 124);
		((Control)rP).Location = location;
		((Control)RP).Name = "RP";
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Control;
		val3.Font = new Font("Bookman Old Style", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.WindowText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = SystemColors.HighlightText;
		val3.WrapMode = (DataGridViewTriState)1;
		RP.RowHeadersDefaultCellStyle = val3;
		RP.RowHeadersVisible = false;
		val4.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val4.SelectionForeColor = Color.Red;
		RP.RowsDefaultCellStyle = val4;
		RP.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		RP.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 255, 128);
		RP.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(0, 0, 192);
		RP.RowTemplate.Height = 16;
		RP.ScrollBars = (ScrollBars)0;
		RP.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView rP2 = RP;
		size = new Size(687, 479);
		((Control)rP2).Size = size;
		((Control)RP).TabIndex = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		DataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		DataGridViewTextBoxColumn10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		DataGridViewTextBoxColumn11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "BTL";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		DataGridViewTextBoxColumn12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		DataGridViewTextBoxColumn13.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		DataGridViewTextBoxColumn14.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Width = 80;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		DataGridViewTextBoxColumn15.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		DataGridViewTextBoxColumn16.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		DataGridViewTextBoxColumn17.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		DataGridViewTextBoxColumn18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		DataGridViewTextBoxColumn19.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		DataGridViewTextBoxColumn20.SortMode = (DataGridViewColumnSortMode)0;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.FromArgb(255, 255, 128);
		size = new Size(712, 615);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)RP);
		((Control)this).Controls.Add((Control)(object)GroupBox2);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Name = "Event_Fixing";
		((Form)this).Text = "Event Checking www.baskaraastrology.co.in";
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)GroupBox2).ResumeLayout(false);
		((ISupportInitialize)RP).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected O, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		RP.Rows.Clear();
		if (Operators.CompareString(CmbLang.Text, "English", false) == 0)
		{
			modGlobal.assignGlobal();
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			DataGridView rP = RP;
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			rP.Columns[0].HeaderText = "CS";
			rP.Columns[1].HeaderText = "Sgl";
			rP.Columns[2].HeaderText = "Das";
			rP.Columns[3].HeaderText = "Bhu";
			rP.Columns[4].HeaderText = "Ant";
			rP.Columns[5].HeaderText = "D.M.S";
			rP.Columns[6].HeaderText = "Plan";
			rP.Columns[7].HeaderText = "Oc";
			rP.Columns[8].HeaderText = "Sgl";
			rP.Columns[9].HeaderText = "Stl";
			rP.Columns[10].HeaderText = "Sbl";
			rP.Columns[11].HeaderText = "Ssl";
			rP = null;
		}
		else
		{
			modGlobal.assignGlobal_tamil();
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView rP2 = RP;
			rP2.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP2.Columns[0].HeaderText = "gh";
			rP2.Columns[1].HeaderText = "tPL";
			rP2.Columns[2].HeaderText = "jrh";
			rP2.Columns[3].HeaderText = "Gj;";
			rP2.Columns[4].HeaderText = "me;";
			rP2.Columns[5].HeaderText = "gh.f.tp";
			rP2.Columns[6].HeaderText = "fpuf";
			rP2.Columns[7].HeaderText = ",U";
			rP2.Columns[8].HeaderText = "tPL";
			rP2.Columns[9].HeaderText = "el;";
			rP2.Columns[10].HeaderText = "cg";
			rP2.Columns[11].HeaderText = "cc";
			rP2 = null;
		}
		A01_calcKPNatal();
		A00_calcCurrent();
		C02_RPCurrent();
	}

	private void A00_calcBirth()
	{
		string text = Strings.Trim(cmbTZPMCur.Text);
		int num = Conversions.ToInteger(cmbTZHHCur.Text);
		int num2 = Conversions.ToInteger(cmbTZMMCur.Text);
		int num3 = Conversions.ToInteger(cmbLondegCur.Text);
		int num4 = Conversions.ToInteger(cmbLonMMCur.Text);
		string text2 = Strings.Trim(cmbLonEWCur.Text);
		int num5 = Conversions.ToInteger(cmbLatDDCur.Text);
		int num6 = Conversions.ToInteger(cmbLatMMCur.Text);
		string text3 = Strings.Trim(cmbLatNSCur.Text);
		isGeo = true;
		int iDay = Conversions.ToInteger(cmbDayCur.Text);
		int iMonth = Conversions.ToInteger(cmbMonthCur.Text);
		int iYear = Conversions.ToInteger(cmbYearCur.Text);
		int num7 = Conversions.ToInteger(cmbHHCur.Text);
		int num8 = Conversions.ToInteger(cmbMMCur.Text);
		int num9 = Conversions.ToInteger(cmbSSCur.Text);
		double ihour = (double)num7 + (double)num8 / 60.0 + (double)num9 / 3600.0;
		double num10 = (double)num + (double)num2 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num10 *= -1.0;
		}
		double num11 = (double)num5 + (double)num6 / 60.0;
		if (isGeo)
		{
			num11 = ModFunc.kp_GeoCorr(num11);
		}
		if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
		{
			num11 *= -1.0;
		}
		double num12 = (double)num3 + (double)num4 / 60.0;
		if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
		{
			num12 *= -1.0;
		}
		double num13 = num12 / 15.0;
		double num14 = (julDateLocal = Module1.swe_julday(iYear, iMonth, iDay, ihour, 1));
		double num15 = num14 - num10 / 24.0;
		double num16 = num14 - num13 / 24.0;
		double num17 = ModFunc.KB_Ayanamsa(num15);
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		long num18 = Module1.swe_houses(num15, num11, num12, 80, ref array[0], ref array3[0]);
		byte b = 0;
		byte num19;
		byte b2;
		do
		{
			checked
			{
				array2[b] = ModHpFunc.hp_Rnd0To360v(array[b + 1] - num17);
				b = (byte)unchecked((uint)(b + 1));
				num19 = b;
				b2 = 11;
			}
		}
		while ((uint)num19 <= (uint)b2);
		byte b3 = 0;
		byte num20;
		do
		{
			hCusCur[b3] = array2[b3];
			checked
			{
				b3 = (byte)unchecked((uint)(b3 + 1));
				num20 = b3;
				b2 = 11;
			}
		}
		while ((uint)num20 <= (uint)b2);
		byte b4 = 0;
		byte num21;
		do
		{
			checked
			{
				hcuspi[b4 + 1] = hCusCur[b4];
				hCusp[b4 + 1] = hCusCur[b4];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num21 = b4;
				b2 = 11;
			}
		}
		while ((uint)num21 <= (uint)b2);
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

	private void Event_Fixing_Load(object sender, EventArgs e)
	{
		cmbDayCur.Text = MyProject.Forms.frmClientInput.TxtBirthDay.Text;
		cmbMonthCur.Text = MyProject.Forms.frmClientInput.TxtBirthMonth.Text;
		cmbYearCur.Text = MyProject.Forms.frmClientInput.TxtBirthYear.Text;
		cmbHHCur.Text = MyProject.Forms.frmClientInput.TxtBirthHour.Text;
		cmbMMCur.Text = MyProject.Forms.frmClientInput.TxtBirthMinute.Text;
		cmbSSCur.Text = MyProject.Forms.frmClientInput.TxtBirthSecond.Text;
		cmbLatDDCur.Text = MyProject.Forms.frmClientInput.TxtLatDeg.Text;
		cmbLatMMCur.Text = MyProject.Forms.frmClientInput.TxtLatMin.Text;
		cmbLatNSCur.Text = MyProject.Forms.frmClientInput.TxtLatNS.Text;
		cmbLondegCur.Text = MyProject.Forms.frmClientInput.TxtLonDeg.Text;
		cmbLonMMCur.Text = MyProject.Forms.frmClientInput.TxtLonMin.Text;
		cmbLonEWCur.Text = MyProject.Forms.frmClientInput.TxtLonEW.Text;
		txtDayCur.Text = Conversions.ToString(DateAndTime.Now.Day);
		txtMonthCur.Text = Conversions.ToString(DateAndTime.Now.Month);
		txtYearCur.Text = Conversions.ToString(DateAndTime.Now.Year);
		txtHHCur.Text = Conversions.ToString(DateAndTime.Now.Hour);
		txtMMCur.Text = Conversions.ToString(DateAndTime.Now.Minute);
		txtSSCur.Text = Conversions.ToString(DateAndTime.Now.Second);
	}

	private void A00_calcCurrent()
	{
		string text = Strings.Trim(txtTZPMCur.Text);
		int num = Conversions.ToInteger(txtTZHHCur.Text);
		int num2 = Conversions.ToInteger(txtTZMMCur.Text);
		int iDay = Conversions.ToInteger(txtDayCur.Text);
		int iMonth = Conversions.ToInteger(txtMonthCur.Text);
		int iYear = Conversions.ToInteger(txtYearCur.Text);
		int num3 = Conversions.ToInteger(txtHHCur.Text);
		int num4 = Conversions.ToInteger(txtMMCur.Text);
		int num5 = Conversions.ToInteger(txtSSCur.Text);
		double ihour = (double)num3 + (double)num4 / 60.0 + (double)num5 / 3600.0;
		double num6 = (double)num + (double)num2 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num6 *= -1.0;
		}
		double num7 = (julDateLocal = Module1.swe_julday(iYear, iMonth, iDay, ihour, 1));
		double datevalbegin = num7 - num6 / 24.0;
		double tjd_ut = num7 - num6 / 24.0;
		double num8 = ModFunc.KB_Ayanamsa(datevalbegin);
		double[] array = new double[12];
		double[] array2 = new double[12];
		double[] array3 = new double[6];
		string serr = Conversions.ToString(0);
		plntFlg = 256L;
		checked
		{
			long num9 = Module1.swe_calc_ut(tjd_ut, 0, (int)plntFlg, ref array3[0], ref serr);
			array[0] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[0] = array3[3];
			num9 = Module1.swe_calc_ut(tjd_ut, 1, (int)plntFlg, ref array3[0], ref serr);
			array[1] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[1] = array3[3];
			num9 = Module1.swe_calc_ut_d(ref tjd_ut, 4, (int)plntFlg, ref array3[0], ref serr);
			array[2] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[2] = array3[3];
			num9 = Module1.swe_calc_ut(tjd_ut, 2, (int)plntFlg, ref array3[0], ref serr);
			array[3] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[3] = array3[3];
			num9 = Module1.swe_calc_ut(tjd_ut, 5, (int)plntFlg, ref array3[0], ref serr);
			array[4] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[4] = array3[3];
			num9 = Module1.swe_calc_ut(tjd_ut, 3, (int)plntFlg, ref array3[0], ref serr);
			array[5] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[5] = array3[3];
			num9 = Module1.swe_calc_ut(tjd_ut, 6, (int)plntFlg, ref array3[0], ref serr);
			array[6] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[6] = array3[3];
			if (!isTru)
			{
				num9 = Module1.swe_calc_ut(tjd_ut, 10, (int)plntFlg, ref array3[0], ref serr);
				array[7] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
				array2[7] = array3[3] * -1.0;
			}
			else
			{
				num9 = Module1.swe_calc_ut(tjd_ut, 11, (int)plntFlg, ref array3[0], ref serr);
				array[7] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
				array2[7] = array3[3] * -1.0;
			}
			array[8] = array[7] + 180.0;
			if (array[8] >= 360.0)
			{
				array[8] -= 360.0;
			}
			array2[8] = 10.0;
			num9 = Module1.swe_calc_ut(tjd_ut, 7, (int)plntFlg, ref array3[0], ref serr);
			array[9] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[9] = array3[3];
			num9 = Module1.swe_calc_ut(tjd_ut, 8, (int)plntFlg, ref array3[0], ref serr);
			array[10] = ModHpFunc.hp_Rnd0To360v(array3[0] - num8);
			array2[10] = array3[3];
			byte b = 0;
			byte num10;
			byte b2;
			do
			{
				pPosCur[b] = array[b];
				b = (byte)unchecked((uint)(b + 1));
				num10 = b;
				b2 = 11;
			}
			while (unchecked((uint)num10 <= (uint)b2));
			byte b3 = 0;
			byte num11;
			do
			{
				isReCur[b3] = array2[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num11 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num11 <= (uint)b2));
		}
	}

	private void C02_RPCurrent()
	{
		double[] array = new double[12];
		int num = 0;
		checked
		{
			int num3;
			int num4;
			do
			{
				int num2 = num - rotVal;
				if (num2 < 0)
				{
					num2 += 11;
				}
				array[num] = hcus[ModHpFunc.hp_Rnd0To11v(num2)];
				num++;
				num3 = num;
				num4 = 11;
			}
			while (num3 <= num4);
			long[] array2 = new long[12];
			double[] array3 = new double[12];
			int num5 = 0;
			int num6;
			do
			{
				array3[num5] = pPosCur[num5];
				array2[num5] = Array.IndexOf(array3, array3[num5]);
				num5++;
				num6 = num5;
				num4 = 11;
			}
			while (num6 <= num4);
			int[] array4 = new int[12];
			byte b = 0;
			byte num7;
			byte b2;
			do
			{
				array4[b] = kp_IncludedHouse(pPosCur[b]);
				b = (byte)unchecked((uint)(b + 1));
				num7 = b;
				b2 = 11;
			}
			while (unchecked((uint)num7 <= (uint)b2));
			RP.ForeColor = Color.Blue;
			num5 = 0;
			int num11;
			do
			{
				RP.Rows.Add(new object[6]
				{
					Strings.Format((object)(num5 + 1), "00"),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num5], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num5], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num5], isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num5], isSubSub: true)), 0.0),
					ModHpFunc.hp_FormalDegSh(hCusCur[num5])
				});
				int num8 = 0;
				int num10;
				do
				{
					int num9 = array4[num8];
					if (num9 == num5 + 1)
					{
						RP.Rows.Add(new object[13]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[(int)array2[num8]]),
							ModFunc.kp_PlanetName((int)array2[num8], isRe[(int)array2[num8]]),
							array4[num8],
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num8], isDasa: false), isRe[ModFunc.kp_RashiLordInt(pPosCur[num8], isDasa: false)]),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[(int)array2[num8]], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[(int)array2[num8]], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[(int)array2[num8]], isSubSub: true)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[(int)array2[num8]], isSubSub: true)), 0.0)
						});
					}
					num8++;
					num10 = num8;
					num4 = 8;
				}
				while (num10 <= num4);
				num5++;
				num11 = num5;
				num4 = 11;
			}
			while (num11 <= num4);
		}
	}

	private void A01_calcKPNatal()
	{
		int num = Conversions.ToInteger(cmbDayCur.Text);
		int num2 = Conversions.ToInteger(cmbMonthCur.Text);
		int num3 = Conversions.ToInteger(cmbYearCur.Text);
		int num4 = Conversions.ToInteger(cmbHHCur.Text);
		int num5 = Conversions.ToInteger(cmbMMCur.Text);
		int num6 = Conversions.ToInteger(cmbSSCur.Text);
		int num7 = 0;
		int num8 = 0;
		string text = Conversions.ToString(0);
		int num9 = Conversions.ToInteger(cmbTZHHCur.Text);
		int num10 = Conversions.ToInteger(cmbTZMMCur.Text);
		string text2 = cmbTZPMCur.Text;
		int num11 = Conversions.ToInteger(cmbLondegCur.Text);
		int num12 = Conversions.ToInteger(cmbLonMMCur.Text);
		string text3 = cmbLonEWCur.Text;
		int num13 = Conversions.ToInteger(cmbLatDDCur.Text);
		int num14 = Conversions.ToInteger(cmbLatMMCur.Text);
		string text4 = cmbLatNSCur.Text;
		if (isGeo)
		{
			string text5 = " (Geocentric)";
		}
		else
		{
			string text5 = " (Geographic)";
		}
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num15 = (double)num7 + (double)num8 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num15 *= -1.0;
		}
		double num16 = (double)num9 + (double)num10 / 60.0;
		if (Operators.CompareString(text2, "-", false) == 0)
		{
			num16 *= -1.0;
		}
		int num17 = default(int);
		double num18 = (double)num13 + (double)num14 / 60.0 + (double)num17 / 3600.0;
		if (isGeo)
		{
			num18 = ModFunc.kp_GeoCorr(num18);
		}
		if (Operators.CompareString(Strings.UCase(text4), "S", false) == 0)
		{
			num18 *= -1.0;
		}
		int num19 = default(int);
		double num20 = (double)num11 + (double)num12 / 60.0 + (double)num19 / 3600.0;
		if (Operators.CompareString(Strings.UCase(text3), "W", false) == 0)
		{
			num20 *= -1.0;
		}
		double num21 = (julDateLocal = Module1.swe_julday(num3, num2, num, ihour, 1)) - num16 / 24.0 + num15 / 24.0;
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
		double num22 = ModFunc.KB_Ayanamsa(num21);
		kpAyan = num22;
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		double[] array4 = new double[13];
		double num23 = Conversions.ToDouble(cmbBdeg.Text) + Conversions.ToDouble(cmbBMin.Text) / 60.0 + Conversions.ToDouble(cmbBSec.Text) / 3600.0;
		num23 += kpAyan;
		array4 = kp_Horar(num21, num23, num18, 0.0);
		byte b = 0;
		byte num24;
		byte b2;
		do
		{
			checked
			{
				hCusCur[b] = ModHpFunc.hp_Rnd0To360v(array4[b + 1] - kpAyan);
				b = (byte)unchecked((uint)(b + 1));
				num24 = b;
				b2 = 11;
			}
		}
		while ((uint)num24 <= (uint)b2);
		byte b3 = 0;
		byte num25;
		do
		{
			checked
			{
				hcuspi[b3 + 1] = hCusCur[b3];
				hCusp[b3 + 1] = hCusCur[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num25 = b3;
				b2 = 11;
			}
		}
		while ((uint)num25 <= (uint)b2);
	}

	private double[] kp_Horar(double jDay, double firstCusNir, double curLat, double kpAyanHor)
	{
		double[] array = new double[6];
		string serr = "";
		long num = Module1.swe_calc_ut(jDay, -1, 0, ref array[0], ref serr);
		double num2 = ModHpFunc.hp_Rnd0To360v(firstCusNir + kpAyanHor);
		num2 += 1E-09;
		if (num2 < 1E-09)
		{
			num2 += 1E-09;
		}
		double[] array2 = new double[11];
		double[] array3 = new double[13];
		double[] array4 = new double[361];
		int num3 = 0;
		checked
		{
			int num5;
			int num6;
			do
			{
				long num4 = Module1.swe_houses_armc(num3, curLat, array[0], 80, ref array3[0], ref array2[0]);
				array4[num3] = array3[1];
				num3++;
				num5 = num3;
				num6 = 359;
			}
			while (num5 <= num6);
			array4[360] = array4[0];
			int num7 = 269;
			int num8 = 0;
			int num9;
			do
			{
				if ((array4[num8] <= num2) & (array4[num8 + 1] > num2))
				{
					num7 = num8;
				}
				num8++;
				num9 = num8;
				num6 = 269;
			}
			while (num9 <= num6);
			int num10 = 270;
			int num11;
			do
			{
				if ((array4[num10] <= num2) & (array4[num10 + 1] > num2))
				{
					num7 = num10;
				}
				num10++;
				num11 = num10;
				num6 = 359;
			}
			while (num11 <= num6);
			double[] array5 = new double[1001];
			double[] array6 = new double[1001];
			double num16 = default(double);
			double armc = default(double);
			if (num7 != 269)
			{
				double[] array7 = new double[11];
				double[] array8 = new double[13];
				int num12 = 0;
				int num14;
				do
				{
					long num13 = Module1.swe_houses_armc((double)num7 + 1.0 * ((double)num12 / 1000.0), curLat, array[0], 80, ref array8[0], ref array7[0]);
					array5[num12] = array8[1];
					num12++;
					num14 = num12;
					num6 = 1000;
				}
				while (num14 <= num6);
				int num15 = 0;
				int num17;
				do
				{
					if ((array5[num15] <= num2) & (array5[num15 + 1] > num2))
					{
						num16 = (double)num7 + 1.0 * ((double)num15 / 1000.0);
					}
					num15++;
					num17 = num15;
					num6 = 999;
				}
				while (num17 <= num6);
				double[] array9 = new double[11];
				double[] array10 = new double[13];
				int num18 = 0;
				int num20;
				do
				{
					long num19 = Module1.swe_houses_armc(num16 + 0.001 * ((double)num18 / 1000.0), curLat, array[0], 80, ref array10[0], ref array9[0]);
					array6[num18] = array10[1];
					num18++;
					num20 = num18;
					num6 = 1000;
				}
				while (num20 <= num6);
				int num21 = 0;
				int num22;
				do
				{
					if ((array6[num21] <= num2) & (array6[num21 + 1] > num2))
					{
						armc = num16 + 0.001 * ((double)(num21 + 1) / 1000.0);
					}
					num21++;
					num22 = num21;
					num6 = 999;
				}
				while (num22 <= num6);
			}
			if (num7 == 269)
			{
				double[] array11 = new double[11];
				double[] array12 = new double[13];
				int num23 = 0;
				int num25;
				do
				{
					long num24 = Module1.swe_houses_armc((double)num7 + 1.0 * ((double)num23 / 1000.0), curLat, array[0], 80, ref array12[0], ref array11[0]);
					array5[num23] = array12[1];
					num23++;
					num25 = num23;
					num6 = 1000;
				}
				while (num25 <= num6);
				int num26 = 0;
				int num27;
				do
				{
					if ((array5[num26] <= num2) & (array5[num26 + 1] > num2))
					{
						num16 = (double)num7 + 1.0 * ((double)num26 / 1000.0);
					}
					num26++;
					num27 = num26;
					num6 = 999;
				}
				while (num27 <= num6);
				double[] array13 = new double[11];
				double[] array14 = new double[13];
				int num28 = 0;
				int num30;
				do
				{
					long num29 = Module1.swe_houses_armc(num16 + 0.001 * ((double)num28 / 1000.0), curLat, array[0], 80, ref array14[0], ref array13[0]);
					array6[num28] = array14[1];
					num28++;
					num30 = num28;
					num6 = 1000;
				}
				while (num30 <= num6);
				int num31 = 0;
				int num32;
				do
				{
					if ((array6[num31] <= num2) & (array6[num31 + 1] > num2))
					{
						armc = num16 + 0.001 * ((double)(num31 + 1) / 1000.0);
					}
					num31++;
					num32 = num31;
					num6 = 999;
				}
				while (num32 <= num6);
			}
			double[] array15 = new double[11];
			double[] array16 = new double[13];
			long num33 = Module1.swe_houses_armc(armc, curLat, array[0], 80, ref array16[0], ref array15[0]);
			double[] array17 = new double[13]
			{
				0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0,
				0.0, 0.0, 0.0
			};
			int num34 = 1;
			int num35;
			do
			{
				array17[num34] = array16[num34];
				num34++;
				num35 = num34;
				num6 = 12;
			}
			while (num35 <= num6);
			return array17;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected O, but got Unknown
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0210: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		RP.Rows.Clear();
		RP.RowTemplate.Height = MySettingsProperty.Settings.height;
		isTru = true;
		if (Operators.CompareString(CmbLang.Text, "English", false) == 0)
		{
			modGlobal.assignGlobal();
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman old style", 8f, (FontStyle)0);
			DataGridView rP = RP;
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			rP.Columns[0].HeaderText = "CS";
			rP.Columns[1].HeaderText = "Sgl";
			rP.Columns[2].HeaderText = "Das";
			rP.Columns[3].HeaderText = "Bhu";
			rP.Columns[4].HeaderText = "Ant";
			rP.Columns[5].HeaderText = "D.M.S";
			rP.Columns[6].HeaderText = "Plan";
			rP.Columns[7].HeaderText = "Oc";
			rP.Columns[8].HeaderText = "Sgl";
			rP.Columns[9].HeaderText = "Stl";
			rP.Columns[10].HeaderText = "Sbl";
			rP.Columns[11].HeaderText = "Ssl";
			rP = null;
		}
		else
		{
			modGlobal.assignGlobal_SMtamil();
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView rP2 = RP;
			rP2.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9.5f, (FontStyle)0);
			rP2.Columns[0].HeaderText = "gh";
			rP2.Columns[1].HeaderText = "tPL";
			rP2.Columns[2].HeaderText = "jrh";
			rP2.Columns[3].HeaderText = "Gj;";
			rP2.Columns[4].HeaderText = "me;";
			rP2.Columns[5].HeaderText = "gh.f.tp";
			rP2.Columns[6].HeaderText = "fpuf";
			rP2.Columns[7].HeaderText = ",U";
			rP2.Columns[8].HeaderText = "tPL";
			rP2.Columns[9].HeaderText = "el;";
			rP2.Columns[10].HeaderText = "cg";
			rP2.Columns[11].HeaderText = "cc";
			rP2 = null;
		}
		A01_calcKPNatal_01();
		A00_calcCurrent();
		C02_RPCurrent();
	}

	private void A01_calcKPNatal_01()
	{
		int num = Conversions.ToInteger(cmbDayCur.Text);
		int num2 = Conversions.ToInteger(cmbMonthCur.Text);
		int num3 = Conversions.ToInteger(cmbYearCur.Text);
		int num4 = Conversions.ToInteger(cmbHHCur.Text);
		int num5 = Conversions.ToInteger(cmbMMCur.Text);
		int num6 = Conversions.ToInteger(cmbSSCur.Text);
		int num7 = 0;
		int num8 = 0;
		string text = Conversions.ToString(0);
		int num9 = Conversions.ToInteger(cmbTZHHCur.Text);
		int num10 = Conversions.ToInteger(cmbTZMMCur.Text);
		string text2 = cmbTZPMCur.Text;
		int num11 = Conversions.ToInteger(cmbLondegCur.Text);
		int num12 = Conversions.ToInteger(cmbLonMMCur.Text);
		string text3 = cmbLonEWCur.Text;
		int num13 = Conversions.ToInteger(cmbLatDDCur.Text);
		int num14 = Conversions.ToInteger(cmbLatMMCur.Text);
		string text4 = cmbLatNSCur.Text;
		if (isGeo)
		{
			string text5 = " (Geocentric)";
		}
		else
		{
			string text5 = " (Geographic)";
		}
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num15 = (double)num7 + (double)num8 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num15 *= -1.0;
		}
		double num16 = (double)num9 + (double)num10 / 60.0;
		if (Operators.CompareString(text2, "-", false) == 0)
		{
			num16 *= -1.0;
		}
		int num17 = default(int);
		double num18 = (double)num13 + (double)num14 / 60.0 + (double)num17 / 3600.0;
		if (isGeo)
		{
			num18 = ModFunc.kp_GeoCorr(num18);
		}
		if (Operators.CompareString(Strings.UCase(text4), "S", false) == 0)
		{
			num18 *= -1.0;
		}
		int num19 = default(int);
		double num20 = (double)num11 + (double)num12 / 60.0 + (double)num19 / 3600.0;
		if (Operators.CompareString(Strings.UCase(text3), "W", false) == 0)
		{
			num20 *= -1.0;
		}
		double num21 = (julDateLocal = Module1.swe_julday(num3, num2, num, ihour, 1)) - num16 / 24.0 + num15 / 24.0;
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
		double num22 = ModFunc.KB_Ayanamsa(num21);
		kpAyan = num22;
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		double[] array4 = new double[13];
		long num23 = Module1.swe_houses(num21, num18, num20, 80, ref hCusCur[0], ref array3[0]);
		byte b = 0;
		byte num24;
		byte b2;
		do
		{
			checked
			{
				hCusCur[b] = ModHpFunc.hp_Rnd0To360v(hCusCur[b + 1] - kpAyan);
				b = (byte)unchecked((uint)(b + 1));
				num24 = b;
				b2 = 11;
			}
		}
		while ((uint)num24 <= (uint)b2);
		byte b3 = 0;
		byte num25;
		do
		{
			checked
			{
				hcuspi[b3 + 1] = hCusCur[b3];
				hCusp[b3 + 1] = hCusCur[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num25 = b3;
				b2 = 11;
			}
		}
		while ((uint)num25 <= (uint)b2);
	}
}
