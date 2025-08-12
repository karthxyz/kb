using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.PowerPacks.Printing;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class _249Hourly : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("RP")]
	private DataGridView _RP;

	[AccessedThroughProperty("txtLatSec")]
	private ComboBox _txtLatSec;

	[AccessedThroughProperty("txtLonSec")]
	private ComboBox _txtLonSec;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridView7")]
	private DataGridView _DataGridView7;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("CmbHorNo")]
	private ComboBox _CmbHorNo;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("PrintForm1")]
	private PrintForm _PrintForm1;

	[AccessedThroughProperty("txtLatNSCur")]
	private ComboBox _txtLatNSCur;

	[AccessedThroughProperty("txtLatDDCur")]
	private ComboBox _txtLatDDCur;

	[AccessedThroughProperty("HorYearCur")]
	private ComboBox _HorYearCur;

	[AccessedThroughProperty("txtLonEWCur")]
	private ComboBox _txtLonEWCur;

	[AccessedThroughProperty("txtLatMMCur")]
	private ComboBox _txtLatMMCur;

	[AccessedThroughProperty("txtLonMMCur")]
	private ComboBox _txtLonMMCur;

	[AccessedThroughProperty("txtLonDDCur")]
	private ComboBox _txtLonDDCur;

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

	[AccessedThroughProperty("HorMonthCur")]
	private ComboBox _HorMonthCur;

	[AccessedThroughProperty("HorDayCur")]
	private ComboBox _HorDayCur;

	[AccessedThroughProperty("_249Hor")]
	private DataGridView __249Hor;

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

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

	[AccessedThroughProperty("Bhu")]
	private DataGridViewTextBoxColumn _Bhu;

	[AccessedThroughProperty("DataGridViewTextBoxColumn22")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn22;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("DataGridViewTextBoxColumn29")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn29;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn25")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn25;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	private int old;

	public double[] juldateGMT_G;

	private double[] juldateGMT_H;

	private double[] juldateGMT_I;

	private double[] juldateGMT_J;

	private string lag;

	private bool isHorary;

	private int sNo249Hor;

	private int rotVal;

	private int dsel;

	private int bsel;

	private int asel;

	private int ssel;

	private bool isGeo;

	private bool isTru;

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

	private string dbpathandfilename;

	private OleDbConnection con;

	private DataSet ds;

	private OleDbDataAdapter da;

	private string sql;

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

	internal virtual ComboBox txtLatSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLatSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLatSec = value;
		}
	}

	internal virtual ComboBox txtLonSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtLonSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtLonSec = value;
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
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView5_CellContentClick);
			DataGridViewCellEventHandler val2 = new DataGridViewCellEventHandler(DataGridView5_CellClick);
			if (_DataGridView5 != null)
			{
				_DataGridView5.CellContentClick -= val;
				_DataGridView5.CellClick -= val2;
			}
			_DataGridView5 = value;
			if (_DataGridView5 != null)
			{
				_DataGridView5.CellContentClick += val;
				_DataGridView5.CellClick += val2;
			}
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
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView4_CellContentClick);
			if (_DataGridView4 != null)
			{
				_DataGridView4.CellContentClick -= val;
			}
			_DataGridView4 = value;
			if (_DataGridView4 != null)
			{
				_DataGridView4.CellContentClick += val;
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
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView6_CellContentClick);
			DataGridViewCellEventHandler val2 = new DataGridViewCellEventHandler(DataGridView6_CellClick);
			if (_DataGridView6 != null)
			{
				_DataGridView6.CellContentClick -= val;
				_DataGridView6.CellClick -= val2;
			}
			_DataGridView6 = value;
			if (_DataGridView6 != null)
			{
				_DataGridView6.CellContentClick += val;
				_DataGridView6.CellClick += val2;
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

	internal virtual ComboBox CmbHorNo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CmbHorNo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CmbHorNo = value;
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

	internal virtual PrintForm PrintForm1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintForm1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PrintForm1 = value;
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

	internal virtual ComboBox HorYearCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _HorYearCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HorYearCur = value;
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

	internal virtual ComboBox HorMonthCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _HorMonthCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HorMonthCur = value;
		}
	}

	internal virtual ComboBox HorDayCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _HorDayCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HorDayCur = value;
		}
	}

	internal virtual DataGridView _249Hor
	{
		[DebuggerNonUserCode]
		get
		{
			return __249Hor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			__249Hor = value;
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

	public _249Hourly()
	{
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected O, but got Unknown
		((Form)this).Load += Hora_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		old = checked((int)Math.Round(VBMath.Rnd()));
		juldateGMT_G = new double[16];
		juldateGMT_H = new double[101];
		juldateGMT_I = new double[101];
		juldateGMT_J = new double[101];
		hCusCur = new double[12];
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
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0050: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected O, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected O, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Expected O, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected O, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected O, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected O, but got Unknown
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected O, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_014a: Expected O, but got Unknown
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected O, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected O, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Expected O, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected O, but got Unknown
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Expected O, but got Unknown
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Expected O, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ce: Expected O, but got Unknown
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01da: Expected O, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected O, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected O, but got Unknown
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Expected O, but got Unknown
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected O, but got Unknown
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
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Expected O, but got Unknown
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8b: Expected O, but got Unknown
		//IL_0b38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Expected O, but got Unknown
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c20: Expected O, but got Unknown
		//IL_0cc4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cce: Expected O, but got Unknown
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Expected O, but got Unknown
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Expected O, but got Unknown
		//IL_102d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1037: Expected O, but got Unknown
		//IL_10f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1101: Expected O, but got Unknown
		//IL_12f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fc: Expected O, but got Unknown
		//IL_1398: Unknown result type (might be due to invalid IL or missing references)
		//IL_13a2: Expected O, but got Unknown
		//IL_1450: Unknown result type (might be due to invalid IL or missing references)
		//IL_145a: Expected O, but got Unknown
		//IL_1649: Unknown result type (might be due to invalid IL or missing references)
		//IL_1653: Expected O, but got Unknown
		//IL_16f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1701: Expected O, but got Unknown
		//IL_17b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c1: Expected O, but got Unknown
		//IL_19a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ac: Expected O, but got Unknown
		//IL_1a52: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5c: Expected O, but got Unknown
		//IL_1b1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b24: Expected O, but got Unknown
		//IL_1be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf1: Expected O, but got Unknown
		//IL_1c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c29: Expected O, but got Unknown
		//IL_1cd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ce0: Expected O, but got Unknown
		//IL_1d9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1da4: Expected O, but got Unknown
		//IL_1e4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e58: Expected O, but got Unknown
		//IL_1f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0f: Expected O, but got Unknown
		//IL_1fbc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fc6: Expected O, but got Unknown
		//IL_2073: Unknown result type (might be due to invalid IL or missing references)
		//IL_207d: Expected O, but got Unknown
		//IL_212a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2134: Expected O, but got Unknown
		//IL_21ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f8: Expected O, but got Unknown
		//IL_22a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22af: Expected O, but got Unknown
		//IL_235c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2366: Expected O, but got Unknown
		//IL_2413: Unknown result type (might be due to invalid IL or missing references)
		//IL_241d: Expected O, but got Unknown
		//IL_24c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_24d1: Expected O, but got Unknown
		//IL_257b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2585: Expected O, but got Unknown
		//IL_262f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2639: Expected O, but got Unknown
		//IL_2ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2cb2: Expected O, but got Unknown
		components = new Container();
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(_249Hourly));
		DataGridViewCellStyle val18 = new DataGridViewCellStyle();
		Button2 = new Button();
		RP = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		txtLatSec = new ComboBox();
		txtLonSec = new ComboBox();
		ComboBox1 = new ComboBox();
		DataGridView5 = new DataGridView();
		Bhu = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn22 = new DataGridViewTextBoxColumn();
		DataGridView4 = new DataGridView();
		Column2 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		DataGridView7 = new DataGridView();
		Column18 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn29 = new DataGridViewTextBoxColumn();
		DataGridView6 = new DataGridView();
		Column17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn25 = new DataGridViewTextBoxColumn();
		Button1 = new Button();
		CmbHorNo = new ComboBox();
		Button3 = new Button();
		PrintForm1 = new PrintForm(components);
		txtLatNSCur = new ComboBox();
		txtLatDDCur = new ComboBox();
		HorYearCur = new ComboBox();
		txtLonEWCur = new ComboBox();
		txtLatMMCur = new ComboBox();
		txtLonMMCur = new ComboBox();
		txtLonDDCur = new ComboBox();
		txtTZMMCur = new ComboBox();
		txtTZHHCur = new ComboBox();
		txtTZPMCur = new ComboBox();
		txtSSCur = new ComboBox();
		txtMMCur = new ComboBox();
		txtHHCur = new ComboBox();
		HorMonthCur = new ComboBox();
		HorDayCur = new ComboBox();
		_249Hor = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Sgn = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		CmbLang = new ComboBox();
		Button4 = new Button();
		TextBox1 = new TextBox();
		((ISupportInitialize)RP).BeginInit();
		((ISupportInitialize)DataGridView5).BeginInit();
		((ISupportInitialize)DataGridView4).BeginInit();
		((ISupportInitialize)DataGridView7).BeginInit();
		((ISupportInitialize)DataGridView6).BeginInit();
		((ISupportInitialize)_249Hor).BeginInit();
		((Control)this).SuspendLayout();
		((ButtonBase)Button2).BackColor = Color.Green;
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		((Control)Button2).Font = new Font("Bookman Old Style", 8f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button2).ForeColor = SystemColors.ControlLightLight;
		Button button = Button2;
		Point location = new Point(948, 15);
		((Control)button).Location = location;
		((Control)Button2).Name = "Button2";
		Button button2 = Button2;
		Size size = new Size(52, 23);
		((Control)button2).Size = size;
		((Control)Button2).TabIndex = 133;
		((ButtonBase)Button2).Text = "Print";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		RP.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)10;
		RP.AutoSizeRowsMode = (DataGridViewAutoSizeRowsMode)7;
		RP.BackgroundColor = SystemColors.ControlLight;
		RP.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)DataGridViewTextBoxColumn10,
			(DataGridViewColumn)DataGridViewTextBoxColumn11,
			(DataGridViewColumn)DataGridViewTextBoxColumn12,
			(DataGridViewColumn)DataGridViewTextBoxColumn13
		});
		DataGridView rP = RP;
		location = new Point(414, 49);
		((Control)rP).Location = location;
		((Control)RP).Name = "RP";
		RP.RowHeadersVisible = false;
		val.SelectionBackColor = Color.White;
		val.SelectionForeColor = Color.Black;
		RP.RowsDefaultCellStyle = val;
		RP.ScrollBars = (ScrollBars)0;
		RP.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView rP2 = RP;
		size = new Size(412, 444);
		((Control)rP2).Size = size;
		((Control)RP).TabIndex = 128;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		DataGridViewTextBoxColumn3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		DataGridViewTextBoxColumn4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "BTL";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		DataGridViewTextBoxColumn5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 65;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "SGN";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		DataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		DataGridViewTextBoxColumn10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		DataGridViewTextBoxColumn11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		DataGridViewTextBoxColumn12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		DataGridViewTextBoxColumn13.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Width = 33;
		txtLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatSec.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatSec).FormattingEnabled = true;
		ComboBox obj = txtLatSec;
		location = new Point(415, 14);
		((Control)obj).Location = location;
		((Control)txtLatSec).Name = "txtLatSec";
		ComboBox obj2 = txtLatSec;
		size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)txtLatSec).TabIndex = 127;
		txtLatSec.Text = "0";
		txtLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonSec.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonSec).FormattingEnabled = true;
		ComboBox obj3 = txtLonSec;
		location = new Point(311, 14);
		((Control)obj3).Location = location;
		((Control)txtLonSec).Name = "txtLonSec";
		ComboBox obj4 = txtLonSec;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)txtLonSec).TabIndex = 126;
		txtLonSec.Text = "0";
		ComboBox1.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox1).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox1.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox comboBox = ComboBox1;
		location = new Point(470, 15);
		((Control)comboBox).Location = location;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox2 = ComboBox1;
		size = new Size(301, 22);
		((Control)comboBox2).Size = size;
		((Control)ComboBox1).TabIndex = 125;
		ComboBox1.Text = "Name / Question ? ";
		DataGridView5.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView5.BorderStyle = (BorderStyle)2;
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Control;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		DataGridView5.ColumnHeadersDefaultCellStyle = val2;
		DataGridView5.ColumnHeadersHeight = 20;
		DataGridView5.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Bhu,
			(DataGridViewColumn)DataGridViewTextBoxColumn22
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = SystemColors.HighlightText;
		val3.WrapMode = (DataGridViewTriState)2;
		DataGridView5.DefaultCellStyle = val3;
		DataGridView5.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView5;
		location = new Point(995, 49);
		((Control)dataGridView).Location = location;
		((Control)DataGridView5).Name = "DataGridView5";
		val4.Alignment = (DataGridViewContentAlignment)16;
		val4.BackColor = SystemColors.Control;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = SystemColors.WindowText;
		val4.SelectionBackColor = SystemColors.Highlight;
		val4.SelectionForeColor = SystemColors.HighlightText;
		val4.WrapMode = (DataGridViewTriState)1;
		DataGridView5.RowHeadersDefaultCellStyle = val4;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.RowHeadersWidth = 38;
		val5.ForeColor = Color.FromArgb(0, 0, 192);
		val5.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val5.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView5.RowsDefaultCellStyle = val5;
		DataGridView5.RowTemplate.Height = 16;
		DataGridView5.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView5.ScrollBars = (ScrollBars)0;
		DataGridView5.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView2 = DataGridView5;
		size = new Size(149, 167);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView5).TabIndex = 130;
		((DataGridViewColumn)Bhu).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Bhu).HeaderText = "Bhu";
		((DataGridViewColumn)Bhu).Name = "Bhu";
		Bhu.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Bhu).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).HeaderText = "Start-Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn22).Name = "DataGridViewTextBoxColumn22";
		DataGridViewTextBoxColumn22.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn22).Width = 21;
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView4.BorderStyle = (BorderStyle)2;
		val6.Alignment = (DataGridViewContentAlignment)16;
		val6.BackColor = SystemColors.Control;
		val6.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val6.ForeColor = SystemColors.WindowText;
		val6.SelectionBackColor = SystemColors.Highlight;
		val6.SelectionForeColor = SystemColors.HighlightText;
		val6.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val6;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column16
		});
		val7.Alignment = (DataGridViewContentAlignment)16;
		val7.BackColor = SystemColors.Window;
		val7.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val7.ForeColor = SystemColors.ControlText;
		val7.SelectionBackColor = SystemColors.Highlight;
		val7.SelectionForeColor = SystemColors.HighlightText;
		val7.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val7;
		DataGridView4.EditMode = (DataGridViewEditMode)4;
		DataGridView4.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView4;
		location = new Point(832, 49);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		val8.Alignment = (DataGridViewContentAlignment)16;
		val8.BackColor = SystemColors.Control;
		val8.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val8.ForeColor = SystemColors.WindowText;
		val8.SelectionBackColor = SystemColors.Highlight;
		val8.SelectionForeColor = SystemColors.HighlightText;
		val8.WrapMode = (DataGridViewTriState)1;
		DataGridView4.RowHeadersDefaultCellStyle = val8;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidth = 38;
		val9.ForeColor = Color.FromArgb(0, 0, 192);
		val9.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val9.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView4.RowsDefaultCellStyle = val9;
		DataGridView4.RowTemplate.Height = 16;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)0;
		DataGridView4.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView4 = DataGridView4;
		size = new Size(153, 165);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView4).TabIndex = 129;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column2).HeaderText = "Das";
		((DataGridViewColumn)Column2).Name = "Column2";
		Column2.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column2).Width = 21;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column16).HeaderText = "Start Date";
		((DataGridViewColumn)Column16).Name = "Column16";
		Column16.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column16).Width = 21;
		DataGridView7.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView7.BorderStyle = (BorderStyle)2;
		val10.Alignment = (DataGridViewContentAlignment)16;
		val10.BackColor = SystemColors.Control;
		val10.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val10.ForeColor = SystemColors.WindowText;
		val10.SelectionBackColor = SystemColors.Highlight;
		val10.SelectionForeColor = SystemColors.HighlightText;
		val10.WrapMode = (DataGridViewTriState)1;
		DataGridView7.ColumnHeadersDefaultCellStyle = val10;
		DataGridView7.ColumnHeadersHeight = 20;
		DataGridView7.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column18,
			(DataGridViewColumn)DataGridViewTextBoxColumn29
		});
		val11.Alignment = (DataGridViewContentAlignment)16;
		val11.BackColor = SystemColors.Window;
		val11.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val11.ForeColor = SystemColors.ControlText;
		val11.SelectionBackColor = SystemColors.Highlight;
		val11.SelectionForeColor = SystemColors.HighlightText;
		val11.WrapMode = (DataGridViewTriState)2;
		DataGridView7.DefaultCellStyle = val11;
		DataGridView7.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView7;
		location = new Point(995, 229);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView7).Name = "DataGridView7";
		val12.Alignment = (DataGridViewContentAlignment)16;
		val12.BackColor = SystemColors.Control;
		val12.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val12.ForeColor = SystemColors.WindowText;
		val12.SelectionBackColor = SystemColors.Highlight;
		val12.SelectionForeColor = SystemColors.HighlightText;
		val12.WrapMode = (DataGridViewTriState)1;
		DataGridView7.RowHeadersDefaultCellStyle = val12;
		DataGridView7.RowHeadersVisible = false;
		DataGridView7.RowHeadersWidth = 38;
		val13.ForeColor = Color.FromArgb(0, 0, 192);
		val13.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val13.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView7.RowsDefaultCellStyle = val13;
		DataGridView7.RowTemplate.Height = 16;
		DataGridView7.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView7.ScrollBars = (ScrollBars)0;
		DataGridView7.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView6 = DataGridView7;
		size = new Size(149, 166);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView7).TabIndex = 132;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column18).HeaderText = "Soo";
		((DataGridViewColumn)Column18).Name = "Column18";
		Column18.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column18).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Name = "DataGridViewTextBoxColumn29";
		DataGridViewTextBoxColumn29.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn29).Width = 21;
		DataGridView6.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView6.BorderStyle = (BorderStyle)2;
		val14.Alignment = (DataGridViewContentAlignment)16;
		val14.BackColor = SystemColors.Control;
		val14.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val14.ForeColor = SystemColors.WindowText;
		val14.SelectionBackColor = SystemColors.Highlight;
		val14.SelectionForeColor = SystemColors.HighlightText;
		val14.WrapMode = (DataGridViewTriState)1;
		DataGridView6.ColumnHeadersDefaultCellStyle = val14;
		DataGridView6.ColumnHeadersHeight = 20;
		DataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)DataGridViewTextBoxColumn25
		});
		val15.Alignment = (DataGridViewContentAlignment)16;
		val15.BackColor = SystemColors.Window;
		val15.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val15.ForeColor = SystemColors.ControlText;
		val15.SelectionBackColor = SystemColors.Highlight;
		val15.SelectionForeColor = SystemColors.HighlightText;
		val15.WrapMode = (DataGridViewTriState)2;
		DataGridView6.DefaultCellStyle = val15;
		DataGridView6.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView7 = DataGridView6;
		location = new Point(832, 229);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView6).Name = "DataGridView6";
		val16.Alignment = (DataGridViewContentAlignment)16;
		val16.BackColor = SystemColors.Control;
		val16.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val16.ForeColor = SystemColors.WindowText;
		val16.SelectionBackColor = SystemColors.Highlight;
		val16.SelectionForeColor = SystemColors.HighlightText;
		val16.WrapMode = (DataGridViewTriState)1;
		DataGridView6.RowHeadersDefaultCellStyle = val16;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.RowHeadersWidth = 38;
		val17.ForeColor = Color.FromArgb(0, 0, 192);
		val17.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val17.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView6.RowsDefaultCellStyle = val17;
		DataGridView6.RowTemplate.Height = 16;
		DataGridView6.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView6.ScrollBars = (ScrollBars)0;
		DataGridView6.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView dataGridView8 = DataGridView6;
		size = new Size(153, 166);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView6).TabIndex = 131;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)Column17).HeaderText = "Ant";
		((DataGridViewColumn)Column17).Name = "Column17";
		Column17.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column17).Width = 21;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).AutoSizeMode = (DataGridViewAutoSizeColumnMode)8;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Name = "DataGridViewTextBoxColumn25";
		DataGridViewTextBoxColumn25.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn25).Width = 21;
		((ButtonBase)Button1).BackColor = Color.Green;
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).Font = new Font("Bookman Old Style", 8f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = SystemColors.ControlLightLight;
		Button button3 = Button1;
		location = new Point(888, 16);
		((Control)button3).Location = location;
		((Control)Button1).Name = "Button1";
		Button button4 = Button1;
		size = new Size(56, 23);
		((Control)button4).Size = size;
		((Control)Button1).TabIndex = 124;
		((ButtonBase)Button1).Text = "Horary";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		CmbHorNo.DropDownStyle = (ComboBoxStyle)0;
		((Control)CmbHorNo).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		CmbHorNo.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)CmbHorNo).FormattingEnabled = true;
		ComboBox cmbHorNo = CmbHorNo;
		location = new Point(787, 15);
		((Control)cmbHorNo).Location = location;
		((Control)CmbHorNo).Name = "CmbHorNo";
		ComboBox cmbHorNo2 = CmbHorNo;
		size = new Size(39, 22);
		((Control)cmbHorNo2).Size = size;
		((Control)CmbHorNo).TabIndex = 122;
		CmbHorNo.Text = "1";
		((ButtonBase)Button3).BackColor = Color.Green;
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		((Control)Button3).Font = new Font("Bookman Old Style", 8f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button3).ForeColor = SystemColors.ControlLightLight;
		Button button5 = Button3;
		location = new Point(833, 16);
		((Control)button5).Location = location;
		((Control)Button3).Name = "Button3";
		Button button6 = Button3;
		size = new Size(50, 23);
		((Control)button6).Size = size;
		((Control)Button3).TabIndex = 123;
		((ButtonBase)Button3).Text = "Random";
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		PrintForm1.DocumentName = "document";
		PrintForm1.Form = (Form)(object)this;
		PrintForm1.PrintAction = (PrintAction)2;
		PrintForm1.PrinterSettings = (PrinterSettings)componentResourceManager.GetObject("PrintForm1.PrinterSettings");
		PrintForm1.PrintFileName = null;
		txtLatNSCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatNSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatNSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatNSCur).FormattingEnabled = true;
		ComboBox obj5 = txtLatNSCur;
		location = new Point(439, 14);
		((Control)obj5).Location = location;
		((Control)txtLatNSCur).Name = "txtLatNSCur";
		ComboBox obj6 = txtLatNSCur;
		size = new Size(25, 22);
		((Control)obj6).Size = size;
		((Control)txtLatNSCur).TabIndex = 121;
		txtLatNSCur.Text = "N";
		txtLatDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatDDCur).FormattingEnabled = true;
		ComboBox obj7 = txtLatDDCur;
		location = new Point(367, 14);
		((Control)obj7).Location = location;
		((Control)txtLatDDCur).Name = "txtLatDDCur";
		ComboBox obj8 = txtLatDDCur;
		size = new Size(25, 22);
		((Control)obj8).Size = size;
		((Control)txtLatDDCur).TabIndex = 119;
		txtLatDDCur.Text = "13";
		HorYearCur.DropDownStyle = (ComboBoxStyle)0;
		HorYearCur.FlatStyle = (FlatStyle)3;
		((Control)HorYearCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		HorYearCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)HorYearCur).FormattingEnabled = true;
		ComboBox horYearCur = HorYearCur;
		location = new Point(57, 14);
		((Control)horYearCur).Location = location;
		((Control)HorYearCur).Name = "HorYearCur";
		ComboBox horYearCur2 = HorYearCur;
		size = new Size(35, 22);
		((Control)horYearCur2).Size = size;
		((Control)HorYearCur).TabIndex = 109;
		HorYearCur.Text = "2016";
		txtLonEWCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonEWCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonEWCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonEWCur).FormattingEnabled = true;
		ComboBox obj9 = txtLonEWCur;
		location = new Point(335, 14);
		((Control)obj9).Location = location;
		((Control)txtLonEWCur).Name = "txtLonEWCur";
		ComboBox obj10 = txtLonEWCur;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)txtLonEWCur).TabIndex = 118;
		txtLonEWCur.Text = "E";
		txtLatMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatMMCur).FormattingEnabled = true;
		ComboBox obj11 = txtLatMMCur;
		location = new Point(391, 14);
		((Control)obj11).Location = location;
		((Control)txtLatMMCur).Name = "txtLatMMCur";
		ComboBox obj12 = txtLatMMCur;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
		((Control)txtLatMMCur).TabIndex = 120;
		txtLatMMCur.Text = "5";
		txtLonMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonMMCur).FormattingEnabled = true;
		ComboBox obj13 = txtLonMMCur;
		location = new Point(287, 14);
		((Control)obj13).Location = location;
		((Control)txtLonMMCur).Name = "txtLonMMCur";
		ComboBox obj14 = txtLonMMCur;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)txtLonMMCur).TabIndex = 117;
		txtLonMMCur.Text = "5";
		txtLonDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonDDCur).FormattingEnabled = true;
		ComboBox obj15 = txtLonDDCur;
		location = new Point(253, 14);
		((Control)obj15).Location = location;
		((Control)txtLonDDCur).Name = "txtLonDDCur";
		ComboBox obj16 = txtLonDDCur;
		size = new Size(35, 22);
		((Control)obj16).Size = size;
		((Control)txtLonDDCur).TabIndex = 116;
		txtLonDDCur.Text = "80";
		txtTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZMMCur).FormattingEnabled = true;
		ComboBox obj17 = txtTZMMCur;
		location = new Point(222, 14);
		((Control)obj17).Location = location;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		ComboBox obj18 = txtTZMMCur;
		size = new Size(25, 22);
		((Control)obj18).Size = size;
		((Control)txtTZMMCur).TabIndex = 115;
		txtTZMMCur.Text = "30";
		txtTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		txtTZHHCur.FlatStyle = (FlatStyle)3;
		((Control)txtTZHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZHHCur).FormattingEnabled = true;
		ComboBox obj19 = txtTZHHCur;
		location = new Point(198, 14);
		((Control)obj19).Location = location;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		ComboBox obj20 = txtTZHHCur;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)txtTZHHCur).TabIndex = 114;
		txtTZHHCur.Text = "05";
		txtTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZPMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZPMCur).FormattingEnabled = true;
		ComboBox obj21 = txtTZPMCur;
		location = new Point(174, 14);
		((Control)obj21).Location = location;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		ComboBox obj22 = txtTZPMCur;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)txtTZPMCur).TabIndex = 113;
		txtTZPMCur.Text = "+";
		txtSSCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtSSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtSSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtSSCur).FormattingEnabled = true;
		ComboBox obj23 = txtSSCur;
		location = new Point(145, 14);
		((Control)obj23).Location = location;
		((Control)txtSSCur).Name = "txtSSCur";
		ComboBox obj24 = txtSSCur;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)txtSSCur).TabIndex = 112;
		txtSSCur.Text = "00";
		txtMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMMCur).FormattingEnabled = true;
		ComboBox obj25 = txtMMCur;
		location = new Point(121, 14);
		((Control)obj25).Location = location;
		((Control)txtMMCur).Name = "txtMMCur";
		ComboBox obj26 = txtMMCur;
		size = new Size(25, 22);
		((Control)obj26).Size = size;
		((Control)txtMMCur).TabIndex = 111;
		txtMMCur.Text = "30";
		txtHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtHHCur).FormattingEnabled = true;
		ComboBox obj27 = txtHHCur;
		location = new Point(97, 14);
		((Control)obj27).Location = location;
		((Control)txtHHCur).Name = "txtHHCur";
		ComboBox obj28 = txtHHCur;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)txtHHCur).TabIndex = 110;
		txtHHCur.Text = "05";
		HorMonthCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)HorMonthCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		HorMonthCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)HorMonthCur).FormattingEnabled = true;
		ComboBox horMonthCur = HorMonthCur;
		location = new Point(33, 14);
		((Control)horMonthCur).Location = location;
		((Control)HorMonthCur).Name = "HorMonthCur";
		ComboBox horMonthCur2 = HorMonthCur;
		size = new Size(25, 22);
		((Control)horMonthCur2).Size = size;
		((Control)HorMonthCur).TabIndex = 108;
		HorMonthCur.Text = "08";
		HorDayCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)HorDayCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		HorDayCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)HorDayCur).FormattingEnabled = true;
		ComboBox horDayCur = HorDayCur;
		location = new Point(9, 14);
		((Control)horDayCur).Location = location;
		((Control)HorDayCur).Name = "HorDayCur";
		ComboBox horDayCur2 = HorDayCur;
		size = new Size(25, 22);
		((Control)horDayCur2).Size = size;
		((Control)HorDayCur).TabIndex = 107;
		HorDayCur.Text = "13";
		_249Hor.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)10;
		_249Hor.AutoSizeRowsMode = (DataGridViewAutoSizeRowsMode)7;
		_249Hor.BackgroundColor = SystemColors.ControlLight;
		_249Hor.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Sgn,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column9
		});
		DataGridView obj29 = _249Hor;
		location = new Point(8, 49);
		((Control)obj29).Location = location;
		((Control)_249Hor).Name = "_249Hor";
		_249Hor.RowHeadersVisible = false;
		val18.SelectionBackColor = Color.White;
		val18.SelectionForeColor = Color.Black;
		_249Hor.RowsDefaultCellStyle = val18;
		_249Hor.ScrollBars = (ScrollBars)0;
		_249Hor.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView obj30 = _249Hor;
		size = new Size(405, 444);
		((Control)obj30).Size = size;
		((Control)_249Hor).TabIndex = 106;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).HeaderText = "CS";
		((DataGridViewColumn)Column1).MinimumWidth = 3;
		((DataGridViewColumn)Column1).Name = "Column1";
		Column1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column1).Width = 33;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column3).HeaderText = "SGL";
		((DataGridViewColumn)Column3).MinimumWidth = 4;
		((DataGridViewColumn)Column3).Name = "Column3";
		Column3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column3).Width = 33;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column5).HeaderText = "DSL";
		((DataGridViewColumn)Column5).MinimumWidth = 4;
		((DataGridViewColumn)Column5).Name = "Column5";
		Column5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column5).Width = 33;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column4).HeaderText = "BTL";
		((DataGridViewColumn)Column4).MinimumWidth = 4;
		((DataGridViewColumn)Column4).Name = "Column4";
		Column4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column4).Width = 33;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column7).HeaderText = "Deg";
		((DataGridViewColumn)Column7).MinimumWidth = 10;
		((DataGridViewColumn)Column7).Name = "Column7";
		Column7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column7).Width = 65;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column8).HeaderText = "Plan";
		((DataGridViewColumn)Column8).MinimumWidth = 6;
		((DataGridViewColumn)Column8).Name = "Column8";
		Column8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column8).Width = 40;
		((DataGridViewColumn)Sgn).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Sgn).HeaderText = "SGN";
		((DataGridViewColumn)Sgn).Name = "Sgn";
		Sgn.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Sgn).Width = 33;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column10).HeaderText = "SGL";
		((DataGridViewColumn)Column10).MinimumWidth = 4;
		((DataGridViewColumn)Column10).Name = "Column10";
		Column10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column10).Width = 33;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column11).HeaderText = "STL";
		((DataGridViewColumn)Column11).MinimumWidth = 4;
		((DataGridViewColumn)Column11).Name = "Column11";
		Column11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column11).Width = 33;
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column12).HeaderText = "SBL";
		((DataGridViewColumn)Column12).MinimumWidth = 4;
		((DataGridViewColumn)Column12).Name = "Column12";
		Column12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column12).Width = 33;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column9).HeaderText = "SSB";
		((DataGridViewColumn)Column9).Name = "Column9";
		Column9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column9).Width = 33;
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "Tamil", "English" });
		ComboBox cmbLang = CmbLang;
		location = new Point(1069, 16);
		((Control)cmbLang).Location = location;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang2 = CmbLang;
		size = new Size(75, 21);
		((Control)cmbLang2).Size = size;
		((Control)CmbLang).TabIndex = 134;
		CmbLang.Text = "English";
		((ButtonBase)Button4).BackColor = Color.Green;
		((ButtonBase)Button4).FlatStyle = (FlatStyle)0;
		((Control)Button4).Font = new Font("Bookman Old Style", 8f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button4).ForeColor = SystemColors.ControlLightLight;
		Button button7 = Button4;
		location = new Point(1006, 15);
		((Control)button7).Location = location;
		((Control)Button4).Name = "Button4";
		Button button8 = Button4;
		size = new Size(52, 23);
		((Control)button8).Size = size;
		((Control)Button4).TabIndex = 135;
		((ButtonBase)Button4).Text = "Save";
		((ButtonBase)Button4).UseVisualStyleBackColor = false;
		TextBox textBox = TextBox1;
		location = new Point(832, 401);
		((Control)textBox).Location = location;
		TextBox1.Multiline = true;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox2 = TextBox1;
		size = new Size(312, 93);
		((Control)textBox2).Size = size;
		((Control)TextBox1).TabIndex = 137;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.Thistle;
		size = new Size(1154, 506);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)TextBox1);
		((Control)this).Controls.Add((Control)(object)Button4);
		((Control)this).Controls.Add((Control)(object)CmbLang);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)RP);
		((Control)this).Controls.Add((Control)(object)txtLatSec);
		((Control)this).Controls.Add((Control)(object)txtLonSec);
		((Control)this).Controls.Add((Control)(object)ComboBox1);
		((Control)this).Controls.Add((Control)(object)DataGridView5);
		((Control)this).Controls.Add((Control)(object)DataGridView4);
		((Control)this).Controls.Add((Control)(object)DataGridView7);
		((Control)this).Controls.Add((Control)(object)DataGridView6);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)CmbHorNo);
		((Control)this).Controls.Add((Control)(object)Button3);
		((Control)this).Controls.Add((Control)(object)txtLatNSCur);
		((Control)this).Controls.Add((Control)(object)txtLatDDCur);
		((Control)this).Controls.Add((Control)(object)HorYearCur);
		((Control)this).Controls.Add((Control)(object)txtLonEWCur);
		((Control)this).Controls.Add((Control)(object)txtLatMMCur);
		((Control)this).Controls.Add((Control)(object)txtLonMMCur);
		((Control)this).Controls.Add((Control)(object)txtLonDDCur);
		((Control)this).Controls.Add((Control)(object)txtTZMMCur);
		((Control)this).Controls.Add((Control)(object)txtTZHHCur);
		((Control)this).Controls.Add((Control)(object)txtTZPMCur);
		((Control)this).Controls.Add((Control)(object)txtSSCur);
		((Control)this).Controls.Add((Control)(object)txtMMCur);
		((Control)this).Controls.Add((Control)(object)txtHHCur);
		((Control)this).Controls.Add((Control)(object)HorMonthCur);
		((Control)this).Controls.Add((Control)(object)HorDayCur);
		((Control)this).Controls.Add((Control)(object)_249Hor);
		((Control)this).Name = "_249Hourly";
		((Form)this).Text = "249 Hourly Prediction Chart";
		((ISupportInitialize)RP).EndInit();
		((ISupportInitialize)DataGridView5).EndInit();
		((ISupportInitialize)DataGridView4).EndInit();
		((ISupportInitialize)DataGridView7).EndInit();
		((ISupportInitialize)DataGridView6).EndInit();
		((ISupportInitialize)_249Hor).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Hora_Load(object sender, EventArgs e)
	{
		txtHHCur.Text = MyProject.Forms.frmClientInput.txtHHCur.Text;
		txtMMCur.Text = MyProject.Forms.frmClientInput.txtMMCur.Text;
		txtSSCur.Text = MyProject.Forms.frmClientInput.txtSSCur.Text;
		HorDayCur.Text = MyProject.Forms.frmClientInput.txtDayCur.Text;
		HorMonthCur.Text = MyProject.Forms.frmClientInput.txtMonthCur.Text;
		HorYearCur.Text = MyProject.Forms.frmClientInput.txtYearCur.Text;
		txtLonDDCur.Text = MyProject.Forms.frmClientInput.txtLonDDCur.Text;
		txtLonMMCur.Text = MyProject.Forms.frmClientInput.txtLonMMCur.Text;
		txtLonEWCur.Text = MyProject.Forms.frmClientInput.txtLonEWCur.Text;
		txtLatDDCur.Text = MyProject.Forms.frmClientInput.txtLatDDCur.Text;
		txtLatMMCur.Text = MyProject.Forms.frmClientInput.txtLatMMCur.Text;
		txtLatNSCur.Text = MyProject.Forms.frmClientInput.txtLatNSCur.Text;
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		CmbHorNo.Text = Conversions.ToString(Rand(1, 249));
	}

	private void A01_calcKPNatal()
	{
		string text = "";
		string text2 = "";
		string text3 = "";
		string text4 = "";
		if (isHorary)
		{
			string text5 = "";
			string text6 = "";
			string text7 = "";
			text5 = Strings.Trim(txtTZPMCur.Text);
			int num = Conversions.ToInteger(txtTZHHCur.Text);
			int num2 = Conversions.ToInteger(txtTZMMCur.Text);
			int num3 = Conversions.ToInteger(txtLonDDCur.Text);
			int num4 = Conversions.ToInteger(txtLonMMCur.Text);
			text6 = Strings.Trim(txtLonEWCur.Text);
			int num5 = Conversions.ToInteger(txtLatDDCur.Text);
			int num6 = Conversions.ToInteger(txtLatMMCur.Text);
			text7 = Strings.Trim(txtLatNSCur.Text);
		}
		int num7 = default(int);
		int num8 = default(int);
		int num9 = default(int);
		int num10 = default(int);
		int num11 = default(int);
		int num12 = default(int);
		int num13 = default(int);
		int num14 = default(int);
		int num15 = default(int);
		int num16 = default(int);
		int num17 = default(int);
		int num18 = default(int);
		int num19 = default(int);
		int num20 = default(int);
		int num21 = default(int);
		int num22 = default(int);
		if (isHorary)
		{
			num7 = Conversions.ToInteger(HorDayCur.Text);
			num8 = Conversions.ToInteger(HorMonthCur.Text);
			num9 = Conversions.ToInteger(HorYearCur.Text);
			num10 = Conversions.ToInteger(txtHHCur.Text);
			num11 = Conversions.ToInteger(txtMMCur.Text);
			num12 = Conversions.ToInteger(txtSSCur.Text);
			num13 = 0;
			num14 = 0;
			text = Conversions.ToString(0);
			num15 = Conversions.ToInteger(txtTZHHCur.Text);
			num16 = Conversions.ToInteger(txtTZMMCur.Text);
			text2 = txtTZPMCur.Text;
			num17 = Conversions.ToInteger(txtLonDDCur.Text);
			num18 = Conversions.ToInteger(txtLonMMCur.Text);
			num19 = Conversions.ToInteger(txtLonSec.Text);
			text3 = txtLonEWCur.Text;
			num20 = Conversions.ToInteger(txtLatDDCur.Text);
			num21 = Conversions.ToInteger(txtLatMMCur.Text);
			num22 = Conversions.ToInteger(txtLatSec.Text);
			text4 = txtLatNSCur.Text;
		}
		if (!isHorary)
		{
		}
		if (isGeo)
		{
			string text8 = " (Geocentric)";
		}
		else
		{
			string text8 = " (Geographic)";
		}
		double num23 = (double)num10 + (double)num11 / 60.0 + (double)num12 / 3600.0;
		double num24 = (double)num13 + (double)num14 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num24 *= -1.0;
		}
		double num25 = (double)num15 + (double)num16 / 60.0;
		if (Operators.CompareString(text2, "-", false) == 0)
		{
			num25 *= -1.0;
		}
		double num26 = (double)num20 + (double)num21 / 60.0 + (double)num22 / 3600.0;
		if (isGeo)
		{
			num26 = ModFunc.kp_GeoCorr(num26);
		}
		if (Operators.CompareString(Strings.UCase(text4), "S", false) == 0)
		{
			num26 *= -1.0;
		}
		double num27 = (double)num17 + (double)num18 / 60.0 + (double)num19 / 3600.0;
		if (Operators.CompareString(Strings.UCase(text3), "W", false) == 0)
		{
			num27 *= -1.0;
		}
		double num28 = (julDateLocal = Module1.swe_julday(num9, num8, num7, num23, 1));
		double num29 = num28 - num25 / 24.0 + num24 / 24.0;
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num7) + "-" + Conversions.ToString(num8) + "-" + Conversions.ToString(num9));
		double num30 = (kpAyan = ModFunc.KB_Ayanamsa(num29));
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		checked
		{
			byte b2;
			if (!isHorary)
			{
				long num31 = Module1.swe_houses(num29, num26, num27, 80, ref array[0], ref array3[0]);
			}
			else
			{
				double firstCusNir = ModFunc.kp_Sub249Hor(sNo249Hor);
				double[] array4 = kp_Horar(num29, firstCusNir, num26, num30);
				byte b = 0;
				byte num32;
				do
				{
					array[b] = array4[b];
					b = (byte)unchecked((uint)(b + 1));
					num32 = b;
					b2 = 12;
				}
				while (unchecked((uint)num32 <= (uint)b2));
			}
			byte b3 = 0;
			byte num33;
			do
			{
				hcuspii[b3] = array[b3 + 1];
				array2[b3] = ModHpFunc.hp_Rnd0To360v(array[b3 + 1] - num30);
				b3 = (byte)unchecked((uint)(b3 + 1));
				num33 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num33 <= (uint)b2));
			double[] array5 = new double[12];
			byte b4 = 0;
			byte num34;
			do
			{
				array5[b4] = array2[ModHpFunc.hp_Rnd0To11v(b4 + rotVal)];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num34 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num34 <= (uint)b2));
			byte b5 = 0;
			byte num35;
			do
			{
				hcuspi[b5 + 1] = array5[b5];
				hCusp[b5 + 1] = array5[b5];
				b5 = (byte)unchecked((uint)(b5 + 1));
				num35 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num35 <= (uint)b2));
			byte b6 = 0;
			byte num36;
			do
			{
				hcus[b6] = array5[b6];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num36 = b6;
				b2 = 11;
			}
			while (unchecked((uint)num36 <= (uint)b2));
			double[] array6 = new double[12];
			double[] array7 = new double[12];
			double[] array8 = new double[6];
			string serr = Conversions.ToString(0);
			long num37 = Module1.swe_calc_ut(num29, 0, (int)plntFlg, ref array8[0], ref serr);
			array6[0] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[0] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 1, (int)plntFlg, ref array8[0], ref serr);
			array6[1] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[1] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 4, (int)plntFlg, ref array8[0], ref serr);
			array6[2] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[2] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 2, (int)plntFlg, ref array8[0], ref serr);
			array6[3] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[3] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 5, (int)plntFlg, ref array8[0], ref serr);
			array6[4] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[4] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 3, (int)plntFlg, ref array8[0], ref serr);
			array6[5] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[5] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 6, (int)plntFlg, ref array8[0], ref serr);
			array6[6] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[6] = array8[3];
			if (!isTru)
			{
				num37 = Module1.swe_calc_ut(num29, 10, (int)plntFlg, ref array8[0], ref serr);
				array6[7] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
				array7[7] = array8[3] * -1.0;
			}
			else
			{
				num37 = Module1.swe_calc_ut(num29, 11, (int)plntFlg, ref array8[0], ref serr);
				array6[7] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
				array7[7] = array8[3] * -1.0;
			}
			array6[8] = array6[7] + 180.0;
			if (array6[8] >= 360.0)
			{
				array6[8] -= 360.0;
			}
			array7[8] = 10.0;
			num37 = Module1.swe_calc_ut(num29, 7, (int)plntFlg, ref array8[0], ref serr);
			array6[9] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[9] = array8[3];
			num37 = Module1.swe_calc_ut(num29, 8, (int)plntFlg, ref array8[0], ref serr);
			array6[10] = ModHpFunc.hp_Rnd0To360v(array8[0] - num30);
			array7[10] = array8[3];
			if (!isHorary)
			{
				array6[11] = array2[0] + array6[1] - array6[0];
				if (array6[11] < 0.0)
				{
					array6[11] += 360.0;
				}
				if (array6[11] >= 360.0)
				{
					array6[11] -= 360.0;
				}
				array7[11] = 10.0;
			}
			else
			{
				array6[11] = hCusCur[0] + array6[1] - array6[0];
				if (array6[11] < 0.0)
				{
					array6[11] += 360.0;
				}
				if (array6[11] >= 360.0)
				{
					array6[11] -= 360.0;
				}
				array7[11] = 10.0;
			}
			byte b7 = 0;
			byte num38;
			do
			{
				pPos[b7] = array6[b7];
				b7 = (byte)unchecked((uint)(b7 + 1));
				num38 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num38 <= (uint)b2));
			byte b8 = 0;
			byte num39;
			do
			{
				isRe[b8] = array7[b8];
				b8 = (byte)unchecked((uint)(b8 + 1));
				num39 = b8;
				b2 = 11;
			}
			while (unchecked((uint)num39 <= (uint)b2));
			int[] array9 = new int[12];
			byte b9 = 0;
			byte num40;
			do
			{
				array9[b9] = kp_IncludedHouse(array6[b9]);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num40 = b9;
				b2 = 11;
			}
			while (unchecked((uint)num40 <= (uint)b2));
			byte b10 = 0;
			byte num41;
			do
			{
				incHouse[b10] = array9[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num41 = b10;
				b2 = 11;
			}
			while (unchecked((uint)num41 <= (uint)b2));
			double[] array10 = new double[3] { num27, num26, 0.0 };
			double[] array11 = new double[3];
			string serr2 = Conversions.ToString(0);
			string starname = null;
			long num42 = Module1.swe_rise_trans(num29, 0, ref starname, 0, 1, ref array10[0], 0.0, 0.0, ref array11[0], ref serr2);
			double tjd = array11[0] + num25 / 24.0 - num24 / 24.0;
			long num43 = default(long);
			int iYear = (int)num43;
			long num44 = default(long);
			int iMonth = (int)num44;
			long num45 = default(long);
			int iDay = (int)num45;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num45 = iDay;
			num44 = iMonth;
			num43 = iYear;
			rsReTime = ihour;
			int num46 = Module1.swe_day_of_week(num28);
			stdWeekDay = num46;
			int num47 = ((!(ihour <= num23)) ? Module1.swe_day_of_week(num28 - 1.0) : Module1.swe_day_of_week(num28));
			trdWeekDay = num47;
		}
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

	public void A97_printRTF_eng()
	{
		long[] array = new long[12];
		double[] array2 = new double[12];
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				array2[num] = pPos[num];
				array[num] = Array.IndexOf(array2, array2[num]);
				num++;
				num2 = num;
				num3 = 11;
			}
			while (num2 <= num3);
			int num4 = 0;
			int num8;
			do
			{
				_249Hor.Rows.Add(new object[5]
				{
					Strings.Format((object)(num4 + 1), "00"),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num4], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num4], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num4], isSubSub: false)), 0.0),
					ModHpFunc.hp_FormalDegSh(hcus[num4])
				});
				int num5 = 0;
				int num7;
				do
				{
					int num6 = incHouse[num5];
					if (num6 == num4 + 1)
					{
						_249Hor.Rows.Add(new object[12]
						{
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPos[(int)array[num5]]),
							ModFunc.kp_PlanetName((int)array[num5], isRe[(int)array[num5]]),
							modGlobal.rashiNameTrSh[ModFunc.kp_RashiInt(pPos[(int)array[num5]])],
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPos[num5], isDasa: false), isRe[ModFunc.kp_RashiLordInt(pPos[num5], isDasa: false)]),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPos[(int)array[num5]], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[(int)array[num5]], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[(int)array[num5]], isSubSub: true)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[(int)array[num5]], isSubSub: true)), 0.0)
						});
					}
					num5++;
					num7 = num5;
					num3 = 8;
				}
				while (num7 <= num3);
				num4++;
				num8 = num4;
				num3 = 11;
			}
			while (num8 <= num3);
			MyProject.Forms._249ChartPrint.Label4.Text = lag + modGlobal.rashiNameTr[ModFunc.kp_RashiInt(hcus[0])] + "\r\nDate : " + HorDayCur.Text + "." + HorMonthCur.Text + "." + HorYearCur.Text + "\r\nTime : " + txtHHCur.Text + ":" + txtMMCur.Text + ":" + txtSSCur.Text + "\r\nLon : " + txtLonDDCur.Text + txtLonEWCur.Text + txtLonMMCur.Text + ", Lat : " + txtLatDDCur.Text + txtLatNSCur.Text + txtLatMMCur.Text + "\r\nT.Zone : " + txtTZPMCur.Text + txtTZHHCur.Text + ":" + txtTZMMCur.Text + " GMT\r\nAyanamsa : " + ModHpFunc.hp_FormalDeg(kpAyan);
		}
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
		int iDay = Conversions.ToInteger(HorDayCur.Text);
		int iMonth = Conversions.ToInteger(HorMonthCur.Text);
		int iYear = Conversions.ToInteger(HorYearCur.Text);
		int num7 = Conversions.ToInteger(txtHHCur.Text);
		int num8 = Conversions.ToInteger(txtMMCur.Text);
		int num9 = Conversions.ToInteger(txtSSCur.Text);
		double num10 = (double)num7 + (double)num8 / 60.0 + (double)num9 / 3600.0;
		double num11 = (double)num + (double)num2 / 60.0;
		if (Operators.CompareString(text, "-", false) == 0)
		{
			num11 *= -1.0;
		}
		double num12 = (double)num5 + (double)num6 / 60.0;
		if (isGeo)
		{
			num12 = ModFunc.kp_GeoCorr(num12);
		}
		if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
		{
			num12 *= -1.0;
		}
		double num13 = (double)num3 + (double)num4 / 60.0;
		if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
		{
			num13 *= -1.0;
		}
		double num14 = (julDateLocal = Module1.swe_julday(iYear, iMonth, iDay, num10, 1));
		double tjd_ut = num14 - num11 / 24.0;
		double num15 = ModFunc.KB_Ayanamsa(tjd_ut);
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		long num16 = Module1.swe_houses(tjd_ut, num12, num13, 80, ref array[0], ref array3[0]);
		byte b = 0;
		checked
		{
			byte num17;
			byte b2;
			do
			{
				array2[b] = ModHpFunc.hp_Rnd0To360v(array[b + 1] - num15);
				b = (byte)unchecked((uint)(b + 1));
				num17 = b;
				b2 = 11;
			}
			while (unchecked((uint)num17 <= (uint)b2));
			byte b3 = 0;
			byte num18;
			do
			{
				hCusCur[b3] = array2[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num18 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num18 <= (uint)b2));
			double[] array4 = new double[12];
			double[] array5 = new double[12];
			double[] array6 = new double[6];
			string serr = Conversions.ToString(0);
			plntFlg = 320L;
			long num19 = Module1.swe_calc_ut(tjd_ut, 0, (int)plntFlg, ref array6[0], ref serr);
			array4[0] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[0] = array6[3];
			num19 = Module1.swe_calc_ut(tjd_ut, 1, (int)plntFlg, ref array6[0], ref serr);
			array4[1] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[1] = array6[3];
			num19 = Module1.swe_calc_ut_d(ref tjd_ut, 4, (int)plntFlg, ref array6[0], ref serr);
			array4[2] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[2] = array6[3];
			num19 = Module1.swe_calc_ut(tjd_ut, 2, (int)plntFlg, ref array6[0], ref serr);
			array4[3] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[3] = array6[3];
			num19 = Module1.swe_calc_ut(tjd_ut, 5, (int)plntFlg, ref array6[0], ref serr);
			array4[4] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[4] = array6[3];
			num19 = Module1.swe_calc_ut(tjd_ut, 3, (int)plntFlg, ref array6[0], ref serr);
			array4[5] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[5] = array6[3];
			num19 = Module1.swe_calc_ut(tjd_ut, 6, (int)plntFlg, ref array6[0], ref serr);
			array4[6] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[6] = array6[3];
			if (!isTru)
			{
				num19 = Module1.swe_calc_ut(tjd_ut, 10, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
				array5[7] = array6[3] * -1.0;
			}
			else
			{
				num19 = Module1.swe_calc_ut(tjd_ut, 11, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
				array5[7] = array6[3] * -1.0;
			}
			array4[8] = array4[7] + 180.0;
			if (array4[8] >= 360.0)
			{
				array4[8] -= 360.0;
			}
			array5[8] = 10.0;
			num19 = Module1.swe_calc_ut(tjd_ut, 7, (int)plntFlg, ref array6[0], ref serr);
			array4[9] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
			array5[9] = array6[3];
			num19 = Module1.swe_calc_ut(tjd_ut, 8, (int)plntFlg, ref array6[0], ref serr);
			array4[10] = ModHpFunc.hp_Rnd0To360v(array6[0] - num15);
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
			byte num20;
			do
			{
				pPosCur[b4] = array4[b4];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num20 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num20 <= (uint)b2));
			byte b5 = 0;
			byte num21;
			do
			{
				isReCur[b5] = array5[b5];
				b5 = (byte)unchecked((uint)(b5 + 1));
				num21 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num21 <= (uint)b2));
			double[] array7 = new double[3] { num13, num12, 0.0 };
			double[] array8 = new double[3];
			string serr2 = Conversions.ToString(0);
			double tjd_ut2 = tjd_ut;
			string starname = null;
			long num22 = Module1.swe_rise_trans(tjd_ut2, 0, ref starname, 0, 1, ref array7[0], 0.0, 0.0, ref array8[0], ref serr2);
			double tjd = array8[0] + num11 / 24.0;
			long num23 = default(long);
			int iYear2 = (int)num23;
			long num24 = default(long);
			int iMonth2 = (int)num24;
			long num25 = default(long);
			int iDay2 = (int)num25;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear2, ref iMonth2, ref iDay2, ref ihour);
			num25 = iDay2;
			num24 = iMonth2;
			num23 = iYear2;
			rsReTimeCur = ihour;
			int num26 = Module1.swe_day_of_week(num14);
			stdWeekDayCur = num26;
			int num27 = ((!(ihour <= num10)) ? Module1.swe_day_of_week(num14 - 1.0) : Module1.swe_day_of_week(num14));
			trdWeekDayCur = num27;
		}
	}

	private void C02_RulPlanets()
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
			num5 = 0;
			int num10;
			do
			{
				RP.Rows.Add(new object[5]
				{
					Strings.Format((object)(num5 + 1), "00"),
					ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num5], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num5], isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num5], isSubSub: false)), 0.0),
					ModHpFunc.hp_FormalDegSh(hCusCur[num5])
				});
				int num7 = 0;
				int num9;
				do
				{
					int num8 = incHouse[num7];
					if (num8 == num5 + 1)
					{
						RP.Rows.Add(new object[12]
						{
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[(int)array2[num7]]),
							ModFunc.kp_PlanetName((int)array2[num7], isRe[(int)array2[num7]]),
							modGlobal.rashiNameTrSh[ModFunc.kp_RashiInt(pPosCur[(int)array2[num7]])],
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num7], isDasa: false), isRe[ModFunc.kp_RashiLordInt(pPosCur[num7], isDasa: false)]),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[(int)array2[num7]], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[(int)array2[num7]], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[(int)array2[num7]], isSubSub: true)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[(int)array2[num7]], isSubSub: true)), 0.0)
						});
					}
					num7++;
					num9 = num7;
					num4 = 8;
				}
				while (num9 <= num4);
				num5++;
				num10 = num5;
				num4 = 11;
			}
			while (num10 <= num4);
			MyProject.Forms._249HourlyPrint.Label1.Text = "RP-Asc - " + ModHpFunc.hp_FormalDegSh(hCusCur[0]) + " - " + ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[0], isDasa: false), 0.0) + " - " + ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[0], isDasa: false), 0.0) + " - " + ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[0], isSubSub: false)), 0.0);
		}
	}

	private void A05_calcDasa()
	{
		double num = pPos[1];
		double num2 = julDateLocal;
		double num3 = 365.25;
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
		byte num16;
		do
		{
			checked
			{
				if ((array4[b12] < num) & (num < array4[b12 + 1]))
				{
					num14 = array4[b12];
					double num15 = array4[b12 + 1];
					break;
				}
				b12 = (byte)unchecked((uint)(b12 + 1));
				num16 = b12;
				b3 = 26;
			}
		}
		while ((uint)num16 <= (uint)b3);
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
		double num39 = num2 - num38;
		double[] array9 = new double[9] { num39, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
		byte b33 = 1;
		byte num40;
		do
		{
			checked
			{
				array9[b33] = array9[b33 - 1] + modGlobal.dasaYears[array5[b33 - 1]] * num3;
				b33 = (byte)unchecked((uint)(b33 + 1));
				num40 = b33;
				b3 = 8;
			}
		}
		while ((uint)num40 <= (uint)b3);
		double[,] array10 = new double[9, 9];
		byte b34 = 0;
		byte num42;
		do
		{
			array10[b34, 0] = array9[b34];
			byte b35 = 1;
			checked
			{
				byte num41;
				do
				{
					array10[b34, b35] = array10[b34, b35 - 1] + array[array5[b34], array6[b34, b35 - 1]] * num3;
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
		double[,,] array11 = new double[9, 9, 9];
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
					array11[b36, b37, 0] = array10[b36, b37];
					byte b38 = 1;
					byte num43;
					do
					{
						array11[b36, b37, b38] = array11[b36, b37, b38 - 1] + array2[array5[b36], array6[b36, b37], array7[b36, b37, b38 - 1]] * num3;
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
		double[,,,] array12 = new double[9, 9, 9, 9];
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
						array12[b39, b40, b41, 0] = array11[b39, b40, b41];
						byte b42 = 1;
						byte num46;
						do
						{
							array12[b39, b40, b41, b42] = array12[b39, b40, b41, b42 - 1] + array3[array5[b39], array6[b39, b40], array7[b39, b40, b41], array8[b39, b40, b41, b42 - 1]] * num3;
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
			mDas[b43] = array9[b43];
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
					bDas[b44, b45] = array10[b44, b45];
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
						aDas[b46, b47, b48] = array11[b46, b47, b48];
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
							sDas[b49, b50, b51, b52] = array12[b49, b50, b51, b52];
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

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0851: Unknown result type (might be due to invalid IL or missing references)
		//IL_085b: Expected O, but got Unknown
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_0881: Expected O, but got Unknown
		//IL_089d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a7: Expected O, but got Unknown
		//IL_08c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cd: Expected O, but got Unknown
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Expected O, but got Unknown
		//IL_090f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Expected O, but got Unknown
		//IL_093e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0948: Expected O, but got Unknown
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Expected O, but got Unknown
		//IL_099c: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a6: Expected O, but got Unknown
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d5: Expected O, but got Unknown
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a04: Expected O, but got Unknown
		//IL_0a1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a29: Expected O, but got Unknown
		//IL_0a4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a59: Expected O, but got Unknown
		//IL_0a74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7e: Expected O, but got Unknown
		//IL_0a99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa3: Expected O, but got Unknown
		//IL_0abe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac8: Expected O, but got Unknown
		//IL_0ae3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aed: Expected O, but got Unknown
		//IL_0b08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b12: Expected O, but got Unknown
		//IL_0b2d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b37: Expected O, but got Unknown
		//IL_0b52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5c: Expected O, but got Unknown
		//IL_0b77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Expected O, but got Unknown
		//IL_0b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Expected O, but got Unknown
		//IL_0bc1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Expected O, but got Unknown
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf0: Expected O, but got Unknown
		//IL_0c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c15: Expected O, but got Unknown
		//IL_0d3d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d47: Expected O, but got Unknown
		//IL_0e6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e79: Expected O, but got Unknown
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed1: Expected O, but got Unknown
		//IL_0f1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f29: Expected O, but got Unknown
		//IL_0f77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f81: Expected O, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected O, but got Unknown
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected O, but got Unknown
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_024f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Expected O, but got Unknown
		//IL_027e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Expected O, but got Unknown
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Expected O, but got Unknown
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected O, but got Unknown
		//IL_0302: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Expected O, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Expected O, but got Unknown
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Expected O, but got Unknown
		//IL_0371: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Expected O, but got Unknown
		//IL_0396: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a0: Expected O, but got Unknown
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Expected O, but got Unknown
		//IL_03e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ea: Expected O, but got Unknown
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected O, but got Unknown
		//IL_042a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0434: Expected O, but got Unknown
		//IL_044f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0459: Expected O, but got Unknown
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected O, but got Unknown
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Expected O, but got Unknown
		//IL_05e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Expected O, but got Unknown
		//IL_06ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f6: Expected O, but got Unknown
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Expected O, but got Unknown
		//IL_0794: Unknown result type (might be due to invalid IL or missing references)
		//IL_079e: Expected O, but got Unknown
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Expected O, but got Unknown
		MyProject.Forms._249HourlyPrint.Label3.Text = MyProject.Forms.FrmMain.AstrologerName + "\r\n" + MyProject.Forms.FrmMain.AstrologerAddress;
		_249Hor.Rows.Clear();
		RP.Rows.Clear();
		isHorary = true;
		sNo249Hor = Conversions.ToInteger(CmbHorNo.Text);
		DataGridView4.Rows.Clear();
		DataGridView5.Rows.Clear();
		DataGridView6.Rows.Clear();
		DataGridView7.Rows.Clear();
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			_249Hor.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint._249Hor.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Label1).Font = new Font("SM-Tamil-17", 14f, (FontStyle)0);
			lag = "yf;dk;";
			((Control)MyProject.Forms._249HourlyPrint.Rasi01).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi02).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi03).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi04).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi05).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi06).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi07).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi08).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi09).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi10).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi11).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi12).Font = new Font("SM-Tamil-17", 9f, (FontStyle)0);
			DataGridView rP = RP;
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP.Columns[0].HeaderText = "gh";
			rP.Columns[1].HeaderText = "tPL";
			rP.Columns[2].HeaderText = "jrh";
			rP.Columns[3].HeaderText = "Gj;";
			rP.Columns[4].HeaderText = "gh.f.tp";
			rP.Columns[5].HeaderText = "fpuf";
			rP.Columns[6].HeaderText = ",U";
			rP.Columns[7].HeaderText = "tPL";
			rP.Columns[8].HeaderText = "el;";
			rP.Columns[9].HeaderText = "cg";
			rP.Columns[10].HeaderText = "cc";
			rP = null;
			DataGridView val = _249Hor;
			val.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			val.Columns[0].HeaderText = "gh";
			val.Columns[1].HeaderText = "tPL";
			val.Columns[2].HeaderText = "jrh";
			val.Columns[3].HeaderText = "Gj;";
			val.Columns[4].HeaderText = "gh.f.tp";
			val.Columns[5].HeaderText = "fpuf";
			val.Columns[6].HeaderText = "tPL";
			val.Columns[7].HeaderText = "el;";
			val.Columns[8].HeaderText = "cg";
			val.Columns[9].HeaderText = "cc";
			val = null;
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
		}
		else
		{
			modGlobal.assignGlobal();
			_249Hor.RowTemplate.DefaultCellStyle.Font = new Font("Franklin Gothic Book", 8f, (FontStyle)0);
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Franklin Gothic Book", 8f, (FontStyle)0);
			DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 7f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint._249Hor.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView4.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView5.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView6.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			MyProject.Forms._249HourlyPrint.DataGridView7.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Label1).Font = new Font("Bookman Old", 14f, (FontStyle)0);
			lag = "Asc :";
			((Control)MyProject.Forms._249HourlyPrint.Rasi01).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi02).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi03).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi04).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi05).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi06).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi07).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi08).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi09).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi10).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi11).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			((Control)MyProject.Forms._249HourlyPrint.Rasi12).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			DataGridView rP2 = RP;
			rP2.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 7f, (FontStyle)0);
			rP2.Columns[0].HeaderText = "CS";
			rP2.Columns[1].HeaderText = "SGL";
			rP2.Columns[2].HeaderText = "DSL";
			rP2.Columns[3].HeaderText = "BTL";
			rP2.Columns[4].HeaderText = "D.M.S";
			rP2.Columns[5].HeaderText = "Pln";
			rP2.Columns[6].HeaderText = "SGN";
			rP2.Columns[7].HeaderText = "SGL";
			rP2.Columns[8].HeaderText = "STL";
			rP2.Columns[9].HeaderText = "SBL";
			rP2.Columns[10].HeaderText = "SSL";
			rP2 = null;
			DataGridView val2 = _249Hor;
			val2.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 7f, (FontStyle)0);
			val2.Columns[0].HeaderText = "CS";
			val2.Columns[1].HeaderText = "SGL";
			val2.Columns[2].HeaderText = "DSL";
			val2.Columns[3].HeaderText = "BTL";
			val2.Columns[4].HeaderText = "D.M.S";
			val2.Columns[5].HeaderText = "Pln";
			val2.Columns[6].HeaderText = "SGN";
			val2.Columns[7].HeaderText = "SGL";
			val2.Columns[8].HeaderText = "STL";
			val2.Columns[9].HeaderText = "SBL";
			val2.Columns[10].HeaderText = "SSL";
			val2 = null;
			DataGridView dataGridView5 = DataGridView4;
			dataGridView5.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView5.Columns[0].HeaderText = "Das";
			dataGridView5.Columns[1].HeaderText = "Start Date";
			dataGridView5 = null;
			DataGridView dataGridView6 = DataGridView5;
			dataGridView6.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView6.Columns[0].HeaderText = "Bhu";
			dataGridView6.Columns[1].HeaderText = "Start Date";
			dataGridView6 = null;
			DataGridView dataGridView7 = DataGridView6;
			dataGridView7.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView7.Columns[0].HeaderText = "Ant";
			dataGridView7.Columns[1].HeaderText = "Start Date";
			dataGridView7 = null;
			DataGridView dataGridView8 = DataGridView7;
			dataGridView8.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			dataGridView8.Columns[0].HeaderText = "Soo";
			dataGridView8.Columns[1].HeaderText = "Start Date";
			dataGridView8 = null;
		}
		A01_calcKPNatal();
		A00_calcCurrent();
		C02_RulPlanets();
		A97_printRTF_eng();
		A02_drawChart();
		panchangam_single();
	}

	public int Rand(int min, int max)
	{
		checked
		{
			Random random = new Random(old + DateTime.Now.Millisecond);
			old = random.Next(min, max + Conversions.ToInteger(Interaction.IIf(unchecked(DateTime.Now.Millisecond % 2) == 0, (object)1, (object)0)));
			return old;
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		MyProject.Forms._249HourlyPrint.DataGridView4.Rows.Clear();
		checked
		{
			int num = DataGridView4.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				MyProject.Forms._249HourlyPrint.DataGridView4.Rows.Add((from DataGridViewCell c in (IEnumerable)DataGridView4.Rows[num2].Cells
					select c.Value).ToArray());
				num2++;
			}
			MyProject.Forms._249HourlyPrint.DataGridView5.Rows.Clear();
			int num5 = DataGridView5.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				MyProject.Forms._249HourlyPrint.DataGridView5.Rows.Add((from DataGridViewCell c in (IEnumerable)DataGridView5.Rows[num6].Cells
					select c.Value).ToArray());
				num6++;
			}
			MyProject.Forms._249HourlyPrint.DataGridView6.Rows.Clear();
			int num8 = DataGridView6.Rows.Count - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 > num4)
				{
					break;
				}
				MyProject.Forms._249HourlyPrint.DataGridView6.Rows.Add((from DataGridViewCell c in (IEnumerable)DataGridView6.Rows[num9].Cells
					select c.Value).ToArray());
				num9++;
			}
			MyProject.Forms._249HourlyPrint.DataGridView7.Rows.Clear();
			int num11 = DataGridView7.Rows.Count - 1;
			int num12 = 0;
			while (true)
			{
				int num13 = num12;
				int num4 = num11;
				if (num13 > num4)
				{
					break;
				}
				MyProject.Forms._249HourlyPrint.DataGridView7.Rows.Add((from DataGridViewCell c in (IEnumerable)DataGridView7.Rows[num12].Cells
					select c.Value).ToArray());
				num12++;
			}
			MyProject.Forms._249HourlyPrint._249Hor.Rows.Clear();
			int num14 = _249Hor.Rows.Count - 1;
			int num15 = 0;
			while (true)
			{
				int num16 = num15;
				int num4 = num14;
				if (num16 > num4)
				{
					break;
				}
				MyProject.Forms._249HourlyPrint._249Hor.Rows.Add((from DataGridViewCell c in (IEnumerable)_249Hor.Rows[num15].Cells
					select c.Value).ToArray());
				num15++;
			}
			MyProject.Forms._249HourlyPrint.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Left = 0;
			MyProject.Forms._249HourlyPrint.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Right = 0;
			MyProject.Forms._249HourlyPrint.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Top = 0;
			MyProject.Forms._249HourlyPrint.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Bottom = 0;
			((Control)MyProject.Forms._249HourlyPrint).Show();
			((Control)MyProject.Forms._249HourlyPrint).Focus();
			MyProject.Forms._249HourlyPrint.PrintForm1.Print((Form)(object)MyProject.Forms._249HourlyPrint, (PrintOption)2);
		}
	}

	private void A02_drawChart()
	{
		double[] array = new double[24];
		double[] array2 = new double[24];
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			array[b] = hcus[b];
			array2[b] = hcus[b];
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
		}
		while ((uint)num <= (uint)b2);
		byte b3 = 0;
		byte num2;
		do
		{
			checked
			{
				array[b3 + 12] = pPos[b3];
				array2[b3 + 12] = pPos[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 11;
			}
		}
		while ((uint)num2 <= (uint)b2);
		B01_posSort(array, 0, 23);
		int[] array3 = new int[24];
		byte b4 = 0;
		byte num4;
		do
		{
			byte b5 = 0;
			checked
			{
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
		}
		while ((uint)num4 <= (uint)b2);
		b3 = 0;
		byte num5;
		do
		{
			pPost[b3] = array[b3];
			irdt[b3] = array3[b3];
			checked
			{
				b3 = (byte)unchecked((uint)(b3 + 1));
				num5 = b3;
				b2 = 23;
			}
		}
		while ((uint)num5 <= (uint)b2);
		string[] array4 = new string[24];
		byte b6 = 0;
		byte num6;
		do
		{
			array4[b6] = kp_ChartPrint_I(array[b6], array3[b6]);
			checked
			{
				b6 = (byte)unchecked((uint)(b6 + 1));
				num6 = b6;
				b2 = 23;
			}
		}
		while ((uint)num6 <= (uint)b2);
		if (hcus[0] >= (double)(int)b6)
		{
		}
		double[] array5 = new double[13];
		b = 0;
		byte num7;
		do
		{
			array5[b] = array2[b];
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num7 = b;
				b2 = 11;
			}
		}
		while ((uint)num7 <= (uint)b2);
		B01_posSort(array5, 0, 11);
		double[] array6 = new double[13];
		byte b7 = 0;
		byte num8;
		do
		{
			array6[b7] = array5[b7];
			checked
			{
				b7 = (byte)unchecked((uint)(b7 + 1));
				num8 = b7;
				b2 = 12;
			}
		}
		while ((uint)num8 <= (uint)b2);
		string[] array7 = new string[12];
		byte b8 = 0;
		byte num10;
		do
		{
			byte b9 = 0;
			checked
			{
				byte num9;
				do
				{
					if ((array6[b8] <= array[b9]) & (array[b9] < array6[b8 + 1]))
					{
						array7[b8] = array7[b8] + array4[b9] + " ";
					}
					b9 = (byte)unchecked((uint)(b9 + 1));
					num9 = b9;
					b2 = 23;
				}
				while (unchecked((uint)num9 <= (uint)b2));
				b8 = (byte)unchecked((uint)(b8 + 1));
				num10 = b8;
				b2 = 11;
			}
		}
		while ((uint)num10 <= (uint)b2);
		MyProject.Forms._249HourlyPrint.Rasi12.Text = array7[11];
		MyProject.Forms._249HourlyPrint.Rasi01.Text = array7[0];
		MyProject.Forms._249HourlyPrint.Rasi02.Text = array7[1];
		MyProject.Forms._249HourlyPrint.Rasi03.Text = array7[2];
		MyProject.Forms._249HourlyPrint.Rasi04.Text = array7[3];
		MyProject.Forms._249HourlyPrint.Rasi05.Text = array7[4];
		MyProject.Forms._249HourlyPrint.Rasi06.Text = array7[5];
		MyProject.Forms._249HourlyPrint.Rasi07.Text = array7[6];
		MyProject.Forms._249HourlyPrint.Rasi08.Text = Strings.Trim(array7[7]);
		MyProject.Forms._249HourlyPrint.Rasi09.Text = Strings.Trim(array7[8]);
		MyProject.Forms._249HourlyPrint.Rasi10.Text = array7[9];
		MyProject.Forms._249HourlyPrint.Rasi11.Text = array7[10];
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

	private string kp_ChartPrint_I(double posVal, int idInt)
	{
		if (idInt <= 11)
		{
			if (idInt == 0)
			{
				return "Asc " + ModHpFunc.hp_FormalDegSh(posVal);
			}
			return " " + modGlobal.arToRom[idInt] + "-" + ModHpFunc.hp_FormalDegSh(posVal);
		}
		idInt = checked(idInt - 12);
		return ModFunc.kp_PlanetName_01(idInt, isRe[idInt]) + "-" + ModHpFunc.hp_FormalDegSh(posVal);
	}

	private void panchangam_single()
	{
		double[] array = new double[51];
		int num = 0;
		string text = "";
		int[] array2 = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		int num2 = Conversions.ToInteger(HorDayCur.Text);
		int iMonth = Conversions.ToInteger(HorMonthCur.Text);
		int iYear = Conversions.ToInteger(HorYearCur.Text);
		int num3 = 0;
		int num4 = 0;
		int num5 = 1;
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
			int num16;
			int num15;
			do
			{
				num6 = Module1.swe_julday(iYear, iMonth, num2 + num9, ihour, 1);
				double num10 = ModFunc.KB_Ayanamsa(num6);
				int num11 = 0;
				int num14;
				do
				{
					ihour = (double)num3 + (double)num4 / 60.0 + (double)(num5 + num11) / 3600.0;
					num6 = Module1.swe_julday(iYear, iMonth, num2 + num9, ihour, 1);
					long num12 = Module1.swe_calc_ut(num6, 1, 256, ref array3[0], ref serr);
					double num13 = array3[0];
					isRe[0] = array3[3];
					num13 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num13 - num10));
					if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num13, isDasa: false), 0.0), false) != 0)
					{
						DataGridView4.Rows.Add(new object[2]
						{
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num13, isDasa: false), 0.0),
							ModFunc.kp_RevJdayWithTime(num6 + 11.0 / 48.0)
						});
						array[num] = num6;
						num++;
					}
					text = ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num13, isDasa: false), 0.0);
					num11++;
					num14 = num11;
					num15 = 86400;
				}
				while (num14 <= num15);
				num9++;
				num16 = num9;
				num15 = 8;
			}
			while (num16 <= num15);
			int num17 = 0;
			int num18;
			do
			{
				juldateGMT_G[num17] = array[num17];
				num17++;
				num18 = num17;
				num15 = 15;
			}
			while (num18 <= num15);
			num8 = 0;
		}
	}

	private void DataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView5.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView4.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_G[rowIndex];
		checked
		{
			double num3 = juldateGMT_G[rowIndex + 1];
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
			double num12 = num11 * 60.0;
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num13 = 0;
			int num14 = 0;
			int num18;
			int num19;
			do
			{
				double ihour2 = (double)num8 + (double)num10 / 60.0 + (num12 + (double)num14) / 3600.0;
				num2 = Module1.swe_julday((int)num4, (int)num5, (int)num6, ihour2, 1);
				long num15 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
				double num16 = array[0];
				isRe[0] = array[3];
				double num17 = ModFunc.KB_Ayanamsa(num2);
				num16 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num16 - num17));
				if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: false)), 0.0), false) != 0)
				{
					DataGridView5.Rows.Add(new object[2]
					{
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: false)), 0.0),
						ModFunc.kp_RevJdayWithTime(num2 + 11.0 / 48.0)
					});
					juldateGMT_H[num13] = num2;
					num13++;
				}
				text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: false)), 0.0);
				if (num2 > num3)
				{
					((Control)this).Cursor = Cursors.Default;
					return;
				}
				num14++;
				num18 = num14;
				num19 = 86400;
			}
			while (num18 <= num19);
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView5_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView6.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView5.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_H[rowIndex];
		checked
		{
			double num3 = juldateGMT_H[rowIndex + 1];
			long num4 = default(long);
			int iYear = (int)num4;
			long num5 = default(long);
			int iMonth = (int)num5;
			long num6 = default(long);
			int iDay = (int)num6;
			double ihour = default(double);
			Module1.swe_revjul(num3, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num6 = iDay;
			num5 = iMonth;
			num4 = iYear;
			double tjd = num2;
			iDay = (int)num4;
			iMonth = (int)num5;
			iYear = (int)num6;
			double ihour2 = default(double);
			Module1.swe_revjul(tjd, 1, ref iDay, ref iMonth, ref iYear, ref ihour2);
			num6 = iYear;
			num5 = iMonth;
			num4 = iDay;
			double num7 = ihour - ihour2;
			double num8 = Math.Abs(ihour2);
			int num9 = (int)Math.Round(Conversion.Int(num8));
			double num10 = num8 - Conversion.Int(num8);
			int num11 = (int)Math.Round(Conversion.Int(num10 * 60.0));
			double num12 = num10 * 60.0 - Conversion.Int(num10 * 60.0);
			double num13 = num12 * 60.0;
			double[] array = new double[6];
			string serr = "";
			string text = "";
			string text2 = "";
			int num14 = 0;
			double ihour3 = (double)num9 + (double)num11 / 60.0 + num13 / 3600.0;
			num2 = Module1.swe_julday((int)num4, (int)num5, (int)num6, ihour3, 1);
			long num15 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
			double num16 = array[0];
			isRe[0] = array[3];
			double num17 = ModFunc.KB_Ayanamsa(num2);
			num16 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num16 - num17));
			text2 = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: false)), 0.0);
			int num18 = 0;
			int num24;
			int num22;
			do
			{
				int num19 = 0;
				int num23;
				do
				{
					int num20 = 0;
					int num21;
					do
					{
						ihour3 = (double)(num9 + num18) + (double)(num11 + num19) / 60.0 + (num13 + (double)num20) / 3600.0;
						num2 = Module1.swe_julday((int)num4, (int)num5, (int)num6, ihour3, 1);
						num15 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
						num16 = array[0];
						isRe[0] = array[3];
						num17 = ModFunc.KB_Ayanamsa(num2);
						num16 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num16 - num17));
						if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: true)), 0.0), false) != 0)
						{
							DataGridView6.Rows.Add(new object[2]
							{
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: true)), 0.0),
								ModFunc.kp_RevJdayWithTime(num2 + 11.0 / 48.0)
							});
							juldateGMT_I[num14] = num2;
							num14++;
						}
						text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num16, isSubSub: true)), 0.0);
						num20++;
						num21 = num20;
						num22 = 60;
					}
					while (num21 <= num22);
					num19++;
					num23 = num19;
					num22 = 60;
				}
				while (num23 <= num22);
				if (num2 > num3)
				{
					((Control)this).Cursor = Cursors.Default;
					return;
				}
				num18++;
				num24 = num18;
				num22 = 6;
			}
			while (num24 <= num22);
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void DataGridView6_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView7.Rows.Clear();
		((Control)this).Cursor = Cursors.WaitCursor;
		int rowIndex = DataGridView6.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = juldateGMT_I[rowIndex];
		checked
		{
			double num3 = juldateGMT_I[rowIndex + 1];
			long num4 = default(long);
			int iYear = (int)num4;
			long num5 = default(long);
			int iMonth = (int)num5;
			long num6 = default(long);
			int iDay = (int)num6;
			double ihour = default(double);
			Module1.swe_revjul(num3, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num6 = iDay;
			num5 = iMonth;
			num4 = iYear;
			double tjd = num2;
			iDay = (int)num4;
			iMonth = (int)num5;
			iYear = (int)num6;
			double ihour2 = default(double);
			Module1.swe_revjul(tjd, 1, ref iDay, ref iMonth, ref iYear, ref ihour2);
			num6 = iYear;
			num5 = iMonth;
			num4 = iDay;
			int num7 = (int)Math.Round(ihour - ihour2);
			double num8 = Math.Abs(ihour2);
			int num9 = (int)Math.Round(Conversion.Int(num8));
			double num10 = num8 - Conversion.Int(num8);
			int num11 = (int)Math.Round(Conversion.Int(num10 * 60.0));
			double num12 = num10 * 60.0 - Conversion.Int(num10 * 60.0);
			double num13 = num12 * 60.0;
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num14 = 0;
			int num15 = 0;
			int num24;
			int num22;
			do
			{
				int num16 = 0;
				int num23;
				do
				{
					int num17 = 0;
					int num21;
					do
					{
						double ihour3 = (double)(num9 + num15) + (double)(num11 + num16) / 60.0 + (num13 + (double)num17) / 3600.0;
						num2 = Module1.swe_julday((int)num4, (int)num5, (int)num6, ihour3, 1);
						long num18 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
						double num19 = array[0];
						isRe[0] = array[3];
						double num20 = ModFunc.KB_Ayanamsa(num2);
						num19 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num19 - num20));
						if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num19)), 0.0), false) != 0)
						{
							DataGridView7.Rows.Add(new object[2]
							{
								ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num19)), 0.0),
								ModFunc.kp_RevJdayWithTime(num2 + 11.0 / 48.0)
							});
							juldateGMT_J[num14] = num2;
							num14++;
						}
						text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SububSubLord(num19)), 0.0);
						num17++;
						num21 = num17;
						num22 = 60;
					}
					while (num21 <= num22);
					num16++;
					num23 = num16;
					num22 = 60;
				}
				while (num23 <= num22);
				if (num2 > num3)
				{
					break;
				}
				num15++;
				num24 = num15;
				num22 = 24;
			}
			while (num24 <= num22);
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		SQLiteConnection val = new SQLiteConnection();
		val.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val.Open();
		SQLiteCommand val2 = val.CreateCommand();
		val2.CommandText = "INSERT INTO `249Horary` VALUES ('" + ComboBox1.Text + "','" + CmbHorNo.Text + "','" + HorDayCur.Text + "','" + HorMonthCur.Text + "','" + HorYearCur.Text + "','" + txtHHCur.Text + "','" + txtMMCur.Text + "','" + txtSSCur.Text + "','" + txtLatDDCur.Text + "','" + txtLatMMCur.Text + "','" + txtLatSec.Text + "','" + txtLatNSCur.Text + "','" + txtLonDDCur.Text + "','" + txtLonMMCur.Text + "','" + txtLonSec.Text + "','" + txtLonEWCur.Text + "','" + txtTZPMCur.Text + "','" + txtTZHHCur.Text + "','" + txtTZMMCur.Text + "','" + TextBox1.Text + "','249 Hourly');";
		val2.ExecuteNonQuery();
		Interaction.MsgBox((object)"Data Saved", (MsgBoxStyle)0, (object)"Saving Data");
	}

	private void DataGridView5_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}

	private void DataGridView6_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
	}
}
