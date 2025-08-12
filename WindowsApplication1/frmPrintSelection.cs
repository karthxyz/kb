using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmPrintSelection : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("CheckBox7")]
	private CheckBox _CheckBox7;

	[AccessedThroughProperty("CheckBox6")]
	private CheckBox _CheckBox6;

	[AccessedThroughProperty("CheckBox5")]
	private CheckBox _CheckBox5;

	[AccessedThroughProperty("CheckBox4")]
	private CheckBox _CheckBox4;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("RadioButton9")]
	private RadioButton _RadioButton9;

	[AccessedThroughProperty("RadioButton8")]
	private RadioButton _RadioButton8;

	[AccessedThroughProperty("RadioButton7")]
	private RadioButton _RadioButton7;

	[AccessedThroughProperty("RadioButton6")]
	private RadioButton _RadioButton6;

	[AccessedThroughProperty("RadioButton5")]
	private RadioButton _RadioButton5;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	[AccessedThroughProperty("RadioButton3")]
	private RadioButton _RadioButton3;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("CheckBox8")]
	private CheckBox _CheckBox8;

	[AccessedThroughProperty("CheckBox15")]
	private CheckBox _CheckBox15;

	[AccessedThroughProperty("CheckBox14")]
	private CheckBox _CheckBox14;

	[AccessedThroughProperty("CheckBox13")]
	private CheckBox _CheckBox13;

	[AccessedThroughProperty("CheckBox12")]
	private CheckBox _CheckBox12;

	[AccessedThroughProperty("CheckBox11")]
	private CheckBox _CheckBox11;

	[AccessedThroughProperty("CheckBox10")]
	private CheckBox _CheckBox10;

	[AccessedThroughProperty("CheckBox9")]
	private CheckBox _CheckBox9;

	[AccessedThroughProperty("CheckBox16")]
	private CheckBox _CheckBox16;

	[AccessedThroughProperty("CheckBox17")]
	private CheckBox _CheckBox17;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Panel2")]
	private Panel _Panel2;

	[AccessedThroughProperty("CheckBox18")]
	private CheckBox _CheckBox18;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("CheckBox19")]
	private CheckBox _CheckBox19;

	[AccessedThroughProperty("SaveFileDialog1")]
	private SaveFileDialog _SaveFileDialog1;

	private int calc_pages;

	public int[] PrintSelection;

	public int Dasa_Selection;

	public int Bhu_Selection;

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

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox1_CheckedChanged;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged -= eventHandler;
			}
			_CheckBox1 = value;
			if (_CheckBox1 != null)
			{
				_CheckBox1.CheckedChanged += eventHandler;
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

	internal virtual CheckBox CheckBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox7_CheckedChanged;
			if (_CheckBox7 != null)
			{
				_CheckBox7.CheckedChanged -= eventHandler;
			}
			_CheckBox7 = value;
			if (_CheckBox7 != null)
			{
				_CheckBox7.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual CheckBox CheckBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox6_CheckedChanged;
			if (_CheckBox6 != null)
			{
				_CheckBox6.CheckedChanged -= eventHandler;
			}
			_CheckBox6 = value;
			if (_CheckBox6 != null)
			{
				_CheckBox6.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual CheckBox CheckBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox5_CheckedChanged;
			if (_CheckBox5 != null)
			{
				_CheckBox5.CheckedChanged -= eventHandler;
			}
			_CheckBox5 = value;
			if (_CheckBox5 != null)
			{
				_CheckBox5.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual CheckBox CheckBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox4_CheckedChanged;
			if (_CheckBox4 != null)
			{
				_CheckBox4.CheckedChanged -= eventHandler;
			}
			_CheckBox4 = value;
			if (_CheckBox4 != null)
			{
				_CheckBox4.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox3_CheckedChanged;
			if (_CheckBox3 != null)
			{
				_CheckBox3.CheckedChanged -= eventHandler;
			}
			_CheckBox3 = value;
			if (_CheckBox3 != null)
			{
				_CheckBox3.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox2_CheckedChanged;
			if (_CheckBox2 != null)
			{
				_CheckBox2.CheckedChanged -= eventHandler;
			}
			_CheckBox2 = value;
			if (_CheckBox2 != null)
			{
				_CheckBox2.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton9
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton9_CheckedChanged;
			if (_RadioButton9 != null)
			{
				_RadioButton9.CheckedChanged -= eventHandler;
			}
			_RadioButton9 = value;
			if (_RadioButton9 != null)
			{
				_RadioButton9.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton8
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton8_CheckedChanged;
			if (_RadioButton8 != null)
			{
				_RadioButton8.CheckedChanged -= eventHandler;
			}
			_RadioButton8 = value;
			if (_RadioButton8 != null)
			{
				_RadioButton8.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton7
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton7_CheckedChanged;
			if (_RadioButton7 != null)
			{
				_RadioButton7.CheckedChanged -= eventHandler;
			}
			_RadioButton7 = value;
			if (_RadioButton7 != null)
			{
				_RadioButton7.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton6
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton6_CheckedChanged;
			if (_RadioButton6 != null)
			{
				_RadioButton6.CheckedChanged -= eventHandler;
			}
			_RadioButton6 = value;
			if (_RadioButton6 != null)
			{
				_RadioButton6.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton5
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton5_CheckedChanged;
			if (_RadioButton5 != null)
			{
				_RadioButton5.CheckedChanged -= eventHandler;
			}
			_RadioButton5 = value;
			if (_RadioButton5 != null)
			{
				_RadioButton5.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton4_CheckedChanged;
			if (_RadioButton4 != null)
			{
				_RadioButton4.CheckedChanged -= eventHandler;
			}
			_RadioButton4 = value;
			if (_RadioButton4 != null)
			{
				_RadioButton4.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton3_CheckedChanged;
			if (_RadioButton3 != null)
			{
				_RadioButton3.CheckedChanged -= eventHandler;
			}
			_RadioButton3 = value;
			if (_RadioButton3 != null)
			{
				_RadioButton3.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton2_CheckedChanged;
			if (_RadioButton2 != null)
			{
				_RadioButton2.CheckedChanged -= eventHandler;
			}
			_RadioButton2 = value;
			if (_RadioButton2 != null)
			{
				_RadioButton2.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = RadioButton1_CheckedChanged;
			if (_RadioButton1 != null)
			{
				_RadioButton1.CheckedChanged -= eventHandler;
			}
			_RadioButton1 = value;
			if (_RadioButton1 != null)
			{
				_RadioButton1.CheckedChanged += eventHandler;
			}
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

	internal virtual CheckBox CheckBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox8 = value;
		}
	}

	internal virtual CheckBox CheckBox15
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox15 = value;
		}
	}

	internal virtual CheckBox CheckBox14
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox14 = value;
		}
	}

	internal virtual CheckBox CheckBox13
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox13 = value;
		}
	}

	internal virtual CheckBox CheckBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox12 = value;
		}
	}

	internal virtual CheckBox CheckBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox11 = value;
		}
	}

	internal virtual CheckBox CheckBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox10 = value;
		}
	}

	internal virtual CheckBox CheckBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox9 = value;
		}
	}

	internal virtual CheckBox CheckBox16
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox16 = value;
		}
	}

	internal virtual CheckBox CheckBox17
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox17_CheckedChanged;
			if (_CheckBox17 != null)
			{
				_CheckBox17.CheckedChanged -= eventHandler;
			}
			_CheckBox17 = value;
			if (_CheckBox17 != null)
			{
				_CheckBox17.CheckedChanged += eventHandler;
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

	internal virtual CheckBox CheckBox18
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox18_CheckedChanged;
			if (_CheckBox18 != null)
			{
				_CheckBox18.CheckedChanged -= eventHandler;
			}
			_CheckBox18 = value;
			if (_CheckBox18 != null)
			{
				_CheckBox18.CheckedChanged += eventHandler;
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

	internal virtual CheckBox CheckBox19
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			EventHandler eventHandler = CheckBox19_CheckedChanged;
			if (_CheckBox19 != null)
			{
				_CheckBox19.CheckedChanged -= eventHandler;
			}
			_CheckBox19 = value;
			if (_CheckBox19 != null)
			{
				_CheckBox19.CheckedChanged += eventHandler;
			}
		}
	}

	internal virtual SaveFileDialog SaveFileDialog1
	{
		[DebuggerNonUserCode]
		get
		{
			return _SaveFileDialog1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			CancelEventHandler cancelEventHandler = SaveFileDialog1_FileOk;
			if (_SaveFileDialog1 != null)
			{
				((FileDialog)_SaveFileDialog1).FileOk -= cancelEventHandler;
			}
			_SaveFileDialog1 = value;
			if (_SaveFileDialog1 != null)
			{
				((FileDialog)_SaveFileDialog1).FileOk += cancelEventHandler;
			}
		}
	}

	public frmPrintSelection()
	{
		((Form)this).Load += frmPrintSelection_Load;
		((Control)this).Enter += frmPrintSelection_Enter;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		PrintSelection = new int[21];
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
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected O, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected O, but got Unknown
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected O, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected O, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected O, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Expected O, but got Unknown
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Expected O, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Expected O, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected O, but got Unknown
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected O, but got Unknown
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Expected O, but got Unknown
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Expected O, but got Unknown
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Expected O, but got Unknown
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Expected O, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected O, but got Unknown
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cc: Expected O, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		//IL_01da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e4: Expected O, but got Unknown
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f0: Expected O, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected O, but got Unknown
		//IL_0414: Unknown result type (might be due to invalid IL or missing references)
		//IL_041e: Expected O, but got Unknown
		//IL_04dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Expected O, but got Unknown
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0660: Expected O, but got Unknown
		//IL_0706: Unknown result type (might be due to invalid IL or missing references)
		//IL_0710: Expected O, but got Unknown
		//IL_07b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07be: Expected O, but got Unknown
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Expected O, but got Unknown
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Expected O, but got Unknown
		//IL_09be: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c8: Expected O, but got Unknown
		//IL_0a6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Expected O, but got Unknown
		//IL_0b18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b22: Expected O, but got Unknown
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcc: Expected O, but got Unknown
		//IL_0c6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c76: Expected O, but got Unknown
		//IL_0d30: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3a: Expected O, but got Unknown
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea6: Expected O, but got Unknown
		//IL_0f4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f59: Expected O, but got Unknown
		//IL_0ffc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1006: Expected O, but got Unknown
		//IL_10a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b3: Expected O, but got Unknown
		//IL_1156: Unknown result type (might be due to invalid IL or missing references)
		//IL_1160: Expected O, but got Unknown
		//IL_1203: Unknown result type (might be due to invalid IL or missing references)
		//IL_120d: Expected O, but got Unknown
		//IL_12ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_12b7: Expected O, but got Unknown
		//IL_1357: Unknown result type (might be due to invalid IL or missing references)
		//IL_1361: Expected O, but got Unknown
		//IL_1401: Unknown result type (might be due to invalid IL or missing references)
		//IL_140b: Expected O, but got Unknown
		//IL_14b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14c2: Expected O, but got Unknown
		//IL_1631: Unknown result type (might be due to invalid IL or missing references)
		//IL_163b: Expected O, but got Unknown
		//IL_16ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_16f9: Expected O, but got Unknown
		//IL_179c: Unknown result type (might be due to invalid IL or missing references)
		//IL_17a6: Expected O, but got Unknown
		//IL_1849: Unknown result type (might be due to invalid IL or missing references)
		//IL_1853: Expected O, but got Unknown
		//IL_18f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1900: Expected O, but got Unknown
		//IL_19a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ad: Expected O, but got Unknown
		//IL_1a4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a57: Expected O, but got Unknown
		//IL_1af7: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b01: Expected O, but got Unknown
		//IL_1ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bab: Expected O, but got Unknown
		//IL_1c65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c6f: Expected O, but got Unknown
		//IL_1d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d39: Expected O, but got Unknown
		//IL_1d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d66: Expected O, but got Unknown
		//IL_1e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e24: Expected O, but got Unknown
		//IL_1ee4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eee: Expected O, but got Unknown
		//IL_1f11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f1b: Expected O, but got Unknown
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(frmPrintSelection));
		Panel1 = new Panel();
		Button4 = new Button();
		Button3 = new Button();
		Label1 = new Label();
		GroupBox1 = new GroupBox();
		CheckBox19 = new CheckBox();
		CheckBox18 = new CheckBox();
		CheckBox17 = new CheckBox();
		CheckBox7 = new CheckBox();
		CheckBox6 = new CheckBox();
		CheckBox5 = new CheckBox();
		CheckBox4 = new CheckBox();
		CheckBox3 = new CheckBox();
		CheckBox2 = new CheckBox();
		CheckBox1 = new CheckBox();
		GroupBox2 = new GroupBox();
		RadioButton9 = new RadioButton();
		RadioButton8 = new RadioButton();
		RadioButton7 = new RadioButton();
		RadioButton6 = new RadioButton();
		RadioButton5 = new RadioButton();
		RadioButton4 = new RadioButton();
		RadioButton3 = new RadioButton();
		RadioButton2 = new RadioButton();
		RadioButton1 = new RadioButton();
		GroupBox3 = new GroupBox();
		CheckBox16 = new CheckBox();
		CheckBox15 = new CheckBox();
		CheckBox14 = new CheckBox();
		CheckBox13 = new CheckBox();
		CheckBox12 = new CheckBox();
		CheckBox11 = new CheckBox();
		CheckBox10 = new CheckBox();
		CheckBox9 = new CheckBox();
		CheckBox8 = new CheckBox();
		Button1 = new Button();
		Label2 = new Label();
		Button2 = new Button();
		Panel2 = new Panel();
		SaveFileDialog1 = new SaveFileDialog();
		((Control)Panel1).SuspendLayout();
		((Control)GroupBox1).SuspendLayout();
		((Control)GroupBox2).SuspendLayout();
		((Control)GroupBox3).SuspendLayout();
		((Control)this).SuspendLayout();
		((Control)Panel1).BackColor = Color.FromArgb(192, 255, 255);
		((Control)Panel1).Controls.Add((Control)(object)Button4);
		((Control)Panel1).Controls.Add((Control)(object)Button3);
		((Control)Panel1).Controls.Add((Control)(object)Label1);
		((Control)Panel1).Dock = (DockStyle)1;
		Panel panel = Panel1;
		Point location = new Point(0, 0);
		((Control)panel).Location = location;
		((Control)Panel1).Name = "Panel1";
		Panel panel2 = Panel1;
		Size size = new Size(621, 51);
		((Control)panel2).Size = size;
		((Control)Panel1).TabIndex = 0;
		((ButtonBase)Button4).BackColor = Color.FromArgb(255, 255, 192);
		((ButtonBase)Button4).FlatStyle = (FlatStyle)0;
		((Control)Button4).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button4).ForeColor = Color.Blue;
		((ButtonBase)Button4).ImageAlign = (ContentAlignment)16;
		Button button = Button4;
		location = new Point(563, 12);
		((Control)button).Location = location;
		((Control)Button4).Name = "Button4";
		Button button2 = Button4;
		size = new Size(46, 27);
		((Control)button2).Size = size;
		((Control)Button4).TabIndex = 9;
		((ButtonBase)Button4).Text = "Pdf";
		((ButtonBase)Button4).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)Button4).UseVisualStyleBackColor = false;
		((ButtonBase)Button3).BackColor = Color.FromArgb(255, 255, 192);
		((ButtonBase)Button3).FlatStyle = (FlatStyle)0;
		((Control)Button3).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button3).ForeColor = Color.Blue;
		((ButtonBase)Button3).ImageAlign = (ContentAlignment)16;
		Button button3 = Button3;
		location = new Point(280, 16);
		((Control)button3).Location = location;
		((Control)Button3).Name = "Button3";
		Button button4 = Button3;
		size = new Size(91, 23);
		((Control)button4).Size = size;
		((Control)Button3).TabIndex = 9;
		((ButtonBase)Button3).Text = "Select All";
		((ButtonBase)Button3).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)Button3).UseVisualStyleBackColor = false;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Tahoma", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.Blue;
		Label label = Label1;
		location = new Point(24, 13);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(150, 23);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 0;
		Label1.Text = "Print Selection";
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox19);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox18);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox17);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox7);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox6);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox5);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox4);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox3);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox2);
		((Control)GroupBox1).Controls.Add((Control)(object)CheckBox1);
		((Control)GroupBox1).Font = new Font("Tahoma", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)GroupBox1).ForeColor = Color.DarkRed;
		GroupBox groupBox = GroupBox1;
		location = new Point(28, 58);
		((Control)groupBox).Location = location;
		((Control)GroupBox1).Name = "GroupBox1";
		GroupBox groupBox2 = GroupBox1;
		size = new Size(183, 261);
		((Control)groupBox2).Size = size;
		((Control)GroupBox1).TabIndex = 1;
		GroupBox1.TabStop = false;
		GroupBox1.Text = "Page Selection";
		((ButtonBase)CheckBox19).AutoSize = true;
		((Control)CheckBox19).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox19).ForeColor = Color.Black;
		CheckBox checkBox = CheckBox19;
		location = new Point(29, 96);
		((Control)checkBox).Location = location;
		((Control)CheckBox19).Name = "CheckBox19";
		CheckBox checkBox2 = CheckBox19;
		size = new Size(136, 17);
		((Control)checkBox2).Size = size;
		((Control)CheckBox19).TabIndex = 9;
		((ButtonBase)CheckBox19).Text = "Lagna Dasa Change(1)";
		((ButtonBase)CheckBox19).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox18).AutoSize = true;
		((Control)CheckBox18).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox18).ForeColor = Color.Black;
		CheckBox checkBox3 = CheckBox18;
		location = new Point(29, 238);
		((Control)checkBox3).Location = location;
		((Control)CheckBox18).Name = "CheckBox18";
		CheckBox checkBox4 = CheckBox18;
		size = new Size(147, 17);
		((Control)checkBox4).Size = size;
		((Control)CheckBox18).TabIndex = 8;
		((ButtonBase)CheckBox18).Text = "Outer Effect & Aspects (1)";
		((ButtonBase)CheckBox18).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox17).AutoSize = true;
		((Control)CheckBox17).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox17).ForeColor = Color.Black;
		CheckBox checkBox5 = CheckBox17;
		location = new Point(29, 166);
		((Control)checkBox5).Location = location;
		((Control)CheckBox17).Name = "CheckBox17";
		CheckBox checkBox6 = CheckBox17;
		size = new Size(96, 17);
		((Control)checkBox6).Size = size;
		((Control)CheckBox17).TabIndex = 7;
		((ButtonBase)CheckBox17).Text = "Next Dasa  (3)";
		((ButtonBase)CheckBox17).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox7).AutoSize = true;
		((Control)CheckBox7).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox7).ForeColor = Color.Black;
		CheckBox checkBox7 = CheckBox7;
		location = new Point(29, 215);
		((Control)checkBox7).Location = location;
		((Control)CheckBox7).Name = "CheckBox7";
		CheckBox checkBox8 = CheckBox7;
		size = new Size(99, 17);
		((Control)checkBox8).Size = size;
		((Control)CheckBox7).TabIndex = 6;
		((ButtonBase)CheckBox7).Text = "Lagna Dasa (1)";
		((ButtonBase)CheckBox7).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox6).AutoSize = true;
		((Control)CheckBox6).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox6).ForeColor = Color.Black;
		CheckBox checkBox9 = CheckBox6;
		location = new Point(29, 192);
		((Control)checkBox9).Location = location;
		((Control)CheckBox6).Name = "CheckBox6";
		CheckBox checkBox10 = CheckBox6;
		size = new Size(94, 17);
		((Control)checkBox10).Size = size;
		((Control)CheckBox6).TabIndex = 5;
		((ButtonBase)CheckBox6).Text = "Bhuti Page (1)";
		((ButtonBase)CheckBox6).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox5).AutoSize = true;
		((Control)CheckBox5).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox5).ForeColor = Color.Black;
		CheckBox checkBox11 = CheckBox5;
		location = new Point(29, 142);
		((Control)checkBox11).Location = location;
		((Control)CheckBox5).Name = "CheckBox5";
		CheckBox checkBox12 = CheckBox5;
		size = new Size(94, 17);
		((Control)checkBox12).Size = size;
		((Control)CheckBox5).TabIndex = 4;
		((ButtonBase)CheckBox5).Text = "Dasa Page (3)";
		((ButtonBase)CheckBox5).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox4).AutoSize = true;
		((Control)CheckBox4).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox4).ForeColor = Color.Black;
		CheckBox checkBox13 = CheckBox4;
		location = new Point(29, 119);
		((Control)checkBox13).Location = location;
		((Control)CheckBox4).Name = "CheckBox4";
		CheckBox checkBox14 = CheckBox4;
		size = new Size(86, 17);
		((Control)checkBox14).Size = size;
		((Control)CheckBox4).TabIndex = 3;
		((ButtonBase)CheckBox4).Text = "RP Chart (1)";
		((ButtonBase)CheckBox4).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox3).AutoSize = true;
		((Control)CheckBox3).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox3).ForeColor = Color.Black;
		CheckBox checkBox15 = CheckBox3;
		location = new Point(29, 74);
		((Control)checkBox15).Location = location;
		((Control)CheckBox3).Name = "CheckBox3";
		CheckBox checkBox16 = CheckBox3;
		size = new Size(95, 17);
		((Control)checkBox16).Size = size;
		((Control)CheckBox3).TabIndex = 2;
		((ButtonBase)CheckBox3).Text = "Birth Chart (1)";
		((ButtonBase)CheckBox3).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox2).AutoSize = true;
		((Control)CheckBox2).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox2).ForeColor = Color.Black;
		CheckBox checkBox17 = CheckBox2;
		location = new Point(29, 50);
		((Control)checkBox17).Location = location;
		((Control)CheckBox2).Name = "CheckBox2";
		CheckBox checkBox18 = CheckBox2;
		size = new Size(93, 17);
		((Control)checkBox18).Size = size;
		((Control)CheckBox2).TabIndex = 1;
		((ButtonBase)CheckBox2).Text = "Rasi Chart (1)";
		((ButtonBase)CheckBox2).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox1).AutoSize = true;
		CheckBox1.Checked = true;
		CheckBox1.CheckState = (CheckState)1;
		((Control)CheckBox1).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox1).ForeColor = Color.Black;
		CheckBox checkBox19 = CheckBox1;
		location = new Point(29, 27);
		((Control)checkBox19).Location = location;
		((Control)CheckBox1).Name = "CheckBox1";
		CheckBox checkBox20 = CheckBox1;
		size = new Size(96, 17);
		((Control)checkBox20).Size = size;
		((Control)CheckBox1).TabIndex = 0;
		((ButtonBase)CheckBox1).Text = "Front Page (1)";
		((ButtonBase)CheckBox1).UseVisualStyleBackColor = true;
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton9);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton8);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton7);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton6);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton5);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton4);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton3);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton2);
		((Control)GroupBox2).Controls.Add((Control)(object)RadioButton1);
		((Control)GroupBox2).Font = new Font("Tahoma", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)GroupBox2).ForeColor = Color.Green;
		GroupBox groupBox3 = GroupBox2;
		location = new Point(217, 58);
		((Control)groupBox3).Location = location;
		((Control)GroupBox2).Name = "GroupBox2";
		GroupBox groupBox4 = GroupBox2;
		size = new Size(183, 261);
		((Control)groupBox4).Size = size;
		((Control)GroupBox2).TabIndex = 2;
		GroupBox2.TabStop = false;
		GroupBox2.Text = "Dasa Selection";
		((ButtonBase)RadioButton9).AutoSize = true;
		((Control)RadioButton9).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton9).ForeColor = Color.Black;
		RadioButton radioButton = RadioButton9;
		location = new Point(21, 210);
		((Control)radioButton).Location = location;
		((Control)RadioButton9).Name = "RadioButton9";
		RadioButton radioButton2 = RadioButton9;
		size = new Size(90, 17);
		((Control)radioButton2).Size = size;
		((Control)RadioButton9).TabIndex = 8;
		((ButtonBase)RadioButton9).Text = "RadioButton9";
		((ButtonBase)RadioButton9).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton8).AutoSize = true;
		((Control)RadioButton8).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton8).ForeColor = Color.Black;
		RadioButton radioButton3 = RadioButton8;
		location = new Point(21, 187);
		((Control)radioButton3).Location = location;
		((Control)RadioButton8).Name = "RadioButton8";
		RadioButton radioButton4 = RadioButton8;
		size = new Size(90, 17);
		((Control)radioButton4).Size = size;
		((Control)RadioButton8).TabIndex = 7;
		((ButtonBase)RadioButton8).Text = "RadioButton8";
		((ButtonBase)RadioButton8).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton7).AutoSize = true;
		((Control)RadioButton7).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton7).ForeColor = Color.Black;
		RadioButton radioButton5 = RadioButton7;
		location = new Point(21, 164);
		((Control)radioButton5).Location = location;
		((Control)RadioButton7).Name = "RadioButton7";
		RadioButton radioButton6 = RadioButton7;
		size = new Size(90, 17);
		((Control)radioButton6).Size = size;
		((Control)RadioButton7).TabIndex = 6;
		((ButtonBase)RadioButton7).Text = "RadioButton7";
		((ButtonBase)RadioButton7).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton6).AutoSize = true;
		((Control)RadioButton6).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton6).ForeColor = Color.Black;
		RadioButton radioButton7 = RadioButton6;
		location = new Point(21, 141);
		((Control)radioButton7).Location = location;
		((Control)RadioButton6).Name = "RadioButton6";
		RadioButton radioButton8 = RadioButton6;
		size = new Size(90, 17);
		((Control)radioButton8).Size = size;
		((Control)RadioButton6).TabIndex = 5;
		((ButtonBase)RadioButton6).Text = "RadioButton6";
		((ButtonBase)RadioButton6).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton5).AutoSize = true;
		((Control)RadioButton5).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton5).ForeColor = Color.Black;
		RadioButton radioButton9 = RadioButton5;
		location = new Point(21, 118);
		((Control)radioButton9).Location = location;
		((Control)RadioButton5).Name = "RadioButton5";
		RadioButton radioButton10 = RadioButton5;
		size = new Size(90, 17);
		((Control)radioButton10).Size = size;
		((Control)RadioButton5).TabIndex = 4;
		((ButtonBase)RadioButton5).Text = "RadioButton5";
		((ButtonBase)RadioButton5).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton4).AutoSize = true;
		((Control)RadioButton4).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton4).ForeColor = Color.Black;
		RadioButton radioButton11 = RadioButton4;
		location = new Point(21, 95);
		((Control)radioButton11).Location = location;
		((Control)RadioButton4).Name = "RadioButton4";
		RadioButton radioButton12 = RadioButton4;
		size = new Size(90, 17);
		((Control)radioButton12).Size = size;
		((Control)RadioButton4).TabIndex = 3;
		((ButtonBase)RadioButton4).Text = "RadioButton4";
		((ButtonBase)RadioButton4).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton3).AutoSize = true;
		((Control)RadioButton3).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton3).ForeColor = Color.Black;
		RadioButton radioButton13 = RadioButton3;
		location = new Point(21, 74);
		((Control)radioButton13).Location = location;
		((Control)RadioButton3).Name = "RadioButton3";
		RadioButton radioButton14 = RadioButton3;
		size = new Size(90, 17);
		((Control)radioButton14).Size = size;
		((Control)RadioButton3).TabIndex = 2;
		((ButtonBase)RadioButton3).Text = "RadioButton3";
		((ButtonBase)RadioButton3).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton2).AutoSize = true;
		((Control)RadioButton2).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton2).ForeColor = Color.Black;
		RadioButton radioButton15 = RadioButton2;
		location = new Point(21, 51);
		((Control)radioButton15).Location = location;
		((Control)RadioButton2).Name = "RadioButton2";
		RadioButton radioButton16 = RadioButton2;
		size = new Size(90, 17);
		((Control)radioButton16).Size = size;
		((Control)RadioButton2).TabIndex = 1;
		((ButtonBase)RadioButton2).Text = "RadioButton2";
		((ButtonBase)RadioButton2).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton1).AutoSize = true;
		RadioButton1.Checked = true;
		((Control)RadioButton1).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)RadioButton1).ForeColor = Color.Black;
		RadioButton radioButton17 = RadioButton1;
		location = new Point(21, 27);
		((Control)radioButton17).Location = location;
		((Control)RadioButton1).Name = "RadioButton1";
		RadioButton radioButton18 = RadioButton1;
		size = new Size(90, 17);
		((Control)radioButton18).Size = size;
		((Control)RadioButton1).TabIndex = 0;
		RadioButton1.TabStop = true;
		((ButtonBase)RadioButton1).Text = "RadioButton1";
		((ButtonBase)RadioButton1).UseVisualStyleBackColor = true;
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox16);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox15);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox14);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox13);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox12);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox11);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox10);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox9);
		((Control)GroupBox3).Controls.Add((Control)(object)CheckBox8);
		((Control)GroupBox3).Font = new Font("Tahoma", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)GroupBox3).ForeColor = Color.FromArgb(192, 0, 192);
		GroupBox groupBox5 = GroupBox3;
		location = new Point(406, 58);
		((Control)groupBox5).Location = location;
		((Control)GroupBox3).Name = "GroupBox3";
		GroupBox groupBox6 = GroupBox3;
		size = new Size(183, 261);
		((Control)groupBox6).Size = size;
		((Control)GroupBox3).TabIndex = 3;
		GroupBox3.TabStop = false;
		GroupBox3.Text = "Bhuti Selection";
		((ButtonBase)CheckBox16).AutoSize = true;
		((Control)CheckBox16).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox16).ForeColor = Color.Black;
		CheckBox checkBox21 = CheckBox16;
		location = new Point(27, 211);
		((Control)checkBox21).Location = location;
		((Control)CheckBox16).Name = "CheckBox16";
		CheckBox checkBox22 = CheckBox16;
		size = new Size(85, 17);
		((Control)checkBox22).Size = size;
		((Control)CheckBox16).TabIndex = 8;
		((ButtonBase)CheckBox16).Text = "CheckBox16";
		((ButtonBase)CheckBox16).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox15).AutoSize = true;
		((Control)CheckBox15).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox15).ForeColor = Color.Black;
		CheckBox checkBox23 = CheckBox15;
		location = new Point(27, 189);
		((Control)checkBox23).Location = location;
		((Control)CheckBox15).Name = "CheckBox15";
		CheckBox checkBox24 = CheckBox15;
		size = new Size(85, 17);
		((Control)checkBox24).Size = size;
		((Control)CheckBox15).TabIndex = 7;
		((ButtonBase)CheckBox15).Text = "CheckBox15";
		((ButtonBase)CheckBox15).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox14).AutoSize = true;
		((Control)CheckBox14).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox14).ForeColor = Color.Black;
		CheckBox checkBox25 = CheckBox14;
		location = new Point(27, 166);
		((Control)checkBox25).Location = location;
		((Control)CheckBox14).Name = "CheckBox14";
		CheckBox checkBox26 = CheckBox14;
		size = new Size(85, 17);
		((Control)checkBox26).Size = size;
		((Control)CheckBox14).TabIndex = 6;
		((ButtonBase)CheckBox14).Text = "CheckBox14";
		((ButtonBase)CheckBox14).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox13).AutoSize = true;
		((Control)CheckBox13).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox13).ForeColor = Color.Black;
		CheckBox checkBox27 = CheckBox13;
		location = new Point(27, 143);
		((Control)checkBox27).Location = location;
		((Control)CheckBox13).Name = "CheckBox13";
		CheckBox checkBox28 = CheckBox13;
		size = new Size(85, 17);
		((Control)checkBox28).Size = size;
		((Control)CheckBox13).TabIndex = 5;
		((ButtonBase)CheckBox13).Text = "CheckBox13";
		((ButtonBase)CheckBox13).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox12).AutoSize = true;
		((Control)CheckBox12).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox12).ForeColor = Color.Black;
		CheckBox checkBox29 = CheckBox12;
		location = new Point(27, 120);
		((Control)checkBox29).Location = location;
		((Control)CheckBox12).Name = "CheckBox12";
		CheckBox checkBox30 = CheckBox12;
		size = new Size(85, 17);
		((Control)checkBox30).Size = size;
		((Control)CheckBox12).TabIndex = 4;
		((ButtonBase)CheckBox12).Text = "CheckBox12";
		((ButtonBase)CheckBox12).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox11).AutoSize = true;
		((Control)CheckBox11).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox11).ForeColor = Color.Black;
		CheckBox checkBox31 = CheckBox11;
		location = new Point(27, 97);
		((Control)checkBox31).Location = location;
		((Control)CheckBox11).Name = "CheckBox11";
		CheckBox checkBox32 = CheckBox11;
		size = new Size(85, 17);
		((Control)checkBox32).Size = size;
		((Control)CheckBox11).TabIndex = 3;
		((ButtonBase)CheckBox11).Text = "CheckBox11";
		((ButtonBase)CheckBox11).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox10).AutoSize = true;
		((Control)CheckBox10).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox10).ForeColor = Color.Black;
		CheckBox checkBox33 = CheckBox10;
		location = new Point(27, 74);
		((Control)checkBox33).Location = location;
		((Control)CheckBox10).Name = "CheckBox10";
		CheckBox checkBox34 = CheckBox10;
		size = new Size(85, 17);
		((Control)checkBox34).Size = size;
		((Control)CheckBox10).TabIndex = 2;
		((ButtonBase)CheckBox10).Text = "CheckBox10";
		((ButtonBase)CheckBox10).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox9).AutoSize = true;
		((Control)CheckBox9).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox9).ForeColor = Color.Black;
		CheckBox checkBox35 = CheckBox9;
		location = new Point(27, 51);
		((Control)checkBox35).Location = location;
		((Control)CheckBox9).Name = "CheckBox9";
		CheckBox checkBox36 = CheckBox9;
		size = new Size(79, 17);
		((Control)checkBox36).Size = size;
		((Control)CheckBox9).TabIndex = 1;
		((ButtonBase)CheckBox9).Text = "CheckBox9";
		((ButtonBase)CheckBox9).UseVisualStyleBackColor = true;
		((ButtonBase)CheckBox8).AutoSize = true;
		CheckBox8.Checked = true;
		CheckBox8.CheckState = (CheckState)1;
		((Control)CheckBox8).Font = new Font("Tahoma", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)CheckBox8).ForeColor = Color.Black;
		CheckBox checkBox37 = CheckBox8;
		location = new Point(27, 28);
		((Control)checkBox37).Location = location;
		((Control)CheckBox8).Name = "CheckBox8";
		CheckBox checkBox38 = CheckBox8;
		size = new Size(79, 17);
		((Control)checkBox38).Size = size;
		((Control)CheckBox8).TabIndex = 0;
		((ButtonBase)CheckBox8).Text = "CheckBox8";
		((ButtonBase)CheckBox8).UseVisualStyleBackColor = true;
		((ButtonBase)Button1).BackColor = Color.FromArgb(255, 255, 192);
		((ButtonBase)Button1).FlatStyle = (FlatStyle)0;
		((Control)Button1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = Color.Blue;
		((ButtonBase)Button1).Image = (Image)componentResourceManager.GetObject("Button1.Image");
		((ButtonBase)Button1).ImageAlign = (ContentAlignment)16;
		Button button5 = Button1;
		location = new Point(389, 336);
		((Control)button5).Location = location;
		((Control)Button1).Name = "Button1";
		Button button6 = Button1;
		size = new Size(91, 33);
		((Control)button6).Size = size;
		((Control)Button1).TabIndex = 4;
		((ButtonBase)Button1).Text = "Print";
		((ButtonBase)Button1).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		((Control)Label2).BackColor = SystemColors.Control;
		((Control)Label2).Font = new Font("Tahoma", 14.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)Label2).ForeColor = Color.FromArgb(0, 0, 192);
		Label label3 = Label2;
		location = new Point(24, 341);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(250, 23);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 5;
		Label2.Text = "Label2";
		((ButtonBase)Button2).BackColor = Color.FromArgb(255, 255, 192);
		((ButtonBase)Button2).FlatStyle = (FlatStyle)0;
		((Control)Button2).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button2).ForeColor = Color.Red;
		((ButtonBase)Button2).Image = (Image)componentResourceManager.GetObject("Button2.Image");
		((ButtonBase)Button2).ImageAlign = (ContentAlignment)16;
		Button button7 = Button2;
		location = new Point(498, 336);
		((Control)button7).Location = location;
		((Control)Button2).Name = "Button2";
		Button button8 = Button2;
		size = new Size(91, 33);
		((Control)button8).Size = size;
		((Control)Button2).TabIndex = 6;
		((ButtonBase)Button2).Text = "Cancel";
		((ButtonBase)Button2).TextImageRelation = (TextImageRelation)4;
		((ButtonBase)Button2).UseVisualStyleBackColor = false;
		((Control)Panel2).BackColor = SystemColors.Control;
		((Control)Panel2).Dock = (DockStyle)2;
		Panel panel3 = Panel2;
		location = new Point(0, 325);
		((Control)panel3).Location = location;
		((Control)Panel2).Name = "Panel2";
		Panel panel4 = Panel2;
		size = new Size(621, 61);
		((Control)panel4).Size = size;
		((Control)Panel2).TabIndex = 8;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).BackColor = SystemColors.ButtonHighlight;
		size = new Size(621, 386);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)GroupBox3);
		((Control)this).Controls.Add((Control)(object)GroupBox2);
		((Control)this).Controls.Add((Control)(object)GroupBox1);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Control)this).Controls.Add((Control)(object)Panel2);
		((Form)this).FormBorderStyle = (FormBorderStyle)1;
		((Control)this).Name = "frmPrintSelection";
		((Form)this).Text = "Print Selection";
		((Control)Panel1).ResumeLayout(false);
		((Control)Panel1).PerformLayout();
		((Control)GroupBox1).ResumeLayout(false);
		((Control)GroupBox1).PerformLayout();
		((Control)GroupBox2).ResumeLayout(false);
		((Control)GroupBox2).PerformLayout();
		((Control)GroupBox3).ResumeLayout(false);
		((Control)GroupBox3).PerformLayout();
		((Control)this).ResumeLayout(false);
	}

	private void CheckBox1_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox1.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void CheckBox2_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox2.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void CheckBox3_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox3.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void CheckBox4_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox4.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void CheckBox5_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox5.Checked)
			{
				calc_pages += 3;
			}
			else
			{
				calc_pages -= 3;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void CheckBox6_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox6.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void CheckBox7_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox7.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void frmPrintSelection_Load(object sender, EventArgs e)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected O, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected O, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected O, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected O, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected O, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected O, but got Unknown
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected O, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected O, but got Unknown
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected O, but got Unknown
		//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected O, but got Unknown
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected O, but got Unknown
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected O, but got Unknown
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0267: Unknown result type (might be due to invalid IL or missing references)
		//IL_0271: Expected O, but got Unknown
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_028d: Expected O, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected O, but got Unknown
		//IL_02bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Expected O, but got Unknown
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e1: Expected O, but got Unknown
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Expected O, but got Unknown
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0319: Expected O, but got Unknown
		//IL_032b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0335: Expected O, but got Unknown
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0351: Expected O, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Expected O, but got Unknown
		//IL_037f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Expected O, but got Unknown
		//IL_039b: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a5: Expected O, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected O, but got Unknown
		//IL_03d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dd: Expected O, but got Unknown
		//IL_03ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Expected O, but got Unknown
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0415: Expected O, but got Unknown
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0431: Expected O, but got Unknown
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			((Control)RadioButton1).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton2).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton3).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton4).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton5).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton6).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton7).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton8).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)RadioButton9).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox8).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox9).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox10).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox11).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox12).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox13).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox14).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox15).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			((Control)CheckBox16).Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		if (Operators.CompareString(frmData.Language, "English", false) == 0)
		{
			modGlobal.assignGlobal();
			((Control)RadioButton1).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton2).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton3).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton4).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton5).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton6).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton7).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton8).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)RadioButton9).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox8).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox9).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox10).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox11).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox12).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox13).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox14).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox15).Font = new Font("Bookman old style", 8f, (FontStyle)0);
			((Control)CheckBox16).Font = new Font("Bookman old style", 8f, (FontStyle)0);
		}
		((ButtonBase)RadioButton1).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[0]);
		((ButtonBase)RadioButton2).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[1]);
		((ButtonBase)RadioButton3).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[2]);
		((ButtonBase)RadioButton4).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[3]);
		((ButtonBase)RadioButton5).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[4]);
		((ButtonBase)RadioButton6).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[5]);
		((ButtonBase)RadioButton7).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[6]);
		((ButtonBase)RadioButton8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[7]);
		((ButtonBase)RadioButton9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.mDas[8]);
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[0, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[0, 8]);
		Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
	}

	private void PrintingSelection()
	{
		Array.Clear(PrintSelection, 0, PrintSelection.Count());
		int num = 0;
		checked
		{
			if (CheckBox1.Checked)
			{
				PrintSelection[num] = 1;
				num++;
			}
			if (CheckBox2.Checked)
			{
				PrintSelection[num] = 2;
				num++;
			}
			if (CheckBox3.Checked)
			{
				PrintSelection[num] = 3;
				num++;
			}
			if (CheckBox19.Checked)
			{
				PrintSelection[num] = 4;
				num++;
			}
			if (CheckBox4.Checked)
			{
				PrintSelection[num] = 5;
				num++;
			}
			if (CheckBox5.Checked)
			{
				PrintSelection[num] = 6;
				num++;
				PrintSelection[num] = 7;
				num++;
				PrintSelection[num] = 8;
				num++;
				if (RadioButton1.Checked)
				{
					Dasa_Selection = 0;
				}
				if (RadioButton2.Checked)
				{
					Dasa_Selection = 1;
				}
				if (RadioButton3.Checked)
				{
					Dasa_Selection = 2;
				}
				if (RadioButton4.Checked)
				{
					Dasa_Selection = 3;
				}
				if (RadioButton5.Checked)
				{
					Dasa_Selection = 4;
				}
				if (RadioButton6.Checked)
				{
					Dasa_Selection = 5;
				}
				if (RadioButton7.Checked)
				{
					Dasa_Selection = 6;
				}
				if (RadioButton8.Checked)
				{
					Dasa_Selection = 7;
				}
				if (RadioButton9.Checked)
				{
					Dasa_Selection = 8;
				}
			}
			if (CheckBox17.Checked)
			{
				PrintSelection[num] = 9;
				num++;
				PrintSelection[num] = 10;
				num++;
				PrintSelection[num] = 11;
				num++;
			}
			if (CheckBox6.Checked)
			{
				PrintSelection[num] = 12;
				num++;
				if (RadioButton1.Checked)
				{
					Dasa_Selection = 0;
				}
				if (RadioButton2.Checked)
				{
					Dasa_Selection = 1;
				}
				if (RadioButton3.Checked)
				{
					Dasa_Selection = 2;
				}
				if (RadioButton4.Checked)
				{
					Dasa_Selection = 3;
				}
				if (RadioButton5.Checked)
				{
					Dasa_Selection = 4;
				}
				if (RadioButton6.Checked)
				{
					Dasa_Selection = 5;
				}
				if (RadioButton7.Checked)
				{
					Dasa_Selection = 6;
				}
				if (RadioButton8.Checked)
				{
					Dasa_Selection = 7;
				}
				if (RadioButton9.Checked)
				{
					Dasa_Selection = 8;
				}
				if (CheckBox8.Checked)
				{
					Bhu_Selection = 0;
				}
				if (CheckBox9.Checked)
				{
					Bhu_Selection = 1;
				}
				if (CheckBox10.Checked)
				{
					Bhu_Selection = 2;
				}
				if (CheckBox11.Checked)
				{
					Bhu_Selection = 3;
				}
				if (CheckBox12.Checked)
				{
					Bhu_Selection = 4;
				}
				if (CheckBox13.Checked)
				{
					Bhu_Selection = 5;
				}
				if (CheckBox14.Checked)
				{
					Bhu_Selection = 6;
				}
				if (CheckBox15.Checked)
				{
					Bhu_Selection = 7;
				}
				if (CheckBox16.Checked)
				{
					Bhu_Selection = 8;
				}
			}
			if (CheckBox7.Checked)
			{
				PrintSelection[num] = 13;
				num++;
			}
			if (CheckBox18.Checked)
			{
				PrintSelection[num] = 14;
				num++;
			}
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		PrintingSelection();
		MyProject.Forms.FrmMain.PrntFull.DefaultPageSettings.Landscape = false;
		MyProject.Forms.FrmMain.PrntFull.Print();
		((Control)this).Hide();
	}

	private void RadioButton1_CheckedChanged(object sender, EventArgs e)
	{
		int num = 0;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton3_CheckedChanged(object sender, EventArgs e)
	{
		int num = 2;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton4_CheckedChanged(object sender, EventArgs e)
	{
		int num = 3;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton5_CheckedChanged(object sender, EventArgs e)
	{
		int num = 4;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton6_CheckedChanged(object sender, EventArgs e)
	{
		int num = 5;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton7_CheckedChanged(object sender, EventArgs e)
	{
		int num = 6;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton8_CheckedChanged(object sender, EventArgs e)
	{
		int num = 7;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void RadioButton9_CheckedChanged(object sender, EventArgs e)
	{
		int num = 8;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
		CheckBox17.Checked = false;
	}

	private void RadioButton2_CheckedChanged(object sender, EventArgs e)
	{
		int num = 1;
		((ButtonBase)CheckBox8).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 0]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 0]);
		((ButtonBase)CheckBox9).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 1]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 1]);
		((ButtonBase)CheckBox10).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 2]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 2]);
		((ButtonBase)CheckBox11).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 3]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 3]);
		((ButtonBase)CheckBox12).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 4]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 4]);
		((ButtonBase)CheckBox13).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 5]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 5]);
		((ButtonBase)CheckBox14).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 6]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 6]);
		((ButtonBase)CheckBox15).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 7]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 7]);
		((ButtonBase)CheckBox16).Text = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num, 8]] + "-" + ModFunc.kp_RevJday(MyProject.Forms.FrmMain.bDas[num, 8]);
	}

	private void CheckBox17_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox17.Checked)
			{
				calc_pages += 3;
			}
			else
			{
				calc_pages -= 3;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void Button2_Click(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void Button2_Click_1(object sender, EventArgs e)
	{
		((Form)this).Close();
	}

	private void frmPrintSelection_Enter(object sender, EventArgs e)
	{
		((Control)this).Refresh();
	}

	private void CheckBox18_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox18.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void Button3_Click(object sender, EventArgs e)
	{
		CheckBox1.Checked = true;
		CheckBox2.Checked = true;
		CheckBox3.Checked = true;
		CheckBox4.Checked = true;
		CheckBox5.Checked = true;
		CheckBox17.Checked = true;
		CheckBox7.Checked = true;
		CheckBox18.Checked = true;
		if (((Control)CheckBox19).Enabled)
		{
			CheckBox19.Checked = true;
		}
	}

	private void Button4_Click(object sender, EventArgs e)
	{
	}

	private void CheckBox19_CheckedChanged(object sender, EventArgs e)
	{
		checked
		{
			if (CheckBox19.Checked)
			{
				calc_pages++;
			}
			else
			{
				calc_pages--;
			}
			Label2.Text = "Total Pages :" + Conversions.ToString(calc_pages);
		}
	}

	private void SaveFileDialog1_FileOk(object sender, CancelEventArgs e)
	{
	}
}
