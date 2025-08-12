using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class Place : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbCountry")]
	private ComboBox _cmbCountry;

	[AccessedThroughProperty("cmbState")]
	private ComboBox _cmbState;

	[AccessedThroughProperty("cmbTZloc")]
	private ComboBox _cmbTZloc;

	[AccessedThroughProperty("cmbTzPM")]
	private ComboBox _cmbTzPM;

	[AccessedThroughProperty("cmbplace")]
	private ComboBox _cmbplace;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("cmbLonDeg")]
	private ComboBox _cmbLonDeg;

	[AccessedThroughProperty("cmbLonMin")]
	private ComboBox _cmbLonMin;

	[AccessedThroughProperty("cmbLonSec")]
	private ComboBox _cmbLonSec;

	[AccessedThroughProperty("cmbLatNS")]
	private ComboBox _cmbLatNS;

	[AccessedThroughProperty("cmbLonEW")]
	private ComboBox _cmbLonEW;

	[AccessedThroughProperty("cmbLatSec")]
	private ComboBox _cmbLatSec;

	[AccessedThroughProperty("cmbLatMin")]
	private ComboBox _cmbLatMin;

	[AccessedThroughProperty("cmbLatDeg")]
	private ComboBox _cmbLatDeg;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("cmbTzHH")]
	private ComboBox _cmbTzHH;

	[AccessedThroughProperty("cmbTzMM")]
	private ComboBox _cmbTzMM;

	[AccessedThroughProperty("BirthPlaceCur")]
	private ComboBox _BirthPlaceCur;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Quit")]
	private Button _Quit;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	private string Apppath;

	private bool check;

	private bool edit;

	internal virtual ComboBox cmbCountry
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbCountry;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = cmbCountry_SelectedIndexChanged;
			if (_cmbCountry != null)
			{
				_cmbCountry.SelectedIndexChanged -= eventHandler;
			}
			_cmbCountry = value;
			if (_cmbCountry != null)
			{
				_cmbCountry.SelectedIndexChanged += eventHandler;
			}
		}
	}

	internal virtual ComboBox cmbState
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbState;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = cmbState_SelectedIndexChanged;
			if (_cmbState != null)
			{
				_cmbState.SelectedIndexChanged -= eventHandler;
			}
			_cmbState = value;
			if (_cmbState != null)
			{
				_cmbState.SelectedIndexChanged += eventHandler;
			}
		}
	}

	internal virtual ComboBox cmbTZloc
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTZloc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTZloc = value;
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

	internal virtual ComboBox cmbplace
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbplace;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = ComboBox5_SelectedIndexChanged;
			if (_cmbplace != null)
			{
				_cmbplace.SelectedIndexChanged -= eventHandler;
			}
			_cmbplace = value;
			if (_cmbplace != null)
			{
				_cmbplace.SelectedIndexChanged += eventHandler;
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
			_Button3 = value;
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
			_Button4 = value;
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

	internal virtual Button Quit
	{
		[DebuggerNonUserCode]
		get
		{
			return _Quit;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button5_Click;
			if (_Quit != null)
			{
				((Control)_Quit).Click -= eventHandler;
			}
			_Quit = value;
			if (_Quit != null)
			{
				((Control)_Quit).Click += eventHandler;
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

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = Button7_Click;
			if (_Button7 != null)
			{
				((Control)_Button7).Click -= eventHandler;
			}
			_Button7 = value;
			if (_Button7 != null)
			{
				((Control)_Button7).Click += eventHandler;
			}
		}
	}

	public Place()
	{
		((Form)this).Load += Please_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		Apppath = ((ApplicationBase)MyProject.Application).Info.DirectoryPath;
		edit = false;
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
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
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
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Expected O, but got Unknown
		//IL_0224: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected O, but got Unknown
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Expected O, but got Unknown
		//IL_033a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Expected O, but got Unknown
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected O, but got Unknown
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected O, but got Unknown
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0500: Expected O, but got Unknown
		//IL_058e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0598: Expected O, but got Unknown
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Expected O, but got Unknown
		//IL_06b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Expected O, but got Unknown
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0749: Expected O, but got Unknown
		//IL_07ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d4: Expected O, but got Unknown
		//IL_0855: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Expected O, but got Unknown
		//IL_08e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08eb: Expected O, but got Unknown
		//IL_096d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0977: Expected O, but got Unknown
		//IL_09f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a03: Expected O, but got Unknown
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Expected O, but got Unknown
		//IL_0b1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b28: Expected O, but got Unknown
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc5: Expected O, but got Unknown
		//IL_0c4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c55: Expected O, but got Unknown
		//IL_0cf5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Expected O, but got Unknown
		//IL_0d9f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da9: Expected O, but got Unknown
		//IL_0e49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e53: Expected O, but got Unknown
		//IL_0ef3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efd: Expected O, but got Unknown
		//IL_0f7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f89: Expected O, but got Unknown
		//IL_100b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1015: Expected O, but got Unknown
		//IL_10a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b0: Expected O, but got Unknown
		//IL_1132: Unknown result type (might be due to invalid IL or missing references)
		//IL_113c: Expected O, but got Unknown
		//IL_11dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e6: Expected O, but got Unknown
		//IL_1286: Unknown result type (might be due to invalid IL or missing references)
		//IL_1290: Expected O, but got Unknown
		//IL_1330: Unknown result type (might be due to invalid IL or missing references)
		//IL_133a: Expected O, but got Unknown
		cmbCountry = new ComboBox();
		cmbState = new ComboBox();
		cmbTZloc = new ComboBox();
		cmbTzPM = new ComboBox();
		cmbplace = new ComboBox();
		Label1 = new Label();
		Label2 = new Label();
		Label3 = new Label();
		Label4 = new Label();
		cmbLonDeg = new ComboBox();
		cmbLonMin = new ComboBox();
		cmbLonSec = new ComboBox();
		cmbLatNS = new ComboBox();
		cmbLonEW = new ComboBox();
		cmbLatSec = new ComboBox();
		cmbLatMin = new ComboBox();
		cmbLatDeg = new ComboBox();
		Label5 = new Label();
		Label6 = new Label();
		Button1 = new Button();
		Button2 = new Button();
		Button3 = new Button();
		Button4 = new Button();
		cmbTzHH = new ComboBox();
		cmbTzMM = new ComboBox();
		BirthPlaceCur = new ComboBox();
		Label7 = new Label();
		Quit = new Button();
		Button5 = new Button();
		Button6 = new Button();
		Button7 = new Button();
		((Control)this).SuspendLayout();
		cmbCountry.FlatStyle = (FlatStyle)1;
		((Control)cmbCountry).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbCountry).FormattingEnabled = true;
		ComboBox obj = cmbCountry;
		Point location = new Point(78, 14);
		((Control)obj).Location = location;
		((Control)cmbCountry).Name = "cmbCountry";
		ComboBox obj2 = cmbCountry;
		Size size = new Size(124, 26);
		((Control)obj2).Size = size;
		((Control)cmbCountry).TabIndex = 0;
		cmbState.FlatStyle = (FlatStyle)1;
		((Control)cmbState).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbState).FormattingEnabled = true;
		ComboBox obj3 = cmbState;
		location = new Point(78, 46);
		((Control)obj3).Location = location;
		((Control)cmbState).Name = "cmbState";
		ComboBox obj4 = cmbState;
		size = new Size(157, 26);
		((Control)obj4).Size = size;
		((Control)cmbState).TabIndex = 1;
		cmbTZloc.FlatStyle = (FlatStyle)1;
		((Control)cmbTZloc).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbTZloc).FormattingEnabled = true;
		ComboBox obj5 = cmbTZloc;
		location = new Point(78, 112);
		((Control)obj5).Location = location;
		((Control)cmbTZloc).Name = "cmbTZloc";
		ComboBox obj6 = cmbTZloc;
		size = new Size(229, 26);
		((Control)obj6).Size = size;
		((Control)cmbTZloc).TabIndex = 4;
		cmbTzPM.FlatStyle = (FlatStyle)1;
		((Control)cmbTzPM).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbTzPM).FormattingEnabled = true;
		ComboBox obj7 = cmbTzPM;
		location = new Point(338, 112);
		((Control)obj7).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj8 = cmbTzPM;
		size = new Size(37, 26);
		((Control)obj8).Size = size;
		((Control)cmbTzPM).TabIndex = 14;
		cmbplace.FlatStyle = (FlatStyle)1;
		((Control)cmbplace).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbplace).FormattingEnabled = true;
		ComboBox obj9 = cmbplace;
		location = new Point(78, 77);
		((Control)obj9).Location = location;
		((Control)cmbplace).Name = "cmbplace";
		ComboBox obj10 = cmbplace;
		size = new Size(383, 26);
		((Control)obj10).Size = size;
		((Control)cmbplace).TabIndex = 3;
		Label1.AutoSize = true;
		Label1.FlatStyle = (FlatStyle)0;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label = Label1;
		location = new Point(6, 27);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(43, 13);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 5;
		Label1.Text = "Country";
		Label2.AutoSize = true;
		Label2.FlatStyle = (FlatStyle)0;
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label3 = Label2;
		location = new Point(5, 55);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(32, 13);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 6;
		Label2.Text = "State";
		Label3.AutoSize = true;
		Label3.FlatStyle = (FlatStyle)0;
		((Control)Label3).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label5 = Label3;
		location = new Point(5, 122);
		((Control)label5).Location = location;
		((Control)Label3).Name = "Label3";
		Label label6 = Label3;
		size = new Size(64, 13);
		((Control)label6).Size = size;
		((Control)Label3).TabIndex = 7;
		Label3.Text = "GMT Detials";
		Label4.AutoSize = true;
		Label4.FlatStyle = (FlatStyle)0;
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label7 = Label4;
		location = new Point(8, 151);
		((Control)label7).Location = location;
		((Control)Label4).Name = "Label4";
		Label label8 = Label4;
		size = new Size(57, 13);
		((Control)label8).Size = size;
		((Control)Label4).TabIndex = 8;
		Label4.Text = "Birth Place";
		cmbLonDeg.FlatStyle = (FlatStyle)1;
		((Control)cmbLonDeg).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLonDeg).FormattingEnabled = true;
		ComboBox obj11 = cmbLonDeg;
		location = new Point(273, 12);
		((Control)obj11).Location = location;
		((Control)cmbLonDeg).Name = "cmbLonDeg";
		ComboBox obj12 = cmbLonDeg;
		size = new Size(53, 26);
		((Control)obj12).Size = size;
		((Control)cmbLonDeg).TabIndex = 6;
		cmbLonMin.FlatStyle = (FlatStyle)1;
		((Control)cmbLonMin).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLonMin).FormattingEnabled = true;
		ComboBox obj13 = cmbLonMin;
		location = new Point(332, 12);
		((Control)obj13).Location = location;
		((Control)cmbLonMin).Name = "cmbLonMin";
		ComboBox obj14 = cmbLonMin;
		size = new Size(39, 26);
		((Control)obj14).Size = size;
		((Control)cmbLonMin).TabIndex = 7;
		cmbLonSec.FlatStyle = (FlatStyle)1;
		((Control)cmbLonSec).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLonSec).FormattingEnabled = true;
		ComboBox obj15 = cmbLonSec;
		location = new Point(377, 12);
		((Control)obj15).Location = location;
		((Control)cmbLonSec).Name = "cmbLonSec";
		ComboBox obj16 = cmbLonSec;
		size = new Size(39, 26);
		((Control)obj16).Size = size;
		((Control)cmbLonSec).TabIndex = 8;
		cmbLatNS.FlatStyle = (FlatStyle)1;
		((Control)cmbLatNS).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLatNS).FormattingEnabled = true;
		ComboBox obj17 = cmbLatNS;
		location = new Point(422, 12);
		((Control)obj17).Location = location;
		((Control)cmbLatNS).Name = "cmbLatNS";
		ComboBox obj18 = cmbLatNS;
		size = new Size(39, 26);
		((Control)obj18).Size = size;
		((Control)cmbLatNS).TabIndex = 9;
		cmbLonEW.FlatStyle = (FlatStyle)1;
		((Control)cmbLonEW).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLonEW).FormattingEnabled = true;
		ComboBox obj19 = cmbLonEW;
		location = new Point(422, 46);
		((Control)obj19).Location = location;
		((Control)cmbLonEW).Name = "cmbLonEW";
		ComboBox obj20 = cmbLonEW;
		size = new Size(39, 26);
		((Control)obj20).Size = size;
		((Control)cmbLonEW).TabIndex = 13;
		cmbLatSec.FlatStyle = (FlatStyle)1;
		((Control)cmbLatSec).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLatSec).FormattingEnabled = true;
		ComboBox obj21 = cmbLatSec;
		location = new Point(377, 46);
		((Control)obj21).Location = location;
		((Control)cmbLatSec).Name = "cmbLatSec";
		ComboBox obj22 = cmbLatSec;
		size = new Size(39, 26);
		((Control)obj22).Size = size;
		((Control)cmbLatSec).TabIndex = 12;
		cmbLatMin.FlatStyle = (FlatStyle)1;
		((Control)cmbLatMin).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLatMin).FormattingEnabled = true;
		ComboBox obj23 = cmbLatMin;
		location = new Point(332, 46);
		((Control)obj23).Location = location;
		((Control)cmbLatMin).Name = "cmbLatMin";
		ComboBox obj24 = cmbLatMin;
		size = new Size(39, 26);
		((Control)obj24).Size = size;
		((Control)cmbLatMin).TabIndex = 11;
		cmbLatDeg.FlatStyle = (FlatStyle)1;
		((Control)cmbLatDeg).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbLatDeg).FormattingEnabled = true;
		ComboBox obj25 = cmbLatDeg;
		location = new Point(287, 46);
		((Control)obj25).Location = location;
		((Control)cmbLatDeg).Name = "cmbLatDeg";
		ComboBox obj26 = cmbLatDeg;
		size = new Size(39, 26);
		((Control)obj26).Size = size;
		((Control)cmbLatDeg).TabIndex = 10;
		Label5.AutoSize = true;
		Label5.FlatStyle = (FlatStyle)0;
		((Control)Label5).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label9 = Label5;
		location = new Point(238, 53);
		((Control)label9).Location = location;
		((Control)Label5).Name = "Label5";
		Label label10 = Label5;
		size = new Size(45, 13);
		((Control)label10).Size = size;
		((Control)Label5).TabIndex = 17;
		Label5.Text = "Latitude";
		Label6.AutoSize = true;
		Label6.FlatStyle = (FlatStyle)0;
		((Control)Label6).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label11 = Label6;
		location = new Point(215, 22);
		((Control)label11).Location = location;
		((Control)Label6).Name = "Label6";
		Label label12 = Label6;
		size = new Size(54, 13);
		((Control)label12).Size = size;
		((Control)Label6).TabIndex = 18;
		Label6.Text = "Longitude";
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button = Button1;
		location = new Point(484, 24);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 17;
		((ButtonBase)Button1).Text = "Birth";
		((ButtonBase)Button1).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		((Control)Button2).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button3 = Button2;
		location = new Point(577, 24);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(75, 23);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 21;
		((ButtonBase)Button2).Text = "Edit";
		((ButtonBase)Button2).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		((Control)Button3).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button5 = Button3;
		location = new Point(577, 88);
		((Control)button5).Location = location;
		((Control)Button3).Name = "Button3";
		Button button6 = Button3;
		size = new Size(75, 23);
		((Control)button6).Size = size;
		((Control)Button3).TabIndex = 23;
		((ButtonBase)Button3).Text = "Delete";
		((ButtonBase)Button3).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button3).UseVisualStyleBackColor = true;
		((ButtonBase)Button4).FlatStyle = (FlatStyle)0;
		((Control)Button4).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button7 = Button4;
		location = new Point(577, 58);
		((Control)button7).Location = location;
		((Control)Button4).Name = "Button4";
		Button button8 = Button4;
		size = new Size(75, 23);
		((Control)button8).Size = size;
		((Control)Button4).TabIndex = 22;
		((ButtonBase)Button4).Text = "Save";
		((ButtonBase)Button4).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button4).UseVisualStyleBackColor = true;
		cmbTzHH.FlatStyle = (FlatStyle)1;
		((Control)cmbTzHH).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbTzHH).FormattingEnabled = true;
		ComboBox obj27 = cmbTzHH;
		location = new Point(381, 112);
		((Control)obj27).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj28 = cmbTzHH;
		size = new Size(37, 26);
		((Control)obj28).Size = size;
		((Control)cmbTzHH).TabIndex = 15;
		cmbTzMM.FlatStyle = (FlatStyle)1;
		((Control)cmbTzMM).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)cmbTzMM).FormattingEnabled = true;
		ComboBox obj29 = cmbTzMM;
		location = new Point(424, 112);
		((Control)obj29).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj30 = cmbTzMM;
		size = new Size(37, 26);
		((Control)obj30).Size = size;
		((Control)cmbTzMM).TabIndex = 16;
		BirthPlaceCur.FlatStyle = (FlatStyle)1;
		((Control)BirthPlaceCur).Font = new Font("Bookman Old Style", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)BirthPlaceCur).FormattingEnabled = true;
		ComboBox birthPlaceCur = BirthPlaceCur;
		location = new Point(77, 145);
		((Control)birthPlaceCur).Location = location;
		((Control)BirthPlaceCur).Name = "BirthPlaceCur";
		ComboBox birthPlaceCur2 = BirthPlaceCur;
		size = new Size(383, 26);
		((Control)birthPlaceCur2).Size = size;
		((Control)BirthPlaceCur).TabIndex = 5;
		Label7.AutoSize = true;
		Label7.FlatStyle = (FlatStyle)0;
		((Control)Label7).Font = new Font("Microsoft Sans Serif", 7f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label13 = Label7;
		location = new Point(6, 84);
		((Control)label13).Location = location;
		((Control)Label7).Name = "Label7";
		Label label14 = Label7;
		size = new Size(66, 13);
		((Control)label14).Size = size;
		((Control)Label7).TabIndex = 26;
		Label7.Text = "Location List";
		((ButtonBase)Quit).FlatStyle = (FlatStyle)0;
		((Control)Quit).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button quit = Quit;
		location = new Point(577, 126);
		((Control)quit).Location = location;
		((Control)Quit).Name = "Quit";
		Button quit2 = Quit;
		size = new Size(75, 23);
		((Control)quit2).Size = size;
		((Control)Quit).TabIndex = 24;
		((ButtonBase)Quit).Text = "Quit";
		((ButtonBase)Quit).TextAlign = (ContentAlignment)2;
		((ButtonBase)Quit).UseVisualStyleBackColor = true;
		((ButtonBase)Button5).FlatStyle = (FlatStyle)0;
		((Control)Button5).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button9 = Button5;
		location = new Point(484, 56);
		((Control)button9).Location = location;
		((Control)Button5).Name = "Button5";
		Button button10 = Button5;
		size = new Size(75, 23);
		((Control)button10).Size = size;
		((Control)Button5).TabIndex = 18;
		((ButtonBase)Button5).Text = "Event";
		((ButtonBase)Button5).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button5).UseVisualStyleBackColor = true;
		((ButtonBase)Button6).FlatStyle = (FlatStyle)0;
		((Control)Button6).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button11 = Button6;
		location = new Point(484, 92);
		((Control)button11).Location = location;
		((Control)Button6).Name = "Button6";
		Button button12 = Button6;
		size = new Size(75, 23);
		((Control)button12).Size = size;
		((Control)Button6).TabIndex = 19;
		((ButtonBase)Button6).Text = "249 Horary";
		((ButtonBase)Button6).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button6).UseVisualStyleBackColor = true;
		((ButtonBase)Button7).FlatStyle = (FlatStyle)0;
		((Control)Button7).Font = new Font("Microsoft Sans Serif", 6.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button13 = Button7;
		location = new Point(484, 127);
		((Control)button13).Location = location;
		((Control)Button7).Name = "Button7";
		Button button14 = Button7;
		size = new Size(75, 23);
		((Control)button14).Size = size;
		((Control)Button7).TabIndex = 20;
		((ButtonBase)Button7).Text = "Hourly";
		((ButtonBase)Button7).TextAlign = (ContentAlignment)2;
		((ButtonBase)Button7).UseVisualStyleBackColor = true;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = Color.MistyRose;
		size = new Size(669, 181);
		((Form)this).ClientSize = size;
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)Button7);
		((Control)this).Controls.Add((Control)(object)Button6);
		((Control)this).Controls.Add((Control)(object)Button5);
		((Control)this).Controls.Add((Control)(object)Quit);
		((Control)this).Controls.Add((Control)(object)Label7);
		((Control)this).Controls.Add((Control)(object)BirthPlaceCur);
		((Control)this).Controls.Add((Control)(object)cmbTzMM);
		((Control)this).Controls.Add((Control)(object)cmbTzHH);
		((Control)this).Controls.Add((Control)(object)Button4);
		((Control)this).Controls.Add((Control)(object)Button3);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)Label6);
		((Control)this).Controls.Add((Control)(object)Label5);
		((Control)this).Controls.Add((Control)(object)cmbLonEW);
		((Control)this).Controls.Add((Control)(object)cmbLatSec);
		((Control)this).Controls.Add((Control)(object)cmbLatMin);
		((Control)this).Controls.Add((Control)(object)cmbLatDeg);
		((Control)this).Controls.Add((Control)(object)cmbLatNS);
		((Control)this).Controls.Add((Control)(object)cmbLonSec);
		((Control)this).Controls.Add((Control)(object)cmbLonMin);
		((Control)this).Controls.Add((Control)(object)cmbLonDeg);
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)cmbplace);
		((Control)this).Controls.Add((Control)(object)cmbTzPM);
		((Control)this).Controls.Add((Control)(object)cmbTZloc);
		((Control)this).Controls.Add((Control)(object)cmbState);
		((Control)this).Controls.Add((Control)(object)cmbCountry);
		((Control)this).Name = "Place";
		((Form)this).Text = "Place";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Please_Load(object sender, EventArgs e)
	{
		string path = Apppath + "\\Locations\\";
		string[] files = Directory.GetFiles(path);
		foreach (string path2 in files)
		{
			cmbCountry.Items.Add((object)Path.GetFileNameWithoutExtension(path2));
		}
	}

	private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
	{
		cmbState.Text = " ";
		cmbState.Items.Clear();
		cmbTZloc.Text = " ";
		cmbTZloc.Items.Clear();
		double num = 0.0;
		using (StreamReader streamReader = new StreamReader(".\\locations\\" + cmbCountry.Text + ".csv"))
		{
			for (string text = streamReader.ReadLine(); text != null; text = streamReader.ReadLine())
			{
				string[] array = text.Split(",".ToCharArray());
				cmbState.Items.Add((object)array[2]);
			}
		}
		checked
		{
			short num2 = (short)(cmbState.Items.Count - 2);
			short num3 = 0;
			while (true)
			{
				short num4 = num3;
				short num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				short num6 = (short)(cmbState.Items.Count - 1);
				short num7 = (short)(num3 + 1);
				short num8 = num6;
				while (true)
				{
					short num9 = num8;
					num5 = num7;
					if (num9 < num5)
					{
						break;
					}
					unchecked
					{
						if (Operators.CompareString(cmbState.Items[(int)num3].ToString(), cmbState.Items[(int)num8].ToString(), false) == 0)
						{
							cmbState.Items.RemoveAt((int)num8);
						}
					}
					num8 = (short)unchecked(num8 + -1);
				}
				num3 = (short)unchecked(num3 + 1);
			}
		}
	}

	private void ComboBox5_SelectedIndexChanged(object sender, EventArgs e)
	{
		string[] array = Strings.Split(cmbplace.Text, ",", -1, (CompareMethod)0);
		cmbLatDeg.Text = array[3];
		cmbLatMin.Text = array[4];
		cmbLatSec.Text = array[5];
		cmbLonEW.Text = array[10];
		cmbLonDeg.Text = array[7];
		cmbLonMin.Text = array[8];
		cmbLonSec.Text = array[9];
		cmbLatNS.Text = array[6];
		BirthPlaceCur.Text = array[0] + "," + array[2] + "," + array[1];
		cmbTZloc.Text = array[12];
		double num = Conversions.ToDouble(array[13]);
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

	private void cmbState_SelectedIndexChanged(object sender, EventArgs e)
	{
		string text = cmbState.Text;
		cmbplace.Items.Clear();
		cmbplace.Text = "";
		using StreamReader streamReader = new StreamReader(".\\locations\\" + cmbCountry.Text + ".csv");
		for (string text2 = streamReader.ReadLine(); text2 != null; text2 = streamReader.ReadLine())
		{
			string[] array = text2.Split(",".ToCharArray());
			if (Operators.CompareString(array[2], text, false) == 0)
			{
				cmbplace.Items.Add((object)(array[0] + "," + array[1] + "," + array[2] + "," + array[3] + "," + array[4] + "," + array[5] + "," + array[6] + "," + array[7] + "," + array[8] + "," + array[9] + "," + array[10] + "," + array[11] + "," + array[12] + "," + array[13]));
			}
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(cmbLonDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLonMin.Text, "", false) == 0) | (Operators.CompareString(cmbLonEW.Text, "", false) == 0) | (Operators.CompareString(cmbLonSec.Text, "", false) == 0) | (Operators.CompareString(cmbLatDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLatNS.Text, "", false) == 0) | (Operators.CompareString(cmbLatSec.Text, "", false) == 0) | (Operators.CompareString(cmbTzHH.Text, "", false) == 0) | (Operators.CompareString(cmbTzPM.Text, "", false) == 0) | (Operators.CompareString(BirthPlaceCur.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Some Data Missing", (MsgBoxStyle)0, (object)"Error");
			return;
		}
		check = true;
		MyProject.Forms.frmClientInput.TxtLonDeg.Text = cmbLonDeg.Text;
		MyProject.Forms.frmClientInput.TxtLonMin.Text = cmbLonMin.Text;
		MyProject.Forms.frmClientInput.TxtLonEW.Text = cmbLonEW.Text;
		MyProject.Forms.frmClientInput.TxtLonSec.Text = cmbLatSec.Text;
		MyProject.Forms.frmClientInput.TxtLatDeg.Text = cmbLatDeg.Text;
		MyProject.Forms.frmClientInput.TxtLatMin.Text = cmbLatMin.Text;
		MyProject.Forms.frmClientInput.TxtLatNS.Text = cmbLatNS.Text;
		MyProject.Forms.frmClientInput.TxtLatSec.Text = cmbLatSec.Text;
		MyProject.Forms.frmClientInput.TxtTzHH.Text = cmbTzHH.Text;
		MyProject.Forms.frmClientInput.TxtTzMM.Text = cmbTzMM.Text;
		MyProject.Forms.frmClientInput.TxtTzPM.Text = cmbTzPM.Text;
		MyProject.Forms.frmClientInput.TxtBirthPlace.Text = BirthPlaceCur.Text;
	}

	private void Button2_Click(object sender, EventArgs e)
	{
	}

	private void Button5_Click(object sender, EventArgs e)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected I4, but got Unknown
		if (check)
		{
			((Control)this).Hide();
			return;
		}
		int num = (int)Interaction.MsgBox((object)"Error - Nothing has selected", (MsgBoxStyle)4, (object)"Error");
		if (num == 6)
		{
			((Control)this).Hide();
		}
	}

	private void Button5_Click_1(object sender, EventArgs e)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(cmbLonDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLonMin.Text, "", false) == 0) | (Operators.CompareString(cmbLonEW.Text, "", false) == 0) | (Operators.CompareString(cmbLonSec.Text, "", false) == 0) | (Operators.CompareString(cmbLatDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLatNS.Text, "", false) == 0) | (Operators.CompareString(cmbLatSec.Text, "", false) == 0) | (Operators.CompareString(cmbTzHH.Text, "", false) == 0) | (Operators.CompareString(cmbTzPM.Text, "", false) == 0) | (Operators.CompareString(BirthPlaceCur.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Some Data Missing", (MsgBoxStyle)0, (object)"Error");
			return;
		}
		check = true;
		MyProject.Forms.Event_Fixing.cmbLondegCur.Text = cmbLonDeg.Text;
		MyProject.Forms.Event_Fixing.cmbLonMMCur.Text = cmbLonMin.Text;
		MyProject.Forms.Event_Fixing.cmbLonEWCur.Text = cmbLonEW.Text;
		MyProject.Forms.Event_Fixing.cmbLatDDCur.Text = cmbLatDeg.Text;
		MyProject.Forms.Event_Fixing.cmbLatMMCur.Text = cmbLatMin.Text;
		MyProject.Forms.Event_Fixing.cmbLatNSCur.Text = cmbLatNS.Text;
		MyProject.Forms.Event_Fixing.cmbTZHHCur.Text = cmbTzHH.Text;
		MyProject.Forms.Event_Fixing.cmbTZMMCur.Text = cmbTzMM.Text;
		MyProject.Forms.Event_Fixing.cmbTZPMCur.Text = cmbTzPM.Text;
	}

	private void Button6_Click(object sender, EventArgs e)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(cmbLonDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLonMin.Text, "", false) == 0) | (Operators.CompareString(cmbLonEW.Text, "", false) == 0) | (Operators.CompareString(cmbLonSec.Text, "", false) == 0) | (Operators.CompareString(cmbLatDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLatNS.Text, "", false) == 0) | (Operators.CompareString(cmbLatSec.Text, "", false) == 0) | (Operators.CompareString(cmbTzHH.Text, "", false) == 0) | (Operators.CompareString(cmbTzPM.Text, "", false) == 0) | (Operators.CompareString(BirthPlaceCur.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Some Data Missing", (MsgBoxStyle)0, (object)"Error");
			return;
		}
		check = true;
		MyProject.Forms.Hora.txtLatDDCur.Text = cmbLatDeg.Text;
		MyProject.Forms.Hora.txtLatMMCur.Text = cmbLatMin.Text;
		MyProject.Forms.Hora.txtLatNSCur.Text = cmbLatNS.Text;
		MyProject.Forms.Hora.txtLonDDCur.Text = cmbLonDeg.Text;
		MyProject.Forms.Hora.txtLonMMCur.Text = cmbLonMin.Text;
		MyProject.Forms.Hora.txtLonEWCur.Text = cmbLonEW.Text;
		MyProject.Forms.Hora.txtTZHHCur.Text = cmbTzHH.Text;
		MyProject.Forms.Hora.txtTZMMCur.Text = cmbTzMM.Text;
		MyProject.Forms.Hora.txtTZPMCur.Text = cmbTzPM.Text;
	}

	private void Button7_Click(object sender, EventArgs e)
	{
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if ((Operators.CompareString(cmbLonDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLonMin.Text, "", false) == 0) | (Operators.CompareString(cmbLonEW.Text, "", false) == 0) | (Operators.CompareString(cmbLonSec.Text, "", false) == 0) | (Operators.CompareString(cmbLatDeg.Text, "", false) == 0) | (Operators.CompareString(cmbLatNS.Text, "", false) == 0) | (Operators.CompareString(cmbLatSec.Text, "", false) == 0) | (Operators.CompareString(cmbTzHH.Text, "", false) == 0) | (Operators.CompareString(cmbTzPM.Text, "", false) == 0) | (Operators.CompareString(BirthPlaceCur.Text, "", false) == 0))
		{
			Interaction.MsgBox((object)"Some Data Missing", (MsgBoxStyle)0, (object)"Error");
			return;
		}
		check = true;
		MyProject.Forms._249Hourly.txtLatDDCur.Text = cmbLatDeg.Text;
		MyProject.Forms._249Hourly.txtLatMMCur.Text = cmbLatMin.Text;
		MyProject.Forms._249Hourly.txtLatNSCur.Text = cmbLatNS.Text;
		MyProject.Forms._249Hourly.txtLonDDCur.Text = cmbLonDeg.Text;
		MyProject.Forms._249Hourly.txtLonMMCur.Text = cmbLonMin.Text;
		MyProject.Forms._249Hourly.txtLonEWCur.Text = cmbLonEW.Text;
		MyProject.Forms._249Hourly.txtTZHHCur.Text = cmbTzHH.Text;
		MyProject.Forms._249Hourly.txtTZMMCur.Text = cmbTzMM.Text;
		MyProject.Forms._249Hourly.txtTZPMCur.Text = cmbTzPM.Text;
	}
}
