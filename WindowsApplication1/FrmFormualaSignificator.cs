using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class FrmFormualaSignificator : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

	[AccessedThroughProperty("Column8")]
	private DataGridViewTextBoxColumn _Column8;

	[AccessedThroughProperty("Column4")]
	private DataGridViewTextBoxColumn _Column4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn8")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn8;

	[AccessedThroughProperty("DataGridViewTextBoxColumn24")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn24;

	[AccessedThroughProperty("Column1")]
	private DataGridViewTextBoxColumn _Column1;

	[AccessedThroughProperty("Column2")]
	private DataGridViewTextBoxColumn _Column2;

	[AccessedThroughProperty("Column3")]
	private DataGridViewTextBoxColumn _Column3;

	[AccessedThroughProperty("Column5")]
	private DataGridViewTextBoxColumn _Column5;

	[AccessedThroughProperty("Column6")]
	private DataGridViewTextBoxColumn _Column6;

	[AccessedThroughProperty("Column7")]
	private DataGridViewTextBoxColumn _Column7;

	internal virtual DataGridView DataGridView9
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridView9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridView9 = value;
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

	internal virtual DataGridViewTextBoxColumn DataGridViewTextBoxColumn24
	{
		[DebuggerNonUserCode]
		get
		{
			return _DataGridViewTextBoxColumn24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DataGridViewTextBoxColumn24 = value;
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

	[DebuggerNonUserCode]
	public FrmFormualaSignificator()
	{
		((Form)this).Load += FrmFormualaSignificator_Load;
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
		//IL_001a: Expected O, but got Unknown
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected O, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected O, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected O, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected O, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Expected O, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected O, but got Unknown
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected O, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Expected O, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected O, but got Unknown
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Expected O, but got Unknown
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Expected O, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected O, but got Unknown
		//IL_04ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridView9 = new DataGridView();
		Label1 = new Label();
		Label3 = new Label();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		Column8 = new DataGridViewTextBoxColumn();
		Column4 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		Column5 = new DataGridViewTextBoxColumn();
		Column6 = new DataGridViewTextBoxColumn();
		Column7 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView9).BeginInit();
		((Control)this).SuspendLayout();
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.AllowUserToDeleteRows = false;
		DataGridView9.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView9.AlternatingRowsDefaultCellStyle = val;
		DataGridView9.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView9.BackgroundColor = SystemColors.ButtonHighlight;
		val2.Alignment = (DataGridViewContentAlignment)32;
		val2.BackColor = SystemColors.Control;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.WindowText;
		val2.SelectionBackColor = SystemColors.Highlight;
		val2.SelectionForeColor = SystemColors.HighlightText;
		val2.WrapMode = (DataGridViewTriState)1;
		DataGridView9.ColumnHeadersDefaultCellStyle = val2;
		DataGridView9.ColumnHeadersHeight = 20;
		DataGridView9.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[11]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)Column8,
			(DataGridViewColumn)Column4,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)DataGridViewTextBoxColumn24,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column3,
			(DataGridViewColumn)Column5,
			(DataGridViewColumn)Column6,
			(DataGridViewColumn)Column7
		});
		val3.Alignment = (DataGridViewContentAlignment)16;
		val3.BackColor = SystemColors.Window;
		val3.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val3.ForeColor = SystemColors.ControlText;
		val3.SelectionBackColor = SystemColors.ButtonFace;
		val3.SelectionForeColor = SystemColors.Desktop;
		val3.WrapMode = (DataGridViewTriState)2;
		DataGridView9.DefaultCellStyle = val3;
		DataGridView9.EditMode = (DataGridViewEditMode)4;
		DataGridView9.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView9;
		Point location = new Point(12, 72);
		((Control)dataGridView).Location = location;
		((Control)DataGridView9).Name = "DataGridView9";
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.RowHeadersWidth = 38;
		val4.ForeColor = Color.Black;
		val4.SelectionBackColor = Color.White;
		val4.SelectionForeColor = Color.Black;
		DataGridView9.RowsDefaultCellStyle = val4;
		DataGridView9.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView9.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView9.RowTemplate.Height = 30;
		DataGridView9.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView9.ScrollBars = (ScrollBars)0;
		DataGridView9.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView9.ShowCellToolTips = false;
		DataGridView dataGridView2 = DataGridView9;
		Size size = new Size(939, 392);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView9).TabIndex = 142;
		((Control)DataGridView9).TabStop = false;
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Tahoma", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label1).ForeColor = Color.Maroon;
		Label label = Label1;
		location = new Point(322, 9);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		size = new Size(318, 23);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 144;
		Label1.Text = "Significator for Baskara Formula";
		Label3.AutoSize = true;
		((Control)Label3).Font = new Font("Tahoma", 11.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		((Control)Label3).ForeColor = Color.FromArgb(0, 0, 192);
		Label label3 = Label3;
		location = new Point(12, 34);
		((Control)label3).Location = location;
		((Control)Label3).Name = "Label3";
		Label label4 = Label3;
		size = new Size(164, 18);
		((Control)label4).Size = size;
		((Control)Label3).TabIndex = 146;
		Label3.Text = "Cuspal- Significators";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val5.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val5;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).FillWeight = 50.76142f;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "Cusp";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 45;
		((DataGridViewColumn)Column8).HeaderText = "SubLord";
		((DataGridViewColumn)Column8).Name = "Column8";
		((DataGridViewColumn)Column4).HeaderText = "Significator";
		((DataGridViewColumn)Column4).Name = "Column4";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "1>5>9";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 55;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).HeaderText = "2";
		((DataGridViewColumn)DataGridViewTextBoxColumn24).Name = "DataGridViewTextBoxColumn24";
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column1).FillWeight = 99.42197f;
		((DataGridViewColumn)Column1).HeaderText = "3>11";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column2).HeaderText = "4>10";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column3).HeaderText = "6";
		((DataGridViewColumn)Column3).Name = "Column3";
		((DataGridViewColumn)Column5).HeaderText = "7";
		((DataGridViewColumn)Column5).Name = "Column5";
		((DataGridViewColumn)Column6).HeaderText = "8";
		((DataGridViewColumn)Column6).Name = "Column6";
		((DataGridViewColumn)Column7).HeaderText = "12";
		((DataGridViewColumn)Column7).Name = "Column7";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(963, 477);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Controls.Add((Control)(object)DataGridView9);
		((Control)this).Name = "FrmFormualaSignificator";
		((Form)this).Text = "Baskara Significator with Formula";
		((ISupportInitialize)DataGridView9).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void FrmFormualaSignificator_Load(object sender, EventArgs e)
	{
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Expected O, but got Unknown
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			DataGridView dataGridView = DataGridView9;
			dataGridView.Columns[0].HeaderText = "ghtk;";
			dataGridView.Columns[1].HeaderText = "cg.el;";
			dataGridView.Columns[2].HeaderText = "Fwpfhl;b";
			dataGridView.Columns[3].HeaderText = "1>5>9";
			dataGridView.Columns[4].HeaderText = "2";
			dataGridView.Columns[5].HeaderText = "3>11";
			dataGridView.Columns[6].HeaderText = "4>10";
			dataGridView.Columns[7].HeaderText = "6";
			dataGridView.Columns[8].HeaderText = "7";
			dataGridView.Columns[9].HeaderText = "8";
			dataGridView.Columns[10].HeaderText = "12";
			dataGridView = null;
		}
		else
		{
			DataGridView dataGridView2 = DataGridView9;
			dataGridView2.Columns[0].HeaderText = "Cusp";
			dataGridView2.Columns[1].HeaderText = "SubLord";
			dataGridView2.Columns[2].HeaderText = "Significator";
			dataGridView2.Columns[3].HeaderText = "1,5,9";
			dataGridView2.Columns[4].HeaderText = "2";
			dataGridView2.Columns[5].HeaderText = "3,11";
			dataGridView2.Columns[6].HeaderText = "4,10";
			dataGridView2.Columns[7].HeaderText = "6";
			dataGridView2.Columns[8].HeaderText = "7";
			dataGridView2.Columns[9].HeaderText = "8";
			dataGridView2.Columns[10].HeaderText = "12";
			dataGridView2 = null;
		}
		DataGridView9.Font = new Font("SM-TAMIL-17", 10f);
		int num = 0;
		checked
		{
			int num2;
			int num3;
			do
			{
				DataGridView9.Rows.Add(new object[2]
				{
					string.Format(Conversions.ToString(num + 1), "00"),
					ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(MyProject.Forms.FrmMain.hcus[num], isSubSub: false)), 0.0)
				});
				num++;
				num2 = num;
				num3 = 11;
			}
			while (num2 <= num3);
			int num4 = DataGridView9.Rows.Count - 1;
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				num3 = num4;
				if (num6 > num3)
				{
					break;
				}
				int num7 = MyProject.Forms.FrmMain.DataGridView3.Rows.Count - 1;
				int num8 = 0;
				while (true)
				{
					int num9 = num8;
					num3 = num7;
					if (num9 > num3)
					{
						break;
					}
					if (Operators.ConditionalCompareObjectEqual(DataGridView9.Rows[num5].Cells[1].Value, MyProject.Forms.FrmMain.DataGridView3.Rows[num8].Cells[0].Value, false))
					{
						DataGridView9.Rows[num5].Cells[2].Value = RuntimeHelpers.GetObjectValue(MyProject.Forms.FrmMain.DataGridView3.Rows[num8].Cells[1].Value);
					}
					num8++;
				}
				num5++;
			}
			int num10 = DataGridView9.Rows.Count - 1;
			int num11 = 0;
			while (true)
			{
				int num12 = num11;
				num3 = num10;
				if (num12 > num3)
				{
					break;
				}
				string text = Conversions.ToString(DataGridView9.Rows[num11].Cells[2].Value);
				string text2 = "";
				string text3 = "";
				string text4 = "";
				string text5 = "";
				string text6 = "";
				string text7 = "";
				string text8 = "";
				string text9 = "";
				string[] array = text.Split(new char[1] { '>' });
				int num13 = array.Length - 2;
				int num14 = 0;
				while (true)
				{
					int num15 = num14;
					num3 = num13;
					if (num15 > num3)
					{
						break;
					}
					switch (checkSignificatorwithFormaula(num11 + 1, Conversions.ToInteger(array[num14])))
					{
					case 1:
						text2 = text2 + array[num14] + ">";
						break;
					case 2:
						text3 = text3 + array[num14] + ">";
						break;
					case 3:
						text4 = text4 + array[num14] + ">";
						break;
					case 4:
						text5 = text5 + array[num14] + ">";
						break;
					case 5:
						text2 = text2 + array[num14] + ">";
						break;
					case 6:
						text6 = text6 + array[num14] + ">";
						break;
					case 7:
						text7 = text7 + array[num14] + ">";
						break;
					case 8:
						text8 = text8 + array[num14] + ">";
						break;
					case 9:
						text2 = text2 + array[num14] + ">";
						break;
					case 10:
						text5 = text5 + array[num14] + ">";
						break;
					case 11:
						text4 = text4 + array[num14] + ">";
						break;
					case 12:
						text9 = text9 + array[num14] + ">";
						break;
					}
					num14++;
				}
				DataGridView9.Rows[num11].Cells[3].Value = text2;
				DataGridView9.Rows[num11].Cells[4].Value = text3;
				DataGridView9.Rows[num11].Cells[5].Value = text4;
				DataGridView9.Rows[num11].Cells[6].Value = text5;
				DataGridView9.Rows[num11].Cells[7].Value = text6;
				DataGridView9.Rows[num11].Cells[8].Value = text7;
				DataGridView9.Rows[num11].Cells[9].Value = text8;
				DataGridView9.Rows[num11].Cells[10].Value = text9;
				num11++;
			}
		}
	}

	private int checkSignificatorwithFormaula(int QuestionableCusp, int CheckingCusp)
	{
		checked
		{
			int num = CheckingCusp - QuestionableCusp;
			if (num < 0)
			{
				return num + 12 + 1;
			}
			return num + 1;
		}
	}
}
