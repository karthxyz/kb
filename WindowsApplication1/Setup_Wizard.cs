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
public class Setup_Wizard : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("TextBox2")]
	private TextBox _TextBox2;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("ComboBox5")]
	private ComboBox _ComboBox5;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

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

	[AccessedThroughProperty("txtTZMMCur")]
	private ComboBox _txtTZMMCur;

	[AccessedThroughProperty("txtTZHHCur")]
	private ComboBox _txtTZHHCur;

	[AccessedThroughProperty("txtTZPMCur")]
	private ComboBox _txtTZPMCur;

	[AccessedThroughProperty("txtTcMM")]
	private ComboBox _txtTcMM;

	[AccessedThroughProperty("txtTcPM")]
	private ComboBox _txtTcPM;

	[AccessedThroughProperty("txtTcHH")]
	private ComboBox _txtTcHH;

	[AccessedThroughProperty("CmbLang")]
	private ComboBox _CmbLang;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("ComboBox8")]
	private ComboBox _ComboBox8;

	[AccessedThroughProperty("ComboBox1")]
	private ComboBox _ComboBox1;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("ComboBox2")]
	private ComboBox _ComboBox2;

	private SQLiteDataAdapter dataAdapter;

	[AccessedThroughProperty("bsData")]
	private BindingSource _bsData;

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
			_ComboBox5 = value;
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

	internal virtual ComboBox txtTcMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTcMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTcMM = value;
		}
	}

	internal virtual ComboBox txtTcPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTcPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTcPM = value;
		}
	}

	internal virtual ComboBox txtTcHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _txtTcHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_txtTcHH = value;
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

	public Setup_Wizard()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		((Form)this).Load += Setup_Wizard_Load;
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
		//IL_09c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cd: Expected O, but got Unknown
		//IL_0ac6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad0: Expected O, but got Unknown
		//IL_0bac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Expected O, but got Unknown
		//IL_0c7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Expected O, but got Unknown
		//IL_0d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d56: Expected O, but got Unknown
		//IL_0e1e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e28: Expected O, but got Unknown
		//IL_0ee2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Expected O, but got Unknown
		//IL_0fa6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb0: Expected O, but got Unknown
		//IL_1069: Unknown result type (might be due to invalid IL or missing references)
		//IL_1073: Expected O, but got Unknown
		//IL_113d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1147: Expected O, but got Unknown
		//IL_1201: Unknown result type (might be due to invalid IL or missing references)
		//IL_120b: Expected O, but got Unknown
		//IL_12ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f6: Expected O, but got Unknown
		//IL_13ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_13b6: Expected O, but got Unknown
		//IL_145f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1469: Expected O, but got Unknown
		//IL_1522: Unknown result type (might be due to invalid IL or missing references)
		//IL_152c: Expected O, but got Unknown
		//IL_15e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ef: Expected O, but got Unknown
		//IL_167b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1685: Expected O, but got Unknown
		//IL_1a3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a49: Expected O, but got Unknown
		GroupBox1 = new GroupBox();
		Label4 = new Label();
		TextBox4 = new TextBox();
		Label5 = new Label();
		TextBox3 = new TextBox();
		TextBox2 = new TextBox();
		Label3 = new Label();
		Label2 = new Label();
		Label1 = new Label();
		TextBox1 = new TextBox();
		Button1 = new Button();
		Button2 = new Button();
		GroupBox2 = new GroupBox();
		ComboBox8 = new ComboBox();
		Label6 = new Label();
		CmbLang = new ComboBox();
		txtTcMM = new ComboBox();
		txtTcPM = new ComboBox();
		txtTcHH = new ComboBox();
		txtTZMMCur = new ComboBox();
		txtTZHHCur = new ComboBox();
		txtTZPMCur = new ComboBox();
		ComboBox5 = new ComboBox();
		ComboBox4 = new ComboBox();
		txtLatNSCur = new ComboBox();
		txtLatMMCur = new ComboBox();
		txtLatDDCur = new ComboBox();
		txtLonEWCur = new ComboBox();
		txtLonMMCur = new ComboBox();
		txtLonDDCur = new ComboBox();
		ComboBox1 = new ComboBox();
		Button3 = new Button();
		GroupBox3 = new GroupBox();
		Label8 = new Label();
		Label7 = new Label();
		Button4 = new Button();
		ComboBox2 = new ComboBox();
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox2).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)GroupBox1).Controls.Add((Control)(object)Label4);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox4);
		((Control)GroupBox1).Controls.Add((Control)(object)Label5);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox3);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox2);
		((Control)GroupBox1).Controls.Add((Control)(object)Label3);
		((Control)GroupBox1).Controls.Add((Control)(object)Label2);
		((Control)GroupBox1).Controls.Add((Control)(object)Label1);
		((Control)GroupBox1).Controls.Add((Control)(object)TextBox1);
		GroupBox groupBox = GroupBox1;
		Point location = new Point(8, 6);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		Size size = new Size(416, 193);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 0;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "User Details";
		Label4.AutoSize = true;
		Label label = Label4;
		location = new Point(9, 162);
		((Control)label).Location = location;
		((Control)Label4).Name = "Label4";
		Label label2 = Label4;
		size = new Size(58, 13);
		((Control)label2).Size = size;
		((Control)Label4).TabIndex = 9;
		Label4.Text = "Phone No:";
		TextBox textBox = TextBox4;
		location = new Point(98, 159);
		((Control)textBox).Location = location;
		((Control)TextBox4).Name = "TextBox4";
		TextBox textBox2 = TextBox4;
		size = new Size(305, 20);
		((Control)textBox2).Size = size;
		((Control)TextBox4).TabIndex = 3;
		Label5.AutoSize = true;
		Label label3 = Label5;
		location = new Point(9, 23);
		((Control)label3).Location = location;
		((Control)Label5).Name = "Label5";
		Label label4 = Label5;
		size = new Size(256, 13);
		((Control)label4).Size = size;
		((Control)Label5).TabIndex = 1;
		Label5.Text = "Enter Your Details and Astrology center details below";
		TextBox textBox3 = TextBox3;
		location = new Point(98, 121);
		((Control)textBox3).Location = location;
		((Control)TextBox3).Name = "TextBox3";
		TextBox textBox4 = TextBox3;
		size = new Size(305, 20);
		((Control)textBox4).Size = size;
		((Control)TextBox3).TabIndex = 2;
		TextBox textBox5 = TextBox2;
		location = new Point(98, 84);
		((Control)textBox5).Location = location;
		((Control)TextBox2).Name = "TextBox2";
		TextBox textBox6 = TextBox2;
		size = new Size(305, 20);
		((Control)textBox6).Size = size;
		((Control)TextBox2).TabIndex = 1;
		Label3.AutoSize = true;
		Label label5 = Label3;
		location = new Point(9, 124);
		((Control)label5).Location = location;
		((Control)Label3).Name = "Label3";
		Label label6 = Label3;
		size = new Size(45, 13);
		((Control)label6).Size = size;
		((Control)Label3).TabIndex = 5;
		Label3.Text = "Address";
		Label2.AutoSize = true;
		Label label7 = Label2;
		location = new Point(9, 86);
		((Control)label7).Location = location;
		((Control)Label2).Name = "Label2";
		Label label8 = Label2;
		size = new Size(69, 13);
		((Control)label8).Size = size;
		((Control)Label2).TabIndex = 4;
		Label2.Text = "Center Name";
		Label1.AutoSize = true;
		Label label9 = Label1;
		location = new Point(9, 52);
		((Control)label9).Location = location;
		((Control)Label1).Name = "Label1";
		Label label10 = Label1;
		size = new Size(85, 13);
		((Control)label10).Size = size;
		((Control)Label1).TabIndex = 3;
		Label1.Text = "Astrologer Name";
		TextBox textBox7 = TextBox1;
		location = new Point(98, 48);
		((Control)textBox7).Location = location;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox8 = TextBox1;
		size = new Size(305, 20);
		((Control)textBox8).Size = size;
		((Control)TextBox1).TabIndex = 0;
		Button button = Button1;
		location = new Point(270, 362);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 3;
		((ButtonBase)Button1).Text = "Close";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		Button button3 = Button2;
		location = new Point(106, 362);
		((Control)button3).Location = location;
		((Control)Button2).Name = "Button2";
		Button button4 = Button2;
		size = new Size(75, 23);
		((Control)button4).Size = size;
		((Control)Button2).TabIndex = 2;
		((ButtonBase)Button2).Text = "Update";
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox8);
		((Control)GroupBox2).Controls.Add((Control)(object)Label6);
		((Control)GroupBox2).Controls.Add((Control)(object)CmbLang);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTcMM);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTcPM);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTcHH);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZHHCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtTZPMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox5);
		((Control)GroupBox2).Controls.Add((Control)(object)ComboBox4);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLatNSCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLatMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLatDDCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLonEWCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLonMMCur);
		((Control)GroupBox2).Controls.Add((Control)(object)txtLonDDCur);
		GroupBox groupBox3 = GroupBox2;
		location = new Point(11, 260);
		((Control)groupBox3).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox4 = GroupBox2;
		size = new Size(413, 97);
		((Control)groupBox4).Size = size;
		((Control)GroupBox2).TabIndex = 1;
		GroupBox2.TabStop = false;
		GroupBox2.Text = "Latitude / Longitute";
		ComboBox8.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox8.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox8).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		ComboBox8.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox8).FormattingEnabled = true;
		ComboBox comboBox = ComboBox8;
		location = new Point(112, 59);
		((Control)comboBox).Location = location;
		((Control)ComboBox8).Name = "ComboBox8";
		ComboBox comboBox2 = ComboBox8;
		size = new Size(75, 22);
		((Control)comboBox2).Size = size;
		((Control)ComboBox8).TabIndex = 14;
		Label6.AutoSize = true;
		Label label11 = Label6;
		location = new Point(189, 64);
		((Control)label11).Location = location;
		((Control)Label6).Name = "Label6";
		Label label12 = Label6;
		size = new Size(55, 13);
		((Control)label12).Size = size;
		((Control)Label6).TabIndex = 10;
		Label6.Text = "Language";
		((Control)CmbLang).Font = new Font("Franklin Gothic Medium", 9f);
		((ListControl)CmbLang).FormattingEnabled = true;
		CmbLang.Items.AddRange(new object[2] { "English", "Tamil" });
		ComboBox cmbLang = CmbLang;
		location = new Point(247, 59);
		((Control)cmbLang).Location = location;
		((Control)CmbLang).Name = "CmbLang";
		ComboBox cmbLang2 = CmbLang;
		size = new Size(64, 24);
		((Control)cmbLang2).Size = size;
		((Control)CmbLang).TabIndex = 15;
		CmbLang.Text = "Tamil";
		txtTcMM.BackColor = Color.FromArgb(192, 255, 255);
		txtTcMM.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcMM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcMM.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcMM).FormattingEnabled = true;
		ComboBox obj = txtTcMM;
		location = new Point(74, 61);
		((Control)obj).Location = location;
		((Control)txtTcMM).Name = "txtTcMM";
		ComboBox obj2 = txtTcMM;
		size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)txtTcMM).TabIndex = 13;
		txtTcMM.Text = "00";
		txtTcPM.BackColor = Color.FromArgb(192, 255, 255);
		txtTcPM.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcPM).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcPM.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcPM).FormattingEnabled = true;
		ComboBox obj3 = txtTcPM;
		location = new Point(24, 61);
		((Control)obj3).Location = location;
		((Control)txtTcPM).Name = "txtTcPM";
		ComboBox obj4 = txtTcPM;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)txtTcPM).TabIndex = 11;
		txtTcPM.Text = "+";
		txtTcHH.BackColor = Color.FromArgb(192, 255, 255);
		txtTcHH.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTcHH).Font = new Font("Bookman Old Style", 9f, (FontStyle)1);
		txtTcHH.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTcHH).FormattingEnabled = true;
		ComboBox obj5 = txtTcHH;
		location = new Point(49, 61);
		((Control)obj5).Location = location;
		((Control)txtTcHH).Name = "txtTcHH";
		ComboBox obj6 = txtTcHH;
		size = new Size(25, 22);
		((Control)obj6).Size = size;
		((Control)txtTcHH).TabIndex = 12;
		txtTcHH.Text = "00";
		txtTZMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZMMCur).Font = new Font("Calibri", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZMMCur).FormattingEnabled = true;
		ComboBox obj7 = txtTZMMCur;
		location = new Point(359, 24);
		((Control)obj7).Location = location;
		((Control)txtTZMMCur).Name = "txtTZMMCur";
		ComboBox obj8 = txtTZMMCur;
		size = new Size(35, 22);
		((Control)obj8).Size = size;
		((Control)txtTZMMCur).TabIndex = 10;
		txtTZHHCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZHHCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZHHCur).Font = new Font("Calibri", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZHHCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZHHCur).FormattingEnabled = true;
		ComboBox obj9 = txtTZHHCur;
		location = new Point(334, 24);
		((Control)obj9).Location = location;
		((Control)txtTZHHCur).Name = "txtTZHHCur";
		ComboBox obj10 = txtTZHHCur;
		size = new Size(25, 22);
		((Control)obj10).Size = size;
		((Control)txtTZHHCur).TabIndex = 9;
		txtTZPMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtTZPMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtTZPMCur).Font = new Font("Calibri", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtTZPMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtTZPMCur).FormattingEnabled = true;
		ComboBox obj11 = txtTZPMCur;
		location = new Point(309, 24);
		((Control)obj11).Location = location;
		((Control)txtTZPMCur).Name = "txtTZPMCur";
		ComboBox obj12 = txtTZPMCur;
		size = new Size(25, 22);
		((Control)obj12).Size = size;
		((Control)txtTZPMCur).TabIndex = 8;
		ComboBox5.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox5.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox5).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox5.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox5).FormattingEnabled = true;
		ComboBox comboBox3 = ComboBox5;
		location = new Point(212, 25);
		((Control)comboBox3).Location = location;
		((Control)ComboBox5).Name = "ComboBox5";
		ComboBox comboBox4 = ComboBox5;
		size = new Size(25, 22);
		((Control)comboBox4).Size = size;
		((Control)ComboBox5).TabIndex = 6;
		ComboBox5.Text = "00";
		ComboBox4.BackColor = Color.FromArgb(192, 255, 255);
		ComboBox4.DropDownStyle = (ComboBoxStyle)0;
		((Control)ComboBox4).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		ComboBox4.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)ComboBox4).FormattingEnabled = true;
		ComboBox comboBox5 = ComboBox4;
		location = new Point(76, 25);
		((Control)comboBox5).Location = location;
		((Control)ComboBox4).Name = "ComboBox4";
		ComboBox comboBox6 = ComboBox4;
		size = new Size(25, 22);
		((Control)comboBox6).Size = size;
		((Control)ComboBox4).TabIndex = 2;
		ComboBox4.Text = "00";
		txtLatNSCur.BackColor = Color.FromArgb(192, 255, 255);
		((Control)txtLatNSCur).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatNSCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatNSCur).FormattingEnabled = true;
		txtLatNSCur.Items.AddRange(new object[2] { "N", "S" });
		ComboBox obj13 = txtLatNSCur;
		location = new Point(101, 25);
		((Control)obj13).Location = location;
		((Control)txtLatNSCur).Name = "txtLatNSCur";
		ComboBox obj14 = txtLatNSCur;
		size = new Size(48, 22);
		((Control)obj14).Size = size;
		((Control)txtLatNSCur).TabIndex = 3;
		txtLatMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatMMCur).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatMMCur).FormattingEnabled = true;
		ComboBox obj15 = txtLatMMCur;
		location = new Point(51, 25);
		((Control)obj15).Location = location;
		((Control)txtLatMMCur).Name = "txtLatMMCur";
		ComboBox obj16 = txtLatMMCur;
		size = new Size(25, 22);
		((Control)obj16).Size = size;
		((Control)txtLatMMCur).TabIndex = 1;
		txtLatDDCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLatDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLatDDCur).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLatDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLatDDCur).FormattingEnabled = true;
		ComboBox obj17 = txtLatDDCur;
		location = new Point(24, 25);
		((Control)obj17).Location = location;
		((Control)txtLatDDCur).Name = "txtLatDDCur";
		ComboBox obj18 = txtLatDDCur;
		size = new Size(27, 22);
		((Control)obj18).Size = size;
		((Control)txtLatDDCur).TabIndex = 0;
		txtLonEWCur.BackColor = Color.FromArgb(192, 255, 255);
		((Control)txtLonEWCur).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonEWCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonEWCur).FormattingEnabled = true;
		ComboBox obj19 = txtLonEWCur;
		location = new Point(237, 25);
		((Control)obj19).Location = location;
		((Control)txtLonEWCur).Name = "txtLonEWCur";
		ComboBox obj20 = txtLonEWCur;
		size = new Size(50, 22);
		((Control)obj20).Size = size;
		((Control)txtLonEWCur).TabIndex = 7;
		txtLonMMCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonMMCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonMMCur).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonMMCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonMMCur).FormattingEnabled = true;
		ComboBox obj21 = txtLonMMCur;
		location = new Point(187, 25);
		((Control)obj21).Location = location;
		((Control)txtLonMMCur).Name = "txtLonMMCur";
		ComboBox obj22 = txtLonMMCur;
		size = new Size(25, 22);
		((Control)obj22).Size = size;
		((Control)txtLonMMCur).TabIndex = 5;
		txtLonDDCur.BackColor = Color.FromArgb(192, 255, 255);
		txtLonDDCur.DropDownStyle = (ComboBoxStyle)0;
		((Control)txtLonDDCur).Font = new Font("Calibri", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		txtLonDDCur.ForeColor = Color.FromArgb(0, 0, 192);
		((ListControl)txtLonDDCur).FormattingEnabled = true;
		ComboBox obj23 = txtLonDDCur;
		location = new Point(155, 25);
		((Control)obj23).Location = location;
		((Control)txtLonDDCur).Name = "txtLonDDCur";
		ComboBox obj24 = txtLonDDCur;
		size = new Size(32, 22);
		((Control)obj24).Size = size;
		((Control)txtLonDDCur).TabIndex = 4;
		((Control)ComboBox1).Font = new Font("Franklin Gothic Medium", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)ComboBox1).FormattingEnabled = true;
		ComboBox1.Items.AddRange(new object[10] { "16", "17", "18", "19", "20", "21", "22", "23", "24", "25" });
		ComboBox comboBox7 = ComboBox1;
		location = new Point(82, 18);
		((Control)comboBox7).Location = location;
		((Control)ComboBox1).Name = "ComboBox1";
		ComboBox comboBox8 = ComboBox1;
		size = new Size(39, 24);
		((Control)comboBox8).Size = size;
		((Control)ComboBox1).TabIndex = 16;
		ComboBox1.Text = "16";
		Button button5 = Button3;
		location = new Point(133, 19);
		((Control)button5).Location = location;
		((Control)Button3).Name = "Button3";
		Button button6 = Button3;
		size = new Size(35, 23);
		((Control)button6).Size = size;
		((Control)Button3).TabIndex = 4;
		((ButtonBase)Button3).Text = "Set";
		((ButtonBase)Button3).UseVisualStyleBackColor = true;
		((Control)GroupBox3).Controls.Add((Control)(object)Label8);
		((Control)GroupBox3).Controls.Add((Control)(object)Label7);
		((Control)GroupBox3).Controls.Add((Control)(object)Button4);
		((Control)GroupBox3).Controls.Add((Control)(object)ComboBox2);
		((Control)GroupBox3).Controls.Add((Control)(object)Button3);
		((Control)GroupBox3).Controls.Add((Control)(object)ComboBox1);
		GroupBox groupBox5 = GroupBox3;
		location = new Point(11, 205);
		((Control)groupBox5).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox6 = GroupBox3;
		size = new Size(413, 49);
		((Control)groupBox6).Size = size;
		((Control)GroupBox3).TabIndex = 4;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "Table / Font Settings";
		Label8.AutoSize = true;
		Label label13 = Label8;
		location = new Point(200, 23);
		((Control)label13).Location = location;
		((Control)Label8).Name = "Label8";
		Label label14 = Label8;
		size = new Size(28, 13);
		((Control)label14).Size = size;
		((Control)Label8).TabIndex = 20;
		Label8.Text = "Font";
		Label7.AutoSize = true;
		Label label15 = Label7;
		location = new Point(21, 24);
		((Control)label15).Location = location;
		((Control)Label7).Name = "Label7";
		Label label16 = Label7;
		size = new Size(34, 13);
		((Control)label16).Size = size;
		((Control)Label7).TabIndex = 19;
		Label7.Text = "Table";
		Button button7 = Button4;
		location = new Point(308, 19);
		((Control)button7).Location = location;
		((Control)Button4).Name = "Button4";
		Button button8 = Button4;
		size = new Size(35, 23);
		((Control)button8).Size = size;
		((Control)Button4).TabIndex = 17;
		((ButtonBase)Button4).Text = "Set";
		((ButtonBase)Button4).UseVisualStyleBackColor = true;
		((Control)ComboBox2).Font = new Font("Franklin Gothic Medium", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((ListControl)ComboBox2).FormattingEnabled = true;
		ComboBox2.Items.AddRange(new object[9] { "6", "7", "8", "9", "10", "11", "12", "13", "14" });
		ComboBox comboBox9 = ComboBox2;
		location = new Point(257, 18);
		((Control)comboBox9).Location = location;
		((Control)ComboBox2).Name = "ComboBox2";
		ComboBox comboBox10 = ComboBox2;
		size = new Size(39, 24);
		((Control)comboBox10).Size = size;
		((Control)ComboBox2).TabIndex = 18;
		ComboBox2.Text = "6";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(431, 391);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)GroupBox3);
		((Control)this).Controls.Add((Control)(object)GroupBox2);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Name = "Setup_Wizard";
		((Form)this).Text = "Setup Wizard www.baskaraastrology.co.in";
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox2).PerformLayout();
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((Control)this).ResumeLayout(false);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_043e: Unknown result type (might be due to invalid IL or missing references)
		SQLiteConnection val = new SQLiteConnection();
		val.ConnectionString = "Data Source=filesplaces.sqlite3;";
		val.Open();
		SQLiteCommand val2 = val.CreateCommand();
		val2.CommandText = "UPDATE `Astrologer_Details` SET `Name`=@name,`CenterName`=@Center,`Address`=@Address,`PhoneNo`=@Phone,`LatDD`=@LatDD,`LatMM`=@LatMM,`LatSS`=@LatSS,`LatNS`=@LatNS,`LonDD`=@LonDD,`LonMM`=@LonMM,`LonSS`=@LonSS,`LonEW`=@LonEW,`TzHH`=@TzHH,`TzMM`=@TzMM,`TzPM`=@TzPM,`TcHH`=@TcHH,`TcMM`=@TcMM,`TcPM`=@TcPM,`Language`=@Lang;";
		val2.Parameters.Add("@name", DbType.AnsiStringFixedLength, 30);
		val2.Parameters.Add("@Center", DbType.AnsiStringFixedLength, 100);
		val2.Parameters.Add("@Address", DbType.AnsiStringFixedLength, 100);
		val2.Parameters.Add("@Phone", DbType.AnsiStringFixedLength, 20);
		val2.Parameters.Add("@LatDD", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LatMM", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LatSS", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LatNS", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LonDD", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LonMM", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LonSS", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@LonEW", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@TzHH", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@TzMM", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@TzPM", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@TcHH", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@TcMM", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@TcPM", DbType.AnsiStringFixedLength, 5);
		val2.Parameters.Add("@Lang", DbType.AnsiStringFixedLength, 10);
		val2.Parameters["@name"].Value = TextBox1.Text;
		val2.Parameters["@Center"].Value = TextBox2.Text;
		val2.Parameters["@Address"].Value = TextBox3.Text;
		val2.Parameters["@Phone"].Value = TextBox4.Text;
		val2.Parameters["@LatDD"].Value = txtLatDDCur.Text;
		val2.Parameters["@LatMM"].Value = txtLatMMCur.Text;
		val2.Parameters["@LatSS"].Value = ComboBox4.Text;
		val2.Parameters["@LatNS"].Value = txtLatNSCur.Text;
		val2.Parameters["@LonDD"].Value = txtLonDDCur.Text;
		val2.Parameters["@LonMM"].Value = txtLonMMCur.Text;
		val2.Parameters["@LonSS"].Value = ComboBox5.Text;
		val2.Parameters["@LonEW"].Value = txtLonEWCur.Text;
		val2.Parameters["@TzHH"].Value = txtTZHHCur.Text;
		val2.Parameters["@TzMM"].Value = txtTZMMCur.Text;
		val2.Parameters["@TzPM"].Value = txtTZPMCur.Text;
		val2.Parameters["@TcHH"].Value = txtTcHH.Text;
		val2.Parameters["@TcMM"].Value = txtTcMM.Text;
		val2.Parameters["@TcPM"].Value = txtTcPM.Text;
		val2.Parameters["@Lang"].Value = CmbLang.Text;
		val2.ExecuteNonQuery();
		((Component)(object)val).Dispose();
		val.Close();
		Interaction.MsgBox((object)"Data successfully updated", (MsgBoxStyle)64, (object)null);
	}

	private void Setup_Wizard_Load(object sender, EventArgs e)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Expected O, but got Unknown
		ComboBox1.Text = Conversions.ToString(MySettingsProperty.Settings.height);
		ComboBox2.Text = Conversions.ToString(MySettingsProperty.Settings.Font_Set);
		string text = "SELECT * FROM `Astrologer_Details`;";
		string text2 = "Data Source=filesplaces.sqlite3";
		dataAdapter = new SQLiteDataAdapter(text, text2);
		SQLiteCommandBuilder val = new SQLiteCommandBuilder(dataAdapter);
		DataTable dataTable = new DataTable();
		((DbDataAdapter)(object)dataAdapter).Fill(dataTable);
		TextBox1.Text = Conversions.ToString(dataTable.Rows[0][0]);
		TextBox2.Text = Conversions.ToString(dataTable.Rows[0][1]);
		TextBox3.Text = Conversions.ToString(dataTable.Rows[0][2]);
		TextBox4.Text = Conversions.ToString(dataTable.Rows[0][3]);
		txtLatDDCur.Text = Conversions.ToString(dataTable.Rows[0][4]);
		txtLatMMCur.Text = Conversions.ToString(dataTable.Rows[0][5]);
		txtLatNSCur.Text = dataTable.Rows[0][7].ToString();
		txtLonDDCur.Text = Conversions.ToString(dataTable.Rows[0][8]);
		txtLonMMCur.Text = Conversions.ToString(dataTable.Rows[0][9]);
		txtLonEWCur.Text = dataTable.Rows[0][11].ToString();
		txtTZPMCur.Text = dataTable.Rows[0][14].ToString();
		txtTZHHCur.Text = Conversions.ToString(dataTable.Rows[0][12]);
		txtTZMMCur.Text = Conversions.ToString(dataTable.Rows[0][13]);
		txtTcPM.Text = dataTable.Rows[0][17].ToString();
		txtTcHH.Text = Conversions.ToString(dataTable.Rows[0][15]);
		txtTcMM.Text = Conversions.ToString(dataTable.Rows[0][16]);
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		MySettingsProperty.Settings.height = Conversions.ToInteger(Conversion.Int((object)ComboBox1.Text));
		MyProject.Forms.FrmMain.font_size = MySettingsProperty.Settings.height;
		Interaction.MsgBox((object)"Table Row Height Changed Close and Reopen Main Form", (MsgBoxStyle)64, (object)"Baskara Astrology");
	}

	private void Button4_Click(object sender, EventArgs e)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		MySettingsProperty.Settings.Font_Set = Conversions.ToDouble(Conversion.Int((object)ComboBox2.Text));
		MyProject.Forms.FrmMain.font_size = (float)MySettingsProperty.Settings.Font_Set;
		Interaction.MsgBox((object)"Font Size changed Close and Reopen Main Form", (MsgBoxStyle)64, (object)"Baskara Astrology");
	}
}
