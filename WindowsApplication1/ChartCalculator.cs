using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

public class ChartCalculator
{
	private double julDateLocal;

	public double[] hCusp;

	public double[] hcus;

	public double[] hcuspi;

	private double[] hcuspii;

	public double[] pPos;

	public double[] isRe;

	private int[] incHouse;

	public double kpAyan;

	private double rsReTime;

	private int stdWeekDay;

	private int trdWeekDay;

	private double[] pPost;

	private double[] pPost1;

	private double[] irdt;

	private long plntFlg;

	private string Apppath;

	private int rotVal;

	public bool isHorary;

	public int sNo249Hor;

	public bool isGeo;

	private int tCorrHrs;

	private int tCorrMin;

	private string tCorrPM;

	private int gmtDiffHrs;

	private int gmtDiffMin;

	private string gmtDiffPM;

	public bool isTru;

	private double lonVal;

	private int lonDeg;

	private int lonMin;

	private int lonsec;

	private string lonEW;

	private double latVal;

	private int latDeg;

	private int latMin;

	private int latsec;

	private string latNS;

	private int bDay;

	private int bMonth;

	private int bYear;

	private int bHrs;

	private int bMin;

	private int bSec;

	public double lBor;

	public int[] mDasL;

	public int[,] bDasL;

	public int[,,] aDasL;

	public int[,,,] sDasL;

	public double[] mDas;

	public double[,] bDas;

	public double[,,] aDas;

	public double[,,,] sDas;

	public ChartCalculator()
	{
		hCusp = new double[13];
		hcus = new double[12];
		hcuspi = new double[13];
		hcuspii = new double[13];
		pPos = new double[12];
		isRe = new double[12];
		incHouse = new int[12];
		pPost = new double[24];
		pPost1 = new double[24];
		irdt = new double[24];
		plntFlg = 256L;
		Apppath = ((ApplicationBase)MyProject.Application).Info.DirectoryPath;
		mDasL = new int[9];
		bDasL = new int[9, 9];
		aDasL = new int[9, 9, 9];
		sDasL = new int[9, 9, 9, 9];
		mDas = new double[9];
		bDas = new double[9, 9];
		aDas = new double[9, 9, 9];
		sDas = new double[9, 9, 9, 9];
	}

	public void SetLat(int slatDeg, int slatMin, int slatsec, string slatNS)
	{
		latDeg = slatDeg;
		latMin = slatMin;
		latsec = slatsec;
		latNS = slatNS;
	}

	public void SetGMT(int sgmtDiffDeg, int sgmtDiffMin, string sgmtDiffPM)
	{
		gmtDiffHrs = sgmtDiffDeg;
		gmtDiffMin = sgmtDiffMin;
		gmtDiffPM = sgmtDiffPM;
	}

	public void SetLon(int slonDeg, int slonMin, int slonsec, string slonEW)
	{
		lonDeg = slonDeg;
		lonMin = slonMin;
		lonsec = slonsec;
		lonEW = slonEW;
	}

	public void SetTC(int stCorrHrs, int stCorrMin, string sCorrPM)
	{
		tCorrHrs = stCorrHrs;
		tCorrMin = stCorrMin;
		tCorrPM = sCorrPM;
	}

	public void SetDate(int sDay, int sMonth, int sYear)
	{
		bDay = sDay;
		bMonth = sMonth;
		bYear = sYear;
	}

	public void SetTime(int sHH, int sMM, int sSS)
	{
		bHrs = sHH;
		bMin = sMM;
		bSec = sSS;
	}

	public void A01_calcKPNatal()
	{
		isGeo = true;
		if (isGeo)
		{
			string text = " (G.Cent)";
		}
		else
		{
			string text = " (G.grap)";
		}
		double num = (double)bHrs + (double)bMin / 60.0 + (double)bSec / 3600.0;
		double num2 = (double)tCorrHrs + (double)tCorrMin / 60.0;
		if (Operators.CompareString(tCorrPM, "-", false) == 0)
		{
			num2 *= -1.0;
		}
		double num3 = (double)gmtDiffHrs + (double)gmtDiffMin / 60.0;
		if (Operators.CompareString(gmtDiffPM, "-", false) == 0)
		{
			num3 *= -1.0;
		}
		latVal = (double)latDeg + (double)latMin / 60.0 + (double)latsec / 3600.0;
		if (isGeo)
		{
			latVal = ModFunc.kp_GeoCorr(latVal);
		}
		if (Operators.CompareString(Strings.UCase(latNS), "S", false) == 0)
		{
			latVal *= -1.0;
		}
		lonVal = (double)lonDeg + (double)lonMin / 60.0 + (double)lonsec / 3600.0;
		if (Operators.CompareString(Strings.UCase(lonEW), "W", false) == 0)
		{
			lonVal *= -1.0;
		}
		double num4 = lonVal / 15.0;
		string path = Apppath + "\\Eph";
		Module1.swe_set_ephe_path(ref path);
		double num5 = Module1.swe_julday(bYear, bMonth, bDay, num, 1);
		double num6 = num5 - num3 / 24.0 + num2 / 24.0;
		double num7 = num5 - num3 / 24.0 + num2 / 24.0;
		julDateLocal = num5;
		double num8 = (kpAyan = ModFunc.KB_Ayanamsa(num7));
		double[] array = new double[13];
		double[] array2 = new double[12];
		double[] array3 = new double[10];
		checked
		{
			byte b2;
			if (!isHorary)
			{
				long num9 = Module1.swe_houses(num6, latVal, lonVal, 80, ref array[0], ref array3[0]);
			}
			else
			{
				double firstCusNir = ModFunc.kp_Sub249Hor(sNo249Hor);
				double[] array4 = kp_Horar(num6, firstCusNir, latVal, num8);
				byte b = 0;
				byte num10;
				do
				{
					array[b] = array4[b];
					b = (byte)unchecked((uint)(b + 1));
					num10 = b;
					b2 = 12;
				}
				while (unchecked((uint)num10 <= (uint)b2));
			}
			byte b3 = 0;
			byte num11;
			do
			{
				hcuspii[b3] = array[b3 + 1];
				array2[b3] = ModHpFunc.hp_Rnd0To360v(array[b3 + 1] - num8);
				b3 = (byte)unchecked((uint)(b3 + 1));
				num11 = b3;
				b2 = 11;
			}
			while (unchecked((uint)num11 <= (uint)b2));
			double[] array5 = new double[12];
			byte b4 = 0;
			byte num12;
			do
			{
				array5[b4] = array2[ModHpFunc.hp_Rnd0To11v(b4 + rotVal)];
				b4 = (byte)unchecked((uint)(b4 + 1));
				num12 = b4;
				b2 = 11;
			}
			while (unchecked((uint)num12 <= (uint)b2));
			byte b5 = 0;
			byte num13;
			do
			{
				hcuspi[b5 + 1] = array5[b5];
				hCusp[b5 + 1] = array5[b5];
				b5 = (byte)unchecked((uint)(b5 + 1));
				num13 = b5;
				b2 = 11;
			}
			while (unchecked((uint)num13 <= (uint)b2));
			byte b6 = 0;
			byte num14;
			do
			{
				hcus[b6] = array5[b6];
				b6 = (byte)unchecked((uint)(b6 + 1));
				num14 = b6;
				b2 = 11;
			}
			while (unchecked((uint)num14 <= (uint)b2));
			double[] array6 = new double[12];
			double[] array7 = new double[12];
			double[] array8 = new double[6];
			string serr = Conversions.ToString(0);
			long num15 = Module1.swe_calc_ut(num7, 0, (int)plntFlg, ref array8[0], ref serr);
			array6[0] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[0] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 1, (int)plntFlg, ref array8[0], ref serr);
			array6[1] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[1] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 4, (int)plntFlg, ref array8[0], ref serr);
			array6[2] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[2] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 2, (int)plntFlg, ref array8[0], ref serr);
			array6[3] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[3] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 5, (int)plntFlg, ref array8[0], ref serr);
			array6[4] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[4] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 3, (int)plntFlg, ref array8[0], ref serr);
			array6[5] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[5] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 6, (int)plntFlg, ref array8[0], ref serr);
			array6[6] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[6] = array8[3];
			if (!isTru)
			{
				num15 = Module1.swe_calc_ut(num7, 10, (int)plntFlg, ref array8[0], ref serr);
				array6[7] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
				array7[7] = array8[3] * -1.0;
			}
			else
			{
				num15 = Module1.swe_calc_ut(num7, 11, (int)plntFlg, ref array8[0], ref serr);
				array6[7] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
				array7[7] = array8[3] * -1.0;
			}
			array6[8] = array6[7] + 180.0;
			if (array6[8] >= 360.0)
			{
				array6[8] -= 360.0;
			}
			array7[8] = 10.0;
			num15 = Module1.swe_calc_ut(num7, 7, (int)plntFlg, ref array8[0], ref serr);
			array6[9] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[9] = array8[3];
			num15 = Module1.swe_calc_ut(num7, 8, (int)plntFlg, ref array8[0], ref serr);
			array6[10] = ModHpFunc.hp_Rnd0To360v(array8[0] - num8);
			array7[10] = array8[3];
			array6[11] = array2[0] + array6[1] - array6[0];
			if (array6[11] < 0.0)
			{
				array6[11] += 360.0;
			}
			if (array6[11] >= 360.0)
			{
				array6[11] -= 360.0;
			}
			array7[11] = 10.0;
			byte b7 = 0;
			byte num16;
			do
			{
				pPos[b7] = array6[b7];
				b7 = (byte)unchecked((uint)(b7 + 1));
				num16 = b7;
				b2 = 11;
			}
			while (unchecked((uint)num16 <= (uint)b2));
			byte b8 = 0;
			byte num17;
			do
			{
				isRe[b8] = array7[b8];
				b8 = (byte)unchecked((uint)(b8 + 1));
				num17 = b8;
				b2 = 11;
			}
			while (unchecked((uint)num17 <= (uint)b2));
			int[] array9 = new int[12];
			byte b9 = 0;
			byte num18;
			do
			{
				array9[b9] = kp_IncludedHouse(array6[b9]);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num18 = b9;
				b2 = 11;
			}
			while (unchecked((uint)num18 <= (uint)b2));
			byte b10 = 0;
			byte num19;
			do
			{
				incHouse[b10] = array9[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num19 = b10;
				b2 = 11;
			}
			while (unchecked((uint)num19 <= (uint)b2));
			double[] array10 = new double[3] { lonVal, latVal, 0.0 };
			double[] array11 = new double[3];
			string serr2 = Conversions.ToString(0);
			path = null;
			long num20 = Module1.swe_rise_trans(num6, 0, ref path, 0, 1, ref array10[0], 0.0, 0.0, ref array11[0], ref serr2);
			double tjd = array11[0] + num3 / 24.0 - num2 / 24.0;
			long num21 = default(long);
			int iYear = (int)num21;
			long num22 = default(long);
			int iMonth = (int)num22;
			long num23 = default(long);
			int iDay = (int)num23;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num23 = iDay;
			num22 = iMonth;
			num21 = iYear;
			rsReTime = ihour;
			int num24 = Module1.swe_day_of_week(num5);
			stdWeekDay = num24;
			int num25 = ((!(ihour <= num)) ? Module1.swe_day_of_week(num5 - 1.0) : Module1.swe_day_of_week(num5));
			trdWeekDay = num25;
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

	private double[] kp_Horar(double jDay, double firstCusNir, double curLat, double kpAyanHor)
	{
		double[] array = new double[6];
		string serr = "";
		long num = Module1.swe_calc_ut(jDay, -1, 0, ref array[0], ref serr);
		double num2 = ModHpFunc.hp_Rnd0To360v(firstCusNir + kpAyanHor);
		num2 += 1E-09;
		if (num2 < 1E-09)
		{
			num2 += 1E-09;
		}
		double[] array2 = new double[11];
		double[] array3 = new double[13];
		double[] array4 = new double[361];
		int num3 = 0;
		checked
		{
			int num5;
			int num6;
			do
			{
				long num4 = Module1.swe_houses_armc(num3, curLat, array[0], 80, ref array3[0], ref array2[0]);
				array4[num3] = array3[1];
				num3++;
				num5 = num3;
				num6 = 359;
			}
			while (num5 <= num6);
			array4[360] = array4[0];
			int num7 = 269;
			int num8 = 0;
			int num9;
			do
			{
				if ((array4[num8] <= num2) & (array4[num8 + 1] > num2))
				{
					num7 = num8;
				}
				num8++;
				num9 = num8;
				num6 = 269;
			}
			while (num9 <= num6);
			int num10 = 270;
			int num11;
			do
			{
				if ((array4[num10] <= num2) & (array4[num10 + 1] > num2))
				{
					num7 = num10;
				}
				num10++;
				num11 = num10;
				num6 = 359;
			}
			while (num11 <= num6);
			double[] array5 = new double[1001];
			double[] array6 = new double[1001];
			double num16 = default(double);
			double armc = default(double);
			if (num7 != 269)
			{
				double[] array7 = new double[11];
				double[] array8 = new double[13];
				int num12 = 0;
				int num14;
				do
				{
					long num13 = Module1.swe_houses_armc((double)num7 + 1.0 * ((double)num12 / 1000.0), curLat, array[0], 80, ref array8[0], ref array7[0]);
					array5[num12] = array8[1];
					num12++;
					num14 = num12;
					num6 = 1000;
				}
				while (num14 <= num6);
				int num15 = 0;
				int num17;
				do
				{
					if ((array5[num15] <= num2) & (array5[num15 + 1] > num2))
					{
						num16 = (double)num7 + 1.0 * ((double)num15 / 1000.0);
					}
					num15++;
					num17 = num15;
					num6 = 999;
				}
				while (num17 <= num6);
				double[] array9 = new double[11];
				double[] array10 = new double[13];
				int num18 = 0;
				int num20;
				do
				{
					long num19 = Module1.swe_houses_armc(num16 + 0.001 * ((double)num18 / 1000.0), curLat, array[0], 80, ref array10[0], ref array9[0]);
					array6[num18] = array10[1];
					num18++;
					num20 = num18;
					num6 = 1000;
				}
				while (num20 <= num6);
				int num21 = 0;
				int num22;
				do
				{
					if ((array6[num21] <= num2) & (array6[num21 + 1] > num2))
					{
						armc = num16 + 0.001 * ((double)(num21 + 1) / 1000.0);
					}
					num21++;
					num22 = num21;
					num6 = 999;
				}
				while (num22 <= num6);
			}
			if (num7 == 269)
			{
				double[] array11 = new double[11];
				double[] array12 = new double[13];
				int num23 = 0;
				int num25;
				do
				{
					long num24 = Module1.swe_houses_armc((double)num7 + 1.0 * ((double)num23 / 1000.0), curLat, array[0], 80, ref array12[0], ref array11[0]);
					array5[num23] = array12[1];
					num23++;
					num25 = num23;
					num6 = 1000;
				}
				while (num25 <= num6);
				int num26 = 0;
				int num27;
				do
				{
					if ((array5[num26] <= num2) & (array5[num26 + 1] > num2))
					{
						num16 = (double)num7 + 1.0 * ((double)num26 / 1000.0);
					}
					num26++;
					num27 = num26;
					num6 = 999;
				}
				while (num27 <= num6);
				double[] array13 = new double[11];
				double[] array14 = new double[13];
				int num28 = 0;
				int num30;
				do
				{
					long num29 = Module1.swe_houses_armc(num16 + 0.001 * ((double)num28 / 1000.0), curLat, array[0], 80, ref array14[0], ref array13[0]);
					array6[num28] = array14[1];
					num28++;
					num30 = num28;
					num6 = 1000;
				}
				while (num30 <= num6);
				int num31 = 0;
				int num32;
				do
				{
					if ((array6[num31] <= num2) & (array6[num31 + 1] > num2))
					{
						armc = num16 + 0.001 * ((double)(num31 + 1) / 1000.0);
					}
					num31++;
					num32 = num31;
					num6 = 999;
				}
				while (num32 <= num6);
			}
			double[] array15 = new double[11];
			double[] array16 = new double[13];
			long num33 = Module1.swe_houses_armc(armc, curLat, array[0], 80, ref array16[0], ref array15[0]);
			double[] array17 = new double[13]
			{
				0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0,
				0.0, 0.0, 0.0
			};
			int num34 = 1;
			int num35;
			do
			{
				array17[num34] = array16[num34];
				num34++;
				num35 = num34;
				num6 = 12;
			}
			while (num35 <= num6);
			return array17;
		}
	}

	public void A97_printRTF_eng(DataGridView Dgv1)
	{
		double[] array = new double[24];
		double[] array2 = new double[24];
		byte b = 0;
		checked
		{
			byte num;
			byte b2;
			do
			{
				array[b] = hcus[b];
				array2[b] = hcus[b];
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 11;
			}
			while (unchecked((uint)num <= (uint)b2));
			byte b3 = 0;
			byte num2;
			do
			{
				array[b3 + 12] = pPos[b3];
				array2[b3 + 12] = pPos[b3];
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
			int num5 = 0;
			int num7;
			int num8;
			do
			{
				int num6 = array3[num5];
				if (hcus[0] <= array[num5])
				{
					if (num6 <= 11)
					{
						Dgv1.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num6],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num6], isDasa: false), ModFunc.kp_RashiLordInt(hcus[num6], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num6], isDasa: false), ModFunc.kp_StarLordInt(hcus[num6], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num6], isSubSub: true)))),
							ModFunc.kp_StarPada(hcus[num6]),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num5]))
						});
					}
					else
					{
						num6 -= 12;
						Dgv1.Rows.Add(new object[14]
						{
							"",
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPos[num6]),
							ModFunc.kp_PlanetName(num6, isRe[num6]),
							Strings.Format((object)incHouse[num6], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPos[num6], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPos[num6], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num6], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num6], isSubSub: true)), 0.0),
							ModFunc.kp_StarPada(pPos[num6])
						});
					}
				}
				num5++;
				num7 = num5;
				num8 = 23;
			}
			while (num7 <= num8);
			num5 = 0;
			int num10;
			do
			{
				int num9 = array3[num5];
				if (hcus[0] > array[num5])
				{
					if (num9 <= 11)
					{
						Dgv1.Rows.Add(new object[7]
						{
							modGlobal.arToRom[num9],
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(hcus[num9], isDasa: false), ModFunc.kp_RashiLordInt(hcus[num9], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(hcus[num9], isDasa: false), ModFunc.kp_StarLordInt(hcus[num9], isDasa: false))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: false)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: false)))),
							Strings.Trim(ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: true)), ModFunc.kp_PID2N(ModFunc.kp_SubLord(hcus[num9], isSubSub: true)))),
							ModFunc.kp_StarPada(hcus[num9]),
							Strings.Trim(ModHpFunc.hp_FormalDegSh(array[num5]))
						});
					}
					else
					{
						num9 -= 12;
						Dgv1.Rows.Add(new object[14]
						{
							"",
							"",
							"",
							"",
							"",
							"",
							ModHpFunc.hp_FormalDegSh(pPos[num9]),
							ModFunc.kp_PlanetName(num9, isRe[num9]),
							Strings.Format((object)incHouse[num9], "00"),
							ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(pPos[num9], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(pPos[num9], isDasa: false), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num9], isSubSub: false)), 0.0),
							ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(pPos[num9], isSubSub: true)), 0.0),
							ModFunc.kp_StarPada(pPos[num9])
						});
					}
				}
				num5++;
				num10 = num5;
				num8 = 23;
			}
			while (num10 <= num8);
		}
	}

	public int Nak_pada(double Ppos)
	{
		double num = 0.075;
		double num2 = Ppos * num;
		int num5;
		checked
		{
			int num3 = (int)Math.Round(Conversion.Int(num2));
			double num4 = num2 - (double)num3;
			num5 = (int)Math.Round(num4 * 800.0);
		}
		int result = default(int);
		if (num5 >= 0 && num5 <= 200)
		{
			result = 1;
		}
		if (num5 > 200 && num5 <= 400)
		{
			result = 2;
		}
		if (num5 > 400 && num5 <= 600)
		{
			result = 3;
		}
		if (num5 > 600 && num5 <= 800)
		{
			result = 4;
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

	public void A05_calcDasa()
	{
		double num = pPos[1];
		double num2 = julDateLocal;
		double num3 = 365.25;
		double[,] array = new double[9, 9];
		byte b = 0;
		byte num5;
		byte b3;
		do
		{
			byte b2 = 0;
			checked
			{
				byte num4;
				do
				{
					array[b, ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b + b2)))] = modGlobal.dasaYears[b] * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b + b2)))] / 120.0);
					b2 = (byte)unchecked((uint)(b2 + 1));
					num4 = b2;
					b3 = 8;
				}
				while (unchecked((uint)num4 <= (uint)b3));
				b = (byte)unchecked((uint)(b + 1));
				num5 = b;
				b3 = 8;
			}
		}
		while ((uint)num5 <= (uint)b3);
		double[,,] array2 = new double[9, 9, 9];
		byte b4 = 0;
		byte num8;
		do
		{
			byte b5 = 0;
			checked
			{
				byte num7;
				do
				{
					byte b6 = 0;
					byte num6;
					do
					{
						array2[b4, b5, ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b5 + b6)))] = array[b4, b5] * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b5 + b6)))] / 120.0);
						b6 = (byte)unchecked((uint)(b6 + 1));
						num6 = b6;
						b3 = 8;
					}
					while (unchecked((uint)num6 <= (uint)b3));
					b5 = (byte)unchecked((uint)(b5 + 1));
					num7 = b5;
					b3 = 8;
				}
				while (unchecked((uint)num7 <= (uint)b3));
				b4 = (byte)unchecked((uint)(b4 + 1));
				num8 = b4;
				b3 = 8;
			}
		}
		while ((uint)num8 <= (uint)b3);
		double[,,,] array3 = new double[9, 9, 9, 9];
		byte b7 = 0;
		byte num12;
		do
		{
			byte b8 = 0;
			checked
			{
				byte num11;
				do
				{
					byte b9 = 0;
					byte num10;
					do
					{
						byte b10 = 0;
						byte num9;
						do
						{
							array3[b7, b8, b9, ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b9 + b10)))] = array2[b7, b8, b9] * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b9 + b10)))] / 120.0);
							b10 = (byte)unchecked((uint)(b10 + 1));
							num9 = b10;
							b3 = 8;
						}
						while (unchecked((uint)num9 <= (uint)b3));
						b9 = (byte)unchecked((uint)(b9 + 1));
						num10 = b9;
						b3 = 8;
					}
					while (unchecked((uint)num10 <= (uint)b3));
					b8 = (byte)unchecked((uint)(b8 + 1));
					num11 = b8;
					b3 = 8;
				}
				while (unchecked((uint)num11 <= (uint)b3));
				b7 = (byte)unchecked((uint)(b7 + 1));
				num12 = b7;
				b3 = 8;
			}
		}
		while ((uint)num12 <= (uint)b3);
		double[] array4 = new double[28];
		byte b11 = 0;
		byte num13;
		do
		{
			array4[b11] = 360.0 * ((double)(int)b11 / 27.0);
			checked
			{
				b11 = (byte)unchecked((uint)(b11 + 1));
				num13 = b11;
				b3 = 27;
			}
		}
		while ((uint)num13 <= (uint)b3);
		byte b12 = 0;
		byte num15;
		do
		{
			checked
			{
				if ((array4[b12] < num) & (num < array4[b12 + 1]))
				{
					lBor = array4[b12];
					double num14 = array4[b12 + 1];
					break;
				}
				b12 = (byte)unchecked((uint)(b12 + 1));
				num15 = b12;
				b3 = 26;
			}
		}
		while ((uint)num15 <= (uint)b3);
		int num16 = ModFunc.kp_StarLordInt(num, isDasa: true);
		int[] array5 = new int[9];
		byte b13 = 0;
		byte num17;
		do
		{
			checked
			{
				array5[b13] = ModHpFunc.hp_Rnd0To8v(num16 + b13);
				b13 = (byte)unchecked((uint)(b13 + 1));
				num17 = b13;
				b3 = 8;
			}
		}
		while ((uint)num17 <= (uint)b3);
		int[,] array6 = new int[9, 9];
		byte b14 = 0;
		byte num19;
		do
		{
			byte b15 = 0;
			checked
			{
				byte num18;
				do
				{
					array6[b14, b15] = ModHpFunc.hp_Rnd0To8v(array5[b14] + b15);
					b15 = (byte)unchecked((uint)(b15 + 1));
					num18 = b15;
					b3 = 8;
				}
				while (unchecked((uint)num18 <= (uint)b3));
				b14 = (byte)unchecked((uint)(b14 + 1));
				num19 = b14;
				b3 = 8;
			}
		}
		while ((uint)num19 <= (uint)b3);
		int[,,] array7 = new int[9, 9, 9];
		byte b16 = 0;
		byte num22;
		do
		{
			byte b17 = 0;
			checked
			{
				byte num21;
				do
				{
					byte b18 = 0;
					byte num20;
					do
					{
						array7[b16, b17, b18] = ModHpFunc.hp_Rnd0To8v(array6[b16, b17] + b18);
						b18 = (byte)unchecked((uint)(b18 + 1));
						num20 = b18;
						b3 = 8;
					}
					while (unchecked((uint)num20 <= (uint)b3));
					b17 = (byte)unchecked((uint)(b17 + 1));
					num21 = b17;
					b3 = 8;
				}
				while (unchecked((uint)num21 <= (uint)b3));
				b16 = (byte)unchecked((uint)(b16 + 1));
				num22 = b16;
				b3 = 8;
			}
		}
		while ((uint)num22 <= (uint)b3);
		int[,,,] array8 = new int[9, 9, 9, 9];
		byte b19 = 0;
		byte num26;
		do
		{
			byte b20 = 0;
			checked
			{
				byte num25;
				do
				{
					byte b21 = 0;
					byte num24;
					do
					{
						byte b22 = 0;
						byte num23;
						do
						{
							array8[b19, b20, b21, b22] = ModHpFunc.hp_Rnd0To8v(array7[b19, b20, b21] + b22);
							b22 = (byte)unchecked((uint)(b22 + 1));
							num23 = b22;
							b3 = 8;
						}
						while (unchecked((uint)num23 <= (uint)b3));
						b21 = (byte)unchecked((uint)(b21 + 1));
						num24 = b21;
						b3 = 8;
					}
					while (unchecked((uint)num24 <= (uint)b3));
					b20 = (byte)unchecked((uint)(b20 + 1));
					num25 = b20;
					b3 = 8;
				}
				while (unchecked((uint)num25 <= (uint)b3));
				b19 = (byte)unchecked((uint)(b19 + 1));
				num26 = b19;
				b3 = 8;
			}
		}
		while ((uint)num26 <= (uint)b3);
		byte b23 = 0;
		byte num27;
		do
		{
			mDasL[b23] = array5[b23];
			checked
			{
				b23 = (byte)unchecked((uint)(b23 + 1));
				num27 = b23;
				b3 = 8;
			}
		}
		while ((uint)num27 <= (uint)b3);
		byte b24 = 0;
		byte num29;
		do
		{
			byte b25 = 0;
			checked
			{
				byte num28;
				do
				{
					bDasL[b24, b25] = array6[b24, b25];
					b25 = (byte)unchecked((uint)(b25 + 1));
					num28 = b25;
					b3 = 8;
				}
				while (unchecked((uint)num28 <= (uint)b3));
				b24 = (byte)unchecked((uint)(b24 + 1));
				num29 = b24;
				b3 = 8;
			}
		}
		while ((uint)num29 <= (uint)b3);
		byte b26 = 0;
		byte num32;
		do
		{
			byte b27 = 0;
			checked
			{
				byte num31;
				do
				{
					byte b28 = 0;
					byte num30;
					do
					{
						aDasL[b26, b27, b28] = array7[b26, b27, b28];
						b28 = (byte)unchecked((uint)(b28 + 1));
						num30 = b28;
						b3 = 8;
					}
					while (unchecked((uint)num30 <= (uint)b3));
					b27 = (byte)unchecked((uint)(b27 + 1));
					num31 = b27;
					b3 = 8;
				}
				while (unchecked((uint)num31 <= (uint)b3));
				b26 = (byte)unchecked((uint)(b26 + 1));
				num32 = b26;
				b3 = 8;
			}
		}
		while ((uint)num32 <= (uint)b3);
		byte b29 = 0;
		byte num36;
		do
		{
			byte b30 = 0;
			checked
			{
				byte num35;
				do
				{
					byte b31 = 0;
					byte num34;
					do
					{
						byte b32 = 0;
						byte num33;
						do
						{
							sDasL[b29, b30, b31, b32] = array8[b29, b30, b31, b32];
							b32 = (byte)unchecked((uint)(b32 + 1));
							num33 = b32;
							b3 = 8;
						}
						while (unchecked((uint)num33 <= (uint)b3));
						b31 = (byte)unchecked((uint)(b31 + 1));
						num34 = b31;
						b3 = 8;
					}
					while (unchecked((uint)num34 <= (uint)b3));
					b30 = (byte)unchecked((uint)(b30 + 1));
					num35 = b30;
					b3 = 8;
				}
				while (unchecked((uint)num35 <= (uint)b3));
				b29 = (byte)unchecked((uint)(b29 + 1));
				num36 = b29;
				b3 = 8;
			}
		}
		while ((uint)num36 <= (uint)b3);
		double num37 = (num - lBor) / 13.3333333333333 * modGlobal.dasaYears[num16] * num3;
		double num38 = num2 - num37;
		double[] array9 = new double[9] { num38, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
		byte b33 = 1;
		byte num39;
		do
		{
			checked
			{
				array9[b33] = array9[b33 - 1] + modGlobal.dasaYears[array5[b33 - 1]] * num3;
				b33 = (byte)unchecked((uint)(b33 + 1));
				num39 = b33;
				b3 = 8;
			}
		}
		while ((uint)num39 <= (uint)b3);
		double[,] array10 = new double[9, 9];
		byte b34 = 0;
		byte num41;
		do
		{
			array10[b34, 0] = array9[b34];
			byte b35 = 1;
			checked
			{
				byte num40;
				do
				{
					array10[b34, b35] = array10[b34, b35 - 1] + array[array5[b34], array6[b34, b35 - 1]] * num3;
					b35 = (byte)unchecked((uint)(b35 + 1));
					num40 = b35;
					b3 = 8;
				}
				while (unchecked((uint)num40 <= (uint)b3));
				b34 = (byte)unchecked((uint)(b34 + 1));
				num41 = b34;
				b3 = 8;
			}
		}
		while ((uint)num41 <= (uint)b3);
		double[,,] array11 = new double[9, 9, 9];
		byte b36 = 0;
		byte num44;
		do
		{
			byte b37 = 0;
			checked
			{
				byte num43;
				do
				{
					array11[b36, b37, 0] = array10[b36, b37];
					byte b38 = 1;
					byte num42;
					do
					{
						array11[b36, b37, b38] = array11[b36, b37, b38 - 1] + array2[array5[b36], array6[b36, b37], array7[b36, b37, b38 - 1]] * num3;
						b38 = (byte)unchecked((uint)(b38 + 1));
						num42 = b38;
						b3 = 8;
					}
					while (unchecked((uint)num42 <= (uint)b3));
					b37 = (byte)unchecked((uint)(b37 + 1));
					num43 = b37;
					b3 = 8;
				}
				while (unchecked((uint)num43 <= (uint)b3));
				b36 = (byte)unchecked((uint)(b36 + 1));
				num44 = b36;
				b3 = 8;
			}
		}
		while ((uint)num44 <= (uint)b3);
		double[,,,] array12 = new double[9, 9, 9, 9];
		byte b39 = 0;
		byte num48;
		do
		{
			byte b40 = 0;
			checked
			{
				byte num47;
				do
				{
					byte b41 = 0;
					byte num46;
					do
					{
						array12[b39, b40, b41, 0] = array11[b39, b40, b41];
						byte b42 = 1;
						byte num45;
						do
						{
							array12[b39, b40, b41, b42] = array12[b39, b40, b41, b42 - 1] + array3[array5[b39], array6[b39, b40], array7[b39, b40, b41], array8[b39, b40, b41, b42 - 1]] * num3;
							b42 = (byte)unchecked((uint)(b42 + 1));
							num45 = b42;
							b3 = 8;
						}
						while (unchecked((uint)num45 <= (uint)b3));
						b41 = (byte)unchecked((uint)(b41 + 1));
						num46 = b41;
						b3 = 8;
					}
					while (unchecked((uint)num46 <= (uint)b3));
					b40 = (byte)unchecked((uint)(b40 + 1));
					num47 = b40;
					b3 = 8;
				}
				while (unchecked((uint)num47 <= (uint)b3));
				b39 = (byte)unchecked((uint)(b39 + 1));
				num48 = b39;
				b3 = 8;
			}
		}
		while ((uint)num48 <= (uint)b3);
		byte b43 = 0;
		byte num49;
		do
		{
			mDas[b43] = array9[b43];
			checked
			{
				b43 = (byte)unchecked((uint)(b43 + 1));
				num49 = b43;
				b3 = 8;
			}
		}
		while ((uint)num49 <= (uint)b3);
		byte b44 = 0;
		byte num51;
		do
		{
			byte b45 = 0;
			checked
			{
				byte num50;
				do
				{
					bDas[b44, b45] = array10[b44, b45];
					b45 = (byte)unchecked((uint)(b45 + 1));
					num50 = b45;
					b3 = 8;
				}
				while (unchecked((uint)num50 <= (uint)b3));
				b44 = (byte)unchecked((uint)(b44 + 1));
				num51 = b44;
				b3 = 8;
			}
		}
		while ((uint)num51 <= (uint)b3);
		byte b46 = 0;
		byte num54;
		do
		{
			byte b47 = 0;
			checked
			{
				byte num53;
				do
				{
					byte b48 = 0;
					byte num52;
					do
					{
						aDas[b46, b47, b48] = array11[b46, b47, b48];
						b48 = (byte)unchecked((uint)(b48 + 1));
						num52 = b48;
						b3 = 8;
					}
					while (unchecked((uint)num52 <= (uint)b3));
					b47 = (byte)unchecked((uint)(b47 + 1));
					num53 = b47;
					b3 = 8;
				}
				while (unchecked((uint)num53 <= (uint)b3));
				b46 = (byte)unchecked((uint)(b46 + 1));
				num54 = b46;
				b3 = 8;
			}
		}
		while ((uint)num54 <= (uint)b3);
		byte b49 = 0;
		byte num58;
		do
		{
			byte b50 = 0;
			checked
			{
				byte num57;
				do
				{
					byte b51 = 0;
					byte num56;
					do
					{
						byte b52 = 0;
						byte num55;
						do
						{
							sDas[b49, b50, b51, b52] = array12[b49, b50, b51, b52];
							b52 = (byte)unchecked((uint)(b52 + 1));
							num55 = b52;
							b3 = 8;
						}
						while (unchecked((uint)num55 <= (uint)b3));
						b51 = (byte)unchecked((uint)(b51 + 1));
						num56 = b51;
						b3 = 8;
					}
					while (unchecked((uint)num56 <= (uint)b3));
					b50 = (byte)unchecked((uint)(b50 + 1));
					num57 = b50;
					b3 = 8;
				}
				while (unchecked((uint)num57 <= (uint)b3));
				b49 = (byte)unchecked((uint)(b49 + 1));
				num58 = b49;
				b3 = 8;
			}
		}
		while ((uint)num58 <= (uint)b3);
	}
}
