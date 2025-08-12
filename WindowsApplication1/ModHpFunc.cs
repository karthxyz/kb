using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class ModHpFunc
{
	public static string hp_FormalDeg(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = Strings.Format((object)num6, "00");
			if (Operators.CompareString(text2, "60.0", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				text4 = Strings.Format((object)num2, "000");
			}
			else
			{
				num2 -= 360;
				text4 = Strings.Format((object)num2, "000");
			}
			return text4 + "°" + text3 + "'" + text2 + "''";
		}
	}

	public static string hp_FormalDeg_Vedic(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = Strings.Format((object)num6, "00");
			if (Operators.CompareString(text2, "60.0", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				num2 = (int)Math.Round((double)num2 - Conversion.Int((double)num2 / 30.0) * 30.0);
				text4 = Strings.Format((object)num2, "000");
			}
			else
			{
				num2 -= 360;
				num2 = (int)Math.Round((double)num2 - Conversion.Int((double)num2 / 30.0) * 30.0);
				text4 = Strings.Format((object)num2, "000");
			}
			return text4 + "°" + text3 + "'" + text2 + "''";
		}
	}

	public static string hp_FormalDegSh(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = Strings.Format((object)num6, "00");
			if (Operators.CompareString(text2, "60", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				text4 = Strings.Format((object)num2, "000");
			}
			else
			{
				num2 -= 360;
				text4 = Strings.Format((object)num2, "000");
			}
			return text4 + "." + text3 + "." + text2;
		}
	}

	public static string hp_FormalTimeSh(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = Strings.Format((object)num6, "00");
			if (Operators.CompareString(text2, "60", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 24)
			{
				text4 = Strings.Format((object)num2, "00");
			}
			else
			{
				num2 -= 24;
				text4 = Strings.Format((object)num2, "00");
			}
			return text4 + "." + text3 + "." + text2;
		}
	}

	public static string hp_FormalDate(double dateVal)
	{
		checked
		{
			int num = (int)Math.Round(Conversion.Int(dateVal));
			double num2 = (dateVal - Conversion.Int(dateVal)) * 12.0;
			int num3 = (int)Math.Round(Conversion.Int(num2));
			double num4 = (num2 - Conversion.Int(num2)) * 30.0;
			int num5 = (int)Math.Round(Conversion.Int(num4));
			double num6 = (num4 - Conversion.Int(num4)) * 24.0;
			int num7 = (int)Math.Round(Conversion.Int(num6));
			return Conversions.ToString(num) + " Y, " + Conversions.ToString(num3) + " M, " + Conversions.ToString(num5) + " D, " + Conversions.ToString(num7) + " Hours";
		}
	}

	public static int hp_Rnd1To4v(int inputVal)
	{
		int num = inputVal % 4;
		if (num == 0)
		{
			return 4;
		}
		return num;
	}

	public static int hp_Rnd0To8v(int inputVal)
	{
		int result = inputVal % 9;
		if (inputVal == 0)
		{
			return 0;
		}
		return result;
	}

	public static int hp_Rnd0To27v(int inputVal)
	{
		int result = inputVal % 27;
		if (inputVal == 0)
		{
			return 0;
		}
		return result;
	}

	public static int hp_Rnd0To11v(int inputVal)
	{
		int result = inputVal % 12;
		if (inputVal == 0)
		{
			return 0;
		}
		return result;
	}

	public static double hp_Rnd0To249v(double inputVal)
	{
		int num = checked((int)Math.Round(inputVal % 249.0));
		if (inputVal == 0.0)
		{
			return 0.0;
		}
		return num;
	}

	public static double hp_Rnd0To360v(double inputVal)
	{
		if (inputVal < 0.0)
		{
			return inputVal + 360.0;
		}
		if (inputVal >= 360.0)
		{
			return inputVal - 360.0;
		}
		return inputVal;
	}

	public static int hp_KeyFilter(int pressedKey, string filterString)
	{
		if (!((pressedKey < 32) | (Strings.InStr(filterString, Conversions.ToString(Strings.Chr(pressedKey)), (CompareMethod)0) > 0)))
		{
			pressedKey = 0;
		}
		return pressedKey;
	}

	public static string[] hp_ReadDatFile(string datFilePath, string sepStr)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		string text = Conversions.ToString(0);
		try
		{
			StreamReader streamReader = File.OpenText(datFilePath);
			string text2 = streamReader.ReadToEnd();
			text += text2;
			streamReader.Close();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.ToString());
			ProjectData.ClearProjectError();
		}
		return Strings.Split(text, sepStr, -1, (CompareMethod)0);
	}

	public static string hp_4StepFil(int inptStr)
	{
		string result = "";
		int num = Strings.Len(Conversions.ToString(inptStr));
		if (num == 1)
		{
			result = Strings.Space(1) + Conversions.ToString(inptStr);
		}
		if (num == 2)
		{
			result = Conversions.ToString(inptStr);
		}
		return result;
	}

	public static string hp_FormalDate_tamil(double dateVal)
	{
		checked
		{
			int num = (int)Math.Round(Conversion.Int(dateVal));
			double num2 = (dateVal - Conversion.Int(dateVal)) * 12.0;
			int num3 = (int)Math.Round(Conversion.Int(num2));
			double num4 = (num2 - Conversion.Int(num2)) * 30.0;
			int num5 = (int)Math.Round(Conversion.Int(num4));
			double num6 = (num4 - Conversion.Int(num4)) * 24.0;
			int num7 = (int)Math.Round(Conversion.Int(num6));
			return Strings.Format((object)num, "00") + " t> " + Strings.Format((object)num3, "00") + " kh> " + Strings.Format((object)num5, "00") + " eh> " + Strings.Format((object)num7, "00") + " k";
		}
	}

	public static string hp_FormalDate_MALAYALAM(double dateVal)
	{
		checked
		{
			int num = (int)Math.Round(Conversion.Int(dateVal));
			double num2 = (dateVal - Conversion.Int(dateVal)) * 12.0;
			int num3 = (int)Math.Round(Conversion.Int(num2));
			double num4 = (num2 - Conversion.Int(num2)) * 30.0;
			int num5 = (int)Math.Round(Conversion.Int(num4));
			double num6 = (num4 - Conversion.Int(num4)) * 24.0;
			int num7 = (int)Math.Round(Conversion.Int(num6));
			return Strings.Format((object)num, "00") + " വർ, " + Strings.Format((object)num3, "00") + " മ\u0d3eസ\u0d02, " + Strings.Format((object)num5, "00") + " ദ\u0d3fവസ\u0d02, " + Strings.Format((object)num7, "00") + " மண\u0bbfகள\u0bcd";
		}
	}

	public static string hp_FormalDegSh_00(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = "";
			if (Operators.CompareString(text2, "60", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				text4 = Strings.Format((object)num2, "00");
			}
			else
			{
				num2 -= 360;
				text4 = Strings.Format((object)num2, "00");
			}
			return text4 + "." + text3 + "." + text2;
		}
	}

	public static string hp_FormalDegSh_01(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = "";
			if (Operators.CompareString(text2, "60", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				text4 = Strings.Format((object)num2, "00");
			}
			else
			{
				num2 -= 360;
				text4 = Strings.Format((object)num2, "00");
			}
			return text4 + "." + text3;
		}
	}

	public static string hp_FormalDegSh_02(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = Strings.Format((object)num6, "00");
			if (Operators.CompareString(text2, "60", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				text4 = Strings.Format((object)num2, "00");
			}
			else
			{
				num2 -= 360;
				text4 = Strings.Format((object)num2, "00");
			}
			return text4 + " " + text3 + " " + text2;
		}
	}

	public static string hp_FormalDegSh_SM(double posVal)
	{
		string text = null;
		double num = Math.Abs(posVal);
		checked
		{
			int num2 = (int)Math.Round(Conversion.Int(num));
			double num3 = num - Conversion.Int(num);
			int num4 = (int)Math.Round(Conversion.Int(num3 * 60.0));
			double num5 = num3 * 60.0 - Conversion.Int(num3 * 60.0);
			double num6 = num5 * 60.0;
			string text2 = Strings.Format((object)num6, "00");
			if (Operators.CompareString(text2, "60", false) == 0)
			{
				text2 = "00";
				num4++;
			}
			string text3;
			if (num4 >= 60)
			{
				num2++;
				num4 = 0;
				text3 = Strings.Format((object)num4, "00");
			}
			else
			{
				text3 = Strings.Format((object)num4, "00");
			}
			string text4;
			if (num2 < 360)
			{
				text4 = Strings.Format((object)num2, "000");
			}
			else
			{
				num2 -= 360;
				text4 = Strings.Format((object)num2, "000");
			}
			return text4 + "." + text3 + "." + text2;
		}
	}
}
