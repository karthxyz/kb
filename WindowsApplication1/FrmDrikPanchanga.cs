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
public class FrmDrikPanchanga : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DateTimePicker1")]
	private DateTimePicker _DateTimePicker1;

	[AccessedThroughProperty("DateTimePicker2")]
	private DateTimePicker _DateTimePicker2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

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

	[AccessedThroughProperty("Column12")]
	private DataGridViewTextBoxColumn _Column12;

	[AccessedThroughProperty("Column13")]
	private DataGridViewTextBoxColumn _Column13;

	[AccessedThroughProperty("Column14")]
	private DataGridViewTextBoxColumn _Column14;

	private string[] nakshatra;

	private string[] naks;

	private string[] naks_Lord;

	private string[] yogas;

	private object[] tithi;

	private object[] karana;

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

	public FrmDrikPanchanga()
	{
		((Form)this).Load += FrmDrikPanchanga_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		nakshatra = new string[27]
		{
			"Ashvini-Ke", "Bharani-Ve", "Kritika-Su", "Rohini-Mo", "Mrigashira-Ma", "Ardra-Ra", "Punarvasu-Ju", "Pushya-Sa", "Ashlesha-Me", "Magha-Ke",
			"Purva Phalguni-Ve", "Uttara Phalguni-Su", "Hasta-Mo", "Chitra-Ma", "Swati-Ra", "Vishakha-Ju", "Anuradha-Sa", "Jyeshtha-Me", "Mula-Ke", "Purva Ashadha-Ve",
			"Uttara Ashadha-Su", "Shravan-Mo", "Dhanistha-Ma", "Shatabhishaj-Ra", "Purva Bhadrapad-Ju", "Uttara Bhadrapad-Sa", "Revati-Me"
		};
		naks = new string[28]
		{
			"", "அஸ\u0bcdவ\u0bbfன\u0bbf", "பரண\u0bbf", "க\u0bbeர\u0bcdத\u0bcdத\u0bbfக\u0bc8", "ர\u0bcbக\u0bbfண\u0bbf", "ம\u0bbfர\u0bc1கச\u0bc0ர\u0bbfடம\u0bcd", "த\u0bbfர\u0bc1வ\u0bbeத\u0bbfர\u0bc8", "ப\u0bc1னர\u0bcdப\u0bc2சம\u0bcd", "ப\u0bc2சம\u0bcd", "ஆய\u0bbfல\u0bcdயம\u0bcd",
			"மகம\u0bcd", "ப\u0bc2ரம\u0bcd", "உத\u0bcdத\u0bbfரம\u0bcd", "அஸ\u0bcdதம\u0bcd", "ச\u0bbfத\u0bcdத\u0bbfர\u0bc8", "ச\u0bc1வ\u0bbeத\u0bbf", "வ\u0bbfச\u0bbeகம\u0bcd", "அன\u0bc1ஷம\u0bcd", "க\u0bc7ட\u0bcdட\u0bc8", "ம\u0bc2லம\u0bcd",
			"ப\u0bc2ர\u0bbeடம\u0bcd", "உத\u0bcdத\u0bbfர\u0bbeடம\u0bcd", "த\u0bbfர\u0bc1வ\u0bcbணம\u0bcd", "அவ\u0bbfட\u0bcdடம\u0bcd", "சதயம\u0bcd", "ப\u0bc2ரட\u0bcdட\u0bbeத\u0bbf", "உத\u0bcdத\u0bbfரட\u0bcdட\u0bbeத\u0bbf", "ர\u0bc7வத\u0bbf"
		};
		naks_Lord = new string[27]
		{
			"க\u0bc7த\u0bc1", "ச\u0bc1க\u0bcd", "ச\u0bc2ர\u0bbf", "சந\u0bcd", "ச\u0bc6வ\u0bcd", "ர\u0bbeக\u0bc1 ", "க\u0bc1ர\u0bc1", "சன\u0bbf", "ப\u0bc1த ", "க\u0bc7த\u0bc1",
			"ச\u0bc1க\u0bcd", "ச\u0bc2ர\u0bbf", "சந\u0bcd", "ச\u0bc6வ\u0bcd", "ர\u0bbeக\u0bc1 ", "க\u0bc1ர\u0bc1", "சன\u0bbf", "ப\u0bc1த ", "க\u0bc7த\u0bc1", "ச\u0bc1க\u0bcd",
			"ச\u0bc2ர\u0bbf", "சந\u0bcd", "ச\u0bc6வ\u0bcd", "ர\u0bbeக\u0bc1 ", "க\u0bc1ர\u0bc1", "சன\u0bbf", "ப\u0bc1த "
		};
		yogas = new string[27]
		{
			"Vishkambha", "Priti", "Ayushman", "Saubhagya", "Shobhana", "Atiganda", "Sukarman", "Dhriti", "Shula", "Ganda",
			"Vriddhi", "Dhruva", "Vyaghata", "Harshana", "Vajra", "Siddhi", "Vyatipata", "Varigha", "Parigha", "Shiva",
			"Siddha", "Sadhya", "Shubha", "Shukla", "Brahma", "Mahendra", "Vaidhriti"
		};
		tithi = new object[31]
		{
			"", "(S)ப\u0bbfரதம\u0bc8", "(S)த\u0bc1வ\u0bbfத\u0bbfய\u0bc8", "(S)த\u0bbfர\u0bc1த\u0bbfய\u0bc8", "(S)சத\u0bc1ர\u0bcdத\u0bcdத\u0bbf", "(S)பஞ\u0bcdசம\u0bbf", "(S)சஷ\u0bcdட\u0bbf", "(S)சப\u0bcdதம\u0bbf", "(S)அஷ\u0bcdடம\u0bbf", "(S)நவம\u0bbf",
			"(K)தசம\u0bbf", "(S)ஏக\u0bbeதச\u0bbf", "(S)த\u0bc1வ\u0bbeதச\u0bbf", "(S)த\u0bbfரய\u0bcbதச\u0bbf", "(S)சத\u0bc1ர\u0bcdத\u0bcdதச\u0bbf", "ப\u0bccர\u0bcdணம\u0bbf", "(K)ப\u0bbfரதம\u0bc8", "(S)த\u0bc1வ\u0bbfத\u0bbfய\u0bc8", "(K)த\u0bbfர\u0bc1த\u0bbfய\u0bc8", "(K)சத\u0bc1ர\u0bcdத\u0bcdத\u0bbf",
			"(K)பஞ\u0bcdசம\u0bbf", "(K)சஷ\u0bcdட\u0bbf", "(K)சப\u0bcdதம\u0bbf", "(K)அஷ\u0bcdடம\u0bbf", "(K)நவம\u0bbf", "(K)தசம\u0bbf", "(K)ஏக\u0bbeதச\u0bbf", "(K)த\u0bc1வ\u0bbeதச\u0bbf", "(K)த\u0bbfரய\u0bcbதச\u0bbf", "(K)சத\u0bc1ர\u0bcdத\u0bcdதச\u0bbf",
			"அம\u0bbeவ\u0bbeச\u0bc8"
		};
		karana = new object[60]
		{
			"Kimstugna-L10/Ke", "Bhava-Su", "Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me", "Garija-Ju", "Vanija-Ve", "Vishti-Sa", "Bhava-Su", "Bhaalava-Mo",
			"Kaulava-Ma", "Taitula-Me", "Garija-Ju", "Vanija-Ve", "Vishti-Sa", "Bhava-Su", "Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me", "Garija-Ju",
			"Vanija-Ve", "Vishti-Sa", "Bhava-Su", "Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me", "Garija-Ju", "Vanija-Ve", "Vishti-Sa", "Bhava-Su",
			"Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me", "Garija-Ju", "Vanija-Ve", "Vishti-Sa", "Bhava-Su", "Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me",
			"Garija-Ju", "Vanija-Ve", "Vishti-Sa", "Bhava-Su", "Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me", "Garija-Ju", "Vanija-Ve", "Vishti-Sa",
			"Bhava-Su", "Bhaalava-Mo", "Kaulava-Ma", "Taitula-Me", "Garija-Ju", "Vanija-Ve", "Vishti-Sa", "Shakuni-L1/Ra", "Chatushpada-L4/Ra", "Naaga-L7/Ke"
		};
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
		//IL_0014: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected O, but got Unknown
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected O, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected O, but got Unknown
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected O, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected O, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected O, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected O, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected O, but got Unknown
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected O, but got Unknown
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Expected O, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected O, but got Unknown
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected O, but got Unknown
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Expected O, but got Unknown
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected O, but got Unknown
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected O, but got Unknown
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected O, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Expected O, but got Unknown
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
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
		DataGridView1 = new DataGridView();
		DateTimePicker1 = new DateTimePicker();
		DateTimePicker2 = new DateTimePicker();
		Button1 = new Button();
		Label1 = new Label();
		Label2 = new Label();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column9 = new DataGridViewTextBoxColumn();
		Column10 = new DataGridViewTextBoxColumn();
		Column11 = new DataGridViewTextBoxColumn();
		Column12 = new DataGridViewTextBoxColumn();
		Column13 = new DataGridViewTextBoxColumn();
		Column14 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.BackgroundColor = Color.White;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[14]
		{
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column9,
			(DataGridViewColumn)Column10,
			(DataGridViewColumn)Column11,
			(DataGridViewColumn)Column12,
			(DataGridViewColumn)Column13,
			(DataGridViewColumn)Column14
		});
		DataGridView1.GridColor = Color.Blue;
		DataGridView dataGridView = DataGridView1;
		Point location = new Point(12, 41);
		((Control)dataGridView).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowHeadersVisible = false;
		DataGridView dataGridView2 = DataGridView1;
		Size size = new Size(1012, 464);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView1).TabIndex = 0;
		DateTimePicker1.Format = (DateTimePickerFormat)2;
		DateTimePicker dateTimePicker = DateTimePicker1;
		location = new Point(89, 12);
		((Control)dateTimePicker).Location = location;
		((Control)DateTimePicker1).Name = "DateTimePicker1";
		DateTimePicker dateTimePicker2 = DateTimePicker1;
		size = new Size(73, 20);
		((Control)dateTimePicker2).Size = size;
		((Control)DateTimePicker1).TabIndex = 1;
		DateTimePicker2.Format = (DateTimePickerFormat)2;
		DateTimePicker dateTimePicker3 = DateTimePicker2;
		location = new Point(259, 12);
		((Control)dateTimePicker3).Location = location;
		((Control)DateTimePicker2).Name = "DateTimePicker2";
		DateTimePicker dateTimePicker4 = DateTimePicker2;
		size = new Size(73, 20);
		((Control)dateTimePicker4).Size = size;
		((Control)DateTimePicker2).TabIndex = 2;
		Button button = Button1;
		location = new Point(378, 12);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 3;
		((ButtonBase)Button1).Text = "Run";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		Label1.AutoSize = true;
		Label label = Label1;
		location = new Point(21, 14);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(55, 13);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 4;
		Label1.Text = "Start Date";
		Label2.AutoSize = true;
		Label label3 = Label2;
		location = new Point(188, 14);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(52, 13);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 5;
		Label2.Text = "End Date";
		((DataGridViewColumn)Column1).FillWeight = 41.87817f;
		((DataGridViewColumn)Column1).HeaderText = "Date";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column2).FillWeight = 41.87817f;
		((DataGridViewColumn)Column2).HeaderText = "Week";
		((DataGridViewColumn)Column2).Name = "Column2";
		val.BackColor = Color.FromArgb(255, 192, 192);
		((DataGridViewColumn)Column3).DefaultCellStyle = val;
		((DataGridViewColumn)Column3).FillWeight = 41.87817f;
		((DataGridViewColumn)Column3).HeaderText = "Nakshatra";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column4).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val2.BackColor = Color.FromArgb(255, 192, 192);
		((DataGridViewColumn)Column4).DefaultCellStyle = val2;
		((DataGridViewColumn)Column4).FillWeight = 913.7056f;
		((DataGridViewColumn)Column4).HeaderText = "E.Time";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)Column4).Width = 110;
		val3.BackColor = Color.FromArgb(255, 255, 192);
		((DataGridViewColumn)Column5).DefaultCellStyle = val3;
		((DataGridViewColumn)Column5).FillWeight = 41.87817f;
		((DataGridViewColumn)Column5).HeaderText = "Thithi";
		((DataGridViewColumn)Column5).Name = "Column5";
		val4.BackColor = Color.FromArgb(255, 255, 192);
		((DataGridViewColumn)Column6).DefaultCellStyle = val4;
		((DataGridViewColumn)Column6).FillWeight = 41.87817f;
		((DataGridViewColumn)Column6).HeaderText = "E.Time";
		((DataGridViewColumn)Column6).Name = "Column6";
		val5.BackColor = Color.FromArgb(192, 192, 255);
		((DataGridViewColumn)Column7).DefaultCellStyle = val5;
		((DataGridViewColumn)Column7).FillWeight = 41.87817f;
		((DataGridViewColumn)Column7).HeaderText = "Karana";
		((DataGridViewColumn)Column7).Name = "Column7";
		val6.BackColor = Color.FromArgb(192, 192, 255);
		((DataGridViewColumn)Column8).DefaultCellStyle = val6;
		((DataGridViewColumn)Column8).FillWeight = 41.87817f;
		((DataGridViewColumn)Column8).HeaderText = "E.Time";
		((DataGridViewColumn)Column8).Name = "Column8";
		val7.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column9).DefaultCellStyle = val7;
		((DataGridViewColumn)Column9).FillWeight = 41.87817f;
		((DataGridViewColumn)Column9).HeaderText = "Yoga";
		((DataGridViewColumn)Column9).Name = "Column9";
		val8.BackColor = Color.FromArgb(192, 255, 192);
		((DataGridViewColumn)Column10).DefaultCellStyle = val8;
		((DataGridViewColumn)Column10).FillWeight = 41.87817f;
		((DataGridViewColumn)Column10).HeaderText = "E.Time";
		((DataGridViewColumn)Column10).Name = "Column10";
		val9.BackColor = Color.FromArgb(255, 192, 192);
		((DataGridViewColumn)Column11).DefaultCellStyle = val9;
		((DataGridViewColumn)Column11).FillWeight = 41.87817f;
		((DataGridViewColumn)Column11).HeaderText = "Sun";
		((DataGridViewColumn)Column11).Name = "Column11";
		val10.BackColor = Color.FromArgb(192, 192, 255);
		((DataGridViewColumn)Column12).DefaultCellStyle = val10;
		((DataGridViewColumn)Column12).FillWeight = 41.87817f;
		((DataGridViewColumn)Column12).HeaderText = "Moo";
		((DataGridViewColumn)Column12).Name = "Column12";
		val11.BackColor = Color.FromArgb(255, 192, 255);
		((DataGridViewColumn)Column13).DefaultCellStyle = val11;
		((DataGridViewColumn)Column13).FillWeight = 41.87817f;
		((DataGridViewColumn)Column13).HeaderText = "Aya";
		((DataGridViewColumn)Column13).Name = "Column13";
		((DataGridViewColumn)Column14).FillWeight = 41.87817f;
		((DataGridViewColumn)Column14).HeaderText = "Side Time";
		((DataGridViewColumn)Column14).Name = "Column14";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1036, 564);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)DateTimePicker2);
		((Control)this).Controls.Add((Control)(object)DateTimePicker1);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Name = "FrmDrikPanchanga";
		((Form)this).StartPosition = (FormStartPosition)1;
		((Form)this).Text = "Drik Panchanga (Vedic)";
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void FrmDrikPanchanga_Load(object sender, EventArgs e)
	{
		DateTime now = DateAndTime.Now;
		int day = now.Day;
		int month = now.Month;
		int year = now.Year;
		DateTimePicker1.Value = Conversions.ToDate("01/" + Conversions.ToString(DateTimePicker1.Value.Month) + "/" + Conversions.ToString(DateTimePicker1.Value.Year));
		int num = DateTime.DaysInMonth(DateAndTime.Now.Year, DateAndTime.Now.Month);
		DateTimePicker2.Value = Conversions.ToDate(Conversions.ToString(num) + "/" + Conversions.ToString(DateTimePicker1.Value.Month) + "/" + Conversions.ToString(DateTimePicker1.Value.Year));
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		int day = DateTimePicker1.Value.Day;
		int month = DateTimePicker1.Value.Month;
		int year = DateTimePicker1.Value.Year;
		DataGridView1.Rows.Clear();
		double jD = Module1.swe_julday(year, month, day, 0.0, 1) - 1.0;
		DrikPanchanga_Manual(jD);
	}

	private double A01_nak(double jd)
	{
		double num = 13.333333333333334;
		int num2 = 0;
		checked
		{
			int num21;
			int num22;
			do
			{
				double num3 = calc(jd, 1);
				double num4 = calc(jd, 0);
				double num5 = calc_NAY(jd, 1);
				double num6 = calc_NAY(jd, 0);
				double num7 = calc_speed(jd, 1);
				double num8 = calc_speed(jd, 0);
				double posVal = Module1.swe_sidtime(jd);
				double num9 = num3 / num;
				string text = naks[(int)Math.Round(Conversion.Int(num9))];
				string text2 = naks[(int)Math.Round(Conversion.Int(num9))];
				string text3 = naks_Lord[(int)Math.Round(Conversion.Int(num9))];
				double num10 = jd - num3 % num / num7;
				double num11 = jd + (num - num3 % num) / num7;
				double num12 = (num3 + num4) % 360.0 / num;
				string text4 = yogas[(int)Math.Round(Conversion.Int(num12))];
				double num13 = jd - (num3 + num4) % num / (num8 + num7);
				double num14 = jd + (num - (num3 + num4) % num) / (num7 + num8);
				double num15 = (360.0 + num5 - num6) % 360.0 / 12.0;
				string text5 = Conversions.ToString(tithi[(int)Math.Round(Conversion.Int(num15))]);
				double num16 = jd - (360.0 + num5 - num6) % 360.0 % 12.0 / (num8 - num7);
				double num17 = jd + (12.0 - (360.0 + num5 - num6) % 360.0 % 12.0) / (num7 - num8);
				double num18 = num15 * 2.0;
				string text6 = Conversions.ToString(karana[(int)Math.Round(Conversion.Int(num18))]);
				double num19 = jd - (360.0 + num3 - num4) % 360.0 % 6.0 / (num8 - num7);
				double num20 = jd + (6.0 - (360.0 + num3 - num4) % 360.0 % 6.0) / (num7 - num8);
				double posVal2 = ModFunc.KB_Ayanamsa(jd);
				DataGridView1.Rows.Add(new object[15]
				{
					ModFunc.kp_RevJday(jd),
					wara(jd),
					text,
					text3,
					ModFunc.kp_RevJdayWithTime(num10 + 11.0 / 48.0),
					text5,
					kp_RevJTime(num17 + 11.0 / 48.0),
					text6,
					kp_RevJTime(num20 + 11.0 / 48.0),
					text4,
					kp_RevJTime(num14 + 11.0 / 48.0),
					ModHpFunc.hp_FormalDeg(num4),
					ModHpFunc.hp_FormalDeg(num3),
					ModHpFunc.hp_FormalDeg(posVal2),
					ModHpFunc.hp_FormalTimeSh(posVal)
				});
				jd += 1.0;
				num2++;
				num21 = num2;
				num22 = 30;
			}
			while (num21 <= num22);
			double result = default(double);
			return result;
		}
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

	private double calc(double JD, int pnt)
	{
		double[] array = new double[6];
		string serr = "";
		int[] array2 = new int[9];
		double num = ModFunc.KB_Ayanamsa(JD);
		long num2 = Module1.swe_calc_ut(JD, pnt, 256, ref array[0], ref serr);
		double result = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array[0] - num));
		double num3 = array[3];
		return result;
	}

	public string kp_RevJTime(double dblDate)
	{
		checked
		{
			long num = default(long);
			int iYear = (int)num;
			long num2 = default(long);
			int iMonth = (int)num2;
			long num3 = default(long);
			int iDay = (int)num3;
			double ihour = default(double);
			Module1.swe_revjul(dblDate, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num3 = iDay;
			num2 = iMonth;
			num = iYear;
			return ModHpFunc.hp_FormalTimeSh(ihour);
		}
	}

	private double calc_speed(double JD, int pnt)
	{
		double[] array = new double[6];
		string serr = "";
		int[] array2 = new int[9];
		double num = ModFunc.KB_Ayanamsa(JD);
		long num2 = Module1.swe_calc_ut(JD, pnt, 256, ref array[0], ref serr);
		double result = array[3];
		double num3 = array[3];
		return result;
	}

	private double calc_NAY(double JD, int pnt)
	{
		double[] array = new double[6];
		string serr = "";
		int[] array2 = new int[9];
		long num = Module1.swe_calc_ut(JD, pnt, 256, ref array[0], ref serr);
		double result = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array[0]));
		double num2 = array[3];
		return result;
	}

	private string wara(double jd)
	{
		string[] array = new string[7] { "த\u0bbfங\u0bcdகள\u0bcd", "ச\u0bc6வ\u0bcdவ\u0bbeய\u0bcd", "ப\u0bc1தன\u0bcd", "வ\u0bbfய\u0bbeழன\u0bcd", "வ\u0bc6ள\u0bcdள\u0bbf", "சன\u0bbf", "ஞ\u0bbeய\u0bbfற\u0bc1" };
		int num = Module1.swe_day_of_week(jd);
		return array[num];
	}

	private void DrikPanchanga_Manual(double JD)
	{
		double num = 0.0006944444444444444;
		double num2 = 11.0 / 48.0;
		int num3 = 0;
		checked
		{
			int num34;
			int num12;
			do
			{
				double num4 = JD + (double)num3;
				double posVal = calc(num4, 1);
				double posVal2 = calc(num4, 0);
				int num5 = ModHpFunc.hp_Rnd0To27v(ModFunc.kp_StarInt(posVal) + 1);
				double num6 = 13.333333333333334;
				string text = "";
				string text2 = "";
				int num7 = 0;
				int num11;
				do
				{
					double num8 = num4 + (double)num7 * num;
					double num9 = calc(num8, 1);
					double num10 = (double)num5 * 13.333333333333334;
					if (num9 >= num10)
					{
						text = naks[(int)Math.Round(Conversion.Int(num10 / num6))];
						text2 = ModFunc.kp_RevJdayWithTime(num8 + num2);
						break;
					}
					num7++;
					num11 = num7;
					num12 = 1440;
				}
				while (num11 <= num12);
				double num13 = calc_NAY(num4, 0);
				double num14 = calc_NAY(num4, 1);
				double num15 = (360.0 + num14 - num13) % 360.0;
				int num16 = (int)Math.Round(Conversion.Int(num15 / 12.0) + 1.0);
				string text3 = "";
				string text4 = "";
				num7 = 0;
				int num21;
				do
				{
					double num17 = num4 + (double)num7 * num;
					double num18 = calc_NAY(num17, 0);
					double num19 = calc_NAY(num17, 1);
					double num20 = (360.0 + num19 - num18) % 360.0;
					if (num20 >= (double)num16 * 12.0)
					{
						text3 = Conversions.ToString(tithi[(int)Math.Round(Conversion.Int(num20 / 12.0))]);
						text4 = ModFunc.kp_RevJdayWithTime(num17 + num2);
						break;
					}
					num7++;
					num21 = num7;
					num12 = 1440;
				}
				while (num21 <= num12);
				double num22 = (360.0 + num14 - num13) % 360.0;
				double num23 = Conversion.Int(num15 / 6.0) + 1.0;
				string text5 = "";
				string text6 = "";
				num7 = 0;
				int num28;
				do
				{
					double num24 = num4 + (double)num7 * num;
					double num25 = calc_NAY(num24, 0);
					double num26 = calc_NAY(num24, 1);
					double num27 = (360.0 + num26 - num25) % 360.0;
					if (num27 >= num23 * 6.0)
					{
						text3 = Conversions.ToString(tithi[(int)Math.Round(Conversion.Int(num27 / 12.0))]);
						text4 = ModFunc.kp_RevJdayWithTime(num24 + num2);
						break;
					}
					num7++;
					num28 = num7;
					num12 = 1440;
				}
				while (num28 <= num12);
				string text7 = "";
				string text8 = "";
				num7 = 0;
				int num33;
				do
				{
					double num29 = num4 + (double)num7 * num;
					double num30 = calc_NAY(num29, 0);
					double num31 = calc_NAY(num29, 1);
					double num32 = (360.0 + num31 - num30) % 360.0;
					if (num32 >= num23 * 6.0)
					{
						text3 = Conversions.ToString(tithi[(int)Math.Round(Conversion.Int(num32 / 12.0))]);
						text4 = ModFunc.kp_RevJdayWithTime(num29 + num2);
						break;
					}
					num7++;
					num33 = num7;
					num12 = 1440;
				}
				while (num33 <= num12);
				double posVal3 = Module1.swe_sidtime(num4);
				double posVal4 = ModFunc.KB_Ayanamsa(num4);
				DataGridView1.Rows.Add(new object[14]
				{
					ModFunc.kp_RevJday(num4),
					wara(num4),
					text,
					text2,
					text3,
					text4,
					text5,
					text6,
					text7,
					text8,
					ModHpFunc.hp_FormalDeg(posVal2),
					ModHpFunc.hp_FormalDeg(posVal),
					ModHpFunc.hp_FormalDeg(posVal4),
					ModHpFunc.hp_FormalTimeSh(posVal3)
				});
				num3++;
				num34 = num3;
				num12 = 30;
			}
			while (num34 <= num12);
		}
	}

	public double kb_aya(double julDate)
	{
		checked
		{
			long num = default(long);
			int iYear = (int)num;
			long num2 = default(long);
			int iMonth = (int)num2;
			long num3 = default(long);
			int iDay = (int)num3;
			double ihour = default(double);
			Module1.swe_revjul(julDate, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num3 = iDay;
			num2 = iMonth;
			num = iYear;
			return 0.013955235333333335 * ((double)(num - 292) + 0.7808219178082192 + (double)((num2 - 1) * 30 + num3) / 365.0);
		}
	}
}
