using System;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

public class clsComputerInfo
{
	private static TripleDESCryptoServiceProvider DES = new TripleDESCryptoServiceProvider();

	private static MD5CryptoServiceProvider MD5 = new MD5CryptoServiceProvider();

	[DebuggerNonUserCode]
	public clsComputerInfo()
	{
	}

	internal string GetProcessorId()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		string result = string.Empty;
		SelectQuery val = new SelectQuery("Win32_processor");
		ManagementObjectSearcher val2 = new ManagementObjectSearcher((ObjectQuery)(object)val);
		ManagementObjectEnumerator enumerator = default(ManagementObjectEnumerator);
		try
		{
			enumerator = val2.Get().GetEnumerator();
			while (enumerator.MoveNext())
			{
				ManagementObject val3 = (ManagementObject)enumerator.Current;
				result = ((ManagementBaseObject)val3)["processorId"].ToString();
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return result;
	}

	internal string GetMACAddress()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected O, but got Unknown
		ManagementClass val = new ManagementClass("Win32_NetworkAdapterConfiguration");
		ManagementObjectCollection instances = val.GetInstances();
		string text = string.Empty;
		ManagementObjectEnumerator enumerator = default(ManagementObjectEnumerator);
		try
		{
			enumerator = instances.GetEnumerator();
			while (enumerator.MoveNext())
			{
				ManagementObject val2 = (ManagementObject)enumerator.Current;
				if (text.Equals(string.Empty))
				{
					if (Conversions.ToBoolean(((ManagementBaseObject)val2)["IPEnabled"]))
					{
						text = ((ManagementBaseObject)val2)["MacAddress"].ToString();
					}
					val2.Dispose();
				}
				text = text.Replace(":", string.Empty);
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return text;
	}

	internal string GetVolumeSerial(string strDriveLetter = "C")
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		ManagementObject val = new ManagementObject($"win32_logicaldisk.deviceid=\"{strDriveLetter}:\"");
		val.Get();
		return ((ManagementBaseObject)val)["VolumeSerialNumber"].ToString();
	}

	internal string GetMotherBoardID()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected O, but got Unknown
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Expected O, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Expected O, but got Unknown
		string result = string.Empty;
		SelectQuery val = new SelectQuery("Win32_BaseBoard");
		ManagementObjectSearcher val2 = new ManagementObjectSearcher((ObjectQuery)(object)val);
		ManagementObjectEnumerator enumerator = default(ManagementObjectEnumerator);
		try
		{
			enumerator = val2.Get().GetEnumerator();
			while (enumerator.MoveNext())
			{
				ManagementObject val3 = (ManagementObject)enumerator.Current;
				result = ((ManagementBaseObject)val3)["SerialNumber"].ToString();
			}
		}
		finally
		{
			((IDisposable)enumerator)?.Dispose();
		}
		return result;
	}

	internal string getMD5Hash(string strToHash)
	{
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		byte[] bytes = Encoding.ASCII.GetBytes(strToHash);
		bytes = mD5CryptoServiceProvider.ComputeHash(bytes);
		string text = "";
		byte[] array = bytes;
		foreach (byte b in array)
		{
			text += b.ToString("x2");
		}
		return text;
	}

	public static byte[] MD5Hash(string value)
	{
		return MD5.ComputeHash(Encoding.ASCII.GetBytes(value));
	}

	public byte[] Encrypt(string plainText, string secretKey)
	{
		using MemoryStream memoryStream = new MemoryStream();
		RijndaelManaged algorithm = getAlgorithm(secretKey);
		using CryptoStream cryptoStream = new CryptoStream(memoryStream, algorithm.CreateEncryptor(), CryptoStreamMode.Write);
		byte[] bytes = Encoding.Unicode.GetBytes(plainText);
		cryptoStream.Write(bytes, 0, bytes.Length);
		cryptoStream.FlushFinalBlock();
		return memoryStream.ToArray();
	}

	public string Decrypt(byte[] encryptedBytes, string secretKey)
	{
		string result = null;
		checked
		{
			using (MemoryStream memoryStream = new MemoryStream(encryptedBytes))
			{
				RijndaelManaged algorithm = getAlgorithm(secretKey);
				using CryptoStream cryptoStream = new CryptoStream(memoryStream, algorithm.CreateDecryptor(), CryptoStreamMode.Read);
				byte[] array = new byte[(int)(memoryStream.Length - 1) + 1];
				int count = cryptoStream.Read(array, 0, (int)memoryStream.Length);
				result = Encoding.Unicode.GetString(array, 0, count);
			}
			return result;
		}
	}

	private RijndaelManaged getAlgorithm(string secretKey)
	{
		Rfc2898DeriveBytes rfc2898DeriveBytes = new Rfc2898DeriveBytes(secretKey, Encoding.Unicode.GetBytes("put your salt here"));
		RijndaelManaged rijndaelManaged = new RijndaelManaged();
		rijndaelManaged.KeySize = 256;
		checked
		{
			rijndaelManaged.IV = rfc2898DeriveBytes.GetBytes((int)Math.Round((double)rijndaelManaged.BlockSize / 8.0));
			rijndaelManaged.Key = rfc2898DeriveBytes.GetBytes((int)Math.Round((double)rijndaelManaged.KeySize / 8.0));
			rijndaelManaged.Padding = PaddingMode.PKCS7;
			return rijndaelManaged;
		}
	}
}
