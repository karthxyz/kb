using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmLagnadasaRP : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("RP")]
	private DataGridView _RP;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column17")]
	private DataGridViewTextBoxColumn _Column17;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Sgn")]
	private DataGridViewTextBoxColumn _Sgn;

	[AccessedThroughProperty("Column10")]
	private DataGridViewTextBoxColumn _Column10;

	[AccessedThroughProperty("Column11")]
	private DataGridViewTextBoxColumn _Column11;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column9")]
	private DataGridViewTextBoxColumn _Column9;

	[AccessedThroughProperty("Column18")]
	private DataGridViewTextBoxColumn _Column18;

	[AccessedThroughProperty("Column23")]
	private DataGridViewTextBoxColumn _Column23;

	[AccessedThroughProperty("Column24")]
	private DataGridViewTextBoxColumn _Column24;

	[AccessedThroughProperty("TableLayoutPanel1")]
	private TableLayoutPanel _TableLayoutPanel1;

	[AccessedThroughProperty("PrintDocument1")]
	private PrintDocument _PrintDocument1;

	[AccessedThroughProperty("TableLayoutPanel2")]
	private TableLayoutPanel _TableLayoutPanel2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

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

	internal virtual DataGridView RP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RP = value;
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

	internal virtual DataGridViewTextBoxColumn Sgn
	{
		[DebuggerNonUserCode]
		get
		{
			return _Sgn;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Sgn = value;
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

	internal virtual TableLayoutPanel TableLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel1 = value;
		}
	}

	internal virtual PrintDocument PrintDocument1
	{
		[DebuggerNonUserCode]
		get
		{
			return _PrintDocument1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Expected O, but got Unknown
			PrintPageEventHandler val = new PrintPageEventHandler(PrintDocument1_PrintPage);
			if (_PrintDocument1 != null)
			{
				_PrintDocument1.PrintPage -= val;
			}
			_PrintDocument1 = value;
			if (_PrintDocument1 != null)
			{
				_PrintDocument1.PrintPage += val;
			}
		}
	}

	internal virtual TableLayoutPanel TableLayoutPanel2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TableLayoutPanel2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TableLayoutPanel2 = value;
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

	public frmLagnadasaRP()
	{
		((Form)this).Load += frmLagnadasaRP_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		hCusCur = new double[12];
		pPosCur = new double[12];
		isReCur = new double[12];
		hCusp = new double[13];
		hcus = new double[12];
		hcuspi = new double[13];
		incHouse = new int[12];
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
		//IL_001a: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected O, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected O, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected O, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected O, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected O, but got Unknown
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected O, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Expected O, but got Unknown
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Expected O, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected O, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Expected O, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Expected O, but got Unknown
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_0332: Expected O, but got Unknown
		//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Expected O, but got Unknown
		//IL_04ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b7: Expected O, but got Unknown
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_074c: Expected O, but got Unknown
		//IL_0a1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a26: Expected O, but got Unknown
		//IL_0aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Expected O, but got Unknown
		//IL_0ac9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad3: Expected O, but got Unknown
		//IL_0b20: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2a: Expected O, but got Unknown
		//IL_0b3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b46: Expected O, but got Unknown
		//IL_0bb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc2: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		RP = new DataGridView();
		Column1 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column17 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Sgn = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column18 = new DataGridViewTextBoxColumn();
		Column23 = new DataGridViewTextBoxColumn();
		Column24 = new DataGridViewTextBoxColumn();
		TableLayoutPanel1 = new TableLayoutPanel();
		PrintDocument1 = new PrintDocument();
		TableLayoutPanel2 = new TableLayoutPanel();
		Button1 = new Button();
		((ISupportInitialize)RP).BeginInit();
		((Control)TableLayoutPanel1).SuspendLayout();
		((Control)TableLayoutPanel2).SuspendLayout();
		((Control)this).SuspendLayout();
		RP.AllowUserToAddRows = false;
		RP.AllowUserToDeleteRows = false;
		RP.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(255, 255, 128);
		RP.AlternatingRowsDefaultCellStyle = val;
		RP.BackgroundColor = SystemColors.ButtonHighlight;
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.ButtonHighlight;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = Color.FromArgb(192, 255, 255);
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		RP.ColumnHeadersDefaultCellStyle = val2;
		RP.ColumnHeadersHeight = 22;
		RP.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[16]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column17,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Sgn,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column18,
			(DataGridViewColumn)Column23,
			(DataGridViewColumn)Column24
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		val3.WrapMode = (DataGridViewTriState)2;
		RP.DefaultCellStyle = val3;
		RP.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView rP = RP;
		Point location = new Point(3, 3);
		((Control)rP).Location = location;
		((Control)RP).Name = "RP";
		val4.Alignment = (DataGridViewContentAlignment)16;
		val4.BackColor = Color.FromArgb(255, 192, 255);
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = Color.White;
		val4.SelectionBackColor = Color.White;
		val4.SelectionForeColor = SystemColors.ControlDarkDark;
		val4.WrapMode = (DataGridViewTriState)1;
		RP.RowHeadersDefaultCellStyle = val4;
		RP.RowHeadersVisible = false;
		RP.RowHeadersWidth = 65;
		val5.BackColor = Color.White;
		val5.ForeColor = Color.Black;
		val5.SelectionBackColor = Color.White;
		val5.SelectionForeColor = Color.Black;
		RP.RowsDefaultCellStyle = val5;
		RP.RowTemplate.DefaultCellStyle.Font = new Font("Franklin Gothic Medium", 9f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		RP.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		RP.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		RP.RowTemplate.Height = 16;
		RP.ScrollBars = (ScrollBars)0;
		RP.SelectionMode = (DataGridViewSelectionMode)1;
		RP.ShowCellToolTips = false;
		DataGridView rP2 = RP;
		Size size = new Size(668, 408);
		((Control)rP2).Size = size;
		((Control)RP).TabIndex = 43;
		((Control)RP).TabStop = false;
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column1).HeaderText = "CS";
		((DataGridViewColumn)Column1).MinimumWidth = 3;
		((DataGridViewColumn)Column1).Name = "Column1";
		Column1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column3).HeaderText = "SGN";
		((DataGridViewColumn)Column3).MinimumWidth = 4;
		((DataGridViewColumn)Column3).Name = "Column3";
		Column3.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column5).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column5).HeaderText = "DSL";
		((DataGridViewColumn)Column5).MinimumWidth = 4;
		((DataGridViewColumn)Column5).Name = "Column5";
		Column5.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column4).HeaderText = "BTL";
		((DataGridViewColumn)Column4).MinimumWidth = 4;
		((DataGridViewColumn)Column4).Name = "Column4";
		Column4.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column6).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column6).HeaderText = "ANL";
		((DataGridViewColumn)Column6).MinimumWidth = 4;
		((DataGridViewColumn)Column6).Name = "Column6";
		Column6.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column17).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column17).HeaderText = "Pada";
		((DataGridViewColumn)Column17).Name = "Column17";
		((DataGridViewColumn)Column17).Width = 35;
		((DataGridViewColumn)Column7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)6;
		val6.Alignment = (DataGridViewContentAlignment)32;
		val6.BackColor = Color.White;
		val6.Font = new Font("Arial", 20.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((DataGridViewColumn)Column7).DefaultCellStyle = val6;
		((DataGridViewColumn)Column7).HeaderText = "Deg";
		((DataGridViewColumn)Column7).MinimumWidth = 10;
		((DataGridViewColumn)Column7).Name = "Column7";
		Column7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column7).Width = 33;
		((DataGridViewColumn)Column8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column8).HeaderText = "Plan";
		((DataGridViewColumn)Column8).MinimumWidth = 6;
		((DataGridViewColumn)Column8).Name = "Column8";
		Column8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Sgn).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Sgn).HeaderText = "H";
		((DataGridViewColumn)Sgn).Name = "Sgn";
		Sgn.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column10).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column10).HeaderText = "SGL";
		((DataGridViewColumn)Column10).MinimumWidth = 4;
		((DataGridViewColumn)Column10).Name = "Column10";
		Column10.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column11).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column11).HeaderText = "STL";
		((DataGridViewColumn)Column11).MinimumWidth = 4;
		((DataGridViewColumn)Column11).Name = "Column11";
		Column11.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column12).HeaderText = "SBL";
		((DataGridViewColumn)Column12).MinimumWidth = 4;
		((DataGridViewColumn)Column12).Name = "Column12";
		Column12.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column9).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column9).HeaderText = "SSB";
		((DataGridViewColumn)Column9).Name = "Column9";
		Column9.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)Column18).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column18).HeaderText = "Pada";
		((DataGridViewColumn)Column18).Name = "Column18";
		((DataGridViewColumn)Column18).Width = 35;
		((DataGridViewColumn)Column23).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column23).HeaderText = "Rasi";
		((DataGridViewColumn)Column23).Name = "Column23";
		((DataGridViewColumn)Column23).Width = 45;
		((DataGridViewColumn)Column24).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column24).HeaderText = "Amsa";
		((DataGridViewColumn)Column24).Name = "Column24";
		((DataGridViewColumn)Column24).Width = 45;
		TableLayoutPanel1.ColumnCount = 1;
		TableLayoutPanel1.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel1.Controls.Add((Control)(object)RP, 0, 0);
		TableLayoutPanel1.Controls.Add((Control)(object)TableLayoutPanel2, 0, 1);
		((Control)TableLayoutPanel1).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel = TableLayoutPanel1;
		location = new Point(0, 0);
		((Control)tableLayoutPanel).Location = location;
		((Control)TableLayoutPanel1).Name = "TableLayoutPanel1";
		TableLayoutPanel1.RowCount = 2;
		TableLayoutPanel1.RowStyles.Add(new RowStyle((SizeType)2, 90.80963f));
		TableLayoutPanel1.RowStyles.Add(new RowStyle((SizeType)2, 9.190372f));
		TableLayoutPanel tableLayoutPanel2 = TableLayoutPanel1;
		size = new Size(674, 457);
		((Control)tableLayoutPanel2).Size = size;
		((Control)TableLayoutPanel1).TabIndex = 44;
		TableLayoutPanel2.ColumnCount = 2;
		TableLayoutPanel2.ColumnStyles.Add(new ColumnStyle((SizeType)2, 50f));
		TableLayoutPanel2.ColumnStyles.Add(new ColumnStyle((SizeType)1, 127f));
		TableLayoutPanel2.Controls.Add((Control)(object)Button1, 1, 0);
		((Control)TableLayoutPanel2).Dock = (DockStyle)5;
		TableLayoutPanel tableLayoutPanel3 = TableLayoutPanel2;
		location = new Point(3, 418);
		((Control)tableLayoutPanel3).Location = location;
		((Control)TableLayoutPanel2).Name = "TableLayoutPanel2";
		TableLayoutPanel2.RowCount = 1;
		TableLayoutPanel2.RowStyles.Add(new RowStyle((SizeType)2, 50f));
		TableLayoutPanel tableLayoutPanel4 = TableLayoutPanel2;
		size = new Size(668, 36);
		((Control)tableLayoutPanel4).Size = size;
		((Control)TableLayoutPanel2).TabIndex = 44;
		Button button = Button1;
		location = new Point(544, 3);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 0;
		((ButtonBase)Button1).Text = "Print";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(674, 457);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)TableLayoutPanel1);
		((Form)this).MaximizeBox = false;
		((Control)this).Name = "frmLagnadasaRP";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Lagna Dasa RP";
		((ISupportInitialize)RP).EndInit();
		((Control)TableLayoutPanel1).ResumeLayout(false);
		((Control)TableLayoutPanel2).ResumeLayout(false);
		((Control)this).ResumeLayout(false);
	}

	private void frmLagnadasaRP_Load(object sender, EventArgs e)
	{
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected O, but got Unknown
		if (Operators.CompareString(MyProject.Forms.frmClientInput.CmbLang.Text, "Tamil", false) == 0)
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			DataGridView rP = RP;
			rP.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", 9f, (FontStyle)0);
			rP.Columns[0].HeaderText = "gh";
			rP.Columns[1].HeaderText = "tPL";
			rP.Columns[2].HeaderText = "jrh";
			rP.Columns[3].HeaderText = "Gj;";
			rP.Columns[4].HeaderText = "me;";
			rP.Columns[5].HeaderText = "gh";
			rP.Columns[6].HeaderText = "gh.f.tp";
			rP.Columns[7].HeaderText = "fpuf";
			rP.Columns[8].HeaderText = ",U";
			rP.Columns[9].HeaderText = "tPL";
			rP.Columns[10].HeaderText = "el;";
			rP.Columns[11].HeaderText = "cg";
			rP.Columns[12].HeaderText = "cc";
			rP.Columns[13].HeaderText = "gh";
			rP.Columns[14].HeaderText = "et";
			rP.Columns[15].HeaderText = "Mc";
			rP = null;
		}
		else
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman old style", 9f, (FontStyle)0);
			DataGridView rP2 = RP;
			rP2.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 8f, (FontStyle)0);
			rP2.Columns[0].HeaderText = "CS";
			rP2.Columns[1].HeaderText = "Sgl";
			rP2.Columns[2].HeaderText = "Das";
			rP2.Columns[3].HeaderText = "Bhu";
			rP2.Columns[4].HeaderText = "Ant";
			rP2.Columns[5].HeaderText = "Pada";
			rP2.Columns[6].HeaderText = "D.M.S";
			rP2.Columns[7].HeaderText = "Plan";
			rP2.Columns[8].HeaderText = "Oc";
			rP2.Columns[9].HeaderText = "Sgl";
			rP2.Columns[10].HeaderText = "Stl";
			rP2.Columns[11].HeaderText = "Sbl";
			rP2.Columns[12].HeaderText = "Ssl";
			rP2.Columns[13].HeaderText = "Pada";
			rP2 = null;
		}
		A00_calcCurrent();
		C02_RulPlanets();
	}

	private void A00_calcCurrent()
	{
		string text = Strings.Trim(MyProject.Forms.FrmLagna_dasa_Change.txtTZPMCur.Text);
		int num = Conversions.ToInteger(MyProject.Forms.FrmLagna_dasa_Change.txtTZHHCur.Text);
		int num2 = Conversions.ToInteger(MyProject.Forms.FrmLagna_dasa_Change.txtTZMMCur.Text);
		int num3 = Conversions.ToInteger(MyProject.Forms.FrmLagna_dasa_Change.txtLonDDCur.Text);
		int num4 = Conversions.ToInteger(MyProject.Forms.FrmLagna_dasa_Change.txtLonMMCur.Text);
		string text2 = Strings.Trim(MyProject.Forms.FrmLagna_dasa_Change.txtLonEWCur.Text);
		int num5 = Conversions.ToInteger(MyProject.Forms.FrmLagna_dasa_Change.txtLatDDCur.Text);
		int num6 = Conversions.ToInteger(MyProject.Forms.FrmLagna_dasa_Change.txtLatMMCur.Text);
		string text3 = Strings.Trim(MyProject.Forms.FrmLagna_dasa_Change.txtLatNSCur.Text);
		isGeo = true;
		isTru = true;
		int iDay = Conversions.ToInteger(Conversion.Int((object)MyProject.Forms.FrmLagna_dasa_Change.txtDayCur.Text));
		int iMonth = Conversions.ToInteger(Conversion.Int((object)MyProject.Forms.FrmLagna_dasa_Change.txtMonthCur.Text));
		int iYear = Conversions.ToInteger(Conversion.Int((object)MyProject.Forms.FrmLagna_dasa_Change.txtYearCur.Text));
		int num7 = Conversions.ToInteger(Conversion.Int((object)MyProject.Forms.FrmLagna_dasa_Change.txtHHCur.Text));
		int num8 = Conversions.ToInteger(Conversion.Int((object)MyProject.Forms.FrmLagna_dasa_Change.txtMMCur.Text));
		int num9 = Conversions.ToInteger(Conversion.Int((object)MyProject.Forms.FrmLagna_dasa_Change.txtSSCur.Text));
		double num10 = (double)num7 + (double)num8 / 60.0 + (double)num9 / 3600.0;
		double num11 = Conversions.ToDouble(MyProject.Forms.FrmLagna_dasa_Change.txtTcHHcur.Text) + Conversions.ToDouble(MyProject.Forms.FrmLagna_dasa_Change.txtTcMMcur.Text) / 60.0;
		if (Operators.CompareString(MyProject.Forms.FrmLagna_dasa_Change.txtTcPMcur.Text, "-", false) == 0)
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
		int num18 = 0;
		int rowIndex = MyProject.Forms.FrmLagna_dasa_Change.DataGridView10.CurrentCell.RowIndex;
		checked
		{
			double tjd_ut = MyProject.Forms.FrmLagna_dasa_Change.subsubTime[rowIndex + 1];
			num17 = tjd_ut;
			double num19 = ModFunc.KB_Ayanamsa(num17);
			double[] array = new double[13];
			double[] array2 = new double[12];
			double[] array3 = new double[10];
			long num20 = Module1.swe_houses(num17, num13, num14, 80, ref array[0], ref array3[0]);
			byte b = 0;
			byte num21;
			byte b2;
			do
			{
				array2[b] = ModHpFunc.hp_Rnd0To360v(array[b + 1] - num19);
				b = (byte)unchecked((uint)(b + 1));
				num21 = b;
				b2 = 11;
			}
			while (unchecked((uint)num21 <= (uint)b2));
			byte b3 = 0;
			byte num22;
			do
			{
				hCusCur[b3] = array2[b3];
				b3 = (byte)unchecked((uint)(b3 + 1));
				num22 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num22 <= (uint)b2));
			double[] array4 = new double[12];
			double[] array5 = new double[12];
			double[] array6 = new double[6];
			string serr = Conversions.ToString(0);
			plntFlg = 320L;
			long num23 = Module1.swe_calc_ut(tjd_ut, 0, (int)plntFlg, ref array6[0], ref serr);
			array4[0] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[0] = array6[3];
			num23 = Module1.swe_calc_ut(tjd_ut, 1, (int)plntFlg, ref array6[0], ref serr);
			array4[1] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[1] = array6[3];
			num23 = Module1.swe_calc_ut_d(ref tjd_ut, 4, (int)plntFlg, ref array6[0], ref serr);
			array4[2] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[2] = array6[3];
			num23 = Module1.swe_calc_ut(tjd_ut, 2, (int)plntFlg, ref array6[0], ref serr);
			array4[3] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[3] = array6[3];
			num23 = Module1.swe_calc_ut(tjd_ut, 5, (int)plntFlg, ref array6[0], ref serr);
			array4[4] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[4] = array6[3];
			num23 = Module1.swe_calc_ut(tjd_ut, 3, (int)plntFlg, ref array6[0], ref serr);
			array4[5] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[5] = array6[3];
			num23 = Module1.swe_calc_ut(tjd_ut, 6, (int)plntFlg, ref array6[0], ref serr);
			array4[6] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[6] = array6[3];
			if (!isTru)
			{
				num23 = Module1.swe_calc_ut(tjd_ut, 10, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
				array5[7] = array6[3] * -1.0;
			}
			else
			{
				num23 = Module1.swe_calc_ut(tjd_ut, 11, (int)plntFlg, ref array6[0], ref serr);
				array4[7] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
				array5[7] = array6[3] * -1.0;
			}
			array4[8] = array4[7] + 180.0;
			if (array4[8] >= 360.0)
			{
				array4[8] -= 360.0;
			}
			array5[8] = 10.0;
			num23 = Module1.swe_calc_ut(tjd_ut, 7, (int)plntFlg, ref array6[0], ref serr);
			array4[9] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
			array5[9] = array6[3];
			num23 = Module1.swe_calc_ut(tjd_ut, 8, (int)plntFlg, ref array6[0], ref serr);
			array4[10] = ModHpFunc.hp_Rnd0To360v(array6[0] - num19);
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
			byte num24;
			do
			{
				pPosCur[b4] = array4[b4];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num24 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num24 <= (uint)b2));
			byte b5 = 0;
			byte num25;
			do
			{
				isReCur[b5] = array5[b5];
				b5 = (byte)unchecked((uint)(b5 + 1));
				num25 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num25 <= (uint)b2));
			((Form)this).Text = ((Form)this).Text + " " + ModFunc.kp_RevJdayWithTime(tjd_ut + num12 / 24.0);
			double[] array7 = new double[3] { num14, num13, 0.0 };
			double[] array8 = new double[3];
			string serr2 = Conversions.ToString(0);
			double tjd_ut2 = num17;
			string starname = null;
			long num26 = Module1.swe_rise_trans(tjd_ut2, 0, ref starname, 0, 1, ref array7[0], 0.0, 0.0, ref array8[0], ref serr2);
			double tjd = array8[0] + num12 / 24.0;
			long num27 = default(long);
			int iYear2 = (int)num27;
			long num28 = default(long);
			int iMonth2 = (int)num28;
			long num29 = default(long);
			int iDay2 = (int)num29;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear2, ref iMonth2, ref iDay2, ref ihour);
			num29 = iDay2;
			num28 = iMonth2;
			num27 = iYear2;
			int num30 = Module1.swe_day_of_week(num16);
			if (ihour <= num10)
			{
				int num31 = Module1.swe_day_of_week(num16);
			}
			else
			{
				int num31 = Module1.swe_day_of_week(num16 - 1.0);
			}
			byte b6 = 0;
			byte num32;
			do
			{
				hcuspi[b6 + 1] = hCusCur[b6];
				hCusp[b6 + 1] = hCusCur[b6];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num32 = b6;
				b2 = 11;
			}
			while (unchecked((uint)num32 <= (uint)b2));
			byte b7 = 0;
			byte num33;
			do
			{
				incHouse[b7] = kp_IncludedHouse(pPosCur[b7]);
				b7 = (byte)unchecked((uint)(b7 + 1));
				num33 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num33 <= (uint)b2));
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

	private void C02_RulPlanets()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected O, but got Unknown
		if (Operators.CompareString(MyProject.Forms.frmClientInput.CmbLang.Text, "Tamil", false) == 0)
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
		}
		else
		{
			RP.RowTemplate.DefaultCellStyle.Font = new Font("Bookman Old", 9f, (FontStyle)0);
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
			string[] array5 = new string[13];
			b = 0;
			byte num5;
			do
			{
				array5[b] = Conversions.ToString(Store_Achi_ucham_neecham(pPosCur[b], b));
				b = (byte)unchecked((uint)(b + 1));
				num5 = b;
				b2 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			RP.Rows.Clear();
			int num6 = 0;
			int num8;
			int num9;
			do
			{
				int num7 = array3[num6];
				if (hCusCur[0] <= array[num6])
				{
					if (num7 <= 11)
					{
						RP.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num7],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num7], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num7], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num7], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num7], isSubSub: true)))),
							Conversions.ToString(ModFunc.kp_StarPada(hCusCur[num7])),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num6]))
						});
					}
					else
					{
						num7 -= 12;
						RP.Rows.Add(new object[16]
						{
							"",
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[num7]),
							ModFunc.kp_PlanetName(num7, isReCur[num7]),
							Strings.Format((object)incHouse[num7], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num7], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[num7], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num7], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num7], isSubSub: true)), 0.0),
							Conversions.ToString(ModFunc.kp_StarPada(pPosCur[num7])),
							ModFunc.kp_RashiLordInt_Nava(Navamsa_from_Long(pPosCur[num7])),
							array5[num7]
						});
					}
				}
				num6++;
				num8 = num6;
				num9 = 23;
			}
			while (num8 <= num9);
			num6 = 0;
			int num11;
			do
			{
				int num10 = array3[num6];
				if (hCusCur[0] > array[num6])
				{
					if (num10 <= 11)
					{
						RP.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num10],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hCusCur[num10], isDasa: false), ModFunc.kp_RashiLordInt(hCusCur[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hCusCur[num10], isDasa: false), ModFunc.kp_StarLordInt(hCusCur[num10], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hCusCur[num10], isSubSub: true)))),
							Conversions.ToString(ModFunc.kp_StarPada(hCusCur[num10])),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num6]))
						});
					}
					else
					{
						num10 -= 12;
						RP.Rows.Add(new object[16]
						{
							"",
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPosCur[num10]),
							ModFunc.kp_PlanetName(num10, isReCur[num10]),
							Strings.Format((object)incHouse[num10], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPosCur[num10], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPosCur[num10], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num10], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPosCur[num10], isSubSub: true)), 0.0),
							Conversions.ToString(ModFunc.kp_StarPada(pPosCur[num10])),
							ModFunc.kp_RashiLordInt_Nava(Navamsa_from_Long(pPosCur[num10])),
							array5[num10]
						});
					}
				}
				num6++;
				num11 = num6;
				num9 = 23;
			}
			while (num11 <= num9);
		}
	}

	private object Store_Achi_ucham_neecham(double hcus, int i)
	{
		return MyProject.Forms.frmUtchaNeecha.findAchiUtchamStr(hcus, i);
	}

	private int Navamsa_from_Long(double longitude)
	{
		double num = 3.3333333333333335;
		double num2 = 12.0 * num;
		double num3 = longitude / num2;
		double num4 = num3 % 1.0;
		return checked((int)Math.Round(Conversion.Int(num4 * 12.0)));
	}

	private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected O, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected O, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected O, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Expected O, but got Unknown
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected O, but got Unknown
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Expected O, but got Unknown
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Expected O, but got Unknown
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected O, but got Unknown
		//IL_023a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0252: Expected O, but got Unknown
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Expected O, but got Unknown
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Expected O, but got Unknown
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ac: Expected O, but got Unknown
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c3: Expected O, but got Unknown
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dc: Expected O, but got Unknown
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0318: Expected O, but got Unknown
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected O, but got Unknown
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Expected O, but got Unknown
		//IL_036e: Expected O, but got Unknown
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0375: Expected O, but got Unknown
		//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ce: Expected O, but got Unknown
		//IL_054e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Expected O, but got Unknown
		//IL_05be: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05cd: Invalid comparison between Unknown and I4
		//IL_05cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Invalid comparison between Unknown and I4
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fc: Invalid comparison between Unknown and I4
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0602: Invalid comparison between Unknown and I4
		SolidBrush val = new SolidBrush(Color.FromArgb(224, 224, 224));
		StringFormat val2 = new StringFormat();
		Font val3 = new Font("Bookmn Old Style", 18f, (FontStyle)1);
		Font val4 = new Font("Bookmn Old Style", 18f, (FontStyle)1);
		Font val5 = new Font("Bookmn Old Style", 10f, (FontStyle)0);
		Font val6 = new Font("Bookmn Old Style", 10f, (FontStyle)1);
		Font val7 = new Font("Bookmn Old Style", 9f, (FontStyle)0);
		Font val8 = new Font("Arial", 9f, (FontStyle)1);
		Font val9 = new Font("Bookmn Old Style", 14f, (FontStyle)0);
		Font val10 = new Font("SM-TAMIL-17", 14f, (FontStyle)0);
		Font val11 = new Font("Bookmn Old Style", 14f, (FontStyle)1);
		Font val12 = new Font("SM-TAMIL-17", 14f, (FontStyle)1);
		Font val13 = new Font("Bookmn Old Style", 12f, (FontStyle)1);
		Font val14 = new Font("Bookmn Old Style", 12f, (FontStyle)0);
		Font val15 = new Font("Bookmn Old Style", 8f, (FontStyle)1);
		Font val16 = new Font("Bookmn Old Style", 8f, (FontStyle)0);
		Font val17 = new Font("Bookmn Old Style", 11f, (FontStyle)1);
		Font val18 = new Font("SM-TAMIL-17", 9f, (FontStyle)1);
		string text = Conversions.ToString(Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)"yf;d jir khw;wk; - yf;dk;", (object)"LAGNA DASA CHANGE - LAGNA"));
		string text2 = "#";
		SolidBrush val19 = new SolidBrush(Color.Black);
		checked
		{
			e.Graphics.DrawString(text2, val11, (Brush)(object)val19, (float)(e.MarginBounds.Left + 35), 30f, val2);
			e.Graphics.DrawString(text, (Font)Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)val12, (object)val11), (Brush)(object)val19, (float)(e.MarginBounds.Left + 50), 30f, val2);
			e.Graphics.DrawLine(Pens.DarkBlue, e.MarginBounds.Top, 50, e.MarginBounds.Top + 800, 50);
			Font val20 = new Font("Bookmn Old Style", 12f, (FontStyle)1);
			Font val21 = new Font("Bookmn Old Style", 10f);
			Font val22 = new Font("Bookmn Old Style", 12f, (FontStyle)1);
			int num = 0;
			StringFormat val23 = new StringFormat((StringFormatFlags)8192);
			val23.LineAlignment = (StringAlignment)1;
			val23.Trimming = (StringTrimming)3;
			int num2 = 20;
			int num3 = 0;
			Pen val24 = new Pen(Color.FromArgb(224, 224, 224), 1f);
			int num4 = -25;
			int num5 = 20;
			int num6 = 100;
			int num7 = 100;
			StringFormat val25 = new StringFormat();
			val25.Alignment = (StringAlignment)1;
			val25.LineAlignment = (StringAlignment)1;
			StringFormat val26 = new StringFormat();
			val26.Alignment = (StringAlignment)2;
			val26.LineAlignment = (StringAlignment)2;
			string text3 = "Baskara Kalarathna - Balaji Rajan";
			string text4 = "Edapalayam , Chennai - 600052 , Ph No.:7010716718 / 9952132166";
			Color color = Color.FromArgb(224, 224, 224);
			Brush val27 = (Brush)new SolidBrush(color);
			Color blue = Color.Blue;
			Brush val28 = (Brush)new SolidBrush(blue);
			Font val29 = (Font)Interaction.IIf(Operators.CompareString(MyProject.Forms.frmClientInput.CmbLang.Text, "Tamil", false) == 0, (object)new Font("SM-TAMIL-17", 10f, (FontStyle)1), (object)new Font("Bookman Old", 9f, (FontStyle)1));
			Pen darkGray = Pens.DarkGray;
			int num8 = 0;
			bool flag = true;
			num2 = 70;
			Rectangle rectangle;
			if (flag)
			{
				DataGridViewRow val30 = RP.Rows[num8];
				int num9 = num4 + 60;
				foreach (DataGridViewCell item in (BaseCollection)val30.Cells)
				{
					DataGridViewCell val31 = item;
					if (val31.Visible)
					{
						rectangle = new Rectangle(num9, num2, val31.Size.Width, val31.Size.Height);
						e.Graphics.FillRectangle((Brush)(object)val, rectangle);
						e.Graphics.DrawRectangle(val24, rectangle);
						val23.Alignment = (StringAlignment)0;
						rectangle.Offset(2, 0);
						e.Graphics.DrawString(RP.Columns[val31.ColumnIndex].HeaderText, val29, Brushes.Black, (RectangleF)rectangle, val23);
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
			}
			flag = false;
			int num10 = num8;
			int num11 = RP.RowCount - 1;
			int num12 = num10;
			while (true)
			{
				int num13 = num12;
				int num14 = num11;
				if (num13 > num14 || RP.Rows[num12].IsNewRow)
				{
					break;
				}
				DataGridViewRow val30 = RP.Rows[num12];
				int num9 = num4 + 60;
				num3 = 0;
				num9 = num4 + 60;
				foreach (DataGridViewCell item2 in (BaseCollection)val30.Cells)
				{
					DataGridViewCell val32 = item2;
					if (val32.Visible)
					{
						rectangle = new Rectangle(num9, num2, val32.Size.Width, val32.Size.Height);
						e.Graphics.DrawRectangle(val24, rectangle);
						DataGridViewContentAlignment alignment = RP.Columns[val32.ColumnIndex].DefaultCellStyle.Alignment;
						unchecked
						{
							if ((int)alignment == 1024 || (int)alignment == 64)
							{
								val23.Alignment = (StringAlignment)2;
								rectangle.Offset(-1, 0);
							}
							else if ((int)alignment == 512 || (int)alignment == 32)
							{
								val23.Alignment = (StringAlignment)1;
							}
							else
							{
								val23.Alignment = (StringAlignment)0;
								rectangle.Offset(2, 0);
							}
							e.Graphics.DrawString(val32.FormattedValue.ToString(), val29, Brushes.Black, (RectangleF)rectangle, val23);
						}
						num9 += rectangle.Width;
						num3 = Math.Max(num3, rectangle.Height);
					}
				}
				num2 += num3;
				num8 = num12 + 1;
				if (num2 + num3 > e.MarginBounds.Bottom)
				{
					e.HasMorePages = true;
					flag = true;
					return;
				}
				num12++;
			}
			e.Graphics.DrawString("Software Developed by:Baskara Astrology research Institute chennai Ph.9443475219 / 9688915219", val15, (Brush)(object)val19, 150f, (float)(e.MarginBounds.Bottom - 40), val2);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected O, but got Unknown
		PrintDocument1.DefaultPageSettings.Landscape = false;
		PrintDocument1.DefaultPageSettings.Margins = new Margins(20, 0, 0, 0);
		PrintDocument1.OriginAtMargins = true;
		PrintDocument1.Print();
	}
}
