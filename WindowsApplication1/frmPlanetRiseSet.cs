using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmPlanetRiseSet : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column15")]
	private DataGridViewTextBoxColumn _Column15;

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

	private object lonVal;

	private object latVal;

	private object gmtDiff;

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

	internal virtual DateTimePicker DateTimePicker2
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker2 = value;
		}
	}

	internal virtual DateTimePicker DateTimePicker1
	{
		[DebuggerNonUserCode]
		get
		{
			return _DateTimePicker1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DateTimePicker1 = value;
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
			_DataGridView1 = value;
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

	public frmPlanetRiseSet()
	{
		((Form)this).Load += frmPlanetRiseSet_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		lonVal = 80.05;
		latVal = 13.05;
		gmtDiff = 5.5;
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
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected O, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected O, but got Unknown
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected O, but got Unknown
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected O, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected O, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected O, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected O, but got Unknown
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected O, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Expected O, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected O, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected O, but got Unknown
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected O, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected O, but got Unknown
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected O, but got Unknown
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected O, but got Unknown
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Expected O, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		DataGridViewCellStyle val7 = new DataGridViewCellStyle();
		DataGridViewCellStyle val8 = new DataGridViewCellStyle();
		DataGridViewCellStyle val9 = new DataGridViewCellStyle();
		Label1 = new Label();
		Button1 = new Button();
		DateTimePicker2 = new DateTimePicker();
		DateTimePicker1 = new DateTimePicker();
		DataGridView1 = new DataGridView();
		Label2 = new Label();
		Column12 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column15 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		Label1.AutoSize = true;
		Label label = Label1;
		Point location = new Point(42, 21);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		Size size = new Size(55, 13);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 10;
		Label1.Text = "Start Date";
		Button button = Button1;
		location = new Point(399, 19);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 9;
		((ButtonBase)Button1).Text = "Run";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		DateTimePicker2.Format = (DateTimePickerFormat)2;
		DateTimePicker dateTimePicker = DateTimePicker2;
		location = new Point(280, 19);
		((Control)dateTimePicker).Location = location;
		((Control)DateTimePicker2).Name = "DateTimePicker2";
		DateTimePicker dateTimePicker2 = DateTimePicker2;
		size = new Size(73, 20);
		((Control)dateTimePicker2).Size = size;
		((Control)DateTimePicker2).TabIndex = 8;
		DateTimePicker1.Format = (DateTimePickerFormat)2;
		DateTimePicker dateTimePicker3 = DateTimePicker1;
		location = new Point(110, 19);
		((Control)dateTimePicker3).Location = location;
		((Control)DateTimePicker1).Name = "DateTimePicker1";
		DateTimePicker dateTimePicker4 = DateTimePicker1;
		size = new Size(73, 20);
		((Control)dateTimePicker4).Size = size;
		((Control)DateTimePicker1).TabIndex = 7;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.BackgroundColor = Color.White;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[13]
		{
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column15,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11
		});
		DataGridView1.GridColor = Color.Blue;
		DataGridView dataGridView = DataGridView1;
		location = new Point(33, 48);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowHeadersVisible = false;
		DataGridView dataGridView2 = DataGridView1;
		size = new Size(1012, 464);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 6;
		Label2.AutoSize = true;
		Label label3 = Label2;
		location = new Point(209, 21);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(52, 13);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 11;
		Label2.Text = "End Date";
		((DataGridViewColumn)Column12).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)Column12).HeaderText = "DATE";
		((DataGridViewColumn)Column12).Name = "Column12";
		((DataGridViewColumn)Column12).Width = 90;
		((DataGridViewColumn)Column1).FillWeight = 41.87817f;
		((DataGridViewColumn)Column1).HeaderText = "SUN";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column2).FillWeight = 41.87817f;
		((DataGridViewColumn)Column2).HeaderText = "MOO";
		((DataGridViewColumn)Column2).Name = "Column2";
		val.BackColor = Color.FromArgb(255, 192, 192);
		((DataGridViewColumn)Column3).DefaultCellStyle = val;
		((DataGridViewColumn)Column3).FillWeight = 41.87817f;
		((DataGridViewColumn)Column3).HeaderText = "MER";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column15).FillWeight = 41.87817f;
		((DataGridViewColumn)Column15).HeaderText = "VEN";
		((DataGridViewColumn)Column15).Name = "Column15";
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val2.BackColor = Color.FromArgb(255, 192, 192);
		((DataGridViewColumn)Column4).DefaultCellStyle = val2;
		((DataGridViewColumn)Column4).FillWeight = 913.7056f;
		((DataGridViewColumn)Column4).HeaderText = "MAR";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 110;
		val3.BackColor = Color.FromArgb(255, 255, 192);
		((DataGridViewColumn)Column5).DefaultCellStyle = val3;
		((DataGridViewColumn)Column5).FillWeight = 41.87817f;
		((DataGridViewColumn)Column5).HeaderText = "JUP";
		((DataGridViewColumn)Column5).Name = "Column5";
		val4.BackColor = Color.FromArgb(255, 255, 192);
		((DataGridViewColumn)Column6).DefaultCellStyle = val4;
		((DataGridViewColumn)Column6).FillWeight = 41.87817f;
		((DataGridViewColumn)Column6).HeaderText = "SAT";
		((DataGridViewColumn)Column6).Name = "Column6";
		val5.BackColor = Color.FromArgb(192, 192, 255);
		((DataGridViewColumn)Column7).DefaultCellStyle = val5;
		((DataGridViewColumn)Column7).FillWeight = 41.87817f;
		((DataGridViewColumn)Column7).HeaderText = "URN";
		((DataGridViewColumn)Column7).Name = "Column7";
		val6.BackColor = Color.FromArgb(192, 192, 255);
		((DataGridViewColumn)Column8).DefaultCellStyle = val6;
		((DataGridViewColumn)Column8).FillWeight = 41.87817f;
		((DataGridViewColumn)Column8).HeaderText = "NEP";
		((DataGridViewColumn)Column8).Name = "Column8";
		val7.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column9).DefaultCellStyle = val7;
		((DataGridViewColumn)Column9).FillWeight = 41.87817f;
		((DataGridViewColumn)Column9).HeaderText = "PLU";
		((DataGridViewColumn)Column9).Name = "Column9";
		val8.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column10).DefaultCellStyle = val8;
		((DataGridViewColumn)Column10).FillWeight = 41.87817f;
		((DataGridViewColumn)Column10).HeaderText = "M.Node";
		((DataGridViewColumn)Column10).Name = "Column10";
		val9.BackColor = Color.FromArgb(255, 192, 192);
		((DataGridViewColumn)Column11).DefaultCellStyle = val9;
		((DataGridViewColumn)Column11).FillWeight = 41.87817f;
		((DataGridViewColumn)Column11).HeaderText = "T.Node";
		((DataGridViewColumn)Column11).Name = "Column11";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1079, 530);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)DateTimePicker2);
		((Control)this).Controls.Add((Control)(object)DateTimePicker1);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Name = "frmPlanetRiseSet";
		((Form)this).Text = "Planet Rise / Set";
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		DataGridView1.Rows.Clear();
		int day = DateTimePicker1.Value.Day;
		int month = DateTimePicker1.Value.Month;
		int year = DateTimePicker1.Value.Year;
		string text = "";
		DataGridView1.Rows.Clear();
		double num = Module1.swe_julday(year, month, day, 0.0, 1);
		int num2 = 0;
		int num3;
		int num4;
		do
		{
			object objectValue = RuntimeHelpers.GetObjectValue(Planet_rise(num, 0));
			object objectValue2 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 1));
			object objectValue3 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 2));
			object objectValue4 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 3));
			object objectValue5 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 4));
			object objectValue6 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 5));
			object objectValue7 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 6));
			object objectValue8 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 7));
			object objectValue9 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 8));
			object objectValue10 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 9));
			object objectValue11 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 10));
			object objectValue12 = RuntimeHelpers.GetObjectValue(Planet_rise(num, 11));
			DataGridView1.Rows.Add(new object[13]
			{
				ModFunc.kp_RevJday(num),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue2)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue3)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue4)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue5)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue6)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue7)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue8)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue9)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue10)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue11)),
				ModFunc.kp_RevJTime(Conversions.ToDouble(objectValue12))
			});
			num += 1.0;
			num2 = checked(num2 + 1);
			num3 = num2;
			num4 = 30;
		}
		while (num3 <= num4);
	}

	private void change_size()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected O, but got Unknown
		int num = 0;
		checked
		{
			foreach (DataGridViewRow item in (IEnumerable)DataGridView1.Rows)
			{
				DataGridViewRow val = item;
				num += val.Height;
			}
			num += DataGridView1.ColumnHeadersHeight;
			int num2 = 0;
			foreach (DataGridViewColumn item2 in (BaseCollection)DataGridView1.Columns)
			{
				DataGridViewColumn val2 = item2;
				num2 += val2.Width;
			}
			num2 += DataGridView1.RowHeadersWidth;
			DataGridView dataGridView = DataGridView1;
			Size clientSize = new Size(num2 + 10, num + 10);
			((Control)dataGridView).ClientSize = clientSize;
			clientSize = new Size(num2 + 50, num + 70);
			((Form)this).ClientSize = clientSize;
		}
	}

	private object Planet_rise(double JD, int PlanetID)
	{
		double[] array = new double[3]
		{
			Conversions.ToDouble(lonVal),
			Conversions.ToDouble(latVal),
			0.0
		};
		int epheflag = 769;
		double[] array2 = new double[3];
		string serr = Conversions.ToString(0);
		string starname = null;
		long num = Module1.swe_rise_trans(JD, PlanetID, ref starname, epheflag, 1, ref array[0], 0.0, 0.0, ref array2[0], ref serr);
		double num2 = Conversions.ToDouble(Operators.AddObject((object)array2[0], Operators.DivideObject(gmtDiff, (object)24.0)));
		return num2;
	}

	private void frmPlanetRiseSet_Load(object sender, EventArgs e)
	{
		DateTime now = DateAndTime.Now;
		int day = now.Day;
		int month = now.Month;
		int year = now.Year;
		DateTimePicker1.Value = Conversions.ToDate("01/" + Conversions.ToString(DateTimePicker1.Value.Month) + "/" + Conversions.ToString(DateTimePicker1.Value.Year));
		int num = DateTime.DaysInMonth(DateAndTime.Now.Year, DateAndTime.Now.Month);
		DateTimePicker2.Value = Conversions.ToDate(Conversions.ToString(num) + "/" + Conversions.ToString(DateTimePicker1.Value.Month) + "/" + Conversions.ToString(DateTimePicker1.Value.Year));
	}
}
