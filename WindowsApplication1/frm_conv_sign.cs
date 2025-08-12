using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frm_conv_sign : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("DataGridView9")]
	private DataGridView _DataGridView9;

	[AccessedThroughProperty("DataGridView1")]
	private DataGridView _DataGridView1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn1")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn1;

	[AccessedThroughProperty("DataGridViewTextBoxColumn3")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn3;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("DataGridViewTextBoxColumn7")]
	private DataGridViewTextBoxColumn _DataGridViewTextBoxColumn7;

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

	[DebuggerNonUserCode]
	public frm_conv_sign()
	{
		((Form)this).Load += frm_conv_sign_Load;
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
		//IL_0021: Expected O, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected O, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected O, but got Unknown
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
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a0: Expected O, but got Unknown
		//IL_0520: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Expected O, but got Unknown
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b5: Expected O, but got Unknown
		//IL_0840: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Expected O, but got Unknown
		//IL_08cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d5: Expected O, but got Unknown
		DataGridViewCellStyle val = new DataGridViewCellStyle();
		DataGridViewCellStyle val2 = new DataGridViewCellStyle();
		DataGridViewCellStyle val3 = new DataGridViewCellStyle();
		DataGridViewCellStyle val4 = new DataGridViewCellStyle();
		DataGridViewCellStyle val5 = new DataGridViewCellStyle();
		DataGridViewCellStyle val6 = new DataGridViewCellStyle();
		DataGridViewCellStyle val7 = new DataGridViewCellStyle();
		DataGridViewCellStyle val8 = new DataGridViewCellStyle();
		Label1 = new Label();
		DataGridView9 = new DataGridView();
		DataGridView1 = new DataGridView();
		DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
		Label2 = new Label();
		Label3 = new Label();
		Label4 = new Label();
		DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
		DataGridViewTextBoxColumn24 = new DataGridViewTextBoxColumn();
		Column1 = new DataGridViewTextBoxColumn();
		Column2 = new DataGridViewTextBoxColumn();
		Column3 = new DataGridViewTextBoxColumn();
		((ISupportInitialize)DataGridView9).BeginInit();
		((ISupportInitialize)DataGridView1).BeginInit();
		((Control)this).SuspendLayout();
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Tahoma", 14.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label1;
		Point location = new Point(10, 14);
		((Control)label).Location = location;
		((Control)Label1).Name = "Label1";
		Label label2 = Label1;
		Size size = new Size(391, 23);
		((Control)label2).Size = size;
		((Control)Label1).TabIndex = 0;
		Label1.Text = "Conventional Significator (Outer Effect)";
		DataGridView9.AllowUserToAddRows = false;
		DataGridView9.AllowUserToDeleteRows = false;
		DataGridView9.AllowUserToResizeRows = false;
		val.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView9.AlternatingRowsDefaultCellStyle = val;
		DataGridView9.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView9.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView9.BorderStyle = (BorderStyle)0;
		DataGridView9.ColumnHeadersHeight = 20;
		DataGridView9.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[6]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn7,
			(DataGridViewColumn)DataGridViewTextBoxColumn8,
			(DataGridViewColumn)DataGridViewTextBoxColumn24,
			(DataGridViewColumn)Column1,
			(DataGridViewColumn)Column2,
			(DataGridViewColumn)Column3
		});
		val2.Alignment = (DataGridViewContentAlignment)16;
		val2.BackColor = SystemColors.Window;
		val2.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val2.ForeColor = SystemColors.ControlText;
		val2.SelectionBackColor = SystemColors.ButtonFace;
		val2.SelectionForeColor = SystemColors.Desktop;
		val2.WrapMode = (DataGridViewTriState)2;
		DataGridView9.DefaultCellStyle = val2;
		DataGridView9.EditMode = (DataGridViewEditMode)4;
		DataGridView9.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView = DataGridView9;
		location = new Point(12, 85);
		((Control)dataGridView).Location = location;
		((Control)DataGridView9).Name = "DataGridView9";
		DataGridView9.RowHeadersVisible = false;
		DataGridView9.RowHeadersWidth = 38;
		val3.ForeColor = Color.Black;
		val3.SelectionBackColor = Color.White;
		val3.SelectionForeColor = Color.Black;
		DataGridView9.RowsDefaultCellStyle = val3;
		DataGridView9.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView9.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView9.RowTemplate.Height = 16;
		DataGridView9.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView9.ScrollBars = (ScrollBars)0;
		DataGridView9.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView9.ShowCellToolTips = false;
		DataGridView dataGridView2 = DataGridView9;
		size = new Size(683, 216);
		((Control)dataGridView2).Size = size;
		((Control)DataGridView9).TabIndex = 141;
		((Control)DataGridView9).TabStop = false;
		DataGridView1.AllowUserToAddRows = false;
		DataGridView1.AllowUserToDeleteRows = false;
		DataGridView1.AllowUserToResizeRows = false;
		val4.BackColor = Color.FromArgb(192, 255, 192);
		DataGridView1.AlternatingRowsDefaultCellStyle = val4;
		DataGridView1.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		DataGridView1.BackgroundColor = SystemColors.ButtonHighlight;
		DataGridView1.BorderStyle = (BorderStyle)0;
		DataGridView1.ColumnHeadersHeight = 20;
		DataGridView1.Columns.AddRange((DataGridViewColumn[])(object)new DataGridViewColumn[2]
		{
			(DataGridViewColumn)DataGridViewTextBoxColumn1,
			(DataGridViewColumn)DataGridViewTextBoxColumn3
		});
		val5.Alignment = (DataGridViewContentAlignment)16;
		val5.BackColor = SystemColors.Window;
		val5.Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		val5.ForeColor = SystemColors.ControlText;
		val5.SelectionBackColor = SystemColors.ButtonFace;
		val5.SelectionForeColor = SystemColors.Desktop;
		val5.WrapMode = (DataGridViewTriState)2;
		DataGridView1.DefaultCellStyle = val5;
		DataGridView1.EditMode = (DataGridViewEditMode)4;
		DataGridView1.GridColor = Color.FromArgb(255, 192, 255);
		DataGridView dataGridView3 = DataGridView1;
		location = new Point(14, 399);
		((Control)dataGridView3).Location = location;
		((Control)DataGridView1).Name = "DataGridView1";
		DataGridView1.RowHeadersVisible = false;
		DataGridView1.RowHeadersWidth = 38;
		val6.ForeColor = Color.Black;
		val6.SelectionBackColor = Color.White;
		val6.SelectionForeColor = Color.Black;
		DataGridView1.RowsDefaultCellStyle = val6;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionBackColor = Color.Gainsboro;
		DataGridView1.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.Black;
		DataGridView1.RowTemplate.Height = 16;
		DataGridView1.RowTemplate.Resizable = (DataGridViewTriState)1;
		DataGridView1.ScrollBars = (ScrollBars)0;
		DataGridView1.SelectionMode = (DataGridViewSelectionMode)1;
		DataGridView1.ShowCellToolTips = false;
		DataGridView dataGridView4 = DataGridView1;
		size = new Size(286, 170);
		((Control)dataGridView4).Size = size;
		((Control)DataGridView1).TabIndex = 142;
		((Control)DataGridView1).TabStop = false;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val7.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).DefaultCellStyle = val7;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).FillWeight = 50.76142f;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Name = "DataGridViewTextBoxColumn1";
		DataGridViewTextBoxColumn1.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn1).Width = 45;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn3).HeaderText = "Signifying cusp";
		((DataGridViewColumn)DataGridViewTextBoxColumn3).Name = "DataGridViewTextBoxColumn3";
		Label2.AutoSize = true;
		((Control)Label2).Font = new Font("Tahoma", 11.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label3 = Label2;
		location = new Point(13, 59);
		((Control)label3).Location = location;
		((Control)Label2).Name = "Label2";
		Label label4 = Label2;
		size = new Size(168, 18);
		((Control)label4).Size = size;
		((Control)Label2).TabIndex = 143;
		Label2.Text = "Cuspal - Significators";
		Label3.AutoSize = true;
		((Control)Label3).Font = new Font("Tahoma", 11.25f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label5 = Label3;
		location = new Point(13, 378);
		((Control)label5).Location = location;
		((Control)Label3).Name = "Label3";
		Label label6 = Label3;
		size = new Size(162, 18);
		((Control)label6).Size = size;
		((Control)Label3).TabIndex = 144;
		Label3.Text = "Planet- Significators";
		((Control)Label4).Font = new Font("Microsoft Sans Serif", 8.25f, (FontStyle)0, (GraphicsUnit)3, (byte)0);
		((Control)Label4).ForeColor = Color.Maroon;
		Label label7 = Label4;
		location = new Point(13, 306);
		((Control)label7).Location = location;
		((Control)Label4).Name = "Label4";
		Label label8 = Label4;
		size = new Size(682, 32);
		((Control)label8).Size = size;
		((Control)Label4).TabIndex = 145;
		Label4.Text = "Label4";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		val8.BackColor = Color.White;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).DefaultCellStyle = val8;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).FillWeight = 50.76142f;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).HeaderText = "CS";
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Name = "DataGridViewTextBoxColumn7";
		DataGridViewTextBoxColumn7.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn7).Width = 45;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).AutoSizeMode = (DataGridViewAutoSizeColumnMode)1;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).HeaderText = "1";
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Name = "DataGridViewTextBoxColumn8";
		DataGridViewTextBoxColumn8.SortMode = (DataGridViewColumnSortMode)0;
		((DataGridViewColumn)DataGridViewTextBoxColumn8).Width = 55;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).FillWeight = 124.9083f;
		((DataGridViewColumn)DataGridViewTextBoxColumn24).HeaderText = "2";
		((DataGridViewColumn)DataGridViewTextBoxColumn24).Name = "DataGridViewTextBoxColumn24";
		((DataGridViewColumn)Column1).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column1).FillWeight = 99.42197f;
		((DataGridViewColumn)Column1).HeaderText = "3";
		((DataGridViewColumn)Column1).Name = "Column1";
		((DataGridViewColumn)Column2).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column2).HeaderText = "4";
		((DataGridViewColumn)Column2).Name = "Column2";
		((DataGridViewColumn)Column3).AutoSizeMode = (DataGridViewAutoSizeColumnMode)16;
		((DataGridViewColumn)Column3).HeaderText = "5";
		((DataGridViewColumn)Column3).Name = "Column3";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(707, 595);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)Label4);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)DataGridView1);
		((Control)this).Controls.Add((Control)(object)DataGridView9);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Name = "frm_conv_sign";
		((Form)this).Text = "frm_conv_sign";
		((ISupportInitialize)DataGridView9).EndInit();
		((ISupportInitialize)DataGridView1).EndInit();
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void frm_conv_sign_Load(object sender, EventArgs e)
	{
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected O, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected O, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			modGlobal.assignGlobal_SMtamil();
			DataGridView9.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
			DataGridView1.RowTemplate.DefaultCellStyle.Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
			((Control)Label4).Font = new Font("SM-TAMIL-17", 10f, (FontStyle)0);
			Label4.Text = "1. ght Gj;jpehjd;.2 ght Gj;jpehjdpd; el;rj;jpuj;jpy; cs;s fpufk;.3 ght Gj;jpehjdpd; cgel;rj;jpuj;jpy; cs;s fpufk; 4. ghtj;jpy; cs;s fpufk;. 5. ghtj;jpy; cs;s fpufj;jpd; el;rj;jpuj;jpy; cs;s fpufk;";
		}
		else
		{
			((Control)Label4).Font = new Font("Bookman Old", 9f, (FontStyle)0);
			Label4.Text = "1-Bhuti , 2 - Star Lord of Bhuti Lord , 3 - Sublord of Bhuti Lord , 4 - Occupied Planets - Cusp , 5 - Star lord of cusp Oc Planets";
		}
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			checked
			{
				DataGridView9.Rows.Add(new object[6]
				{
					Strings.Format((object)(b + 1), "00"),
					MyProject.Forms.FrmMain.conSig0[b],
					MyProject.Forms.FrmMain.conSig1[b],
					MyProject.Forms.FrmMain.conSig4[b],
					MyProject.Forms.FrmMain.conSig2[b],
					MyProject.Forms.FrmMain.conSig3[b]
				});
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
		}
		while ((uint)num <= (uint)b2);
		byte b3 = 0;
		byte num2;
		do
		{
			DataGridView1.Rows.Add(new object[2]
			{
				ModFunc.kp_PlanetName(b3, 0.0),
				Strings.Replace(MyProject.Forms.FrmMain.plntWSig[b3], Strings.Space(1), " ", 1, -1, (CompareMethod)0)
			});
			checked
			{
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 8;
			}
		}
		while ((uint)num2 <= (uint)b2);
	}
}
