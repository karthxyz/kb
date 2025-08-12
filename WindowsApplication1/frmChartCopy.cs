using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmChartCopy : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridView3")]
	private DataGridView _DataGridView3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("DataGridView4")]
	private DataGridView _DataGridView4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn9")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn9;

	[AccessedThroughProperty("Column19")]
	private DataGridViewTextBoxColumn _Column19;

	[AccessedThroughProperty("DataGridViewTextBoxColumn10")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn11")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn11;

	[AccessedThroughProperty("Column20")]
	private DataGridViewTextBoxColumn _Column20;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("DataGridView5")]
	private DataGridView _DataGridView5;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridView6")]
	private DataGridView _DataGridView6;

	[AccessedThroughProperty("DataGridViewTextBoxColumn16")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn16;

	[AccessedThroughProperty("Column16")]
	private DataGridViewTextBoxColumn _Column16;

	[AccessedThroughProperty("DataGridViewTextBoxColumn17")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn17;

	[AccessedThroughProperty("DataGridViewTextBoxColumn18")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn18;

	[AccessedThroughProperty("DataGridViewTextBoxColumn19")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn19;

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

	[AccessedThroughProperty("DataGridViewTextBoxColumn20")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn20;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

	[AccessedThroughProperty("DataGridViewTextBoxColumn12")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn12;

	[AccessedThroughProperty("Column21")]
	private DataGridViewTextBoxColumn _Column21;

	[AccessedThroughProperty("DataGridViewTextBoxColumn13")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn14")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn14;

	[AccessedThroughProperty("DataGridViewTextBoxColumn15")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn15;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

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
			DataGridViewCellPaintingEventHandler val = new DataGridViewCellPaintingEventHandler(DataGridView1_CellPainting);
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellPainting -= val;
			}
			_DataGridView1 = value;
			if (_DataGridView1 != null)
			{
				_DataGridView1.CellPainting += val;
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellPaintingEventHandler val = new DataGridViewCellPaintingEventHandler(DataGridView2_CellPainting);
			if (_DataGridView2 != null)
			{
				_DataGridView2.CellPainting -= val;
			}
			_DataGridView2 = value;
			if (_DataGridView2 != null)
			{
				_DataGridView2.CellPainting += val;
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
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			DataGridViewCellPaintingEventHandler val = new DataGridViewCellPaintingEventHandler(DataGridView3_CellPainting);
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellPainting -= val;
			}
			_DataGridView3 = value;
			if (_DataGridView3 != null)
			{
				_DataGridView3.CellPainting += val;
			}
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
			_DataGridView4 = value;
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
			_DataGridView5 = value;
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
			_DataGridView6 = value;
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

	[DebuggerNonUserCode]
	public frmChartCopy()
	{
		((Form)this).Load += frmChartCopy_Load;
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
		//IL_0038: Expected O, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected O, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected O, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected O, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected O, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected O, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected O, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected O, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected O, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected O, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected O, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected O, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected O, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected O, but got Unknown
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Expected O, but got Unknown
		//IL_011f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Expected O, but got Unknown
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Expected O, but got Unknown
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected O, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Expected O, but got Unknown
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Expected O, but got Unknown
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Expected O, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Expected O, but got Unknown
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected O, but got Unknown
		//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Expected O, but got Unknown
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Expected O, but got Unknown
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected O, but got Unknown
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected O, but got Unknown
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Expected O, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Expected O, but got Unknown
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Expected O, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_023d: Expected O, but got Unknown
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected O, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026d: Expected O, but got Unknown
		//IL_026f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Expected O, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected O, but got Unknown
		//IL_0287: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Expected O, but got Unknown
		//IL_0293: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Expected O, but got Unknown
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Expected O, but got Unknown
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Expected O, but got Unknown
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c1: Expected O, but got Unknown
		//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Expected O, but got Unknown
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected O, but got Unknown
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Expected O, but got Unknown
		//IL_03d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Expected O, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Expected O, but got Unknown
		//IL_06bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c6: Expected O, but got Unknown
		//IL_0758: Unknown result type (might be due to invalid IL or missing references)
		//IL_0762: Expected O, but got Unknown
		//IL_09aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b4: Expected O, but got Unknown
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a54: Expected O, but got Unknown
		//IL_0ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de6: Expected O, but got Unknown
		//IL_0ec3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecd: Expected O, but got Unknown
		//IL_0f7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f86: Expected O, but got Unknown
		//IL_129c: Unknown result type (might be due to invalid IL or missing references)
		//IL_12a6: Expected O, but got Unknown
		//IL_137b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1385: Expected O, but got Unknown
		//IL_143b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1445: Expected O, but got Unknown
		//IL_173a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1744: Expected O, but got Unknown
		//IL_188a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1894: Expected O, but got Unknown
		//IL_1953: Unknown result type (might be due to invalid IL or missing references)
		//IL_195d: Expected O, but got Unknown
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
		DataGridViewCellStyle val18 = new DataGridViewCellStyle();
		DataGridViewCellStyle val19 = new DataGridViewCellStyle();
		DataGridView1 = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridView3 = new DataGridView();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		Label1 = new Label();
		Label2 = new Label();
		Label3 = new Label();
		DataGridView4 = new DataGridView();
		DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
		Column19 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
		Column20 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		DataGridView5 = new DataGridView();
		DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
		Column21 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
		Column17 = new DataGridViewTextBoxColumn();
		Column18 = new DataGridViewTextBoxColumn();
		Label4 = new Label();
		DataGridView6 = new DataGridView();
		DataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
		Column16 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn20 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView1).BeginInit();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)DataGridView3).BeginInit();
		((ISupportInitialize)DataGridView4).BeginInit();
		((ISupportInitialize)DataGridView5).BeginInit();
		((ISupportInitialize)DataGridView6).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView1.ColumnHeadersVisible = false;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[4]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column4
		});
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Window;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.ControlText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView1.DefaultCellStyle = val;
		DataGridView dataGridView = DataGridView1;
		Point location = new Point(2, 5);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val2.Alignment = (DataGridViewContentAlignment)32;
		val2.BackColor = Color.White;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = Color.White;
		val2.SelectionForeColor = Color.Black;
		val2.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowHeadersDefaultCellStyle = val2;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 80;
		DataGridView1.RowTemplate.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		DataGridView1.RowTemplate.DefaultCellStyle.BackColor = Color.White;
		DataGridView1.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView1.RowTemplate.Height = 135;
		DataGridView dataGridView2 = DataGridView1;
		Size size = new Size(482, 544);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 0;
		((DataGridViewColumn)Column1).HeaderText = "Col1";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column2).HeaderText = "Col2";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column3).HeaderText = "Col3";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column4).HeaderText = "Col4";
		((DataGridViewColumn)Column4).Name = "Column4";
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView2.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView2.ColumnHeadersVisible = false;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[4]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3,
			(DataGridViewColumn)DataGridViewTextBoxColumn4
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = SystemColors.Highlight;
		val3.SelectionForeColor = SystemColors.HighlightText;
		val3.WrapMode = (DataGridViewTriState)1;
		DataGridView2.DefaultCellStyle = val3;
		DataGridView dataGridView3 = DataGridView2;
		location = new Point(490, 5);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		val4.Alignment = (DataGridViewContentAlignment)32;
		val4.BackColor = Color.White;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = SystemColors.WindowText;
		val4.SelectionBackColor = Color.White;
		val4.SelectionForeColor = Color.Black;
		val4.WrapMode = (DataGridViewTriState)1;
		DataGridView2.RowHeadersDefaultCellStyle = val4;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.RowHeadersWidth = 80;
		DataGridView2.RowTemplate.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		DataGridView2.RowTemplate.DefaultCellStyle.BackColor = Color.White;
		DataGridView2.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView2.RowTemplate.Height = 67;
		DataGridView dataGridView4 = DataGridView2;
		size = new Size(376, 272);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView2).TabIndex = 1;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Col1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Col2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "Col3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "Col4";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		DataGridView3.AllowUserToAddRows = false;
		DataGridView3.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView3.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView3.ColumnHeadersVisible = false;
		DataGridView3.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[4]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6,
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8
		});
		val5.Alignment = (DataGridViewContentAlignment)16;
		val5.BackColor = SystemColors.Window;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.ControlText;
		val5.SelectionBackColor = SystemColors.Highlight;
		val5.SelectionForeColor = SystemColors.HighlightText;
		val5.WrapMode = (DataGridViewTriState)1;
		DataGridView3.DefaultCellStyle = val5;
		DataGridView dataGridView5 = DataGridView3;
		location = new Point(490, 276);
		((Control)dataGridView5).Location = location;
		((Control)DataGridView3).Name = "DataGridView3";
		val6.Alignment = (DataGridViewContentAlignment)32;
		val6.BackColor = Color.White;
		val6.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val6.ForeColor = SystemColors.WindowText;
		val6.SelectionBackColor = Color.White;
		val6.SelectionForeColor = Color.Black;
		val6.WrapMode = (DataGridViewTriState)1;
		DataGridView3.RowHeadersDefaultCellStyle = val6;
		DataGridView3.RowHeadersVisible = false;
		DataGridView3.RowHeadersWidth = 80;
		DataGridView3.RowTemplate.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		DataGridView3.RowTemplate.DefaultCellStyle.BackColor = Color.White;
		DataGridView3.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		DataGridView3.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView3.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView3.RowTemplate.Height = 67;
		DataGridView dataGridView6 = DataGridView3;
		size = new Size(376, 272);
		((Control)dataGridView6).Size = size;
		((Control)DataGridView3).TabIndex = 2;
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Col1";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Col2";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Col3";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "Col4";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		((Control)Label1).BackColor = Color.White;
		Label label = Label1;
		location = new Point(175, 213);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(132, 82);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 3;
		Label1.Text = "RASI CHART";
		Label1.TextAlign = (ContentAlignment)32;
		((Control)Label2).BackColor = Color.White;
		Label label3 = Label2;
		location = new Point(617, 102);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(132, 82);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 4;
		Label2.Text = "BAVA CHART";
		Label2.TextAlign = (ContentAlignment)32;
		((Control)Label3).BackColor = Color.White;
		Label label5 = Label3;
		location = new Point(617, 374);
		((Control)label5).Location = location;
		((Control)Label3).Name = "Label3";
		Label label6 = Label3;
		size = new Size(132, 82);
		((Control)label6).Size = size;
		((Control)Label3).TabIndex = 5;
		Label3.Text = "NAVAMSA CHART";
		Label3.TextAlign = (ContentAlignment)32;
		DataGridView4.AllowUserToAddRows = false;
		DataGridView4.BackgroundColor = SystemColors.ButtonHighlight;
		val7.Alignment = (DataGridViewContentAlignment)16;
		val7.BackColor = SystemColors.ButtonHighlight;
		val7.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val7.ForeColor = SystemColors.WindowText;
		val7.SelectionBackColor = SystemColors.ControlLightLight;
		val7.SelectionForeColor = SystemColors.HighlightText;
		val7.WrapMode = (DataGridViewTriState)1;
		DataGridView4.ColumnHeadersDefaultCellStyle = val7;
		DataGridView4.ColumnHeadersHeight = 20;
		DataGridView4.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)1;
		DataGridView4.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn9,
			(DataGridViewColumn)Column19,
			(DataGridViewColumn)DataGridViewTextBoxColumn10,
			(DataGridViewColumn)DataGridViewTextBoxColumn11,
			(DataGridViewColumn)Column20,
			(DataGridViewColumn)Column13
		});
		val8.Alignment = (DataGridViewContentAlignment)16;
		val8.BackColor = SystemColors.Window;
		val8.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val8.ForeColor = SystemColors.ControlText;
		val8.SelectionBackColor = SystemColors.ControlLightLight;
		val8.SelectionForeColor = SystemColors.HighlightText;
		val8.WrapMode = (DataGridViewTriState)2;
		DataGridView4.DefaultCellStyle = val8;
		DataGridView4.GridColor = Color.FromArgb(255, 255, 192);
		DataGridView dataGridView7 = DataGridView4;
		location = new Point(872, 5);
		((Control)dataGridView7).Location = location;
		((Control)DataGridView4).Name = "DataGridView4";
		val9.Alignment = (DataGridViewContentAlignment)16;
		val9.BackColor = SystemColors.Control;
		val9.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val9.ForeColor = SystemColors.WindowText;
		val9.SelectionBackColor = SystemColors.ControlLightLight;
		val9.SelectionForeColor = SystemColors.ControlLightLight;
		val9.WrapMode = (DataGridViewTriState)1;
		DataGridView4.RowHeadersDefaultCellStyle = val9;
		DataGridView4.RowHeadersVisible = false;
		DataGridView4.RowHeadersWidthSizeMode = (DataGridViewRowHeadersWidthSizeMode)3;
		val10.SelectionBackColor = Color.White;
		val10.SelectionForeColor = Color.Black;
		DataGridView4.RowsDefaultCellStyle = val10;
		DataGridView4.RowTemplate.DefaultCellStyle.ForeColor = Color.FromArgb(0, 0, 192);
		DataGridView4.RowTemplate.Height = 16;
		DataGridView4.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView4.ScrollBars = (ScrollBars)0;
		DataGridView4.SelectionMode = (DataGridViewSelectionMode)0;
		DataGridView dataGridView8 = DataGridView4;
		size = new Size(315, 177);
		((Control)dataGridView8).Size = size;
		((Control)DataGridView4).TabIndex = 155;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val11.SelectionBackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).DefaultCellStyle = val11;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Name = "DataGridViewTextBoxColumn9";
		DataGridViewTextBoxColumn9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn9).Width = 34;
		((DataGridViewColumn)Column19).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column19).FillWeight = 145.2702f;
		((DataGridViewColumn)Column19).HeaderText = "PSig";
		((DataGridViewColumn)Column19).Name = "Column19";
		((DataGridViewColumn)Column19).Width = 50;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).FillWeight = 67.56757f;
		((DataGridViewColumn)DataGridViewTextBoxColumn10).HeaderText = "Oc";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Name = "DataGridViewTextBoxColumn10";
		((DataGridViewColumn)DataGridViewTextBoxColumn10).Width = 25;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn11).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Name = "DataGridViewTextBoxColumn11";
		((DataGridViewColumn)DataGridViewTextBoxColumn11).Width = 34;
		((DataGridViewColumn)Column20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column20).FillWeight = 87.16216f;
		((DataGridViewColumn)Column20).HeaderText = "SLSig";
		((DataGridViewColumn)Column20).Name = "Column20";
		((DataGridViewColumn)Column13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column13).HeaderText = "Oc";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column13).Width = 24;
		DataGridView5.AllowUserToAddRows = false;
		DataGridView5.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView5.BackgroundColor = SystemColors.ButtonHighlight;
		val12.Alignment = (DataGridViewContentAlignment)16;
		val12.BackColor = SystemColors.Control;
		val12.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val12.ForeColor = SystemColors.WindowText;
		val12.SelectionBackColor = SystemColors.Highlight;
		val12.SelectionForeColor = Color.Black;
		val12.WrapMode = (DataGridViewTriState)1;
		DataGridView5.ColumnHeadersDefaultCellStyle = val12;
		DataGridView5.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView5.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[7]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn12,
			(DataGridViewColumn)Column21,
			(DataGridViewColumn)DataGridViewTextBoxColumn13,
			(DataGridViewColumn)DataGridViewTextBoxColumn14,
			(DataGridViewColumn)DataGridViewTextBoxColumn15,
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)Column18
		});
		val13.Alignment = (DataGridViewContentAlignment)16;
		val13.BackColor = SystemColors.Window;
		val13.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val13.ForeColor = SystemColors.ControlText;
		val13.SelectionBackColor = SystemColors.Highlight;
		val13.SelectionForeColor = Color.Black;
		val13.WrapMode = (DataGridViewTriState)2;
		DataGridView5.DefaultCellStyle = val13;
		DataGridView5.GridColor = Color.FromArgb(255, 224, 192);
		DataGridView dataGridView9 = DataGridView5;
		location = new Point(872, 188);
		((Control)dataGridView9).Location = location;
		((Control)DataGridView5).Name = "DataGridView5";
		val14.Alignment = (DataGridViewContentAlignment)16;
		val14.BackColor = SystemColors.Control;
		val14.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val14.ForeColor = SystemColors.WindowText;
		val14.SelectionBackColor = SystemColors.Highlight;
		val14.SelectionForeColor = Color.White;
		val14.WrapMode = (DataGridViewTriState)1;
		DataGridView5.RowHeadersDefaultCellStyle = val14;
		DataGridView5.RowHeadersVisible = false;
		DataGridView5.RowTemplate.Height = 16;
		DataGridView5.ScrollBars = (ScrollBars)0;
		DataGridView5.SelectionMode = (DataGridViewSelectionMode)0;
		DataGridView dataGridView10 = DataGridView5;
		size = new Size(315, 205);
		((Control)dataGridView10).Size = size;
		((Control)DataGridView5).TabIndex = 156;
		val15.SelectionBackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).DefaultCellStyle = val15;
		((DataGridViewColumn)DataGridViewTextBoxColumn12).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn12).Name = "DataGridViewTextBoxColumn12";
		((DataGridViewColumn)Column21).HeaderText = "DMS";
		((DataGridViewColumn)Column21).Name = "Column21";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		((DataGridViewColumn)DataGridViewTextBoxColumn13).HeaderText = "Star";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Name = "DataGridViewTextBoxColumn13";
		((DataGridViewColumn)DataGridViewTextBoxColumn13).Width = 51;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn14).HeaderText = "Pada";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Name = "DataGridViewTextBoxColumn14";
		((DataGridViewColumn)DataGridViewTextBoxColumn14).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn15).HeaderText = "Stl";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Name = "DataGridViewTextBoxColumn15";
		((DataGridViewColumn)DataGridViewTextBoxColumn15).Width = 30;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column17).HeaderText = "amsam";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 40;
		((DataGridViewColumn)Column18).HeaderText = "A/U/N/S";
		((DataGridViewColumn)Column18).Name = "Column18";
		((Control)Label4).BackColor = Color.White;
		Label4.BorderStyle = (BorderStyle)1;
		Label label7 = Label4;
		location = new Point(872, 397);
		((Control)label7).Location = location;
		((Control)Label4).Name = "Label4";
		Label label8 = Label4;
		size = new Size(315, 152);
		((Control)label8).Size = size;
		((Control)Label4).TabIndex = 157;
		Label4.Text = "RASI CHART";
		Label4.TextAlign = (ContentAlignment)32;
		DataGridView6.BackgroundColor = SystemColors.ButtonHighlight;
		val16.Alignment = (DataGridViewContentAlignment)16;
		val16.BackColor = SystemColors.Control;
		val16.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val16.ForeColor = SystemColors.WindowText;
		val16.SelectionBackColor = SystemColors.Highlight;
		val16.SelectionForeColor = SystemColors.HighlightText;
		val16.WrapMode = (DataGridViewTriState)1;
		DataGridView6.ColumnHeadersDefaultCellStyle = val16;
		DataGridView6.ColumnHeadersHeight = 20;
		DataGridView6.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[16]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn16,
			(DataGridViewColumn)Column16,
			(DataGridViewColumn)DataGridViewTextBoxColumn17,
			(DataGridViewColumn)DataGridViewTextBoxColumn18,
			(DataGridViewColumn)DataGridViewTextBoxColumn19,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)DataGridViewTextBoxColumn20,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)Column15
		});
		val17.Alignment = (DataGridViewContentAlignment)16;
		val17.BackColor = SystemColors.Window;
		val17.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val17.ForeColor = SystemColors.ControlText;
		val17.SelectionBackColor = SystemColors.Highlight;
		val17.SelectionForeColor = SystemColors.HighlightText;
		val17.WrapMode = (DataGridViewTriState)2;
		DataGridView6.DefaultCellStyle = val17;
		DataGridView6.EditMode = (DataGridViewEditMode)4;
		DataGridView6.GridColor = Color.FromArgb(255, 255, 192);
		DataGridView dataGridView11 = DataGridView6;
		location = new Point(2, 553);
		((Control)dataGridView11).Location = location;
		((Control)DataGridView6).Name = "DataGridView6";
		val18.Alignment = (DataGridViewContentAlignment)16;
		val18.BackColor = SystemColors.Control;
		val18.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val18.ForeColor = SystemColors.WindowText;
		val18.SelectionBackColor = SystemColors.Highlight;
		val18.SelectionForeColor = SystemColors.HighlightText;
		val18.WrapMode = (DataGridViewTriState)1;
		DataGridView6.RowHeadersDefaultCellStyle = val18;
		DataGridView6.RowHeadersVisible = false;
		DataGridView6.RowHeadersWidth = 38;
		val19.ForeColor = Color.FromArgb(0, 0, 192);
		val19.SelectionBackColor = Color.FromArgb(255, 255, 192);
		val19.SelectionForeColor = Color.FromArgb(0, 0, 192);
		DataGridView6.RowsDefaultCellStyle = val19;
		DataGridView6.RowTemplate.Height = 15;
		DataGridView6.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView6.ScrollBars = (ScrollBars)0;
		DataGridView dataGridView12 = DataGridView6;
		size = new Size(1185, 159);
		((Control)dataGridView12).Size = size;
		((Control)DataGridView6).TabIndex = 167;
		((DataGridViewColumn)DataGridViewTextBoxColumn16).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Name = "DataGridViewTextBoxColumn16";
		((DataGridViewColumn)DataGridViewTextBoxColumn16).Width = 32;
		((DataGridViewColumn)Column16).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column16).HeaderText = "S.Date";
		((DataGridViewColumn)Column16).Name = "Column16";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Name = "DataGridViewTextBoxColumn17";
		((DataGridViewColumn)DataGridViewTextBoxColumn17).Width = 32;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn18).HeaderText = "S.Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn18).Name = "DataGridViewTextBoxColumn18";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).HeaderText = "Bhu";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Name = "DataGridViewTextBoxColumn19";
		((DataGridViewColumn)DataGridViewTextBoxColumn19).Width = 32;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column5).HeaderText = "S.Date";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column6).HeaderText = "Bhu";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).Width = 32;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column7).HeaderText = "S.Date";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column8).HeaderText = "Bhu";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).Width = 32;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column9).HeaderText = "S.Date";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column10).HeaderText = "Bhu";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).Width = 32;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column11).HeaderText = "S.Date";
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column12).HeaderText = "Bhu";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).Width = 32;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn20).HeaderText = "S.Date";
		((DataGridViewColumn)DataGridViewTextBoxColumn20).Name = "DataGridViewTextBoxColumn20";
		((DataGridViewColumn)Column14).HeaderText = "Bhu";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column14).Width = 32;
		((DataGridViewColumn)Column15).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column15).HeaderText = "S.Date";
		((DataGridViewColumn)Column15).Name = "Column15";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1189, 716);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)DataGridView6);
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)DataGridView5);
		((Control)this).Controls.Add((Control)(object)DataGridView4);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)DataGridView3);
		((Control)this).Controls.Add((Control)(object)DataGridView2);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Name = "frmChartCopy";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Vedic Chart Details";
		((ISupportInitialize)DataGridView1).EndInit();
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)DataGridView3).EndInit();
		((ISupportInitialize)DataGridView4).EndInit();
		((ISupportInitialize)DataGridView5).EndInit();
		((ISupportInitialize)DataGridView6).EndInit();
		((Control)this).ResumeLayout(false);
	}

	private void frmChartCopy_Load(object sender, EventArgs e)
	{
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected O, but got Unknown
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected O, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Expected O, but got Unknown
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Expected O, but got Unknown
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Expected O, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected O, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Expected O, but got Unknown
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			DataGridView1.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
			DataGridView2.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView3.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView4.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView5.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView6.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
		}
		else
		{
			DataGridView1.DefaultCellStyle.Font = new Font("Bookman Old", 11f, (FontStyle)0);
			DataGridView2.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			DataGridView3.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			DataGridView4.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			DataGridView5.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
			DataGridView6.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
		}
		string[] array = Strings.Split(MyProject.Forms.FrmMain.rasi07, "\r\n", -1, (CompareMethod)0);
		string[] array2 = Strings.Split(MyProject.Forms.FrmMain.rasi08, "\r\n", -1, (CompareMethod)0);
		string[] array3 = Strings.Split(MyProject.Forms.FrmMain.rasi09, "\r\n", -1, (CompareMethod)0);
		string[] array4 = Strings.Split(MyProject.Forms.FrmMain.rasi10, "\r\n", -1, (CompareMethod)0);
		string[] array5 = Strings.Split(MyProject.Forms.FrmMain.rasi11, "\r\n", -1, (CompareMethod)0);
		string[] array6 = Strings.Split(MyProject.Forms.FrmMain.rasi12, "\r\n", -1, (CompareMethod)0);
		Array.Reverse((Array)array);
		Array.Reverse((Array)array2);
		Array.Reverse((Array)array3);
		Array.Reverse((Array)array4);
		Array.Reverse((Array)array5);
		Array.Reverse((Array)array6);
		MyProject.Forms.FrmMain.rasi07 = string.Join("\r\n", array);
		MyProject.Forms.FrmMain.rasi08 = string.Join("\r\n", array2);
		MyProject.Forms.FrmMain.rasi09 = string.Join("\r\n", array3);
		MyProject.Forms.FrmMain.rasi10 = string.Join("\r\n", array4);
		MyProject.Forms.FrmMain.rasi11 = string.Join("\r\n", array5);
		MyProject.Forms.FrmMain.rasi12 = string.Join("\r\n", array6);
		DataGridView1.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.rasi12,
			MyProject.Forms.FrmMain.rasi01,
			MyProject.Forms.FrmMain.rasi02,
			MyProject.Forms.FrmMain.rasi03
		});
		DataGridView1.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.rasi11,
			"",
			"",
			MyProject.Forms.FrmMain.rasi04
		});
		DataGridView1.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.rasi10,
			"",
			"",
			MyProject.Forms.FrmMain.rasi05
		});
		DataGridView1.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.rasi09,
			MyProject.Forms.FrmMain.rasi08,
			MyProject.Forms.FrmMain.rasi07,
			MyProject.Forms.FrmMain.rasi06
		});
		DataGridView2.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.bava12,
			MyProject.Forms.FrmMain.bava01,
			MyProject.Forms.FrmMain.bava02,
			MyProject.Forms.FrmMain.bava03
		});
		DataGridView2.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.bava11,
			"",
			"",
			MyProject.Forms.FrmMain.bava04
		});
		DataGridView2.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.bava10,
			"",
			"",
			MyProject.Forms.FrmMain.bava05
		});
		DataGridView2.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.bava09,
			MyProject.Forms.FrmMain.bava08,
			MyProject.Forms.FrmMain.bava07,
			MyProject.Forms.FrmMain.bava06
		});
		DataGridView3.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.nav12,
			MyProject.Forms.FrmMain.nav01,
			MyProject.Forms.FrmMain.nav02,
			MyProject.Forms.FrmMain.nav03
		});
		DataGridView3.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.nav11,
			"",
			"",
			MyProject.Forms.FrmMain.nav04
		});
		DataGridView3.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.nav10,
			"",
			"",
			MyProject.Forms.FrmMain.nav05
		});
		DataGridView3.Rows.Add(new object[4]
		{
			MyProject.Forms.FrmMain.nav09,
			MyProject.Forms.FrmMain.nav08,
			MyProject.Forms.FrmMain.nav07,
			MyProject.Forms.FrmMain.nav06
		});
		checked
		{
			int num = MyProject.Forms.Chart.DataGridView1.Rows.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				DataGridView4.Rows.Add((from DataGridViewCell c in (IEnumerable)MyProject.Forms.Chart.DataGridView1.Rows[num2].Cells
					select c.Value).ToArray());
				num2++;
			}
			int num5 = MyProject.Forms.Chart.DataGridView3.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DataGridView5.Rows.Add((from DataGridViewCell c in (IEnumerable)MyProject.Forms.Chart.DataGridView3.Rows[num6].Cells
					select c.Value).ToArray());
				num6++;
			}
			int num8 = MyProject.Forms.Chart.DataGridView4.Rows.Count - 1;
			int num9 = 0;
			while (true)
			{
				int num10 = num9;
				int num4 = num8;
				if (num10 <= num4)
				{
					DataGridView6.Rows.Add((from DataGridViewCell c in (IEnumerable)MyProject.Forms.Chart.DataGridView4.Rows[num9].Cells
						select c.Value).ToArray());
					num9++;
					continue;
				}
				break;
			}
		}
	}

	private void DataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		checked
		{
			if ((e.RowIndex == 1 && ((e.ColumnIndex == 1) | (e.ColumnIndex == 2))) ? true : false)
			{
				Brush val = (Brush)new SolidBrush(DataGridView1.GridColor);
				try
				{
					Brush val2 = (Brush)new SolidBrush(e.CellStyle.BackColor);
					try
					{
						Pen val3 = new Pen(val);
						try
						{
							e.Graphics.FillRectangle(val2, e.CellBounds);
							if (e.ColumnIndex == 2)
							{
								e.Graphics.DrawLine(val3, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
							}
							if (e.ColumnIndex == 2)
							{
								e.Graphics.DrawString(Conversions.ToString(e.Value), e.CellStyle.Font, Brushes.Black, (float)((double)e.CellBounds.X - (double)e.CellBounds.X / 4.0), (float)(e.CellBounds.Y + 5));
							}
							((HandledEventArgs)(object)e).Handled = true;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (e.RowIndex != 2 || !((e.ColumnIndex == 1) | (e.ColumnIndex == 2)) || 1 == 0)
			{
				return;
			}
			Brush val4 = (Brush)new SolidBrush(DataGridView1.GridColor);
			try
			{
				Brush val5 = (Brush)new SolidBrush(e.CellStyle.BackColor);
				try
				{
					Pen val6 = new Pen(val4);
					try
					{
						e.Graphics.FillRectangle(val5, e.CellBounds);
						e.Graphics.DrawLine(val6, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);
						if (e.ColumnIndex == 2)
						{
							e.Graphics.DrawLine(val6, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
						}
						if (e.ColumnIndex == 2)
						{
							e.Graphics.DrawString(Conversions.ToString(e.Value), e.CellStyle.Font, Brushes.Black, (float)((double)e.CellBounds.X - (double)e.CellBounds.X / 4.0), (float)(e.CellBounds.Y + 5));
						}
						((HandledEventArgs)(object)e).Handled = true;
					}
					finally
					{
						((IDisposable)val6)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
	}

	private void DataGridView2_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		checked
		{
			if ((e.RowIndex == 1 && ((e.ColumnIndex == 1) | (e.ColumnIndex == 2))) ? true : false)
			{
				Brush val = (Brush)new SolidBrush(DataGridView2.GridColor);
				try
				{
					Brush val2 = (Brush)new SolidBrush(e.CellStyle.BackColor);
					try
					{
						Pen val3 = new Pen(val);
						try
						{
							e.Graphics.FillRectangle(val2, e.CellBounds);
							if (e.ColumnIndex == 2)
							{
								e.Graphics.DrawLine(val3, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
							}
							if (e.ColumnIndex == 2)
							{
								e.Graphics.DrawString(Conversions.ToString(e.Value), e.CellStyle.Font, Brushes.Black, (float)((double)e.CellBounds.X - (double)e.CellBounds.X / 4.0), (float)(e.CellBounds.Y + 5));
							}
							((HandledEventArgs)(object)e).Handled = true;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (e.RowIndex != 2 || !((e.ColumnIndex == 1) | (e.ColumnIndex == 2)) || 1 == 0)
			{
				return;
			}
			Brush val4 = (Brush)new SolidBrush(DataGridView2.GridColor);
			try
			{
				Brush val5 = (Brush)new SolidBrush(e.CellStyle.BackColor);
				try
				{
					Pen val6 = new Pen(val4);
					try
					{
						e.Graphics.FillRectangle(val5, e.CellBounds);
						e.Graphics.DrawLine(val6, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);
						if (e.ColumnIndex == 2)
						{
							e.Graphics.DrawLine(val6, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
						}
						if (e.ColumnIndex == 2)
						{
							e.Graphics.DrawString(Conversions.ToString(e.Value), e.CellStyle.Font, Brushes.Black, (float)((double)e.CellBounds.X - (double)e.CellBounds.X / 4.0), (float)(e.CellBounds.Y + 5));
						}
						((HandledEventArgs)(object)e).Handled = true;
					}
					finally
					{
						((IDisposable)val6)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
	}

	private void DataGridView3_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Expected O, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected O, but got Unknown
		checked
		{
			if ((e.RowIndex == 1 && ((e.ColumnIndex == 1) | (e.ColumnIndex == 2))) ? true : false)
			{
				Brush val = (Brush)new SolidBrush(DataGridView3.GridColor);
				try
				{
					Brush val2 = (Brush)new SolidBrush(e.CellStyle.BackColor);
					try
					{
						Pen val3 = new Pen(val);
						try
						{
							e.Graphics.FillRectangle(val2, e.CellBounds);
							if (e.ColumnIndex == 2)
							{
								e.Graphics.DrawLine(val3, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
							}
							if (e.ColumnIndex == 2)
							{
								e.Graphics.DrawString(Conversions.ToString(e.Value), e.CellStyle.Font, Brushes.Black, (float)((double)e.CellBounds.X - (double)e.CellBounds.X / 4.0), (float)(e.CellBounds.Y + 5));
							}
							((HandledEventArgs)(object)e).Handled = true;
						}
						finally
						{
							((IDisposable)val3)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val2)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val)?.Dispose();
				}
			}
			if (e.RowIndex != 2 || !((e.ColumnIndex == 1) | (e.ColumnIndex == 2)) || 1 == 0)
			{
				return;
			}
			Brush val4 = (Brush)new SolidBrush(DataGridView3.GridColor);
			try
			{
				Brush val5 = (Brush)new SolidBrush(e.CellStyle.BackColor);
				try
				{
					Pen val6 = new Pen(val4);
					try
					{
						e.Graphics.FillRectangle(val5, e.CellBounds);
						e.Graphics.DrawLine(val6, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right - 1, e.CellBounds.Bottom - 1);
						if (e.ColumnIndex == 2)
						{
							e.Graphics.DrawLine(val6, e.CellBounds.Right - 1, e.CellBounds.Top, e.CellBounds.Right - 1, e.CellBounds.Bottom);
						}
						if (e.ColumnIndex == 2)
						{
							e.Graphics.DrawString(Conversions.ToString(e.Value), e.CellStyle.Font, Brushes.Black, (float)((double)e.CellBounds.X - (double)e.CellBounds.X / 4.0), (float)(e.CellBounds.Y + 5));
						}
						((HandledEventArgs)(object)e).Handled = true;
					}
					finally
					{
						((IDisposable)val6)?.Dispose();
					}
				}
				finally
				{
					((IDisposable)val5)?.Dispose();
				}
			}
			finally
			{
				((IDisposable)val4)?.Dispose();
			}
		}
	}

	private void MergeCells(int RowId1, int RowId2, int Column, bool isSelected, DataGridView dataGrid)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Expected O, but got Unknown
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Expected O, but got Unknown
		Graphics val = ((Control)dataGrid).CreateGraphics();
		val.CompositingQuality = (CompositingQuality)2;
		val.SmoothingMode = (SmoothingMode)4;
		Pen val2 = new Pen(dataGrid.GridColor);
		Rectangle cellDisplayRectangle = dataGrid.GetCellDisplayRectangle(Column, RowId1, true);
		Rectangle cellDisplayRectangle2 = dataGrid.GetCellDisplayRectangle(Column, RowId2, true);
		if (cellDisplayRectangle.IsEmpty & cellDisplayRectangle2.IsEmpty)
		{
			return;
		}
		checked
		{
			if (cellDisplayRectangle.IsEmpty)
			{
				int height = dataGrid.Rows[0].Height;
				if (dataGrid.VerticalScrollingOffset != 0)
				{
					RowId1 = (((double)dataGrid.VerticalScrollingOffset / (double)height == 0.0) ? ((int)Math.Round((double)dataGrid.VerticalScrollingOffset / (double)height)) : ((!unchecked((((double)dataGrid.VerticalScrollingOffset / (double)height != 0.0) & (dataGrid.VerticalScrollingOffset % height == 0)) | (((double)dataGrid.VerticalScrollingOffset / (double)height == 0.0) & (dataGrid.VerticalScrollingOffset % height != 0)))) ? ((int)Math.Round((double)dataGrid.VerticalScrollingOffset / (double)height + 1.0)) : ((int)Math.Round((double)dataGrid.VerticalScrollingOffset / (double)height))));
				}
				cellDisplayRectangle = dataGrid.GetCellDisplayRectangle(Column, RowId1, true);
			}
			int num = 0;
			string empty = string.Empty;
			int num2 = RowId1;
			while (true)
			{
				int num3 = num2;
				int num4 = RowId2;
				if (num3 > num4)
				{
					break;
				}
				num += dataGrid.GetCellDisplayRectangle(Column, num2, false).Height;
				num2++;
			}
			Rectangle rectangle = new Rectangle(cellDisplayRectangle.X, cellDisplayRectangle.Y, cellDisplayRectangle.Width - 2, num - 1);
			object obj = Interaction.IIf(isSelected, (object)dataGrid.DefaultCellStyle.SelectionBackColor, (object)dataGrid.DefaultCellStyle.BackColor);
			Color color = default(Color);
			val.FillRectangle((Brush)new SolidBrush((obj != null) ? ((Color)obj) : color), rectangle);
			val.DrawRectangle(val2, rectangle);
			string? text = dataGrid.Rows[RowId1].Cells[Column].Value.ToString();
			Font font = dataGrid.DefaultCellStyle.Font;
			object obj2 = Interaction.IIf(isSelected, (object)dataGrid.DefaultCellStyle.SelectionForeColor, (object)dataGrid.DefaultCellStyle.ForeColor);
			val.DrawString(text, font, (Brush)new SolidBrush((obj2 != null) ? ((Color)obj2) : color), (float)((double)rectangle.X + (double)rectangle.Width / 3.0), (float)((double)rectangle.Y + (double)rectangle.Height / 3.0));
			val.Dispose();
		}
	}
}
