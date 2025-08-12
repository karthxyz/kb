using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmVedicForm : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("KalachakramTable")]
	private DataGridView _KalachakramTable;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn32")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn32;

	[AccessedThroughProperty("DataGridViewTextBoxColumn33")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn33;

	[AccessedThroughProperty("DataGridViewTextBoxColumn34")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn34;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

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

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("BAVA09")]
	private Label _BAVA09;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("BAVA07")]
	private Label _BAVA07;

	[AccessedThroughProperty("BAVA06")]
	private Label _BAVA06;

	[AccessedThroughProperty("BAVA08")]
	private Label _BAVA08;

	[AccessedThroughProperty("BAVA05")]
	private Label _BAVA05;

	[AccessedThroughProperty("BAVA04")]
	private Label _BAVA04;

	[AccessedThroughProperty("BAVA10")]
	private Label _BAVA10;

	[AccessedThroughProperty("BAVA11")]
	private Label _BAVA11;

	[AccessedThroughProperty("BAVA02")]
	private Label _BAVA02;

	[AccessedThroughProperty("BAVA03")]
	private Label _BAVA03;

	[AccessedThroughProperty("BAVA01")]
	private Label _BAVA01;

	[AccessedThroughProperty("BAVA12")]
	private Label _BAVA12;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Nov07")]
	private Label _Nov07;

	[AccessedThroughProperty("Nov06")]
	private Label _Nov06;

	[AccessedThroughProperty("Nov08")]
	private Label _Nov08;

	[AccessedThroughProperty("Nov09")]
	private Label _Nov09;

	[AccessedThroughProperty("Nov05")]
	private Label _Nov05;

	[AccessedThroughProperty("Nov04")]
	private Label _Nov04;

	[AccessedThroughProperty("Nov10")]
	private Label _Nov10;

	[AccessedThroughProperty("Nov11")]
	private Label _Nov11;

	[AccessedThroughProperty("Nov02")]
	private Label _Nov02;

	[AccessedThroughProperty("Nov03")]
	private Label _Nov03;

	[AccessedThroughProperty("Nov01")]
	private Label _Nov01;

	[AccessedThroughProperty("Nav12")]
	private Label _Nav12;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	internal virtual DataGridView KalachakramTable
	{
		[DebuggerNonUserCode]
		get
		{
			return _KalachakramTable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_KalachakramTable = value;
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

	internal virtual Label BAVA09
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA09 = value;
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

	internal virtual Label BAVA07
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA07 = value;
		}
	}

	internal virtual Label BAVA06
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA06 = value;
		}
	}

	internal virtual Label BAVA08
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA08 = value;
		}
	}

	internal virtual Label BAVA05
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA05 = value;
		}
	}

	internal virtual Label BAVA04
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA04 = value;
		}
	}

	internal virtual Label BAVA10
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA10 = value;
		}
	}

	internal virtual Label BAVA11
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA11 = value;
		}
	}

	internal virtual Label BAVA02
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA02 = value;
		}
	}

	internal virtual Label BAVA03
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA03 = value;
		}
	}

	internal virtual Label BAVA01
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA01 = value;
		}
	}

	internal virtual Label BAVA12
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAVA12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_BAVA12 = value;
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

	internal virtual Label Nov07
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov07 = value;
		}
	}

	internal virtual Label Nov06
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov06 = value;
		}
	}

	internal virtual Label Nov08
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov08 = value;
		}
	}

	internal virtual Label Nov09
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov09 = value;
		}
	}

	internal virtual Label Nov05
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov05 = value;
		}
	}

	internal virtual Label Nov04
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov04 = value;
		}
	}

	internal virtual Label Nov10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov10 = value;
		}
	}

	internal virtual Label Nov11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov11 = value;
		}
	}

	internal virtual Label Nov02
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov02 = value;
		}
	}

	internal virtual Label Nov03
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov03 = value;
		}
	}

	internal virtual Label Nov01
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nov01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nov01 = value;
		}
	}

	internal virtual Label Nav12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Nav12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Nav12 = value;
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

	[DebuggerNonUserCode]
	public frmVedicForm()
	{
		((Form)this).Load += frmVedicForm_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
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
		//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fc: Expected O, but got Unknown
		//IL_042e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Expected O, but got Unknown
		//IL_04f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Expected O, but got Unknown
		//IL_054a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0554: Expected O, but got Unknown
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected O, but got Unknown
		//IL_0b88: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b92: Expected O, but got Unknown
		//IL_0c2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c38: Expected O, but got Unknown
		//IL_0cd4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cde: Expected O, but got Unknown
		//IL_0d7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d84: Expected O, but got Unknown
		//IL_0e20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2a: Expected O, but got Unknown
		//IL_0ec6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed0: Expected O, but got Unknown
		//IL_0f6c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f76: Expected O, but got Unknown
		//IL_100f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1019: Expected O, but got Unknown
		//IL_10b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bf: Expected O, but got Unknown
		//IL_1158: Unknown result type (might be due to invalid IL or missing references)
		//IL_1162: Expected O, but got Unknown
		//IL_11fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1205: Expected O, but got Unknown
		//IL_129e: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a8: Expected O, but got Unknown
		//IL_1341: Unknown result type (might be due to invalid IL or missing references)
		//IL_134b: Expected O, but got Unknown
		//IL_13e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ee: Expected O, but got Unknown
		//IL_149a: Unknown result type (might be due to invalid IL or missing references)
		//IL_14a4: Expected O, but got Unknown
		//IL_154d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1557: Expected O, but got Unknown
		//IL_1600: Unknown result type (might be due to invalid IL or missing references)
		//IL_160a: Expected O, but got Unknown
		//IL_16b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_16bd: Expected O, but got Unknown
		//IL_1766: Unknown result type (might be due to invalid IL or missing references)
		//IL_1770: Expected O, but got Unknown
		//IL_1819: Unknown result type (might be due to invalid IL or missing references)
		//IL_1823: Expected O, but got Unknown
		//IL_18cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_18d6: Expected O, but got Unknown
		//IL_197f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1989: Expected O, but got Unknown
		//IL_1a32: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a3c: Expected O, but got Unknown
		//IL_1ad8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae2: Expected O, but got Unknown
		//IL_1b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b95: Expected O, but got Unknown
		//IL_1c3e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c48: Expected O, but got Unknown
		//IL_1d00: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d0a: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		KalachakramTable = new DataGridView();
		Button1 = new Button();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		BAVA09 = new Label();
		Label2 = new Label();
		BAVA07 = new Label();
		BAVA06 = new Label();
		BAVA08 = new Label();
		BAVA05 = new Label();
		BAVA04 = new Label();
		BAVA10 = new Label();
		BAVA11 = new Label();
		BAVA02 = new Label();
		BAVA03 = new Label();
		BAVA01 = new Label();
		BAVA12 = new Label();
		Label6 = new Label();
		Nov07 = new Label();
		Nov06 = new Label();
		Nov08 = new Label();
		Nov09 = new Label();
		Nov05 = new Label();
		Nov04 = new Label();
		Nov10 = new Label();
		Nov11 = new Label();
		Nov02 = new Label();
		Nov03 = new Label();
		Nov01 = new Label();
		Nav12 = new Label();
		Label1 = new Label();
		Panel1 = new Panel();
		((ISupportInitialize)KalachakramTable).BeginInit();
		((Control)Panel1).SuspendLayout();
		((Control)this).SuspendLayout();
		KalachakramTable.AllowUserToAddRows = false;
		KalachakramTable.AllowUserToDeleteRows = false;
		KalachakramTable.AllowUserToResizeColumns = false;
		KalachakramTable.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(255, 255, 128);
		KalachakramTable.AlternatingRowsDefaultCellStyle = val;
		KalachakramTable.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		KalachakramTable.BackgroundColor = SystemColors.ButtonHighlight;
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = Color.MediumSpringGreen;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		KalachakramTable.ColumnHeadersDefaultCellStyle = val2;
		KalachakramTable.ColumnHeadersHeight = 22;
		KalachakramTable.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[15]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn40,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column5
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		val3.WrapMode = (DataGridViewTriState)2;
		KalachakramTable.DefaultCellStyle = val3;
		KalachakramTable.EditMode = (DataGridViewEditMode)1;
		KalachakramTable.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView kalachakramTable = KalachakramTable;
		Point location = new Point(8, 57);
		((Control)kalachakramTable).Location = location;
		((Control)KalachakramTable).Name = "KalachakramTable";
		KalachakramTable.ReadOnly = true;
		KalachakramTable.RowHeadersVisible = false;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = Color.Black;
		val4.SelectionBackColor = Color.White;
		val4.SelectionForeColor = Color.Black;
		KalachakramTable.RowsDefaultCellStyle = val4;
		KalachakramTable.RowTemplate.DefaultCellStyle.Font = new Font("Microsoft Sans Serif", 9.5f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		KalachakramTable.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		KalachakramTable.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		KalachakramTable.RowTemplate.Height = 19;
		KalachakramTable.ScrollBars = (ScrollBars)0;
		KalachakramTable.SelectionMode = (DataGridViewSelectionMode)1;
		KalachakramTable.ShowCellToolTips = false;
		DataGridView kalachakramTable2 = KalachakramTable;
		Size size = new Size(691, 510);
		((Control)kalachakramTable2).Size = size;
		((Control)KalachakramTable).TabIndex = 153;
		((Control)KalachakramTable).TabStop = false;
		((ButtonBase)Button1).BackColor = Color.Red;
		((Control)Button1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = Color.White;
		Button button = Button1;
		location = new Point(1014, 3);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(26, 27);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 154;
		((ButtonBase)Button1).Text = "X";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).FillWeight = 167.6829f;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).MinimumWidth = 3;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Name = "DataGridViewTextBoxColumn32";
		((DataGridViewColumn)DataGridViewTextBoxColumn32).ReadOnly = true;
		DataGridViewTextBoxColumn32.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn32).Width = 27;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn33).Name = "DataGridViewTextBoxColumn33";
		((DataGridViewColumn)DataGridViewTextBoxColumn33).ReadOnly = true;
		DataGridViewTextBoxColumn33.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).ReadOnly = true;
		DataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column2).HeaderText = "DLName";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).ReadOnly = true;
		((DataGridViewColumn)Column2).Width = 80;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).HeaderText = "Pada";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).ReadOnly = true;
		((DataGridViewColumn)Column1).Width = 20;
		((DataGridViewColumn)Column6).HeaderText = "N.Rasi";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).HeaderText = "Deg";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).MinimumWidth = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Name = "DataGridViewTextBoxColumn38";
		((DataGridViewColumn)DataGridViewTextBoxColumn38).ReadOnly = true;
		DataGridViewTextBoxColumn38.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn38).Width = 33;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).FillWeight = 120.8372f;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).ReadOnly = true;
		DataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).ReadOnly = true;
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).ReadOnly = true;
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).ReadOnly = true;
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column3).HeaderText = "STName";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).ReadOnly = true;
		((DataGridViewColumn)Column3).Width = 80;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column4).HeaderText = "Pada";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).ReadOnly = true;
		((DataGridViewColumn)Column4).Width = 20;
		((DataGridViewColumn)Column7).HeaderText = "N.Rasi";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column7).ReadOnly = true;
		((DataGridViewColumn)Column5).HeaderText = "A/U/N/S";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).ReadOnly = true;
		((Control)BAVA09).BackColor = Color.White;
		BAVA09.BorderStyle = (BorderStyle)1;
		((Control)BAVA09).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA = BAVA09;
		location = new Point(705, 214);
		((Control)bAVA).Location = location;
		((Control)BAVA09).Name = "BAVA09";
		Label bAVA2 = BAVA09;
		size = new Size(85, 52);
		((Control)bAVA2).Size = size;
		((Control)BAVA09).TabIndex = 163;
		BAVA09.TextAlign = (ContentAlignment)32;
		((Control)Label2).BackColor = Color.White;
		Label2.BorderStyle = (BorderStyle)1;
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label label = Label2;
		location = new Point(790, 110);
		((Control)label).Location = location;
		((Control)Label2).Name = "Label2";
		Label label2 = Label2;
		size = new Size(170, 104);
		((Control)label2).Size = size;
		((Control)Label2).TabIndex = 167;
		Label2.TextAlign = (ContentAlignment)32;
		((Control)BAVA07).BackColor = Color.White;
		BAVA07.BorderStyle = (BorderStyle)1;
		((Control)BAVA07).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA3 = BAVA07;
		location = new Point(875, 214);
		((Control)bAVA3).Location = location;
		((Control)BAVA07).Name = "BAVA07";
		Label bAVA4 = BAVA07;
		size = new Size(85, 52);
		((Control)bAVA4).Size = size;
		((Control)BAVA07).TabIndex = 166;
		BAVA07.TextAlign = (ContentAlignment)32;
		((Control)BAVA06).BackColor = Color.White;
		BAVA06.BorderStyle = (BorderStyle)1;
		((Control)BAVA06).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA5 = BAVA06;
		location = new Point(960, 214);
		((Control)bAVA5).Location = location;
		((Control)BAVA06).Name = "BAVA06";
		Label bAVA6 = BAVA06;
		size = new Size(85, 52);
		((Control)bAVA6).Size = size;
		((Control)BAVA06).TabIndex = 165;
		BAVA06.TextAlign = (ContentAlignment)32;
		((Control)BAVA08).BackColor = Color.White;
		BAVA08.BorderStyle = (BorderStyle)1;
		((Control)BAVA08).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA7 = BAVA08;
		location = new Point(790, 214);
		((Control)bAVA7).Location = location;
		((Control)BAVA08).Name = "BAVA08";
		Label bAVA8 = BAVA08;
		size = new Size(85, 52);
		((Control)bAVA8).Size = size;
		((Control)BAVA08).TabIndex = 164;
		BAVA08.TextAlign = (ContentAlignment)32;
		((Control)BAVA05).BackColor = Color.White;
		BAVA05.BorderStyle = (BorderStyle)1;
		((Control)BAVA05).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA9 = BAVA05;
		location = new Point(960, 162);
		((Control)bAVA9).Location = location;
		((Control)BAVA05).Name = "BAVA05";
		Label bAVA10 = BAVA05;
		size = new Size(85, 52);
		((Control)bAVA10).Size = size;
		((Control)BAVA05).TabIndex = 162;
		BAVA05.TextAlign = (ContentAlignment)32;
		((Control)BAVA04).BackColor = Color.White;
		BAVA04.BorderStyle = (BorderStyle)1;
		((Control)BAVA04).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA11 = BAVA04;
		location = new Point(960, 110);
		((Control)bAVA11).Location = location;
		((Control)BAVA04).Name = "BAVA04";
		Label bAVA12 = BAVA04;
		size = new Size(85, 52);
		((Control)bAVA12).Size = size;
		((Control)BAVA04).TabIndex = 161;
		BAVA04.TextAlign = (ContentAlignment)32;
		((Control)BAVA10).BackColor = Color.White;
		BAVA10.BorderStyle = (BorderStyle)1;
		((Control)BAVA10).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA13 = BAVA10;
		location = new Point(705, 162);
		((Control)bAVA13).Location = location;
		((Control)BAVA10).Name = "BAVA10";
		Label bAVA14 = BAVA10;
		size = new Size(85, 52);
		((Control)bAVA14).Size = size;
		((Control)BAVA10).TabIndex = 160;
		BAVA10.TextAlign = (ContentAlignment)32;
		((Control)BAVA11).BackColor = Color.White;
		BAVA11.BorderStyle = (BorderStyle)1;
		((Control)BAVA11).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA15 = BAVA11;
		location = new Point(705, 110);
		((Control)bAVA15).Location = location;
		((Control)BAVA11).Name = "BAVA11";
		Label bAVA16 = BAVA11;
		size = new Size(85, 52);
		((Control)bAVA16).Size = size;
		((Control)BAVA11).TabIndex = 159;
		BAVA11.TextAlign = (ContentAlignment)32;
		((Control)BAVA02).BackColor = Color.White;
		BAVA02.BorderStyle = (BorderStyle)1;
		((Control)BAVA02).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA17 = BAVA02;
		location = new Point(875, 58);
		((Control)bAVA17).Location = location;
		((Control)BAVA02).Name = "BAVA02";
		Label bAVA18 = BAVA02;
		size = new Size(85, 52);
		((Control)bAVA18).Size = size;
		((Control)BAVA02).TabIndex = 158;
		BAVA02.TextAlign = (ContentAlignment)32;
		((Control)BAVA03).BackColor = Color.White;
		BAVA03.BorderStyle = (BorderStyle)1;
		((Control)BAVA03).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA19 = BAVA03;
		location = new Point(960, 58);
		((Control)bAVA19).Location = location;
		((Control)BAVA03).Name = "BAVA03";
		Label bAVA20 = BAVA03;
		size = new Size(85, 52);
		((Control)bAVA20).Size = size;
		((Control)BAVA03).TabIndex = 157;
		BAVA03.TextAlign = (ContentAlignment)32;
		((Control)BAVA01).BackColor = Color.White;
		BAVA01.BorderStyle = (BorderStyle)1;
		((Control)BAVA01).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA21 = BAVA01;
		location = new Point(790, 58);
		((Control)bAVA21).Location = location;
		((Control)BAVA01).Name = "BAVA01";
		Label bAVA22 = BAVA01;
		size = new Size(85, 52);
		((Control)bAVA22).Size = size;
		((Control)BAVA01).TabIndex = 156;
		BAVA01.TextAlign = (ContentAlignment)32;
		((Control)BAVA12).BackColor = Color.White;
		BAVA12.BorderStyle = (BorderStyle)1;
		((Control)BAVA12).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label bAVA23 = BAVA12;
		location = new Point(705, 58);
		((Control)bAVA23).Location = location;
		((Control)BAVA12).Name = "BAVA12";
		Label bAVA24 = BAVA12;
		size = new Size(85, 52);
		((Control)bAVA24).Size = size;
		((Control)BAVA12).TabIndex = 155;
		BAVA12.TextAlign = (ContentAlignment)32;
		((Control)Label6).BackColor = Color.White;
		Label6.BorderStyle = (BorderStyle)1;
		((Control)Label6).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label6.ImageAlign = (ContentAlignment)1;
		Label label3 = Label6;
		location = new Point(790, 344);
		((Control)label3).Location = location;
		((Control)Label6).Name = "Label6";
		Label label4 = Label6;
		size = new Size(170, 104);
		((Control)label4).Size = size;
		((Control)Label6).TabIndex = 180;
		Label6.TextAlign = (ContentAlignment)32;
		((Control)Nov07).BackColor = Color.White;
		Nov07.BorderStyle = (BorderStyle)1;
		((Control)Nov07).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov07.ImageAlign = (ContentAlignment)1;
		Label nov = Nov07;
		location = new Point(875, 448);
		((Control)nov).Location = location;
		((Control)Nov07).Name = "Nov07";
		Label nov2 = Nov07;
		size = new Size(85, 52);
		((Control)nov2).Size = size;
		((Control)Nov07).TabIndex = 179;
		Nov07.TextAlign = (ContentAlignment)32;
		((Control)Nov06).BackColor = Color.White;
		Nov06.BorderStyle = (BorderStyle)1;
		((Control)Nov06).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov06.ImageAlign = (ContentAlignment)1;
		Label nov3 = Nov06;
		location = new Point(960, 448);
		((Control)nov3).Location = location;
		((Control)Nov06).Name = "Nov06";
		Label nov4 = Nov06;
		size = new Size(85, 52);
		((Control)nov4).Size = size;
		((Control)Nov06).TabIndex = 178;
		Nov06.TextAlign = (ContentAlignment)32;
		((Control)Nov08).BackColor = Color.White;
		Nov08.BorderStyle = (BorderStyle)1;
		((Control)Nov08).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov08.ImageAlign = (ContentAlignment)1;
		Label nov5 = Nov08;
		location = new Point(790, 448);
		((Control)nov5).Location = location;
		((Control)Nov08).Name = "Nov08";
		Label nov6 = Nov08;
		size = new Size(85, 52);
		((Control)nov6).Size = size;
		((Control)Nov08).TabIndex = 177;
		Nov08.TextAlign = (ContentAlignment)32;
		((Control)Nov09).BackColor = Color.White;
		Nov09.BorderStyle = (BorderStyle)1;
		((Control)Nov09).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov09.ImageAlign = (ContentAlignment)1;
		Label nov7 = Nov09;
		location = new Point(705, 448);
		((Control)nov7).Location = location;
		((Control)Nov09).Name = "Nov09";
		Label nov8 = Nov09;
		size = new Size(85, 52);
		((Control)nov8).Size = size;
		((Control)Nov09).TabIndex = 176;
		Nov09.TextAlign = (ContentAlignment)32;
		((Control)Nov05).BackColor = Color.White;
		Nov05.BorderStyle = (BorderStyle)1;
		((Control)Nov05).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov05.ImageAlign = (ContentAlignment)1;
		Label nov9 = Nov05;
		location = new Point(960, 396);
		((Control)nov9).Location = location;
		((Control)Nov05).Name = "Nov05";
		Label nov10 = Nov05;
		size = new Size(85, 52);
		((Control)nov10).Size = size;
		((Control)Nov05).TabIndex = 175;
		Nov05.TextAlign = (ContentAlignment)32;
		((Control)Nov04).BackColor = Color.White;
		Nov04.BorderStyle = (BorderStyle)1;
		((Control)Nov04).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov04.ImageAlign = (ContentAlignment)1;
		Label nov11 = Nov04;
		location = new Point(960, 344);
		((Control)nov11).Location = location;
		((Control)Nov04).Name = "Nov04";
		Label nov12 = Nov04;
		size = new Size(85, 52);
		((Control)nov12).Size = size;
		((Control)Nov04).TabIndex = 174;
		Nov04.TextAlign = (ContentAlignment)32;
		((Control)Nov10).BackColor = Color.White;
		Nov10.BorderStyle = (BorderStyle)1;
		((Control)Nov10).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov10.ImageAlign = (ContentAlignment)1;
		Label nov13 = Nov10;
		location = new Point(705, 396);
		((Control)nov13).Location = location;
		((Control)Nov10).Name = "Nov10";
		Label nov14 = Nov10;
		size = new Size(85, 52);
		((Control)nov14).Size = size;
		((Control)Nov10).TabIndex = 173;
		Nov10.TextAlign = (ContentAlignment)32;
		((Control)Nov11).BackColor = Color.White;
		Nov11.BorderStyle = (BorderStyle)1;
		((Control)Nov11).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov11.ImageAlign = (ContentAlignment)1;
		Label nov15 = Nov11;
		location = new Point(705, 344);
		((Control)nov15).Location = location;
		((Control)Nov11).Name = "Nov11";
		Label nov16 = Nov11;
		size = new Size(85, 52);
		((Control)nov16).Size = size;
		((Control)Nov11).TabIndex = 172;
		Nov11.TextAlign = (ContentAlignment)32;
		((Control)Nov02).BackColor = Color.White;
		Nov02.BorderStyle = (BorderStyle)1;
		((Control)Nov02).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Label nov17 = Nov02;
		location = new Point(875, 292);
		((Control)nov17).Location = location;
		((Control)Nov02).Name = "Nov02";
		Label nov18 = Nov02;
		size = new Size(85, 52);
		((Control)nov18).Size = size;
		((Control)Nov02).TabIndex = 171;
		Nov02.TextAlign = (ContentAlignment)32;
		((Control)Nov03).BackColor = Color.White;
		Nov03.BorderStyle = (BorderStyle)1;
		((Control)Nov03).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov03.ImageAlign = (ContentAlignment)1;
		Label nov19 = Nov03;
		location = new Point(960, 292);
		((Control)nov19).Location = location;
		((Control)Nov03).Name = "Nov03";
		Label nov20 = Nov03;
		size = new Size(85, 52);
		((Control)nov20).Size = size;
		((Control)Nov03).TabIndex = 170;
		Nov03.TextAlign = (ContentAlignment)32;
		((Control)Nov01).BackColor = Color.White;
		Nov01.BorderStyle = (BorderStyle)1;
		((Control)Nov01).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nov01.ImageAlign = (ContentAlignment)1;
		Label nov21 = Nov01;
		location = new Point(790, 292);
		((Control)nov21).Location = location;
		((Control)Nov01).Name = "Nov01";
		Label nov22 = Nov01;
		size = new Size(85, 52);
		((Control)nov22).Size = size;
		((Control)Nov01).TabIndex = 169;
		Nov01.TextAlign = (ContentAlignment)32;
		((Control)Nav12).BackColor = Color.White;
		Nav12.BorderStyle = (BorderStyle)1;
		((Control)Nav12).Font = new Font("Microsoft Sans Serif", 9.75f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Nav12.ImageAlign = (ContentAlignment)1;
		Label nav = Nav12;
		location = new Point(705, 292);
		((Control)nav).Location = location;
		((Control)Nav12).Name = "Nav12";
		Label nav2 = Nav12;
		size = new Size(85, 52);
		((Control)nav2).Size = size;
		((Control)Nav12).TabIndex = 168;
		Nav12.TextAlign = (ContentAlignment)32;
		Label1.AutoSize = true;
		((Control)Label1).BackColor = Color.FromArgb(192, 255, 192);
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 18f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.DarkRed;
		Label label5 = Label1;
		location = new Point(12, 8);
		((Control)label5).Location = location;
		((Control)Label1).Name = "Label1";
		Label label6 = Label1;
		size = new Size(0, 40);
		((Control)label6).Size = size;
		((Control)Label1).TabIndex = 181;
		((Control)Panel1).BackColor = Color.FromArgb(192, 255, 255);
		((Control)Panel1).Controls.Add((Control)(object)Button1);
		((Control)Panel1).Dock = (DockStyle)1;
		Panel panel = Panel1;
		location = new Point(0, 0);
		((Control)panel).Location = location;
		((Control)Panel1).Name = "Panel1";
		Panel panel2 = Panel1;
		size = new Size(1052, 48);
		((Control)panel2).Size = size;
		((Control)Panel1).TabIndex = 182;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1052, 578);
		((Form)this).ClientSize = size;
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)Label6);
		((Control)this).Controls.Add((Control)(object)Nov07);
		((Control)this).Controls.Add((Control)(object)Nov06);
		((Control)this).Controls.Add((Control)(object)Nov08);
		((Control)this).Controls.Add((Control)(object)Nov09);
		((Control)this).Controls.Add((Control)(object)Nov05);
		((Control)this).Controls.Add((Control)(object)Nov04);
		((Control)this).Controls.Add((Control)(object)Nov10);
		((Control)this).Controls.Add((Control)(object)Nov11);
		((Control)this).Controls.Add((Control)(object)Nov02);
		((Control)this).Controls.Add((Control)(object)Nov03);
		((Control)this).Controls.Add((Control)(object)Nov01);
		((Control)this).Controls.Add((Control)(object)Nav12);
		((Control)this).Controls.Add((Control)(object)BAVA09);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)BAVA07);
		((Control)this).Controls.Add((Control)(object)BAVA06);
		((Control)this).Controls.Add((Control)(object)BAVA08);
		((Control)this).Controls.Add((Control)(object)BAVA05);
		((Control)this).Controls.Add((Control)(object)BAVA04);
		((Control)this).Controls.Add((Control)(object)BAVA10);
		((Control)this).Controls.Add((Control)(object)BAVA11);
		((Control)this).Controls.Add((Control)(object)BAVA02);
		((Control)this).Controls.Add((Control)(object)BAVA03);
		((Control)this).Controls.Add((Control)(object)BAVA01);
		((Control)this).Controls.Add((Control)(object)BAVA12);
		((Control)this).Controls.Add((Control)(object)KalachakramTable);
		((Control)this).Controls.Add((Control)(object)Panel1);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Control)this).Name = "frmVedicForm";
		((Form)this).SizeGripStyle = (SizeGripStyle)2;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Baskara Vedic Chart";
		((ISupportInitialize)KalachakramTable).EndInit();
		((Control)Panel1).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void frmVedicForm_Load(object sender, EventArgs e)
	{
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Expected O, but got Unknown
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected O, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected O, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected O, but got Unknown
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Expected O, but got Unknown
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_043e: Expected O, but got Unknown
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			Label1.Text = "ப\u0bbeரம\u0bcdபர\u0bbfய ஜ\u0bcbத\u0bbfட வ\u0bbfளக\u0bcdகப\u0bcdபடம\u0bcd - 3 (ப\u0bbeவம\u0bcd)";
			DataGridView kalachakramTable = KalachakramTable;
			kalachakramTable.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			kalachakramTable.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			kalachakramTable.Columns[0].HeaderText = "gh";
			kalachakramTable.Columns[1].HeaderText = "tPL";
			kalachakramTable.Columns[2].HeaderText = "jrh";
			kalachakramTable.Columns[3].HeaderText = "el;rj;jpuk;";
			kalachakramTable.Columns[4].HeaderText = "gh";
			kalachakramTable.Columns[5].HeaderText = "et";
			kalachakramTable.Columns[6].HeaderText = "gh.f.tp";
			kalachakramTable.Columns[7].HeaderText = "fpuf";
			kalachakramTable.Columns[8].HeaderText = ",U";
			kalachakramTable.Columns[9].HeaderText = "tPL";
			kalachakramTable.Columns[10].HeaderText = "el;";
			kalachakramTable.Columns[11].HeaderText = "el;rj;jpuk;";
			kalachakramTable.Columns[12].HeaderText = "gh";
			kalachakramTable.Columns[13].HeaderText = "et";
			kalachakramTable.Columns[14].HeaderText = "Mc";
			kalachakramTable = null;
		}
		else
		{
			Label1.Text = "Vedic Chart - 3 (Cuspal)";
			DataGridView kalachakramTable2 = KalachakramTable;
			kalachakramTable2.ColumnHeadersDefaultCellStyle.Font = new Font("Bookmn Old Style", 8f, (FontStyle)0);
			kalachakramTable2.DefaultCellStyle.Font = new Font("Bookmn Old Style", 8f, (FontStyle)0);
			kalachakramTable2.Columns[0].HeaderText = "CS";
			kalachakramTable2.Columns[1].HeaderText = "Sgl";
			kalachakramTable2.Columns[2].HeaderText = "Das";
			kalachakramTable2.Columns[3].HeaderText = "Star";
			kalachakramTable2.Columns[4].HeaderText = "(P)";
			kalachakramTable2.Columns[5].HeaderText = "N.R";
			kalachakramTable2.Columns[6].HeaderText = "D.M.S";
			kalachakramTable2.Columns[7].HeaderText = "Plan";
			kalachakramTable2.Columns[8].HeaderText = "Oc";
			kalachakramTable2.Columns[9].HeaderText = "Sgl";
			kalachakramTable2.Columns[10].HeaderText = "Stl";
			kalachakramTable2.Columns[11].HeaderText = "Star";
			kalachakramTable2.Columns[12].HeaderText = "(P)";
			kalachakramTable2.Columns[13].HeaderText = "N.R";
			kalachakramTable2.Columns[14].HeaderText = "E.D";
			kalachakramTable2 = null;
		}
		int num = 0;
		checked
		{
			foreach (DataGridViewRow item in (IEnumerable)KalachakramTable.Rows)
			{
				DataGridViewRow val = item;
				num += val.Height;
			}
			num += KalachakramTable.ColumnHeadersHeight;
			int num2 = 0;
			foreach (DataGridViewColumn item2 in (BaseCollection)KalachakramTable.Columns)
			{
				DataGridViewColumn val2 = item2;
				num2 += val2.Width;
			}
			num2 += KalachakramTable.RowHeadersWidth;
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		((Control)this).Hide();
	}

	private void TableLayoutPanel2_Paint(object sender, PaintEventArgs e)
	{
	}
}
