#define DEBUG
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

[StandardModule]
internal sealed class ModMain
{
	public static string strMsg;

	public static string strRemainingTrialDays;

	public static string strRemainingTrialRuns;

	public static string strTrialLength;

	public static string strUsedDays;

	public static string strExpirationDate;

	public static string strRegisteredUser;

	public static string strRegisteredLevel;

	public static string strLicenseClass;

	public static string strMaxCount;

	public static string strLicenseFileType;

	public static string strLicenseType;

	public static string strUsedLockType;

	public static int remainingDays;

	public static int remainingRuns;

	public static int totalDays;

	public static int totalRuns;

	[DllImport("imagehlp", CharSet = CharSet.Ansi, EntryPoint = "MapFileAndCheckSumA", ExactSpelling = true, SetLastError = true)]
	private static extern int MapFileAndCheckSum([MarshalAs(UnmanagedType.VBByRefStr)] ref string FileName, ref int HeaderSum, ref int CheckSum);

	[DllImport("kernel32.dll", CharSet = CharSet.Ansi, EntryPoint = "GetSystemDirectoryA", ExactSpelling = true, SetLastError = true)]
	public static extern int GetSystemDirectory([MarshalAs(UnmanagedType.VBByRefStr)] ref string lpBuffer, int nSize);

	public static string VerifyActiveLockNETdll()
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		CRC32 cRC = new CRC32();
		int num = 0;
		string path = Application.StartupPath + "\\baskarabooks.dll";
		string strdata = default(string);
		if (File.Exists(path))
		{
			FileStream fileStream = new FileStream(Application.StartupPath + "\\baskarabooks.dll", FileMode.Open, FileAccess.Read, FileShare.Read, 8192);
			Stream stream = fileStream;
			int crc = cRC.GetCrc32(ref stream);
			fileStream = (FileStream)stream;
			num = crc;
			strdata = $"{num:X8}";
			fileStream.Close();
			Debug.WriteLine("Hash: " + Conversions.ToString(num));
			string text = Enc(ref strdata);
			string text2 = strdata;
			string strdata2 = "23C.273.2EC.226.210.23C.210.302";
			if (Operators.CompareString(text2, Dec(ref strdata2), false) != 0)
			{
				strdata2 = "42B.441.4FC.483.512.457.4A4.4C5.441.499.231.35A.2F7.39C.1FA.44C.4A4.4A4.160.478.42B.4F1.160.436.457.457.4BA.160.441.4C5.4E6.4E6.507.4D0.4FC.457.44C.1FA";
				Interaction.MsgBox((object)(Dec(ref strdata2) + "\r\n\r\nIf you are getting this error message, it might mean that the Activelock DLL might be corrupted,\r\ntampered with or the CRC of the Activelock DLL in your application directory does not match\r\nthe CRC value embedded in your application.\r\n\r\nJust change the VerifyActiveLockNETdll() routine to make the embedded CRC the same as the\r\nactual CRC."), (MsgBoxStyle)64, (object)null);
				ProjectData.EndApp();
			}
		}
		else
		{
			string strdata2 = "42B.441.4FC.483.512.457.4A4.4C5.441.499.231.35A.2F7.39C.1FA.44C.4A4.4A4.160.4BA.4C5.4FC.160.462.4C5.507.4BA.44C";
			Interaction.MsgBox((object)Dec(ref strdata2), (MsgBoxStyle)0, (object)null);
			ProjectData.EndApp();
		}
		return strdata;
	}

	public static string Enc(ref string strdata)
	{
		string text = null;
		int num = Strings.Len(strdata);
		int num2 = num;
		int num3 = 1;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				int num6 = Strings.Asc(Strings.Mid(strdata, num3, 1)) * 11;
				text = ((Operators.CompareString(text, "", false) != 0) ? (text + "." + Conversion.Hex(num6)) : Conversion.Hex(num6));
				num3++;
			}
			return text;
		}
	}

	public static string Dec(ref string strdata)
	{
		string[] array = null;
		array = Strings.Split(strdata, ".", -1, (CompareMethod)0);
		string text = null;
		int num = Information.LBound((Array)array, 1);
		int num2 = Information.UBound((Array)array, 1);
		int num3 = num;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				text += Conversions.ToString(Strings.Chr((int)Math.Round((double)Conversions.ToInteger("&h" + array[num3]) / 11.0)));
				num3++;
			}
			return text;
		}
	}

	public static void ProgressUpdate(int param, int action, int phase, int iprogress)
	{
	}

	public static string WinSysDir()
	{
		return Environment.SystemDirectory;
	}
}
