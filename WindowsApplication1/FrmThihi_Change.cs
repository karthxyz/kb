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
public class FrmThihi_Change : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("LagnaDasaSTARS")]
	private DataGridView _LagnaDasaSTARS;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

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

	[AccessedThroughProperty("TxtBirthPlace")]
	private TextBox _TxtBirthPlace;

	[AccessedThroughProperty("TxtTcMM")]
	private TextBox _TxtTcMM;

	[AccessedThroughProperty("TxtTcHH")]
	private TextBox _TxtTcHH;

	[AccessedThroughProperty("TxtTcPM")]
	private TextBox _TxtTcPM;

	[AccessedThroughProperty("TxtTzMM")]
	private TextBox _TxtTzMM;

	[AccessedThroughProperty("TxtTzHH")]
	private TextBox _TxtTzHH;

	[AccessedThroughProperty("TxtTzPM")]
	private TextBox _TxtTzPM;

	[AccessedThroughProperty("TxtLonEW")]
	private TextBox _TxtLonEW;

	[AccessedThroughProperty("TxtLonSec")]
	private TextBox _TxtLonSec;

	[AccessedThroughProperty("TxtLonMin")]
	private TextBox _TxtLonMin;

	[AccessedThroughProperty("TxtLonDeg")]
	private TextBox _TxtLonDeg;

	[AccessedThroughProperty("TxtLatNS")]
	private TextBox _TxtLatNS;

	[AccessedThroughProperty("TxtLatSec")]
	private TextBox _TxtLatSec;

	[AccessedThroughProperty("TxtLatMin")]
	private TextBox _TxtLatMin;

	[AccessedThroughProperty("TxtLatDeg")]
	private TextBox _TxtLatDeg;

	[AccessedThroughProperty("TxtBirthSecond")]
	private TextBox _TxtBirthSecond;

	[AccessedThroughProperty("TxtBirthMinute")]
	private TextBox _TxtBirthMinute;

	[AccessedThroughProperty("TxtBirthHour")]
	private TextBox _TxtBirthHour;

	[AccessedThroughProperty("TxtWeekDay")]
	private TextBox _TxtWeekDay;

	[AccessedThroughProperty("TxtBirthYear")]
	private TextBox _TxtBirthYear;

	[AccessedThroughProperty("TxtBirthMonth")]
	private TextBox _TxtBirthMonth;

	[AccessedThroughProperty("TxtBirthDay")]
	private TextBox _TxtBirthDay;

	[AccessedThroughProperty("cmbMF")]
	private ComboBox _cmbMF;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("BtnRun")]
	private Button _BtnRun;

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	private double[] Thithi_degrees;

	private string[] Thithi_Names_Tamil;

	private double Lat;

	private double Lon;

	private double Tz;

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

	private double JD;

	private int flag;

	private double[] RiseTimeStore;

	internal virtual DataGridView LagnaDasaSTARS
	{
		[DebuggerNonUserCode]
		get
		{
			return _LagnaDasaSTARS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(LagnaDasaSTARS_CellClick);
			if (_LagnaDasaSTARS != null)
			{
				_LagnaDasaSTARS.CellClick -= val;
			}
			_LagnaDasaSTARS = value;
			if (_LagnaDasaSTARS != null)
			{
				_LagnaDasaSTARS.CellClick += val;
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

	internal virtual TextBox TxtBirthPlace
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthPlace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthPlace = value;
		}
	}

	internal virtual TextBox TxtTcMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTcMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTcMM = value;
		}
	}

	internal virtual TextBox TxtTcHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTcHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTcHH = value;
		}
	}

	internal virtual TextBox TxtTcPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTcPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTcPM = value;
		}
	}

	internal virtual TextBox TxtTzMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTzMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTzMM = value;
		}
	}

	internal virtual TextBox TxtTzHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTzHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTzHH = value;
		}
	}

	internal virtual TextBox TxtTzPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtTzPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtTzPM = value;
		}
	}

	internal virtual TextBox TxtLonEW
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLonEW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLonEW = value;
		}
	}

	internal virtual TextBox TxtLonSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLonSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLonSec = value;
		}
	}

	internal virtual TextBox TxtLonMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLonMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLonMin = value;
		}
	}

	internal virtual TextBox TxtLonDeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLonDeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLonDeg = value;
		}
	}

	internal virtual TextBox TxtLatNS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLatNS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLatNS = value;
		}
	}

	internal virtual TextBox TxtLatSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLatSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLatSec = value;
		}
	}

	internal virtual TextBox TxtLatMin
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLatMin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLatMin = value;
		}
	}

	internal virtual TextBox TxtLatDeg
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtLatDeg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtLatDeg = value;
		}
	}

	internal virtual TextBox TxtBirthSecond
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthSecond;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthSecond = value;
		}
	}

	internal virtual TextBox TxtBirthMinute
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthMinute;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthMinute = value;
		}
	}

	internal virtual TextBox TxtBirthHour
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthHour;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthHour = value;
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

	internal virtual TextBox TxtBirthYear
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthYear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthYear = value;
		}
	}

	internal virtual TextBox TxtBirthMonth
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthMonth;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthMonth = value;
		}
	}

	internal virtual TextBox TxtBirthDay
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtBirthDay;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtBirthDay = value;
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

	internal virtual TextBox txtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtName = value;
		}
	}

	internal virtual Button BtnRun
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnRun;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnRun_Click;
			if (_BtnRun != null)
			{
				((Control)_BtnRun).Click -= eventHandler;
			}
			_BtnRun = value;
			if (_BtnRun != null)
			{
				((Control)_BtnRun).Click += eventHandler;
			}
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

	public FrmThihi_Change()
	{
		((Form)this).Load += FrmThihi_Change_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		Thithi_degrees = new double[30]
		{
			12.0, 24.0, 36.0, 48.0, 60.0, 72.0, 84.0, 96.0, 108.0, 120.0,
			132.0, 144.0, 156.0, 168.0, 180.0, 192.0, 204.0, 216.0, 228.0, 240.0,
			252.0, 264.0, 276.0, 288.0, 300.0, 312.0, 324.0, 336.0, 348.0, 360.0
		};
		Thithi_Names_Tamil = new string[30]
		{
			"அம\u0bbeவ\u0bbeச\u0bc8", "ப\u0bbfரதம\u0bc8(வ)", "த\u0bc1வ\u0bbfத\u0bbfய\u0bc8(வ)", "த\u0bbfர\u0bc1த\u0bbfய\u0bc8(வ)", "சத\u0bc1ர\u0bcdத\u0bcdத\u0bbf(வ)", "பஞ\u0bcdசம\u0bbf(வ)", "சஷ\u0bcdட\u0bbf(வ)", "சப\u0bcdதம\u0bbf(வ)", "அஷ\u0bcdடம\u0bbf(வ)", "நவம\u0bbf(வ)",
			"தசம\u0bbf(வ)", "ஏக\u0bbeதச\u0bbf(வ)", "த\u0bc1வ\u0bbeதச\u0bbf(வ)", "த\u0bbfரய\u0bcbதச\u0bbf(வ)", "சத\u0bc1ர\u0bcdத\u0bcdதச\u0bbf(வ)", "ப\u0bccர\u0bcdணம\u0bbf", "ப\u0bbfரதம\u0bc8(த\u0bc7)", "த\u0bc1வ\u0bbfத\u0bbfய\u0bc8(த\u0bc7)", "த\u0bbfர\u0bc1த\u0bbfய\u0bc8(த\u0bc7)", "சத\u0bc1ர\u0bcdத\u0bcdத\u0bbf(த\u0bc7)",
			"பஞ\u0bcdசம\u0bbf(த\u0bc7)", "சஷ\u0bcdட\u0bbf(த\u0bc7)", "சப\u0bcdதம\u0bbf(த\u0bc7)", "அஷ\u0bcdடம\u0bbf(த\u0bc7)", "நவம\u0bbf(த\u0bc7)", "தசம\u0bbf(த\u0bc7)", "ஏக\u0bbeதச\u0bbf(த\u0bc7)", "த\u0bc1வ\u0bbeதச\u0bbf(த\u0bc7)", "த\u0bbfரய\u0bcbதச\u0bbf(த\u0bc7)", "சத\u0bc1ர\u0bcdத\u0bcdதச\u0bbf(த\u0bc7)"
		};
		hCusCur = new double[12];
		pPosCur = new double[12];
		isReCur = new double[12];
		hCusp = new double[13];
		hcus = new double[12];
		hcuspi = new double[13];
		incHouse = new int[12];
		flag = 256;
		RiseTimeStore = new double[11];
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
		//IL_0037: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected O, but got Unknown
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected O, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected O, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Expected O, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected O, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected O, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Expected O, but got Unknown
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected O, but got Unknown
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected O, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Expected O, but got Unknown
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Expected O, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Expected O, but got Unknown
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected O, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected O, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected O, but got Unknown
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Expected O, but got Unknown
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected O, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Expected O, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Expected O, but got Unknown
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Expected O, but got Unknown
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Expected O, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected O, but got Unknown
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected O, but got Unknown
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f1: Expected O, but got Unknown
		//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fd: Expected O, but got Unknown
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Expected O, but got Unknown
		//IL_020b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0215: Expected O, but got Unknown
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected O, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Expected O, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected O, but got Unknown
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_025d: Expected O, but got Unknown
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Expected O, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Expected O, but got Unknown
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_0281: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Expected O, but got Unknown
		//IL_029b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Expected O, but got Unknown
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Expected O, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Expected O, but got Unknown
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Expected O, but got Unknown
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b7: Expected O, but got Unknown
		//IL_0921: Unknown result type (might be due to invalid IL or missing references)
		//IL_092b: Expected O, but got Unknown
		//IL_0a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a43: Expected O, but got Unknown
		//IL_0b00: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0a: Expected O, but got Unknown
		//IL_0b59: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b63: Expected O, but got Unknown
		//IL_1074: Unknown result type (might be due to invalid IL or missing references)
		//IL_107e: Expected O, but got Unknown
		//IL_1125: Unknown result type (might be due to invalid IL or missing references)
		//IL_112f: Expected O, but got Unknown
		//IL_11d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Expected O, but got Unknown
		//IL_1287: Unknown result type (might be due to invalid IL or missing references)
		//IL_1291: Expected O, but got Unknown
		//IL_1338: Unknown result type (might be due to invalid IL or missing references)
		//IL_1342: Expected O, but got Unknown
		//IL_13e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f3: Expected O, but got Unknown
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a4: Expected O, but got Unknown
		//IL_154b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1555: Expected O, but got Unknown
		//IL_15fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1606: Expected O, but got Unknown
		//IL_16ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_16b7: Expected O, but got Unknown
		//IL_175e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1768: Expected O, but got Unknown
		//IL_180f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1819: Expected O, but got Unknown
		//IL_18c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ca: Expected O, but got Unknown
		//IL_1971: Unknown result type (might be due to invalid IL or missing references)
		//IL_197b: Expected O, but got Unknown
		//IL_1a22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a2c: Expected O, but got Unknown
		//IL_1ad3: Unknown result type (might be due to invalid IL or missing references)
		//IL_1add: Expected O, but got Unknown
		//IL_1b84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b8e: Expected O, but got Unknown
		//IL_1c35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3f: Expected O, but got Unknown
		//IL_1ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cf0: Expected O, but got Unknown
		//IL_1d86: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d90: Expected O, but got Unknown
		//IL_1e37: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e41: Expected O, but got Unknown
		//IL_1ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef2: Expected O, but got Unknown
		//IL_1faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fb4: Expected O, but got Unknown
		//IL_20a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_20af: Expected O, but got Unknown
		//IL_21b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_21bc: Expected O, but got Unknown
		//IL_237c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2386: Expected O, but got Unknown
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
		LagnaDasaSTARS = new DataGridView();
		DataGridView1 = new DataGridView();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn44 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
		TxtBirthPlace = new TextBox();
		TxtTcMM = new TextBox();
		TxtTcHH = new TextBox();
		TxtTcPM = new TextBox();
		TxtTzMM = new TextBox();
		TxtTzHH = new TextBox();
		TxtTzPM = new TextBox();
		TxtLonEW = new TextBox();
		TxtLonSec = new TextBox();
		TxtLonMin = new TextBox();
		TxtLonDeg = new TextBox();
		TxtLatNS = new TextBox();
		TxtLatSec = new TextBox();
		TxtLatMin = new TextBox();
		TxtLatDeg = new TextBox();
		TxtBirthSecond = new TextBox();
		TxtBirthMinute = new TextBox();
		TxtBirthHour = new TextBox();
		TxtWeekDay = new TextBox();
		TxtBirthYear = new TextBox();
		TxtBirthMonth = new TextBox();
		TxtBirthDay = new TextBox();
		cmbMF = new ComboBox();
		txtName = new TextBox();
		BtnRun = new Button();
		CmbLang = new ComboBox();
		DataGridView3 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)LagnaDasaSTARS).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)DataGridView3).BeginInit();
		((Control)this).SuspendLayout();
		LagnaDasaSTARS.AllowUserToAddRows = false;
		LagnaDasaSTARS.AllowUserToDeleteRows = false;
		LagnaDasaSTARS.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(255, 192, 255);
		val.SelectionBackColor = Color.FromArgb(192, 0, 192);
		LagnaDasaSTARS.AlternatingRowsDefaultCellStyle = val;
		LagnaDasaSTARS.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		LagnaDasaSTARS.BackgroundColor = SystemColors.ButtonHighlight;
		LagnaDasaSTARS.BorderStyle = (BorderStyle)0;
		LagnaDasaSTARS.ColumnHeadersHeight = 20;
		LagnaDasaSTARS.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = Color.FromArgb(192, 0, 192);
		val2.SelectionForeColor = Color.White;
		val2.WrapMode = (DataGridViewTriState)2;
		LagnaDasaSTARS.DefaultCellStyle = val2;
		LagnaDasaSTARS.EditMode = (DataGridViewEditMode)4;
		LagnaDasaSTARS.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView lagnaDasaSTARS = LagnaDasaSTARS;
		Point location = new Point(12, 75);
		((Control)lagnaDasaSTARS).Location = location;
		((Control)LagnaDasaSTARS).Name = "LagnaDasaSTARS";
		LagnaDasaSTARS.RowHeadersVisible = false;
		LagnaDasaSTARS.RowHeadersWidth = 38;
		val3.ForeColor = Color.Black;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		LagnaDasaSTARS.RowsDefaultCellStyle = val3;
		LagnaDasaSTARS.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 0, 192);
		LagnaDasaSTARS.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.White;
		LagnaDasaSTARS.RowTemplate.Height = 20;
		LagnaDasaSTARS.RowTemplate.Resizable = (DataGridViewTriState)1;
		LagnaDasaSTARS.ScrollBars = (ScrollBars)0;
		LagnaDasaSTARS.SelectionMode = (DataGridViewSelectionMode)1;
		LagnaDasaSTARS.ShowCellToolTips = false;
		DataGridView lagnaDasaSTARS2 = LagnaDasaSTARS;
		Size size = new Size(229, 226);
		((Control)lagnaDasaSTARS2).Size = size;
		((Control)LagnaDasaSTARS).TabIndex = 141;
		((Control)LagnaDasaSTARS).TabStop = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AllowUserToDeleteRows = false;
		DataGridView1.AllowUserToResizeRows = false;
		val4.BackColor = Color.FromArgb(255, 192, 255);
		val4.SelectionBackColor = Color.FromArgb(192, 0, 192);
		DataGridView1.AlternatingRowsDefaultCellStyle = val4;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView1.BorderStyle = (BorderStyle)0;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2
		});
		val5.Alignment = (DataGridViewContentAlignment)16;
		val5.BackColor = SystemColors.Window;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.ControlText;
		val5.SelectionBackColor = Color.FromArgb(192, 0, 192);
		val5.SelectionForeColor = Color.White;
		val5.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val5;
		DataGridView1.EditMode = (DataGridViewEditMode)4;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView1;
		location = new Point(535, 75);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 38;
		val6.ForeColor = Color.Black;
		val6.SelectionBackColor = Color.White;
		val6.SelectionForeColor = Color.Black;
		DataGridView1.RowsDefaultCellStyle = val6;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 0, 192);
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.White;
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)0;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView1.ShowCellToolTips = false;
		DataGridView dataGridView2 = DataGridView1;
		size = new Size(120, 226);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 142;
		((Control)DataGridView1).TabStop = false;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.AllowUserToDeleteRows = false;
		DataGridView2.AllowUserToResizeColumns = false;
		DataGridView2.AllowUserToResizeRows = false;
		val7.BackColor = Color.FromArgb(255, 255, 128);
		DataGridView2.AlternatingRowsDefaultCellStyle = val7;
		DataGridView2.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView2.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView2.BorderStyle = (BorderStyle)0;
		val8.Alignment = (DataGridViewContentAlignment)16;
		val8.BackColor = Color.MediumSpringGreen;
		val8.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val8.ForeColor = SystemColors.WindowText;
		val8.SelectionBackColor = SystemColors.Highlight;
		val8.SelectionForeColor = SystemColors.HighlightText;
		val8.WrapMode = (DataGridViewTriState)1;
		DataGridView2.ColumnHeadersDefaultCellStyle = val8;
		DataGridView2.ColumnHeadersHeight = 22;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[12]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)DataGridViewTextBoxColumn35,
			(DataGridViewColumn)DataGridViewTextBoxColumn36,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn40,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)DataGridViewTextBoxColumn44,
			(DataGridViewColumn)DataGridViewTextBoxColumn45
		});
		val9.Alignment = (DataGridViewContentAlignment)16;
		val9.BackColor = SystemColors.Window;
		val9.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val9.ForeColor = SystemColors.ControlText;
		val9.SelectionBackColor = Color.White;
		val9.SelectionForeColor = Color.Black;
		val9.WrapMode = (DataGridViewTriState)2;
		DataGridView2.DefaultCellStyle = val9;
		DataGridView2.EditMode = (DataGridViewEditMode)1;
		DataGridView2.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView2;
		location = new Point(12, 307);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		DataGridView2.ReadOnly = true;
		DataGridView2.RowHeadersVisible = false;
		val10.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val10.ForeColor = Color.Black;
		val10.SelectionBackColor = Color.White;
		val10.SelectionForeColor = Color.Black;
		DataGridView2.RowsDefaultCellStyle = val10;
		DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView2.RowTemplate.Height = 16;
		DataGridView2.ScrollBars = (ScrollBars)0;
		DataGridView2.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView2.ShowCellToolTips = false;
		DataGridView dataGridView4 = DataGridView2;
		size = new Size(643, 409);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView2).TabIndex = 152;
		((Control)DataGridView2).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).FillWeight = 167.6829f;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Name = "DataGridViewTextBoxColumn32";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).ReadOnly = true;
		DataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Width = 27;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Name = "DataGridViewTextBoxColumn33";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).ReadOnly = true;
		DataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).ReadOnly = true;
		DataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).HeaderText = "BTL";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).Name = "DataGridViewTextBoxColumn35";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).ReadOnly = true;
		DataGridViewTextBoxColumn35.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).HeaderText = "ANL";
		((DataGridViewColumn)DataGridViewTextBoxColumn36).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).Name = "DataGridViewTextBoxColumn36";
		((DataGridViewColumn)DataGridViewTextBoxColumn36).ReadOnly = true;
		DataGridViewTextBoxColumn36.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Name = "DataGridViewTextBoxColumn38";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).ReadOnly = true;
		DataGridViewTextBoxColumn38.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).FillWeight = 75.20042f;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).ReadOnly = true;
		DataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).ReadOnly = true;
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).ReadOnly = true;
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).ReadOnly = true;
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).Name = "DataGridViewTextBoxColumn44";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).ReadOnly = true;
		DataGridViewTextBoxColumn44.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).FillWeight = 56.11189f;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).Name = "DataGridViewTextBoxColumn45";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).ReadOnly = true;
		DataGridViewTextBoxColumn45.SortMode = (DataGridViewColumnSortMode)0;
		((TextBoxBase)TxtBirthPlace).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthPlace).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthPlace).ForeColor = Color.Red;
		TextBox txtBirthPlace = TxtBirthPlace;
		location = new Point(13, 47);
		((Control)txtBirthPlace).Location = location;
		((Control)TxtBirthPlace).Name = "TxtBirthPlace";
		TextBox txtBirthPlace2 = TxtBirthPlace;
		size = new Size(132, 22);
		((Control)txtBirthPlace2).Size = size;
		((Control)TxtBirthPlace).TabIndex = 153;
		TxtBirthPlace.Text = "Bodinayakkanur, TamilNadu, India";
		TxtBirthPlace.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTcMM).BorderStyle = (BorderStyle)1;
		((Control)TxtTcMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtTcMM).ForeColor = Color.Red;
		TextBox txtTcMM = TxtTcMM;
		location = new Point(490, 47);
		((Control)txtTcMM).Location = location;
		((Control)TxtTcMM).Name = "TxtTcMM";
		TextBox txtTcMM2 = TxtTcMM;
		size = new Size(25, 22);
		((Control)txtTcMM2).Size = size;
		((Control)TxtTcMM).TabIndex = 167;
		TxtTcMM.Text = "00";
		TxtTcMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTcHH).BorderStyle = (BorderStyle)1;
		((Control)TxtTcHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtTcHH).ForeColor = Color.Red;
		TextBox txtTcHH = TxtTcHH;
		location = new Point(465, 47);
		((Control)txtTcHH).Location = location;
		((Control)TxtTcHH).Name = "TxtTcHH";
		TextBox txtTcHH2 = TxtTcHH;
		size = new Size(25, 22);
		((Control)txtTcHH2).Size = size;
		((Control)TxtTcHH).TabIndex = 166;
		TxtTcHH.Text = "00";
		TxtTcHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTcPM).BorderStyle = (BorderStyle)1;
		((Control)TxtTcPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtTcPM).ForeColor = Color.Red;
		TextBox txtTcPM = TxtTcPM;
		location = new Point(440, 47);
		((Control)txtTcPM).Location = location;
		((Control)TxtTcPM).Name = "TxtTcPM";
		TextBox txtTcPM2 = TxtTcPM;
		size = new Size(25, 22);
		((Control)txtTcPM2).Size = size;
		((Control)TxtTcPM).TabIndex = 165;
		TxtTcPM.Text = "+";
		TxtTcPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTzMM).BorderStyle = (BorderStyle)1;
		((Control)TxtTzMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtTzMM).ForeColor = Color.Red;
		TextBox txtTzMM = TxtTzMM;
		location = new Point(404, 47);
		((Control)txtTzMM).Location = location;
		((Control)TxtTzMM).Name = "TxtTzMM";
		TextBox txtTzMM2 = TxtTzMM;
		size = new Size(25, 22);
		((Control)txtTzMM2).Size = size;
		((Control)TxtTzMM).TabIndex = 164;
		TxtTzMM.Text = "30";
		TxtTzMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTzHH).BorderStyle = (BorderStyle)1;
		((Control)TxtTzHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtTzHH).ForeColor = Color.Red;
		TextBox txtTzHH = TxtTzHH;
		location = new Point(379, 47);
		((Control)txtTzHH).Location = location;
		((Control)TxtTzHH).Name = "TxtTzHH";
		TextBox txtTzHH2 = TxtTzHH;
		size = new Size(25, 22);
		((Control)txtTzHH2).Size = size;
		((Control)TxtTzHH).TabIndex = 163;
		TxtTzHH.Text = "05";
		TxtTzHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTzPM).BorderStyle = (BorderStyle)1;
		((Control)TxtTzPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtTzPM).ForeColor = Color.Red;
		TextBox txtTzPM = TxtTzPM;
		location = new Point(354, 47);
		((Control)txtTzPM).Location = location;
		((Control)TxtTzPM).Name = "TxtTzPM";
		TextBox txtTzPM2 = TxtTzPM;
		size = new Size(25, 22);
		((Control)txtTzPM2).Size = size;
		((Control)TxtTzPM).TabIndex = 162;
		TxtTzPM.Text = "+";
		TxtTzPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonEW).BorderStyle = (BorderStyle)1;
		((Control)TxtLonEW).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLonEW).ForeColor = Color.Red;
		TextBox txtLonEW = TxtLonEW;
		location = new Point(324, 47);
		((Control)txtLonEW).Location = location;
		((Control)TxtLonEW).Name = "TxtLonEW";
		TextBox txtLonEW2 = TxtLonEW;
		size = new Size(25, 22);
		((Control)txtLonEW2).Size = size;
		((Control)TxtLonEW).TabIndex = 161;
		TxtLonEW.Text = "E";
		TxtLonEW.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonSec).BorderStyle = (BorderStyle)1;
		((Control)TxtLonSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLonSec).ForeColor = Color.Red;
		TextBox txtLonSec = TxtLonSec;
		location = new Point(299, 47);
		((Control)txtLonSec).Location = location;
		((Control)TxtLonSec).Name = "TxtLonSec";
		TextBox txtLonSec2 = TxtLonSec;
		size = new Size(25, 22);
		((Control)txtLonSec2).Size = size;
		((Control)TxtLonSec).TabIndex = 160;
		TxtLonSec.Text = "00";
		TxtLonSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonMin).BorderStyle = (BorderStyle)1;
		((Control)TxtLonMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLonMin).ForeColor = Color.Red;
		TextBox txtLonMin = TxtLonMin;
		location = new Point(275, 47);
		((Control)txtLonMin).Location = location;
		((Control)TxtLonMin).Name = "TxtLonMin";
		TextBox txtLonMin2 = TxtLonMin;
		size = new Size(25, 22);
		((Control)txtLonMin2).Size = size;
		((Control)TxtLonMin).TabIndex = 159;
		TxtLonMin.Text = "21";
		TxtLonMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonDeg).BorderStyle = (BorderStyle)1;
		((Control)TxtLonDeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLonDeg).ForeColor = Color.Red;
		TextBox txtLonDeg = TxtLonDeg;
		location = new Point(250, 47);
		((Control)txtLonDeg).Location = location;
		((Control)TxtLonDeg).Name = "TxtLonDeg";
		TextBox txtLonDeg2 = TxtLonDeg;
		size = new Size(25, 22);
		((Control)txtLonDeg2).Size = size;
		((Control)TxtLonDeg).TabIndex = 158;
		TxtLonDeg.Text = "77";
		TxtLonDeg.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatNS).BorderStyle = (BorderStyle)1;
		((Control)TxtLatNS).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLatNS).ForeColor = Color.Red;
		TextBox txtLatNS = TxtLatNS;
		location = new Point(220, 47);
		((Control)txtLatNS).Location = location;
		((Control)TxtLatNS).Name = "TxtLatNS";
		TextBox txtLatNS2 = TxtLatNS;
		size = new Size(25, 22);
		((Control)txtLatNS2).Size = size;
		((Control)TxtLatNS).TabIndex = 157;
		TxtLatNS.Text = "N";
		TxtLatNS.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatSec).BorderStyle = (BorderStyle)1;
		((Control)TxtLatSec).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLatSec).ForeColor = Color.Red;
		TextBox txtLatSec = TxtLatSec;
		location = new Point(196, 47);
		((Control)txtLatSec).Location = location;
		((Control)TxtLatSec).Name = "TxtLatSec";
		TextBox txtLatSec2 = TxtLatSec;
		size = new Size(24, 22);
		((Control)txtLatSec2).Size = size;
		((Control)TxtLatSec).TabIndex = 156;
		TxtLatSec.Text = "00";
		TxtLatSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatMin).BorderStyle = (BorderStyle)1;
		((Control)TxtLatMin).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLatMin).ForeColor = Color.Red;
		TextBox txtLatMin = TxtLatMin;
		location = new Point(171, 47);
		((Control)txtLatMin).Location = location;
		((Control)TxtLatMin).Name = "TxtLatMin";
		TextBox txtLatMin2 = TxtLatMin;
		size = new Size(25, 22);
		((Control)txtLatMin2).Size = size;
		((Control)TxtLatMin).TabIndex = 155;
		TxtLatMin.Text = "01";
		TxtLatMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatDeg).BorderStyle = (BorderStyle)1;
		((Control)TxtLatDeg).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtLatDeg).ForeColor = Color.Red;
		TextBox txtLatDeg = TxtLatDeg;
		location = new Point(147, 47);
		((Control)txtLatDeg).Location = location;
		((Control)TxtLatDeg).Name = "TxtLatDeg";
		TextBox txtLatDeg2 = TxtLatDeg;
		size = new Size(25, 22);
		((Control)txtLatDeg2).Size = size;
		((Control)TxtLatDeg).TabIndex = 154;
		TxtLatDeg.Text = "10";
		TxtLatDeg.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthSecond).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthSecond).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthSecond).ForeColor = Color.Red;
		TextBox txtBirthSecond = TxtBirthSecond;
		location = new Point(440, 19);
		((Control)txtBirthSecond).Location = location;
		((Control)TxtBirthSecond).Name = "TxtBirthSecond";
		TextBox txtBirthSecond2 = TxtBirthSecond;
		size = new Size(25, 22);
		((Control)txtBirthSecond2).Size = size;
		((Control)TxtBirthSecond).TabIndex = 179;
		TxtBirthSecond.Text = "25";
		TxtBirthSecond.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthMinute).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthMinute).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthMinute).ForeColor = Color.Red;
		TextBox txtBirthMinute = TxtBirthMinute;
		location = new Point(416, 19);
		((Control)txtBirthMinute).Location = location;
		((Control)TxtBirthMinute).Name = "TxtBirthMinute";
		TextBox txtBirthMinute2 = TxtBirthMinute;
		size = new Size(25, 22);
		((Control)txtBirthMinute2).Size = size;
		((Control)TxtBirthMinute).TabIndex = 178;
		TxtBirthMinute.Text = "59";
		TxtBirthMinute.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthHour).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthHour).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthHour).ForeColor = Color.Red;
		TextBox txtBirthHour = TxtBirthHour;
		location = new Point(392, 19);
		((Control)txtBirthHour).Location = location;
		((Control)TxtBirthHour).Name = "TxtBirthHour";
		TextBox txtBirthHour2 = TxtBirthHour;
		size = new Size(25, 22);
		((Control)txtBirthHour2).Size = size;
		((Control)TxtBirthHour).TabIndex = 177;
		TxtBirthHour.Text = "03";
		TxtBirthHour.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtWeekDay).BorderStyle = (BorderStyle)1;
		((Control)TxtWeekDay).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtWeekDay).ForeColor = Color.Red;
		TextBox txtWeekDay = TxtWeekDay;
		location = new Point(329, 19);
		((Control)txtWeekDay).Location = location;
		((Control)TxtWeekDay).Name = "TxtWeekDay";
		TextBox txtWeekDay2 = TxtWeekDay;
		size = new Size(55, 22);
		((Control)txtWeekDay2).Size = size;
		((Control)TxtWeekDay).TabIndex = 180;
		TxtWeekDay.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthYear).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthYear).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthYear).ForeColor = Color.Red;
		TextBox txtBirthYear = TxtBirthYear;
		location = new Point(275, 19);
		((Control)txtBirthYear).Location = location;
		((Control)TxtBirthYear).Name = "TxtBirthYear";
		TextBox txtBirthYear2 = TxtBirthYear;
		size = new Size(49, 22);
		((Control)txtBirthYear2).Size = size;
		((Control)TxtBirthYear).TabIndex = 176;
		TxtBirthYear.Text = "1964";
		TxtBirthYear.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthMonth).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthMonth).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthMonth).ForeColor = Color.Red;
		TextBox txtBirthMonth = TxtBirthMonth;
		location = new Point(250, 19);
		((Control)txtBirthMonth).Location = location;
		((Control)TxtBirthMonth).Name = "TxtBirthMonth";
		TextBox txtBirthMonth2 = TxtBirthMonth;
		size = new Size(25, 22);
		((Control)txtBirthMonth2).Size = size;
		((Control)TxtBirthMonth).TabIndex = 175;
		TxtBirthMonth.Text = "01";
		TxtBirthMonth.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthDay).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthDay).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)TxtBirthDay).ForeColor = Color.Red;
		TextBox txtBirthDay = TxtBirthDay;
		location = new Point(225, 19);
		((Control)txtBirthDay).Location = location;
		((Control)TxtBirthDay).Name = "TxtBirthDay";
		TextBox txtBirthDay2 = TxtBirthDay;
		size = new Size(25, 22);
		((Control)txtBirthDay2).Size = size;
		((Control)TxtBirthDay).TabIndex = 174;
		TxtBirthDay.Text = "05";
		TxtBirthDay.TextAlign = (HorizontalAlignment)2;
		cmbMF.BackColor = Color.White;
		cmbMF.FlatStyle = (FlatStyle)3;
		((Control)cmbMF).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		cmbMF.ForeColor = Color.Red;
		((ListControl)cmbMF).FormattingEnabled = true;
		cmbMF.Items.AddRange(new object[3] { "M", "F", "T" });
		ComboBox obj = cmbMF;
		location = new Point(184, 19);
		((Control)obj).Location = location;
		((Control)cmbMF).Name = "cmbMF";
		ComboBox obj2 = cmbMF;
		size = new Size(37, 22);
		((Control)obj2).Size = size;
		((Control)cmbMF).TabIndex = 173;
		cmbMF.Text = "M";
		((TextBoxBase)txtName).BackColor = Color.White;
		((TextBoxBase)txtName).BorderStyle = (BorderStyle)1;
		((Control)txtName).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		((TextBoxBase)txtName).ForeColor = Color.Red;
		TextBox obj3 = txtName;
		location = new Point(12, 19);
		((Control)obj3).Location = location;
		((Control)txtName).Name = "txtName";
		TextBox obj4 = txtName;
		size = new Size(168, 22);
		((Control)obj4).Size = size;
		((Control)txtName).TabIndex = 172;
		txtName.Text = "Baskaran S/o S.Krishnan";
		Button btnRun = BtnRun;
		location = new Point(548, 18);
		((Control)btnRun).Location = location;
		((Control)BtnRun).Name = "BtnRun";
		Button btnRun2 = BtnRun;
		size = new Size(62, 47);
		((Control)btnRun2).Size = size;
		((Control)BtnRun).TabIndex = 181;
		((ButtonBase)BtnRun).Text = "Run >>";
		((ButtonBase)BtnRun).UseVisualStyleBackColor = true;
		((Control)CmbLang).Font = new Font("Franklin Gothic Medium", 9f);
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "English", "Tamil" });
		ComboBox cmbLang = CmbLang;
		location = new Point(474, 18);
		((Control)cmbLang).Location = location;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang2 = CmbLang;
		size = new Size(64, 24);
		((Control)cmbLang2).Size = size;
		((Control)CmbLang).TabIndex = 182;
		((Control)CmbLang).TabStop = false;
		CmbLang.Text = "Tamil";
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.AllowUserToDeleteRows = false;
		DataGridView3.AllowUserToResizeRows = false;
		val11.BackColor = Color.FromArgb(192, 255, 192);
		val11.SelectionBackColor = Color.FromArgb(0, 192, 0);
		DataGridView3.AlternatingRowsDefaultCellStyle = val11;
		DataGridView3.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView3.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView3.BorderStyle = (BorderStyle)0;
		DataGridView3.ColumnHeadersHeight = 20;
		DataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[4]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)DataGridViewTextBoxColumn10
		});
		val12.Alignment = (DataGridViewContentAlignment)16;
		val12.BackColor = SystemColors.Window;
		val12.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val12.ForeColor = SystemColors.ControlText;
		val12.SelectionBackColor = Color.FromArgb(192, 0, 192);
		val12.SelectionForeColor = Color.White;
		val12.WrapMode = (DataGridViewTriState)2;
		DataGridView3.DefaultCellStyle = val12;
		DataGridView3.EditMode = (DataGridViewEditMode)4;
		DataGridView3.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView5 = DataGridView3;
		location = new Point(247, 75);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView3).Name = "DataGridView3";
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.RowHeadersWidth = 38;
		val13.ForeColor = Color.Black;
		val13.SelectionBackColor = Color.White;
		val13.SelectionForeColor = Color.Black;
		DataGridView3.RowsDefaultCellStyle = val13;
		DataGridView3.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.FromArgb(192, 0, 192);
		DataGridView3.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.White;
		DataGridView3.RowTemplate.Height = 20;
		DataGridView3.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView3.ScrollBars = (ScrollBars)0;
		DataGridView3.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView3.ShowCellToolTips = false;
		DataGridView dataGridView6 = DataGridView3;
		size = new Size(282, 226);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView3).TabIndex = 183;
		((Control)DataGridView3).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val14.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).DefaultCellStyle = val14;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).FillWeight = 45.68528f;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Karanam";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).FillWeight = 143.2059f;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Start Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		DataGridViewTextBoxColumn2.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "DL";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "BL";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "AL";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Width = 160;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val15.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val15;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).FillWeight = 45.68528f;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Tithi";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 80;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).FillWeight = 143.2059f;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "End Date / Time";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(667, 728);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)DataGridView3);
		((Control)this).Controls.Add((Control)(object)CmbLang);
		((Control)this).Controls.Add((Control)(object)BtnRun);
		((Control)this).Controls.Add((Control)(object)TxtBirthSecond);
		((Control)this).Controls.Add((Control)(object)TxtBirthMinute);
		((Control)this).Controls.Add((Control)(object)TxtBirthHour);
		((Control)this).Controls.Add((Control)(object)TxtWeekDay);
		((Control)this).Controls.Add((Control)(object)TxtBirthYear);
		((Control)this).Controls.Add((Control)(object)TxtBirthMonth);
		((Control)this).Controls.Add((Control)(object)TxtBirthDay);
		((Control)this).Controls.Add((Control)(object)cmbMF);
		((Control)this).Controls.Add((Control)(object)txtName);
		((Control)this).Controls.Add((Control)(object)TxtBirthPlace);
		((Control)this).Controls.Add((Control)(object)TxtTcMM);
		((Control)this).Controls.Add((Control)(object)TxtTcHH);
		((Control)this).Controls.Add((Control)(object)TxtTcPM);
		((Control)this).Controls.Add((Control)(object)TxtTzMM);
		((Control)this).Controls.Add((Control)(object)TxtTzHH);
		((Control)this).Controls.Add((Control)(object)TxtTzPM);
		((Control)this).Controls.Add((Control)(object)TxtLonEW);
		((Control)this).Controls.Add((Control)(object)TxtLonSec);
		((Control)this).Controls.Add((Control)(object)TxtLonMin);
		((Control)this).Controls.Add((Control)(object)TxtLonDeg);
		((Control)this).Controls.Add((Control)(object)TxtLatNS);
		((Control)this).Controls.Add((Control)(object)TxtLatSec);
		((Control)this).Controls.Add((Control)(object)TxtLatMin);
		((Control)this).Controls.Add((Control)(object)TxtLatDeg);
		((Control)this).Controls.Add((Control)(object)DataGridView2);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)LagnaDasaSTARS);
		((Control)this).Name = "FrmThihi_Change";
		((Form)this).Text = "Thithi / Karanam / Yogam Changes";
		((ISupportInitialize)LagnaDasaSTARS).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)DataGridView3).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void FrmThihi_Change_Load(object sender, EventArgs e)
	{
		TxtBirthDay.Text = Conversions.ToString(GlobalVariables.BirthDay);
		TxtBirthMonth.Text = Conversions.ToString(GlobalVariables.BirthMonth);
		TxtBirthYear.Text = Conversions.ToString(GlobalVariables.BirthYear);
		TxtBirthHour.Text = Conversions.ToString(GlobalVariables.BirthHour);
		TxtBirthMinute.Text = Conversions.ToString(GlobalVariables.BirthMinute);
		TxtBirthSecond.Text = Conversions.ToString(GlobalVariables.BirthSecond);
		TxtLatDeg.Text = Conversions.ToString(GlobalVariables.BirthLatitudeDegee);
		TxtLatMin.Text = Conversions.ToString(GlobalVariables.BirthLatitudeMinute);
		TxtLatNS.Text = GlobalVariables.BirthLatitudeNorthSouth;
		TxtLonDeg.Text = Conversions.ToString(GlobalVariables.BirthLongitudeDegee);
		TxtLonMin.Text = Conversions.ToString(GlobalVariables.BirthLongitudeMinute);
		TxtLonEW.Text = GlobalVariables.BirthLongitudeEastWest;
		TxtTzHH.Text = Conversions.ToString(GlobalVariables.BirthTzHH);
		TxtTzMM.Text = Conversions.ToString(GlobalVariables.BirthTzMM);
		TxtTzPM.Text = GlobalVariables.BirthTzPM;
		TxtTcHH.Text = Conversions.ToString(GlobalVariables.BirthTcHH);
		TxtTcMM.Text = Conversions.ToString(GlobalVariables.BirthTcMM);
		TxtTcPM.Text = GlobalVariables.BirthTcPM;
	}

	private void InitBasic()
	{
		Lat = Conversions.ToDouble(TxtLatDeg.Text) + Conversions.ToDouble(TxtLatMin.Text) / 60.0;
		if (isGeo)
		{
			Lat = ModFunc.kp_GeoCorr(Lat);
		}
		if (Operators.CompareString(Strings.UCase(TxtLatNS.Text), "S", false) == 0)
		{
			Lat *= -1.0;
		}
		Lon = Conversions.ToDouble(TxtLonDeg.Text) + Conversions.ToDouble(TxtLonMin.Text) / 60.0;
		if (Operators.CompareString(Strings.UCase(TxtLonEW.Text), "W", false) == 0)
		{
			Lon *= -1.0;
		}
		Tz = Conversions.ToDouble(TxtTzHH.Text) + Conversions.ToDouble(TxtTzMM.Text) / 60.0;
		if (Operators.CompareString(TxtTzPM.Text, "-", false) == 0)
		{
			Tz *= -1.0;
		}
		int iDay = Conversions.ToInteger(TxtBirthDay.Text);
		int iMonth = Conversions.ToInteger(TxtBirthMonth.Text);
		int iYear = Conversions.ToInteger(TxtBirthYear.Text);
		int num = Conversions.ToInteger(TxtBirthHour.Text);
		int num2 = Conversions.ToInteger(TxtBirthMinute.Text);
		int num3 = Conversions.ToInteger(TxtBirthSecond.Text);
		double num4 = (double)num + (double)num2 / 60.0 + (double)num3 / 3600.0;
		double jD = Module1.swe_julday(iYear, iMonth, iDay, 0.0, 1);
		JD = jD;
	}

	private object Sunrise(double JDL, double[] rsGeoPos, double gmtDiff)
	{
		int rsmi = 897;
		double[] array = new double[3];
		string serr = "";
		string starname = null;
		long num = Module1.swe_rise_trans(JDL, 0, ref starname, 0, rsmi, ref rsGeoPos[0], 0.0, 0.0, ref array[0], ref serr);
		double num2 = array[0] + gmtDiff / 24.0;
		return num2;
	}

	private void Tithi()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		((Control)this).Cursor = Cursors.WaitCursor;
		DataGridView3.Rows.Clear();
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
			modGlobal.assignGlobal_SMtamil();
		}
		else
		{
			DataGridView3.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			modGlobal.assignGlobal();
		}
		double[] rsGeoPos = new double[3] { Lon, Lat, 0.0 };
		double num = JD;
		double num2 = Conversions.ToDouble(Sunrise(num, rsGeoPos, Tz));
		double num3 = Conversions.ToDouble(lunar_phase(num2));
		checked
		{
			int num4 = (int)Math.Round(Conversion.Int(num3 / 12.0));
			double num5 = (double)(num4 * 12) - num3;
			int num6 = 0;
			int num12;
			int num13;
			do
			{
				int num7 = Baskaracalc.arrayFind(Thithi_degrees, num4 * 12);
				object objectValue = RuntimeHelpers.GetObjectValue(GetLogRangeInterpolutionNoAyanamsa(num2, num7 * 12));
				double num8 = Conversions.ToDouble(lunar_phase(num2 + 1.0));
				int num9 = (int)Math.Round(Math.Ceiling(num8 / 12.0));
				object objectValue2 = RuntimeHelpers.GetObjectValue(Interaction.IIf(num9 - num4 != 0, (object)false, (object)true));
				if (Operators.ConditionalCompareObjectEqual(objectValue2, (object)true, false))
				{
					int num10 = num4 + 1;
					objectValue = RuntimeHelpers.GetObjectValue(GetLogRangeInterpolutionNoAyanamsa(num2, num10 * 12));
					num7 = num10;
				}
				double num11 = ModFunc.KB_Ayanamsa(num);
				double posVal = ModHpFunc.hp_Rnd0To360v(Conversions.ToDouble(Operators.SubtractObject(lunar_longitude(num), (object)num11)));
				LagnaDasaSTARS.Rows.Add(new object[2]
				{
					Thithi_Names_Tamil[num7],
					ModFunc.kp_RevJdayWithTime(Conversions.ToDouble(Operators.AddObject(objectValue, (object)(Tz / 24.0))))
				});
				DataGridView3.Rows.Add(new object[3]
				{
					ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(posVal, isDasa: false), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: false)), 0.0),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(posVal, isSubSub: true)), 0.0)
				});
				RiseTimeStore[num6] = Conversions.ToDouble(objectValue);
				num += 1.0;
				num2 = Conversions.ToDouble(Sunrise(num, rsGeoPos, Tz));
				num4++;
				if (num4 > 31)
				{
					num4 = 1;
				}
				num6++;
				num12 = num6;
				num13 = 9;
			}
			while (num12 <= num13);
			int num14 = 0;
			int num15 = DataGridView3.Rows.Count - 1;
			int num16 = 0;
			while (true)
			{
				int num17 = num16;
				num13 = num15;
				if (num17 > num13)
				{
					break;
				}
				string text = Conversions.ToString(DataGridView3.Rows[num16].Cells[0].Value);
				string text2 = Conversions.ToString(DataGridView3.Rows[num16].Cells[1].Value);
				string text3 = Conversions.ToString(DataGridView3.Rows[num16].Cells[2].Value);
				int num18 = 0;
				int num23;
				do
				{
					string text4 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num18]];
					int num19 = 0;
					int num22;
					do
					{
						string text5 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num18, num19]];
						int num20 = 0;
						int num21;
						do
						{
							string text6 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num18, num19, num20]];
							if ((Operators.CompareString(text, text4, false) == 0) & (Operators.CompareString(text2, text5, false) == 0) & (Operators.CompareString(text3, text6, false) == 0))
							{
								DataGridView3.Rows[num16].Cells[3].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.aDas[num18, num19, num20]);
							}
							num20++;
							num21 = num20;
							num13 = 8;
						}
						while (num21 <= num13);
						num19++;
						num22 = num19;
						num13 = 8;
					}
					while (num22 <= num13);
					num18++;
					num23 = num18;
					num13 = 8;
				}
				while (num23 <= num13);
				num16++;
			}
			((Control)this).Cursor = Cursors.Default;
		}
	}

	private object Get_Planet_Motion_Daily(double jd, int PlantID)
	{
		double[] array = new double[6];
		string serr = Conversions.ToString(0);
		long num = Module1.swe_calc_ut(jd, PlantID, flag, ref array[0], ref serr);
		return array[3];
	}

	public object GetLogRangeInterpolutionNoAyanamsa(double JDL, double Xvale)
	{
		Data[] f = new Data[5]
		{
			new Data(Conversions.ToDouble(lunar_phase(JDL)), JDL),
			new Data(Conversions.ToDouble(lunar_phase(JDL + 0.25)), JDL + 0.25),
			new Data(Conversions.ToDouble(lunar_phase(JDL + 0.5)), JDL + 0.5),
			new Data(Conversions.ToDouble(lunar_phase(JDL + 0.75)), JDL + 0.75),
			new Data(Conversions.ToDouble(lunar_phase(JDL + 1.0)), JDL + 1.0)
		};
		double num = Baskaracalc.interpolutation(f, Xvale, 4);
		return num;
	}

	private object lunar_phase(object jd)
	{
		object objectValue = RuntimeHelpers.GetObjectValue(solar_longitude(RuntimeHelpers.GetObjectValue(jd)));
		object objectValue2 = RuntimeHelpers.GetObjectValue(lunar_longitude(RuntimeHelpers.GetObjectValue(jd)));
		object obj = Operators.SubtractObject(objectValue2, objectValue);
		return ModHpFunc.hp_Rnd0To360v(Conversions.ToDouble(obj));
	}

	private object lunar_longitude(object jd)
	{
		double[] array = new double[6];
		string serr = Conversions.ToString(0);
		long num = Module1.swe_calc_ut(Conversions.ToDouble(jd), 1, flag, ref array[0], ref serr);
		return array[0];
	}

	private object solar_longitude(object jd)
	{
		double[] array = new double[6];
		string serr = Conversions.ToString(0);
		long num = Module1.swe_calc_ut(Conversions.ToDouble(jd), 0, flag, ref array[0], ref serr);
		return array[0];
	}

	private void BtnRun_Click(object sender, EventArgs e)
	{
		LagnaDasaSTARS.Rows.Clear();
		DataGridView2.Rows.Clear();
		InitBasic();
		double jD = JD;
		Tithi();
	}

	private void A00_calcCurrent()
	{
		string text = Strings.Trim(TxtTzPM.Text);
		int num = Conversions.ToInteger(TxtTzHH.Text);
		int num2 = Conversions.ToInteger(TxtTzMM.Text);
		int num3 = Conversions.ToInteger(TxtLonDeg.Text);
		int num4 = Conversions.ToInteger(TxtLonMin.Text);
		string text2 = Strings.Trim(TxtLonEW.Text);
		int num5 = Conversions.ToInteger(TxtLatDeg.Text);
		int num6 = Conversions.ToInteger(TxtLatMin.Text);
		string text3 = Strings.Trim(TxtLatNS.Text);
		isGeo = true;
		isTru = true;
		int iDay = Conversions.ToInteger(Conversion.Int((object)TxtBirthDay.Text));
		int iMonth = Conversions.ToInteger(Conversion.Int((object)TxtBirthMonth.Text));
		int iYear = Conversions.ToInteger(Conversion.Int((object)TxtBirthYear.Text));
		int num7 = Conversions.ToInteger(Conversion.Int((object)TxtBirthHour.Text));
		int num8 = Conversions.ToInteger(Conversion.Int((object)TxtBirthMinute.Text));
		int num9 = Conversions.ToInteger(Conversion.Int((object)TxtBirthSecond.Text));
		double num10 = (double)num7 + (double)num8 / 60.0 + (double)num9 / 3600.0;
		double num11 = Conversions.ToDouble(TxtTcHH.Text) + Conversions.ToDouble(TxtTcMM.Text) / 60.0;
		if (Operators.CompareString(TxtTcPM.Text, "-", false) == 0)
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
		int rowIndex = LagnaDasaSTARS.CurrentCell.RowIndex;
		checked
		{
			double tjd_ut = RiseTimeStore[rowIndex + 1];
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
			if (!isTru)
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
		if (Operators.CompareString(CmbLang.Text, "Tamil", false) == 0)
		{
			DataGridView2.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		}
		else
		{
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
			int num5 = 0;
			int num7;
			int num8;
			do
			{
				int num6 = array3[num5];
				if (hCusCur[0] <= array[num5])
				{
					if (num6 <= 11)
					{
						DataGridView2.Rows.Add(new object[6]
						{
							modGlobal.arToRom[num6],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num6], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num6], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num6], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num6], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num6], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num6], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num6], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num6], isSubSub: true)))),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num5]))
						});
					}
					else
					{
						num6 -= 12;
						DataGridView2.Rows.Add(new object[12]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[num6]),
							ModFunc.kp_PlanetName(num6, isReCur[num6]),
							Strings.Format((object)incHouse[num6], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num6], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[num6], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num6], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num6], isSubSub: true)), 0.0)
						});
					}
				}
				num5++;
				num7 = num5;
				num8 = 23;
			}
			while (num7 <= num8);
			num5 = 0;
			int num10;
			do
			{
				int num9 = array3[num5];
				if (hCusCur[0] > array[num5])
				{
					if (num9 <= 11)
					{
						DataGridView2.Rows.Add(new object[6]
						{
							modGlobal.arToRom[num9],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num9], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num9], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num9], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num9], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num9], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num9], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num9], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num9], isSubSub: true)))),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num5]))
						});
					}
					else
					{
						num9 -= 12;
						DataGridView2.Rows.Add(new object[12]
						{
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[num9]),
							ModFunc.kp_PlanetName(num9, isReCur[num9]),
							Strings.Format((object)incHouse[num9], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num9], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[num9], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num9], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num9], isSubSub: true)), 0.0)
						});
					}
				}
				num5++;
				num10 = num5;
				num8 = 23;
			}
			while (num10 <= num8);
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

	private void LagnaDasaSTARS_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		DataGridView2.Rows.Clear();
		modGlobal.assignGlobal_SMtamil();
		Load_Chart();
	}

	private void Load_Chart()
	{
		A00_calcCurrent();
		C02_RulPlanets();
	}
}
