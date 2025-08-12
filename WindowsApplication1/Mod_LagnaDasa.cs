using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using WindowsApplication1.My;

namespace WindowsApplication1;

[StandardModule]
internal sealed class Mod_LagnaDasa
{
	public static void Laganadasa_SubLordChange(int index, bool flag)
	{
		MyProject.Forms.FrmMain.DataGridView10.Rows.Clear();
		((Control)MyProject.Forms.FrmMain).Cursor = Cursors.WaitCursor;
		int num = ((!flag) ? index : MyProject.Forms.FrmMain.LagnaDasaSTARS.CurrentCell.RowIndex);
		double num2 = 5.5;
		double num3 = Mod_GlobalValuesvb.juldateGMT_G_1[num];
		double tjd = num3;
		checked
		{
			long num4 = default(long);
			int iYear = (int)num4;
			long num5 = default(long);
			int iMonth = (int)num5;
			long num6 = default(long);
			int iDay = (int)num6;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num6 = iDay;
			num5 = iMonth;
			num4 = iYear;
			double num7 = Math.Abs(ihour);
			int num8 = (int)Math.Round(Conversion.Int(num7));
			double num9 = num7 - Conversion.Int(num7);
			int num10 = (int)Math.Round(Conversion.Int(num9 * 60.0));
			double num11 = num9 * 60.0 - Conversion.Int(num9 * 60.0);
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num12 = 0;
			int num13 = 0;
			double[] array2 = new double[13];
			double[] array3 = new double[12];
			double[] array4 = new double[10];
			int num14 = 1;
			int birthLongitudeDegee = GlobalVariables.BirthLongitudeDegee;
			int birthLongitudeMinute = GlobalVariables.BirthLongitudeMinute;
			string text2 = Strings.Trim(GlobalVariables.BirthLongitudeEastWest);
			int birthLatitudeDegee = GlobalVariables.BirthLatitudeDegee;
			int birthLatitudeMinute = GlobalVariables.BirthLatitudeMinute;
			string text3 = Strings.Trim(GlobalVariables.BirthLatitudeNorthSouth);
			bool flag2 = true;
			double num15 = (double)birthLatitudeDegee + (double)birthLatitudeMinute / 60.0;
			if (flag2)
			{
				num15 = ModFunc.kp_GeoCorr(num15);
			}
			if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
			{
				num15 *= -1.0;
			}
			double num16 = (double)birthLongitudeDegee + (double)birthLongitudeMinute / 60.0;
			if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
			{
				num16 *= -1.0;
			}
			Array.Clear(Mod_GlobalValuesvb.juldateGMT_K, 0, Mod_GlobalValuesvb.juldateGMT_K.Length);
			int num17 = 0;
			int num22;
			int num23;
			do
			{
				double ihour2 = (double)num8 + (double)(num10 + num17) / 60.0 + 0.0;
				num3 = Module1.swe_julday((int)num4, (int)num5, (int)num6, ihour2, 1);
				long num18 = Module1.swe_calc_ut(num3, 1, 256, ref array[0], ref serr);
				long num19 = Module1.swe_houses(num3, num15, num16, 80, ref array2[0], ref array4[0]);
				double num20 = array[0];
				double num21 = ModFunc.KB_Ayanamsa(num3);
				array3[0] = ModHpFunc.hp_Rnd0To360v(array2[1] - num21);
				num20 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num20 - num21));
				if (Operators.CompareString(text, ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num20, isSubSub: true)), 0.0), false) != 0)
				{
					MyProject.Forms.FrmMain.DataGridView10.Rows.Add(new object[10]
					{
						num14,
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num20, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num20, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num20, isSubSub: true)), 0.0),
						"",
						ModFunc.kp_RevJdayWithTime(num3 + 11.0 / 48.0),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: true)), 0.0)
					});
					Mod_GlobalValuesvb.juldateGMT_K[num13] = num3;
					num13++;
					num14++;
				}
				text = ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num20, isSubSub: true)), 0.0);
				if (num3 > Mod_GlobalValuesvb.juldateGMT_G_1[num + 1])
				{
					break;
				}
				num17++;
				num22 = num17;
				num23 = 2000;
			}
			while (num22 <= num23);
			int num24 = 0;
			int num25 = MyProject.Forms.FrmMain.DataGridView10.Rows.Count - 1;
			int num26 = 0;
			while (true)
			{
				int num27 = num26;
				num23 = num25;
				if (num27 > num23)
				{
					break;
				}
				string text4 = Conversions.ToString(MyProject.Forms.FrmMain.DataGridView10.Rows[num26].Cells[1].Value);
				string text5 = Conversions.ToString(MyProject.Forms.FrmMain.DataGridView10.Rows[num26].Cells[2].Value);
				string text6 = Conversions.ToString(MyProject.Forms.FrmMain.DataGridView10.Rows[num26].Cells[3].Value);
				int num28 = 0;
				int num33;
				do
				{
					string text7 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num28]];
					int num29 = 0;
					int num32;
					do
					{
						string text8 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num28, num29]];
						int num30 = 0;
						int num31;
						do
						{
							string text9 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num28, num29, num30]];
							if ((Operators.CompareString(text4, text7, false) == 0) & (Operators.CompareString(text5, text8, false) == 0) & (Operators.CompareString(text6, text9, false) == 0))
							{
								MyProject.Forms.FrmMain.DataGridView10.Rows[num26].Cells[4].Value = ModFunc.kp_RevJday(MyProject.Forms.FrmMain.aDas[num28, num29, num30]);
							}
							num30++;
							num31 = num30;
							num23 = 8;
						}
						while (num31 <= num23);
						num29++;
						num32 = num29;
						num23 = 8;
					}
					while (num32 <= num23);
					num28++;
					num33 = num28;
					num23 = 8;
				}
				while (num33 <= num23);
				num26++;
			}
			((Control)MyProject.Forms.FrmMain).Cursor = Cursors.Default;
		}
	}

	public static void Laganadasa_PadaLordChange()
	{
		MyProject.Forms.FrmMain.DataGridView10.Rows.Clear();
		if (Operators.CompareString(frmData.Language, "Tamil", false) == 0)
		{
		}
		((Control)MyProject.Forms.FrmMain).Cursor = Cursors.WaitCursor;
		int rowIndex = MyProject.Forms.FrmMain.LagnaDasaSTARS.CurrentCell.RowIndex;
		double num = 5.5;
		double num2 = Mod_GlobalValuesvb.juldateGMT_G_1[rowIndex];
		double tjd = num2;
		checked
		{
			long num3 = default(long);
			int iYear = (int)num3;
			long num4 = default(long);
			int iMonth = (int)num4;
			long num5 = default(long);
			int iDay = (int)num5;
			double ihour = default(double);
			Module1.swe_revjul(tjd, 1, ref iYear, ref iMonth, ref iDay, ref ihour);
			num5 = iDay;
			num4 = iMonth;
			num3 = iYear;
			double num6 = Math.Abs(ihour);
			int num7 = (int)Math.Round(Conversion.Int(num6));
			double num8 = num6 - Conversion.Int(num6);
			int num9 = (int)Math.Round(Conversion.Int(num8 * 60.0));
			double num10 = num8 * 60.0 - Conversion.Int(num8 * 60.0);
			double[] array = new double[6];
			string serr = "";
			string text = "";
			int num11 = 0;
			int num12 = 0;
			double[] array2 = new double[13];
			double[] array3 = new double[12];
			double[] array4 = new double[10];
			int num13 = 1;
			int birthLongitudeDegee = GlobalVariables.BirthLongitudeDegee;
			int birthLongitudeMinute = GlobalVariables.BirthLongitudeMinute;
			string text2 = Strings.Trim(GlobalVariables.BirthLongitudeEastWest);
			int birthLatitudeDegee = GlobalVariables.BirthLatitudeDegee;
			int birthLongitudeMinute2 = GlobalVariables.BirthLongitudeMinute;
			string text3 = Strings.Trim(GlobalVariables.BirthLongitudeEastWest);
			bool flag = true;
			double num14 = (double)birthLatitudeDegee + (double)birthLongitudeMinute2 / 60.0;
			if (flag)
			{
				num14 = ModFunc.kp_GeoCorr(num14);
			}
			if (Operators.CompareString(Strings.UCase(text3), "S", false) == 0)
			{
				num14 *= -1.0;
			}
			double num15 = (double)birthLongitudeDegee + (double)birthLongitudeMinute / 60.0;
			if (Operators.CompareString(Strings.UCase(text2), "W", false) == 0)
			{
				num15 *= -1.0;
			}
			Array.Clear(Mod_GlobalValuesvb.juldateGMT_K, 0, Mod_GlobalValuesvb.juldateGMT_K.Length);
			int num16 = 0;
			int num21;
			int num22;
			do
			{
				double ihour2 = (double)num7 + (double)(num9 + num16) / 60.0 + 0.0;
				num2 = Module1.swe_julday((int)num3, (int)num4, (int)num5, ihour2, 1);
				long num17 = Module1.swe_calc_ut(num2, 1, 256, ref array[0], ref serr);
				long num18 = Module1.swe_houses(num2, num14, num15, 80, ref array2[0], ref array4[0]);
				double num19 = array[0];
				double num20 = ModFunc.KB_Ayanamsa(num2);
				array3[0] = ModHpFunc.hp_Rnd0To360v(array2[1] - num20);
				num19 = ModHpFunc.hp_Rnd0To360v(ModHpFunc.hp_Rnd0To360v(num19 - num20));
				if (Operators.CompareString(text, Conversions.ToString(ModFunc.kp_StarPada(num19)), false) != 0)
				{
					MyProject.Forms.FrmMain.DataGridView10.Rows.Add(new object[10]
					{
						num13,
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(num19, isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num19, isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(num19, isSubSub: true)), 0.0),
						"",
						ModFunc.kp_RevJdayWithTime(num2 + 11.0 / 48.0),
						ModFunc.kp_PlanetName(ModFunc.kp_RashiLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_StarLordInt(array3[0], isDasa: false), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: false)), 0.0),
						ModFunc.kp_PlanetName(ModFunc.kp_PID2N(ModFunc.kp_SubLord(array3[0], isSubSub: true)), 0.0)
					});
					Mod_GlobalValuesvb.juldateGMT_K[num12] = num2;
					num12++;
					num13++;
				}
				text = Conversions.ToString(ModFunc.kp_StarPada(num19));
				if (num2 > Mod_GlobalValuesvb.juldateGMT_G_1[rowIndex + 1])
				{
					break;
				}
				num16++;
				num21 = num16;
				num22 = 2000;
			}
			while (num21 <= num22);
			int num23 = 0;
			int num24 = MyProject.Forms.FrmMain.DataGridView10.Rows.Count - 1;
			int num25 = 0;
			while (true)
			{
				int num26 = num25;
				num22 = num24;
				if (num26 > num22)
				{
					break;
				}
				string text4 = Conversions.ToString(MyProject.Forms.FrmMain.DataGridView10.Rows[num25].Cells[1].Value);
				string text5 = Conversions.ToString(MyProject.Forms.FrmMain.DataGridView10.Rows[num25].Cells[2].Value);
				string text6 = Conversions.ToString(MyProject.Forms.FrmMain.DataGridView10.Rows[num25].Cells[3].Value);
				int num27 = 0;
				int num32;
				do
				{
					string text7 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.mDasL[num27]];
					int num28 = 0;
					int num31;
					do
					{
						string text8 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.bDasL[num27, num28]];
						int num29 = 0;
						int num30;
						do
						{
							string text9 = modGlobal.planetName2Tr[MyProject.Forms.FrmMain.aDasL[num27, num28, num29]];
							if ((Operators.CompareString(text4, text7, false) == 0) & (Operators.CompareString(text5, text8, false) == 0) & (Operators.CompareString(text6, text9, false) == 0))
							{
								MyProject.Forms.FrmMain.DataGridView10.Rows[num25].Cells[4].Value = ModFunc.kp_RevJdayWithTime(MyProject.Forms.FrmMain.aDas[num27, num28, num29]);
							}
							num29++;
							num30 = num29;
							num22 = 8;
						}
						while (num30 <= num22);
						num28++;
						num31 = num28;
						num22 = 8;
					}
					while (num31 <= num22);
					num27++;
					num32 = num27;
					num22 = 8;
				}
				while (num32 <= num22);
				num25++;
			}
			((Control)MyProject.Forms.FrmMain).Cursor = Cursors.Default;
		}
	}
}
