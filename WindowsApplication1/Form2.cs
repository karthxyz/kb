using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class Form2 : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("RadioButton1")]
	private RadioButton _RadioButton1;

	[AccessedThroughProperty("RadioButton2")]
	private RadioButton _RadioButton2;

	[AccessedThroughProperty("comboPaperSize")]
	private ComboBox _comboPaperSize;

	[AccessedThroughProperty("RadioButton3")]
	private RadioButton _RadioButton3;

	[AccessedThroughProperty("PrintDocument1")]
	private PrintDocument _PrintDocument1;

	[AccessedThroughProperty("RadioButton4")]
	private RadioButton _RadioButton4;

	[AccessedThroughProperty("RadioButton5")]
	private RadioButton _RadioButton5;

	[AccessedThroughProperty("mPrintDocument")]
	private PrintDocument _mPrintDocument;

	private Bitmap mPrintBitMap;

	private Bitmap bitmap;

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

	internal virtual RadioButton RadioButton1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton1 = value;
		}
	}

	internal virtual RadioButton RadioButton2
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton2 = value;
		}
	}

	internal virtual ComboBox comboPaperSize
	{
		[DebuggerNonUserCode]
		get
		{
			return _comboPaperSize;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_comboPaperSize = value;
		}
	}

	internal virtual RadioButton RadioButton3
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton3 = value;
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
			_PrintDocument1 = value;
		}
	}

	internal virtual RadioButton RadioButton4
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton4 = value;
		}
	}

	internal virtual RadioButton RadioButton5
	{
		[DebuggerNonUserCode]
		get
		{
			return _RadioButton5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RadioButton5 = value;
		}
	}

	private virtual PrintDocument mPrintDocument
	{
		[DebuggerNonUserCode]
		get
		{
			return _mPrintDocument;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_mPrintDocument = value;
		}
	}

	public Form2()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		((Form)this).Load += Form2_Load;
		lock (__ENCList)
		{
			__ENCList.Add(new WeakReference(this));
		}
		mPrintDocument = new PrintDocument();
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
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected O, but got Unknown
		Button1 = new Button();
		RadioButton1 = new RadioButton();
		RadioButton2 = new RadioButton();
		comboPaperSize = new ComboBox();
		RadioButton3 = new RadioButton();
		PrintDocument1 = new PrintDocument();
		RadioButton4 = new RadioButton();
		RadioButton5 = new RadioButton();
		((Control)this).SuspendLayout();
		Button button = Button1;
		Point location = new Point(206, 226);
		((Control)button).Location = location;
		((Control)Button1).Name = "Button1";
		Button button2 = Button1;
		Size size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button1).TabIndex = 0;
		((ButtonBase)Button1).Text = "Print";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton1).AutoSize = true;
		RadioButton1.Checked = true;
		RadioButton radioButton = RadioButton1;
		location = new Point(40, 33);
		((Control)radioButton).Location = location;
		((Control)RadioButton1).Name = "RadioButton1";
		RadioButton radioButton2 = RadioButton1;
		size = new Size(103, 17);
		((Control)radioButton2).Size = size;
		((Control)RadioButton1).TabIndex = 1;
		((ButtonBase)RadioButton1).Text = "Print A4 - Bitmap";
		((ButtonBase)RadioButton1).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton2).AutoSize = true;
		RadioButton radioButton3 = RadioButton2;
		location = new Point(40, 56);
		((Control)radioButton3).Location = location;
		((Control)RadioButton2).Name = "RadioButton2";
		RadioButton radioButton4 = RadioButton2;
		size = new Size(100, 17);
		((Control)radioButton4).Size = size;
		((Control)RadioButton2).TabIndex = 2;
		((ButtonBase)RadioButton2).Text = "Print A4 Directly";
		((ButtonBase)RadioButton2).UseVisualStyleBackColor = true;
		((ListControl)comboPaperSize).FormattingEnabled = true;
		ComboBox obj = comboPaperSize;
		location = new Point(1, 199);
		((Control)obj).Location = location;
		((Control)comboPaperSize).Name = "comboPaperSize";
		ComboBox obj2 = comboPaperSize;
		size = new Size(280, 21);
		((Control)obj2).Size = size;
		((Control)comboPaperSize).TabIndex = 3;
		((ButtonBase)RadioButton3).AutoSize = true;
		RadioButton radioButton5 = RadioButton3;
		location = new Point(40, 79);
		((Control)radioButton5).Location = location;
		((Control)RadioButton3).Name = "RadioButton3";
		RadioButton radioButton6 = RadioButton3;
		size = new Size(88, 17);
		((Control)radioButton6).Size = size;
		((Control)RadioButton3).TabIndex = 4;
		((ButtonBase)RadioButton3).Text = "Print Form A4";
		((ButtonBase)RadioButton3).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton4).AutoSize = true;
		RadioButton radioButton7 = RadioButton4;
		location = new Point(40, 102);
		((Control)radioButton7).Location = location;
		((Control)RadioButton4).Name = "RadioButton4";
		RadioButton radioButton8 = RadioButton4;
		size = new Size(99, 17);
		((Control)radioButton8).Size = size;
		((Control)RadioButton4).TabIndex = 5;
		((ButtonBase)RadioButton4).Text = "Print - All Pages";
		((ButtonBase)RadioButton4).UseVisualStyleBackColor = true;
		((ButtonBase)RadioButton5).AutoSize = true;
		RadioButton radioButton9 = RadioButton5;
		location = new Point(40, 125);
		((Control)radioButton9).Location = location;
		((Control)RadioButton5).Name = "RadioButton5";
		RadioButton radioButton10 = RadioButton5;
		size = new Size(128, 17);
		((Control)radioButton10).Size = size;
		((Control)RadioButton5).TabIndex = 6;
		((ButtonBase)RadioButton5).Text = "Print A4 - Single Page";
		((ButtonBase)RadioButton5).UseVisualStyleBackColor = true;
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(284, 261);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)RadioButton5);
		((Control)this).Controls.Add((Control)(object)RadioButton4);
		((Control)this).Controls.Add((Control)(object)RadioButton3);
		((Control)this).Controls.Add((Control)(object)comboPaperSize);
		((Control)this).Controls.Add((Control)(object)RadioButton2);
		((Control)this).Controls.Add((Control)(object)RadioButton1);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Name = "Form2";
		((Form)this).Text = "Print selection";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void Form2_Load(object sender, EventArgs e)
	{
		checked
		{
			int num = MyProject.Forms.FrmMain.prdA4Portrait.PrinterSettings.PaperSizes.Count - 1;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 <= num4)
				{
					PaperSize val = MyProject.Forms.FrmMain.prdA4Portrait.PrinterSettings.PaperSizes[num2];
					comboPaperSize.Items.Add((object)val);
					num2++;
					continue;
				}
				break;
			}
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		if (RadioButton1.Checked)
		{
			MyProject.Forms.FrmMain.PrintPreviewDialog1.Document = MyProject.Forms.FrmMain.prdA4Portrait;
			((Form)MyProject.Forms.FrmMain.PrintPreviewDialog1).ShowDialog();
		}
		if (RadioButton2.Checked)
		{
			MyProject.Forms.FrmMain.PrintPreviewDialog1.Document = MyProject.Forms.FrmMain.PrntFull;
			((Form)MyProject.Forms.FrmMain.PrintPreviewDialog1).ShowDialog();
		}
		if (RadioButton3.Checked)
		{
		}
		if (RadioButton4.Checked)
		{
		}
		if (RadioButton5.Checked)
		{
			((Control)MyProject.Forms.Print_Single_page).Show();
			((Control)MyProject.Forms.Print_Single_page).Focus();
			MyProject.Forms.Print_Single_page.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Left = 30;
			MyProject.Forms.Print_Single_page.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Right = 0;
			MyProject.Forms.Print_Single_page.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Top = 0;
			MyProject.Forms.Print_Single_page.PrintForm1.PrinterSettings.DefaultPageSettings.Margins.Bottom = 0;
		}
		((Form)this).Close();
	}
}
