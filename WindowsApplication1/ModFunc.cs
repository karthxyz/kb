using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class ModFunc
{
	public static double kp_GeoCorr(double geoCentricLat)
	{
		double a = geoCentricLat * 0.0174532925199433;
		return Math.Atan(Math.Tan(a) * 0.99330546) * 57.2957795130823;
	}

	public static int kp_RashiInt(double posVal)
	{
		double[] array = new double[13];
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			array[b] = 360.0 * ((double)(int)b / 12.0);
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 12;
			}
		}
		while ((uint)num <= (uint)b2);
		byte b3 = 0;
		byte num2;
		do
		{
			checked
			{
				if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
				{
					return b3;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 11;
			}
		}
		while ((uint)num2 <= (uint)b2);
		int result = default(int);
		return result;
	}

	public static int kp_RashiLordInt(double posVal, bool isDasa)
	{
		double[] array = new double[13];
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			array[b] = 360.0 * ((double)(int)b / 12.0);
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 12;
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
						return modGlobal.rashiLord1Int[b3];
					}
					b3 = (byte)unchecked((uint)(b3 + 1));
					num2 = b3;
					b2 = 11;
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
						return modGlobal.rashiLord2Int[b3];
					}
					b3 = (byte)unchecked((uint)(b3 + 1));
					num3 = b3;
					b2 = 11;
				}
			}
			while ((uint)num3 <= (uint)b2);
		}
		int result = default(int);
		return result;
	}

	public static string kp_RashiLordInt_Nava(int posVal)
	{
		return modGlobal.rashiNameTrSh[posVal];
	}

	public static int kp_StarLordInt(double posVal, bool isDasa)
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
						return modGlobal.starLord1Int[ModHpFunc.hp_Rnd0To8v(b3)];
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
						return ModHpFunc.hp_Rnd0To8v(b3);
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

	public static int kp_StarInt(double posVal)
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
		byte num2;
		do
		{
			checked
			{
				if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
				{
					return b3;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 26;
			}
		}
		while ((uint)num2 <= (uint)b2);
		int result = default(int);
		return result;
	}

	public static int kp_StarPada(double posVal)
	{
		double[] array = new double[109];
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			array[b] = 360.0 * ((double)(int)b / 108.0);
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 108;
			}
		}
		while ((uint)num <= (uint)b2);
		byte b3 = 0;
		byte num2;
		do
		{
			checked
			{
				if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
				{
					return ModHpFunc.hp_Rnd1To4v(b3 + 1);
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num2 = b3;
				b2 = 107;
			}
		}
		while ((uint)num2 <= (uint)b2);
		int result = default(int);
		return result;
	}

	public static string kp_PlanetName(int planetInt, double speedVal)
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

	public static string kp_PlanetName_1(int planetInt, double speedVal)
	{
		string result = null;
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			if (planetInt == b && speedVal >= 0.0)
			{
				result = modGlobal.planetName1TrA[b];
				break;
			}
			if (planetInt == b && speedVal < 0.0)
			{
				result = modGlobal.planetName1TrRA[b];
				break;
			}
			checked
			{
				b = (byte)unchecked((uint)(b + 1));
				num = b;
				b2 = 4;
			}
		}
		while ((uint)num <= (uint)b2);
		return result;
	}

	public static string kp_PlanetName_01(int planetInt, double speedVal)
	{
		string result = null;
		byte b = 0;
		byte num;
		byte b2;
		do
		{
			if (planetInt == b && speedVal >= 0.0)
			{
				result = modGlobal.planetName1Tr_1[b];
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

	public static int kp_SubLord(double posVal, bool isSubSub)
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
				array2[b4] = 13.3333333333333 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num4 + b4)] / 120.0);
				b4 = (byte)unchecked((uint)(b4 + 1));
				num5 = b4;
				b2 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			byte b5 = 0;
			byte num6;
			do
			{
				array3[b5] = ModHpFunc.hp_Rnd0To8v(num4 + b5);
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
				array5[b8] = num9 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num10 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num12 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num12 <= (uint)b2));
			byte b9 = 0;
			byte num13;
			do
			{
				array6[b9] = ModHpFunc.hp_Rnd0To8v(num10 + b9);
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

	public static string kp_DasaShesha(double moonPos)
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
		double num2 = default(double);
		byte num3;
		do
		{
			checked
			{
				if ((array[b3] <= moonPos) & (moonPos < array[b3 + 1]))
				{
					num2 = array[b3];
					break;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
		}
		while ((uint)num3 <= (uint)b2);
		int num4 = kp_StarLordInt(moonPos, isDasa: true);
		double num5 = 13.3333333333333 - (moonPos - num2);
		double dateVal = num5 * modGlobal.dasaYears[num4] / 13.3333333333333;
		return modGlobal.planetName2Tr[num4] + " Dasa " + ModHpFunc.hp_FormalDate(dateVal);
	}

	public static string kp_DasaShesha_tamil(double moonPos)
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
		double num2 = default(double);
		byte num3;
		do
		{
			checked
			{
				if ((array[b3] <= moonPos) & (moonPos < array[b3 + 1]))
				{
					num2 = array[b3];
					break;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
		}
		while ((uint)num3 <= (uint)b2);
		int num4 = kp_StarLordInt(moonPos, isDasa: true);
		double num5 = 13.3333333333333 - (moonPos - num2);
		double dateVal = num5 * modGlobal.dasaYears[num4] / 13.3333333333333;
		return modGlobal.planetName2Tr[num4] + " jir ,Ug;G " + ModHpFunc.hp_FormalDate_tamil(dateVal);
	}

	public static float kp_WAspect(float pos1Val, float pos2Val, float aspectPoint, float orbValApp, float orbValSep, bool isSelected)
	{
		float result = 400f;
		if (isSelected)
		{
			float num = Math.Abs(pos1Val - pos2Val);
			if ((double)num > 180.0)
			{
				num = (float)(360.0 - (double)num);
			}
			if (aspectPoint - orbValApp <= num && num <= aspectPoint + orbValSep)
			{
				result = num;
			}
		}
		return result;
	}

	public static string kp_WAspFilter(float aspVal, bool isPDF)
	{
		string result = " - ";
		if ((double)aspVal < 360.0)
		{
			string text = Conversions.ToString(checked((int)Math.Round(aspVal)));
			int num = Strings.Len(text);
			if (!isPDF)
			{
				if (num == 1)
				{
					result = "  " + text;
				}
				if (num == 2)
				{
					result = " " + text;
				}
				if (num == 3)
				{
					result = text;
				}
			}
			else
			{
				result = text;
			}
		}
		return result;
	}

	public static string kp_RevJday(double dblDate)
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
			return Strings.Format((object)Conversion.Int(num3), "00") + "." + Strings.Format((object)num2, "00") + "." + Strings.Format((object)num, "0000");
		}
	}

	public static string kp_RevJday_reverse(double dblDate)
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
			return Strings.Format((object)num, "0000") + "." + Strings.Format((object)num2, "00") + "." + Strings.Format((object)Conversion.Int(num3), "00");
		}
	}

	public static string kp_RevJday_01(double dblDate)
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
			return Strings.Format((object)Conversion.Int(num3), "00") + "/" + Strings.Format((object)num2, "00") + "/" + Strings.Format((object)num, "0000");
		}
	}

	public static double KB_Ayanamsa(double datevalbegin)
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
			Module1.swe_revjul(datevalbegin, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num3 = iDay;
			num2 = iMonth;
			num = iYear;
			DateTime dateTime = Conversions.ToDate(Conversions.ToString(num3) + "-" + Conversions.ToString(num2) + "-" + Conversions.ToString(num));
			DateTime dateTime2 = Conversions.ToDate("22-04-291");
			int num4 = (int)DateAndTime.DateDiff("d", (object)dateTime2, (object)dateTime, (FirstDayOfWeek)1, (FirstWeekOfYear)1);
			return (double)num4 * 0.13754646735112938 / 3600.0;
		}
	}

	public static object kp_NKPA(double julDate)
	{
		double num = julDate / 365.242199 - 4712.10699807445;
		double num2 = num - 1900.0;
		double num3 = 22.371111111111112;
		double num4 = 50.2388475;
		double num5 = 0.000111;
		return num3 + (num2 * num4 + num2 * num2 * num5) / 3600.0;
	}

	public static object kp_NKPA_1(double julDate)
	{
		double num = julDate / 365.242199 - 4712.10699807445;
		double num2 = num - 292.0;
		double num3 = 50.104384133611696;
		double num4 = 0.000111;
		double num5 = default(double);
		return num5 + (num2 * num3 + num2 * num2 * num4) / 3600.0;
	}

	public static double kp_Sub249Hor(int sInt1to249)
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
		double[,] array2 = new double[27, 9];
		byte b3 = 0;
		byte num3;
		do
		{
			array2[b3, 0] = array[b3];
			byte b4 = 0;
			checked
			{
				byte num2;
				do
				{
					array2[b3, b4 + 1] = array2[b3, b4] + 13.3333333333333 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b3 + b4)))] / 120.0);
					b4 = (byte)unchecked((uint)(b4 + 1));
					num2 = b4;
					b2 = 7;
				}
				while (unchecked((uint)num2 <= (uint)b2));
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
		}
		while ((uint)num3 <= (uint)b2);
		double[] array3 = new double[244];
		byte b5 = 1;
		byte b6 = 0;
		byte num5;
		do
		{
			byte b7 = 0;
			checked
			{
				byte num4;
				do
				{
					array3[b5] = array2[b6, b7];
					b5++;
					b7 = (byte)unchecked((uint)(b7 + 1));
					num4 = b7;
					b2 = 8;
				}
				while (unchecked((uint)num4 <= (uint)b2));
				b6 = (byte)unchecked((uint)(b6 + 1));
				num5 = b6;
				b2 = 26;
			}
		}
		while ((uint)num5 <= (uint)b2);
		double[] array4 = new double[250];
		byte b8 = 1;
		byte num6;
		do
		{
			array4[b8] = array3[b8];
			checked
			{
				b8 = (byte)unchecked((uint)(b8 + 1));
				num6 = b8;
				b2 = 22;
			}
		}
		while ((uint)num6 <= (uint)b2);
		array4[23] = 30.0;
		byte b9 = 24;
		byte num7;
		do
		{
			checked
			{
				array4[b9] = array3[b9 - 1];
				b9 = (byte)unchecked((uint)(b9 + 1));
				num7 = b9;
				b2 = 62;
			}
		}
		while ((uint)num7 <= (uint)b2);
		array4[63] = 90.0;
		byte b10 = 64;
		byte num8;
		do
		{
			checked
			{
				array4[b10] = array3[b10 - 2];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num8 = b10;
				b2 = 105;
			}
		}
		while ((uint)num8 <= (uint)b2);
		array4[106] = 150.0;
		byte b11 = 107;
		byte num9;
		do
		{
			checked
			{
				array4[b11] = array3[b11 - 3];
				b11 = (byte)unchecked((uint)(b11 + 1));
				num9 = b11;
				b2 = 145;
			}
		}
		while ((uint)num9 <= (uint)b2);
		array4[146] = 210.0;
		byte b12 = 147;
		byte num10;
		do
		{
			checked
			{
				array4[b12] = array3[b12 - 4];
				b12 = (byte)unchecked((uint)(b12 + 1));
				num10 = b12;
				b2 = 188;
			}
		}
		while ((uint)num10 <= (uint)b2);
		array4[189] = 270.0;
		byte b13 = 190;
		byte num11;
		do
		{
			checked
			{
				array4[b13] = array3[b13 - 5];
				b13 = (byte)unchecked((uint)(b13 + 1));
				num11 = b13;
				b2 = 228;
			}
		}
		while ((uint)num11 <= (uint)b2);
		array4[229] = 330.0;
		byte b14 = 230;
		byte num12;
		do
		{
			checked
			{
				array4[b14] = array3[b14 - 6];
				b14 = (byte)unchecked((uint)(b14 + 1));
				num12 = b14;
				b2 = 249;
			}
		}
		while ((uint)num12 <= (uint)b2);
		return array4[sInt1to249];
	}

	public static double[] Sub249Prepare()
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
		double[,] array2 = new double[27, 9];
		byte b3 = 0;
		byte num3;
		do
		{
			array2[b3, 0] = array[b3];
			byte b4 = 0;
			checked
			{
				byte num2;
				do
				{
					array2[b3, b4 + 1] = array2[b3, b4] + 13.3333333333333 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v((byte)unchecked((uint)(b3 + b4)))] / 120.0);
					b4 = (byte)unchecked((uint)(b4 + 1));
					num2 = b4;
					b2 = 7;
				}
				while (unchecked((uint)num2 <= (uint)b2));
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
		}
		while ((uint)num3 <= (uint)b2);
		double[] array3 = new double[244];
		byte b5 = 1;
		byte b6 = 0;
		byte num5;
		do
		{
			byte b7 = 0;
			checked
			{
				byte num4;
				do
				{
					array3[b5] = array2[b6, b7];
					b5++;
					b7 = (byte)unchecked((uint)(b7 + 1));
					num4 = b7;
					b2 = 8;
				}
				while (unchecked((uint)num4 <= (uint)b2));
				b6 = (byte)unchecked((uint)(b6 + 1));
				num5 = b6;
				b2 = 26;
			}
		}
		while ((uint)num5 <= (uint)b2);
		double[] array4 = new double[250];
		byte b8 = 1;
		byte num6;
		do
		{
			array4[b8] = array3[b8];
			checked
			{
				b8 = (byte)unchecked((uint)(b8 + 1));
				num6 = b8;
				b2 = 22;
			}
		}
		while ((uint)num6 <= (uint)b2);
		array4[23] = 30.0;
		byte b9 = 24;
		byte num7;
		do
		{
			checked
			{
				array4[b9] = array3[b9 - 1];
				b9 = (byte)unchecked((uint)(b9 + 1));
				num7 = b9;
				b2 = 62;
			}
		}
		while ((uint)num7 <= (uint)b2);
		array4[63] = 90.0;
		byte b10 = 64;
		byte num8;
		do
		{
			checked
			{
				array4[b10] = array3[b10 - 2];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num8 = b10;
				b2 = 105;
			}
		}
		while ((uint)num8 <= (uint)b2);
		array4[106] = 150.0;
		byte b11 = 107;
		byte num9;
		do
		{
			checked
			{
				array4[b11] = array3[b11 - 3];
				b11 = (byte)unchecked((uint)(b11 + 1));
				num9 = b11;
				b2 = 145;
			}
		}
		while ((uint)num9 <= (uint)b2);
		array4[146] = 210.0;
		byte b12 = 147;
		byte num10;
		do
		{
			checked
			{
				array4[b12] = array3[b12 - 4];
				b12 = (byte)unchecked((uint)(b12 + 1));
				num10 = b12;
				b2 = 188;
			}
		}
		while ((uint)num10 <= (uint)b2);
		array4[189] = 270.0;
		byte b13 = 190;
		byte num11;
		do
		{
			checked
			{
				array4[b13] = array3[b13 - 5];
				b13 = (byte)unchecked((uint)(b13 + 1));
				num11 = b13;
				b2 = 228;
			}
		}
		while ((uint)num11 <= (uint)b2);
		array4[229] = 330.0;
		byte b14 = 230;
		byte num12;
		do
		{
			checked
			{
				array4[b14] = array3[b14 - 6];
				b14 = (byte)unchecked((uint)(b14 + 1));
				num12 = b14;
				b2 = 249;
			}
		}
		while ((uint)num12 <= (uint)b2);
		return array4;
	}

	public static int kp_PID2N(int plntIntDas)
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

	public static string kp_RevJTime(double dblDate)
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

	public static string kp_RevJdayWithTime(double dblDate)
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
			return Strings.Format((object)Conversion.Int(num3), "00") + "." + Strings.Format((object)num2, "00") + "." + Strings.Format((object)num, "0000") + " " + ModHpFunc.hp_FormalTimeSh(ihour);
		}
	}

	public static double kp_DasaShesha_01(double moonPos)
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
				if ((array[b3] <= moonPos) & (moonPos < array[b3 + 1]))
				{
					num2 = array[b3];
					break;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
			while (unchecked((uint)num3 <= (uint)b2));
			int num4 = kp_StarLordInt(moonPos, isDasa: true);
			double num5 = 13.3333333333333 - (moonPos - num2);
			double num6 = num5 * modGlobal.dasaYears[num4];
			double num7 = num6;
			int num8 = (int)Math.Round(Conversion.Int(num7));
			double num9 = (num7 - Conversion.Int(num7)) * 12.0;
			int num10 = (int)Math.Round(Conversion.Int(num9));
			double num11 = (num9 - Conversion.Int(num9)) * 30.0;
			int num12 = (int)Math.Round(Conversion.Int(num11));
			return num11;
		}
	}

	public static string kp_DasaShesha_MALAYALAM(double moonPos)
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
		double num2 = default(double);
		byte num3;
		do
		{
			checked
			{
				if ((array[b3] <= moonPos) & (moonPos < array[b3 + 1]))
				{
					num2 = array[b3];
					break;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
		}
		while ((uint)num3 <= (uint)b2);
		int num4 = kp_StarLordInt(moonPos, isDasa: true);
		double num5 = 13.3333333333333 - (moonPos - num2);
		double dateVal = num5 * modGlobal.dasaYears[num4] / 13.3333333333333;
		return modGlobal.planetName2Tr[num4] + " மக\u0bbe தச\u0bc8-" + ModHpFunc.hp_FormalDate_MALAYALAM(dateVal);
	}

	public static int kp_SububSubLord(double posVal)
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
				array2[b4] = 13.3333333333333 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num4 + b4)] / 120.0);
				b4 = (byte)unchecked((uint)(b4 + 1));
				num5 = b4;
				b2 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			byte b5 = 0;
			byte num6;
			do
			{
				array3[b5] = ModHpFunc.hp_Rnd0To8v(num4 + b5);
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
				array5[b8] = num9 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num10 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num12 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num12 <= (uint)b2));
			byte b9 = 0;
			byte num13;
			do
			{
				array6[b9] = ModHpFunc.hp_Rnd0To8v(num10 + b9);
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
			double num17 = default(double);
			int num18 = default(int);
			int num19;
			double num16 = default(double);
			int num20;
			do
			{
				if ((array7[num15] <= posVal) & (posVal < array7[num15 + 1]))
				{
					num16 = array7[num15];
					num17 = array7[num15 + 1] - array7[num15];
					num18 = array6[num15];
					break;
				}
				num15++;
				num19 = num15;
				num20 = 8;
			}
			while (num19 <= num20);
			double[] array8 = new double[9];
			int[] array9 = new int[9];
			b8 = 0;
			byte num21;
			do
			{
				array8[b8] = num17 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num18 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num21 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num21 <= (uint)b2));
			b9 = 0;
			byte num22;
			do
			{
				array9[b9] = ModHpFunc.hp_Rnd0To8v(num18 + b9);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num22 = b9;
				b2 = 8;
			}
			while (unchecked((uint)num22 <= (uint)b2));
			double[] array10 = new double[10] { num16, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
			b10 = 0;
			byte num23;
			do
			{
				array10[b10 + 1] = array10[b10] + array8[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num23 = b10;
				b2 = 8;
			}
			while (unchecked((uint)num23 <= (uint)b2));
			num15 = 0;
			int num25;
			do
			{
				if ((array10[num15] <= posVal) & (posVal < array10[num15 + 1]))
				{
					num16 = array10[num15];
					double num24 = array10[num15 + 1] - array10[num15];
					return array9[num15];
				}
				num15++;
				num25 = num15;
				num20 = 8;
			}
			while (num25 <= num20);
			int result = default(int);
			return result;
		}
	}

	public static int kp_SSSSLord(double posVal)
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
				array2[b4] = 13.3333333333333 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num4 + b4)] / 120.0);
				b4 = (byte)unchecked((uint)(b4 + 1));
				num5 = b4;
				b2 = 8;
			}
			while (unchecked((uint)num5 <= (uint)b2));
			byte b5 = 0;
			byte num6;
			do
			{
				array3[b5] = ModHpFunc.hp_Rnd0To8v(num4 + b5);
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
				array5[b8] = num9 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num10 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num12 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num12 <= (uint)b2));
			byte b9 = 0;
			byte num13;
			do
			{
				array6[b9] = ModHpFunc.hp_Rnd0To8v(num10 + b9);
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
			double num16 = default(double);
			double num17 = default(double);
			int num18 = default(int);
			int num19;
			int num20;
			do
			{
				if ((array7[num15] <= posVal) & (posVal < array7[num15 + 1]))
				{
					num16 = array7[num15];
					num17 = array7[num15 + 1] - array7[num15];
					num18 = array6[num15];
					break;
				}
				num15++;
				num19 = num15;
				num20 = 8;
			}
			while (num19 <= num20);
			double[] array8 = new double[9];
			int[] array9 = new int[9];
			b8 = 0;
			byte num21;
			do
			{
				array8[b8] = num17 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num18 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num21 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num21 <= (uint)b2));
			b9 = 0;
			byte num22;
			do
			{
				array9[b9] = ModHpFunc.hp_Rnd0To8v(num18 + b9);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num22 = b9;
				b2 = 8;
			}
			while (unchecked((uint)num22 <= (uint)b2));
			double[] array10 = new double[10] { num16, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
			b10 = 0;
			byte num23;
			do
			{
				array10[b10 + 1] = array10[b10] + array8[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num23 = b10;
				b2 = 8;
			}
			while (unchecked((uint)num23 <= (uint)b2));
			num15 = 0;
			double num25 = default(double);
			int num26 = default(int);
			int num27;
			do
			{
				if ((array10[num15] <= posVal) & (posVal < array10[num15 + 1]))
				{
					double num24 = array10[num15];
					num25 = array10[num15 + 1] - array10[num15];
					num26 = array9[num15];
					break;
				}
				num15++;
				num27 = num15;
				num20 = 8;
			}
			while (num27 <= num20);
			double[] array11 = new double[9];
			int[] array12 = new int[9];
			b8 = 0;
			byte num28;
			do
			{
				array11[b8] = num25 * (modGlobal.dasaYears[ModHpFunc.hp_Rnd0To8v(num26 + b8)] / 120.0);
				b8 = (byte)unchecked((uint)(b8 + 1));
				num28 = b8;
				b2 = 8;
			}
			while (unchecked((uint)num28 <= (uint)b2));
			b9 = 0;
			byte num29;
			do
			{
				array12[b9] = ModHpFunc.hp_Rnd0To8v(num26 + b9);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num29 = b9;
				b2 = 8;
			}
			while (unchecked((uint)num29 <= (uint)b2));
			double[] array13 = new double[10] { num16, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
			b10 = 0;
			byte num30;
			do
			{
				array13[b10 + 1] = array13[b10] + array11[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num30 = b10;
				b2 = 8;
			}
			while (unchecked((uint)num30 <= (uint)b2));
			num15 = 0;
			int num33;
			do
			{
				if ((array13[num15] <= posVal) & (posVal < array13[num15 + 1]))
				{
					double num31 = array13[num15];
					double num32 = array13[num15 + 1] - array13[num15];
					return array12[num15];
				}
				num15++;
				num33 = num15;
				num20 = 8;
			}
			while (num33 <= num20);
			int result = default(int);
			return result;
		}
	}
}
