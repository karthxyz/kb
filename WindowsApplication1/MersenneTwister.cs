#define DEBUG
using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace WindowsApplication1;

public class MersenneTwister
{
	private const int N = 624;

	private const int M = 397;

	private const uint MATRIX_A = 2567483615u;

	private const uint UPPER_MASK = 2147483648u;

	private const uint LOWER_MASK = 2147483647u;

	private uint[] mt;

	private int mti;

	[SpecialName]
	private StaticLocalInitFlag _0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init;

	[SpecialName]
	private uint[] _0024STATIC_0024NextUInt32_00242009_0024mag01;

	public MersenneTwister()
		: this(checked((uint)DateTime.Now.Millisecond))
	{
	}

	[CLSCompliant(false)]
	public MersenneTwister(uint seed)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected O, but got Unknown
		mt = new uint[624];
		mti = 625;
		_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init = new StaticLocalInitFlag();
		mt[0] = seed;
		mti = 1;
		checked
		{
			int num;
			int num2;
			do
			{
				mt[mti] = (uint)((1812433253uL * unchecked((ulong)checked(mt[mti - 1] ^ (mt[mti - 1] >> 30))) + (uint)mti) & 0xFFFFFFFFu);
				mti++;
				num = mti;
				num2 = 623;
			}
			while (num <= num2);
		}
	}

	[CLSCompliant(false)]
	public MersenneTwister(uint[] initialKey)
		: this(19650218u)
	{
		int num = 1;
		int num2 = 0;
		int num3 = Conversions.ToInteger(Interaction.IIf(624 > initialKey.Length, (object)624, (object)initialKey.Length));
		num3 = num3;
		checked
		{
			int num5;
			while (true)
			{
				int num4 = num3;
				num5 = 1;
				if (num4 < num5)
				{
					break;
				}
				mt[num] = (uint)(((mt[num] ^ (unchecked((ulong)checked(mt[num - 1] ^ (mt[num - 1] >> 30))) * 1664525uL)) + initialKey[num2] + (uint)num2) & 0xFFFFFFFFu);
				num++;
				num2++;
				if (num >= 624)
				{
					mt[0] = mt[623];
					num = 1;
				}
				if (num2 >= initialKey.Length)
				{
					num2 = 0;
				}
				num3 += -1;
			}
			num3 = 623;
			int num6;
			do
			{
				mt[num] = (uint)(((mt[num] ^ (unchecked((ulong)checked(mt[num - 1] ^ (mt[num - 1] >> 30))) * 1566083941uL)) - (uint)num) & 0xFFFFFFFFu);
				num++;
				if (num >= 624)
				{
					mt[0] = mt[623];
					num = 1;
				}
				num3 += -1;
				num6 = num3;
				num5 = 1;
			}
			while (num6 >= num5);
			mt[0] = 2147483648u;
		}
	}

	[CLSCompliant(false)]
	public uint NextUInt32()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Monitor.Enter(_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init);
		try
		{
			if (_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init.State == 0)
			{
				_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init.State = 2;
				_0024STATIC_0024NextUInt32_00242009_0024mag01 = new uint[2] { 0u, 2567483615u };
			}
			else if (_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init.State == 2)
			{
				throw new IncompleteInitialization();
			}
		}
		finally
		{
			_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init.State = 1;
			Monitor.Exit(_0024STATIC_0024NextUInt32_00242009_0024mag01_0024Init);
		}
		checked
		{
			uint num2;
			if (mti >= 624)
			{
				Debug.Assert(mti != 625, "Failed initialization");
				int num = 0;
				int num3;
				int num4;
				do
				{
					num2 = (mt[num] & 0x80000000u) | (mt[num + 1] & 0x7FFFFFFFu);
					mt[num] = mt[num + 397] ^ (num2 >> 1) ^ _0024STATIC_0024NextUInt32_00242009_0024mag01[(int)(unchecked((long)num2) & 1L)];
					num++;
					num3 = num;
					num4 = 226;
				}
				while (num3 <= num4);
				num = num;
				while (true)
				{
					int num5 = num;
					num4 = 622;
					if (num5 > num4)
					{
						break;
					}
					num2 = (mt[num] & 0x80000000u) | (mt[num + 1] & 0x7FFFFFFFu);
					mt[num] = mt[num + -227] ^ (num2 >> 1) ^ _0024STATIC_0024NextUInt32_00242009_0024mag01[(int)(unchecked((long)num2) & 1L)];
					num++;
				}
				num2 = (mt[623] & 0x80000000u) | (mt[0] & 0x7FFFFFFFu);
				mt[623] = mt[396] ^ (num2 >> 1) ^ _0024STATIC_0024NextUInt32_00242009_0024mag01[(int)(unchecked((long)num2) & 1L)];
				mti = 0;
			}
			num2 = mt[mti];
			mti++;
			num2 ^= num2 >> 11;
			num2 ^= (num2 << 7) & 0x9D2C5680u;
			num2 ^= (num2 << 15) & 0xEFC60000u;
			return num2 ^ (num2 >> 18);
		}
	}

	public int Next()
	{
		return checked((int)(NextUInt32() >> 1));
	}

	public int Next(int maxValue)
	{
		return Next(0, maxValue);
	}

	public int Next(int minValue, int maxValue)
	{
		return checked((int)Math.Round(Math.Floor((double)(maxValue - minValue + 1) * NextDouble() + (double)minValue)));
	}

	public double NextDouble()
	{
		return (double)NextUInt32() * 2.3283064370807974E-10;
	}
}
