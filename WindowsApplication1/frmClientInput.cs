using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmClientInput : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("TxtBirthDay")]
	private TextBox _TxtBirthDay;

	[AccessedThroughProperty("cmbMF")]
	private ComboBox _cmbMF;

	[AccessedThroughProperty("TxtBirthMonth")]
	private TextBox _TxtBirthMonth;

	[AccessedThroughProperty("TxtBirthYear")]
	private TextBox _TxtBirthYear;

	[AccessedThroughProperty("TxtWeekDay")]
	private TextBox _TxtWeekDay;

	[AccessedThroughProperty("TxtBirthHour")]
	private TextBox _TxtBirthHour;

	[AccessedThroughProperty("TxtBirthMinute")]
	private TextBox _TxtBirthMinute;

	[AccessedThroughProperty("TxtBirthSecond")]
	private TextBox _TxtBirthSecond;

	[AccessedThroughProperty("CmbRot")]
	private ComboBox _CmbRot;

	[AccessedThroughProperty("TxtBirthPlace")]
	private TextBox _TxtBirthPlace;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("TxtLatDeg")]
	private TextBox _TxtLatDeg;

	[AccessedThroughProperty("TxtLatMin")]
	private TextBox _TxtLatMin;

	[AccessedThroughProperty("TxtLatSec")]
	private TextBox _TxtLatSec;

	[AccessedThroughProperty("TxtLatNS")]
	private TextBox _TxtLatNS;

	[AccessedThroughProperty("TxtLonDeg")]
	private TextBox _TxtLonDeg;

	[AccessedThroughProperty("TxtLonMin")]
	private TextBox _TxtLonMin;

	[AccessedThroughProperty("TxtLonSec")]
	private TextBox _TxtLonSec;

	[AccessedThroughProperty("TxtLonEW")]
	private TextBox _TxtLonEW;

	[AccessedThroughProperty("TxtTzPM")]
	private TextBox _TxtTzPM;

	[AccessedThroughProperty("TxtTzHH")]
	private TextBox _TxtTzHH;

	[AccessedThroughProperty("TxtTzMM")]
	private TextBox _TxtTzMM;

	[AccessedThroughProperty("TxtTcPM")]
	private TextBox _TxtTcPM;

	[AccessedThroughProperty("TxtTcHH")]
	private TextBox _TxtTcHH;

	[AccessedThroughProperty("TxtTcMM")]
	private TextBox _TxtTcMM;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("txtTZMMCur")]
	private TextBox _txtTZMMCur;

	[AccessedThroughProperty("txtTZHHCur")]
	private TextBox _txtTZHHCur;

	[AccessedThroughProperty("txtTZPMCur")]
	private TextBox _txtTZPMCur;

	[AccessedThroughProperty("txtTcMMcur")]
	private TextBox _txtTcMMcur;

	[AccessedThroughProperty("txtTcHHcur")]
	private TextBox _txtTcHHcur;

	[AccessedThroughProperty("txtTcPMcur")]
	private TextBox _txtTcPMcur;

	[AccessedThroughProperty("txtLonEWCur")]
	private TextBox _txtLonEWCur;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("txtLonMMCur")]
	private TextBox _txtLonMMCur;

	[AccessedThroughProperty("txtLonDDCur")]
	private TextBox _txtLonDDCur;

	[AccessedThroughProperty("txtLatNSCur")]
	private TextBox _txtLatNSCur;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("txtLatMMCur")]
	private TextBox _txtLatMMCur;

	[AccessedThroughProperty("txtLatDDCur")]
	private TextBox _txtLatDDCur;

	[AccessedThroughProperty("txtSSCur")]
	private TextBox _txtSSCur;

	[AccessedThroughProperty("txtMMCur")]
	private TextBox _txtMMCur;

	[AccessedThroughProperty("txtHHCur")]
	private TextBox _txtHHCur;

	[AccessedThroughProperty("TxtRPWeekday")]
	private TextBox _TxtRPWeekday;

	[AccessedThroughProperty("txtYearCur")]
	private TextBox _txtYearCur;

	[AccessedThroughProperty("txtMonthCur")]
	private TextBox _txtMonthCur;

	[AccessedThroughProperty("txtDayCur")]
	private TextBox _txtDayCur;

	[AccessedThroughProperty("BtnCopyDate")]
	private Button _BtnCopyDate;

	[AccessedThroughProperty("BtnNow")]
	private Button _BtnNow;

	[AccessedThroughProperty("txtGhatis")]
	private TextBox _txtGhatis;

	[AccessedThroughProperty("txtVighatis")]
	private TextBox _txtVighatis;

	[AccessedThroughProperty("BtnGhati")]
	private Button _BtnGhati;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("CmbHorNo")]
	private ComboBox _CmbHorNo;

	[AccessedThroughProperty("BtnRandom")]
	private Button _BtnRandom;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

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

	[AccessedThroughProperty("Column21")]
	private DataGridViewTextBoxColumn _Column21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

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

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("Column19")]
	private DataGridViewTextBoxColumn _Column19;

	[AccessedThroughProperty("Column20")]
	private DataGridViewTextBoxColumn _Column20;

	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[AccessedThroughProperty("Column22")]
	private DataGridViewTextBoxColumn _Column22;

	[AccessedThroughProperty("Column23")]
	private DataGridViewTextBoxColumn _Column23;

	[AccessedThroughProperty("Column24")]
	private DataGridViewTextBoxColumn _Column24;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	private object x;

	private int old;

	private SQLiteDataAdapter dataAdapter;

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

	internal virtual Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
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
			EventHandler eventHandler = TxtBirthDay_Leave;
			if (_TxtBirthDay != null)
			{
				((Control)_TxtBirthDay).Leave -= eventHandler;
			}
			_TxtBirthDay = value;
			if (_TxtBirthDay != null)
			{
				((Control)_TxtBirthDay).Leave += eventHandler;
			}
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
			EventHandler eventHandler = TxtBirthMonth_Leave;
			if (_TxtBirthMonth != null)
			{
				((Control)_TxtBirthMonth).Leave -= eventHandler;
			}
			_TxtBirthMonth = value;
			if (_TxtBirthMonth != null)
			{
				((Control)_TxtBirthMonth).Leave += eventHandler;
			}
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
			EventHandler eventHandler = TxtBirthYear_Leave;
			if (_TxtBirthYear != null)
			{
				((Control)_TxtBirthYear).Leave -= eventHandler;
			}
			_TxtBirthYear = value;
			if (_TxtBirthYear != null)
			{
				((Control)_TxtBirthYear).Leave += eventHandler;
			}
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
			EventHandler eventHandler = TxtLonEW_TextChanged;
			if (_TxtLonEW != null)
			{
				((Control)_TxtLonEW).TextChanged -= eventHandler;
			}
			_TxtLonEW = value;
			if (_TxtLonEW != null)
			{
				((Control)_TxtLonEW).TextChanged += eventHandler;
			}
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

	internal virtual TextBox txtTZMMCur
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

	internal virtual TextBox txtTZHHCur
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

	internal virtual TextBox txtTZPMCur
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

	internal virtual TextBox txtTcMMcur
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

	internal virtual TextBox txtTcHHcur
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

	internal virtual TextBox txtTcPMcur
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

	internal virtual TextBox txtLonEWCur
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

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
		}
	}

	internal virtual TextBox txtLonMMCur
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

	internal virtual TextBox txtLonDDCur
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

	internal virtual TextBox txtLatNSCur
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

	internal virtual TextBox txtLatMMCur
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

	internal virtual TextBox txtLatDDCur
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

	internal virtual TextBox txtSSCur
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

	internal virtual TextBox txtMMCur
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

	internal virtual TextBox txtHHCur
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

	internal virtual TextBox TxtRPWeekday
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtRPWeekday;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtRPWeekday = value;
		}
	}

	internal virtual TextBox txtYearCur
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

	internal virtual TextBox txtMonthCur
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

	internal virtual TextBox txtDayCur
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

	internal virtual Button BtnCopyDate
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnCopyDate;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnCopyDate_Click_1;
			if (_BtnCopyDate != null)
			{
				((Control)_BtnCopyDate).Click -= eventHandler;
			}
			_BtnCopyDate = value;
			if (_BtnCopyDate != null)
			{
				((Control)_BtnCopyDate).Click += eventHandler;
			}
		}
	}

	internal virtual Button BtnNow
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnNow;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnNow_Click_1;
			if (_BtnNow != null)
			{
				((Control)_BtnNow).Click -= eventHandler;
			}
			_BtnNow = value;
			if (_BtnNow != null)
			{
				((Control)_BtnNow).Click += eventHandler;
			}
		}
	}

	internal virtual TextBox txtGhatis
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtGhatis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtGhatis = value;
		}
	}

	internal virtual TextBox txtVighatis
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtVighatis;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtVighatis = value;
		}
	}

	internal virtual Button BtnGhati
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnGhati;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnGhati_Click;
			if (_BtnGhati != null)
			{
				((Control)_BtnGhati).Click -= eventHandler;
			}
			_BtnGhati = value;
			if (_BtnGhati != null)
			{
				((Control)_BtnGhati).Click += eventHandler;
			}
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
			EventHandler eventHandler = Button2_Click_2;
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

	internal virtual Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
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
			EventHandler eventHandler = ComboBox1_SelectedIndexChanged_2;
			EventHandler eventHandler2 = ComboBox1_TabIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= eventHandler;
				((Control)_ComboBox1).TabIndexChanged -= eventHandler2;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += eventHandler;
				((Control)_ComboBox1).TabIndexChanged += eventHandler2;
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

	internal virtual Button BtnRandom
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnRandom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = BtnRandom_Click_1;
			if (_BtnRandom != null)
			{
				((Control)_BtnRandom).Click -= eventHandler;
			}
			_BtnRandom = value;
			if (_BtnRandom != null)
			{
				((Control)_BtnRandom).Click += eventHandler;
			}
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

	internal virtual Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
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

	internal virtual Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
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
			DataGridViewCellEventHandler val = new DataGridViewCellEventHandler(DataGridView1_CellClick);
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

	internal virtual Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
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

	internal virtual Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button5_Click_1;
			if (_Button5 != null)
			{
				((Control)_Button5).Click -= eventHandler;
			}
			_Button5 = value;
			if (_Button5 != null)
			{
				((Control)_Button5).Click += eventHandler;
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
			_Button6 = value;
		}
	}

	internal virtual TextBox TextBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox2 = value;
		}
	}

	internal virtual Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	public frmClientInput()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		((Form)this).Load += frmClientInput_Load;
		((Form)this).Shown += frmClientInput_Shown;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		x = 0;
		old = checked((int)Math.Round(VBMath.Rnd()));
		dataAdapter = new SQLiteDataAdapter();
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
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Expected O, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected O, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected O, but got Unknown
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Expected O, but got Unknown
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected O, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Expected O, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Expected O, but got Unknown
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected O, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected O, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Expected O, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected O, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Expected O, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected O, but got Unknown
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected O, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Expected O, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected O, but got Unknown
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected O, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected O, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected O, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ea: Expected O, but got Unknown
		//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Expected O, but got Unknown
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0202: Expected O, but got Unknown
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Expected O, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected O, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Expected O, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected O, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected O, but got Unknown
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_024a: Expected O, but got Unknown
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0256: Expected O, but got Unknown
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_0262: Expected O, but got Unknown
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected O, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Expected O, but got Unknown
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0286: Expected O, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Expected O, but got Unknown
		//IL_0294: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Expected O, but got Unknown
		//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Expected O, but got Unknown
		//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Expected O, but got Unknown
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected O, but got Unknown
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Expected O, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected O, but got Unknown
		//IL_02e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f2: Expected O, but got Unknown
		//IL_02f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Expected O, but got Unknown
		//IL_0300: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Expected O, but got Unknown
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected O, but got Unknown
		//IL_0318: Unknown result type (might be due to invalid IL or missing references)
		//IL_0322: Expected O, but got Unknown
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Expected O, but got Unknown
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033a: Expected O, but got Unknown
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0346: Expected O, but got Unknown
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected O, but got Unknown
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_035e: Expected O, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036a: Expected O, but got Unknown
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0376: Expected O, but got Unknown
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0382: Expected O, but got Unknown
		//IL_0384: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Expected O, but got Unknown
		//IL_0390: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Expected O, but got Unknown
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a6: Expected O, but got Unknown
		//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b2: Expected O, but got Unknown
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03be: Expected O, but got Unknown
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Expected O, but got Unknown
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected O, but got Unknown
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e2: Expected O, but got Unknown
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ee: Expected O, but got Unknown
		//IL_03f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Expected O, but got Unknown
		//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Expected O, but got Unknown
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Expected O, but got Unknown
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected O, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Expected O, but got Unknown
		//IL_042c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Expected O, but got Unknown
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Expected O, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected O, but got Unknown
		//IL_0450: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Expected O, but got Unknown
		//IL_045c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Expected O, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected O, but got Unknown
		//IL_0474: Unknown result type (might be due to invalid IL or missing references)
		//IL_047e: Expected O, but got Unknown
		//IL_0480: Unknown result type (might be due to invalid IL or missing references)
		//IL_048a: Expected O, but got Unknown
		//IL_048c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0496: Expected O, but got Unknown
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Expected O, but got Unknown
		//IL_04a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ae: Expected O, but got Unknown
		//IL_04b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ba: Expected O, but got Unknown
		//IL_04bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Expected O, but got Unknown
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Expected O, but got Unknown
		//IL_04d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04de: Expected O, but got Unknown
		//IL_04e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ea: Expected O, but got Unknown
		//IL_04ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f6: Expected O, but got Unknown
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0502: Expected O, but got Unknown
		//IL_0504: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Expected O, but got Unknown
		//IL_0510: Unknown result type (might be due to invalid IL or missing references)
		//IL_051a: Expected O, but got Unknown
		//IL_051c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0526: Expected O, but got Unknown
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_0532: Expected O, but got Unknown
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Expected O, but got Unknown
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_054a: Expected O, but got Unknown
		//IL_054c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0556: Expected O, but got Unknown
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_0562: Expected O, but got Unknown
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Expected O, but got Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_057a: Expected O, but got Unknown
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0586: Expected O, but got Unknown
		//IL_0588: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Expected O, but got Unknown
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_059e: Expected O, but got Unknown
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Expected O, but got Unknown
		//IL_05ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Expected O, but got Unknown
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c2: Expected O, but got Unknown
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ce: Expected O, but got Unknown
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Expected O, but got Unknown
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e6: Expected O, but got Unknown
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f2: Expected O, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Expected O, but got Unknown
		//IL_0600: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Expected O, but got Unknown
		//IL_060c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Expected O, but got Unknown
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_0622: Expected O, but got Unknown
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_062e: Expected O, but got Unknown
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_063a: Expected O, but got Unknown
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Expected O, but got Unknown
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0652: Expected O, but got Unknown
		//IL_0654: Unknown result type (might be due to invalid IL or missing references)
		//IL_065e: Expected O, but got Unknown
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Expected O, but got Unknown
		//IL_066c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0676: Expected O, but got Unknown
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_0682: Expected O, but got Unknown
		//IL_0684: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Expected O, but got Unknown
		//IL_0690: Unknown result type (might be due to invalid IL or missing references)
		//IL_069a: Expected O, but got Unknown
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Expected O, but got Unknown
		//IL_0751: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Expected O, but got Unknown
		//IL_081d: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_08aa: Expected O, but got Unknown
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_096c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0976: Expected O, but got Unknown
		//IL_09b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a38: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a42: Expected O, but got Unknown
		//IL_0a81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0e: Expected O, but got Unknown
		//IL_0b4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bda: Expected O, but got Unknown
		//IL_0c19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Expected O, but got Unknown
		//IL_0ce8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d83: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Expected O, but got Unknown
		//IL_0dcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e72: Expected O, but got Unknown
		//IL_0eaf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Expected O, but got Unknown
		//IL_0f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_1020: Unknown result type (might be due to invalid IL or missing references)
		//IL_102a: Expected O, but got Unknown
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_1134: Unknown result type (might be due to invalid IL or missing references)
		//IL_113e: Expected O, but got Unknown
		//IL_117a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1208: Expected O, but got Unknown
		//IL_1248: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_12ed: Expected O, but got Unknown
		//IL_132d: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d4: Expected O, but got Unknown
		//IL_14b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_152c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1536: Expected O, but got Unknown
		//IL_1576: Unknown result type (might be due to invalid IL or missing references)
		//IL_1612: Unknown result type (might be due to invalid IL or missing references)
		//IL_161c: Expected O, but got Unknown
		//IL_1669: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1701: Expected O, but got Unknown
		//IL_173e: Unknown result type (might be due to invalid IL or missing references)
		//IL_17c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_17cc: Expected O, but got Unknown
		//IL_180f: Unknown result type (might be due to invalid IL or missing references)
		//IL_18aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_18b4: Expected O, but got Unknown
		//IL_18f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1992: Unknown result type (might be due to invalid IL or missing references)
		//IL_199c: Expected O, but got Unknown
		//IL_19df: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a84: Expected O, but got Unknown
		//IL_1ac4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b69: Expected O, but got Unknown
		//IL_1bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c44: Expected O, but got Unknown
		//IL_1c84: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d29: Expected O, but got Unknown
		//IL_1d69: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e04: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e0e: Expected O, but got Unknown
		//IL_1e51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef6: Expected O, but got Unknown
		//IL_1f39: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fde: Expected O, but got Unknown
		//IL_2021: Unknown result type (might be due to invalid IL or missing references)
		//IL_20bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c6: Expected O, but got Unknown
		//IL_2106: Unknown result type (might be due to invalid IL or missing references)
		//IL_21a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ab: Expected O, but got Unknown
		//IL_21ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_2289: Unknown result type (might be due to invalid IL or missing references)
		//IL_2293: Expected O, but got Unknown
		//IL_22d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2371: Unknown result type (might be due to invalid IL or missing references)
		//IL_237b: Expected O, but got Unknown
		//IL_23be: Unknown result type (might be due to invalid IL or missing references)
		//IL_2479: Unknown result type (might be due to invalid IL or missing references)
		//IL_2483: Expected O, but got Unknown
		//IL_24a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b0: Expected O, but got Unknown
		//IL_24ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_258d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2597: Expected O, but got Unknown
		//IL_25ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_25c4: Expected O, but got Unknown
		//IL_2600: Unknown result type (might be due to invalid IL or missing references)
		//IL_2925: Unknown result type (might be due to invalid IL or missing references)
		//IL_294f: Unknown result type (might be due to invalid IL or missing references)
		//IL_29c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_29cb: Expected O, but got Unknown
		//IL_2a54: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a5e: Expected O, but got Unknown
		//IL_2ae5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aef: Expected O, but got Unknown
		//IL_2b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b80: Expected O, but got Unknown
		//IL_2c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c2e: Expected O, but got Unknown
		//IL_2c75: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d10: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d1a: Expected O, but got Unknown
		//IL_2d5e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2df9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e03: Expected O, but got Unknown
		//IL_2e4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2eef: Expected O, but got Unknown
		//IL_2f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fd8: Expected O, but got Unknown
		//IL_301f: Unknown result type (might be due to invalid IL or missing references)
		//IL_30cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_30d5: Expected O, but got Unknown
		//IL_311c: Unknown result type (might be due to invalid IL or missing references)
		//IL_31b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_31c1: Expected O, but got Unknown
		//IL_320b: Unknown result type (might be due to invalid IL or missing references)
		//IL_32a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_32b0: Expected O, but got Unknown
		//IL_32fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_3395: Unknown result type (might be due to invalid IL or missing references)
		//IL_339f: Expected O, but got Unknown
		//IL_33e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3495: Unknown result type (might be due to invalid IL or missing references)
		//IL_349f: Expected O, but got Unknown
		//IL_34e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_3592: Unknown result type (might be due to invalid IL or missing references)
		//IL_359c: Expected O, but got Unknown
		//IL_35e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_367e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3688: Expected O, but got Unknown
		//IL_36cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_377b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3785: Expected O, but got Unknown
		//IL_37c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_3864: Unknown result type (might be due to invalid IL or missing references)
		//IL_386e: Expected O, but got Unknown
		//IL_38b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_394d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3957: Expected O, but got Unknown
		//IL_399e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a39: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a43: Expected O, but got Unknown
		//IL_3a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b2c: Expected O, but got Unknown
		//IL_3b70: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c15: Expected O, but got Unknown
		//IL_3c5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf4: Expected O, but got Unknown
		//IL_3d3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3de7: Unknown result type (might be due to invalid IL or missing references)
		//IL_3df1: Expected O, but got Unknown
		//IL_3e35: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ee1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3eeb: Expected O, but got Unknown
		//IL_3f2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fc7: Expected O, but got Unknown
		//IL_404d: Unknown result type (might be due to invalid IL or missing references)
		//IL_4057: Expected O, but got Unknown
		//IL_40d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_40de: Expected O, but got Unknown
		//IL_411a: Unknown result type (might be due to invalid IL or missing references)
		//IL_418b: Unknown result type (might be due to invalid IL or missing references)
		//IL_4195: Expected O, but got Unknown
		//IL_41c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_4242: Unknown result type (might be due to invalid IL or missing references)
		//IL_424c: Expected O, but got Unknown
		//IL_427b: Unknown result type (might be due to invalid IL or missing references)
		//IL_469a: Unknown result type (might be due to invalid IL or missing references)
		//IL_46a4: Expected O, but got Unknown
		//IL_4720: Unknown result type (might be due to invalid IL or missing references)
		//IL_481c: Unknown result type (might be due to invalid IL or missing references)
		//IL_4826: Expected O, but got Unknown
		//IL_48a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_499e: Unknown result type (might be due to invalid IL or missing references)
		//IL_49a8: Expected O, but got Unknown
		//IL_4a27: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fae: Unknown result type (might be due to invalid IL or missing references)
		//IL_4fb8: Expected O, but got Unknown
		//IL_5005: Unknown result type (might be due to invalid IL or missing references)
		//IL_5341: Unknown result type (might be due to invalid IL or missing references)
		//IL_534b: Expected O, but got Unknown
		//IL_5832: Unknown result type (might be due to invalid IL or missing references)
		//IL_583c: Expected O, but got Unknown
		//IL_636f: Unknown result type (might be due to invalid IL or missing references)
		//IL_6379: Expected O, but got Unknown
		//IL_6435: Unknown result type (might be due to invalid IL or missing references)
		//IL_643f: Expected O, but got Unknown
		//IL_6619: Unknown result type (might be due to invalid IL or missing references)
		//IL_6623: Expected O, but got Unknown
		//IL_6639: Unknown result type (might be due to invalid IL or missing references)
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmClientInput));
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		Label2 = new Label();
		Label7 = new Label();
		Label1 = new Label();
		Label3 = new Label();
		Label6 = new Label();
		Label4 = new Label();
		Label5 = new Label();
		TxtBirthYear = new TextBox();
		TxtBirthMonth = new TextBox();
		TxtBirthDay = new TextBox();
		TxtWeekDay = new TextBox();
		cmbMF = new ComboBox();
		txtName = new TextBox();
		TxtBirthMinute = new TextBox();
		TxtBirthHour = new TextBox();
		CmbRot = new ComboBox();
		TxtBirthSecond = new TextBox();
		Button1 = new Button();
		TxtBirthPlace = new TextBox();
		TxtLatNS = new TextBox();
		TxtLatSec = new TextBox();
		TxtLatMin = new TextBox();
		TxtLatDeg = new TextBox();
		TxtLonEW = new TextBox();
		TxtLonSec = new TextBox();
		TxtLonMin = new TextBox();
		TxtLonDeg = new TextBox();
		TxtTzMM = new TextBox();
		TxtTzHH = new TextBox();
		TxtTzPM = new TextBox();
		TxtTcMM = new TextBox();
		TxtTcHH = new TextBox();
		TxtTcPM = new TextBox();
		BtnNow = new Button();
		BtnCopyDate = new Button();
		GroupBox2 = new GroupBox();
		Label26 = new Label();
		Label24 = new Label();
		Label23 = new Label();
		Label22 = new Label();
		txtTZMMCur = new TextBox();
		txtLonMMCur = new TextBox();
		txtTZHHCur = new TextBox();
		txtLonDDCur = new TextBox();
		txtTZPMCur = new TextBox();
		txtLonEWCur = new TextBox();
		txtTcMMcur = new TextBox();
		txtTcHHcur = new TextBox();
		txtTcPMcur = new TextBox();
		TextBox3 = new TextBox();
		txtLatNSCur = new TextBox();
		TextBox1 = new TextBox();
		txtLatMMCur = new TextBox();
		txtLatDDCur = new TextBox();
		txtSSCur = new TextBox();
		txtMMCur = new TextBox();
		txtHHCur = new TextBox();
		TxtRPWeekday = new TextBox();
		txtYearCur = new TextBox();
		txtMonthCur = new TextBox();
		txtDayCur = new TextBox();
		Label25 = new Label();
		Label27 = new Label();
		BtnGhati = new Button();
		txtVighatis = new TextBox();
		txtGhatis = new TextBox();
		Button2 = new Button();
		Button3 = new Button();
		Label8 = new Label();
		Panel1 = new Panel();
		Label17 = new Label();
		ComboBox1 = new ComboBox();
		Label9 = new Label();
		CmbLang = new ComboBox();
		BtnRandom = new Button();
		CmbHorNo = new ComboBox();
		Panel2 = new Panel();
		Label18 = new Label();
		Label19 = new Label();
		Button4 = new Button();
		Label16 = new Label();
		Label15 = new Label();
		Label14 = new Label();
		Label13 = new Label();
		Label10 = new Label();
		Label11 = new Label();
		Label21 = new Label();
		Panel3 = new Panel();
		TextBox2 = new TextBox();
		Label12 = new Label();
		Panel4 = new Panel();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		Column21 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column17 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		Column18 = new DataGridViewTextBoxColumn();
		Column19 = new DataGridViewTextBoxColumn();
		Column20 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		Column22 = new DataGridViewTextBoxColumn();
		Column23 = new DataGridViewTextBoxColumn();
		Column24 = new DataGridViewTextBoxColumn();
		Label20 = new Label();
		Button5 = new Button();
		Button6 = new Button();
		((Control)GroupBox2).SuspendLayout();
		((Control)Panel1).SuspendLayout();
		((Control)Panel2).SuspendLayout();
		((Control)Panel3).SuspendLayout();
		((Control)Panel4).SuspendLayout();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)Label2).Anchor = (AnchorStyles)8;
		((Control)Label2).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label2.ImeMode = (ImeMode)0;
		Label label = Label2;
		Point location = new Point(-162, 177);
		((Control)label).Location = location;
		Label label2 = Label2;
		Padding val2 = default(Padding);
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label2).Margin = val2;
		((Control)Label2).Name = "Label2";
		Label label3 = Label2;
		Size size = new Size(172, 28);
		((Control)label3).Size = size;
		((Control)Label2).TabIndex = 173;
		Label2.Text = "Date (DD-MM-YYY) :";
		Label2.TextAlign = (ContentAlignment)64;
		((Control)Label7).Anchor = (AnchorStyles)8;
		((Control)Label7).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label7.ImeMode = (ImeMode)0;
		Label label4 = Label7;
		location = new Point(-162, 300);
		((Control)label4).Location = location;
		Label label5 = Label7;
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label5).Margin = val2;
		((Control)Label7).Name = "Label7";
		Label label6 = Label7;
		size = new Size(172, 28);
		((Control)label6).Size = size;
		((Control)Label7).TabIndex = 178;
		Label7.Text = "Longitude :";
		Label7.TextAlign = (ContentAlignment)64;
		((Control)Label1).Anchor = (AnchorStyles)8;
		((Control)Label1).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label1.ImeMode = (ImeMode)0;
		Label label7 = Label1;
		location = new Point(-162, 149);
		((Control)label7).Location = location;
		Label label8 = Label1;
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label8).Margin = val2;
		((Control)Label1).Name = "Label1";
		Label label9 = Label1;
		size = new Size(172, 28);
		((Control)label9).Size = size;
		((Control)Label1).TabIndex = 172;
		Label1.Text = "Name :";
		Label1.TextAlign = (ContentAlignment)64;
		((Control)Label3).Anchor = (AnchorStyles)8;
		((Control)Label3).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label3.ImeMode = (ImeMode)0;
		Label label10 = Label3;
		location = new Point(-162, 211);
		((Control)label10).Location = location;
		Label label11 = Label3;
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label11).Margin = val2;
		((Control)Label3).Name = "Label3";
		Label label12 = Label3;
		size = new Size(172, 28);
		((Control)label12).Size = size;
		((Control)Label3).TabIndex = 174;
		Label3.Text = "Time (HH:MM:SS):";
		Label3.TextAlign = (ContentAlignment)64;
		((Control)Label6).Anchor = (AnchorStyles)8;
		((Control)Label6).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label6.ImeMode = (ImeMode)0;
		Label label13 = Label6;
		location = new Point(-162, 328);
		((Control)label13).Location = location;
		Label label14 = Label6;
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label14).Margin = val2;
		((Control)Label6).Name = "Label6";
		Label label15 = Label6;
		size = new Size(172, 28);
		((Control)label15).Size = size;
		((Control)Label6).TabIndex = 177;
		Label6.Text = "Time Zone / Corr :";
		Label6.TextAlign = (ContentAlignment)64;
		((Control)Label4).Anchor = (AnchorStyles)8;
		((Control)Label4).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label4.ImeMode = (ImeMode)0;
		Label label16 = Label4;
		location = new Point(-162, 238);
		((Control)label16).Location = location;
		Label label17 = Label4;
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label17).Margin = val2;
		((Control)Label4).Name = "Label4";
		Label label18 = Label4;
		size = new Size(172, 28);
		((Control)label18).Size = size;
		((Control)Label4).TabIndex = 175;
		Label4.Text = "Place of Birth :";
		Label4.TextAlign = (ContentAlignment)64;
		((Control)Label5).Anchor = (AnchorStyles)8;
		((Control)Label5).Font = new Font("Tahoma", 11.25f, (FontStyle)1);
		Label5.ImeMode = (ImeMode)0;
		Label label19 = Label5;
		location = new Point(-162, 267);
		((Control)label19).Location = location;
		Label label20 = Label5;
		((Padding)(ref val2))._002Ector(4, 0, 4, 0);
		((Control)label20).Margin = val2;
		((Control)Label5).Name = "Label5";
		Label label21 = Label5;
		size = new Size(172, 28);
		((Control)label21).Size = size;
		((Control)Label5).TabIndex = 176;
		Label5.Text = "Latitude :";
		Label5.TextAlign = (ContentAlignment)64;
		((TextBoxBase)TxtBirthYear).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthYear).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthYear).ForeColor = Color.Red;
		TextBox txtBirthYear = TxtBirthYear;
		location = new Point(207, 66);
		((Control)txtBirthYear).Location = location;
		TextBox txtBirthYear2 = TxtBirthYear;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthYear2).Margin = val2;
		((TextBoxBase)TxtBirthYear).MaxLength = 4;
		TxtBirthYear.Multiline = true;
		((Control)TxtBirthYear).Name = "TxtBirthYear";
		TextBox txtBirthYear3 = TxtBirthYear;
		size = new Size(61, 26);
		((Control)txtBirthYear3).Size = size;
		((Control)TxtBirthYear).TabIndex = 184;
		TxtBirthYear.Text = "1964";
		TxtBirthYear.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthMonth).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthMonth).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthMonth).ForeColor = Color.Red;
		TextBox txtBirthMonth = TxtBirthMonth;
		location = new Point(145, 66);
		((Control)txtBirthMonth).Location = location;
		TextBox txtBirthMonth2 = TxtBirthMonth;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthMonth2).Margin = val2;
		((TextBoxBase)TxtBirthMonth).MaxLength = 2;
		TxtBirthMonth.Multiline = true;
		((Control)TxtBirthMonth).Name = "TxtBirthMonth";
		TextBox txtBirthMonth3 = TxtBirthMonth;
		size = new Size(61, 26);
		((Control)txtBirthMonth3).Size = size;
		((Control)TxtBirthMonth).TabIndex = 183;
		TxtBirthMonth.Text = "01";
		TxtBirthMonth.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthDay).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthDay).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthDay).ForeColor = Color.Red;
		TextBox txtBirthDay = TxtBirthDay;
		location = new Point(82, 66);
		((Control)txtBirthDay).Location = location;
		TextBox txtBirthDay2 = TxtBirthDay;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthDay2).Margin = val2;
		((TextBoxBase)TxtBirthDay).MaxLength = 2;
		TxtBirthDay.Multiline = true;
		((Control)TxtBirthDay).Name = "TxtBirthDay";
		TextBox txtBirthDay3 = TxtBirthDay;
		size = new Size(61, 26);
		((Control)txtBirthDay3).Size = size;
		((Control)TxtBirthDay).TabIndex = 182;
		TxtBirthDay.Text = "05";
		TxtBirthDay.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtWeekDay).BorderStyle = (BorderStyle)1;
		((Control)TxtWeekDay).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtWeekDay).ForeColor = Color.Red;
		TextBox txtWeekDay = TxtWeekDay;
		location = new Point(269, 66);
		((Control)txtWeekDay).Location = location;
		TextBox txtWeekDay2 = TxtWeekDay;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtWeekDay2).Margin = val2;
		TxtWeekDay.Multiline = true;
		((Control)TxtWeekDay).Name = "TxtWeekDay";
		TextBox txtWeekDay3 = TxtWeekDay;
		size = new Size(73, 26);
		((Control)txtWeekDay3).Size = size;
		((Control)TxtWeekDay).TabIndex = 501;
		TxtWeekDay.TextAlign = (HorizontalAlignment)2;
		cmbMF.BackColor = Color.White;
		cmbMF.FlatStyle = (FlatStyle)3;
		((Control)cmbMF).Font = new Font("Tahoma", 9f, (FontStyle)1);
		cmbMF.ForeColor = Color.Red;
		((ListControl)cmbMF).FormattingEnabled = true;
		cmbMF.Items.AddRange(new object[3] { "M", "F", "T" });
		ComboBox obj = cmbMF;
		location = new Point(554, 6);
		((Control)obj).Location = location;
		ComboBox obj2 = cmbMF;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj2).Margin = val2;
		((Control)cmbMF).Name = "cmbMF";
		ComboBox obj3 = cmbMF;
		size = new Size(66, 22);
		((Control)obj3).Size = size;
		((Control)cmbMF).TabIndex = 180;
		cmbMF.Text = "M";
		((TextBoxBase)txtName).BackColor = Color.White;
		((TextBoxBase)txtName).BorderStyle = (BorderStyle)1;
		((Control)txtName).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)txtName).ForeColor = Color.Red;
		TextBox obj4 = txtName;
		location = new Point(82, 7);
		((Control)obj4).Location = location;
		TextBox obj5 = txtName;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj5).Margin = val2;
		txtName.Multiline = true;
		((Control)txtName).Name = "txtName";
		TextBox obj6 = txtName;
		size = new Size(466, 52);
		((Control)obj6).Size = size;
		((Control)txtName).TabIndex = 179;
		txtName.Text = "Baskaran S/o S.Krishnan";
		((TextBoxBase)TxtBirthMinute).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthMinute).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthMinute).ForeColor = Color.Red;
		TextBox txtBirthMinute = TxtBirthMinute;
		location = new Point(537, 66);
		((Control)txtBirthMinute).Location = location;
		TextBox txtBirthMinute2 = TxtBirthMinute;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthMinute2).Margin = val2;
		((TextBoxBase)TxtBirthMinute).MaxLength = 2;
		TxtBirthMinute.Multiline = true;
		((Control)TxtBirthMinute).Name = "TxtBirthMinute";
		TextBox txtBirthMinute3 = TxtBirthMinute;
		size = new Size(61, 26);
		((Control)txtBirthMinute3).Size = size;
		((Control)TxtBirthMinute).TabIndex = 188;
		TxtBirthMinute.Text = "59";
		TxtBirthMinute.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtBirthHour).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthHour).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthHour).ForeColor = Color.Red;
		TextBox txtBirthHour = TxtBirthHour;
		location = new Point(474, 66);
		((Control)txtBirthHour).Location = location;
		TextBox txtBirthHour2 = TxtBirthHour;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthHour2).Margin = val2;
		((TextBoxBase)TxtBirthHour).MaxLength = 2;
		TxtBirthHour.Multiline = true;
		((Control)TxtBirthHour).Name = "TxtBirthHour";
		TextBox txtBirthHour3 = TxtBirthHour;
		size = new Size(61, 26);
		((Control)txtBirthHour3).Size = size;
		((Control)TxtBirthHour).TabIndex = 187;
		TxtBirthHour.Text = "03";
		TxtBirthHour.TextAlign = (HorizontalAlignment)2;
		CmbRot.BackColor = Color.White;
		((Control)CmbRot).Font = new Font("Tahoma", 12f, (FontStyle)1);
		CmbRot.ForeColor = Color.Red;
		((ListControl)CmbRot).FormattingEnabled = true;
		CmbRot.Items.AddRange(new object[12]
		{
			"1", "2", "3", "4", "5", "6", "7", "8", "9", "10",
			"11", "12"
		});
		ComboBox cmbRot = CmbRot;
		location = new Point(97, 233);
		((Control)cmbRot).Location = location;
		ComboBox cmbRot2 = CmbRot;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)cmbRot2).Margin = val2;
		((Control)CmbRot).Name = "CmbRot";
		ComboBox cmbRot3 = CmbRot;
		size = new Size(66, 27);
		((Control)cmbRot3).Size = size;
		((Control)CmbRot).TabIndex = 501;
		CmbRot.Text = "1";
		((TextBoxBase)TxtBirthSecond).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthSecond).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthSecond).ForeColor = Color.Red;
		TextBox txtBirthSecond = TxtBirthSecond;
		location = new Point(599, 66);
		((Control)txtBirthSecond).Location = location;
		TextBox txtBirthSecond2 = TxtBirthSecond;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthSecond2).Margin = val2;
		((TextBoxBase)TxtBirthSecond).MaxLength = 2;
		TxtBirthSecond.Multiline = true;
		((Control)TxtBirthSecond).Name = "TxtBirthSecond";
		TextBox txtBirthSecond3 = TxtBirthSecond;
		size = new Size(61, 26);
		((Control)txtBirthSecond3).Size = size;
		((Control)TxtBirthSecond).TabIndex = 189;
		TxtBirthSecond.Text = "25";
		TxtBirthSecond.TextAlign = (HorizontalAlignment)2;
		((ButtonBase)Button1).BackColor = SystemColors.ButtonFace;
		((Control)Button1).Font = new Font("Tahoma", 9f);
		((Control)Button1).ForeColor = SystemColors.ActiveCaptionText;
		((ButtonBase)Button1).ImeMode = (ImeMode)0;
		Button button = Button1;
		location = new Point(387, 98);
		((Control)button).Location = location;
		Button button2 = Button1;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)button2).Margin = val2;
		((Control)Button1).Name = "Button1";
		Button button3 = Button1;
		size = new Size(79, 25);
		((Control)button3).Size = size;
		((Control)Button1).TabIndex = 192;
		((ButtonBase)Button1).Text = "Find Place";
		((ButtonBase)Button1).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		((TextBoxBase)TxtBirthPlace).BorderStyle = (BorderStyle)1;
		((Control)TxtBirthPlace).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtBirthPlace).ForeColor = Color.Red;
		TextBox txtBirthPlace = TxtBirthPlace;
		location = new Point(83, 96);
		((Control)txtBirthPlace).Location = location;
		TextBox txtBirthPlace2 = TxtBirthPlace;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtBirthPlace2).Margin = val2;
		TxtBirthPlace.Multiline = true;
		((Control)TxtBirthPlace).Name = "TxtBirthPlace";
		TextBox txtBirthPlace3 = TxtBirthPlace;
		size = new Size(291, 26);
		((Control)txtBirthPlace3).Size = size;
		((Control)TxtBirthPlace).TabIndex = 191;
		TxtBirthPlace.Text = "Bodinayakkanur, TamilNadu, India";
		((TextBoxBase)TxtLatNS).BorderStyle = (BorderStyle)1;
		((Control)TxtLatNS).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLatNS).ForeColor = Color.Red;
		TextBox txtLatNS = TxtLatNS;
		location = new Point(290, 128);
		((Control)txtLatNS).Location = location;
		TextBox txtLatNS2 = TxtLatNS;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLatNS2).Margin = val2;
		((TextBoxBase)TxtLatNS).MaxLength = 1;
		TxtLatNS.Multiline = true;
		((Control)TxtLatNS).Name = "TxtLatNS";
		TextBox txtLatNS3 = TxtLatNS;
		size = new Size(62, 28);
		((Control)txtLatNS3).Size = size;
		((Control)TxtLatNS).TabIndex = 196;
		TxtLatNS.Text = "N";
		TxtLatNS.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatSec).BorderStyle = (BorderStyle)1;
		((Control)TxtLatSec).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLatSec).ForeColor = Color.Red;
		TextBox txtLatSec = TxtLatSec;
		location = new Point(221, 128);
		((Control)txtLatSec).Location = location;
		TextBox txtLatSec2 = TxtLatSec;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLatSec2).Margin = val2;
		((TextBoxBase)TxtLatSec).MaxLength = 2;
		TxtLatSec.Multiline = true;
		((Control)TxtLatSec).Name = "TxtLatSec";
		TextBox txtLatSec3 = TxtLatSec;
		size = new Size(61, 28);
		((Control)txtLatSec3).Size = size;
		((Control)TxtLatSec).TabIndex = 195;
		TxtLatSec.Text = "00";
		TxtLatSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatMin).BorderStyle = (BorderStyle)1;
		((Control)TxtLatMin).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLatMin).ForeColor = Color.Red;
		TextBox txtLatMin = TxtLatMin;
		location = new Point(152, 128);
		((Control)txtLatMin).Location = location;
		TextBox txtLatMin2 = TxtLatMin;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLatMin2).Margin = val2;
		((TextBoxBase)TxtLatMin).MaxLength = 2;
		TxtLatMin.Multiline = true;
		((Control)TxtLatMin).Name = "TxtLatMin";
		TextBox txtLatMin3 = TxtLatMin;
		size = new Size(61, 28);
		((Control)txtLatMin3).Size = size;
		((Control)TxtLatMin).TabIndex = 194;
		TxtLatMin.Text = "01";
		TxtLatMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLatDeg).BorderStyle = (BorderStyle)1;
		((Control)TxtLatDeg).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLatDeg).ForeColor = Color.Red;
		TextBox txtLatDeg = TxtLatDeg;
		location = new Point(83, 128);
		((Control)txtLatDeg).Location = location;
		TextBox txtLatDeg2 = TxtLatDeg;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLatDeg2).Margin = val2;
		((TextBoxBase)TxtLatDeg).MaxLength = 2;
		TxtLatDeg.Multiline = true;
		((Control)TxtLatDeg).Name = "TxtLatDeg";
		TextBox txtLatDeg3 = TxtLatDeg;
		size = new Size(61, 28);
		((Control)txtLatDeg3).Size = size;
		((Control)TxtLatDeg).TabIndex = 193;
		TxtLatDeg.Text = "10";
		TxtLatDeg.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonEW).BorderStyle = (BorderStyle)1;
		((Control)TxtLonEW).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLonEW).ForeColor = Color.Red;
		TextBox txtLonEW = TxtLonEW;
		location = new Point(602, 128);
		((Control)txtLonEW).Location = location;
		TextBox txtLonEW2 = TxtLonEW;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLonEW2).Margin = val2;
		((TextBoxBase)TxtLonEW).MaxLength = 1;
		((Control)TxtLonEW).Name = "TxtLonEW";
		TextBox txtLonEW3 = TxtLonEW;
		size = new Size(61, 26);
		((Control)txtLonEW3).Size = size;
		((Control)TxtLonEW).TabIndex = 200;
		TxtLonEW.Text = "E";
		TxtLonEW.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonSec).BorderStyle = (BorderStyle)1;
		((Control)TxtLonSec).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLonSec).ForeColor = Color.Red;
		TextBox txtLonSec = TxtLonSec;
		location = new Point(538, 127);
		((Control)txtLonSec).Location = location;
		TextBox txtLonSec2 = TxtLonSec;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLonSec2).Margin = val2;
		((TextBoxBase)TxtLonSec).MaxLength = 2;
		TxtLonSec.Multiline = true;
		((Control)TxtLonSec).Name = "TxtLonSec";
		TextBox txtLonSec3 = TxtLonSec;
		size = new Size(61, 28);
		((Control)txtLonSec3).Size = size;
		((Control)TxtLonSec).TabIndex = 199;
		TxtLonSec.Text = "00";
		TxtLonSec.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonMin).BorderStyle = (BorderStyle)1;
		((Control)TxtLonMin).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLonMin).ForeColor = Color.Red;
		TextBox txtLonMin = TxtLonMin;
		location = new Point(474, 127);
		((Control)txtLonMin).Location = location;
		TextBox txtLonMin2 = TxtLonMin;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLonMin2).Margin = val2;
		((TextBoxBase)TxtLonMin).MaxLength = 2;
		TxtLonMin.Multiline = true;
		((Control)TxtLonMin).Name = "TxtLonMin";
		TextBox txtLonMin3 = TxtLonMin;
		size = new Size(61, 28);
		((Control)txtLonMin3).Size = size;
		((Control)TxtLonMin).TabIndex = 198;
		TxtLonMin.Text = "21";
		TxtLonMin.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtLonDeg).BorderStyle = (BorderStyle)1;
		((Control)TxtLonDeg).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtLonDeg).ForeColor = Color.Red;
		TextBox txtLonDeg = TxtLonDeg;
		location = new Point(409, 128);
		((Control)txtLonDeg).Location = location;
		TextBox txtLonDeg2 = TxtLonDeg;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtLonDeg2).Margin = val2;
		((TextBoxBase)TxtLonDeg).MaxLength = 2;
		TxtLonDeg.Multiline = true;
		((Control)TxtLonDeg).Name = "TxtLonDeg";
		TextBox txtLonDeg3 = TxtLonDeg;
		size = new Size(61, 28);
		((Control)txtLonDeg3).Size = size;
		((Control)TxtLonDeg).TabIndex = 197;
		TxtLonDeg.Text = "77";
		TxtLonDeg.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTzMM).BorderStyle = (BorderStyle)1;
		((Control)TxtTzMM).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtTzMM).ForeColor = Color.Red;
		TextBox txtTzMM = TxtTzMM;
		location = new Point(221, 160);
		((Control)txtTzMM).Location = location;
		TextBox txtTzMM2 = TxtTzMM;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtTzMM2).Margin = val2;
		((TextBoxBase)TxtTzMM).MaxLength = 2;
		TxtTzMM.Multiline = true;
		((Control)TxtTzMM).Name = "TxtTzMM";
		TextBox txtTzMM3 = TxtTzMM;
		size = new Size(61, 25);
		((Control)txtTzMM3).Size = size;
		((Control)TxtTzMM).TabIndex = 203;
		TxtTzMM.Text = "30";
		TxtTzMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTzHH).BorderStyle = (BorderStyle)1;
		((Control)TxtTzHH).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtTzHH).ForeColor = Color.Red;
		TextBox txtTzHH = TxtTzHH;
		location = new Point(152, 161);
		((Control)txtTzHH).Location = location;
		TextBox txtTzHH2 = TxtTzHH;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtTzHH2).Margin = val2;
		((TextBoxBase)TxtTzHH).MaxLength = 2;
		TxtTzHH.Multiline = true;
		((Control)TxtTzHH).Name = "TxtTzHH";
		TextBox txtTzHH3 = TxtTzHH;
		size = new Size(61, 25);
		((Control)txtTzHH3).Size = size;
		((Control)TxtTzHH).TabIndex = 202;
		TxtTzHH.Text = "05";
		TxtTzHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTzPM).BorderStyle = (BorderStyle)1;
		((Control)TxtTzPM).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtTzPM).ForeColor = Color.Red;
		TextBox txtTzPM = TxtTzPM;
		location = new Point(83, 161);
		((Control)txtTzPM).Location = location;
		TextBox txtTzPM2 = TxtTzPM;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtTzPM2).Margin = val2;
		((TextBoxBase)TxtTzPM).MaxLength = 1;
		TxtTzPM.Multiline = true;
		((Control)TxtTzPM).Name = "TxtTzPM";
		TextBox txtTzPM3 = TxtTzPM;
		size = new Size(61, 25);
		((Control)txtTzPM3).Size = size;
		((Control)TxtTzPM).TabIndex = 201;
		TxtTzPM.Text = "+";
		TxtTzPM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTcMM).BorderStyle = (BorderStyle)1;
		((Control)TxtTcMM).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtTcMM).ForeColor = Color.Red;
		TextBox txtTcMM = TxtTcMM;
		location = new Point(449, 163);
		((Control)txtTcMM).Location = location;
		TextBox txtTcMM2 = TxtTcMM;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtTcMM2).Margin = val2;
		((TextBoxBase)TxtTcMM).MaxLength = 2;
		TxtTcMM.Multiline = true;
		((Control)TxtTcMM).Name = "TxtTcMM";
		TextBox txtTcMM3 = TxtTcMM;
		size = new Size(55, 25);
		((Control)txtTcMM3).Size = size;
		((Control)TxtTcMM).TabIndex = 206;
		TxtTcMM.Text = "00";
		TxtTcMM.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTcHH).BorderStyle = (BorderStyle)1;
		((Control)TxtTcHH).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtTcHH).ForeColor = Color.Red;
		TextBox txtTcHH = TxtTcHH;
		location = new Point(368, 163);
		((Control)txtTcHH).Location = location;
		TextBox txtTcHH2 = TxtTcHH;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtTcHH2).Margin = val2;
		((TextBoxBase)TxtTcHH).MaxLength = 2;
		TxtTcHH.Multiline = true;
		((Control)TxtTcHH).Name = "TxtTcHH";
		TextBox txtTcHH3 = TxtTcHH;
		size = new Size(73, 25);
		((Control)txtTcHH3).Size = size;
		((Control)TxtTcHH).TabIndex = 205;
		TxtTcHH.Text = "00";
		TxtTcHH.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtTcPM).BorderStyle = (BorderStyle)1;
		((Control)TxtTcPM).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtTcPM).ForeColor = Color.Red;
		TextBox txtTcPM = TxtTcPM;
		location = new Point(289, 161);
		((Control)txtTcPM).Location = location;
		TextBox txtTcPM2 = TxtTcPM;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtTcPM2).Margin = val2;
		((TextBoxBase)TxtTcPM).MaxLength = 1;
		TxtTcPM.Multiline = true;
		((Control)TxtTcPM).Name = "TxtTcPM";
		TextBox txtTcPM3 = TxtTcPM;
		size = new Size(73, 25);
		((Control)txtTcPM3).Size = size;
		((Control)TxtTcPM).TabIndex = 204;
		TxtTcPM.Text = "+";
		TxtTcPM.TextAlign = (HorizontalAlignment)2;
		((ButtonBase)BtnNow).BackColor = SystemColors.ButtonFace;
		((ButtonBase)BtnNow).FlatAppearance.BorderSize = 0;
		((ButtonBase)BtnNow).FlatStyle = (FlatStyle)0;
		((Control)BtnNow).Font = new Font("Wingdings", 14f);
		((Control)BtnNow).ForeColor = SystemColors.ActiveCaptionText;
		((ButtonBase)BtnNow).Image = (Image)componentResourceManager.GetObject("BtnNow.Image");
		((ButtonBase)BtnNow).ImeMode = (ImeMode)0;
		Button btnNow = BtnNow;
		location = new Point(283, 102);
		((Control)btnNow).Location = location;
		Button btnNow2 = BtnNow;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)btnNow2).Margin = val2;
		((Control)BtnNow).Name = "BtnNow";
		Button btnNow3 = BtnNow;
		size = new Size(37, 42);
		((Control)btnNow3).Size = size;
		((Control)BtnNow).TabIndex = 233;
		((ButtonBase)BtnNow).Text = "¹";
		((ButtonBase)BtnNow).UseVisualStyleBackColor = false;
		((ButtonBase)BtnCopyDate).BackColor = SystemColors.ButtonFace;
		((ButtonBase)BtnCopyDate).FlatAppearance.BorderSize = 0;
		((ButtonBase)BtnCopyDate).FlatStyle = (FlatStyle)0;
		((Control)BtnCopyDate).Font = new Font("Franklin Gothic Medium", 9.75f);
		((Control)BtnCopyDate).ForeColor = SystemColors.ControlLightLight;
		((ButtonBase)BtnCopyDate).Image = (Image)componentResourceManager.GetObject("BtnCopyDate.Image");
		((ButtonBase)BtnCopyDate).ImeMode = (ImeMode)0;
		Button btnCopyDate = BtnCopyDate;
		location = new Point(282, 58);
		((Control)btnCopyDate).Location = location;
		Button btnCopyDate2 = BtnCopyDate;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)btnCopyDate2).Margin = val2;
		((Control)BtnCopyDate).Name = "BtnCopyDate";
		Button btnCopyDate3 = BtnCopyDate;
		size = new Size(37, 40);
		((Control)btnCopyDate3).Size = size;
		((Control)BtnCopyDate).TabIndex = 232;
		((ButtonBase)BtnCopyDate).Text = "RP";
		((ButtonBase)BtnCopyDate).UseVisualStyleBackColor = false;
		((Control)GroupBox2).Controls.Add((Control)(object)Label26);
		((Control)GroupBox2).Controls.Add((Control)(object)Label24);
		((Control)GroupBox2).Controls.Add((Control)(object)Label23);
		((Control)GroupBox2).Controls.Add((Control)(object)Label22);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLonMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)BtnNow);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZHHCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLonDDCur);
		((Control)GroupBox2).Controls.Add((Control)(object)BtnCopyDate);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZPMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLonEWCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTcMMcur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTcHHcur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTcPMcur);
		((Control)GroupBox2).Controls.Add((Control)(object)TextBox3);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLatNSCur);
		((Control)GroupBox2).Controls.Add((Control)(object)TextBox1);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLatMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLatDDCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtSSCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtHHCur);
		((Control)GroupBox2).Controls.Add((Control)(object)TxtRPWeekday);
		((Control)GroupBox2).Controls.Add((Control)(object)txtYearCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtMonthCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtDayCur);
		((Control)GroupBox2).Controls.Add((Control)(object)Label25);
		((Control)GroupBox2).Controls.Add((Control)(object)Label27);
		GroupBox groupBox = GroupBox2;
		location = new Point(3, 1);
		((Control)groupBox).Location = location;
		GroupBox groupBox2 = GroupBox2;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)groupBox2).Margin = val2;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox3 = GroupBox2;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)groupBox3).Padding = val2;
		GroupBox groupBox4 = GroupBox2;
		size = new Size(331, 181);
		((Control)groupBox4).Size = size;
		((Control)GroupBox2).TabIndex = 0;
		GroupBox2.TabStop = false;
		GroupBox2.Text = "Ruling Planet Details";
		Label26.AutoSize = true;
		((Control)Label26).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label22 = Label26;
		location = new Point(0, 150);
		((Control)label22).Location = location;
		((Control)Label26).Name = "Label26";
		Label label23 = Label26;
		size = new Size(51, 26);
		((Control)label23).Size = size;
		((Control)Label26).TabIndex = 526;
		Label26.Text = "Tz :";
		Label24.AutoSize = true;
		((Control)Label24).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label24 = Label24;
		location = new Point(11, 90);
		((Control)label24).Location = location;
		((Control)Label24).Name = "Label24";
		Label label25 = Label24;
		size = new Size(59, 26);
		((Control)label25).Size = size;
		((Control)Label24).TabIndex = 524;
		Label24.Text = "Lat :";
		Label23.AutoSize = true;
		((Control)Label23).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label26 = Label23;
		location = new Point(-3, 61);
		((Control)label26).Location = location;
		((Control)Label23).Name = "Label23";
		Label label27 = Label23;
		size = new Size(78, 26);
		((Control)label27).Size = size;
		((Control)Label23).TabIndex = 523;
		Label23.Text = "Time :";
		Label22.AutoSize = true;
		((Control)Label22).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label28 = Label22;
		location = new Point(-1, 32);
		((Control)label28).Location = location;
		((Control)Label22).Name = "Label22";
		Label label29 = Label22;
		size = new Size(76, 26);
		((Control)label29).Size = size;
		((Control)Label22).TabIndex = 522;
		Label22.Text = "Date :";
		((TextBoxBase)txtTZMMCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtTZMMCur).BorderStyle = (BorderStyle)1;
		((Control)txtTZMMCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtTZMMCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj7 = txtTZMMCur;
		location = new Point(125, 147);
		((Control)obj7).Location = location;
		TextBox obj8 = txtTZMMCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj8).Margin = val2;
		((TextBoxBase)txtTZMMCur).MaxLength = 2;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		TextBox obj9 = txtTZMMCur;
		size = new Size(40, 27);
		((Control)obj9).Size = size;
		((Control)txtTZMMCur).TabIndex = 520;
		txtTZMMCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtLonMMCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtLonMMCur).BorderStyle = (BorderStyle)1;
		((Control)txtLonMMCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtLonMMCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj10 = txtLonMMCur;
		location = new Point(117, 117);
		((Control)obj10).Location = location;
		TextBox obj11 = txtLonMMCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj11).Margin = val2;
		((TextBoxBase)txtLonMMCur).MaxLength = 2;
		((Control)txtLonMMCur).Name = "txtLonMMCur";
		TextBox obj12 = txtLonMMCur;
		size = new Size(45, 27);
		((Control)obj12).Size = size;
		((Control)txtLonMMCur).TabIndex = 512;
		txtLonMMCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtTZHHCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtTZHHCur).BorderStyle = (BorderStyle)1;
		((Control)txtTZHHCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtTZHHCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj13 = txtTZHHCur;
		location = new Point(83, 147);
		((Control)obj13).Location = location;
		TextBox obj14 = txtTZHHCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj14).Margin = val2;
		((TextBoxBase)txtTZHHCur).MaxLength = 2;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		TextBox obj15 = txtTZHHCur;
		size = new Size(40, 27);
		((Control)obj15).Size = size;
		((Control)txtTZHHCur).TabIndex = 519;
		txtTZHHCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtLonDDCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtLonDDCur).BorderStyle = (BorderStyle)1;
		((Control)txtLonDDCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtLonDDCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj16 = txtLonDDCur;
		location = new Point(57, 117);
		((Control)obj16).Location = location;
		TextBox obj17 = txtLonDDCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj17).Margin = val2;
		((TextBoxBase)txtLonDDCur).MaxLength = 2;
		((Control)txtLonDDCur).Name = "txtLonDDCur";
		TextBox obj18 = txtLonDDCur;
		size = new Size(58, 27);
		((Control)obj18).Size = size;
		((Control)txtLonDDCur).TabIndex = 511;
		txtLonDDCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtTZPMCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtTZPMCur).BorderStyle = (BorderStyle)1;
		((Control)txtTZPMCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtTZPMCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj19 = txtTZPMCur;
		location = new Point(42, 147);
		((Control)obj19).Location = location;
		TextBox obj20 = txtTZPMCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj20).Margin = val2;
		((TextBoxBase)txtTZPMCur).MaxLength = 1;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		TextBox obj21 = txtTZPMCur;
		size = new Size(40, 27);
		((Control)obj21).Size = size;
		((Control)txtTZPMCur).TabIndex = 518;
		txtTZPMCur.Text = "+";
		txtTZPMCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtLonEWCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtLonEWCur).BorderStyle = (BorderStyle)1;
		((Control)txtLonEWCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtLonEWCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj22 = txtLonEWCur;
		location = new Point(208, 115);
		((Control)obj22).Location = location;
		TextBox obj23 = txtLonEWCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj23).Margin = val2;
		((TextBoxBase)txtLonEWCur).MaxLength = 1;
		((Control)txtLonEWCur).Name = "txtLonEWCur";
		TextBox obj24 = txtLonEWCur;
		size = new Size(40, 27);
		((Control)obj24).Size = size;
		((Control)txtLonEWCur).TabIndex = 514;
		txtLonEWCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtTcMMcur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtTcMMcur).BorderStyle = (BorderStyle)1;
		((Control)txtTcMMcur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtTcMMcur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj25 = txtTcMMcur;
		location = new Point(282, 147);
		((Control)obj25).Location = location;
		TextBox obj26 = txtTcMMcur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj26).Margin = val2;
		((TextBoxBase)txtTcMMcur).MaxLength = 2;
		((Control)txtTcMMcur).Name = "txtTcMMcur";
		TextBox obj27 = txtTcMMcur;
		size = new Size(40, 27);
		((Control)obj27).Size = size;
		((Control)txtTcMMcur).TabIndex = 517;
		txtTcMMcur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtTcHHcur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtTcHHcur).BorderStyle = (BorderStyle)1;
		((Control)txtTcHHcur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtTcHHcur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj28 = txtTcHHcur;
		location = new Point(241, 147);
		((Control)obj28).Location = location;
		TextBox obj29 = txtTcHHcur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj29).Margin = val2;
		((TextBoxBase)txtTcHHcur).MaxLength = 2;
		((Control)txtTcHHcur).Name = "txtTcHHcur";
		TextBox obj30 = txtTcHHcur;
		size = new Size(40, 27);
		((Control)obj30).Size = size;
		((Control)txtTcHHcur).TabIndex = 516;
		txtTcHHcur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtTcPMcur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtTcPMcur).BorderStyle = (BorderStyle)1;
		((Control)txtTcPMcur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtTcPMcur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj31 = txtTcPMcur;
		location = new Point(201, 147);
		((Control)obj31).Location = location;
		TextBox obj32 = txtTcPMcur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj32).Margin = val2;
		((TextBoxBase)txtTcPMcur).MaxLength = 1;
		((Control)txtTcPMcur).Name = "txtTcPMcur";
		TextBox obj33 = txtTcPMcur;
		size = new Size(40, 27);
		((Control)obj33).Size = size;
		((Control)txtTcPMcur).TabIndex = 515;
		txtTcPMcur.Text = "+";
		txtTcPMcur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TextBox3).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)TextBox3).BorderStyle = (BorderStyle)1;
		((Control)TextBox3).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)TextBox3).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox textBox = TextBox3;
		location = new Point(164, 116);
		((Control)textBox).Location = location;
		TextBox textBox2 = TextBox3;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)textBox2).Margin = val2;
		((TextBoxBase)TextBox3).MaxLength = 2;
		((Control)TextBox3).Name = "TextBox3";
		TextBox textBox3 = TextBox3;
		size = new Size(40, 27);
		((Control)textBox3).Size = size;
		((Control)TextBox3).TabIndex = 513;
		TextBox3.Text = "00";
		TextBox3.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtLatNSCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtLatNSCur).BorderStyle = (BorderStyle)1;
		((Control)txtLatNSCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtLatNSCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj34 = txtLatNSCur;
		location = new Point(208, 87);
		((Control)obj34).Location = location;
		TextBox obj35 = txtLatNSCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj35).Margin = val2;
		((TextBoxBase)txtLatNSCur).MaxLength = 1;
		((Control)txtLatNSCur).Name = "txtLatNSCur";
		TextBox obj36 = txtLatNSCur;
		size = new Size(40, 27);
		((Control)obj36).Size = size;
		((Control)txtLatNSCur).TabIndex = 510;
		txtLatNSCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TextBox1).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)TextBox1).BorderStyle = (BorderStyle)1;
		((Control)TextBox1).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)TextBox1).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox textBox4 = TextBox1;
		location = new Point(164, 87);
		((Control)textBox4).Location = location;
		TextBox textBox5 = TextBox1;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)textBox5).Margin = val2;
		((TextBoxBase)TextBox1).MaxLength = 2;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox6 = TextBox1;
		size = new Size(40, 27);
		((Control)textBox6).Size = size;
		((Control)TextBox1).TabIndex = 509;
		TextBox1.Text = "00";
		TextBox1.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtLatMMCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtLatMMCur).BorderStyle = (BorderStyle)1;
		((Control)txtLatMMCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtLatMMCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj37 = txtLatMMCur;
		location = new Point(118, 87);
		((Control)obj37).Location = location;
		TextBox obj38 = txtLatMMCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj38).Margin = val2;
		((TextBoxBase)txtLatMMCur).MaxLength = 2;
		((Control)txtLatMMCur).Name = "txtLatMMCur";
		TextBox obj39 = txtLatMMCur;
		size = new Size(44, 27);
		((Control)obj39).Size = size;
		((Control)txtLatMMCur).TabIndex = 508;
		txtLatMMCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtLatDDCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtLatDDCur).BorderStyle = (BorderStyle)1;
		((Control)txtLatDDCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtLatDDCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj40 = txtLatDDCur;
		location = new Point(57, 87);
		((Control)obj40).Location = location;
		TextBox obj41 = txtLatDDCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj41).Margin = val2;
		((TextBoxBase)txtLatDDCur).MaxLength = 2;
		((Control)txtLatDDCur).Name = "txtLatDDCur";
		TextBox obj42 = txtLatDDCur;
		size = new Size(58, 27);
		((Control)obj42).Size = size;
		((Control)txtLatDDCur).TabIndex = 507;
		txtLatDDCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtSSCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtSSCur).BorderStyle = (BorderStyle)1;
		((Control)txtSSCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtSSCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj43 = txtSSCur;
		location = new Point(143, 58);
		((Control)obj43).Location = location;
		TextBox obj44 = txtSSCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj44).Margin = val2;
		((TextBoxBase)txtSSCur).MaxLength = 2;
		((Control)txtSSCur).Name = "txtSSCur";
		TextBox obj45 = txtSSCur;
		size = new Size(40, 27);
		((Control)obj45).Size = size;
		((Control)txtSSCur).TabIndex = 506;
		txtSSCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtMMCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtMMCur).BorderStyle = (BorderStyle)1;
		((Control)txtMMCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtMMCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj46 = txtMMCur;
		location = new Point(100, 58);
		((Control)obj46).Location = location;
		TextBox obj47 = txtMMCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj47).Margin = val2;
		((TextBoxBase)txtMMCur).MaxLength = 2;
		((Control)txtMMCur).Name = "txtMMCur";
		TextBox obj48 = txtMMCur;
		size = new Size(40, 27);
		((Control)obj48).Size = size;
		((Control)txtMMCur).TabIndex = 505;
		txtMMCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtHHCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtHHCur).BorderStyle = (BorderStyle)1;
		((Control)txtHHCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtHHCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj49 = txtHHCur;
		location = new Point(57, 58);
		((Control)obj49).Location = location;
		TextBox obj50 = txtHHCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj50).Margin = val2;
		((TextBoxBase)txtHHCur).MaxLength = 2;
		((Control)txtHHCur).Name = "txtHHCur";
		TextBox obj51 = txtHHCur;
		size = new Size(40, 27);
		((Control)obj51).Size = size;
		((Control)txtHHCur).TabIndex = 504;
		txtHHCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)TxtRPWeekday).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)TxtRPWeekday).BorderStyle = (BorderStyle)1;
		((Control)TxtRPWeekday).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)TxtRPWeekday).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox txtRPWeekday = TxtRPWeekday;
		location = new Point(242, 29);
		((Control)txtRPWeekday).Location = location;
		TextBox txtRPWeekday2 = TxtRPWeekday;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)txtRPWeekday2).Margin = val2;
		((Control)TxtRPWeekday).Name = "TxtRPWeekday";
		TextBox txtRPWeekday3 = TxtRPWeekday;
		size = new Size(81, 27);
		((Control)txtRPWeekday3).Size = size;
		((Control)TxtRPWeekday).TabIndex = 521;
		TxtRPWeekday.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtYearCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtYearCur).BorderStyle = (BorderStyle)1;
		((Control)txtYearCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtYearCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj52 = txtYearCur;
		location = new Point(158, 29);
		((Control)obj52).Location = location;
		TextBox obj53 = txtYearCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj53).Margin = val2;
		((TextBoxBase)txtYearCur).MaxLength = 4;
		((Control)txtYearCur).Name = "txtYearCur";
		TextBox obj54 = txtYearCur;
		size = new Size(82, 27);
		((Control)obj54).Size = size;
		((Control)txtYearCur).TabIndex = 503;
		txtYearCur.Text = "1964";
		txtYearCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtMonthCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtMonthCur).BorderStyle = (BorderStyle)1;
		((Control)txtMonthCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtMonthCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj55 = txtMonthCur;
		location = new Point(117, 29);
		((Control)obj55).Location = location;
		TextBox obj56 = txtMonthCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj56).Margin = val2;
		((TextBoxBase)txtMonthCur).MaxLength = 2;
		((Control)txtMonthCur).Name = "txtMonthCur";
		TextBox obj57 = txtMonthCur;
		size = new Size(40, 27);
		((Control)obj57).Size = size;
		((Control)txtMonthCur).TabIndex = 502;
		txtMonthCur.Text = "01";
		txtMonthCur.TextAlign = (HorizontalAlignment)2;
		((TextBoxBase)txtDayCur).BackColor = Color.FromArgb(192, 255, 255);
		((TextBoxBase)txtDayCur).BorderStyle = (BorderStyle)1;
		((Control)txtDayCur).Font = new Font("Tahoma", 12f, (FontStyle)1);
		((TextBoxBase)txtDayCur).ForeColor = Color.FromArgb(0, 0, 192);
		TextBox obj58 = txtDayCur;
		location = new Point(57, 29);
		((Control)obj58).Location = location;
		TextBox obj59 = txtDayCur;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj59).Margin = val2;
		((TextBoxBase)txtDayCur).MaxLength = 2;
		((Control)txtDayCur).Name = "txtDayCur";
		TextBox obj60 = txtDayCur;
		size = new Size(59, 27);
		((Control)obj60).Size = size;
		((Control)txtDayCur).TabIndex = 501;
		txtDayCur.Text = "05";
		txtDayCur.TextAlign = (HorizontalAlignment)2;
		Label25.AutoSize = true;
		((Control)Label25).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label30 = Label25;
		location = new Point(6, 120);
		((Control)label30).Location = location;
		((Control)Label25).Name = "Label25";
		Label label31 = Label25;
		size = new Size(65, 26);
		((Control)label31).Size = size;
		((Control)Label25).TabIndex = 525;
		Label25.Text = "Lon :";
		Label27.AutoSize = true;
		((Control)Label27).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label32 = Label27;
		location = new Point(166, 151);
		((Control)label32).Location = location;
		((Control)Label27).Name = "Label27";
		Label label33 = Label27;
		size = new Size(51, 26);
		((Control)label33).Size = size;
		((Control)Label27).TabIndex = 527;
		Label27.Text = "Tc :";
		((Control)BtnGhati).Font = new Font("Tahoma", 9f);
		((ButtonBase)BtnGhati).ImeMode = (ImeMode)0;
		Button btnGhati = BtnGhati;
		location = new Point(765, 10);
		((Control)btnGhati).Location = location;
		Button btnGhati2 = BtnGhati;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)btnGhati2).Margin = val2;
		((Control)BtnGhati).Name = "BtnGhati";
		Button btnGhati3 = BtnGhati;
		size = new Size(86, 29);
		((Control)btnGhati3).Size = size;
		((Control)BtnGhati).TabIndex = 236;
		((ButtonBase)BtnGhati).Text = "Ghati's";
		((ButtonBase)BtnGhati).UseVisualStyleBackColor = true;
		((Control)txtVighatis).Font = new Font("Tahoma", 12f);
		TextBox obj61 = txtVighatis;
		location = new Point(702, 12);
		((Control)obj61).Location = location;
		TextBox obj62 = txtVighatis;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj62).Margin = val2;
		((TextBoxBase)txtVighatis).MaxLength = 2;
		((Control)txtVighatis).Name = "txtVighatis";
		TextBox obj63 = txtVighatis;
		size = new Size(55, 27);
		((Control)obj63).Size = size;
		((Control)txtVighatis).TabIndex = 235;
		txtVighatis.Text = "00";
		txtVighatis.TextAlign = (HorizontalAlignment)2;
		((Control)txtGhatis).Font = new Font("Tahoma", 12f);
		TextBox obj64 = txtGhatis;
		location = new Point(639, 12);
		((Control)obj64).Location = location;
		TextBox obj65 = txtGhatis;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)obj65).Margin = val2;
		((TextBoxBase)txtGhatis).MaxLength = 2;
		((Control)txtGhatis).Name = "txtGhatis";
		TextBox obj66 = txtGhatis;
		size = new Size(55, 27);
		((Control)obj66).Size = size;
		((Control)txtGhatis).TabIndex = 234;
		txtGhatis.Text = "00";
		txtGhatis.TextAlign = (HorizontalAlignment)2;
		((ButtonBase)Button2).AutoSize = true;
		((ButtonBase)Button2).BackColor = Color.FromArgb(255, 192, 128);
		Button button4 = Button2;
		location = new Point(81, 193);
		((Control)button4).Location = location;
		((Control)Button2).Name = "Button2";
		Button button5 = Button2;
		size = new Size(184, 39);
		((Control)button5).Size = size;
		((Control)Button2).TabIndex = 0;
		((ButtonBase)Button2).Text = "Run Chart";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		((ButtonBase)Button3).AutoSize = true;
		((ButtonBase)Button3).BackColor = Color.FromArgb(255, 128, 128);
		Button button6 = Button3;
		location = new Point(273, 193);
		((Control)button6).Location = location;
		((Control)Button3).Name = "Button3";
		Button button7 = Button3;
		size = new Size(184, 39);
		((Control)button7).Size = size;
		((Control)Button3).TabIndex = 1;
		((ButtonBase)Button3).Text = "Save Chart";
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		Label8.AutoSize = true;
		((Control)Label8).ForeColor = Color.Green;
		Label label34 = Label8;
		location = new Point(12, 19);
		((Control)label34).Location = location;
		((Control)Label8).Name = "Label8";
		Label label35 = Label8;
		size = new Size(205, 29);
		((Control)label35).Size = size;
		((Control)Label8).TabIndex = 187;
		Label8.Text = "Input Client Data";
		((Control)Panel1).BackColor = Color.FromArgb(192, 255, 192);
		((Control)Panel1).Controls.Add((Control)(object)BtnGhati);
		((Control)Panel1).Controls.Add((Control)(object)txtVighatis);
		((Control)Panel1).Controls.Add((Control)(object)Label17);
		((Control)Panel1).Controls.Add((Control)(object)Label8);
		((Control)Panel1).Controls.Add((Control)(object)ComboBox1);
		((Control)Panel1).Controls.Add((Control)(object)Label9);
		((Control)Panel1).Controls.Add((Control)(object)CmbLang);
		((Control)Panel1).Controls.Add((Control)(object)txtGhatis);
		((Control)Panel1).Dock = (DockStyle)1;
		Panel panel = Panel1;
		location = new Point(0, 0);
		((Control)panel).Location = location;
		((Control)Panel1).Name = "Panel1";
		Panel panel2 = Panel1;
		size = new Size(1056, 49);
		((Control)panel2).Size = size;
		((Control)Panel1).TabIndex = 192;
		Label17.AutoSize = true;
		Label label36 = Label17;
		location = new Point(403, 19);
		((Control)label36).Location = location;
		((Control)Label17).Name = "Label17";
		Label label37 = Label17;
		size = new Size(145, 29);
		((Control)label37).Size = size;
		((Control)Label17).TabIndex = 510;
		Label17.Text = "Chart type :";
		ComboBox1.BackColor = Color.White;
		ComboBox1.FlatStyle = (FlatStyle)3;
		((Control)ComboBox1).Font = new Font("Tahoma", 9f, (FontStyle)1);
		ComboBox1.ForeColor = Color.Red;
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox1.Items.AddRange(new object[2] { "Birth", "249 Horary" });
		ComboBox comboBox = ComboBox1;
		location = new Point(512, 17);
		((Control)comboBox).Location = location;
		ComboBox comboBox2 = ComboBox1;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)comboBox2).Margin = val2;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox3 = ComboBox1;
		size = new Size(66, 22);
		((Control)comboBox3).Size = size;
		((Control)ComboBox1).TabIndex = 503;
		ComboBox1.Text = "Birth";
		Label9.AutoSize = true;
		Label label38 = Label9;
		location = new Point(212, 19);
		((Control)label38).Location = location;
		((Control)Label9).Name = "Label9";
		Label label39 = Label9;
		size = new Size(142, 29);
		((Control)label39).Size = size;
		((Control)Label9).TabIndex = 509;
		Label9.Text = "Language :";
		CmbLang.BackColor = Color.White;
		CmbLang.FlatStyle = (FlatStyle)3;
		((Control)CmbLang).Font = new Font("Tahoma", 9f, (FontStyle)1);
		CmbLang.ForeColor = Color.Red;
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "Tamil", "English" });
		ComboBox cmbLang = CmbLang;
		location = new Point(318, 17);
		((Control)cmbLang).Location = location;
		ComboBox cmbLang2 = CmbLang;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)cmbLang2).Margin = val2;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang3 = CmbLang;
		size = new Size(66, 22);
		((Control)cmbLang3).Size = size;
		((Control)CmbLang).TabIndex = 502;
		CmbLang.Text = "Tamil";
		Button btnRandom = BtnRandom;
		location = new Point(585, 229);
		((Control)btnRandom).Location = location;
		((Control)BtnRandom).Name = "BtnRandom";
		Button btnRandom2 = BtnRandom;
		size = new Size(75, 28);
		((Control)btnRandom2).Size = size;
		((Control)BtnRandom).TabIndex = 505;
		((ButtonBase)BtnRandom).Text = "Rand No";
		((ButtonBase)BtnRandom).UseVisualStyleBackColor = true;
		CmbHorNo.BackColor = Color.White;
		CmbHorNo.FlatStyle = (FlatStyle)3;
		((Control)CmbHorNo).Font = new Font("Tahoma", 12f, (FontStyle)1);
		CmbHorNo.ForeColor = Color.Red;
		((ListControl)CmbHorNo).FormattingEnabled = true;
		CmbHorNo.Items.AddRange(new object[2] { "Birth", "249 Horary" });
		ComboBox cmbHorNo = CmbHorNo;
		location = new Point(513, 229);
		((Control)cmbHorNo).Location = location;
		ComboBox cmbHorNo2 = CmbHorNo;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)cmbHorNo2).Margin = val2;
		((Control)CmbHorNo).Name = "CmbHorNo";
		ComboBox cmbHorNo3 = CmbHorNo;
		size = new Size(66, 27);
		((Control)cmbHorNo3).Size = size;
		((Control)CmbHorNo).TabIndex = 504;
		CmbHorNo.Text = "1";
		((Control)Panel2).BackColor = Color.FromArgb(255, 255, 192);
		Panel2.BorderStyle = (BorderStyle)1;
		((Control)Panel2).Controls.Add((Control)(object)Label18);
		((Control)Panel2).Controls.Add((Control)(object)Label19);
		((Control)Panel2).Controls.Add((Control)(object)BtnRandom);
		((Control)Panel2).Controls.Add((Control)(object)CmbHorNo);
		((Control)Panel2).Controls.Add((Control)(object)Button4);
		((Control)Panel2).Controls.Add((Control)(object)Label16);
		((Control)Panel2).Controls.Add((Control)(object)Label15);
		((Control)Panel2).Controls.Add((Control)(object)Label14);
		((Control)Panel2).Controls.Add((Control)(object)Label13);
		((Control)Panel2).Controls.Add((Control)(object)Label10);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthPlace);
		((Control)Panel2).Controls.Add((Control)(object)TxtTcMM);
		((Control)Panel2).Controls.Add((Control)(object)Button3);
		((Control)Panel2).Controls.Add((Control)(object)txtName);
		((Control)Panel2).Controls.Add((Control)(object)Button2);
		((Control)Panel2).Controls.Add((Control)(object)TxtTcHH);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthDay);
		((Control)Panel2).Controls.Add((Control)(object)TxtTcPM);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthMonth);
		((Control)Panel2).Controls.Add((Control)(object)cmbMF);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthYear);
		((Control)Panel2).Controls.Add((Control)(object)TxtTzMM);
		((Control)Panel2).Controls.Add((Control)(object)TxtWeekDay);
		((Control)Panel2).Controls.Add((Control)(object)TxtTzHH);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthHour);
		((Control)Panel2).Controls.Add((Control)(object)TxtTzPM);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthMinute);
		((Control)Panel2).Controls.Add((Control)(object)TxtLonEW);
		((Control)Panel2).Controls.Add((Control)(object)TxtBirthSecond);
		((Control)Panel2).Controls.Add((Control)(object)TxtLonSec);
		((Control)Panel2).Controls.Add((Control)(object)CmbRot);
		((Control)Panel2).Controls.Add((Control)(object)TxtLonMin);
		((Control)Panel2).Controls.Add((Control)(object)Button1);
		((Control)Panel2).Controls.Add((Control)(object)TxtLonDeg);
		((Control)Panel2).Controls.Add((Control)(object)TxtLatMin);
		((Control)Panel2).Controls.Add((Control)(object)TxtLatNS);
		((Control)Panel2).Controls.Add((Control)(object)TxtLatDeg);
		((Control)Panel2).Controls.Add((Control)(object)TxtLatSec);
		((Control)Panel2).Controls.Add((Control)(object)Label11);
		((Control)Panel2).Controls.Add((Control)(object)Label21);
		Panel panel3 = Panel2;
		location = new Point(12, 55);
		((Control)panel3).Location = location;
		((Control)Panel2).Name = "Panel2";
		Panel panel4 = Panel2;
		size = new Size(674, 267);
		((Control)panel4).Size = size;
		((Control)Panel2).TabIndex = 502;
		Label18.AutoSize = true;
		Label label40 = Label18;
		location = new Point(417, 232);
		((Control)label40).Location = location;
		((Control)Label18).Name = "Label18";
		Label label41 = Label18;
		size = new Size(129, 29);
		((Control)label41).Size = size;
		((Control)Label18).TabIndex = 511;
		Label18.Text = "Rand No :";
		Label19.AutoSize = true;
		Label label42 = Label19;
		location = new Point(10, 233);
		((Control)label42).Location = location;
		((Control)Label19).Name = "Label19";
		Label label43 = Label19;
		size = new Size(110, 29);
		((Control)label43).Size = size;
		((Control)Label19).TabIndex = 511;
		Label19.Text = "Rotation";
		((ButtonBase)Button4).BackColor = SystemColors.ButtonFace;
		((Control)Button4).Font = new Font("Tahoma", 9f);
		((Control)Button4).ForeColor = SystemColors.ActiveCaptionText;
		((ButtonBase)Button4).ImeMode = (ImeMode)0;
		Button button8 = Button4;
		location = new Point(554, 31);
		((Control)button8).Location = location;
		Button button9 = Button4;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Control)button9).Margin = val2;
		((Control)Button4).Name = "Button4";
		Button button10 = Button4;
		size = new Size(38, 25);
		((Control)button10).Size = size;
		((Control)Button4).TabIndex = 509;
		((ButtonBase)Button4).Text = "Find";
		((ButtonBase)Button4).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button4).UseVisualStyleBackColor = false;
		Label16.AutoSize = true;
		Label label44 = Label16;
		location = new Point(3, 162);
		((Control)label44).Location = location;
		((Control)Label16).Name = "Label16";
		Label label45 = Label16;
		size = new Size(108, 29);
		((Control)label45).Size = size;
		((Control)Label16).TabIndex = 508;
		Label16.Text = "Tz / Tc :";
		Label15.AutoSize = true;
		Label label46 = Label15;
		location = new Point(355, 131);
		((Control)label46).Location = location;
		((Control)Label15).Name = "Label15";
		Label label47 = Label15;
		size = new Size(70, 29);
		((Control)label47).Size = size;
		((Control)Label15).TabIndex = 507;
		Label15.Text = "Lon :";
		Label14.AutoSize = true;
		Label label48 = Label14;
		location = new Point(28, 130);
		((Control)label48).Location = location;
		((Control)Label14).Name = "Label14";
		Label label49 = Label14;
		size = new Size(62, 29);
		((Control)label49).Size = size;
		((Control)Label14).TabIndex = 506;
		Label14.Text = "Lat :";
		Label13.AutoSize = true;
		Label label50 = Label13;
		location = new Point(10, 98);
		((Control)label50).Location = location;
		((Control)Label13).Name = "Label13";
		Label label51 = Label13;
		size = new Size(93, 29);
		((Control)label51).Size = size;
		((Control)Label13).TabIndex = 505;
		Label13.Text = "Place :";
		Label10.AutoSize = true;
		Label label52 = Label10;
		location = new Point(5, 9);
		((Control)label52).Location = location;
		((Control)Label10).Name = "Label10";
		Label label53 = Label10;
		size = new Size(96, 29);
		((Control)label53).Size = size;
		((Control)Label10).TabIndex = 502;
		Label10.Text = "Name :";
		Label label54 = Label11;
		location = new Point(5, 56);
		((Control)label54).Location = location;
		((Control)Label11).Name = "Label11";
		Label label55 = Label11;
		size = new Size(56, 49);
		((Control)label55).Size = size;
		((Control)Label11).TabIndex = 503;
		Label11.Text = "Date/Time :";
		Label21.AutoSize = true;
		((Control)Label21).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label56 = Label21;
		location = new Point(347, 70);
		((Control)label56).Location = location;
		((Control)Label21).Name = "Label21";
		Label label57 = Label21;
		size = new Size(26, 25);
		((Control)label57).Size = size;
		((Control)Label21).TabIndex = 512;
		Label21.Text = "Y";
		((Control)Panel3).BackColor = Color.FromArgb(192, 192, 255);
		((Control)Panel3).Controls.Add((Control)(object)GroupBox2);
		((Control)Panel3).Controls.Add((Control)(object)TextBox2);
		((Control)Panel3).Controls.Add((Control)(object)Label12);
		Panel panel5 = Panel3;
		location = new Point(6, 3);
		((Control)panel5).Location = location;
		((Control)Panel3).Name = "Panel3";
		Panel panel6 = Panel3;
		size = new Size(342, 261);
		((Control)panel6).Size = size;
		((Control)Panel3).TabIndex = 503;
		TextBox textBox7 = TextBox2;
		location = new Point(6, 200);
		((Control)textBox7).Location = location;
		TextBox2.Multiline = true;
		((Control)TextBox2).Name = "TextBox2";
		TextBox textBox8 = TextBox2;
		size = new Size(333, 55);
		((Control)textBox8).Size = size;
		((Control)TextBox2).TabIndex = 522;
		Label label58 = Label12;
		location = new Point(7, 180);
		((Control)label58).Location = location;
		((Control)Label12).Name = "Label12";
		Label label59 = Label12;
		size = new Size(158, 27);
		((Control)label59).Size = size;
		((Control)Label12).TabIndex = 513;
		Label12.Text = "Save your Notes:";
		((Control)Panel4).Controls.Add((Control)(object)Panel3);
		Panel panel7 = Panel4;
		location = new Point(692, 55);
		((Control)panel7).Location = location;
		((Control)Panel4).Name = "Panel4";
		Panel panel8 = Panel4;
		size = new Size(357, 267);
		((Control)panel8).Size = size;
		((Control)Panel4).TabIndex = 504;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[44]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)Column21,
			(DataGridViewColumn)DataGridViewTextBoxColumn14,
			(DataGridViewColumn)DataGridViewTextBoxColumn15,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)DataGridViewTextBoxColumn16,
			(DataGridViewColumn)DataGridViewTextBoxColumn17,
			(DataGridViewColumn)DataGridViewTextBoxColumn18,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)DataGridViewTextBoxColumn19,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)DataGridViewTextBoxColumn10,
			(DataGridViewColumn)DataGridViewTextBoxColumn11,
			(DataGridViewColumn)DataGridViewTextBoxColumn12,
			(DataGridViewColumn)DataGridViewTextBoxColumn13,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)Column13,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)Column15,
			(DataGridViewColumn)Column16,
			(DataGridViewColumn)Column18,
			(DataGridViewColumn)Column19,
			(DataGridViewColumn)Column20,
			(DataGridViewColumn)DataGridViewTextBoxColumn20,
			(DataGridViewColumn)Column22,
			(DataGridViewColumn)Column23,
			(DataGridViewColumn)Column24
		});
		DataGridView dataGridView = DataGridView1;
		location = new Point(12, 346);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val.Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		DataGridView1.RowsDefaultCellStyle = val;
		DataGridView dataGridView2 = DataGridView1;
		size = new Size(1036, 293);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 505;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Name";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 88;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column1).HeaderText = "Sex";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 82;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "D";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 56;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "M";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 59;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "Y";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 55;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "HH";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 74;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "MM";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 80;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "SS";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 72;
		((DataGridViewColumn)Column21).HeaderText = "Location";
		((DataGridViewColumn)Column21).Name = "Column21";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "LATDD";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Width = 121;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "LATMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Width = 127;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column2).HeaderText = "LATSS";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 119;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "LATNS";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Width = 121;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "LONDD";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Width = 127;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "LONMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Width = 133;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column3).HeaderText = "LONSS";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).Width = 125;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "LONEW";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Width = 131;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "TZPM";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 108;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "TZHH";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Width = 106;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "TZMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Width = 112;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "TCPM";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Width = 111;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "TCHH";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Width = 109;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "TCMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Width = 115;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column4).HeaderText = "RPDay";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 117;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column5).HeaderText = "RPMon";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).Width = 123;
		((DataGridViewColumn)Column6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column6).HeaderText = "RPYear";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).Width = 128;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column7).HeaderText = "RPHH";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column7).Width = 109;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column8).HeaderText = "RPMM";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).Width = 115;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column9).HeaderText = "RPSS";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column9).Width = 107;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column10).HeaderText = "RPLatDD";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).Width = 144;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column11).HeaderText = "RPLatMM";
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column11).Width = 150;
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column12).HeaderText = "RPLatSS";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).Width = 142;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column17).HeaderText = "RPLatNS";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 144;
		((DataGridViewColumn)Column13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column13).HeaderText = "RPLonDD";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column13).Width = 152;
		((DataGridViewColumn)Column14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column14).HeaderText = "RPLonMM";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column14).Width = 158;
		((DataGridViewColumn)Column15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column15).HeaderText = "RPLonSS";
		((DataGridViewColumn)Column15).Name = "Column15";
		((DataGridViewColumn)Column15).Width = 150;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column16).HeaderText = "RPLonEW";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)Column16).Width = 156;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column18).HeaderText = "RPTzPM";
		((DataGridViewColumn)Column18).Name = "Column18";
		((DataGridViewColumn)Column18).Width = 140;
		((DataGridViewColumn)Column19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column19).HeaderText = "RPTzHH";
		((DataGridViewColumn)Column19).Name = "Column19";
		((DataGridViewColumn)Column19).Width = 138;
		((DataGridViewColumn)Column20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column20).HeaderText = "RPTzMM";
		((DataGridViewColumn)Column20).Name = "Column20";
		((DataGridViewColumn)Column20).Width = 144;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "Remarks";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Width = 141;
		((DataGridViewColumn)Column22).HeaderText = "HorNo";
		((DataGridViewColumn)Column22).Name = "Column22";
		((DataGridViewColumn)Column23).HeaderText = "ID";
		((DataGridViewColumn)Column23).Name = "Column23";
		((DataGridViewColumn)Column24).HeaderText = "Chart";
		((DataGridViewColumn)Column24).Name = "Column24";
		Label20.AutoSize = true;
		Label label60 = Label20;
		location = new Point(9, 323);
		((Control)label60).Location = location;
		((Control)Label20).Name = "Label20";
		Label label61 = Label20;
		size = new Size(176, 29);
		((Control)label61).Size = size;
		((Control)Label20).TabIndex = 506;
		Label20.Text = "Search Result";
		((ButtonBase)Button5).BackColor = SystemColors.Info;
		((ButtonBase)Button5).FlatStyle = (FlatStyle)0;
		((Control)Button5).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button5).ForeColor = Color.Red;
		Button button11 = Button5;
		location = new Point(832, 655);
		((Control)button11).Location = location;
		((Control)Button5).Name = "Button5";
		Button button12 = Button5;
		size = new Size(98, 26);
		((Control)button12).Size = size;
		((Control)Button5).TabIndex = 508;
		((ButtonBase)Button5).Text = "&Delete";
		((ButtonBase)Button5).UseVisualStyleBackColor = false;
		((ButtonBase)Button6).BackColor = SystemColors.Info;
		((ButtonBase)Button6).FlatStyle = (FlatStyle)0;
		((Control)Button6).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button6).ForeColor = Color.FromArgb(0, 0, 192);
		Button button13 = Button6;
		location = new Point(709, 654);
		((Control)button13).Location = location;
		((Control)Button6).Name = "Button6";
		Button button14 = Button6;
		size = new Size(98, 26);
		((Control)button14).Size = size;
		((Control)Button6).TabIndex = 507;
		((ButtonBase)Button6).Text = "&Update";
		((ButtonBase)Button6).UseVisualStyleBackColor = false;
		SizeF autoScaleDimensions = new SizeF(10f, 20f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1056, 686);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Button5);
		((Control)this).Controls.Add((Control)(object)Button6);
		((Control)this).Controls.Add((Control)(object)Label20);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)Panel2);
		((Control)this).Controls.Add((Control)(object)Label6);
		((Control)this).Controls.Add((Control)(object)Label7);
		((Control)this).Controls.Add((Control)(object)Label5);
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Control)this).Controls.Add((Control)(object)Panel4);
		((Control)this).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Padding)(ref val2))._002Ector(4, 5, 4, 5);
		((Form)this).Margin = val2;
		((Control)this).Name = "frmClientInput";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Client Data Input";
		((Form)this).TopMost = true;
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox2).PerformLayout();
		((Control)Panel1).ResumeLayout(false);
		((Control)Panel1).PerformLayout();
		((Control)Panel2).ResumeLayout(false);
		((Control)Panel2).PerformLayout();
		((Control)Panel3).ResumeLayout(false);
		((Control)Panel3).PerformLayout();
		((Control)Panel4).ResumeLayout(false);
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.RunChart();
	}

	private void BtnCopyDate_Click(object sender, EventArgs e)
	{
		txtDayCur.Text = Conversions.ToString(DateAndTime.Now.Day);
		txtMonthCur.Text = Conversions.ToString(DateAndTime.Now.Month);
		txtYearCur.Text = Conversions.ToString(DateAndTime.Now.Year);
		txtHHCur.Text = Conversions.ToString(DateAndTime.Now.Hour);
		txtMMCur.Text = Conversions.ToString(DateAndTime.Now.Minute);
		txtSSCur.Text = Conversions.ToString(DateAndTime.Now.Second);
	}

	private void TxtBirthDay_Enter(object sender, EventArgs e)
	{
		((TextBoxBase)TxtBirthDay).SelectAll();
	}

	private void TxtBirthMonth_Enter(object sender, EventArgs e)
	{
		((TextBoxBase)TxtBirthMonth).SelectAll();
	}

	private void TxtBirthYear_Enter(object sender, EventArgs e)
	{
		((TextBoxBase)TxtBirthYear).SelectAll();
	}

	private void TxtBirthHour_Enter(object sender, EventArgs e)
	{
		((TextBoxBase)TxtBirthHour).SelectAll();
	}

	private void TxtBirthMinute_Enter(object sender, EventArgs e)
	{
		((TextBoxBase)TxtBirthMinute).SelectAll();
	}

	private void TxtBirthSecond_Enter(object sender, EventArgs e)
	{
		((TextBoxBase)TxtBirthSecond).SelectAll();
	}

	private void TxtBirthYear_KeyDown(object sender, KeyEventArgs e)
	{
		calculate_Age();
	}

	public void gathi()
	{
		int num = 6;
		object objectValue = RuntimeHelpers.GetObjectValue(Conversion.Int((object)txtGhatis.Text));
		object objectValue2 = RuntimeHelpers.GetObjectValue(Conversion.Int((object)txtVighatis.Text));
		object obj = Operators.AddObject(Conversion.Int(Operators.MultiplyObject(objectValue, (object)0.4)), (object)6);
		object obj2 = Operators.ModObject(Operators.MultiplyObject(objectValue, (object)0.4), (object)1);
		object obj3 = RuntimeHelpers.GetObjectValue(Conversion.Int(Operators.AddObject(Operators.MultiplyObject((object)60, obj2), Operators.MultiplyObject(Operators.DivideObject(objectValue2, (object)60), (object)24))));
		if (Operators.ConditionalCompareObjectGreater(obj3, (object)60, false))
		{
			obj3 = Operators.SubtractObject(obj3, (object)60);
			obj = Operators.AddObject(obj, (object)1);
		}
		if (Operators.ConditionalCompareObjectGreater(obj, (object)24, false))
		{
			int day = Conversions.ToInteger(TxtBirthDay.Text);
			int month = Conversions.ToInteger(TxtBirthMonth.Text);
			int year = Conversions.ToInteger(TxtBirthYear.Text);
			DateTime dateTime = new DateTime(year, month, day, 0, 0, 0).AddDays(1.0);
			TxtBirthDay.Text = Strings.Format((object)"00", dateTime.Day.ToString());
			TxtBirthMonth.Text = Strings.Format((object)"00", dateTime.Month.ToString());
			TxtBirthYear.Text = Strings.Format((object)"0000", dateTime.Year.ToString());
			int num2 = Conversions.ToInteger(Operators.SubtractObject(obj, (object)24));
			TxtBirthHour.Text = Strings.Format((object)"00", num2.ToString());
			TxtBirthMinute.Text = Strings.Format((object)"00", obj3.ToString());
			TxtBirthSecond.Text = Strings.Format((object)"00", Conversions.ToString(0));
		}
		else
		{
			TxtBirthHour.Text = Strings.Format((object)"00", obj.ToString());
			TxtBirthMinute.Text = Strings.Format((object)"00", obj3.ToString());
			TxtBirthSecond.Text = Strings.Format((object)"00", Conversions.ToString(0));
		}
	}

	public void calculate_Age()
	{
		string text = TxtBirthDay.Text;
		string text2 = TxtBirthMonth.Text;
		string text3 = TxtBirthYear.Text;
		DateTime dateTime = new DateTime(Conversions.ToInteger(text3), Conversions.ToInteger(text2), Conversions.ToInteger(text));
		checked
		{
			int num = (int)DateAndTime.DateDiff((DateInterval)2, dateTime, DateAndTime.Now, (FirstDayOfWeek)1, (FirstWeekOfYear)1);
			double num2 = (double)num / 12.0;
			int num3 = (int)DateAndTime.DateDiff((DateInterval)4, dateTime, DateAndTime.Today, (FirstDayOfWeek)1, (FirstWeekOfYear)1);
			int num4 = (int)Math.Round(Conversion.Int((double)num3 / 365.25));
			int num5 = (int)Math.Round(Conversion.Int(((double)num3 - Conversion.Int((double)num4 * 365.25)) / 30.4));
			int num6 = (int)Math.Round(Conversion.Int((double)num3 - Conversion.Int((double)num4 * 365.25) - Conversion.Int((double)num5 * 30.4)));
			MyProject.Forms.FrmMain.Label17.Text = num4 + " Y " + num5 + " M " + num6 + " D ";
			Label21.Text = num4 + " Y " + num5 + " M " + num6 + " D ";
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		((Control)MyProject.Forms.Citys).Show();
	}

	private void frmClientInput_Load(object sender, EventArgs e)
	{
		((Control)CmbHorNo).Enabled = false;
		((Control)BtnRandom).Enabled = false;
		txtDayCur.Text = Conversions.ToString(DateAndTime.Now.Day);
		txtMonthCur.Text = Conversions.ToString(DateAndTime.Now.Month);
		txtYearCur.Text = Conversions.ToString(DateAndTime.Now.Year);
		txtHHCur.Text = Conversions.ToString(DateAndTime.Now.Hour);
		txtMMCur.Text = Conversions.ToString(DateAndTime.Now.Minute);
		txtSSCur.Text = Conversions.ToString(DateAndTime.Now.Second);
		txtTZPMCur.Text = MyProject.Forms.FrmMain.tzPM_h;
		txtTZHHCur.Text = Strings.Format((object)MyProject.Forms.FrmMain.tzHH_h, "00");
		txtTZMMCur.Text = Strings.Format((object)MyProject.Forms.FrmMain.tzMM_h, "00");
		txtTcPMcur.Text = MyProject.Forms.FrmMain.tcPM_h;
		txtTcHHcur.Text = Strings.Format((object)MyProject.Forms.FrmMain.tcHH_h, "00");
		txtTcMMcur.Text = Strings.Format((object)MyProject.Forms.FrmMain.tcMM_h, "00");
		txtLonDDCur.Text = Strings.Format((object)MyProject.Forms.FrmMain.lonDeg_h, "000");
		txtLonMMCur.Text = Strings.Format((object)MyProject.Forms.FrmMain.lonMin_h, "00");
		txtLonEWCur.Text = MyProject.Forms.FrmMain.lonEW_h;
		txtLatDDCur.Text = Strings.Format((object)MyProject.Forms.FrmMain.latDeg_h, "00");
		txtLatMMCur.Text = Strings.Format((object)MyProject.Forms.FrmMain.latMin_h, "00");
		txtLatNSCur.Text = MyProject.Forms.FrmMain.latNS_h;
		ComboBox1.SelectionLength = 0;
		CmbHorNo.Text = Conversions.ToString(Rand(1, 249));
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(ComboBox1.Text, "Birth", false) == 0)
		{
			((Control)CmbHorNo).Enabled = false;
			((Control)BtnRandom).Enabled = false;
		}
		else
		{
			((Control)CmbHorNo).Enabled = true;
			((Control)BtnRandom).Enabled = true;
		}
	}

	private void BtnRandom_Click(object sender, EventArgs e)
	{
		CmbHorNo.Text = Conversions.ToString(Rand(1, 249));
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

	private void BtnCopyDate_Click_1(object sender, EventArgs e)
	{
		TxtBirthDay.Text = txtDayCur.Text;
		TxtBirthMonth.Text = txtMonthCur.Text;
		TxtBirthYear.Text = txtYearCur.Text;
		TxtBirthHour.Text = txtHHCur.Text;
		TxtBirthMinute.Text = txtMMCur.Text;
		TxtBirthSecond.Text = txtSSCur.Text;
		TxtLonDeg.Text = txtLonDDCur.Text;
		TxtLonMin.Text = txtLonMMCur.Text;
		TxtLonEW.Text = txtLonEWCur.Text;
		TxtLonSec.Text = Conversions.ToString(0.0);
		TxtLatDeg.Text = txtLatDDCur.Text;
		TxtLatMin.Text = txtLatMMCur.Text;
		TxtLatNS.Text = txtLatNSCur.Text;
		TxtLatSec.Text = Conversions.ToString(0.0);
		TxtTzHH.Text = txtTZHHCur.Text;
		TxtTzMM.Text = txtTZMMCur.Text;
		TxtTzPM.Text = txtTZPMCur.Text;
		TxtTcHH.Text = txtTcHHcur.Text;
		TxtTcMM.Text = txtTcMMcur.Text;
		TxtTcPM.Text = txtTcPMcur.Text;
	}

	public int checkallfillings()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(TxtBirthDay.Text, "", false) == 0) | (Operators.CompareString(TxtBirthMonth.Text, "", false) == 0) | (Operators.CompareString(TxtBirthYear.Text, "", false) == 0) | (Operators.CompareString(TxtBirthHour.Text, "", false) == 0) | (Operators.CompareString(TxtBirthMinute.Text, "", false) == 0) | (Operators.CompareString(TxtBirthSecond.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Birthdate Not updated Correctly", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return -1;
		}
		if ((Operators.CompareString(TxtLatDeg.Text, "", false) == 0) | (Operators.CompareString(TxtLatMin.Text, "", false) == 0) | (Operators.CompareString(TxtLatSec.Text, "", false) == 0) | (Operators.CompareString(TxtLatNS.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Latitude Not updated Correctly", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return -1;
		}
		if ((Operators.CompareString(TxtLonDeg.Text, "", false) == 0) | (Operators.CompareString(TxtLonDeg.Text, "", false) == 0) | (Operators.CompareString(TxtLonDeg.Text, "", false) == 0) | (Operators.CompareString(TxtLonEW.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Londitude Not updated Correctly", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return -1;
		}
		if ((Operators.CompareString(TxtTzPM.Text, "", false) == 0) | (Operators.CompareString(TxtTzHH.Text, "", false) == 0) | (Operators.CompareString(TxtTzMM.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Time Zone Not updated Correctly", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return -1;
		}
		if ((Operators.CompareString(TxtTcPM.Text, "", false) == 0) | (Operators.CompareString(TxtTcHH.Text, "", false) == 0) | (Operators.CompareString(TxtTcMM.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Time Correction Not updated Correctly", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return -1;
		}
		int result = default(int);
		return result;
	}

	private void TxtLonEW_TextChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(TxtLonEW.Text, "W", false) == 0)
		{
			((Control)MyProject.Forms.FrmMain.ComboBox6).Enabled = true;
		}
		else
		{
			((Control)MyProject.Forms.FrmMain.ComboBox6).Enabled = false;
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected O, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_0a0c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		string text = txtName.Text;
		string text2 = "SELECT * FROM `BirthChart` WHERE `Name` = '" + text + "'";
		string text3 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text2, text3);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		DataTable dataTable = new DataTable();
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		int count = dataTable.Rows.Count;
		Initilizations.SaveGlobals();
		if (count > 0)
		{
			Interaction.MsgBox((object)"Record Already exist , Cannot Save same name", (MsgBoxStyle)16, (object)"Baskara Astrology");
			return;
		}
		SQLiteConnection val2 = new SQLiteConnection();
		val2.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val2.Open();
		SQLiteCommand val3 = val2.CreateCommand();
		val3.CommandText = "INSERT INTO `BirthChart`(`Name`,`Sex`,`Day`,`Month`,`Year`,`HH`,`MM`,`SS`,`Location`,`LatDD`,`LatMM`,`LatSS`,`LatNS`,`LonDD`,`LonMM`,`LonSS`,`LonEW`,`TZPM`,`TZHH`,`TZMM`,`TCPM`,`TCHH`,`TCMM`,`RPDay`,`RPMonth`,`RPYear`,`RPHH`,`RPMM`,`RPSS`,`RPLatDD`,`RPLatMM`,`RPLatSS`,`RPLatNS`,`RPLonDD`,`RPLonMM`,`RPLonSS`,`RPLonEW`, `RPTzPM`,`RPtzHH`,`RPtzMM`,`Remarks`,`HorNo`,`Chart`) VALUES (@Name,@Sex,@Day,@Month,@Year,@HH,@MM,@SS,@Location,@LatDD,@LatMM,@LatSS,@LatNS,@LonDD,@LonMM,@LonSS,@LonEW,@TZPM,@TZHH,@TZMM,@TCPM,@TCHH,@TCMM,@RPDay,@RPMonth,@RPYear,@RPHH,@RPMM,@RPSS,@RPLatDD,@RPLatMM,@RPLatSS,@RPLatNS,@RPLonDD,@RPLonMM,@RPLonSS,@RPLonEW,@RPTzPM,@RPtzHH,@RPtzMM,@Remarks,@HorNo,@Chart);";
		val3.Parameters.Add("@name", DbType.AnsiStringFixedLength, 30);
		val3.Parameters.Add("@Sex", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@Day", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@Month", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@Year", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@HH", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@MM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@SS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@Location", DbType.AnsiStringFixedLength, 40);
		val3.Parameters.Add("@LatDD", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LatMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LatSS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LatNS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LonDD", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LonMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LonSS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@LonEW", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@TZHH", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@TZMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@TZPM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@TCHH", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@TCMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@TCPM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPDay", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPMonth", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPYear", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPHH", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPSS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLatDD", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLatMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLatSS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLatNS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLonDD", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLonMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLonSS", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPLonEW", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPTZHH", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPTZMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPTZPM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPTCHH", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPTCMM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@RPTCPM", DbType.AnsiStringFixedLength, 5);
		val3.Parameters.Add("@Remarks", DbType.AnsiStringFixedLength, 100);
		val3.Parameters.Add("@HorNo", DbType.AnsiStringFixedLength, 100);
		val3.Parameters.Add("@Chart", DbType.AnsiStringFixedLength, 5);
		val3.Parameters["@Name"].Value = txtName.Text;
		val3.Parameters["@Sex"].Value = cmbMF.Text;
		val3.Parameters["@Day"].Value = Conversions.ToString(GlobalVariables.BirthDay);
		val3.Parameters["@Month"].Value = Conversions.ToString(GlobalVariables.BirthMonth);
		val3.Parameters["@Year"].Value = Conversions.ToString(GlobalVariables.BirthYear);
		val3.Parameters["@HH"].Value = Conversions.ToString(GlobalVariables.BirthHour);
		val3.Parameters["@MM"].Value = Conversions.ToString(GlobalVariables.BirthMinute);
		val3.Parameters["@SS"].Value = Conversions.ToString(GlobalVariables.BirthSecond);
		val3.Parameters["@Location"].Value = GlobalVariables.BirthPlace;
		val3.Parameters["@LatDD"].Value = Conversions.ToString(GlobalVariables.BirthLatitudeDegee);
		val3.Parameters["@LatMM"].Value = Conversions.ToString(GlobalVariables.BirthLatitudeMinute);
		val3.Parameters["@LatSS"].Value = Conversions.ToString(GlobalVariables.BirthLatitudeSecond);
		val3.Parameters["@LatNS"].Value = GlobalVariables.BirthLatitudeNorthSouth;
		val3.Parameters["@LonDD"].Value = Conversions.ToString(GlobalVariables.BirthLongitudeDegee);
		val3.Parameters["@LonMM"].Value = Conversions.ToString(GlobalVariables.BirthLongitudeMinute);
		val3.Parameters["@LonSS"].Value = Conversions.ToString(GlobalVariables.BirthLongitudeSecond);
		val3.Parameters["@LonEW"].Value = GlobalVariables.BirthLongitudeEastWest;
		val3.Parameters["@TZPM"].Value = GlobalVariables.BirthTzPM;
		val3.Parameters["@TZHH"].Value = Conversions.ToString(GlobalVariables.BirthTzHH);
		val3.Parameters["@TZMM"].Value = Conversions.ToString(GlobalVariables.BirthTzMM);
		val3.Parameters["@TCPM"].Value = GlobalVariables.BirthTcPM;
		val3.Parameters["@TCHH"].Value = Conversions.ToString(GlobalVariables.BirthTcHH);
		val3.Parameters["@TCMM"].Value = Conversions.ToString(GlobalVariables.BirthTcMM);
		val3.Parameters["@RPDay"].Value = GlobalVariables.RPDay.ToString();
		val3.Parameters["@RPMonth"].Value = GlobalVariables.RPMonth.ToString();
		val3.Parameters["@RPYear"].Value = GlobalVariables.RPYear.ToString();
		val3.Parameters["@RPHH"].Value = txtHHCur.Text;
		val3.Parameters["@RPMM"].Value = txtMMCur.Text;
		val3.Parameters["@RPSS"].Value = txtSSCur.Text;
		val3.Parameters["@RPLatDD"].Value = txtLatDDCur.Text;
		val3.Parameters["@RPLatMM"].Value = txtLatMMCur.Text;
		val3.Parameters["@RPLatSS"].Value = "0";
		val3.Parameters["@RPLatNS"].Value = txtLatNSCur.Text;
		val3.Parameters["@RPLonDD"].Value = txtLonDDCur.Text;
		val3.Parameters["@RPLonMM"].Value = txtLonMMCur.Text;
		val3.Parameters["@RPLonSS"].Value = "0";
		val3.Parameters["@RPLonEW"].Value = txtLonEWCur.Text;
		val3.Parameters["@RPTZPM"].Value = txtTZPMCur.Text;
		val3.Parameters["@RPTZHH"].Value = txtTZHHCur.Text;
		val3.Parameters["@RPTZMM"].Value = txtTZMMCur.Text;
		val3.Parameters["@HorNo"].Value = CmbHorNo.Text;
		val3.Parameters["@Remarks"].Value = GlobalVariables.Comments_Store;
		val3.Parameters["@Chart"].Value = ComboBox1.Text;
		val3.ExecuteNonQuery();
		Interaction.MsgBox((object)"Data Saved", (MsgBoxStyle)64, (object)"Baskara Astrology");
	}

	private void frmClientInput_Shown(object sender, EventArgs e)
	{
		ComboBox1.SelectionLength = 0;
		CmbRot.SelectionLength = 0;
		cmbMF.SelectionLength = 0;
	}

	private void BtnNow_Click_1(object sender, EventArgs e)
	{
		txtDayCur.Text = Conversions.ToString(DateAndTime.Now.Day);
		txtMonthCur.Text = Conversions.ToString(DateAndTime.Now.Month);
		txtYearCur.Text = Conversions.ToString(DateAndTime.Now.Year);
		txtHHCur.Text = Conversions.ToString(DateAndTime.Now.Hour);
		txtMMCur.Text = Conversions.ToString(DateAndTime.Now.Minute);
		txtSSCur.Text = Conversions.ToString(DateAndTime.Now.Second);
	}

	private void BtnGhati_Click(object sender, EventArgs e)
	{
		gathi();
	}

	private void Button2_Click_2(object sender, EventArgs e)
	{
		MyProject.Forms.FrmMain.RunChart();
		((Control)this).Hide();
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		load1();
	}

	private void load1()
	{
		//IL_0664: Unknown result type (might be due to invalid IL or missing references)
		//IL_066a: Expected O, but got Unknown
		//IL_066c: Expected O, but got Unknown
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		string text = txtName.Text;
		string text2 = "SELECT * FROM `BirthChart` WHERE `Name` LIKE '%" + text + "%' AND `Chart` LIKE '%" + ComboBox1.Text + "%';";
		DataGridView1.Rows.Clear();
		checked
		{
			try
			{
				string text3 = "Data Source=filesplaces.sqlite3";
				dataAdapter = new SQLiteDataAdapter(text2, text3);
				SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
				DataTable dataTable = new DataTable();
				((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
				DataGridView1.Rows.Clear();
				int count = dataTable.Rows.Count;
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataGridView1.Rows.Add(new object[44]
						{
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][1]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][2]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][3]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][4]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][5]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][6]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][7]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][8]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][9]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][10]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][11]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][12]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][13]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][14]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][15]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][16]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][17]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][18]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][19]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][20]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][21]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][22]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][23]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][24]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][25]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][26]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][27]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][28]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][29]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][30]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][31]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][32]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][33]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][34]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][35]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][36]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][37]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][38]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][39]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][40]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][41]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][43]),
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][42])
						});
						num2++;
						continue;
					}
					break;
				}
			}
			catch (SQLiteException val2)
			{
				ProjectData.SetProjectError((Exception)val2);
				SQLiteException val3 = val2;
				Interaction.MsgBox((object)"To run this example, replace the value of the connectionString variable with a connection string that is valid for your system.", (MsgBoxStyle)64, (object)"Baskara Astrology");
				ProjectData.ClearProjectError();
			}
			x = Operators.AddObject(x, (object)1);
		}
	}

	private void Button5_Click_1(object sender, EventArgs e)
	{
		DeleteSub();
	}

	private void DeleteSub()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Invalid comparison between Unknown and I4
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		int index = ((DataGridViewBand)DataGridView1.CurrentRow).Index;
		object objectValue = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[0].Value);
		MsgBoxResult val = Interaction.MsgBox(Operators.AddObject(Operators.AddObject((object)"Are you Sure you want to delete the Record  of :", objectValue), (object)" ?"), (MsgBoxStyle)4, (object)"Baskara Astrology");
		if ((int)val == 6)
		{
			object objectValue2 = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[42].Value);
			SQLiteConnection val2 = new SQLiteConnection();
			val2.ConnectionString = "Data Source=filesplaces.sqlite3;";
			val2.Open();
			SQLiteCommand val3 = val2.CreateCommand();
			val3.CommandText = "DELETE FROM `BirthChart` where `ID`=@id";
			val3.Parameters.AddWithValue("@id", RuntimeHelpers.GetObjectValue(objectValue2));
			int num = val3.ExecuteNonQuery();
			val2.Close();
			Interaction.MsgBox((object)"Record Deleted Successfully!", (MsgBoxStyle)64, (object)"Baskara Astrology");
			load1();
		}
	}

	private void UpdateDatabase()
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		int index = ((DataGridViewBand)DataGridView1.CurrentRow).Index;
		int columnIndex = DataGridView1.CurrentCell.ColumnIndex;
		int columnIndex2 = DataGridView1.CurrentCell.ColumnIndex;
		string headerText = DataGridView1.Columns[columnIndex2].HeaderText;
		string text = Conversions.ToString(DataGridView1.Rows[index].Cells[42].Value);
		string text2 = "'" + Conversions.ToString(DataGridView1.Rows[index].Cells[columnIndex].Value) + "'";
		SQLiteConnection val = new SQLiteConnection();
		val.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val.Open();
		SQLiteCommand val2 = val.CreateCommand();
		val2.CommandText = "UPDATE `BirthChart` SET `" + headerText + "`= " + text2 + " WHERE `ID`= " + text + ";";
		int num = val2.ExecuteNonQuery();
		if (num > 0)
		{
			Interaction.MsgBox((object)(Conversions.ToString(num) + "- Rows successfully updated"), (MsgBoxStyle)64, (object)"Baskara Astrology");
			load1();
		}
		((Component)(object)val).Dispose();
		val.Close();
	}

	private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView1.CurrentCell.RowIndex;
		txtName.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[0].Value));
		cmbMF.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[1].Value));
		TxtBirthDay.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[2].Value));
		TxtBirthMonth.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[3].Value));
		TxtBirthYear.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[4].Value));
		TxtBirthHour.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[5].Value));
		TxtBirthMinute.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[6].Value));
		TxtBirthSecond.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[7].Value));
		TxtBirthPlace.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[8].Value));
		TxtLatDeg.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[9].Value));
		TxtLatMin.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[10].Value));
		TxtLatSec.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[11].Value));
		TxtLatNS.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[12].Value));
		TxtLonDeg.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[13].Value));
		TxtLonMin.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[14].Value));
		TxtLonSec.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[15].Value));
		TxtLonEW.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[16].Value));
		TxtTzPM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[17].Value));
		TxtTzHH.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[18].Value));
		TxtTzMM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[19].Value));
		TxtTcPM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[20].Value));
		TxtTcHH.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[21].Value));
		TxtTcMM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[22].Value));
		txtDayCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[23].Value));
		txtMonthCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[24].Value));
		txtYearCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[25].Value));
		txtHHCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[26].Value));
		txtMMCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[27].Value));
		txtSSCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[28].Value));
		txtLatDDCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[29].Value));
		txtLatMMCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[30].Value));
		txtLatNSCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[32].Value));
		txtLonDDCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[33].Value));
		txtLonMMCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[34].Value));
		txtLonEWCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[36].Value));
		txtTZPMCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[37].Value));
		txtTZHHCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[38].Value));
		txtTZMMCur.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[39].Value));
		TextBox2.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[40].Value));
		CmbHorNo.Text = Conversions.ToString(Interaction.IIf(Operators.CompareString(Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[41].Value)), "", false) == 0, (object)0, (object)Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[41].Value))));
		ComboBox1.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[43].Value));
	}

	private void TxtBirthYear_Leave(object sender, EventArgs e)
	{
		calculate_Age();
		TxtWeekDay.Text = weekdaystr();
	}

	private string weekdaystr()
	{
		string value = TxtBirthDay.Text + "/" + TxtBirthMonth.Text + "/" + TxtBirthYear.Text;
		return Convert.ToDateTime(value).DayOfWeek.ToString();
	}

	private void BtnRandom_Click_1(object sender, EventArgs e)
	{
		CmbHorNo.Text = Conversions.ToString(Rand(1, 249));
	}

	private void TxtBirthDay_Leave(object sender, EventArgs e)
	{
		TxtWeekDay.Text = weekdaystr();
	}

	private void TxtBirthMonth_Leave(object sender, EventArgs e)
	{
		TxtWeekDay.Text = weekdaystr();
	}

	private void ComboBox1_TabIndexChanged(object sender, EventArgs e)
	{
	}

	private void ComboBox1_SelectedIndexChanged_2(object sender, EventArgs e)
	{
		if (Operators.CompareString(ComboBox1.Text, "Birth", false) == 0)
		{
			((Control)CmbHorNo).Enabled = false;
			((Control)BtnRandom).Enabled = false;
		}
		else
		{
			((Control)CmbHorNo).Enabled = true;
			((Control)BtnRandom).Enabled = true;
		}
	}

	private void Button1_Click_1(object sender, EventArgs e)
	{
		((Control)MyProject.Forms.Citys).Show();
	}
}
