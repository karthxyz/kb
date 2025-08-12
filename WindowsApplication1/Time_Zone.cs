using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[DesignerGenerated]
public class Time_Zone : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbday")]
	private ComboBox _cmbday;

	[AccessedThroughProperty("cmbMonth")]
	private ComboBox _cmbMonth;

	[AccessedThroughProperty("CmbYear")]
	private ComboBox _CmbYear;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TextBox1")]
	private TextBox _TextBox1;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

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

	[DebuggerNonUserCode]
	public Time_Zone()
	{
		((Form)this).Load += Time_Zone_Load;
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
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Expected O, but got Unknown
		//IL_020f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0219: Expected O, but got Unknown
		cmbday = new ComboBox();
		cmbMonth = new ComboBox();
		CmbYear = new ComboBox();
		Label1 = new Label();
		TextBox1 = new TextBox();
		DataGridView1 = new DataGridView();
		Label2 = new Label();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		cmbday.BackColor = Color.White;
		cmbday.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbday).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbday.ForeColor = Color.Black;
		((ListControl)cmbday).FormattingEnabled = true;
		ComboBox obj = cmbday;
		Point location = new Point(78, 10);
		((Control)obj).Location = location;
		((Control)cmbday).Name = "cmbday";
		ComboBox obj2 = cmbday;
		Size size = new Size(25, 22);
		((Control)obj2).Size = size;
		((Control)cmbday).TabIndex = 6;
		cmbday.Text = "05";
		cmbMonth.BackColor = Color.White;
		cmbMonth.DropDownStyle = (ComboBoxStyle)0;
		((Control)cmbMonth).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		cmbMonth.ForeColor = Color.Black;
		((ListControl)cmbMonth).FormattingEnabled = true;
		ComboBox obj3 = cmbMonth;
		location = new Point(101, 10);
		((Control)obj3).Location = location;
		((Control)cmbMonth).Name = "cmbMonth";
		ComboBox obj4 = cmbMonth;
		size = new Size(25, 22);
		((Control)obj4).Size = size;
		((Control)cmbMonth).TabIndex = 7;
		cmbMonth.Text = "01";
		CmbYear.BackColor = Color.White;
		CmbYear.DropDownStyle = (ComboBoxStyle)0;
		((Control)CmbYear).Font = new Font("Bookman Old Style", 8.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		CmbYear.ForeColor = Color.Black;
		((ListControl)CmbYear).FormattingEnabled = true;
		ComboBox cmbYear = CmbYear;
		location = new Point(125, 10);
		((Control)cmbYear).Location = location;
		((Control)CmbYear).Name = "CmbYear";
		ComboBox cmbYear2 = CmbYear;
		size = new Size(35, 22);
		((Control)cmbYear2).Size = size;
		((Control)CmbYear).TabIndex = 8;
		CmbYear.Text = "1964";
		Label1.AutoSize = true;
		Label label = Label1;
		location = new Point(19, 15);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(30, 13);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 9;
		Label1.Text = "Date";
		TextBox textBox = TextBox1;
		location = new Point(359, 12);
		((Control)textBox).Location = location;
		TextBox1.Multiline = true;
		((Control)TextBox1).Name = "TextBox1";
		TextBox textBox2 = TextBox1;
		size = new Size(186, 22);
		((Control)textBox2).Size = size;
		((Control)TextBox1).TabIndex = 14;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView dataGridView = DataGridView1;
		location = new Point(12, 49);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowHeadersVisible = false;
		DataGridView dataGridView2 = DataGridView1;
		size = new Size(1103, 216);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 25;
		Label2.AutoSize = true;
		Label label3 = Label2;
		location = new Point(262, 15);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(64, 13);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 26;
		Label2.Text = "Begin / End";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1154, 278);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)TextBox1);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)cmbday);
		((Control)this).Controls.Add((Control)(object)cmbMonth);
		((Control)this).Controls.Add((Control)(object)CmbYear);
		((Control)this).Name = "Time_Zone";
		((Form)this).Text = "Time_Zone";
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Time_Zone_Load(object sender, EventArgs e)
	{
		ReadOnlyCollection<TimeZoneInfo> systemTimeZones = TimeZoneInfo.GetSystemTimeZones();
		ReadOnlyCollection<TimeZoneInfo> systemTimeZones2 = TimeZoneInfo.GetSystemTimeZones();
		DataGridView1.DataSource = systemTimeZones2;
		DataGridView1.AutoResizeColumns((DataGridViewAutoSizeColumnsMode)6);
	}

	private void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
	{
		int rowIndex = DataGridView1.CurrentCell.RowIndex;
		TimeZone currentTimeZone = TimeZone.CurrentTimeZone;
		DateTime dateTime = Conversions.ToDate(cmbday.Text + "/" + cmbMonth.Text + "/" + CmbYear.Text);
		ReadOnlyCollection<TimeZoneInfo> systemTimeZones = TimeZoneInfo.GetSystemTimeZones();
		object objectValue = RuntimeHelpers.GetObjectValue(DataGridView1.Rows[rowIndex].Cells[0].Value);
		TimeZoneInfo destinationTimeZone = TimeZoneInfo.FindSystemTimeZoneById(Conversions.ToString(objectValue));
		DateTime dateTime2 = TimeZoneInfo.ConvertTimeFromUtc(dateTime, destinationTimeZone);
		DateTime utcNow = DateTime.UtcNow;
		TimeZoneInfo destinationTimeZone2 = TimeZoneInfo.FindSystemTimeZoneById(Conversions.ToString(objectValue));
		DateTime dateTime3 = TimeZoneInfo.ConvertTimeFromUtc(dateTime2, destinationTimeZone2);
		DateTime dateTime4 = currentTimeZone.ToLocalTime(dateTime);
		DateTime dateTime5 = currentTimeZone.ToUniversalTime(dateTime);
		TimeSpan utcOffset = currentTimeZone.GetUtcOffset(dateTime);
		DaylightTime daylightChanges = currentTimeZone.GetDaylightChanges(dateTime.Year);
		TimeZoneInfo timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(Conversions.ToString(objectValue));
		DateTime dateTime6 = new DateTime(Conversions.ToInteger(CmbYear.Text), 1, 1);
		TimeZone currentTimeZone2 = TimeZone.CurrentTimeZone;
		bool flag = timeZoneInfo.IsDaylightSavingTime(dateTime6);
		((TextBoxBase)TextBox1).Clear();
		int num = 0;
		int num2;
		int num3;
		do
		{
			bool flag2 = timeZoneInfo.IsDaylightSavingTime(dateTime6);
			if (flag2 != flag)
			{
				TextBox textBox = TextBox1;
				textBox.Text = textBox.Text + Conversions.ToString(dateTime6) + "\t";
				flag = flag2;
			}
			dateTime6 = dateTime6.AddDays(1.0);
			num = checked(num + 1);
			num2 = num;
			num3 = 365;
		}
		while (num2 <= num3);
	}
}
