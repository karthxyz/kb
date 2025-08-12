using System.IO;

namespace WindowsApplication1;

public class CRC32
{
	private int[] crc32Table;

	private const int BUFFER_SIZE = 1024;

	public int GetCrc32(ref Stream stream)
	{
		int num = -1;
		byte[] array = new byte[1025];
		int count = 1024;
		int num2 = stream.Read(array, 0, count);
		int num3 = 0;
		while (num2 > 0)
		{
			int num4 = checked(num2 - 1);
			int num5 = 0;
			while (true)
			{
				int num6 = num5;
				int num7 = num4;
				if (num6 > num7)
				{
					break;
				}
				int num8 = (num & 0xFF) ^ array[num5];
				num = ((num & -256) / 256) & 0xFFFFFF;
				num ^= crc32Table[num8];
				num5 = checked(num5 + 1);
			}
			num2 = stream.Read(array, 0, count);
		}
		return ~num;
	}

	public CRC32()
	{
		int num = -306674912;
		crc32Table = new int[257];
		int num2 = 0;
		checked
		{
			int num7;
			int num6;
			do
			{
				int num3 = num2;
				int num4 = 8;
				int num5;
				do
				{
					if ((unchecked((uint)num3) & (true ? 1u : 0u)) != 0)
					{
						num3 = (int)(unchecked((long)(num3 & -2) / 2L) & 0x7FFFFFFF);
						num3 ^= num;
					}
					else
					{
						num3 = (int)(unchecked((long)(num3 & -2) / 2L) & 0x7FFFFFFF);
					}
					num4 += -1;
					num5 = num4;
					num6 = 1;
				}
				while (num5 >= num6);
				crc32Table[num2] = num3;
				num2++;
				num7 = num2;
				num6 = 255;
			}
			while (num7 <= num6);
		}
	}
}
