using System;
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
public class MoonTransit : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	[AccessedThroughProperty("cmbTzMM")]
	private ComboBox _cmbTzMM;

	[AccessedThroughProperty("cmbTzHH")]
	private ComboBox _cmbTzHH;

	[AccessedThroughProperty("cmbTzPM")]
	private ComboBox _cmbTzPM;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("cmbYearT")]
	private ComboBox _cmbYearT;

	[AccessedThroughProperty("cmbMonthT")]
	private ComboBox _cmbMonthT;

	[AccessedThroughProperty("cmbDayT")]
	private ComboBox _cmbDayT;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("cmbYearF")]
	private ComboBox _cmbYearF;

	[AccessedThroughProperty("cmbMonthF")]
	private ComboBox _cmbMonthF;

	[AccessedThroughProperty("cmbDayF")]
	private ComboBox _cmbDayF;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("RT1")]
	private RichTextBox _RT1;

	internal virtual ComboBox cmbTzMM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTzMM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTzMM = value;
		}
	}

	internal virtual ComboBox cmbTzHH
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTzHH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTzHH = value;
		}
	}

	internal virtual ComboBox cmbTzPM
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbTzPM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbTzPM = value;
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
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

	internal virtual ComboBox cmbYearT
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbYearT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbYearT = value;
		}
	}

	internal virtual ComboBox cmbMonthT
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMonthT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMonthT = value;
		}
	}

	internal virtual ComboBox cmbDayT
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayT = value;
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

	internal virtual ComboBox cmbYearF
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbYearF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbYearF = value;
		}
	}

	internal virtual ComboBox cmbMonthF
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbMonthF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbMonthF = value;
		}
	}

	internal virtual ComboBox cmbDayF
	{
		[DebuggerNonUserCode]
		get
		{
			return _cmbDayF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_cmbDayF = value;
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

	internal virtual RichTextBox RT1
	{
		[DebuggerNonUserCode]
		get
		{
			return _RT1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RT1 = value;
		}
	}

	[DebuggerNonUserCode]
	public MoonTransit()
	{
		((Form)this).Load += MoonTransit_Load;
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
		//IL_05b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c3: Expected O, but got Unknown
		//IL_0799: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a3: Expected O, but got Unknown
		//IL_0979: Unknown result type (might be due to invalid IL or missing references)
		//IL_0983: Expected O, but got Unknown
		cmbTzMM = new ComboBox();
		cmbTzHH = new ComboBox();
		cmbTzPM = new ComboBox();
		Button2 = new Button();
		Button1 = new Button();
		Label2 = new Label();
		cmbYearT = new ComboBox();
		cmbMonthT = new ComboBox();
		cmbDayT = new ComboBox();
		Label3 = new Label();
		cmbYearF = new ComboBox();
		cmbMonthF = new ComboBox();
		cmbDayF = new ComboBox();
		Label1 = new Label();
		RT1 = new RichTextBox();
		((Control)this).SuspendLayout();
		cmbTzMM.AutoCompleteCustomSource.AddRange(new string[11]
		{
			"Sun", "Moo", "Mar", "Mer", "Jup", "Ven", "Sat", "Rah", "Ket", "Ura",
			"Nep"
		});
		((ListControl)cmbTzMM).FormattingEnabled = true;
		cmbTzMM.Items.AddRange(new object[11]
		{
			"Sun", "Moo", "Mar", "Mer", "Jup", "Ven", "Sat", "Rah", "Ket", "Ura",
			"Nep"
		});
		ComboBox obj = cmbTzMM;
		Point location = new Point(301, 7);
		((Control)obj).Location = location;
		((Control)cmbTzMM).Name = "cmbTzMM";
		ComboBox obj2 = cmbTzMM;
		Size size = new Size(48, 21);
		((Control)obj2).Size = size;
		((Control)cmbTzMM).TabIndex = 37;
		cmbTzMM.Text = "30";
		cmbTzHH.AutoCompleteCustomSource.AddRange(new string[11]
		{
			"Sun", "Moo", "Mar", "Mer", "Jup", "Ven", "Sat", "Rah", "Ket", "Ura",
			"Nep"
		});
		((ListControl)cmbTzHH).FormattingEnabled = true;
		cmbTzHH.Items.AddRange(new object[11]
		{
			"Sun", "Moo", "Mar", "Mer", "Jup", "Ven", "Sat", "Rah", "Ket", "Ura",
			"Nep"
		});
		ComboBox obj3 = cmbTzHH;
		location = new Point(247, 6);
		((Control)obj3).Location = location;
		((Control)cmbTzHH).Name = "cmbTzHH";
		ComboBox obj4 = cmbTzHH;
		size = new Size(48, 21);
		((Control)obj4).Size = size;
		((Control)cmbTzHH).TabIndex = 36;
		cmbTzHH.Text = "05";
		cmbTzPM.AutoCompleteCustomSource.AddRange(new string[11]
		{
			"Sun", "Moo", "Mar", "Mer", "Jup", "Ven", "Sat", "Rah", "Ket", "Ura",
			"Nep"
		});
		((ListControl)cmbTzPM).FormattingEnabled = true;
		cmbTzPM.Items.AddRange(new object[2] { "+", "-" });
		ComboBox obj5 = cmbTzPM;
		location = new Point(193, 6);
		((Control)obj5).Location = location;
		((Control)cmbTzPM).Name = "cmbTzPM";
		ComboBox obj6 = cmbTzPM;
		size = new Size(48, 21);
		((Control)obj6).Size = size;
		((Control)cmbTzPM).TabIndex = 35;
		cmbTzPM.Text = "+";
		Button button = Button2;
		location = new Point(333, 74);
		((Control)button).Location = location;
		((Control)Button2).Name = "Button2";
		Button button2 = Button2;
		size = new Size(75, 23);
		((Control)button2).Size = size;
		((Control)Button2).TabIndex = 33;
		((ButtonBase)Button2).Text = "Save";
		((ButtonBase)Button2).UseVisualStyleBackColor = true;
		Button button3 = Button1;
		location = new Point(333, 42);
		((Control)button3).Location = location;
		((Control)Button1).Name = "Button1";
		Button button4 = Button1;
		size = new Size(75, 23);
		((Control)button4).Size = size;
		((Control)Button1).TabIndex = 32;
		((ButtonBase)Button1).Text = "Find";
		((ButtonBase)Button1).UseVisualStyleBackColor = true;
		Label2.AutoSize = true;
		((Control)Label2).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label = Label2;
		location = new Point(54, 77);
		((Control)label).Location = location;
		((Control)Label2).Name = "Label2";
		Label label2 = Label2;
		size = new Size(27, 15);
		((Control)label2).Size = size;
		((Control)Label2).TabIndex = 31;
		Label2.Text = "To:";
		((ListControl)cmbYearT).FormattingEnabled = true;
		ComboBox obj7 = cmbYearT;
		location = new Point(209, 76);
		((Control)obj7).Location = location;
		((Control)cmbYearT).Name = "cmbYearT";
		ComboBox obj8 = cmbYearT;
		size = new Size(62, 21);
		((Control)obj8).Size = size;
		((Control)cmbYearT).TabIndex = 30;
		cmbYearT.Text = "2016";
		((ListControl)cmbMonthT).FormattingEnabled = true;
		ComboBox obj9 = cmbMonthT;
		location = new Point(148, 76);
		((Control)obj9).Location = location;
		((Control)cmbMonthT).Name = "cmbMonthT";
		ComboBox obj10 = cmbMonthT;
		size = new Size(62, 21);
		((Control)obj10).Size = size;
		((Control)cmbMonthT).TabIndex = 29;
		cmbMonthT.Text = "04";
		((ListControl)cmbDayT).FormattingEnabled = true;
		ComboBox obj11 = cmbDayT;
		location = new Point(87, 76);
		((Control)obj11).Location = location;
		((Control)cmbDayT).Name = "cmbDayT";
		ComboBox obj12 = cmbDayT;
		size = new Size(62, 21);
		((Control)obj12).Size = size;
		((Control)cmbDayT).TabIndex = 28;
		cmbDayT.Text = "30";
		Label3.AutoSize = true;
		((Control)Label3).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label3 = Label3;
		location = new Point(37, 42);
		((Control)label3).Location = location;
		((Control)Label3).Name = "Label3";
		Label label4 = Label3;
		size = new Size(44, 15);
		((Control)label4).Size = size;
		((Control)Label3).TabIndex = 27;
		Label3.Text = "From:";
		((ListControl)cmbYearF).FormattingEnabled = true;
		ComboBox obj13 = cmbYearF;
		location = new Point(209, 40);
		((Control)obj13).Location = location;
		((Control)cmbYearF).Name = "cmbYearF";
		ComboBox obj14 = cmbYearF;
		size = new Size(62, 21);
		((Control)obj14).Size = size;
		((Control)cmbYearF).TabIndex = 26;
		cmbYearF.Text = "2016";
		((ListControl)cmbMonthF).FormattingEnabled = true;
		ComboBox obj15 = cmbMonthF;
		location = new Point(148, 40);
		((Control)obj15).Location = location;
		((Control)cmbMonthF).Name = "cmbMonthF";
		ComboBox obj16 = cmbMonthF;
		size = new Size(62, 21);
		((Control)obj16).Size = size;
		((Control)cmbMonthF).TabIndex = 25;
		cmbMonthF.Text = "04";
		((ListControl)cmbDayF).FormattingEnabled = true;
		ComboBox obj17 = cmbDayF;
		location = new Point(87, 40);
		((Control)obj17).Location = location;
		((Control)cmbDayF).Name = "cmbDayF";
		ComboBox obj18 = cmbDayF;
		size = new Size(62, 21);
		((Control)obj18).Size = size;
		((Control)cmbDayF).TabIndex = 24;
		cmbDayF.Text = "01";
		Label1.AutoSize = true;
		((Control)Label1).Font = new Font("Microsoft Sans Serif", 9f, (FontStyle)1, (GraphicsUnit)3, (byte)0);
		Label label5 = Label1;
		location = new Point(33, 6);
		((Control)label5).Location = location;
		((Control)Label1).Name = "Label1";
		Label label6 = Label1;
		size = new Size(96, 15);
		((Control)label6).Size = size;
		((Control)Label1).TabIndex = 23;
		Label1.Text = "Planet : Moon";
		RichTextBox rT = RT1;
		location = new Point(34, 116);
		((Control)rT).Location = location;
		((Control)RT1).Name = "RT1";
		RichTextBox rT2 = RT1;
		size = new Size(1031, 395);
		((Control)rT2).Size = size;
		((Control)RT1).TabIndex = 34;
		RT1.Text = "";
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		size = new Size(1091, 531);
		((Form)this).ClientSize = size;
		((Control)this).Controls.Add((Control)(object)cmbTzMM);
		((Control)this).Controls.Add((Control)(object)cmbTzHH);
		((Control)this).Controls.Add((Control)(object)cmbTzPM);
		((Control)this).Controls.Add((Control)(object)RT1);
		((Control)this).Controls.Add((Control)(object)Button2);
		((Control)this).Controls.Add((Control)(object)Button1);
		((Control)this).Controls.Add((Control)(object)Label2);
		((Control)this).Controls.Add((Control)(object)cmbYearT);
		((Control)this).Controls.Add((Control)(object)cmbMonthT);
		((Control)this).Controls.Add((Control)(object)cmbDayT);
		((Control)this).Controls.Add((Control)(object)Label3);
		((Control)this).Controls.Add((Control)(object)cmbYearF);
		((Control)this).Controls.Add((Control)(object)cmbMonthF);
		((Control)this).Controls.Add((Control)(object)cmbDayF);
		((Control)this).Controls.Add((Control)(object)Label1);
		((Control)this).Name = "MoonTransit";
		((Form)this).Text = "MoonTransit";
		((Control)this).ResumeLayout(false);
		((Control)this).PerformLayout();
	}

	private void MoonTransit_Load(object sender, EventArgs e)
	{
		cmbDayF.Text = Conversions.ToString(DateAndTime.Today.Day);
		cmbMonthF.Text = Conversions.ToString(DateAndTime.Today.Month);
		cmbYearF.Text = Conversions.ToString(DateAndTime.Today.Year);
		cmbDayT.Text = Conversions.ToString(DateAndTime.Today.Day);
		cmbMonthT.Text = Conversions.ToString(DateAndTime.Today.Month);
		cmbYearT.Text = Conversions.ToString(DateAndTime.Today.Year);
	}

	private void showMoonTrans()
	{
		//IL_0e86: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e90: Expected O, but got Unknown
		//IL_0ec0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eca: Expected O, but got Unknown
		modGlobal.rashiNameTr[0] = "Aries ";
		modGlobal.rashiNameTr[1] = "Taurus ";
		modGlobal.rashiNameTr[2] = "Gemini ";
		modGlobal.rashiNameTr[3] = "Cancer ";
		modGlobal.rashiNameTr[4] = "Leo ";
		modGlobal.rashiNameTr[5] = "Virgo ";
		modGlobal.rashiNameTr[6] = "Libra ";
		modGlobal.rashiNameTr[7] = "Scorpio ";
		modGlobal.rashiNameTr[8] = "Sagittarius ";
		modGlobal.rashiNameTr[9] = "Capricorn ";
		modGlobal.rashiNameTr[10] = "Aquarius ";
		modGlobal.rashiNameTr[11] = "Pisces ";
		modGlobal.rashiNameTrSh[0] = "Mes";
		modGlobal.rashiNameTrSh[1] = "Ris";
		modGlobal.rashiNameTrSh[2] = "Mit";
		modGlobal.rashiNameTrSh[3] = "Kat";
		modGlobal.rashiNameTrSh[4] = "Sim";
		modGlobal.rashiNameTrSh[5] = "Kan";
		modGlobal.rashiNameTrSh[6] = "Thu";
		modGlobal.rashiNameTrSh[7] = "Vri";
		modGlobal.rashiNameTrSh[8] = "Dha";
		modGlobal.rashiNameTrSh[9] = "Mak";
		modGlobal.rashiNameTrSh[10] = "Kum";
		modGlobal.rashiNameTrSh[11] = "Mee";
		modGlobal.rashiLordNameTr[0] = "Mar";
		modGlobal.rashiLordNameTr[1] = "Ven";
		modGlobal.rashiLordNameTr[2] = "Mer";
		modGlobal.rashiLordNameTr[3] = "Moo";
		modGlobal.rashiLordNameTr[4] = "Sun";
		modGlobal.rashiLordNameTr[5] = "Mer";
		modGlobal.rashiLordNameTr[6] = "Ven";
		modGlobal.rashiLordNameTr[7] = "Mar";
		modGlobal.rashiLordNameTr[8] = "Jup";
		modGlobal.rashiLordNameTr[9] = "Sat";
		modGlobal.rashiLordNameTr[10] = "Sat";
		modGlobal.rashiLordNameTr[11] = "Jup";
		int[] array = new int[9] { 0, 1, 4, 2, 5, 3, 6, 10, 10 };
		modGlobal.planetName1Tr[0] = "Sun";
		modGlobal.planetName1Tr[1] = "Moo";
		modGlobal.planetName1Tr[2] = "Mar";
		modGlobal.planetName1Tr[3] = "Mer";
		modGlobal.planetName1Tr[4] = "Jup";
		modGlobal.planetName1Tr[5] = "Ven";
		modGlobal.planetName1Tr[6] = "Sat";
		modGlobal.planetName1Tr[7] = "Rah";
		modGlobal.planetName1Tr[8] = "Ket";
		modGlobal.planetName1Tr[9] = "Ura";
		modGlobal.planetName1Tr[10] = "Nep";
		modGlobal.planetName1Tr[11] = "For";
		modGlobal.planetName1TrR[0] = "Sun";
		modGlobal.planetName1TrR[1] = "Moo";
		modGlobal.planetName1TrR[2] = "Mar(R)";
		modGlobal.planetName1TrR[3] = "Mer(R)";
		modGlobal.planetName1TrR[4] = "Jup(R)";
		modGlobal.planetName1TrR[5] = "Ven(R)";
		modGlobal.planetName1TrR[6] = "Sat(R)";
		modGlobal.planetName1TrR[7] = "Rah";
		modGlobal.planetName1TrR[8] = "Ket";
		modGlobal.planetName1TrR[9] = "Urn(R)";
		modGlobal.planetName1TrR[10] = "Nep(R)";
		modGlobal.planetName1TrR[11] = "For";
		modGlobal.planetName2Tr[0] = "Ket";
		modGlobal.planetName2Tr[1] = "Ven";
		modGlobal.planetName2Tr[2] = "Sun";
		modGlobal.planetName2Tr[3] = "Moo";
		modGlobal.planetName2Tr[4] = "Mar";
		modGlobal.planetName2Tr[5] = "Rah";
		modGlobal.planetName2Tr[6] = "Jup";
		modGlobal.planetName2Tr[7] = "Sat";
		modGlobal.planetName2Tr[8] = "Mer";
		modGlobal.planetName2TrR[0] = "Ket";
		modGlobal.planetName2TrR[1] = "Ve®";
		modGlobal.planetName2TrR[2] = "Sun";
		modGlobal.planetName2TrR[3] = "Moo";
		modGlobal.planetName2TrR[4] = "Ma®";
		modGlobal.planetName2TrR[5] = "Rah";
		modGlobal.planetName2TrR[6] = "Gu®";
		modGlobal.planetName2TrR[7] = "Sa®";
		modGlobal.planetName2TrR[8] = "Me®";
		modGlobal.starName[0] = "Asvida / Aswini";
		modGlobal.starName[1] = "Berana / Bharani";
		modGlobal.starName[2] = "Kethi / Krithika";
		modGlobal.starName[3] = "Rehena / Rohini";
		modGlobal.starName[4] = "Muvasirasa / Mrigasira";
		modGlobal.starName[5] = "Ada / Arudhra";
		modGlobal.starName[6] = "Punavasa / Punarvasu";
		modGlobal.starName[7] = "Pusha / Pushyam";
		modGlobal.starName[8] = "Aslisa / Ashlesha";
		modGlobal.starName[9] = "Ma / Magha";
		modGlobal.starName[10] = "Puvapal / Purva Phalgu";
		modGlobal.starName[11] = "Uthrapal / Uttara Phalgu";
		modGlobal.starName[12] = "Hatha / Hasta";
		modGlobal.starName[13] = "Sitha / Chitra";
		modGlobal.starName[14] = "Sa / Swati";
		modGlobal.starName[15] = "Visa / Vishakha";
		modGlobal.starName[16] = "Anura / Anuradha";
		modGlobal.starName[17] = "Deta / Jyeshtha";
		modGlobal.starName[18] = "Mula / Moola";
		modGlobal.starName[19] = "Puvasala / Purva Ashad";
		modGlobal.starName[20] = "Uthrasala / Uttara Ashad";
		modGlobal.starName[21] = "Suvana / Shravan";
		modGlobal.starName[22] = "Denata / Dhanistha";
		modGlobal.starName[23] = "Siyavasa / Satabishak";
		modGlobal.starName[24] = "Puvaputupa / Purva Bhadra";
		modGlobal.starName[25] = "Uthraputupa / Uttara Bhadr";
		modGlobal.starName[26] = "Revathi / Revati";
		modGlobal.weekDayPlanetNameTr[0] = "Chandra";
		modGlobal.weekDayPlanetNameTr[1] = "Kuja";
		modGlobal.weekDayPlanetNameTr[2] = "Budha";
		modGlobal.weekDayPlanetNameTr[3] = "Guru";
		modGlobal.weekDayPlanetNameTr[4] = "Sukra";
		modGlobal.weekDayPlanetNameTr[5] = "Sani";
		modGlobal.weekDayPlanetNameTr[6] = "Ravi";
		modGlobal.marakaAdhipathiTr[0] = "Sukra, Sukra";
		modGlobal.marakaAdhipathiTr[1] = "Budha, Kuja";
		modGlobal.marakaAdhipathiTr[2] = "Chandra, Guru";
		modGlobal.marakaAdhipathiTr[3] = "Ravi, Sani";
		modGlobal.marakaAdhipathiTr[4] = "Budha, Sani";
		modGlobal.marakaAdhipathiTr[5] = "Sukra, Guru";
		modGlobal.marakaAdhipathiTr[6] = "Kuja, Kuja";
		modGlobal.marakaAdhipathiTr[7] = "Guru, Sani";
		modGlobal.marakaAdhipathiTr[8] = "Sani, Budha";
		modGlobal.marakaAdhipathiTr[9] = "Sani, Chandra";
		modGlobal.marakaAdhipathiTr[10] = "Guru, Ravi";
		modGlobal.marakaAdhipathiTr[11] = "Kuja, Budha";
		modGlobal.bhadhakaAdhipathiTr[0] = "Sani";
		modGlobal.bhadhakaAdhipathiTr[1] = "Sani";
		modGlobal.bhadhakaAdhipathiTr[2] = "Guru";
		modGlobal.bhadhakaAdhipathiTr[3] = "Sukra";
		modGlobal.bhadhakaAdhipathiTr[4] = "Kuja";
		modGlobal.bhadhakaAdhipathiTr[5] = "Guru";
		modGlobal.bhadhakaAdhipathiTr[6] = "Ravi";
		modGlobal.bhadhakaAdhipathiTr[7] = "Chandra";
		modGlobal.bhadhakaAdhipathiTr[8] = "Budha";
		modGlobal.bhadhakaAdhipathiTr[9] = "Kuja";
		modGlobal.bhadhakaAdhipathiTr[10] = "Sukra";
		modGlobal.bhadhakaAdhipathiTr[11] = "Budha";
		modGlobal.planet2Int[0] = 8;
		modGlobal.planet2Int[1] = 5;
		modGlobal.planet2Int[2] = 0;
		modGlobal.planet2Int[3] = 1;
		modGlobal.planet2Int[4] = 2;
		modGlobal.planet2Int[5] = 7;
		modGlobal.planet2Int[6] = 4;
		modGlobal.planet2Int[7] = 6;
		modGlobal.planet2Int[8] = 3;
		modGlobal.rashiLord1Int[0] = 2;
		modGlobal.rashiLord1Int[1] = 5;
		modGlobal.rashiLord1Int[2] = 3;
		modGlobal.rashiLord1Int[3] = 1;
		modGlobal.rashiLord1Int[4] = 0;
		modGlobal.rashiLord1Int[5] = 3;
		modGlobal.rashiLord1Int[6] = 5;
		modGlobal.rashiLord1Int[7] = 2;
		modGlobal.rashiLord1Int[8] = 4;
		modGlobal.rashiLord1Int[9] = 6;
		modGlobal.rashiLord1Int[10] = 6;
		modGlobal.rashiLord1Int[11] = 4;
		modGlobal.rashiLord2Int[0] = 4;
		modGlobal.rashiLord2Int[1] = 1;
		modGlobal.rashiLord2Int[2] = 8;
		modGlobal.rashiLord2Int[3] = 3;
		modGlobal.rashiLord2Int[4] = 2;
		modGlobal.rashiLord2Int[5] = 8;
		modGlobal.rashiLord2Int[6] = 1;
		modGlobal.rashiLord2Int[7] = 4;
		modGlobal.rashiLord2Int[8] = 6;
		modGlobal.rashiLord2Int[9] = 7;
		modGlobal.rashiLord2Int[10] = 7;
		modGlobal.rashiLord2Int[11] = 6;
		modGlobal.starLord1Int[0] = 8;
		modGlobal.starLord1Int[1] = 5;
		modGlobal.starLord1Int[2] = 0;
		modGlobal.starLord1Int[3] = 1;
		modGlobal.starLord1Int[4] = 2;
		modGlobal.starLord1Int[5] = 7;
		modGlobal.starLord1Int[6] = 4;
		modGlobal.starLord1Int[7] = 6;
		modGlobal.starLord1Int[8] = 3;
		modGlobal.weekDayInt[0] = 1;
		modGlobal.weekDayInt[1] = 2;
		modGlobal.weekDayInt[2] = 3;
		modGlobal.weekDayInt[3] = 4;
		modGlobal.weekDayInt[4] = 5;
		modGlobal.weekDayInt[5] = 6;
		modGlobal.weekDayInt[6] = 0;
		modGlobal.weeekDayPlanet1Int[0] = 1;
		modGlobal.weeekDayPlanet1Int[1] = 2;
		modGlobal.weeekDayPlanet1Int[2] = 3;
		modGlobal.weeekDayPlanet1Int[3] = 4;
		modGlobal.weeekDayPlanet1Int[4] = 5;
		modGlobal.weeekDayPlanet1Int[5] = 6;
		modGlobal.weeekDayPlanet1Int[6] = 0;
		modGlobal.weeekDayPlanet2Int[0] = 3;
		modGlobal.weeekDayPlanet2Int[1] = 4;
		modGlobal.weeekDayPlanet2Int[2] = 8;
		modGlobal.weeekDayPlanet2Int[3] = 6;
		modGlobal.weeekDayPlanet2Int[4] = 1;
		modGlobal.weeekDayPlanet2Int[5] = 7;
		modGlobal.weeekDayPlanet2Int[6] = 2;
		modGlobal.dasaYears[0] = 7.0;
		modGlobal.dasaYears[1] = 20.0;
		modGlobal.dasaYears[2] = 6.0;
		modGlobal.dasaYears[3] = 10.0;
		modGlobal.dasaYears[4] = 7.0;
		modGlobal.dasaYears[5] = 18.0;
		modGlobal.dasaYears[6] = 16.0;
		modGlobal.dasaYears[7] = 19.0;
		modGlobal.dasaYears[8] = 17.0;
		modGlobal.aspectPont[0] = 0f;
		modGlobal.aspectPont[1] = 180f;
		modGlobal.aspectPont[2] = 120f;
		modGlobal.aspectPont[3] = 150f;
		modGlobal.aspectPont[4] = 90f;
		modGlobal.aspectPont[5] = 60f;
		modGlobal.aspectPont[6] = 144f;
		modGlobal.aspectPont[7] = 135f;
		modGlobal.aspectPont[8] = 72f;
		modGlobal.aspectPont[9] = 45f;
		modGlobal.aspectPont[10] = 30f;
		modGlobal.aspectPont[11] = 18f;
		modGlobal.aspectPont[12] = 24f;
		modGlobal.aspectPont[13] = 36f;
		modGlobal.aspectPont[14] = 108f;
		modGlobal.aspectPont[15] = 54f;
		modGlobal.aspectPont[16] = 162f;
		modGlobal.aspectPont[17] = 126f;
		modGlobal.aspNature[0] = "¹";
		modGlobal.aspNature[1] = "ª";
		modGlobal.aspNature[2] = " ";
		modGlobal.aspNature[3] = "ª";
		modGlobal.aspNature[4] = "ª";
		modGlobal.aspNature[5] = " ";
		modGlobal.aspNature[6] = " ";
		modGlobal.aspNature[7] = "ª";
		modGlobal.aspNature[8] = " ";
		modGlobal.aspNature[9] = "ª";
		modGlobal.aspNature[10] = " ";
		modGlobal.aspNature[11] = " ";
		modGlobal.aspNature[12] = " ";
		modGlobal.aspNature[13] = " ";
		modGlobal.aspNature[14] = " ";
		modGlobal.aspNature[15] = " ";
		modGlobal.aspNature[16] = " ";
		modGlobal.aspNature[17] = " ";
		modGlobal.aspectName[0] = "Conjc";
		modGlobal.aspectName[1] = "Oppos";
		modGlobal.aspectName[2] = "Trine";
		modGlobal.aspectName[3] = "Quinc";
		modGlobal.aspectName[4] = "Squar";
		modGlobal.aspectName[5] = "Sexti";
		modGlobal.aspectName[6] = "Biqui";
		modGlobal.aspectName[7] = "Sesqu";
		modGlobal.aspectName[8] = "Quint";
		modGlobal.aspectName[9] = "S.Sqr";
		modGlobal.aspectName[10] = "S.Sex";
		modGlobal.aspectName[11] = "Vigin";
		modGlobal.aspectName[12] = "Q.Des";
		modGlobal.aspectName[13] = "D.S.Q";
		modGlobal.aspectName[14] = "Trede";
		modGlobal.aspectName[15] = "54Deg";
		modGlobal.aspectName[16] = "162De";
		modGlobal.aspectName[17] = "126De";
		modGlobal.arToRom[0] = "I    ";
		modGlobal.arToRom[1] = "II   ";
		modGlobal.arToRom[2] = "III  ";
		modGlobal.arToRom[3] = "IV   ";
		modGlobal.arToRom[4] = "V    ";
		modGlobal.arToRom[5] = "VI   ";
		modGlobal.arToRom[6] = "VII  ";
		modGlobal.arToRom[7] = "VIII ";
		modGlobal.arToRom[8] = "IX   ";
		modGlobal.arToRom[9] = "X    ";
		modGlobal.arToRom[10] = "XI   ";
		modGlobal.arToRom[11] = "XII  ";
		string[] array2 = new string[9] { "Sun", "Moo", "Mar", "Mer", "Jup", "Ven", "San", "Rah", "Ket" };
		int num = Conversions.ToInteger(cmbDayF.Text);
		int num2 = Conversions.ToInteger(cmbMonthF.Text);
		int num3 = Conversions.ToInteger(cmbYearF.Text);
		DateTime dateTime = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
		int num4 = 5;
		int num5 = 30;
		int num6 = 0;
		double ihour = (double)num4 + (double)num5 / 60.0 + (double)num6 / 3600.0;
		double num7 = Module1.swe_julday(num3, num2, num, ihour, 1);
		double[] array3 = new double[6];
		string serr = "";
		double num8 = 0.0;
		int num9 = 0;
		RT1.Font = new Font("COURIER NEW", 9f, (FontStyle)0);
		string[] array4 = new string[41];
		string[] array5 = new string[41];
		string[] array6 = new string[41];
		int num10 = 0;
		checked
		{
			int num20;
			int num16;
			do
			{
				RT1.Font = new Font("cOURIER NEW", 9f, (FontStyle)0);
				RichTextBox rT = RT1;
				rT.Text += "\tPANCHANGA CALCULATION (Moons Position)\t\t\t\tPANCHANGA CALCULATION (All Planets)\r\n\r\n";
				rT = RT1;
				rT.Text += "-----------------------------------------------------------\t----------------------------------------------------------------------\r\n";
				rT = RT1;
				rT.Text += "Deg\t\tH\tSGN\tSGL\tSTL\tSBL\tTime\t\tPlanets\tDeg\t\tH\tSGN\tSGL\tSTL\tSBL\tTime\r\n";
				rT = RT1;
				rT.Text += "-----------------------------------------------------------\t----------------------------------------------------------------------\r\n";
				DateTime dateTime2 = Conversions.ToDate(Conversions.ToString(num) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num3));
				double num11 = ModFunc.KB_Ayanamsa(num7);
				ihour = 0.0 + (double)num6 / 3600.0;
				num7 = Module1.swe_julday(num3, num2, num + num10, ihour, 1);
				long num12 = Module1.swe_calc_ut(num7, 1, 320, ref array3[0], ref serr);
				double posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array3[0] - num11) + num8);
				string text = kp_PlanetName(kp_PID2N(kp_SubLord(posVal, isSubSub: false)), 0.0);
				int num13 = 0;
				int num17;
				do
				{
					int num14 = 0;
					int num15;
					do
					{
						ihour = (double)num13 + (double)num14 / 60.0 + (double)num6 / 3600.0;
						num7 = Module1.swe_julday(num3, num2, num + num10, ihour, 1);
						num12 = Module1.swe_calc_ut(num7, 1, 320, ref array3[0], ref serr);
						posVal = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(array3[0] - num11) + num8);
						if (Operators.CompareString(text, kp_PlanetName(kp_PID2N(kp_SubLord(posVal, isSubSub: false)), 0.0), false) != 0)
						{
							array4[num9] = ModHpFunc.hp_FormalDegSh(posVal) + "\t" + Conversions.ToString((int)Math.Round(posVal / 30.0)) + "\t" + modGlobal.rashiNameTrSh[ModFunc.kp_RashiInt(posVal)] + "\t" + kp_PlanetName(ModFunc.kp_RashiLordInt(posVal, isDasa: false), 0.0) + "\t" + kp_PlanetName(kp_StarLordInt(posVal, isDasa: false), 0.0) + "\t" + kp_PlanetName(kp_PID2N(kp_SubLord(posVal, isSubSub: false)), 0.0) + "\t" + ModHpFunc.hp_FormalDegSh(ihour + 5.5);
							num9++;
						}
						text = kp_PlanetName(kp_PID2N(kp_SubLord(posVal, isSubSub: false)), 0.0);
						num14++;
						num15 = num14;
						num16 = 60;
					}
					while (num15 <= num16);
					num13++;
					num17 = num13;
					num16 = 24;
				}
				while (num17 <= num16);
				int num18 = 0;
				int num19;
				do
				{
					if (num18 >= num9)
					{
						rT = RT1;
						rT.Text = rT.Text + array4[num18] + "\r\n";
					}
					else
					{
						rT = RT1;
						rT.Text = rT.Text + array4[num18] + "\t" + array6[num18];
					}
					num18++;
					num19 = num18;
					num16 = 40;
				}
				while (num19 <= num16);
				num10++;
				num20 = num10;
				num16 = 9;
			}
			while (num20 <= num16);
		}
	}

	private void Button1_Click(object sender, EventArgs e)
	{
		showMoonTrans();
	}

	public int kp_SubLord(double posVal, bool isSubSub)
	{
		double[] array = new double[28];
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			array[b] = 360.0 * ((double)(int)b / 27.0);
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 27;
			}
		}
		while ((uint)num <= (uint)b2);
		byte b3 = 0;
		checked
		{
			double num2 = default(double);
			byte num3;
			do
			{
				if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
				{
					num2 = array[b3];
					break;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
			while (unchecked((uint)num3 <= (uint)b2));
			int num4 = kp_StarLordInt(posVal, isDasa: true);
			double[] array2 = new double[9];
			int[] array3 = new int[9];
			byte b4 = 0;
			byte num5;
			do
			{
				array2[b4] = 13.3333333333333 * (modGlobal.dasaYears[hp_Rnd0To8v(num4 + b4)] / 120.0);
				b4 = (byte)unchecked((uint)(b4 + 1));
				num5 = b4;
				b2 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			byte b5 = 0;
			byte num6;
			do
			{
				array3[b5] = hp_Rnd0To8v(num4 + b5);
				b5 = (byte)unchecked((uint)(b5 + 1));
				num6 = b5;
				b2 = 8;
			}
			while (unchecked((uint)num6 <= (uint)b2));
			double[] array4 = new double[10] { num2, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
			byte b6 = 0;
			byte num7;
			do
			{
				array4[b6 + 1] = array4[b6] + array2[b6];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num7 = b6;
				b2 = 8;
			}
			while (unchecked((uint)num7 <= (uint)b2));
			byte b7 = 0;
			double num8 = default(double);
			double num9 = default(double);
			int num10 = default(int);
			byte num11;
			do
			{
				if ((array4[b7] <= posVal) & (posVal < array4[b7 + 1]))
				{
					num8 = array4[b7];
					num9 = array4[b7 + 1] - array4[b7];
					num10 = array3[b7];
					break;
				}
				b7 = (byte)unchecked((uint)(b7 + 1));
				num11 = b7;
				b2 = 8;
			}
			while (unchecked((uint)num11 <= (uint)b2));
			double[] array5 = new double[9];
			int[] array6 = new int[9];
			byte b8 = 0;
			byte num12;
			do
			{
				array5[b8] = num9 * (modGlobal.dasaYears[hp_Rnd0To8v(num10 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num12 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num12 <= (uint)b2));
			byte b9 = 0;
			byte num13;
			do
			{
				array6[b9] = hp_Rnd0To8v(num10 + b9);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num13 = b9;
				b2 = 8;
			}
			while (unchecked((uint)num13 <= (uint)b2));
			double[] array7 = new double[10] { num8, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
			byte b10 = 0;
			byte num14;
			do
			{
				array7[b10 + 1] = array7[b10] + array5[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num14 = b10;
				b2 = 8;
			}
			while (unchecked((uint)num14 <= (uint)b2));
			int num15 = 0;
			int result = default(int);
			int num18;
			int num19;
			do
			{
				if ((array7[num15] <= posVal) & (posVal < array7[num15 + 1]))
				{
					double num16 = array7[num15];
					double num17 = array7[num15 + 1] - array7[num15];
					result = array6[num15];
					break;
				}
				num15++;
				num18 = num15;
				num19 = 8;
			}
			while (num18 <= num19);
			if (!isSubSub)
			{
				return num10;
			}
			return result;
		}
	}

	public int kp_PID2N(int plntIntDas)
	{
		int result = default(int);
		if (plntIntDas == 0)
		{
			result = 8;
		}
		if (plntIntDas == 1)
		{
			result = 5;
		}
		if (plntIntDas == 2)
		{
			result = 0;
		}
		if (plntIntDas == 3)
		{
			result = 1;
		}
		if (plntIntDas == 4)
		{
			result = 2;
		}
		if (plntIntDas == 5)
		{
			result = 7;
		}
		if (plntIntDas == 6)
		{
			result = 4;
		}
		if (plntIntDas == 7)
		{
			result = 6;
		}
		if (plntIntDas == 8)
		{
			result = 3;
		}
		return result;
	}

	public string kp_PlanetName(int planetInt, double speedVal)
	{
		string result = null;
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			if (planetInt == b && speedVal >= 0.0)
			{
				result = modGlobal.planetName1Tr[b];
				break;
			}
			if (planetInt == b && speedVal < 0.0)
			{
				result = modGlobal.planetName1TrR[b];
				break;
			}
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
		}
		while ((uint)num <= (uint)b2);
		return result;
	}

	public int hp_Rnd0To8v(int inputVal)
	{
		int result = inputVal % 9;
		if (inputVal == 0)
		{
			return 0;
		}
		return result;
	}

	public int kp_StarLordInt(double posVal, bool isDasa)
	{
		double[] array = new double[28];
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			array[b] = 360.0 * ((double)(int)b / 27.0);
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 27;
			}
		}
		while ((uint)num <= (uint)b2);
		if (!isDasa)
		{
			byte b3 = 0;
			byte num2;
			do
			{
				checked
				{
					if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
					{
						return modGlobal.starLord1Int[hp_Rnd0To8v(b3)];
					}
					b3 = (byte)unchecked((uint)(b3 + 1));
					num2 = b3;
					b2 = 26;
				}
			}
			while ((uint)num2 <= (uint)b2);
		}
		else
		{
			byte b3 = 0;
			byte num3;
			do
			{
				checked
				{
					if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
					{
						return hp_Rnd0To8v(b3);
					}
					b3 = (byte)unchecked((uint)(b3 + 1));
					num3 = b3;
					b2 = 26;
				}
			}
			while ((uint)num3 <= (uint)b2);
		}
		int result = default(int);
		return result;
	}
}
