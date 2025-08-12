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
public class Kalachakram : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("KalachakramTable")]
	private DataGridView _KalachakramTable;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn32")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn32;

	[AccessedThroughProperty("DataGridViewTextBoxColumn33")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn33;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("DataGridViewTextBoxColumn34")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn34;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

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

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("DataGridViewTextBoxColumn43")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn43;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn44")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn44;

	[AccessedThroughProperty("DataGridViewTextBoxColumn45")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn45;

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

	[DebuggerNonUserCode]
	public Kalachakram()
	{
		((Form)this).Load += Kalachakram_Load;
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
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected O, but got Unknown
		//IL_0499: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a3: Expected O, but got Unknown
		//IL_055d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Expected O, but got Unknown
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Expected O, but got Unknown
		//IL_068f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0699: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		Button1 = new Button();
		KalachakramTable = new DataGridView();
		Label1 = new Label();
		DataGridViewTextBoxColumn32 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn33 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn34 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn35 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn36 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn38 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn40 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn41 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn42 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn43 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn44 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn45 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)KalachakramTable).BeginInit();
		((Control)this).SuspendLayout();
		((ButtonBase)Button1).BackColor = Color.Red;
		((Control)Button1).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Button1).ForeColor = Color.White;
		Button button = Button1;
		Point location = new Point(1074, 8);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		Size size = new Size(35, 27);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 43;
		((ButtonBase)Button1).Text = "X";
		((ButtonBase)Button1).UseVisualStyleBackColor = false;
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
		KalachakramTable.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[26]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn32,
			(DataGridViewColumn)DataGridViewTextBoxColumn33,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)DataGridViewTextBoxColumn34,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)DataGridViewTextBoxColumn35,
			(DataGridViewColumn)DataGridViewTextBoxColumn36,
			(DataGridViewColumn)DataGridViewTextBoxColumn38,
			(DataGridViewColumn)DataGridViewTextBoxColumn40,
			(DataGridViewColumn)DataGridViewTextBoxColumn41,
			(DataGridViewColumn)DataGridViewTextBoxColumn42,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column14,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column13,
			(DataGridViewColumn)DataGridViewTextBoxColumn43,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)DataGridViewTextBoxColumn44,
			(DataGridViewColumn)DataGridViewTextBoxColumn45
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
		location = new Point(13, 41);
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
		size = new Size(1094, 455);
		((Control)kalachakramTable2).Size = size;
		((Control)KalachakramTable).TabIndex = 152;
		((Control)KalachakramTable).TabStop = false;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Verdana", 15f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label1;
		location = new Point(12, 8);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(525, 36);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 156;
		Label1.Text = "Vedic Chart - 2 (Kalachakram)";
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
		((DataGridViewColumn)Column5).HeaderText = "Motion";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column5).ReadOnly = true;
		((DataGridViewColumn)Column2).HeaderText = "Element";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column2).ReadOnly = true;
		((DataGridViewColumn)Column7).HeaderText = "Gender";
		((DataGridViewColumn)Column7).Name = "Column7";
		((DataGridViewColumn)Column7).ReadOnly = true;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column8).HeaderText = "Legs";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column8).ReadOnly = true;
		((DataGridViewColumn)Column8).Width = 20;
		((DataGridViewColumn)Column9).HeaderText = "Colour";
		((DataGridViewColumn)Column9).Name = "Column9";
		((DataGridViewColumn)Column9).ReadOnly = true;
		((DataGridViewColumn)Column10).HeaderText = "Height";
		((DataGridViewColumn)Column10).Name = "Column10";
		((DataGridViewColumn)Column10).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).HeaderText = "DSL";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn34).Name = "DataGridViewTextBoxColumn34";
		((DataGridViewColumn)DataGridViewTextBoxColumn34).ReadOnly = true;
		DataGridViewTextBoxColumn34.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column1).HeaderText = "Pada";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column1).ReadOnly = true;
		((DataGridViewColumn)Column1).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).HeaderText = "BTL";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn35).Name = "DataGridViewTextBoxColumn35";
		((DataGridViewColumn)DataGridViewTextBoxColumn35).ReadOnly = true;
		DataGridViewTextBoxColumn35.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn36).FillWeight = 90.16443f;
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
		((DataGridViewColumn)DataGridViewTextBoxColumn40).FillWeight = 120.8372f;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).HeaderText = "Plan";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).MinimumWidth = 6;
		((DataGridViewColumn)DataGridViewTextBoxColumn40).Name = "DataGridViewTextBoxColumn40";
		((DataGridViewColumn)DataGridViewTextBoxColumn40).ReadOnly = true;
		DataGridViewTextBoxColumn40.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).HeaderText = "H";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Name = "DataGridViewTextBoxColumn41";
		((DataGridViewColumn)DataGridViewTextBoxColumn41).ReadOnly = true;
		DataGridViewTextBoxColumn41.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn41).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).HeaderText = "SGL";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn42).Name = "DataGridViewTextBoxColumn42";
		((DataGridViewColumn)DataGridViewTextBoxColumn42).ReadOnly = true;
		DataGridViewTextBoxColumn42.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column6).HeaderText = "Motion";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column6).ReadOnly = true;
		((DataGridViewColumn)Column3).HeaderText = "Element";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column3).ReadOnly = true;
		((DataGridViewColumn)Column14).HeaderText = "Gender";
		((DataGridViewColumn)Column14).Name = "Column14";
		((DataGridViewColumn)Column14).ReadOnly = true;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column11).HeaderText = "Legs";
		((DataGridViewColumn)Column11).Name = "Column11";
		((DataGridViewColumn)Column11).ReadOnly = true;
		((DataGridViewColumn)Column11).Width = 20;
		((DataGridViewColumn)Column12).HeaderText = "Colour";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).ReadOnly = true;
		((DataGridViewColumn)Column13).HeaderText = "Height";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column13).ReadOnly = true;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).HeaderText = "STL";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn43).Name = "DataGridViewTextBoxColumn43";
		((DataGridViewColumn)DataGridViewTextBoxColumn43).ReadOnly = true;
		DataGridViewTextBoxColumn43.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column4).HeaderText = "Pada";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).ReadOnly = true;
		((DataGridViewColumn)Column4).Width = 20;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).HeaderText = "SBL";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).MinimumWidth = 4;
		((DataGridViewColumn)DataGridViewTextBoxColumn44).Name = "DataGridViewTextBoxColumn44";
		((DataGridViewColumn)DataGridViewTextBoxColumn44).ReadOnly = true;
		DataGridViewTextBoxColumn44.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).FillWeight = 90.16443f;
		((DataGridViewColumn)DataGridViewTextBoxColumn45).HeaderText = "SSB";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).Name = "DataGridViewTextBoxColumn45";
		((DataGridViewColumn)DataGridViewTextBoxColumn45).ReadOnly = true;
		DataGridViewTextBoxColumn45.SortMode = (DataGridViewColumnSortMode)0;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1117, 508);
		((Form)this).ClientSize = size;
		((Form)this).ControlBox = false;
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)KalachakramTable);
		((Form)this).FormBorderStyle = (FormBorderStyle)3;
		((Control)this).Name = "Kalachakram";
		((Form)this).SizeGripStyle = (SizeGripStyle)1;
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Kalachakram";
		((ISupportInitialize)KalachakramTable).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		((Control)this).Hide();
	}

	private void Kalachakram_Load(object sender, EventArgs e)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected O, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected O, but got Unknown
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			Label1.Text = "ப\u0bbeரம\u0bcdபர\u0bbfய ஜ\u0bcbத\u0bbfட வ\u0bbfளக\u0bcdகப\u0bcdபடம\u0bcd - 2 (க\u0bbeலச\u0bcdசக\u0bcdகரம\u0bcd)";
		}
		else
		{
			Label1.Text = "Vedic Chart - 2 (Kalachakram)";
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
			DataGridView kalachakramTable = KalachakramTable;
			Size clientSize = new Size(num2 + 10, num + 10);
			((Control)kalachakramTable).ClientSize = clientSize;
			clientSize = new Size(num2 + 50, num + 70);
			((Form)this).ClientSize = clientSize;
		}
	}
}
