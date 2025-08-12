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
public class frmLocationSearchMarriageMatching : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("ComboBox3")]
	private ComboBox _ComboBox3;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	[AccessedThroughProperty("cmbTzMM")]
	private ComboBox _cmbTzMM;

	[AccessedThroughProperty("cmbTzHH")]
	private ComboBox _cmbTzHH;

	[AccessedThroughProperty("cmbTzPM")]
	private ComboBox _cmbTzPM;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("BirthPlaceCur")]
	private ComboBox _BirthPlaceCur;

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

	[AccessedThroughProperty("cmbLatMin")]
	private ComboBox _cmbLatMin;

	[AccessedThroughProperty("cmbLatDeg")]
	private ComboBox _cmbLatDeg;

	[AccessedThroughProperty("cmbLatNS")]
	private ComboBox _cmbLatNS;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("ComboBox5")]
	private ComboBox _ComboBox5;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("ComboBox7")]
	private ComboBox _ComboBox7;

	[AccessedThroughProperty("ComboBox19")]
	private ComboBox _ComboBox19;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("ComboBox18")]
	private ComboBox _ComboBox18;

	[AccessedThroughProperty("ComboBox9")]
	private ComboBox _ComboBox9;

	[AccessedThroughProperty("ComboBox17")]
	private ComboBox _ComboBox17;

	[AccessedThroughProperty("ComboBox10")]
	private ComboBox _ComboBox10;

	[AccessedThroughProperty("ComboBox16")]
	private ComboBox _ComboBox16;

	[AccessedThroughProperty("ComboBox11")]
	private ComboBox _ComboBox11;

	[AccessedThroughProperty("ComboBox15")]
	private ComboBox _ComboBox15;

	[AccessedThroughProperty("ComboBox12")]
	private ComboBox _ComboBox12;

	[AccessedThroughProperty("ComboBox14")]
	private ComboBox _ComboBox14;

	[AccessedThroughProperty("ComboBox13")]
	private ComboBox _ComboBox13;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("ComboBox6")]
	private ComboBox _ComboBox6;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	private SQLiteDataAdapter dataAdapter;

	[AccessedThroughProperty("bsData")]
	private BindingSource _bsData;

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

	internal virtual ComboBox ComboBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox3 = value;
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

	internal virtual ComboBox BirthPlaceCur
	{
		[DebuggerNonUserCode]
		get
		{
			return _BirthPlaceCur;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BirthPlaceCur = value;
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

	internal virtual ComboBox ComboBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = ComboBox5_SelectedIndexChanged;
			if (_ComboBox5 != null)
			{
				_ComboBox5.SelectedIndexChanged -= eventHandler;
			}
			_ComboBox5 = value;
			if (_ComboBox5 != null)
			{
				_ComboBox5.SelectedIndexChanged += eventHandler;
			}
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
			EventHandler eventHandler = Button5_Click;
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

	internal virtual ComboBox ComboBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox19 = value;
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

	internal virtual ComboBox ComboBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox18 = value;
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

	internal virtual ComboBox ComboBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox17 = value;
		}
	}

	internal virtual ComboBox ComboBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox10 = value;
		}
	}

	internal virtual ComboBox ComboBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox16 = value;
		}
	}

	internal virtual ComboBox ComboBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox11 = value;
		}
	}

	internal virtual ComboBox ComboBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox15 = value;
		}
	}

	internal virtual ComboBox ComboBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox12 = value;
		}
	}

	internal virtual ComboBox ComboBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox14 = value;
		}
	}

	internal virtual ComboBox ComboBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox13 = value;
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

	internal virtual ComboBox ComboBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = ComboBox6_SelectedIndexChanged;
			if (_ComboBox6 != null)
			{
				_ComboBox6.SelectedIndexChanged -= eventHandler;
			}
			_ComboBox6 = value;
			if (_ComboBox6 != null)
			{
				_ComboBox6.SelectedIndexChanged += eventHandler;
			}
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
			EventHandler eventHandler = ComboBox1_SelectedIndexChanged;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged -= eventHandler;
			}
			_ComboBox1 = value;
			if (_ComboBox1 != null)
			{
				_ComboBox1.SelectedIndexChanged += eventHandler;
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

	public frmLocationSearchMarriageMatching()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		dataAdapter = new SQLiteDataAdapter();
		bsData = new BindingSource();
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
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Expected O, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected O, but got Unknown
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Expected O, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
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
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Expected O, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Expected O, but got Unknown
		//IL_0248: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Expected O, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected O, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Expected O, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected O, but got Unknown
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected O, but got Unknown
		//IL_0290: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Expected O, but got Unknown
		//IL_029c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a6: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected O, but got Unknown
		//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Expected O, but got Unknown
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a9: Expected O, but got Unknown
		//IL_0657: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Expected O, but got Unknown
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0726: Expected O, but got Unknown
		//IL_07e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Expected O, but got Unknown
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ce: Expected O, but got Unknown
		//IL_0a28: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a32: Expected O, but got Unknown
		//IL_0aed: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af7: Expected O, but got Unknown
		//IL_0bb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbd: Expected O, but got Unknown
		//IL_0c78: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c82: Expected O, but got Unknown
		//IL_0d3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d48: Expected O, but got Unknown
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Expected O, but got Unknown
		//IL_0ef2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Expected O, but got Unknown
		//IL_0fb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc1: Expected O, but got Unknown
		//IL_107c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1086: Expected O, but got Unknown
		//IL_12fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_1308: Expected O, but got Unknown
		//IL_1de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dea: Expected O, but got Unknown
		//IL_1e8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e97: Expected O, but got Unknown
		//IL_1f4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f55: Expected O, but got Unknown
		//IL_200a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2014: Expected O, but got Unknown
		//IL_20c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_20d2: Expected O, but got Unknown
		//IL_2187: Unknown result type (might be due to invalid IL or missing references)
		//IL_2191: Expected O, but got Unknown
		//IL_2261: Unknown result type (might be due to invalid IL or missing references)
		//IL_226b: Expected O, but got Unknown
		//IL_2349: Unknown result type (might be due to invalid IL or missing references)
		//IL_2353: Expected O, but got Unknown
		//IL_23f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_2400: Expected O, but got Unknown
		//IL_24a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_24b0: Expected O, but got Unknown
		//IL_2564: Unknown result type (might be due to invalid IL or missing references)
		//IL_256e: Expected O, but got Unknown
		//IL_2623: Unknown result type (might be due to invalid IL or missing references)
		//IL_262d: Expected O, but got Unknown
		//IL_26e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_26ec: Expected O, but got Unknown
		//IL_2979: Unknown result type (might be due to invalid IL or missing references)
		//IL_2983: Expected O, but got Unknown
		//IL_2a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_2a14: Expected O, but got Unknown
		//IL_344a: Unknown result type (might be due to invalid IL or missing references)
		//IL_3454: Expected O, but got Unknown
		//IL_34eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_34f5: Expected O, but got Unknown
		//IL_357f: Unknown result type (might be due to invalid IL or missing references)
		//IL_3589: Expected O, but got Unknown
		//IL_35fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_3608: Expected O, but got Unknown
		//IL_37ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_37f6: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		GroupBox2 = new GroupBox();
		Button6 = new Button();
		ComboBox3 = new ComboBox();
		ComboBox2 = new ComboBox();
		cmbTzMM = new ComboBox();
		cmbTzHH = new ComboBox();
		cmbTzPM = new ComboBox();
		Button2 = new Button();
		BirthPlaceCur = new ComboBox();
		cmbLonSec = new ComboBox();
		cmbLatSec = new ComboBox();
		cmbLonEW = new ComboBox();
		cmbLonMin = new ComboBox();
		cmbLonDeg = new ComboBox();
		cmbLatMin = new ComboBox();
		cmbLatDeg = new ComboBox();
		cmbLatNS = new ComboBox();
		GroupBox1 = new GroupBox();
		ComboBox5 = new ComboBox();
		Button5 = new Button();
		ComboBox7 = new ComboBox();
		ComboBox19 = new ComboBox();
		ComboBox8 = new ComboBox();
		ComboBox18 = new ComboBox();
		ComboBox9 = new ComboBox();
		ComboBox17 = new ComboBox();
		ComboBox10 = new ComboBox();
		ComboBox16 = new ComboBox();
		ComboBox11 = new ComboBox();
		ComboBox15 = new ComboBox();
		ComboBox12 = new ComboBox();
		ComboBox14 = new ComboBox();
		ComboBox13 = new ComboBox();
		Button4 = new Button();
		Button3 = new Button();
		Button1 = new Button();
		Label6 = new Label();
		ComboBox6 = new ComboBox();
		Label4 = new Label();
		Label1 = new Label();
		ComboBox4 = new ComboBox();
		ComboBox1 = new ComboBox();
		DataGridView1 = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		((Control)GroupBox2).SuspendLayout();
		((Control)GroupBox1).SuspendLayout();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)GroupBox2).Controls.Add((Control)(object)Button6);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox3);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox2);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbTzMM);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbTzHH);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbTzPM);
		((Control)GroupBox2).Controls.Add((Control)(object)Button2);
		((Control)GroupBox2).Controls.Add((Control)(object)BirthPlaceCur);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLonSec);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLatSec);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLonEW);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLonMin);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLonDeg);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLatMin);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLatDeg);
		((Control)GroupBox2).Controls.Add((Control)(object)cmbLatNS);
		GroupBox2.FlatStyle = (FlatStyle)0;
		GroupBox groupBox = GroupBox2;
		Point location = new Point(23, 301);
		((Control)groupBox).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox2 = GroupBox2;
		Size size = new Size(915, 54);
		((Control)groupBox2).Size = size;
		((Control)GroupBox2).TabIndex = 21;
		GroupBox2.TabStop = false;
		GroupBox2.Text = "Select Location";
		((ButtonBase)Button6).BackColor = Color.FromArgb(255, 192, 192);
		((ButtonBase)Button6).FlatStyle = (FlatStyle)0;
		Button button = Button6;
		location = new Point(826, 19);
		((Control)button).Location = location;
		((Control)Button6).Name = "Button6";
		Button button2 = Button6;
		size = new Size(83, 23);
		((Control)button2).Size = size;
		((Control)Button6).TabIndex = 15;
		((ButtonBase)Button6).Text = "Apply Girl Chart";
		((ButtonBase)Button6).UseVisualStyleBackColor = false;
		ComboBox3.BackColor = Color.White;
		((Control)ComboBox3).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox3.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox3).FormattingEnabled = true;
		ComboBox comboBox = ComboBox3;
		location = new Point(320, 18);
		((Control)comboBox).Location = location;
		((Control)ComboBox3).Name = "ComboBox3";
		ComboBox comboBox2 = ComboBox3;
		size = new Size(99, 24);
		((Control)comboBox2).Size = size;
		((Control)ComboBox3).TabIndex = 3;
		ComboBox3.Text = "India";
		ComboBox2.BackColor = Color.White;
		((Control)ComboBox2).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox2.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox2).FormattingEnabled = true;
		ComboBox comboBox3 = ComboBox2;
		location = new Point(207, 18);
		((Control)comboBox3).Location = location;
		((Control)ComboBox2).Name = "ComboBox2";
		ComboBox comboBox4 = ComboBox2;
		size = new Size(99, 24);
		((Control)comboBox4).Size = size;
		((Control)ComboBox2).TabIndex = 2;
		ComboBox2.Text = "Tamil Nadu";
		cmbTzMM.BackColor = Color.White;
		cmbTzMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzMM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzMM.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbTzMM).FormattingEnabled = true;
		ComboBox obj = cmbTzMM;
		location = new Point(706, 19);
		((Control)obj).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj2 = cmbTzMM;
		size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)cmbTzMM).TabIndex = 14;
		cmbTzMM.Text = "30";
		cmbTzHH.BackColor = Color.White;
		cmbTzHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbTzHH).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzHH.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbTzHH).FormattingEnabled = true;
		ComboBox obj3 = cmbTzHH;
		location = new Point(682, 19);
		((Control)obj3).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj4 = cmbTzHH;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbTzHH).TabIndex = 13;
		cmbTzHH.Text = "05";
		cmbTzPM.BackColor = Color.White;
		cmbTzPM.DropDownHeight = 50;
		cmbTzPM.DropDownStyle = (ComboBoxStyle)0;
		cmbTzPM.DropDownWidth = 35;
		((Control)cmbTzPM).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbTzPM.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbTzPM).FormattingEnabled = true;
		cmbTzPM.IntegralHeight = false;
		ComboBox obj5 = cmbTzPM;
		location = new Point(649, 19);
		((Control)obj5).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj6 = cmbTzPM;
		size = new Size(34, 22);
		((Control)obj6).Size = size;
		((Control)cmbTzPM).TabIndex = 12;
		cmbTzPM.Text = "+";
		((ButtonBase)Button2).BackColor = Color.FromArgb(192, 255, 192);
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		Button button3 = Button2;
		location = new Point(743, 19);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(77, 23);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 0;
		((ButtonBase)Button2).Text = "Apply Boy Chart";
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		BirthPlaceCur.BackColor = Color.White;
		((Control)BirthPlaceCur).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		BirthPlaceCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)BirthPlaceCur).FormattingEnabled = true;
		ComboBox birthPlaceCur = BirthPlaceCur;
		location = new Point(23, 18);
		((Control)birthPlaceCur).Location = location;
		((Control)BirthPlaceCur).Name = "BirthPlaceCur";
		ComboBox birthPlaceCur2 = BirthPlaceCur;
		size = new Size(178, 24);
		((Control)birthPlaceCur2).Size = size;
		((Control)BirthPlaceCur).TabIndex = 1;
		BirthPlaceCur.Text = "Bodinayakkanur";
		cmbLonSec.BackColor = Color.White;
		cmbLonSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonSec.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj7 = cmbLonSec;
		location = new Point(597, 19);
		((Control)obj7).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj8 = cmbLonSec;
		size = new Size(25, 22);
		((Control)obj8).Size = size;
		((Control)cmbLonSec).TabIndex = 10;
		cmbLonSec.Text = "00";
		cmbLatSec.BackColor = Color.White;
		cmbLatSec.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatSec.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj9 = cmbLatSec;
		location = new Point(489, 19);
		((Control)obj9).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj10 = cmbLatSec;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)cmbLatSec).TabIndex = 6;
		cmbLatSec.Text = "00";
		cmbLonEW.BackColor = Color.White;
		cmbLonEW.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonEW.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj11 = cmbLonEW;
		location = new Point(621, 19);
		((Control)obj11).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj12 = cmbLonEW;
		size = new Size(22, 22);
		((Control)obj12).Size = size;
		((Control)cmbLonEW).TabIndex = 11;
		cmbLonEW.Text = "E";
		cmbLonMin.BackColor = Color.White;
		cmbLonMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonMin.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj13 = cmbLonMin;
		location = new Point(573, 19);
		((Control)obj13).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj14 = cmbLonMin;
		size = new Size(25, 22);
		((Control)obj14).Size = size;
		((Control)cmbLonMin).TabIndex = 9;
		cmbLonMin.Text = "21";
		cmbLonDeg.BackColor = Color.White;
		cmbLonDeg.DropDownHeight = 50;
		cmbLonDeg.DropDownStyle = (ComboBoxStyle)0;
		cmbLonDeg.DropDownWidth = 35;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLonDeg.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		cmbLonDeg.IntegralHeight = false;
		ComboBox obj15 = cmbLonDeg;
		location = new Point(540, 19);
		((Control)obj15).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj16 = cmbLonDeg;
		size = new Size(34, 22);
		((Control)obj16).Size = size;
		((Control)cmbLonDeg).TabIndex = 8;
		cmbLonDeg.Text = "77";
		cmbLatMin.BackColor = Color.White;
		cmbLatMin.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatMin.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj17 = cmbLatMin;
		location = new Point(465, 19);
		((Control)obj17).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj18 = cmbLatMin;
		size = new Size(25, 22);
		((Control)obj18).Size = size;
		((Control)cmbLatMin).TabIndex = 5;
		cmbLatMin.Text = "01";
		cmbLatDeg.BackColor = Color.White;
		cmbLatDeg.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatDeg.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj19 = cmbLatDeg;
		location = new Point(441, 19);
		((Control)obj19).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj20 = cmbLatDeg;
		size = new Size(25, 22);
		((Control)obj20).Size = size;
		((Control)cmbLatDeg).TabIndex = 4;
		cmbLatDeg.Text = "10";
		cmbLatNS.BackColor = Color.White;
		cmbLatNS.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbLatNS.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj21 = cmbLatNS;
		location = new Point(513, 19);
		((Control)obj21).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj22 = cmbLatNS;
		size = new Size(22, 22);
		((Control)obj22).Size = size;
		((Control)cmbLatNS).TabIndex = 7;
		cmbLatNS.Text = "N";
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox5);
		((Control)GroupBox1).Controls.Add((Control)(object)Button5);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox7);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox19);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox8);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox18);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox9);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox17);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox10);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox16);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox11);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox15);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox12);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox14);
		((Control)GroupBox1).Controls.Add((Control)(object)ComboBox13);
		GroupBox1.FlatStyle = (FlatStyle)0;
		GroupBox groupBox3 = GroupBox1;
		location = new Point(23, 358);
		((Control)groupBox3).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox4 = GroupBox1;
		size = new Size(915, 58);
		((Control)groupBox4).Size = size;
		((Control)GroupBox1).TabIndex = 22;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Add New Location";
		((Control)ComboBox5).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox5.ForeColor = Color.Red;
		((ListControl)ComboBox5).FormattingEnabled = true;
		ComboBox5.Items.AddRange(new object[218]
		{
			"INDIA", "Afghanistan", "Albania", "Algeria", "American Samoa", "Andorra", "Angola", "Anguilla", "Antigua and Barbuda", "Argentina",
			"Armenia", "Aruba", "Australia", "Austria", "Azerbaijan", "Bahamas", "Bahrain", "Barbados", "Belarus", "Belgium",
			"Belize", "Benin", "Bermuda", "Bhutan", "Bolivia", "Bosnia and Herzegovina", "Botswana", "British Virgin Islands", "Brunei", "Bulgaria",
			"Burkina Faso", "Burundi", "Cambodia", "cameroon", "Canada", "Cape Verde", "Cayman Islands", "Central African Republic", "Chad", "Chile",
			"China", "Colombia", "Comoros", "Costa Rica", "Croatia", "Cuba", "Cyprus", "Czech Republic", "Democratic Republic of the Congo", "Denmark",
			"Djibouti", "Dominica", "Dominican Republic", "Ecuador", "Egypt", "El Salvador", "Equatorial Guinea", "Eritrea", "Estonia", "Ethiopia",
			"Falkland Islands", "Faroe Islands", "Fiji", "Finland", "France", "French Guiana", "French Polynesia", "Gabon", "Gambia", "Georgia",
			"Germany", "Ghana", "Gibraltar", "Greece", "Greenland", "Grenada", "Guadeloupe", "Guam", "Guatemala", "Guinea",
			"Guinea-Bissau", "Guyana", "Haiti", "Honduras", "Hong Kong", "Hungary", "Iceland", "Indonesia", "Iran", "Iraq",
			"Israel", "Italy", "Ivory Coast", "Jamaica", "Japan", "Jordan", "Kazakhstan", "Kenya", "Kiribati", "Kuwait",
			"Kyrgyzstan", "Laos", "Latvia", "Lebanon", "Lesotho", "Liberia", "Libya", "Liechtenstein", "Lithuania", "Luxembourg",
			"Macedonia", "Madagascar", "Malawi", "Malaysia", "Maldives", "Mali", "Malta", "Marshall Islands", "Martinique", "Mauritania",
			"Mauritius", "Mayotte", "Mexico", "Moldova", "Monaco", "Mongolia", "Montenegro", "Montserrat", "Morocco", "Mozambique",
			"Myanmar", "Myanmar -Burma", "Namibia", "Nepal", "Netherlands", "New Caledonia", "New Zealand", "Nicaragua", "Niger", "Nigeria",
			"Niue", "North Korea", "Northern Mariana Islands", "Norway", "Oman", "Pakistan", "Palau", "Palestine", "Panama", "Papua New Guinea",
			"Paraguay", "Peru", "Philippines", "Poland", "Portugal", "Puerto Rico", "Qatar", "Republic of the Congo", "Romania", "Russia",
			"Rwanda", "Réunion", "Saint Helena", "Saint Kitts and Nevis", "Saint Lucia", "Saint Pierre and Miquelon", "Saint Vincent and the Grenadines", "Samoa", "San Marino", "Saudi Arabia",
			"Senegal", "Serbia", "Seychelles", "Sierra Leone", "Singapore", "Slovakia", "Slovenia", "Solomon Islands", "Somalia", "South Africa",
			"South Korea", "Spain", "Sri Lanka", "Sudan", "Suriname", "Svalbard and Jan Mayen", "Swaziland", "Sweden", "Switzerland", "Syria",
			"São Tomé and Príncipe", "Taiwan", "Tajikistan", "Tanzania", "Thailand", "Togo", "Tonga", "Trinidad and Tobago", "Tunisia", "Turkey",
			"Turkmenistan", "Turks and Caicos Islands", "Tuvalu", "Uganda", "Ukraine", "United Arab Emirates", "United Kingdom", "United States", "Uruguay", "Uzbekistan",
			"Vanuatu", "Venezuela", "Vietnam", "Wallis and Futuna", "Western Sahara", "Yemen", "Zambia", "Zimbabwe"
		});
		ComboBox comboBox5 = ComboBox5;
		location = new Point(23, 20);
		((Control)comboBox5).Location = location;
		((Control)ComboBox5).Name = "ComboBox5";
		ComboBox comboBox6 = ComboBox5;
		size = new Size(99, 24);
		((Control)comboBox6).Size = size;
		((Control)ComboBox5).TabIndex = 0;
		ComboBox5.Text = "India";
		((ButtonBase)Button5).BackColor = Color.FromArgb(255, 192, 255);
		((ButtonBase)Button5).FlatStyle = (FlatStyle)0;
		Button button5 = Button5;
		location = new Point(798, 21);
		((Control)button5).Location = location;
		((Control)Button5).Name = "Button5";
		Button button6 = Button5;
		size = new Size(60, 23);
		((Control)button6).Size = size;
		((Control)Button5).TabIndex = 14;
		((ButtonBase)Button5).Text = "&New Add";
		((ButtonBase)Button5).UseVisualStyleBackColor = false;
		((Control)ComboBox7).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox7.ForeColor = Color.Red;
		((ListControl)ComboBox7).FormattingEnabled = true;
		ComboBox comboBox7 = ComboBox7;
		location = new Point(133, 20);
		((Control)comboBox7).Location = location;
		((Control)ComboBox7).Name = "ComboBox7";
		ComboBox comboBox8 = ComboBox7;
		size = new Size(99, 24);
		((Control)comboBox8).Size = size;
		((Control)ComboBox7).TabIndex = 1;
		ComboBox19.BackColor = Color.LavenderBlush;
		ComboBox19.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox19).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox19.ForeColor = Color.Red;
		((ListControl)ComboBox19).FormattingEnabled = true;
		ComboBox comboBox9 = ComboBox19;
		location = new Point(514, 21);
		((Control)comboBox9).Location = location;
		((Control)ComboBox19).Name = "ComboBox19";
		ComboBox comboBox10 = ComboBox19;
		size = new Size(22, 22);
		((Control)comboBox10).Size = size;
		((Control)ComboBox19).TabIndex = 6;
		ComboBox19.Text = "N";
		ComboBox8.BackColor = Color.LavenderBlush;
		ComboBox8.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox8).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox8.ForeColor = Color.Red;
		((ListControl)ComboBox8).FormattingEnabled = true;
		ComboBox comboBox11 = ComboBox8;
		location = new Point(707, 21);
		((Control)comboBox11).Location = location;
		((Control)ComboBox8).Name = "ComboBox8";
		ComboBox comboBox12 = ComboBox8;
		size = new Size(25, 22);
		((Control)comboBox12).Size = size;
		((Control)ComboBox8).TabIndex = 13;
		ComboBox8.Text = "30";
		ComboBox18.BackColor = Color.LavenderBlush;
		ComboBox18.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox18).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox18.ForeColor = Color.Red;
		((ListControl)ComboBox18).FormattingEnabled = true;
		ComboBox comboBox13 = ComboBox18;
		location = new Point(442, 21);
		((Control)comboBox13).Location = location;
		((Control)ComboBox18).Name = "ComboBox18";
		ComboBox comboBox14 = ComboBox18;
		size = new Size(25, 22);
		((Control)comboBox14).Size = size;
		((Control)ComboBox18).TabIndex = 3;
		ComboBox18.Text = "10";
		ComboBox9.BackColor = Color.LavenderBlush;
		ComboBox9.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox9).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox9.ForeColor = Color.Red;
		((ListControl)ComboBox9).FormattingEnabled = true;
		ComboBox comboBox15 = ComboBox9;
		location = new Point(683, 21);
		((Control)comboBox15).Location = location;
		((Control)ComboBox9).Name = "ComboBox9";
		ComboBox comboBox16 = ComboBox9;
		size = new Size(25, 22);
		((Control)comboBox16).Size = size;
		((Control)ComboBox9).TabIndex = 12;
		ComboBox9.Text = "05";
		ComboBox17.BackColor = Color.LavenderBlush;
		ComboBox17.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox17).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox17.ForeColor = Color.Red;
		((ListControl)ComboBox17).FormattingEnabled = true;
		ComboBox comboBox17 = ComboBox17;
		location = new Point(466, 21);
		((Control)comboBox17).Location = location;
		((Control)ComboBox17).Name = "ComboBox17";
		ComboBox comboBox18 = ComboBox17;
		size = new Size(25, 22);
		((Control)comboBox18).Size = size;
		((Control)ComboBox17).TabIndex = 4;
		ComboBox17.Text = "01";
		ComboBox10.BackColor = Color.LavenderBlush;
		ComboBox10.DropDownHeight = 50;
		ComboBox10.DropDownStyle = (ComboBoxStyle)0;
		ComboBox10.DropDownWidth = 35;
		((Control)ComboBox10).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox10.ForeColor = Color.Red;
		((ListControl)ComboBox10).FormattingEnabled = true;
		ComboBox10.IntegralHeight = false;
		ComboBox comboBox19 = ComboBox10;
		location = new Point(650, 21);
		((Control)comboBox19).Location = location;
		((Control)ComboBox10).Name = "ComboBox10";
		ComboBox comboBox20 = ComboBox10;
		size = new Size(34, 22);
		((Control)comboBox20).Size = size;
		((Control)ComboBox10).TabIndex = 11;
		ComboBox10.Text = "+";
		ComboBox16.BackColor = Color.LavenderBlush;
		ComboBox16.DropDownHeight = 50;
		ComboBox16.DropDownStyle = (ComboBoxStyle)0;
		ComboBox16.DropDownWidth = 35;
		((Control)ComboBox16).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox16.ForeColor = Color.Red;
		((ListControl)ComboBox16).FormattingEnabled = true;
		ComboBox16.IntegralHeight = false;
		ComboBox comboBox21 = ComboBox16;
		location = new Point(541, 21);
		((Control)comboBox21).Location = location;
		((Control)ComboBox16).Name = "ComboBox16";
		ComboBox comboBox22 = ComboBox16;
		size = new Size(34, 22);
		((Control)comboBox22).Size = size;
		((Control)ComboBox16).TabIndex = 7;
		ComboBox16.Text = "77";
		((Control)ComboBox11).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox11.ForeColor = Color.Red;
		((ListControl)ComboBox11).FormattingEnabled = true;
		ComboBox comboBox23 = ComboBox11;
		location = new Point(242, 20);
		((Control)comboBox23).Location = location;
		((Control)ComboBox11).Name = "ComboBox11";
		ComboBox comboBox24 = ComboBox11;
		size = new Size(178, 24);
		((Control)comboBox24).Size = size;
		((Control)ComboBox11).TabIndex = 2;
		ComboBox15.BackColor = Color.LavenderBlush;
		ComboBox15.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox15).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox15.ForeColor = Color.Red;
		((ListControl)ComboBox15).FormattingEnabled = true;
		ComboBox comboBox25 = ComboBox15;
		location = new Point(574, 21);
		((Control)comboBox25).Location = location;
		((Control)ComboBox15).Name = "ComboBox15";
		ComboBox comboBox26 = ComboBox15;
		size = new Size(25, 22);
		((Control)comboBox26).Size = size;
		((Control)ComboBox15).TabIndex = 8;
		ComboBox15.Text = "21";
		ComboBox12.BackColor = Color.LavenderBlush;
		ComboBox12.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox12).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox12.ForeColor = Color.Red;
		((ListControl)ComboBox12).FormattingEnabled = true;
		ComboBox comboBox27 = ComboBox12;
		location = new Point(598, 21);
		((Control)comboBox27).Location = location;
		((Control)ComboBox12).Name = "ComboBox12";
		ComboBox comboBox28 = ComboBox12;
		size = new Size(25, 22);
		((Control)comboBox28).Size = size;
		((Control)ComboBox12).TabIndex = 9;
		ComboBox12.Text = "00";
		ComboBox14.BackColor = Color.LavenderBlush;
		ComboBox14.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox14).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox14.ForeColor = Color.Red;
		((ListControl)ComboBox14).FormattingEnabled = true;
		ComboBox comboBox29 = ComboBox14;
		location = new Point(622, 21);
		((Control)comboBox29).Location = location;
		((Control)ComboBox14).Name = "ComboBox14";
		ComboBox comboBox30 = ComboBox14;
		size = new Size(22, 22);
		((Control)comboBox30).Size = size;
		((Control)ComboBox14).TabIndex = 10;
		ComboBox14.Text = "E";
		ComboBox13.BackColor = Color.LavenderBlush;
		ComboBox13.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox13).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		ComboBox13.ForeColor = Color.Red;
		((ListControl)ComboBox13).FormattingEnabled = true;
		ComboBox comboBox31 = ComboBox13;
		location = new Point(490, 21);
		((Control)comboBox31).Location = location;
		((Control)ComboBox13).Name = "ComboBox13";
		ComboBox comboBox32 = ComboBox13;
		size = new Size(25, 22);
		((Control)comboBox32).Size = size;
		((Control)ComboBox13).TabIndex = 5;
		ComboBox13.Text = "00";
		((ButtonBase)Button4).BackColor = Color.FromArgb(192, 255, 255);
		((ButtonBase)Button4).FlatStyle = (FlatStyle)0;
		Button button7 = Button4;
		location = new Point(670, 16);
		((Control)button7).Location = location;
		((Control)Button4).Name = "Button4";
		Button button8 = Button4;
		size = new Size(60, 23);
		((Control)button8).Size = size;
		((Control)Button4).TabIndex = 17;
		((ButtonBase)Button4).Text = "&Update";
		((ButtonBase)Button4).UseVisualStyleBackColor = false;
		((ButtonBase)Button3).BackColor = Color.FromArgb(255, 224, 192);
		((Control)Button3).Enabled = false;
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		Button button9 = Button3;
		location = new Point(754, 16);
		((Control)button9).Location = location;
		((Control)Button3).Name = "Button3";
		Button button10 = Button3;
		size = new Size(60, 23);
		((Control)button10).Size = size;
		((Control)Button3).TabIndex = 18;
		((ButtonBase)Button3).Text = "&Delete";
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		((ButtonBase)Button1).BackColor = Color.FromArgb(255, 255, 192);
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		Button button11 = Button1;
		location = new Point(585, 16);
		((Control)button11).Location = location;
		((Control)Button1).Name = "Button1";
		Button button12 = Button1;
		size = new Size(60, 23);
		((Control)button12).Size = size;
		((Control)Button1).TabIndex = 16;
		((ButtonBase)Button1).Text = "Find >>>";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		Label6.AutoSize = true;
		((Control)Label6).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label6).ForeColor = Color.Red;
		Label label = Label6;
		location = new Point(11, 21);
		((Control)label).Location = location;
		((Control)Label6).Name = "Label6";
		Label label2 = Label6;
		size = new Size(50, 13);
		((Control)label2).Size = size;
		((Control)Label6).TabIndex = 24;
		Label6.Text = "Country";
		((Control)ComboBox6).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ListControl)ComboBox6).FormattingEnabled = true;
		ComboBox6.Items.AddRange(new object[218]
		{
			"INDIA", "Afghanistan", "Albania", "Algeria", "American Samoa", "Andorra", "Angola", "Anguilla", "Antigua and Barbuda", "Argentina",
			"Armenia", "Aruba", "Australia", "Austria", "Azerbaijan", "Bahamas", "Bahrain", "Barbados", "Belarus", "Belgium",
			"Belize", "Benin", "Bermuda", "Bhutan", "Bolivia", "Bosnia and Herzegovina", "Botswana", "British Virgin Islands", "Brunei", "Bulgaria",
			"Burkina Faso", "Burundi", "Cambodia", "cameroon", "Canada", "Cape Verde", "Cayman Islands", "Central African Republic", "Chad", "Chile",
			"China", "Colombia", "Comoros", "Costa Rica", "Croatia", "Cuba", "Cyprus", "Czech Republic", "Democratic Republic of the Congo", "Denmark",
			"Djibouti", "Dominica", "Dominican Republic", "Ecuador", "Egypt", "El Salvador", "Equatorial Guinea", "Eritrea", "Estonia", "Ethiopia",
			"Falkland Islands", "Faroe Islands", "Fiji", "Finland", "France", "French Guiana", "French Polynesia", "Gabon", "Gambia", "Georgia",
			"Germany", "Ghana", "Gibraltar", "Greece", "Greenland", "Grenada", "Guadeloupe", "Guam", "Guatemala", "Guinea",
			"Guinea-Bissau", "Guyana", "Haiti", "Honduras", "Hong Kong", "Hungary", "Iceland", "Indonesia", "Iran", "Iraq",
			"Israel", "Italy", "Ivory Coast", "Jamaica", "Japan", "Jordan", "Kazakhstan", "Kenya", "Kiribati", "Kuwait",
			"Kyrgyzstan", "Laos", "Latvia", "Lebanon", "Lesotho", "Liberia", "Libya", "Liechtenstein", "Lithuania", "Luxembourg",
			"Macedonia", "Madagascar", "Malawi", "Malaysia", "Maldives", "Mali", "Malta", "Marshall Islands", "Martinique", "Mauritania",
			"Mauritius", "Mayotte", "Mexico", "Moldova", "Monaco", "Mongolia", "Montenegro", "Montserrat", "Morocco", "Mozambique",
			"Myanmar", "Myanmar -Burma", "Namibia", "Nepal", "Netherlands", "New Caledonia", "New Zealand", "Nicaragua", "Niger", "Nigeria",
			"Niue", "North Korea", "Northern Mariana Islands", "Norway", "Oman", "Pakistan", "Palau", "Palestine", "Panama", "Papua New Guinea",
			"Paraguay", "Peru", "Philippines", "Poland", "Portugal", "Puerto Rico", "Qatar", "Republic of the Congo", "Romania", "Russia",
			"Rwanda", "Réunion", "Saint Helena", "Saint Kitts and Nevis", "Saint Lucia", "Saint Pierre and Miquelon", "Saint Vincent and the Grenadines", "Samoa", "San Marino", "Saudi Arabia",
			"Senegal", "Serbia", "Seychelles", "Sierra Leone", "Singapore", "Slovakia", "Slovenia", "Solomon Islands", "Somalia", "South Africa",
			"South Korea", "Spain", "Sri Lanka", "Sudan", "Suriname", "Svalbard and Jan Mayen", "Swaziland", "Sweden", "Switzerland", "Syria",
			"São Tomé and Príncipe", "Taiwan", "Tajikistan", "Tanzania", "Thailand", "Togo", "Tonga", "Trinidad and Tobago", "Tunisia", "Turkey",
			"Turkmenistan", "Turks and Caicos Islands", "Tuvalu", "Uganda", "Ukraine", "United Arab Emirates", "United Kingdom", "United States", "Uruguay", "Uzbekistan",
			"Vanuatu", "Venezuela", "Vietnam", "Wallis and Futuna", "Western Sahara", "Yemen", "Zambia", "Zimbabwe"
		});
		ComboBox comboBox33 = ComboBox6;
		location = new Point(67, 15);
		((Control)comboBox33).Location = location;
		((Control)ComboBox6).Name = "ComboBox6";
		ComboBox comboBox34 = ComboBox6;
		size = new Size(121, 24);
		((Control)comboBox34).Size = size;
		((Control)ComboBox6).TabIndex = 13;
		ComboBox6.Text = "INDIA";
		Label4.AutoSize = true;
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label4).ForeColor = Color.Red;
		Label label3 = Label4;
		location = new Point(385, 21);
		((Control)label3).Location = location;
		((Control)Label4).Name = "Label4";
		Label label4 = Label4;
		size = new Size(39, 13);
		((Control)label4).Size = size;
		((Control)Label4).TabIndex = 23;
		Label4.Text = "Place";
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.Red;
		Label label5 = Label1;
		location = new Point(195, 21);
		((Control)label5).Location = location;
		((Control)Label1).Name = "Label1";
		Label label6 = Label1;
		size = new Size(37, 13);
		((Control)label6).Size = size;
		((Control)Label1).TabIndex = 19;
		Label1.Text = "State";
		((Control)ComboBox4).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ListControl)ComboBox4).FormattingEnabled = true;
		ComboBox comboBox35 = ComboBox4;
		location = new Point(430, 15);
		((Control)comboBox35).Location = location;
		((Control)ComboBox4).Name = "ComboBox4";
		ComboBox comboBox36 = ComboBox4;
		size = new Size(121, 24);
		((Control)comboBox36).Size = size;
		((Control)ComboBox4).TabIndex = 15;
		((Control)ComboBox1).Font = new Font("Microsoft Sans Serif", 10f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox1.ItemHeight = 16;
		ComboBox comboBox37 = ComboBox1;
		location = new Point(238, 15);
		((Control)comboBox37).Location = location;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox38 = ComboBox1;
		size = new Size(121, 24);
		((Control)comboBox38).Size = size;
		((Control)ComboBox1).TabIndex = 14;
		ComboBox1.Text = "Tamil Nadu";
		val.BackColor = Color.WhiteSmoke;
		DataGridView1.AlternatingRowsDefaultCellStyle = val;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView1.CellBorderStyle = (DataGridViewCellBorderStyle)5;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[15]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)Column13,
			(DataGridViewColumn)Column15
		});
		DataGridView1.GridColor = SystemColors.ControlLight;
		DataGridView dataGridView = DataGridView1;
		location = new Point(22, 50);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		DataGridView dataGridView2 = DataGridView1;
		size = new Size(916, 245);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 20;
		((DataGridViewColumn)Column1).HeaderText = "country";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).Width = 50;
		((DataGridViewColumn)Column2).HeaderText = "state";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).Width = 50;
		((DataGridViewColumn)Column5).HeaderText = "name";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).Width = 50;
		((DataGridViewColumn)Column7).HeaderText = "latDeg";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column3).HeaderText = "latMnt";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column4).HeaderText = "latSec";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column11).HeaderText = "latDir";
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column8).HeaderText = "longDeg";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column6).HeaderText = "longMnt";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column10).HeaderText = "longSec";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column12).HeaderText = "longDir";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column9).HeaderText = "elevation";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column14).HeaderText = "timeZone";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column13).HeaderText = "TZ";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column15).HeaderText = "ID";
		((DataGridViewColumn)Column15).Name = "Column15";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(950, 428);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)GroupBox2);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Controls.Add((Control)(object)Button4);
		((Control)this).Controls.Add((Control)(object)Button3);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)Label6);
		((Control)this).Controls.Add((Control)(object)ComboBox6);
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)ComboBox4);
		((Control)this).Controls.Add((Control)(object)ComboBox1);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Name = "frmLocationSearchMarriageMatching";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "frmLocationSearchMarriageMatching";
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox1).ResumeLayout(false);
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		DataGridView1.Rows.Clear();
		string text = "SELECT * FROM `" + ComboBox6.Text + "` WHERE `State` LIKE '%" + ComboBox1.Text + "%'  AND `Name` LIKE '%" + ComboBox4.Text + "%' ";
		string text2 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text, text2);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		DataTable dataTable = new DataTable();
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		int count = dataTable.Rows.Count;
		checked
		{
			int num = count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView1.Rows.Add(new object[15]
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
					RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][14])
				});
				num2++;
			}
			DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		}
	}

	private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		string text = "SELECT distinct `Name` FROM `" + ComboBox6.Text + "` WHERE `State` LIKE '%" + ComboBox1.Text + "%'";
		string text2 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text, text2);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		DataTable dataTable = new DataTable();
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		int count = dataTable.Rows.Count;
		checked
		{
			int num = count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					ComboBox1.Items.Add(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]));
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView1.CurrentCell.RowIndex;
		BirthPlaceCur.Text = Conversions.ToString(DataGridView1.Rows[rowIndex].Cells[2].Value);
		ComboBox2.Text = Conversions.ToString(DataGridView1.Rows[rowIndex].Cells[1].Value);
		ComboBox3.Text = Conversions.ToString(DataGridView1.Rows[rowIndex].Cells[0].Value);
		cmbLatDeg.Text = Conversions.ToString(Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[3].Value));
		cmbLatMin.Text = Conversions.ToString(Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[4].Value));
		cmbLatSec.Text = Conversions.ToString(Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[5].Value));
		cmbLatNS.Text = Conversions.ToString(DataGridView1.Rows[rowIndex].Cells[6].Value);
		cmbLonDeg.Text = Conversions.ToString(Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[7].Value));
		cmbLonMin.Text = Conversions.ToString(Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[8].Value));
		cmbLonSec.Text = Conversions.ToString(Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[9].Value));
		cmbLonEW.Text = Conversions.ToString(DataGridView1.Rows[rowIndex].Cells[10].Value);
		double num = Conversions.ToDouble(DataGridView1.Rows[rowIndex].Cells[13].Value);
		if (num < 0.0)
		{
			cmbTzPM.Text = "-";
		}
		else
		{
			cmbTzPM.Text = "+";
		}
		num = Math.Abs(num);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			int num3 = (int)Math.Round(Conversion.Int((num - (double)num2) * 60.0));
			cmbTzHH.Text = Conversions.ToString(num2);
			cmbTzMM.Text = Conversions.ToString(num3);
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		int index = ((DataGridViewBand)DataGridView1.CurrentRow).Index;
		int columnIndex = DataGridView1.CurrentCell.ColumnIndex;
		int columnIndex2 = DataGridView1.CurrentCell.ColumnIndex;
		string headerText = DataGridView1.Columns[columnIndex2].HeaderText;
		string text = Conversions.ToString(DataGridView1.Rows[index].Cells[14].Value);
		string text2 = "'" + Conversions.ToString(DataGridView1.Rows[index].Cells[columnIndex].Value) + "'";
		SQLiteConnection val = new SQLiteConnection();
		val.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val.Open();
		SQLiteCommand val2 = val.CreateCommand();
		val2.CommandText = "UPDATE `" + ComboBox6.Text + "`SET `" + headerText + "`= " + text2 + " WHERE `ID`= " + text + ";";
		val2.ExecuteNonQuery();
		((Component)(object)val).Dispose();
		val.Close();
		Interaction.MsgBox((object)"Data successfully updated", (MsgBoxStyle)64, (object)null);
	}

	private void ComboBox6_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		string text = "select distinct State from `" + ComboBox6.Text + "`";
		DataTable dataTable = new DataTable();
		string text2 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text, text2);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		int count = dataTable.Rows.Count;
		ComboBox1.Items.Clear();
		checked
		{
			int num = count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					ComboBox1.Items.Add(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]));
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void ComboBox5_SelectedIndexChanged(object sender, EventArgs e)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		string text = "select distinct State from `" + ComboBox5.Text + "`";
		DataTable dataTable = new DataTable();
		string text2 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text, text2);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		int count = dataTable.Rows.Count;
		ComboBox7.Items.Clear();
		checked
		{
			int num = count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					ComboBox7.Items.Add(RuntimeHelpers.GetObjectValue(dataTable.Rows[num2][0]));
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		SQLiteConnection val = new SQLiteConnection();
		val.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val.Open();
		SQLiteCommand val2 = val.CreateCommand();
		double num = Conversions.ToDouble(cmbTzHH.Text) + Conversions.ToDouble(cmbTzMM.Text) / 60.0;
		if (Operators.CompareString(cmbTzPM.Text, "-", false) == 0)
		{
			num *= -1.0;
		}
		val2.CommandText = "INSERT INTO `" + ComboBox5.Text + "`(`country`,`state`,`name`,`latDeg`,`latMnt`,`latSec`,`latDir`,`longDeg`,`longMnt`,`longSec`,`longDir`,`elevation`,`timeZone`,`TZ`) VALUES ('" + ComboBox5.Text + "','" + ComboBox7.Text + "','" + ComboBox11.Text + "','" + ComboBox18.Text + "','" + ComboBox17.Text + "','" + ComboBox13.Text + "','" + ComboBox19.Text + "','" + ComboBox16.Text + "','" + ComboBox15.Text + "','" + ComboBox12.Text + "','" + ComboBox14.Text + "','','','" + Conversions.ToString(num) + "');";
		val2.ExecuteNonQuery();
		Interaction.MsgBox((object)"Data Saved", (MsgBoxStyle)0, (object)"Saving Data");
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		MsgBoxResult val = Interaction.MsgBox((object)"Are you Sure you want to delete the Record ?", (MsgBoxStyle)4, (object)"Baskara Astrology");
		if ((int)val == 6)
		{
			int index = ((DataGridViewBand)DataGridView1.CurrentRow).Index;
			object objectValue = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[index].Cells[14].Value);
			SQLiteConnection val2 = new SQLiteConnection();
			val2.ConnectionString = "Data Source=filesplaces.sqlite3;";
			val2.Open();
			SQLiteCommand val3 = val2.CreateCommand();
			val3.CommandText = "DELETE FROM`" + ComboBox6.Text + "`where `ID`=@id";
			val3.Parameters.AddWithValue("@id", RuntimeHelpers.GetObjectValue(objectValue));
			int num = val3.ExecuteNonQuery();
			val2.Close();
			Interaction.MsgBox((object)"Record Deleted Successfully!", (MsgBoxStyle)64, (object)"Baskara Astrology");
		}
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(cmbLonDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLonMin.Text, "", false) == 0) | (Operators.CompareString(cmbLonEW.Text, "", false) == 0) | (Operators.CompareString(cmbLonSec.Text, "", false) == 0) | (Operators.CompareString(cmbLatDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLatNS.Text, "", false) == 0) | (Operators.CompareString(cmbLatSec.Text, "", false) == 0) | (Operators.CompareString(BirthPlaceCur.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Some Data Missing", (MsgBoxStyle)0, (object)"Error");
			return;
		}
		MyProject.Forms.frmMarriageMatching.TxtGirlLonD.Text = cmbLonDeg.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlLonM.Text = cmbLonMin.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlLonEW.Text = cmbLonEW.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlLatD.Text = cmbLatDeg.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlLatM.Text = cmbLatMin.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlLatNS.Text = cmbLatNS.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlTzHH.Text = cmbTzHH.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlTzMM.Text = cmbTzMM.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlTzPM.Text = cmbTzPM.Text;
		MyProject.Forms.frmMarriageMatching.TxtGirlPlace.Text = BirthPlaceCur.Text + "," + ComboBox2.Text + "," + ComboBox3.Text;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(cmbLonDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLonMin.Text, "", false) == 0) | (Operators.CompareString(cmbLonEW.Text, "", false) == 0) | (Operators.CompareString(cmbLonSec.Text, "", false) == 0) | (Operators.CompareString(cmbLatDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLatNS.Text, "", false) == 0) | (Operators.CompareString(cmbLatSec.Text, "", false) == 0) | (Operators.CompareString(BirthPlaceCur.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Some Data Missing", (MsgBoxStyle)0, (object)"Error");
			return;
		}
		MyProject.Forms.frmMarriageMatching.TxtBoyLonDeg.Text = cmbLonDeg.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLonMin.Text = cmbLonMin.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLonEW.Text = cmbLonEW.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLonSec.Text = cmbLatSec.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLatDeg.Text = cmbLatDeg.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLatMin.Text = cmbLatMin.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLatNS.Text = cmbLatNS.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyLatSec.Text = cmbLatSec.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyTzHH.Text = cmbTzHH.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyTzMM.Text = cmbTzMM.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyTzPM.Text = cmbTzPM.Text;
		MyProject.Forms.frmMarriageMatching.TxtBoyPlace.Text = BirthPlaceCur.Text + "," + ComboBox2.Text + "," + ComboBox3.Text;
	}
}
