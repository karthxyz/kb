using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmNumerology : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("TxtInValue")]
	private TextBox _TxtInValue;

	[AccessedThroughProperty("lblName")]
	private Label _lblName;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("PyramidTextBox")]
	private Label _PyramidTextBox;

	[AccessedThroughProperty("FlowLayoutPanel1")]
	private FlowLayoutPanel _FlowLayoutPanel1;

	[AccessedThroughProperty("lblTxtName")]
	private Label _lblTxtName;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView2")]
	private DataGridView _DataGridView2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn2")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn2;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn4")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn5")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn5;

	[AccessedThroughProperty("DataGridViewTextBoxColumn6")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn6;

	private string[] _alphabetSetup;

	private ArrayList _numberOnAlpha;

	internal virtual TextBox TxtInValue
	{
		[DebuggerNonUserCode]
		get
		{
			return _TxtInValue;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TxtInValue = value;
		}
	}

	internal virtual Label lblName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblName = value;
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

	internal virtual Label PyramidTextBox
	{
		[DebuggerNonUserCode]
		get
		{
			return _PyramidTextBox;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PyramidTextBox = value;
		}
	}

	internal virtual FlowLayoutPanel FlowLayoutPanel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _FlowLayoutPanel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FlowLayoutPanel1 = value;
		}
	}

	internal virtual Label lblTxtName
	{
		[DebuggerNonUserCode]
		get
		{
			return _lblTxtName;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lblTxtName = value;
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
			_DataGridView2 = value;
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

	public frmNumerology()
	{
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		_alphabetSetup = new string[8];
		_numberOnAlpha = new ArrayList();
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
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected O, but got Unknown
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Expected O, but got Unknown
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Expected O, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e6: Expected O, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d9: Expected O, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Expected O, but got Unknown
		//IL_058a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Expected O, but got Unknown
		//IL_061f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0629: Expected O, but got Unknown
		//IL_068c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Expected O, but got Unknown
		//IL_0863: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Expected O, but got Unknown
		//IL_08fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Expected O, but got Unknown
		//IL_0971: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		TxtInValue = new TextBox();
		lblName = new Label();
		Button1 = new Button();
		PyramidTextBox = new Label();
		FlowLayoutPanel1 = new FlowLayoutPanel();
		lblTxtName = new Label();
		Label1 = new Label();
		DataGridView2 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView2).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		((Control)TxtInValue).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((TextBoxBase)TxtInValue).ForeColor = Color.Green;
		TextBox txtInValue = TxtInValue;
		Point location = new Point(149, 31);
		((Control)txtInValue).Location = location;
		((Control)TxtInValue).Name = "TxtInValue";
		TextBox txtInValue2 = TxtInValue;
		Size size = new Size(237, 26);
		((Control)txtInValue2).Size = size;
		((Control)TxtInValue).TabIndex = 0;
		TxtInValue.Text = "Baskaran";
		lblName.AutoSize = true;
		((Control)lblName).Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)lblName).ForeColor = Color.FromArgb(0, 0, 192);
		Label obj = lblName;
		location = new Point(30, 34);
		((Control)obj).Location = location;
		((Control)lblName).Name = "lblName";
		Label obj2 = lblName;
		size = new Size(95, 20);
		((Control)obj2).Size = size;
		((Control)lblName).TabIndex = 3;
		lblName.Text = "Client Name";
		((Control)Button1).Font = new Font("Microsoft Sans Serif", 11f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		Button button = Button1;
		location = new Point(408, 31);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		size = new Size(98, 26);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 5;
		((ButtonBase)Button1).Text = "&Run";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((Control)PyramidTextBox).Font = new Font("Courier New", 14f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)PyramidTextBox).ForeColor = Color.FromArgb(0, 0, 192);
		Label pyramidTextBox = PyramidTextBox;
		location = new Point(23, 125);
		((Control)pyramidTextBox).Location = location;
		((Control)PyramidTextBox).Name = "PyramidTextBox";
		Label pyramidTextBox2 = PyramidTextBox;
		size = new Size(280, 479);
		((Control)pyramidTextBox2).Size = size;
		((Control)PyramidTextBox).TabIndex = 6;
		PyramidTextBox.TextAlign = (ContentAlignment)4;
		FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel1;
		location = new Point(871, 12);
		((Control)flowLayoutPanel).Location = location;
		((Control)FlowLayoutPanel1).Name = "FlowLayoutPanel1";
		FlowLayoutPanel flowLayoutPanel2 = FlowLayoutPanel1;
		size = new Size(85, 582);
		((Control)flowLayoutPanel2).Size = size;
		((Control)FlowLayoutPanel1).TabIndex = 7;
		((Control)lblTxtName).Font = new Font("Courier New", 14f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)lblTxtName).ForeColor = Color.FromArgb(0, 0, 192);
		Label obj3 = lblTxtName;
		location = new Point(106, 64);
		((Control)obj3).Location = location;
		((Control)lblTxtName).Name = "lblTxtName";
		Label obj4 = lblTxtName;
		size = new Size(280, 41);
		((Control)obj4).Size = size;
		((Control)lblTxtName).TabIndex = 8;
		lblTxtName.TextAlign = (ContentAlignment)4;
		((Control)Label1).Font = new Font("Courier New", 14f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.FromArgb(0, 0, 192);
		Label label = Label1;
		location = new Point(332, 391);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(189, 206);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 9;
		Label1.TextAlign = (ContentAlignment)4;
		DataGridView2.AllowUserToAddRows = false;
		DataGridView2.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView2.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView2.ColumnHeadersVisible = false;
		DataGridView2.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[3]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn2,
			(DataGridViewColumn)DataGridViewTextBoxColumn3
		});
		val.Alignment = (DataGridViewContentAlignment)16;
		val.BackColor = SystemColors.Window;
		val.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val.ForeColor = SystemColors.ControlText;
		val.SelectionBackColor = SystemColors.Highlight;
		val.SelectionForeColor = SystemColors.HighlightText;
		val.WrapMode = (DataGridViewTriState)1;
		DataGridView2.DefaultCellStyle = val;
		DataGridView dataGridView = DataGridView2;
		location = new Point(604, 125);
		((Control)dataGridView).Location = location;
		((Control)DataGridView2).Name = "DataGridView2";
		val2.Alignment = (DataGridViewContentAlignment)32;
		val2.BackColor = Color.White;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = Color.White;
		val2.SelectionForeColor = Color.Black;
		val2.WrapMode = (DataGridViewTriState)1;
		DataGridView2.RowHeadersDefaultCellStyle = val2;
		DataGridView2.RowHeadersVisible = false;
		DataGridView2.RowHeadersWidth = 80;
		val3.Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		DataGridView2.RowsDefaultCellStyle = val3;
		DataGridView2.RowTemplate.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		DataGridView2.RowTemplate.DefaultCellStyle.BackColor = Color.White;
		DataGridView2.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView2.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView2.RowTemplate.Height = 48;
		DataGridView dataGridView2 = DataGridView2;
		size = new Size(195, 149);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView2).TabIndex = 10;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "Col1";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).HeaderText = "Col2";
		((DataGridViewColumn)DataGridViewTextBoxColumn2).Name = "DataGridViewTextBoxColumn2";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "Col3";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.ColumnHeadersHeightSizeMode = (DataGridViewColumnHeadersHeightSizeMode)2;
		DataGridView1.ColumnHeadersVisible = false;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[3]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn4,
			(DataGridViewColumn)DataGridViewTextBoxColumn5,
			(DataGridViewColumn)DataGridViewTextBoxColumn6
		});
		val4.Alignment = (DataGridViewContentAlignment)16;
		val4.BackColor = SystemColors.Window;
		val4.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val4.ForeColor = SystemColors.ControlText;
		val4.SelectionBackColor = SystemColors.Highlight;
		val4.SelectionForeColor = SystemColors.HighlightText;
		val4.WrapMode = (DataGridViewTriState)1;
		DataGridView1.DefaultCellStyle = val4;
		DataGridView dataGridView3 = DataGridView1;
		location = new Point(604, 299);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		val5.Alignment = (DataGridViewContentAlignment)32;
		val5.BackColor = Color.White;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.WindowText;
		val5.SelectionBackColor = Color.White;
		val5.SelectionForeColor = Color.Black;
		val5.WrapMode = (DataGridViewTriState)1;
		DataGridView1.RowHeadersDefaultCellStyle = val5;
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 80;
		val6.Font = new Font("Microsoft Sans Serif", 12f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		DataGridView1.RowsDefaultCellStyle = val6;
		DataGridView1.RowTemplate.DefaultCellStyle.Alignment = (DataGridViewContentAlignment)32;
		DataGridView1.RowTemplate.DefaultCellStyle.BackColor = Color.White;
		DataGridView1.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.White;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView1.RowTemplate.Height = 48;
		DataGridView dataGridView4 = DataGridView1;
		size = new Size(195, 149);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView1).TabIndex = 11;
		((DataGridViewColumn)DataGridViewTextBoxColumn4).HeaderText = "Col1";
		((DataGridViewColumn)DataGridViewTextBoxColumn4).Name = "DataGridViewTextBoxColumn4";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).HeaderText = "Col2";
		((DataGridViewColumn)DataGridViewTextBoxColumn5).Name = "DataGridViewTextBoxColumn5";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).HeaderText = "Col3";
		((DataGridViewColumn)DataGridViewTextBoxColumn6).Name = "DataGridViewTextBoxColumn6";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		((Form)this).AutoScroll = true;
		size = new Size(968, 606);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)DataGridView2);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)lblTxtName);
		((Control)this).Controls.Add((Control)(object)FlowLayoutPanel1);
		((Control)this).Controls.Add((Control)(object)PyramidTextBox);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)lblName);
		((Control)this).Controls.Add((Control)(object)TxtInValue);
		((Control)this).Name = "frmNumerology";
		((Form)this).Text = "frmNumerology";
		((ISupportInitialize)DataGridView2).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private string digitise(string StrName)
	{
		char[] array = StrName.ToCharArray();
		string text = "";
		checked
		{
			int num = array.Length - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				char c = array[num2];
				if (Operators.CompareString(Conversions.ToString(c), " ", false) != 0)
				{
					text = Conversions.ToString(Operators.AddObject(Operators.AddObject((object)(text + ""), a2no_result(Strings.UCase(c))), (object)"\r\n"));
				}
				num2++;
			}
			return text;
		}
	}

	private object a2no(char Str)
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("A", 1);
		hashtable.Add("I", 1);
		hashtable.Add("j", 1);
		hashtable.Add("Q", 1);
		hashtable.Add("Y", 1);
		hashtable.Add("B", 2);
		hashtable.Add("K", 2);
		hashtable.Add("R", 2);
		hashtable.Add("C", 3);
		hashtable.Add("G", 3);
		hashtable.Add("L", 3);
		hashtable.Add("S", 3);
		hashtable.Add("D", 4);
		hashtable.Add("M", 4);
		hashtable.Add("T", 4);
		hashtable.Add("E", 5);
		hashtable.Add("H", 5);
		hashtable.Add("N", 5);
		hashtable.Add("X", 5);
		hashtable.Add("U", 6);
		hashtable.Add("V", 6);
		hashtable.Add("W", 6);
		hashtable.Add("O", 7);
		hashtable.Add("Z", 7);
		hashtable.Add("F", 8);
		hashtable.Add("P", 8);
		string key = Str.ToString();
		return RuntimeHelpers.GetObjectValue(hashtable[key]);
	}

	private object a2no_result(char Str)
	{
		Hashtable hashtable = new Hashtable();
		hashtable.Add("A", "A  என\u0bcdற எழ\u0bc1த\u0bcdத\u0bc1 இத\u0bc1 சந\u0bcdத\u0bbfரன\u0bbfன\u0bbfன\u0bcd ஆத\u0bbfக\u0bcdகத\u0bcdத\u0bbfற\u0bcdக\u0bc1 உட\u0bcdபட\u0bcdடத\u0bc1 . எத\u0bc8ய\u0bc1ம\u0bcd எள\u0bbfத\u0bbfல\u0bcd ப\u0bc1ர\u0bbfந\u0bcdத\u0bc1 க\u0bcaள\u0bcdளல\u0bcd, வ\u0bbfட\u0bbeம\u0bc1யற\u0bcdச\u0bbf,அற\u0bbfவ\u0bc1த\u0bcdத\u0bbfறம\u0bc8ய\u0bbeல\u0bcd ப\u0bc1த\u0bbfயன க\u0bc2ற\u0bc1தல\u0bcd , அட\u0bbfக\u0bcdகட\u0bbf மனம\u0bbeற\u0bcdறம\u0bcd , எத\u0bbfல\u0bc1ம\u0bcd வ\u0bbfர\u0bc8ந\u0bcdத\u0bc1 ச\u0bc6யல\u0bcdபட\u0bc1தல\u0bcd . இந\u0bcdத B  எழ\u0bc1த\u0bcdத\u0bc1 வ\u0bc0ட\u0bc1கட\u0bcdட\u0bc1ம\u0bcd ஆர\u0bcdவம\u0bcd , த\u0bcbட\u0bcdடங\u0bcdகள\u0bcd அம\u0bc8த\u0bcdதல\u0bcd , நல\u0bcdல வ\u0bbfஷயங\u0bcdகள\u0bc8 ச\u0bcaல\u0bcdல\u0bc1பவர\u0bcd , மனக\u0bcdக\u0bc1ழப\u0bcdபங\u0bcdகள\u0bcd அத\u0bbfகம\u0bcd உட\u0bc8யவர\u0bcdகள\u0bcd , ப\u0bc6ண\u0bcdகள\u0bc1க\u0bcdக\u0bc1 ம\u0bbeதவ\u0bbfலக\u0bcdக\u0bc1 ப\u0bbfரச\u0bcdன\u0bc8 ஏற\u0bcdபட\u0bc1ம\u0bcd");
		hashtable.Add("I", 1);
		hashtable.Add("j", 1);
		hashtable.Add("Q", 1);
		hashtable.Add("Y", 1);
		hashtable.Add("B", "B  என\u0bcdற எழ\u0bc1த\u0bcdத\u0bc1 இத\u0bc1 சந\u0bcdத\u0bbfரன\u0bbfன\u0bbfன\u0bcd ஆத\u0bbfக\u0bcdகத\u0bcdத\u0bbfற\u0bcdக\u0bc1 உட\u0bcdபட\u0bcdடத\u0bc1 . எத\u0bc8ய\u0bc1ம\u0bcd எள\u0bbfத\u0bbfல\u0bcd ப\u0bc1ர\u0bbfந\u0bcdத\u0bc1 க\u0bcaள\u0bcdளல\u0bcd, வ\u0bbfட\u0bbeம\u0bc1யற\u0bcdச\u0bbf,அற\u0bbfவ\u0bc1த\u0bcdத\u0bbfறம\u0bc8ய\u0bbeல\u0bcd ப\u0bc1த\u0bbfயன க\u0bc2ற\u0bc1தல\u0bcd , அட\u0bbfக\u0bcdகட\u0bbf மனம\u0bbeற\u0bcdறம\u0bcd , எத\u0bbfல\u0bc1ம\u0bcd வ\u0bbfர\u0bc8ந\u0bcdத\u0bc1 ச\u0bc6யல\u0bcdபட\u0bc1தல\u0bcd . இந\u0bcdத B  எழ\u0bc1த\u0bcdத\u0bc1 வ\u0bc0ட\u0bc1கட\u0bcdட\u0bc1ம\u0bcd ஆர\u0bcdவம\u0bcd , த\u0bcbட\u0bcdடங\u0bcdகள\u0bcd அம\u0bc8த\u0bcdதல\u0bcd , நல\u0bcdல வ\u0bbfஷயங\u0bcdகள\u0bc8 ச\u0bcaல\u0bcdல\u0bc1பவர\u0bcd , மனக\u0bcdக\u0bc1ழப\u0bcdபங\u0bcdகள\u0bcd அத\u0bbfகம\u0bcd உட\u0bc8யவர\u0bcdகள\u0bcd , ப\u0bc6ண\u0bcdகள\u0bc1க\u0bcdக\u0bc1 ம\u0bbeதவ\u0bbfலக\u0bcdக\u0bc1 ப\u0bbfரச\u0bcdன\u0bc8 ஏற\u0bcdபட\u0bc1ம\u0bcd");
		hashtable.Add("K", "K  என\u0bcdற எழ\u0bc1த\u0bcdத\u0bc1 இத\u0bc1 சந\u0bcdத\u0bbfரன\u0bbfன\u0bbfன\u0bcd ஆத\u0bbfக\u0bcdகத\u0bcdத\u0bbfற\u0bcdக\u0bc1 உட\u0bcdபட\u0bcdடத\u0bc1 . எத\u0bc8ய\u0bc1ம\u0bcd எள\u0bbfத\u0bbfல\u0bcd ப\u0bc1ர\u0bbfந\u0bcdத\u0bc1 க\u0bcaள\u0bcdளல\u0bcd, வ\u0bbfட\u0bbeம\u0bc1யற\u0bcdச\u0bbf,அற\u0bbfவ\u0bc1த\u0bcdத\u0bbfறம\u0bc8ய\u0bbeல\u0bcd ப\u0bc1த\u0bbfயன க\u0bc2ற\u0bc1தல\u0bcd , அட\u0bbfக\u0bcdகட\u0bbf மனம\u0bbeற\u0bcdறம\u0bcd , எத\u0bbfல\u0bc1ம\u0bcd வ\u0bbfர\u0bc8ந\u0bcdத\u0bc1 ச\u0bc6யல\u0bcdபட\u0bc1தல\u0bcd . இந\u0bcdத B  எழ\u0bc1த\u0bcdத\u0bc1 வ\u0bc0ட\u0bc1கட\u0bcdட\u0bc1ம\u0bcd ஆர\u0bcdவம\u0bcd , த\u0bcbட\u0bcdடங\u0bcdகள\u0bcd அம\u0bc8த\u0bcdதல\u0bcd , நல\u0bcdல வ\u0bbfஷயங\u0bcdகள\u0bc8 ச\u0bcaல\u0bcdல\u0bc1பவர\u0bcd , மனக\u0bcdக\u0bc1ழப\u0bcdபங\u0bcdகள\u0bcd அத\u0bbfகம\u0bcd உட\u0bc8யவர\u0bcdகள\u0bcd , ப\u0bc6ண\u0bcdகள\u0bc1க\u0bcdக\u0bc1 ம\u0bbeதவ\u0bbfலக\u0bcdக\u0bc1 ப\u0bbfரச\u0bcdன\u0bc8 ஏற\u0bcdபட\u0bc1ம\u0bcd");
		hashtable.Add("R", "R  என\u0bcdற எழ\u0bc1த\u0bcdத\u0bc1 இத\u0bc1 சந\u0bcdத\u0bbfரன\u0bbfன\u0bbfன\u0bcd ஆத\u0bbfக\u0bcdகத\u0bcdத\u0bbfற\u0bcdக\u0bc1 உட\u0bcdபட\u0bcdடத\u0bc1 . எத\u0bc8ய\u0bc1ம\u0bcd எள\u0bbfத\u0bbfல\u0bcd ப\u0bc1ர\u0bbfந\u0bcdத\u0bc1 க\u0bcaள\u0bcdளல\u0bcd, வ\u0bbfட\u0bbeம\u0bc1யற\u0bcdச\u0bbf,அற\u0bbfவ\u0bc1த\u0bcdத\u0bbfறம\u0bc8ய\u0bbeல\u0bcd ப\u0bc1த\u0bbfயன க\u0bc2ற\u0bc1தல\u0bcd , அட\u0bbfக\u0bcdகட\u0bbf மனம\u0bbeற\u0bcdறம\u0bcd , எத\u0bbfல\u0bc1ம\u0bcd வ\u0bbfர\u0bc8ந\u0bcdத\u0bc1 ச\u0bc6யல\u0bcdபட\u0bc1தல\u0bcd . இந\u0bcdத B  எழ\u0bc1த\u0bcdத\u0bc1 வ\u0bc0ட\u0bc1கட\u0bcdட\u0bc1ம\u0bcd ஆர\u0bcdவம\u0bcd , த\u0bcbட\u0bcdடங\u0bcdகள\u0bcd அம\u0bc8த\u0bcdதல\u0bcd , நல\u0bcdல வ\u0bbfஷயங\u0bcdகள\u0bc8 ச\u0bcaல\u0bcdல\u0bc1பவர\u0bcd , மனக\u0bcdக\u0bc1ழப\u0bcdபங\u0bcdகள\u0bcd அத\u0bbfகம\u0bcd உட\u0bc8யவர\u0bcdகள\u0bcd , ப\u0bc6ண\u0bcdகள\u0bc1க\u0bcdக\u0bc1 ம\u0bbeதவ\u0bbfலக\u0bcdக\u0bc1 ப\u0bbfரச\u0bcdன\u0bc8 ஏற\u0bcdபட\u0bc1ம\u0bcd");
		hashtable.Add("C", 3);
		hashtable.Add("G", 3);
		hashtable.Add("L", 3);
		hashtable.Add("S", "S  என\u0bcdற எழ\u0bc1த\u0bcdத\u0bc1 இத\u0bc1 சந\u0bcdத\u0bbfரன\u0bbfன\u0bbfன\u0bcd ஆத\u0bbfக\u0bcdகத\u0bcdத\u0bbfற\u0bcdக\u0bc1 உட\u0bcdபட\u0bcdடத\u0bc1 . எத\u0bc8ய\u0bc1ம\u0bcd எள\u0bbfத\u0bbfல\u0bcd ப\u0bc1ர\u0bbfந\u0bcdத\u0bc1 க\u0bcaள\u0bcdளல\u0bcd, வ\u0bbfட\u0bbeம\u0bc1யற\u0bcdச\u0bbf,அற\u0bbfவ\u0bc1த\u0bcdத\u0bbfறம\u0bc8ய\u0bbeல\u0bcd ப\u0bc1த\u0bbfயன க\u0bc2ற\u0bc1தல\u0bcd , அட\u0bbfக\u0bcdகட\u0bbf மனம\u0bbeற\u0bcdறம\u0bcd , எத\u0bbfல\u0bc1ம\u0bcd வ\u0bbfர\u0bc8ந\u0bcdத\u0bc1 ச\u0bc6யல\u0bcdபட\u0bc1தல\u0bcd . இந\u0bcdத B  எழ\u0bc1த\u0bcdத\u0bc1 வ\u0bc0ட\u0bc1கட\u0bcdட\u0bc1ம\u0bcd ஆர\u0bcdவம\u0bcd , த\u0bcbட\u0bcdடங\u0bcdகள\u0bcd அம\u0bc8த\u0bcdதல\u0bcd , நல\u0bcdல வ\u0bbfஷயங\u0bcdகள\u0bc8 ச\u0bcaல\u0bcdல\u0bc1பவர\u0bcd , மனக\u0bcdக\u0bc1ழப\u0bcdபங\u0bcdகள\u0bcd அத\u0bbfகம\u0bcd உட\u0bc8யவர\u0bcdகள\u0bcd , ப\u0bc6ண\u0bcdகள\u0bc1க\u0bcdக\u0bc1 ம\u0bbeதவ\u0bbfலக\u0bcdக\u0bc1 ப\u0bbfரச\u0bcdன\u0bc8 ஏற\u0bcdபட\u0bc1ம\u0bcd");
		hashtable.Add("D", 4);
		hashtable.Add("M", 4);
		hashtable.Add("T", 4);
		hashtable.Add("E", 5);
		hashtable.Add("H", 5);
		hashtable.Add("N", "N  என\u0bcdற எழ\u0bc1த\u0bcdத\u0bc1 இத\u0bc1 சந\u0bcdத\u0bbfரன\u0bbfன\u0bbfன\u0bcd ஆத\u0bbfக\u0bcdகத\u0bcdத\u0bbfற\u0bcdக\u0bc1 உட\u0bcdபட\u0bcdடத\u0bc1 . எத\u0bc8ய\u0bc1ம\u0bcd எள\u0bbfத\u0bbfல\u0bcd ப\u0bc1ர\u0bbfந\u0bcdத\u0bc1 க\u0bcaள\u0bcdளல\u0bcd, வ\u0bbfட\u0bbeம\u0bc1யற\u0bcdச\u0bbf,அற\u0bbfவ\u0bc1த\u0bcdத\u0bbfறம\u0bc8ய\u0bbeல\u0bcd ப\u0bc1த\u0bbfயன க\u0bc2ற\u0bc1தல\u0bcd , அட\u0bbfக\u0bcdகட\u0bbf மனம\u0bbeற\u0bcdறம\u0bcd , எத\u0bbfல\u0bc1ம\u0bcd வ\u0bbfர\u0bc8ந\u0bcdத\u0bc1 ச\u0bc6யல\u0bcdபட\u0bc1தல\u0bcd . இந\u0bcdத B  எழ\u0bc1த\u0bcdத\u0bc1 வ\u0bc0ட\u0bc1கட\u0bcdட\u0bc1ம\u0bcd ஆர\u0bcdவம\u0bcd , த\u0bcbட\u0bcdடங\u0bcdகள\u0bcd அம\u0bc8த\u0bcdதல\u0bcd , நல\u0bcdல வ\u0bbfஷயங\u0bcdகள\u0bc8 ச\u0bcaல\u0bcdல\u0bc1பவர\u0bcd , மனக\u0bcdக\u0bc1ழப\u0bcdபங\u0bcdகள\u0bcd அத\u0bbfகம\u0bcd உட\u0bc8யவர\u0bcdகள\u0bcd , ப\u0bc6ண\u0bcdகள\u0bc1க\u0bcdக\u0bc1 ம\u0bbeதவ\u0bbfலக\u0bcdக\u0bc1 ப\u0bbfரச\u0bcdன\u0bc8 ஏற\u0bcdபட\u0bc1ம\u0bcd");
		hashtable.Add("X", 5);
		hashtable.Add("U", 6);
		hashtable.Add("V", 6);
		hashtable.Add("W", 6);
		hashtable.Add("O", 7);
		hashtable.Add("Z", 7);
		hashtable.Add("F", 8);
		hashtable.Add("P", 8);
		string key = Str.ToString();
		return RuntimeHelpers.GetObjectValue(hashtable[key]);
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		PyramidTextBox.Text = null;
		Initialization();
		_numberOnAlpha = new ArrayList();
		GetNumerology();
		GetPyramid();
	}

	private void layoutinit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected O, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Label val = new Label();
		val.AutoSize = true;
		Padding padding = default(Padding);
		((Padding)(ref padding))._002Ector(10, 5, 5, 10);
		((Control)val).Padding = padding;
		val.Text = "Baskara Numerology Prediction ";
		((Control)val).Font = new Font("Arial", 15f, (FontStyle)1);
		((Control)FlowLayoutPanel1).Controls.Add((Control)(object)val);
		char[] array = TxtInValue.Text.ToCharArray();
		checked
		{
			int num = array.Length - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				Label val2 = new Label();
				val2.AutoSize = true;
				((Padding)(ref padding))._002Ector(5, 5, 5, 5);
				((Control)val2).Padding = padding;
				((Control)val2).ForeColor = Color.Brown;
				char c = array[num2];
				if (Operators.CompareString(Conversions.ToString(c), " ", false) != 0)
				{
					val2.Text = Conversions.ToString(Operators.AddObject(a2no_result(Strings.UCase(c)), (object)"\r\n"));
				}
				((Control)FlowLayoutPanel1).Controls.Add((Control)(object)val2);
				num2++;
			}
			FlowLayoutPanel1.FlowDirection = (FlowDirection)1;
			((ScrollableControl)FlowLayoutPanel1).AutoScroll = true;
			FlowLayoutPanel1.WrapContents = true;
			((Panel)FlowLayoutPanel1).AutoSizeMode = (AutoSizeMode)1;
			FlowLayoutPanel flowLayoutPanel = FlowLayoutPanel1;
			Size size = new Size(400, 444);
			((Control)flowLayoutPanel).Size = size;
		}
	}

	private void Initialization()
	{
		_alphabetSetup[0] = "A,I,J,Q,Y";
		_alphabetSetup[1] = "B,K,R";
		_alphabetSetup[2] = "C,G,L,S";
		_alphabetSetup[3] = "D,M,T";
		_alphabetSetup[4] = "E,H,N,X";
		_alphabetSetup[5] = "U,V,W";
		_alphabetSetup[6] = "O,Z";
		_alphabetSetup[7] = "F,P";
	}

	private void GetNumerology()
	{
		lblTxtName.Text = Strings.UCase(TxtInValue.Text) + "\r\n";
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = Strings.UCase(TxtInValue.Text);
		int i = 0;
		checked
		{
			Label pyramidTextBox;
			for (int length = text.Length; i < length; i++)
			{
				char c = text[i];
				int num2 = _alphabetSetup.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (_alphabetSetup[num3].Contains(c.ToString()))
					{
						num += num3 + 1;
						_numberOnAlpha.Add(num3 + 1);
						pyramidTextBox = PyramidTextBox;
						pyramidTextBox.Text += Conversions.ToString((double)num3 + Conversions.ToDouble(1.ToString()));
					}
					num3++;
				}
			}
			pyramidTextBox = PyramidTextBox;
			pyramidTextBox.Text = pyramidTextBox.Text + " = " + num;
			pyramidTextBox = PyramidTextBox;
			pyramidTextBox.Text += "\r\n";
		}
	}

	private void GetPyramid()
	{
		ArrayList arrayList = GetArrayList(ref _numberOnAlpha);
		ArrayList list = new ArrayList();
		int num = 0;
		checked
		{
			int num2 = default(int);
			int num6;
			while (arrayList.Count > 0)
			{
				num2 = 0;
				int num3 = arrayList.Count - 1;
				int num4 = 0;
				Label pyramidTextBox;
				while (true)
				{
					int num5 = num4;
					num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					string text = arrayList[num4].ToString();
					int i = 0;
					for (int length = text.Length; i < length; i++)
					{
						char c = text[i];
						num += Convert.ToInt16(c.ToString());
						num2 += Convert.ToInt16(c.ToString());
					}
					list.Add(num);
					pyramidTextBox = PyramidTextBox;
					pyramidTextBox.Text += num;
					num = 0;
					num4++;
				}
				pyramidTextBox = PyramidTextBox;
				pyramidTextBox.Text = pyramidTextBox.Text + " = " + num2 + "\r\n";
				arrayList = GetArrayList(ref list);
				list = new ArrayList();
			}
			int num7 = num2;
			int[] array = new int[9] { num7, 0, 0, 0, 0, 0, 0, 0, 0 };
			int num8 = 1;
			int num9;
			do
			{
				array[num8] = array[num8 - 1] + 1;
				num8++;
				num9 = num8;
				num6 = 8;
			}
			while (num9 <= num6);
			DataGridView2.Rows.Clear();
			DataGridView2.Rows.Add(new object[3]
			{
				array[0],
				array[1],
				array[2]
			});
			DataGridView2.Rows.Add(new object[3]
			{
				array[3],
				array[4],
				array[5]
			});
			DataGridView2.Rows.Add(new object[3]
			{
				array[6],
				array[7],
				array[8]
			});
			DataGridView1.Rows.Clear();
			DataGridView1.Rows.Add(new object[3]
			{
				array[3],
				array[8],
				array[1]
			});
			DataGridView1.Rows.Add(new object[3]
			{
				array[2],
				array[4],
				array[6]
			});
			DataGridView1.Rows.Add(new object[3]
			{
				array[7],
				array[0],
				array[5]
			});
		}
	}

	private void GetNumerology_alpha()
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = Strings.UCase(TxtInValue.Text);
		int i = 0;
		checked
		{
			for (int length = text.Length; i < length; i++)
			{
				char c = text[i];
				int num2 = _alphabetSetup.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (_alphabetSetup[num3].Contains(c.ToString()))
					{
						num += num3 + 1;
						_numberOnAlpha.Add(num3 + 1);
					}
					num3++;
				}
			}
			Label pyramidTextBox = PyramidTextBox;
			pyramidTextBox.Text = pyramidTextBox.Text + " = " + num;
			pyramidTextBox = PyramidTextBox;
			pyramidTextBox.Text += "\r\n";
		}
	}

	private void GetPyramid_new(string Str)
	{
		int num = 0;
		StringBuilder stringBuilder = new StringBuilder(1024);
		string text = Strings.UCase(Str);
		int i = 0;
		checked
		{
			for (int length = text.Length; i < length; i++)
			{
				char c = text[i];
				int num2 = _alphabetSetup.Length - 1;
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					int num5 = num2;
					if (num4 > num5)
					{
						break;
					}
					if (_alphabetSetup[num3].Contains(c.ToString()))
					{
						num += num3 + 1;
						_numberOnAlpha.Add(num3 + 1);
					}
					num3++;
				}
			}
			ArrayList arrayList = GetArrayList(ref _numberOnAlpha);
			ArrayList list = new ArrayList();
			int num6 = 0;
			int num10 = default(int);
			while (arrayList.Count > 0)
			{
				int num7 = arrayList.Count - 1;
				int num8 = 0;
				Label pyramidTextBox;
				while (true)
				{
					int num9 = num8;
					int num5 = num7;
					if (num9 > num5)
					{
						break;
					}
					string text2 = arrayList[num8].ToString();
					int j = 0;
					for (int length2 = text2.Length; j < length2; j++)
					{
						char c2 = text2[j];
						num6 += Convert.ToInt16(c2.ToString());
						num10 += num6;
					}
					list.Add(num6);
					pyramidTextBox = PyramidTextBox;
					pyramidTextBox.Text = pyramidTextBox.Text + num6 + " = " + num10;
					num6 = 0;
					num8++;
				}
				pyramidTextBox = PyramidTextBox;
				pyramidTextBox.Text += "\r\n";
				arrayList = GetArrayList(ref list);
				list = new ArrayList();
			}
		}
	}

	private ArrayList GetArrayList(ref ArrayList list)
	{
		ArrayList arrayList = new ArrayList();
		checked
		{
			int num = list.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if (num2 + 2 <= list.Count)
				{
					arrayList.Add((short)unchecked(Convert.ToInt16(RuntimeHelpers.GetObjectValue(list[num2])) + Convert.ToInt16(RuntimeHelpers.GetObjectValue(list[checked(num2 + 1)]))));
				}
				num2++;
			}
			return arrayList;
		}
	}
}
