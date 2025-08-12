using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[DesignerGenerated]
public class frmLagnaDasaNew_TransitSoochma : Form
{
	private static List<WeakReference> __ENCList = new List<WeakReference>();

	private IContainer components;

	public double JDSooStart;

	public double JDSooEnd;

	public string JDSooDasaStart;

	public string JDSooDasaEnd;

	[DebuggerNonUserCode]
	public frmLagnaDasaNew_TransitSoochma()
	{
		((Form)this).Load += frmLagnaTransitSoochma_Load;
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
		((Control)this).SuspendLayout();
		SizeF autoScaleDimensions = new SizeF(6f, 13f);
		((ContainerControl)this).AutoScaleDimensions = autoScaleDimensions;
		((ContainerControl)this).AutoScaleMode = (AutoScaleMode)1;
		Size clientSize = new Size(744, 570);
		((Form)this).ClientSize = clientSize;
		((Control)this).Name = "frmLagnaDasaNew_TransitSoochma";
		((Form)this).Text = "frmLagnaDasaNew_TransitSoochma";
		((Control)this).ResumeLayout(false);
	}

	private void frmLagnaTransitSoochma_Load(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0237: Expected O, but got Unknown
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Expected O, but got Unknown
		FlowLayoutPanel val = new FlowLayoutPanel();
		((ScrollableControl)val).AutoScroll = true;
		val.FlowDirection = (FlowDirection)0;
		((Panel)val).AutoSize = true;
		((Control)val).Dock = (DockStyle)5;
		((Panel)val).AutoSizeMode = (AutoSizeMode)0;
		Size size = new Size(1245, 30);
		((Control)val).Size = size;
		int rowIndex = MyProject.Forms.FrmLagna_dasa_Change.DataGridView10.CurrentCell.RowIndex;
		double num = JDSooStart + 11.0 / 48.0;
		string[] array = JDSooDasaStart.ToString().Split(new char[1] { '.' });
		string[] array2 = JDSooDasaEnd.ToString().Split(new char[1] { '.' });
		int num2 = Conversions.ToInteger(array[0]);
		int num3 = Conversions.ToInteger(array[1]);
		string[] array3 = array[2].Split(new char[1] { ' ' });
		int num4 = Conversions.ToInteger(array3[0]);
		int day = Conversions.ToInteger(array2[0]);
		int month = Conversions.ToInteger(array2[1]);
		string[] array4 = array2[2].Split(new char[1] { ' ' });
		int year = Conversions.ToInteger(array4[0]);
		double num5 = JDSooEnd - JDSooStart;
		DateTime dateTime = new DateTime(num4, num3, num2);
		DateTime dateTime2 = new DateTime(year, month, day);
		checked
		{
			int num6 = (int)DateAndTime.DateDiff((DateInterval)4, dateTime, dateTime2, (FirstDayOfWeek)1, (FirstWeekOfYear)1);
			double num7 = num5 / (double)num6;
			double num8 = Module1.swe_julday(num4, num3, num2, 0.0, 1);
			int num9 = num6;
			int num10 = 0;
			long num13 = default(long);
			long num14 = default(long);
			long num15 = default(long);
			double ihour = default(double);
			Padding padding = default(Padding);
			while (true)
			{
				int num11 = num10;
				int num12 = num9;
				if (num11 > num12)
				{
					break;
				}
				double tjd = num;
				int iYear = (int)num13;
				int iMonth = (int)num14;
				int iDay = (int)num15;
				Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
				num15 = iDay;
				num14 = iMonth;
				num13 = iYear;
				double num16 = Math.Abs(ihour);
				int sHH = (int)Math.Round(Conversion.Int(num16));
				double num17 = num16 - Conversion.Int(num16);
				int sMM = (int)Math.Round(Conversion.Int(num17 * 60.0));
				double num18 = num17 * 60.0 - Conversion.Int(num17 * 60.0);
				double a = num18 * 60.0;
				Label val2 = new Label();
				val2.AutoSize = true;
				((Padding)(ref padding))._002Ector(10, 5, 5, 10);
				((Control)val2).Padding = padding;
				val2.Text = "Dasa Date - Moon " + ModFunc.kp_RevJday(num8 + (double)num10) + "\r\nSoochama Time - Lagna " + ModFunc.kp_RevJdayWithTime(num);
				((Control)val2).Font = new Font("Arial", 10f, (FontStyle)1);
				((Control)val).Controls.Add((Control)(object)val2);
				DataGridView val3 = new DataGridView();
				Dgv_ColumnAssign(val3, 9f);
				if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
				{
					modGlobal.assignGlobal_SMtamil();
				}
				else
				{
					modGlobal.assignGlobal();
				}
				ChartCalculator chartCalculator = new ChartCalculator();
				chartCalculator.SetLon(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonDeg.Text), Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonMin.Text), Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLonSec.Text), MyProject.Forms.frmClientInput.TxtLonEW.Text);
				chartCalculator.SetLat(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatDeg.Text), Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatMin.Text), Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtLatSec.Text), MyProject.Forms.frmClientInput.TxtLatNS.Text);
				chartCalculator.SetGMT(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTzHH.Text), Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTzMM.Text), MyProject.Forms.frmClientInput.TxtTzPM.Text);
				chartCalculator.SetTC(Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTcHH.Text), Conversions.ToInteger(MyProject.Forms.frmClientInput.TxtTcMM.Text), MyProject.Forms.frmClientInput.TxtTcPM.Text);
				chartCalculator.SetDate((int)num15, (int)num14, (int)num13);
				chartCalculator.SetTime(sHH, sMM, (int)Math.Round(a));
				chartCalculator.A01_calcKPNatal();
				chartCalculator.A97_printRTF_eng(val3);
				((Control)val).Controls.Add((Control)(object)val3);
				num += num7;
				num10++;
			}
			((Control)this).Controls.Add((Control)(object)val);
		}
	}

	private void Dgv_ColumnAssign(DataGridView dgv, float font_size)
	{
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected O, but got Unknown
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected O, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Expected O, but got Unknown
		//IL_026a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0274: Expected O, but got Unknown
		dgv.Columns.Add("0", "Coulumn Heading Text");
		dgv.Columns.Add("1", "Coulumn Heading Text");
		dgv.Columns.Add("2", "Coulumn Heading Text");
		dgv.Columns.Add("3", "Coulumn Heading Text");
		dgv.Columns.Add("4", "Coulumn Heading Text");
		dgv.Columns.Add("5", "Coulumn Heading Text");
		dgv.Columns.Add("6", "Coulumn Heading Text");
		dgv.Columns.Add("7", "Coulumn Heading Text");
		dgv.Columns.Add("8", "Coulumn Heading Text");
		dgv.Columns.Add("9", "Coulumn Heading Text");
		dgv.Columns.Add("10", "Coulumn Heading Text");
		dgv.Columns.Add("11", "Coulumn Heading Text");
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
			DataGridView val = dgv;
			val.ColumnHeadersDefaultCellStyle.Font = new Font("SM-TAMIL-17", font_size, (FontStyle)0);
			val.Columns[0].HeaderText = "gh";
			val.Columns[1].HeaderText = "tPL";
			val.Columns[2].HeaderText = "jrh";
			val.Columns[3].HeaderText = "Gj;";
			val.Columns[4].HeaderText = "me;";
			val.Columns[5].HeaderText = "me;";
			val.Columns[6].HeaderText = "gh.f.tp";
			val.Columns[7].HeaderText = "fpuf";
			val.Columns[8].HeaderText = ",U";
			val.Columns[9].HeaderText = "tPL";
			val.Columns[10].HeaderText = "el;";
			val.Columns[11].HeaderText = "cg";
			val = null;
			dgv.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size, (FontStyle)0);
		}
		else
		{
			DataGridView val2 = dgv;
			val2.ColumnHeadersDefaultCellStyle.Font = new Font("bookman Old style", 9f, (FontStyle)0);
			val2.Columns[0].HeaderText = "CS";
			val2.Columns[1].HeaderText = "Sgl";
			val2.Columns[2].HeaderText = "Das";
			val2.Columns[3].HeaderText = "Bhu";
			val2.Columns[4].HeaderText = "Ant";
			val2.Columns[5].HeaderText = "Pa";
			val2.Columns[6].HeaderText = "D.M.S";
			val2.Columns[7].HeaderText = "Plan";
			val2.Columns[8].HeaderText = "Oc";
			val2.Columns[9].HeaderText = "Sgl";
			val2.Columns[10].HeaderText = "Stl";
			val2.Columns[11].HeaderText = "Sbl";
			val2.Columns[12].HeaderText = "Ssl";
			val2 = null;
			dgv.RowTemplate.DefaultCellStyle.Font = new Font(modGlobal.fontname, font_size, (FontStyle)0);
		}
		DataGridView val3 = dgv;
		DataGridView obj = val3;
		Size size = new Size(601, 459);
		((Control)obj).Size = size;
		val3 = null;
		dgv.RowHeadersVisible = false;
		dgv.RowTemplate.Height = 17;
		dgv.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)16;
		dgv.AutoSizeColumnsMode = (DataGridViewAutoSizeColumnsMode)10;
	}
}
