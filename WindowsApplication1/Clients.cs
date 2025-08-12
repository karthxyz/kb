using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class Clients : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("cmbday")]
	private ComboBox _cmbday;

	[AccessedThroughProperty("cmbMonth")]
	private ComboBox _cmbMonth;

	[AccessedThroughProperty("CmbYear")]
	private ComboBox _CmbYear;

	[AccessedThroughProperty("cmbSS")]
	private ComboBox _cmbSS;

	[AccessedThroughProperty("cmbMM")]
	private ComboBox _cmbMM;

	[AccessedThroughProperty("cmbHH")]
	private ComboBox _cmbHH;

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

	[AccessedThroughProperty("txtName")]
	private TextBox _txtName;

	[AccessedThroughProperty("txtYearCur")]
	private ComboBox _txtYearCur;

	[AccessedThroughProperty("txtMonthCur")]
	private ComboBox _txtMonthCur;

	[AccessedThroughProperty("txtDayCur")]
	private ComboBox _txtDayCur;

	[AccessedThroughProperty("txtSSCur")]
	private ComboBox _txtSSCur;

	[AccessedThroughProperty("txtMMCur")]
	private ComboBox _txtMMCur;

	[AccessedThroughProperty("txtHHCur")]
	private ComboBox _txtHHCur;

	[AccessedThroughProperty("txtLatNSCur")]
	private ComboBox _txtLatNSCur;

	[AccessedThroughProperty("txtLatMMCur")]
	private ComboBox _txtLatMMCur;

	[AccessedThroughProperty("txtLatDDCur")]
	private ComboBox _txtLatDDCur;

	[AccessedThroughProperty("txtLonEWCur")]
	private ComboBox _txtLonEWCur;

	[AccessedThroughProperty("txtLonMMCur")]
	private ComboBox _txtLonMMCur;

	[AccessedThroughProperty("txtLonDDCur")]
	private ComboBox _txtLonDDCur;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("txtTZMMCur")]
	private ComboBox _txtTZMMCur;

	[AccessedThroughProperty("txtTZHHCur")]
	private ComboBox _txtTZHHCur;

	[AccessedThroughProperty("txtTZPMCur")]
	private ComboBox _txtTZPMCur;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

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

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("PictureBox1")]
	private PictureBox _PictureBox1;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("BtnImport")]
	private Button _BtnImport;

	[AccessedThroughProperty("OpenFileDialog1")]
	private OpenFileDialog _OpenFileDialog1;

	private object x;

	private SQLiteDataAdapter dataAdapter;

	[AccessedThroughProperty("bsData")]
	private BindingSource _bsData;

	private DataTable textfiletable;

	private string Apppath;

	private string filename;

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

	internal virtual ComboBox ComboBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox4 = value;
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
			EventHandler eventHandler = Button2_Click_1;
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			PaintEventHandler val = new PaintEventHandler(Panel1_Paint);
			if (_Panel1 != null)
			{
				((Control)_Panel1).Paint -= val;
			}
			_Panel1 = value;
			if (_Panel1 != null)
			{
				((Control)_Panel1).Paint += val;
			}
		}
	}

	internal virtual PictureBox PictureBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PictureBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PictureBox1 = value;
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

	internal virtual Button BtnImport
	{
		[DebuggerNonUserCode]
		get
		{
			return _BtnImport;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button5_Click;
			if (_BtnImport != null)
			{
				((Control)_BtnImport).Click -= eventHandler;
			}
			_BtnImport = value;
			if (_BtnImport != null)
			{
				((Control)_BtnImport).Click += eventHandler;
			}
		}
	}

	internal virtual OpenFileDialog OpenFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _OpenFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_OpenFileDialog1 = value;
		}
	}

	private virtual BindingSource bsData
	{
		[DebuggerNonUserCode]
		get
		{
			return _bsData;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_bsData = value;
		}
	}

	public Clients()
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected O, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Expected O, but got Unknown
		((Form)this).Load += Clients_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		x = 0;
		dataAdapter = new SQLiteDataAdapter();
		bsData = new BindingSource();
		textfiletable = null;
		Apppath = ((ApplicationBase)MyProject.Application).Info.DirectoryPath;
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
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Expected O, but got Unknown
		//IL_1c2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c35: Expected O, but got Unknown
		//IL_1cc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cd0: Expected O, but got Unknown
		//IL_1e50: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e5a: Expected O, but got Unknown
		//IL_1efe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f08: Expected O, but got Unknown
		//IL_211c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2126: Expected O, but got Unknown
		//IL_239c: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a6: Expected O, but got Unknown
		//IL_2448: Unknown result type (might be due to invalid IL or missing references)
		//IL_2452: Expected O, but got Unknown
		//IL_2898: Unknown result type (might be due to invalid IL or missing references)
		//IL_28a2: Expected O, but got Unknown
		//IL_294d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2957: Expected O, but got Unknown
		//IL_29f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_29fc: Expected O, but got Unknown
		//IL_2a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_2aa1: Expected O, but got Unknown
		//IL_2b3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2b49: Expected O, but got Unknown
		//IL_2be4: Unknown result type (might be due to invalid IL or missing references)
		//IL_2bee: Expected O, but got Unknown
		//IL_2c89: Unknown result type (might be due to invalid IL or missing references)
		//IL_2c93: Expected O, but got Unknown
		//IL_2d31: Unknown result type (might be due to invalid IL or missing references)
		//IL_2d3b: Expected O, but got Unknown
		//IL_2dd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_2de3: Expected O, but got Unknown
		//IL_2e8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2e95: Expected O, but got Unknown
		//IL_2f33: Unknown result type (might be due to invalid IL or missing references)
		//IL_2f3d: Expected O, but got Unknown
		//IL_2fd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_2fe2: Expected O, but got Unknown
		//IL_308a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3094: Expected O, but got Unknown
		//IL_3132: Unknown result type (might be due to invalid IL or missing references)
		//IL_313c: Expected O, but got Unknown
		//IL_31d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_31e1: Expected O, but got Unknown
		//IL_326f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3279: Expected O, but got Unknown
		//IL_331d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3327: Expected O, but got Unknown
		//IL_33cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_33d6: Expected O, but got Unknown
		//IL_347e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3488: Expected O, but got Unknown
		//IL_352d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3537: Expected O, but got Unknown
		//IL_35df: Unknown result type (might be due to invalid IL or missing references)
		//IL_35e9: Expected O, but got Unknown
		//IL_368e: Unknown result type (might be due to invalid IL or missing references)
		//IL_3698: Expected O, but got Unknown
		//IL_373d: Unknown result type (might be due to invalid IL or missing references)
		//IL_3747: Expected O, but got Unknown
		//IL_37ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f9: Expected O, but got Unknown
		//IL_38a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_38ab: Expected O, but got Unknown
		//IL_396f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3979: Expected O, but got Unknown
		//IL_3a2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3a35: Expected O, but got Unknown
		//IL_3add: Unknown result type (might be due to invalid IL or missing references)
		//IL_3ae7: Expected O, but got Unknown
		//IL_3b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3b96: Expected O, but got Unknown
		//IL_3c3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3c45: Expected O, but got Unknown
		//IL_3ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_3cf7: Expected O, but got Unknown
		//IL_3d9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_3da5: Expected O, but got Unknown
		//IL_3e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_3e50: Expected O, but got Unknown
		//IL_3ef1: Unknown result type (might be due to invalid IL or missing references)
		//IL_3efb: Expected O, but got Unknown
		//IL_3f9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_3fa6: Expected O, but got Unknown
		//IL_4047: Unknown result type (might be due to invalid IL or missing references)
		//IL_4051: Expected O, but got Unknown
		//IL_41c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_41cb: Expected O, but got Unknown
		//IL_4264: Unknown result type (might be due to invalid IL or missing references)
		//IL_426e: Expected O, but got Unknown
		//IL_430a: Unknown result type (might be due to invalid IL or missing references)
		//IL_4314: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(Clients));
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
		TextBox3 = new TextBox();
		Button1 = new Button();
		GroupBox1 = new GroupBox();
		ComboBox1 = new ComboBox();
		Button2 = new Button();
		Button4 = new Button();
		GroupBox3 = new GroupBox();
		TextBox4 = new TextBox();
		TextBox1 = new TextBox();
		Label18 = new Label();
		Label17 = new Label();
		ComboBox4 = new ComboBox();
		Label16 = new Label();
		Button3 = new Button();
		Label15 = new Label();
		TextBox2 = new TextBox();
		ComboBox2 = new ComboBox();
		Label14 = new Label();
		Label13 = new Label();
		Label12 = new Label();
		Label11 = new Label();
		Label10 = new Label();
		Label9 = new Label();
		Label8 = new Label();
		Label7 = new Label();
		Label6 = new Label();
		Label5 = new Label();
		Label4 = new Label();
		Label3 = new Label();
		Label2 = new Label();
		Label1 = new Label();
		txtTZMMCur = new ComboBox();
		txtTZHHCur = new ComboBox();
		txtTZPMCur = new ComboBox();
		txtLonEWCur = new ComboBox();
		txtLonMMCur = new ComboBox();
		txtLonDDCur = new ComboBox();
		txtLatNSCur = new ComboBox();
		txtLatMMCur = new ComboBox();
		txtLatDDCur = new ComboBox();
		txtSSCur = new ComboBox();
		txtMMCur = new ComboBox();
		txtHHCur = new ComboBox();
		txtYearCur = new ComboBox();
		txtMonthCur = new ComboBox();
		txtDayCur = new ComboBox();
		txtName = new TextBox();
		cmbTcPM = new ComboBox();
		cmbTcMM = new ComboBox();
		cmbTcHH = new ComboBox();
		cmbTzMM = new ComboBox();
		cmbTzHH = new ComboBox();
		cmbTzPM = new ComboBox();
		cmbLonSec = new ComboBox();
		cmbLonEW = new ComboBox();
		cmbLonMin = new ComboBox();
		cmbLonDeg = new ComboBox();
		cmbLatSec = new ComboBox();
		cmbLatMin = new ComboBox();
		cmbLatDeg = new ComboBox();
		cmbLatNS = new ComboBox();
		cmbSS = new ComboBox();
		cmbMM = new ComboBox();
		cmbHH = new ComboBox();
		cmbday = new ComboBox();
		cmbMonth = new ComboBox();
		CmbYear = new ComboBox();
		Panel1 = new Panel();
		Label20 = new Label();
		PictureBox1 = new PictureBox();
		Label19 = new Label();
		BtnImport = new Button();
		OpenFileDialog1 = new OpenFileDialog();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)Panel1).SuspendLayout();
		((ISupportInitialize)PictureBox1).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.BorderStyle = (BorderStyle)0;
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
		Point location = new Point(17, 134);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val.Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		DataGridView1.RowsDefaultCellStyle = val;
		DataGridView dataGridView2 = DataGridView1;
		Size size = new Size(582, 432);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 125;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Name";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 41;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column1).HeaderText = "Sex";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 50;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "D";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Width = 40;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "M";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Width = 41;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "Y";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Width = 39;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "HH";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Width = 48;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "MM";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Width = 50;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "SS";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 46;
		((DataGridViewColumn)Column21).HeaderText = "Location";
		((DataGridViewColumn)Column21).Name = "Column21";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "LATDD";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Width = 68;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "LATMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Width = 70;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column2).HeaderText = "LATSS";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 66;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "LATNS";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Width = 67;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "LONDD";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Width = 70;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "LONMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Width = 72;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column3).HeaderText = "LONSS";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).Width = 68;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "LONEW";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Width = 72;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "TZPM";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 62;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "TZHH";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Width = 62;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "TZMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Width = 64;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "TCPM";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Width = 62;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "TCHH";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Width = 62;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "TCMM";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Width = 64;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column4).HeaderText = "RPDay";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 66;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column5).HeaderText = "RPMon";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).Width = 68;
		((DataGridViewColumn)Column6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column6).HeaderText = "RPYear";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).Width = 69;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column7).HeaderText = "RPHH";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column7).Width = 63;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column8).HeaderText = "RPMM";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).Width = 65;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column9).HeaderText = "RPSS";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column9).Width = 61;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column10).HeaderText = "RPLatDD";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).Width = 78;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column11).HeaderText = "RPLatMM";
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column11).Width = 80;
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column12).HeaderText = "RPLatSS";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).Width = 76;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column17).HeaderText = "RPLatNS";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 77;
		((DataGridViewColumn)Column13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column13).HeaderText = "RPLonDD";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column13).Width = 81;
		((DataGridViewColumn)Column14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column14).HeaderText = "RPLonMM";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column14).Width = 83;
		((DataGridViewColumn)Column15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column15).HeaderText = "RPLonSS";
		((DataGridViewColumn)Column15).Name = "Column15";
		((DataGridViewColumn)Column15).Width = 79;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column16).HeaderText = "RPLonEW";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)Column16).Width = 83;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column18).HeaderText = "RPTzPM";
		((DataGridViewColumn)Column18).Name = "Column18";
		((DataGridViewColumn)Column18).Width = 75;
		((DataGridViewColumn)Column19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column19).HeaderText = "RPTzHH";
		((DataGridViewColumn)Column19).Name = "Column19";
		((DataGridViewColumn)Column19).Width = 75;
		((DataGridViewColumn)Column20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)Column20).HeaderText = "RPTzMM";
		((DataGridViewColumn)Column20).Name = "Column20";
		((DataGridViewColumn)Column20).Width = 77;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "Remarks";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Width = 74;
		((DataGridViewColumn)Column22).HeaderText = "HorNo";
		((DataGridViewColumn)Column22).Name = "Column22";
		((DataGridViewColumn)Column23).HeaderText = "ID";
		((DataGridViewColumn)Column23).Name = "Column23";
		((DataGridViewColumn)Column24).HeaderText = "Chart";
		((DataGridViewColumn)Column24).Name = "Column24";
		TextBox textBox = TextBox3;
		location = new Point(19, 19);
		((Control)textBox).Location = location;
		((Control)TextBox3).Name = "TextBox3";
		TextBox textBox2 = TextBox3;
		size = new Size(294, 20);
		((Control)textBox2).Size = size;
		((Control)TextBox3).TabIndex = 0;
		((ButtonBase)Button1).BackColor = SystemColors.Info;
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).ForeColor = Color.FromArgb(0, 192, 0);
		Button button = Button1;
		location = new Point(459, 19);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(99, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 2;
		((ButtonBase)Button1).Text = "Find >>";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox1);
		((Control)GroupBox1).Controls.Add((Control)(object)Button1);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox3);
		GroupBox groupBox = GroupBox1;
		location = new Point(17, 73);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(582, 56);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 0;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Birth Chart / 249 Horary";
		ComboBox1.DropDownStyle = (ComboBoxStyle)2;
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox1.Items.AddRange(new object[2] { "Birth", "249 Horary" });
		ComboBox comboBox = ComboBox1;
		location = new Point(319, 19);
		((Control)comboBox).Location = location;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox2 = ComboBox1;
		size = new Size(121, 21);
		((Control)comboBox2).Size = size;
		((Control)ComboBox1).TabIndex = 1;
		((ButtonBase)Button2).BackColor = SystemColors.Info;
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		((Control)Button2).ForeColor = Color.Red;
		Button button3 = Button2;
		location = new Point(500, 576);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(98, 30);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 126;
		((ButtonBase)Button2).Text = "&Delete";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		((ButtonBase)Button4).BackColor = SystemColors.Info;
		((ButtonBase)Button4).FlatStyle = (FlatStyle)0;
		((Control)Button4).ForeColor = Color.FromArgb(0, 0, 192);
		Button button5 = Button4;
		location = new Point(355, 576);
		((Control)button5).Location = location;
		((Control)Button4).Name = "Button4";
		Button button6 = Button4;
		size = new Size(98, 30);
		((Control)button6).Size = size;
		((Control)Button4).TabIndex = 3;
		((ButtonBase)Button4).Text = "&Update";
		((ButtonBase)Button4).UseVisualStyleBackColor = false;
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox4);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox1);
		((Control)GroupBox3).Controls.Add((Control)(object)Label18);
		((Control)GroupBox3).Controls.Add((Control)(object)Label17);
		((Control)GroupBox3).Controls.Add((Control)(object)ComboBox4);
		((Control)GroupBox3).Controls.Add((Control)(object)Label16);
		((Control)GroupBox3).Controls.Add((Control)(object)Button3);
		((Control)GroupBox3).Controls.Add((Control)(object)Label15);
		((Control)GroupBox3).Controls.Add((Control)(object)TextBox2);
		((Control)GroupBox3).Controls.Add((Control)(object)ComboBox2);
		((Control)GroupBox3).Controls.Add((Control)(object)Label14);
		((Control)GroupBox3).Controls.Add((Control)(object)Label13);
		((Control)GroupBox3).Controls.Add((Control)(object)Label12);
		((Control)GroupBox3).Controls.Add((Control)(object)Label11);
		((Control)GroupBox3).Controls.Add((Control)(object)Label10);
		((Control)GroupBox3).Controls.Add((Control)(object)Label9);
		((Control)GroupBox3).Controls.Add((Control)(object)Label8);
		((Control)GroupBox3).Controls.Add((Control)(object)Label7);
		((Control)GroupBox3).Controls.Add((Control)(object)Label6);
		((Control)GroupBox3).Controls.Add((Control)(object)Label5);
		((Control)GroupBox3).Controls.Add((Control)(object)Label4);
		((Control)GroupBox3).Controls.Add((Control)(object)Label3);
		((Control)GroupBox3).Controls.Add((Control)(object)Label2);
		((Control)GroupBox3).Controls.Add((Control)(object)Label1);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTZMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTZHHCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtTZPMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLonEWCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLonMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLonDDCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLatNSCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLatMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtLatDDCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtSSCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtMMCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtHHCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtYearCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtMonthCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtDayCur);
		((Control)GroupBox3).Controls.Add((Control)(object)txtName);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbTcPM);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbTcMM);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbTcHH);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbTzMM);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbTzHH);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbTzPM);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLonSec);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLonEW);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLonMin);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLonDeg);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLatSec);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLatMin);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLatDeg);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbLatNS);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbSS);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbMM);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbHH);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbday);
		((Control)GroupBox3).Controls.Add((Control)(object)cmbMonth);
		((Control)GroupBox3).Controls.Add((Control)(object)CmbYear);
		GroupBox groupBox3 = GroupBox3;
		location = new Point(630, 113);
		((Control)groupBox3).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox4 = GroupBox3;
		size = new Size(288, 499);
		((Control)groupBox4).Size = size;
		((Control)GroupBox3).TabIndex = 1;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "Data";
		((Control)TextBox4).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TextBox4).ForeColor = Color.Red;
		TextBox textBox3 = TextBox4;
		location = new Point(129, 11);
		((Control)textBox3).Location = location;
		((Control)TextBox4).Name = "TextBox4";
		TextBox textBox4 = TextBox4;
		size = new Size(132, 23);
		((Control)textBox4).Size = size;
		((Control)TextBox4).TabIndex = 151;
		TextBox4.Text = "Bodinayakkanur";
		((Control)TextBox1).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TextBox1).ForeColor = Color.Red;
		TextBox textBox5 = TextBox1;
		location = new Point(96, 116);
		((Control)textBox5).Location = location;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox6 = TextBox1;
		size = new Size(165, 23);
		((Control)textBox6).Size = size;
		((Control)TextBox1).TabIndex = 8;
		TextBox1.Text = "Bodinayakkanur";
		Label18.AutoSize = true;
		Label label = Label18;
		location = new Point(15, 118);
		((Control)label).Location = location;
		((Control)Label18).Name = "Label18";
		Label label2 = Label18;
		size = new Size(48, 13);
		((Control)label2).Size = size;
		((Control)Label18).TabIndex = 150;
		Label18.Text = "Location";
		Label17.AutoSize = true;
		Label label3 = Label17;
		location = new Point(203, 69);
		((Control)label3).Location = location;
		((Control)Label17).Name = "Label17";
		Label label4 = Label17;
		size = new Size(25, 13);
		((Control)label4).Size = size;
		((Control)Label17).TabIndex = 149;
		Label17.Text = "Sex";
		ComboBox4.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox4).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox4.ForeColor = Color.Red;
		((ListControl)ComboBox4).FormattingEnabled = true;
		ComboBox comboBox3 = ComboBox4;
		location = new Point(239, 65);
		((Control)comboBox3).Location = location;
		((Control)ComboBox4).Name = "ComboBox4";
		ComboBox comboBox4 = ComboBox4;
		size = new Size(22, 22);
		((Control)comboBox4).Size = size;
		((Control)ComboBox4).TabIndex = 4;
		ComboBox4.Text = "M";
		Label16.AutoSize = true;
		((Control)Label16).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label5 = Label16;
		location = new Point(183, 277);
		((Control)label5).Location = location;
		((Control)Label16).Name = "Label16";
		Label label6 = Label16;
		size = new Size(64, 13);
		((Control)label6).Size = size;
		((Control)Label16).TabIndex = 147;
		Label16.Text = "Horary No";
		((ButtonBase)Button3).BackColor = SystemColors.Info;
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		((Control)Button3).ForeColor = Color.FromArgb(0, 192, 0);
		Button button7 = Button3;
		location = new Point(163, 463);
		((Control)button7).Location = location;
		((Control)Button3).Name = "Button3";
		Button button8 = Button3;
		size = new Size(98, 30);
		((Control)button8).Size = size;
		((Control)Button3).TabIndex = 40;
		((ButtonBase)Button3).Text = "&Select";
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		Label15.AutoSize = true;
		Label label7 = Label15;
		location = new Point(21, 417);
		((Control)label7).Location = location;
		((Control)Label15).Name = "Label15";
		Label label8 = Label15;
		size = new Size(49, 13);
		((Control)label8).Size = size;
		((Control)Label15).TabIndex = 146;
		Label15.Text = "Remarks";
		TextBox textBox7 = TextBox2;
		location = new Point(96, 414);
		((Control)textBox7).Location = location;
		TextBox2.Multiline = true;
		((Control)TextBox2).Name = "TextBox2";
		TextBox textBox8 = TextBox2;
		size = new Size(165, 35);
		((Control)textBox8).Size = size;
		((Control)TextBox2).TabIndex = 39;
		ComboBox2.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox2).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox2.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox2).FormattingEnabled = true;
		ComboBox comboBox5 = ComboBox2;
		location = new Point(253, 273);
		((Control)comboBox5).Location = location;
		((Control)ComboBox2).Name = "ComboBox2";
		ComboBox comboBox6 = ComboBox2;
		size = new Size(25, 22);
		((Control)comboBox6).Size = size;
		((Control)ComboBox2).TabIndex = 26;
		Label14.AutoSize = true;
		Label label9 = Label14;
		location = new Point(18, 390);
		((Control)label9).Location = location;
		((Control)Label14).Name = "Label14";
		Label label10 = Label14;
		size = new Size(42, 13);
		((Control)label10).Size = size;
		((Control)Label14).TabIndex = 143;
		Label14.Text = "T.Zone";
		Label13.AutoSize = true;
		Label label11 = Label13;
		location = new Point(18, 364);
		((Control)label11).Location = location;
		((Control)Label13).Name = "Label13";
		Label label12 = Label13;
		size = new Size(54, 13);
		((Control)label12).Size = size;
		((Control)Label13).TabIndex = 142;
		Label13.Text = "Longitude";
		Label12.AutoSize = true;
		Label label13 = Label12;
		location = new Point(18, 336);
		((Control)label13).Location = location;
		((Control)Label12).Name = "Label12";
		Label label14 = Label12;
		size = new Size(45, 13);
		((Control)label14).Size = size;
		((Control)Label12).TabIndex = 141;
		Label12.Text = "Latitude";
		Label11.AutoSize = true;
		Label label15 = Label11;
		location = new Point(17, 306);
		((Control)label15).Location = location;
		((Control)Label11).Name = "Label11";
		Label label16 = Label11;
		size = new Size(30, 13);
		((Control)label16).Size = size;
		((Control)Label11).TabIndex = 140;
		Label11.Text = "Time";
		Label10.AutoSize = true;
		((Control)Label10).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)5, (GraphicsUnit)3, (byte)0);
		((Control)Label10).ForeColor = Color.FromArgb(0, 0, 192);
		Label label17 = Label10;
		location = new Point(15, 255);
		((Control)label17).Location = location;
		((Control)Label10).Name = "Label10";
		Label label18 = Label10;
		size = new Size(89, 13);
		((Control)label18).Size = size;
		((Control)Label10).TabIndex = 139;
		Label10.Text = "Ruling Planets";
		Label9.AutoSize = true;
		((Control)Label9).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)5, (GraphicsUnit)3, (byte)0);
		((Control)Label9).ForeColor = Color.FromArgb(0, 0, 192);
		Label label19 = Label9;
		location = new Point(14, 20);
		((Control)label19).Location = location;
		((Control)Label9).Name = "Label9";
		Label label20 = Label9;
		size = new Size(76, 13);
		((Control)label20).Size = size;
		((Control)Label9).TabIndex = 138;
		Label9.Text = "Birth Details";
		Label8.AutoSize = true;
		Label label21 = Label8;
		location = new Point(15, 277);
		((Control)label21).Location = location;
		((Control)Label8).Name = "Label8";
		Label label22 = Label8;
		size = new Size(30, 13);
		((Control)label22).Size = size;
		((Control)Label8).TabIndex = 137;
		Label8.Text = "Date";
		Label7.AutoSize = true;
		Label label23 = Label7;
		location = new Point(15, 226);
		((Control)label23).Location = location;
		((Control)Label7).Name = "Label7";
		Label label24 = Label7;
		size = new Size(65, 13);
		((Control)label24).Size = size;
		((Control)Label7).TabIndex = 136;
		Label7.Text = "T.Correction";
		Label6.AutoSize = true;
		Label label25 = Label6;
		location = new Point(15, 199);
		((Control)label25).Location = location;
		((Control)Label6).Name = "Label6";
		Label label26 = Label6;
		size = new Size(42, 13);
		((Control)label26).Size = size;
		((Control)Label6).TabIndex = 135;
		Label6.Text = "T.Zone";
		Label5.AutoSize = true;
		Label label27 = Label5;
		location = new Point(15, 173);
		((Control)label27).Location = location;
		((Control)Label5).Name = "Label5";
		Label label28 = Label5;
		size = new Size(54, 13);
		((Control)label28).Size = size;
		((Control)Label5).TabIndex = 134;
		Label5.Text = "Longitude";
		Label4.AutoSize = true;
		Label label29 = Label4;
		location = new Point(15, 147);
		((Control)label29).Location = location;
		((Control)Label4).Name = "Label4";
		Label label30 = Label4;
		size = new Size(45, 13);
		((Control)label30).Size = size;
		((Control)Label4).TabIndex = 133;
		Label4.Text = "Latitude";
		Label3.AutoSize = true;
		Label label31 = Label3;
		location = new Point(15, 95);
		((Control)label31).Location = location;
		((Control)Label3).Name = "Label3";
		Label label32 = Label3;
		size = new Size(54, 13);
		((Control)label32).Size = size;
		((Control)Label3).TabIndex = 132;
		Label3.Text = "Birth Time";
		Label2.AutoSize = true;
		Label label33 = Label2;
		location = new Point(15, 69);
		((Control)label33).Location = location;
		((Control)Label2).Name = "Label2";
		Label label34 = Label2;
		size = new Size(54, 13);
		((Control)label34).Size = size;
		((Control)Label2).TabIndex = 131;
		Label2.Text = "Birth Date";
		Label1.AutoSize = true;
		Label label35 = Label1;
		location = new Point(15, 43);
		((Control)label35).Location = location;
		((Control)Label1).Name = "Label1";
		Label label36 = Label1;
		size = new Size(64, 13);
		((Control)label36).Size = size;
		((Control)Label1).TabIndex = 130;
		Label1.Text = "Client Name";
		txtTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZMMCur).FormattingEnabled = true;
		ComboBox obj = txtTZMMCur;
		location = new Point(144, 386);
		((Control)obj).Location = location;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		ComboBox obj2 = txtTZMMCur;
		size = new Size(35, 22);
		((Control)obj2).Size = size;
		((Control)txtTZMMCur).TabIndex = 38;
		txtTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		txtTZHHCur.FlatStyle = (FlatStyle)3;
		((Control)txtTZHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZHHCur).FormattingEnabled = true;
		ComboBox obj3 = txtTZHHCur;
		location = new Point(120, 386);
		((Control)obj3).Location = location;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		ComboBox obj4 = txtTZHHCur;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)txtTZHHCur).TabIndex = 37;
		txtTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZPMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZPMCur).FormattingEnabled = true;
		ComboBox obj5 = txtTZPMCur;
		location = new Point(96, 386);
		((Control)obj5).Location = location;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		ComboBox obj6 = txtTZPMCur;
		size = new Size(25, 22);
		((Control)obj6).Size = size;
		((Control)txtTZPMCur).TabIndex = 36;
		txtLonEWCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonEWCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonEWCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonEWCur).FormattingEnabled = true;
		ComboBox obj7 = txtLonEWCur;
		location = new Point(147, 357);
		((Control)obj7).Location = location;
		((Control)txtLonEWCur).Name = "txtLonEWCur";
		ComboBox obj8 = txtLonEWCur;
		size = new Size(25, 22);
		((Control)obj8).Size = size;
		((Control)txtLonEWCur).TabIndex = 35;
		txtLonMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonMMCur).FormattingEnabled = true;
		ComboBox obj9 = txtLonMMCur;
		location = new Point(123, 357);
		((Control)obj9).Location = location;
		((Control)txtLonMMCur).Name = "txtLonMMCur";
		ComboBox obj10 = txtLonMMCur;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)txtLonMMCur).TabIndex = 34;
		txtLonDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonDDCur).FormattingEnabled = true;
		ComboBox obj11 = txtLonDDCur;
		location = new Point(96, 357);
		((Control)obj11).Location = location;
		((Control)txtLonDDCur).Name = "txtLonDDCur";
		ComboBox obj12 = txtLonDDCur;
		size = new Size(28, 22);
		((Control)obj12).Size = size;
		((Control)txtLonDDCur).TabIndex = 33;
		txtLatNSCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatNSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatNSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatNSCur).FormattingEnabled = true;
		ComboBox obj13 = txtLatNSCur;
		location = new Point(153, 329);
		((Control)obj13).Location = location;
		((Control)txtLatNSCur).Name = "txtLatNSCur";
		ComboBox obj14 = txtLatNSCur;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)txtLatNSCur).TabIndex = 32;
		txtLatMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatMMCur).FormattingEnabled = true;
		ComboBox obj15 = txtLatMMCur;
		location = new Point(129, 329);
		((Control)obj15).Location = location;
		((Control)txtLatMMCur).Name = "txtLatMMCur";
		ComboBox obj16 = txtLatMMCur;
		size = new Size(25, 22);
		((Control)obj16).Size = size;
		((Control)txtLatMMCur).TabIndex = 31;
		txtLatDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatDDCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatDDCur).FormattingEnabled = true;
		ComboBox obj17 = txtLatDDCur;
		location = new Point(96, 329);
		((Control)obj17).Location = location;
		((Control)txtLatDDCur).Name = "txtLatDDCur";
		ComboBox obj18 = txtLatDDCur;
		size = new Size(34, 22);
		((Control)obj18).Size = size;
		((Control)txtLatDDCur).TabIndex = 30;
		txtSSCur.DropDownStyle = (ComboBoxStyle)0;
		txtSSCur.FlatStyle = (FlatStyle)3;
		((Control)txtSSCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtSSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtSSCur).FormattingEnabled = true;
		ComboBox obj19 = txtSSCur;
		location = new Point(144, 301);
		((Control)obj19).Location = location;
		((Control)txtSSCur).Name = "txtSSCur";
		ComboBox obj20 = txtSSCur;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)txtSSCur).TabIndex = 29;
		txtMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMMCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMMCur).FormattingEnabled = true;
		ComboBox obj21 = txtMMCur;
		location = new Point(120, 301);
		((Control)obj21).Location = location;
		((Control)txtMMCur).Name = "txtMMCur";
		ComboBox obj22 = txtMMCur;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)txtMMCur).TabIndex = 28;
		txtHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtHHCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtHHCur).FormattingEnabled = true;
		ComboBox obj23 = txtHHCur;
		location = new Point(96, 301);
		((Control)obj23).Location = location;
		((Control)txtHHCur).Name = "txtHHCur";
		ComboBox obj24 = txtHHCur;
		size = new Size(25, 22);
		((Control)obj24).Size = size;
		((Control)txtHHCur).TabIndex = 27;
		txtYearCur.DropDownStyle = (ComboBoxStyle)0;
		txtYearCur.FlatStyle = (FlatStyle)3;
		((Control)txtYearCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtYearCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtYearCur).FormattingEnabled = true;
		ComboBox obj25 = txtYearCur;
		location = new Point(144, 273);
		((Control)obj25).Location = location;
		((Control)txtYearCur).Name = "txtYearCur";
		ComboBox obj26 = txtYearCur;
		size = new Size(35, 22);
		((Control)obj26).Size = size;
		((Control)txtYearCur).TabIndex = 25;
		txtMonthCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtMonthCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtMonthCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtMonthCur).FormattingEnabled = true;
		ComboBox obj27 = txtMonthCur;
		location = new Point(120, 273);
		((Control)obj27).Location = location;
		((Control)txtMonthCur).Name = "txtMonthCur";
		ComboBox obj28 = txtMonthCur;
		size = new Size(25, 22);
		((Control)obj28).Size = size;
		((Control)txtMonthCur).TabIndex = 24;
		txtDayCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtDayCur).Font = new Font("Bookman Old Style", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtDayCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtDayCur).FormattingEnabled = true;
		ComboBox obj29 = txtDayCur;
		location = new Point(96, 273);
		((Control)obj29).Location = location;
		((Control)txtDayCur).Name = "txtDayCur";
		ComboBox obj30 = txtDayCur;
		size = new Size(25, 22);
		((Control)obj30).Size = size;
		((Control)txtDayCur).TabIndex = 23;
		((Control)txtName).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)txtName).ForeColor = Color.Red;
		TextBox obj31 = txtName;
		location = new Point(96, 39);
		((Control)obj31).Location = location;
		((Control)txtName).Name = "txtName";
		TextBox obj32 = txtName;
		size = new Size(165, 23);
		((Control)obj32).Size = size;
		((Control)txtName).TabIndex = 0;
		txtName.Text = "Baskaran S/o S.Krishnan";
		txtName.TextAlign = (HorizontalAlignment)2;
		cmbTcPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcPM.ForeColor = Color.Red;
		((ListControl)cmbTcPM).FormattingEnabled = true;
		ComboBox obj33 = cmbTcPM;
		location = new Point(97, 224);
		((Control)obj33).Location = location;
		((Control)cmbTcPM).Name = "cmbTcPM";
		ComboBox obj34 = cmbTcPM;
		size = new Size(22, 22);
		((Control)obj34).Size = size;
		((Control)cmbTcPM).TabIndex = 20;
		cmbTcPM.Text = "+";
		cmbTcMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcMM.ForeColor = Color.Red;
		((ListControl)cmbTcMM).FormattingEnabled = true;
		ComboBox obj35 = cmbTcMM;
		location = new Point(142, 224);
		((Control)obj35).Location = location;
		((Control)cmbTcMM).Name = "cmbTcMM";
		ComboBox obj36 = cmbTcMM;
		size = new Size(25, 22);
		((Control)obj36).Size = size;
		((Control)cmbTcMM).TabIndex = 22;
		cmbTcMM.Text = "00";
		cmbTcHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTcHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTcHH.ForeColor = Color.Red;
		((ListControl)cmbTcHH).FormattingEnabled = true;
		ComboBox obj37 = cmbTcHH;
		location = new Point(118, 224);
		((Control)obj37).Location = location;
		((Control)cmbTcHH).Name = "cmbTcHH";
		ComboBox obj38 = cmbTcHH;
		size = new Size(25, 22);
		((Control)obj38).Size = size;
		((Control)cmbTcHH).TabIndex = 21;
		cmbTcHH.Text = "00";
		cmbTzMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzMM.ForeColor = Color.Red;
		((ListControl)cmbTzMM).FormattingEnabled = true;
		ComboBox obj39 = cmbTzMM;
		location = new Point(141, 196);
		((Control)obj39).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj40 = cmbTzMM;
		size = new Size(25, 22);
		((Control)obj40).Size = size;
		((Control)cmbTzMM).TabIndex = 19;
		cmbTzMM.Text = "30";
		cmbTzHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzHH.ForeColor = Color.Red;
		((ListControl)cmbTzHH).FormattingEnabled = true;
		ComboBox obj41 = cmbTzHH;
		location = new Point(117, 196);
		((Control)obj41).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj42 = cmbTzHH;
		size = new Size(25, 22);
		((Control)obj42).Size = size;
		((Control)cmbTzHH).TabIndex = 18;
		cmbTzHH.Text = "05";
		cmbTzPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzPM.ForeColor = Color.Red;
		((ListControl)cmbTzPM).FormattingEnabled = true;
		ComboBox obj43 = cmbTzPM;
		location = new Point(96, 196);
		((Control)obj43).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj44 = cmbTzPM;
		size = new Size(22, 22);
		((Control)obj44).Size = size;
		((Control)cmbTzPM).TabIndex = 17;
		cmbTzPM.Text = "+";
		cmbLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonSec.ForeColor = Color.Red;
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj45 = cmbLonSec;
		location = new Point(153, 169);
		((Control)obj45).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj46 = cmbLonSec;
		size = new Size(25, 22);
		((Control)obj46).Size = size;
		((Control)cmbLonSec).TabIndex = 15;
		cmbLonSec.Text = "00";
		cmbLonEW.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonEW.ForeColor = Color.Red;
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj47 = cmbLonEW;
		location = new Point(177, 169);
		((Control)obj47).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj48 = cmbLonEW;
		size = new Size(22, 22);
		((Control)obj48).Size = size;
		((Control)cmbLonEW).TabIndex = 16;
		cmbLonEW.Text = "E";
		cmbLonMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonMin.ForeColor = Color.Red;
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj49 = cmbLonMin;
		location = new Point(129, 169);
		((Control)obj49).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj50 = cmbLonMin;
		size = new Size(25, 22);
		((Control)obj50).Size = size;
		((Control)cmbLonMin).TabIndex = 14;
		cmbLonMin.Text = "21";
		cmbLonDeg.DropDownHeight = 50;
		cmbLonDeg.DropDownStyle = (ComboBoxStyle)0;
		cmbLonDeg.DropDownWidth = 35;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonDeg.ForeColor = Color.Red;
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		cmbLonDeg.IntegralHeight = false;
		ComboBox obj51 = cmbLonDeg;
		location = new Point(96, 169);
		((Control)obj51).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj52 = cmbLonDeg;
		size = new Size(34, 22);
		((Control)obj52).Size = size;
		((Control)cmbLonDeg).TabIndex = 13;
		cmbLonDeg.Text = "77";
		cmbLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatSec.ForeColor = Color.Red;
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj53 = cmbLatSec;
		location = new Point(144, 144);
		((Control)obj53).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj54 = cmbLatSec;
		size = new Size(25, 22);
		((Control)obj54).Size = size;
		((Control)cmbLatSec).TabIndex = 11;
		cmbLatSec.Text = "00";
		cmbLatMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatMin.ForeColor = Color.Red;
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj55 = cmbLatMin;
		location = new Point(120, 144);
		((Control)obj55).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj56 = cmbLatMin;
		size = new Size(25, 22);
		((Control)obj56).Size = size;
		((Control)cmbLatMin).TabIndex = 10;
		cmbLatMin.Text = "01";
		cmbLatDeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatDeg.ForeColor = Color.Red;
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj57 = cmbLatDeg;
		location = new Point(96, 144);
		((Control)obj57).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj58 = cmbLatDeg;
		size = new Size(25, 22);
		((Control)obj58).Size = size;
		((Control)cmbLatDeg).TabIndex = 9;
		cmbLatDeg.Text = "10";
		cmbLatNS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatNS.ForeColor = Color.Red;
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj59 = cmbLatNS;
		location = new Point(168, 144);
		((Control)obj59).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj60 = cmbLatNS;
		size = new Size(22, 22);
		((Control)obj60).Size = size;
		((Control)cmbLatNS).TabIndex = 12;
		cmbLatNS.Text = "N";
		cmbSS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbSS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbSS.ForeColor = Color.Red;
		((ListControl)cmbSS).FormattingEnabled = true;
		ComboBox obj61 = cmbSS;
		location = new Point(144, 90);
		((Control)obj61).Location = location;
		((Control)cmbSS).Name = "cmbSS";
		ComboBox obj62 = cmbSS;
		size = new Size(25, 22);
		((Control)obj62).Size = size;
		((Control)cmbSS).TabIndex = 7;
		cmbSS.Text = "05";
		cmbMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMM.ForeColor = Color.Red;
		((ListControl)cmbMM).FormattingEnabled = true;
		ComboBox obj63 = cmbMM;
		location = new Point(120, 90);
		((Control)obj63).Location = location;
		((Control)cmbMM).Name = "cmbMM";
		ComboBox obj64 = cmbMM;
		size = new Size(25, 22);
		((Control)obj64).Size = size;
		((Control)cmbMM).TabIndex = 6;
		cmbMM.Text = "59";
		cmbHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbHH.ForeColor = Color.Red;
		((ListControl)cmbHH).FormattingEnabled = true;
		ComboBox obj65 = cmbHH;
		location = new Point(96, 90);
		((Control)obj65).Location = location;
		((Control)cmbHH).Name = "cmbHH";
		ComboBox obj66 = cmbHH;
		size = new Size(25, 22);
		((Control)obj66).Size = size;
		((Control)cmbHH).TabIndex = 5;
		cmbHH.Text = "03";
		cmbday.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbday).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbday.ForeColor = Color.Red;
		((ListControl)cmbday).FormattingEnabled = true;
		ComboBox obj67 = cmbday;
		location = new Point(96, 65);
		((Control)obj67).Location = location;
		((Control)cmbday).Name = "cmbday";
		ComboBox obj68 = cmbday;
		size = new Size(25, 22);
		((Control)obj68).Size = size;
		((Control)cmbday).TabIndex = 1;
		cmbday.Text = "05";
		cmbMonth.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonth).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMonth.ForeColor = Color.Red;
		((ListControl)cmbMonth).FormattingEnabled = true;
		ComboBox obj69 = cmbMonth;
		location = new Point(120, 65);
		((Control)obj69).Location = location;
		((Control)cmbMonth).Name = "cmbMonth";
		ComboBox obj70 = cmbMonth;
		size = new Size(25, 22);
		((Control)obj70).Size = size;
		((Control)cmbMonth).TabIndex = 2;
		cmbMonth.Text = "01";
		CmbYear.DropDownStyle = (ComboBoxStyle)0;
		((Control)CmbYear).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		CmbYear.ForeColor = Color.Red;
		((ListControl)CmbYear).FormattingEnabled = true;
		ComboBox cmbYear = CmbYear;
		location = new Point(144, 65);
		((Control)cmbYear).Location = location;
		((Control)CmbYear).Name = "CmbYear";
		ComboBox cmbYear2 = CmbYear;
		size = new Size(35, 22);
		((Control)cmbYear2).Size = size;
		((Control)CmbYear).TabIndex = 3;
		CmbYear.Text = "1964";
		((Control)Panel1).Controls.Add((Control)(object)BtnImport);
		((Control)Panel1).Controls.Add((Control)(object)Label20);
		((Control)Panel1).Controls.Add((Control)(object)PictureBox1);
		((Control)Panel1).Controls.Add((Control)(object)Label19);
		((Control)Panel1).Dock = (DockStyle)1;
		Panel panel = Panel1;
		location = new Point(0, 0);
		((Control)panel).Location = location;
		((Control)Panel1).Name = "Panel1";
		Panel panel2 = Panel1;
		size = new Size(930, 64);
		((Control)panel2).Size = size;
		((Control)Panel1).TabIndex = 2;
		Label20.AutoSize = true;
		((Control)Label20).BackColor = Color.Transparent;
		((Control)Label20).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)Label20).ForeColor = Color.White;
		Label label37 = Label20;
		location = new Point(76, 31);
		((Control)label37).Location = location;
		((Control)Label20).Name = "Label20";
		Label label38 = Label20;
		size = new Size(270, 15);
		((Control)label38).Size = size;
		((Control)Label20).TabIndex = 2;
		Label20.Text = "Stored Client Details & Horary Details in Database";
		((Control)PictureBox1).BackColor = Color.Transparent;
		PictureBox1.Image = (Image)componentResourceManager.GetObject("PictureBox1.Image");
		PictureBox pictureBox = PictureBox1;
		location = new Point(12, 6);
		((Control)pictureBox).Location = location;
		((Control)PictureBox1).Name = "PictureBox1";
		PictureBox pictureBox2 = PictureBox1;
		size = new Size(50, 53);
		((Control)pictureBox2).Size = size;
		PictureBox1.SizeMode = (PictureBoxSizeMode)3;
		PictureBox1.TabIndex = 1;
		PictureBox1.TabStop = false;
		Label19.AutoSize = true;
		((Control)Label19).BackColor = Color.Transparent;
		((Control)Label19).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label19).ForeColor = Color.White;
		Label label39 = Label19;
		location = new Point(76, 7);
		((Control)label39).Location = location;
		((Control)Label19).Name = "Label19";
		Label label40 = Label19;
		size = new Size(199, 20);
		((Control)label40).Size = size;
		((Control)Label19).TabIndex = 0;
		Label19.Text = "Stored Horoscope Data";
		Button btnImport = BtnImport;
		location = new Point(753, 28);
		((Control)btnImport).Location = location;
		((Control)BtnImport).Name = "BtnImport";
		Button btnImport2 = BtnImport;
		size = new Size(75, 23);
		((Control)btnImport2).Size = size;
		((Control)BtnImport).TabIndex = 3;
		((ButtonBase)BtnImport).Text = "Import";
		((ButtonBase)BtnImport).UseVisualStyleBackColor = true;
		((FileDialog)OpenFileDialog1).FileName = "OpenFileDialog1";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = SystemColors.Control;
		size = new Size(930, 619);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Control)this).Controls.Add((Control)(object)Button4);
		((Control)this).Controls.Add((Control)(object)GroupBox3);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Form)this).FormBorderStyle = (FormBorderStyle)5;
		((Control)this).Name = "Clients";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = " Client Details";
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((Control)Panel1).ResumeLayout(false);
		((Control)Panel1).PerformLayout();
		((ISupportInitialize)PictureBox1).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void Clients_Load(object sender, EventArgs e)
	{
		ComboBox1.Text = "Birth";
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		load1();
		DataGridView1.AutoResizeColumn(6);
	}

	private void load1()
	{
		//IL_0660: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Expected O, but got Unknown
		//IL_0668: Expected O, but got Unknown
		//IL_0675: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected O, but got Unknown
		string text = "SELECT * FROM `BirthChart` WHERE `Name` LIKE '%" + TextBox3.Text + "%' AND `Chart` LIKE '%" + ComboBox1.Text + "%';";
		DataGridView1.Rows.Clear();
		checked
		{
			try
			{
				string text2 = "Data Source=filesplaces.sqlite3";
				dataAdapter = new SQLiteDataAdapter(text, text2);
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

	private void load2()
	{
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0342: Expected O, but got Unknown
		//IL_0344: Expected O, but got Unknown
		//IL_0351: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected O, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected O, but got Unknown
		DataGridView1.Rows.Clear();
		string text = "SELECT * FROM `249Horary` WHERE `Name` LIKE '%" + TextBox3.Text + "%'";
		checked
		{
			try
			{
				string text2 = "Data Source=filesplaces.sqlite3";
				dataAdapter = new SQLiteDataAdapter(text, text2);
				SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
				DataTable dataTable = new DataTable();
				((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
				int count = dataTable.Rows.Count;
				int num = count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						DataGridView1.Rows.Add(new object[21]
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
							RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][20])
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
		}
	}

	private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView1.CurrentCell.RowIndex;
		txtName.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[0].Value));
		ComboBox4.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[1].Value));
		cmbday.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[2].Value));
		cmbMonth.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[3].Value));
		CmbYear.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[4].Value));
		cmbHH.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[5].Value));
		cmbMM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[6].Value));
		cmbSS.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[7].Value));
		TextBox1.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[8].Value));
		cmbLatDeg.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[9].Value));
		cmbLatMin.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[10].Value));
		cmbLatSec.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[11].Value));
		cmbLatNS.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[12].Value));
		cmbLonDeg.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[13].Value));
		cmbLonMin.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[14].Value));
		cmbLonSec.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[15].Value));
		cmbLonEW.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[16].Value));
		cmbTzPM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[17].Value));
		cmbTzHH.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[18].Value));
		cmbTzMM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[19].Value));
		cmbTcPM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[20].Value));
		cmbTcHH.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[21].Value));
		cmbTcMM.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[22].Value));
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
		ComboBox2.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[41].Value));
		TextBox4.Text = Convert.ToString(RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[43].Value));
	}

	private void DataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		ComboBox4.Text = "";
		cmbTcHH.Text = "";
		cmbTcMM.Text = "";
		cmbTcPM.Text = "";
		txtDayCur.Text = "";
		txtMonthCur.Text = "";
		txtYearCur.Text = "";
		txtHHCur.Text = "";
		txtMMCur.Text = "";
		txtSSCur.Text = "";
		txtLatDDCur.Text = "";
		txtLatMMCur.Text = "";
		txtLatNSCur.Text = "";
		txtLonDDCur.Text = "";
		txtLonMMCur.Text = "";
		txtLonEWCur.Text = "";
		txtTZHHCur.Text = "";
		txtTZMMCur.Text = "";
		txtTZPMCur.Text = "";
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		MyProject.Forms.frmClientInput.txtName.Text = txtName.Text;
		MyProject.Forms.frmClientInput.cmbMF.Text = ComboBox4.Text;
		MyProject.Forms.frmClientInput.TxtBirthDay.Text = cmbday.Text;
		MyProject.Forms.frmClientInput.TxtBirthMonth.Text = cmbMonth.Text;
		MyProject.Forms.frmClientInput.TxtBirthYear.Text = CmbYear.Text;
		MyProject.Forms.frmClientInput.TxtBirthHour.Text = cmbHH.Text;
		MyProject.Forms.frmClientInput.TxtBirthMinute.Text = cmbMM.Text;
		MyProject.Forms.frmClientInput.TxtBirthSecond.Text = cmbSS.Text;
		MyProject.Forms.frmClientInput.TxtLatDeg.Text = cmbLatDeg.Text;
		MyProject.Forms.frmClientInput.TxtLatMin.Text = cmbLatMin.Text;
		MyProject.Forms.frmClientInput.TxtLatSec.Text = cmbLatSec.Text;
		MyProject.Forms.frmClientInput.TxtLatNS.Text = cmbLatNS.Text;
		MyProject.Forms.frmClientInput.TxtLonDeg.Text = cmbLonDeg.Text;
		MyProject.Forms.frmClientInput.TxtLonMin.Text = cmbLonMin.Text;
		MyProject.Forms.frmClientInput.TxtLonSec.Text = cmbLonSec.Text;
		MyProject.Forms.frmClientInput.TxtLonEW.Text = cmbLonEW.Text;
		MyProject.Forms.frmClientInput.TxtTzHH.Text = cmbTzHH.Text;
		MyProject.Forms.frmClientInput.TxtTzMM.Text = cmbTzMM.Text;
		MyProject.Forms.frmClientInput.TxtTzPM.Text = cmbTzPM.Text;
		MyProject.Forms.frmClientInput.TxtTcHH.Text = cmbTcHH.Text;
		MyProject.Forms.frmClientInput.TxtTcMM.Text = cmbTcMM.Text;
		MyProject.Forms.frmClientInput.TxtTcPM.Text = cmbTcPM.Text;
		MyProject.Forms.frmClientInput.txtDayCur.Text = txtDayCur.Text;
		MyProject.Forms.frmClientInput.txtMonthCur.Text = txtMonthCur.Text;
		MyProject.Forms.frmClientInput.txtYearCur.Text = txtYearCur.Text;
		MyProject.Forms.frmClientInput.txtHHCur.Text = txtHHCur.Text;
		MyProject.Forms.frmClientInput.txtMMCur.Text = txtMMCur.Text;
		MyProject.Forms.frmClientInput.txtSSCur.Text = txtSSCur.Text;
		MyProject.Forms.frmClientInput.txtLatDDCur.Text = txtLatDDCur.Text;
		MyProject.Forms.frmClientInput.txtLatMMCur.Text = txtLatMMCur.Text;
		MyProject.Forms.frmClientInput.txtLatNSCur.Text = txtLatNSCur.Text;
		MyProject.Forms.frmClientInput.txtLonDDCur.Text = txtLonDDCur.Text;
		MyProject.Forms.frmClientInput.txtLonMMCur.Text = txtLonMMCur.Text;
		MyProject.Forms.frmClientInput.txtLonEWCur.Text = txtLonEWCur.Text;
		MyProject.Forms.frmClientInput.txtTZHHCur.Text = txtTZHHCur.Text;
		MyProject.Forms.frmClientInput.txtTZMMCur.Text = txtTZMMCur.Text;
		MyProject.Forms.frmClientInput.txtTZPMCur.Text = txtTZPMCur.Text;
		string[] array = Strings.Split(TextBox1.Text, ",", -1, (CompareMethod)0);
		string text = "";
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
				text = text + array[num2] + ",";
				if (array.Length - 1 < 1)
				{
					text += ",,";
				}
				num2++;
			}
			MyProject.Forms.frmClientInput.TxtBirthPlace.Text = text;
			GlobalVariables.Comments_Store = TextBox2.Text;
			MyProject.Forms.frmClientInput.CmbHorNo.Text = ComboBox2.Text;
			ComboBox1.Text = TextBox4.Text;
			((Form)this).Close();
		}
	}

	private void Button4_Click(object sender, EventArgs e)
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

	private void Button2_Click_1(object sender, EventArgs e)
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

	private void Panel1_Paint(object sender, PaintEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		Control val = (Control)sender;
		Rectangle rectangle = new Rectangle(0, 0, val.Width, val.Height);
		Brush val2 = (Brush)new LinearGradientBrush(rectangle, Color.SteelBlue, Color.White, (LinearGradientMode)0);
		e.Graphics.FillRectangle(val2, rectangle);
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		((FileDialog)OpenFileDialog1).Filter = "All Files (*.*)|*.*| Excel |*.xlsx | Xls file |*.xls |Csv |*.csv";
		if ((int)((CommonDialog)OpenFileDialog1).ShowDialog() == 1)
		{
			filename = ((FileDialog)OpenFileDialog1).FileName;
			TextBox1.Text = filename;
			LoadDataToSql();
		}
	}

	private void LoadDataToSql()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_0a78: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		OleDbDataAdapter val = new OleDbDataAdapter();
		OleDbConnection val2 = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + filename + ";Extended Properties=Excel 12.0;");
		val = new OleDbDataAdapter("select * from [sheet1$]", val2);
		DataTable dataTable = new DataTable();
		((DbDataAdapter)(object)val).Fill(dataTable);
		foreach (DataRow row in dataTable.Rows)
		{
			SQLiteConnection val3 = new SQLiteConnection();
			val3.ConnectionString = "Data Source=filesplaces.sqlite3;";
			try
			{
				val3.Open();
				SQLiteCommand val4 = val3.CreateCommand();
				val4.CommandText = "INSERT INTO `BirthChart`(`Name`,`Sex`,`Day`,`Month`,`Year`,`HH`,`MM`,`SS`,`Location`,`LatDD`,`LatMM`,`LatSS`,`LatNS`,`LonDD`,`LonMM`,`LonSS`,`LonEW`,`TZPM`,`TZHH`,`TZMM`,`TCPM`,`TCHH`,`TCMM`,`RPDay`,`RPMonth`,`RPYear`,`RPHH`,`RPMM`,`RPSS`,`RPLatDD`,`RPLatMM`,`RPLatSS`,`RPLatNS`,`RPLonDD`,`RPLonMM`,`RPLonSS`,`RPLonEW`, `RPTzPM`,`RPtzHH`,`RPtzMM`,`Remarks`,`HorNo`,`Chart`) VALUES (@Name,@Sex,@Day,@Month,@Year,@HH,@MM,@SS,@Location,@LatDD,@LatMM,@LatSS,@LatNS,@LonDD,@LonMM,@LonSS,@LonEW,@TZPM,@TZHH,@TZMM,@TCPM,@TCHH,@TCMM,@RPDay,@RPMonth,@RPYear,@RPHH,@RPMM,@RPSS,@RPLatDD,@RPLatMM,@RPLatSS,@RPLatNS,@RPLonDD,@RPLonMM,@RPLonSS,@RPLonEW,@RPTzPM,@RPtzHH,@RPtzMM,@Remarks,@HorNo,@Chart);";
				val4.Parameters.Add("@name", DbType.AnsiStringFixedLength, 30);
				val4.Parameters.Add("@Sex", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@Day", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@Month", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@Year", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@HH", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@MM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@SS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@Location", DbType.AnsiStringFixedLength, 40);
				val4.Parameters.Add("@LatDD", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LatMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LatSS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LatNS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LonDD", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LonMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LonSS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@LonEW", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@TZHH", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@TZMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@TZPM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@TCHH", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@TCMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@TCPM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPDay", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPMonth", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPYear", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPHH", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPSS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLatDD", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLatMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLatSS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLatNS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLonDD", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLonMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLonSS", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPLonEW", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPTZHH", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPTZMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPTZPM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPTCHH", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPTCMM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@RPTCPM", DbType.AnsiStringFixedLength, 5);
				val4.Parameters.Add("@Remarks", DbType.AnsiStringFixedLength, 100);
				val4.Parameters.Add("@HorNo", DbType.AnsiStringFixedLength, 100);
				val4.Parameters.Add("@Chart", DbType.AnsiStringFixedLength, 5);
				val4.Parameters["@Name"].Value = row[0].ToString();
				val4.Parameters["@Sex"].Value = row[1].ToString();
				val4.Parameters["@Day"].Value = row[2].ToString();
				val4.Parameters["@Month"].Value = row[3].ToString();
				val4.Parameters["@Year"].Value = row[4].ToString();
				val4.Parameters["@HH"].Value = row[5].ToString();
				val4.Parameters["@MM"].Value = row[6].ToString();
				val4.Parameters["@SS"].Value = row[7].ToString();
				val4.Parameters["@Location"].Value = row[8].ToString();
				val4.Parameters["@LatDD"].Value = row[9].ToString();
				val4.Parameters["@LatMM"].Value = row[10].ToString();
				val4.Parameters["@LatSS"].Value = row[11].ToString();
				val4.Parameters["@LatNS"].Value = row[12].ToString();
				val4.Parameters["@LonDD"].Value = row[13].ToString();
				val4.Parameters["@LonMM"].Value = row[14].ToString();
				val4.Parameters["@LonSS"].Value = row[15].ToString();
				val4.Parameters["@LonEW"].Value = row[16].ToString();
				val4.Parameters["@TZPM"].Value = row[17].ToString();
				val4.Parameters["@TZHH"].Value = row[18].ToString();
				val4.Parameters["@TZMM"].Value = row[19].ToString();
				val4.Parameters["@TCPM"].Value = row[20].ToString();
				val4.Parameters["@TCHH"].Value = row[21].ToString();
				val4.Parameters["@TCMM"].Value = row[22].ToString();
				val4.Parameters["@RPDay"].Value = row[23].ToString();
				val4.Parameters["@RPMonth"].Value = row[24].ToString();
				val4.Parameters["@RPYear"].Value = row[25].ToString();
				val4.Parameters["@RPHH"].Value = row[26].ToString();
				val4.Parameters["@RPMM"].Value = row[27].ToString();
				val4.Parameters["@RPSS"].Value = row[28].ToString();
				val4.Parameters["@RPLatDD"].Value = row[29].ToString();
				val4.Parameters["@RPLatMM"].Value = row[30].ToString();
				val4.Parameters["@RPLatSS"].Value = row[31].ToString();
				val4.Parameters["@RPLatNS"].Value = row[32].ToString();
				val4.Parameters["@RPLonDD"].Value = row[33].ToString();
				val4.Parameters["@RPLonMM"].Value = row[34].ToString();
				val4.Parameters["@RPLonSS"].Value = row[35].ToString();
				val4.Parameters["@RPLonEW"].Value = row[36].ToString();
				val4.Parameters["@RPTZPM"].Value = row[37].ToString();
				val4.Parameters["@RPTZHH"].Value = row[38].ToString();
				val4.Parameters["@RPTZMM"].Value = row[39].ToString();
				val4.Parameters["@HorNo"].Value = row[40].ToString();
				val4.Parameters["@Remarks"].Value = row[41].ToString();
				val4.Parameters["@Chart"].Value = row[42].ToString();
				val4.ExecuteNonQuery();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				Interaction.MsgBox((object)ex2.Message, (MsgBoxStyle)0, (object)null);
				ProjectData.ClearProjectError();
			}
			finally
			{
				val3.Close();
			}
		}
	}

	private object saveData(string sql)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		SQLiteConnection val = new SQLiteConnection();
		val.ConnectionString = "Data Source=filesplaces.sqlite3;";
		SQLiteCommand val2 = val.CreateCommand();
		bool flag = default(bool);
		try
		{
			val.Open();
			val2 = new SQLiteCommand();
			SQLiteCommand val3 = val2;
			val3.Connection = val;
			val3.CommandText = sql;
			flag = val3.ExecuteNonQuery() != 0;
			val3 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			Interaction.MsgBox((object)ex2.Message, (MsgBoxStyle)0, (object)null);
			ProjectData.ClearProjectError();
		}
		finally
		{
			val.Close();
		}
		return flag;
	}
}
