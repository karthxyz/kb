using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class Baskaracalc
{
	public static double[] GetSubSub(double posVal)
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
			int num4 = ModFunc.kp_StarLordInt(posVal, isDasa: true);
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
			double[] array7 = new double[9] { posVal, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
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
			int num13 = 0;
			int num14;
			int num15;
			do
			{
				array7[num13 + 1] = array7[num13] + array5[num13];
				num13++;
				num14 = num13;
				num15 = 7;
			}
			while (num14 <= num15);
			byte b9 = 0;
			byte num16;
			do
			{
				array6[b9] = ModHpFunc.hp_Rnd0To8v(num10 + b9);
				b9 = (byte)unchecked((uint)(b9 + 1));
				num16 = b9;
				b2 = 8;
			}
			while (unchecked((uint)num16 <= (uint)b2));
			double[] array8 = new double[10] { num8, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
			byte b10 = 0;
			byte num17;
			do
			{
				array8[b10 + 1] = array8[b10] + array5[b10];
				b10 = (byte)unchecked((uint)(b10 + 1));
				num17 = b10;
				b2 = 8;
			}
			while (unchecked((uint)num17 <= (uint)b2));
			int num18 = 0;
			int num22;
			do
			{
				if ((array8[num18] <= posVal) & (posVal < array8[num18 + 1]))
				{
					double num19 = array8[num18];
					double num20 = array8[num18 + 1] - array8[num18];
					int num21 = array6[num18];
					break;
				}
				num18++;
				num22 = num18;
				num15 = 8;
			}
			while (num22 <= num15);
			return array8;
		}
	}

	public static double computePlanetPosition(double JD, int PlanetID)
	{
		double[] array = new double[6];
		string serr = "";
		double num = 0.0;
		int iFlag = 256;
		long num2 = Module1.swe_calc_ut(JD, PlanetID, iFlag, ref array[0], ref serr);
		return array[0];
	}

	public static double[] GetSubsubsub(double posVal)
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
			int num4 = ModFunc.kp_StarLordInt(posVal, isDasa: true);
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
			int num20;
			do
			{
				if ((array7[num15] <= posVal) & (posVal < array7[num15 + 1]))
				{
					double num16 = array7[num15];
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
			double[] array10 = new double[10] { posVal, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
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
			int num26;
			do
			{
				if ((array10[num15] <= posVal) & (posVal < array10[num15 + 1]))
				{
					double num16 = array10[num15];
					double num24 = array10[num15 + 1] - array10[num15];
					int num25 = array9[num15];
					break;
				}
				num15++;
				num26 = num15;
				num20 = 8;
			}
			while (num26 <= num20);
			return array10;
		}
	}

	public static double interpolutation(Data[] F, double xi, int n)
	{
		double num = 0.0;
		int num2 = 0;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = n;
				if (num3 > num4)
				{
					break;
				}
				double num5 = F[num2].y;
				int num6 = 0;
				while (true)
				{
					int num7 = num6;
					num4 = n;
					if (num7 > num4)
					{
						break;
					}
					if (num6 != num2)
					{
						num5 = num5 * (xi - F[num6].x) / (F[num2].x - F[num6].x);
					}
					num6++;
				}
				num += num5;
				num2++;
			}
			return num;
		}
	}

	public static object GetNakLogRangeInterpolution(double JD, int PlanetID, double Xvale)
	{
		double num = ModFunc.KB_Ayanamsa(JD);
		Data[] f = new Data[9]
		{
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD, PlanetID) - num), JD),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.125, PlanetID) - num), JD + 0.125),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.25, PlanetID) - num), JD + 0.25),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.375, PlanetID) - num), JD + 0.375),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.5, PlanetID) - num), JD + 0.5),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.675, PlanetID) - num), JD + 0.675),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.75, PlanetID) - num), JD + 0.75),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 0.875, PlanetID) - num), JD + 0.875),
			new Data(ModHpFunc.hp_Rnd0To360v(computePlanetPosition(JD + 1.0, PlanetID) - num), JD + 1.0)
		};
		double num2 = interpolutation(f, Xvale, 4);
		return num2;
	}

	public static double[] GetSubLord(double posVal)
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
			byte num3;
			do
			{
				if ((array[b3] <= posVal) & (posVal < array[b3 + 1]))
				{
					double num2 = array[b3];
					break;
				}
				b3 = (byte)unchecked((uint)(b3 + 1));
				num3 = b3;
				b2 = 26;
			}
			while (unchecked((uint)num3 <= (uint)b2));
			int num4 = ModFunc.kp_StarLordInt(posVal, isDasa: true);
			double[] array2 = new double[9];
			int[] array3 = new int[9];
			double[] array4 = new double[9] { posVal, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0 };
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
			int num6 = 0;
			int num7;
			int num8;
			do
			{
				array4[num6 + 1] = array4[num6] + array2[num6];
				num6++;
				num7 = num6;
				num8 = 7;
			}
			while (num7 <= num8);
			return array4;
		}
	}

	public static double computeLagna(double JD, double LatVal, double LonVal)
	{
		double[] array = new double[13];
		double[] array2 = new double[10];
		long num = Module1.swe_houses(JD, LatVal, LonVal, 80, ref array[0], ref array2[0]);
		return array[1];
	}

	public static int arrayFind(double[] theArray, double target)
	{
		int num = 0;
		int num2 = Information.UBound((Array)theArray, 1);
		checked
		{
			int num3 = default(int);
			int num4 = default(int);
			while (num <= num2)
			{
				num3 = (int)Math.Round((double)(num + num2) / 2.0);
				if (target == theArray[num3])
				{
					num4 = num3;
					break;
				}
				if (target < theArray[num3])
				{
					num2 = num3 - 1;
				}
				else
				{
					num = num3 + 1;
				}
			}
			if (~num4 != 0)
			{
				num4 = num3;
			}
			return num4;
		}
	}

	public static string conj(double hcusp, double mpos, string b, bool cp)
	{
		object obj = ModHpFunc.hp_Rnd0To360v(hcusp - mpos);
		if (Conversions.ToInteger(Operators.DivideObject(obj, (object)30)) == 0)
		{
			if (cp)
			{
				return Conversions.ToString(Operators.AddObject((object)$"{b}", Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" gh Nr", (object)" Asp")));
			}
			return Conversions.ToString(Operators.AddObject((object)$"{b}", Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" fp Nr", (object)" Con")));
		}
		if (cp)
		{
			return Conversions.ToString(Operators.AddObject((object)$"{b}", Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" gh gh", (object)" Asp")));
		}
		return Conversions.ToString(Operators.AddObject((object)$"{b}", Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" fp gh", (object)" Con")));
	}

	public static string conj_new(double hcusp, double mpos, bool cp)
	{
		object obj = ModHpFunc.hp_Rnd0To360v(hcusp - mpos);
		if (Conversions.ToInteger(Operators.DivideObject(obj, (object)30)) == 0)
		{
			if (cp)
			{
				return Conversions.ToString(Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" gh Nr", (object)" Asp"));
			}
			return Conversions.ToString(Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" fp Nr", (object)" Con"));
		}
		if (cp)
		{
			return Conversions.ToString(Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" gh gh", (object)" Asp"));
		}
		return Conversions.ToString(Interaction.IIf(Operators.CompareString(frmData.Language, "Tamil", false) == 0, (object)" fp gh", (object)" Con"));
	}

	public static double DMStoDD(string toConvert)
	{
		int num = checked((int)Math.Round(Conversions.ToDouble(toConvert.ToString().Substring(0, 3))));
		int num2 = Conversions.ToInteger(Conversion.Int((object)toConvert.ToString().Substring(4, 2)));
		int num3 = Conversions.ToInteger(Conversion.Int((object)toConvert.ToString().Substring(7, 2)));
		return (double)num + (double)num2 / 60.0 + (double)num3 / 3600.0;
	}
}
