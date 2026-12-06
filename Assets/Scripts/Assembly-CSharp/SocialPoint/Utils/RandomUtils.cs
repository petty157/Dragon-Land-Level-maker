using System;
using UnityEngine;

namespace SocialPoint.Utils
{
	public static class RandomUtils
	{
		public static void Init(string deviceUID)
		{
			int hashCode = deviceUID.GetHashCode();
			int hashCode2 = Guid.NewGuid().GetHashCode();
			UnityEngine.Random.seed ^= hashCode;
			UnityEngine.Random.seed ^= hashCode2;
		}

		public static string GetUuid(string format = null)
		{
			return Guid.NewGuid().ToString(format);
		}

		public static ulong GenerateUserId()
		{
			ulong timestamp = (ulong)TimeUtils.Timestamp;
			ulong num = GenerateRandom32();
			timestamp <<= 31;
			num &= 0x7FFFFFFF;
			return timestamp + num;
		}

		private static uint GenerateRandom32()
		{
			return (uint)UnityEngine.Random.Range(-2147483647, int.MaxValue);
		}

		[Obsolete("Use GenerateSecurityToken instead", true)]
		public static string GenerateClientToken()
		{
			return GenerateSecurityToken();
		}

		public static string GenerateSecurityToken()
		{
			uint num = GenerateRandom32();
			uint num2 = GenerateRandom32();
			ulong num3 = num | num2;
			uint num4 = GenerateRandom32();
			uint num5 = GenerateRandom32();
			ulong num6 = num4 | num5;
			num3 = (num3 & 0xFFFFFFFFFFFF0FFFuL) | 0x4000;
			num6 = (num6 & 0x3FFFFFFFFFFFFFFFL) | 0x8000000000000000uL;
			ulong num7 = num3 & 0xFFFFFFFFu;
			ulong num8 = num6 >> 32;
			ulong num9 = num6 & 0xFFFFFFFFu;
			string empty = string.Empty;
			empty = empty + num.ToString("X").PadLeft(8, '0') + "-";
			empty = empty + (num7 >> 16).ToString("X").PadLeft(4, '0') + "-";
			empty = empty + (num7 & 0xFFFF).ToString("X").PadLeft(4, '0') + "-";
			empty = empty + (num8 >> 16).ToString("X").PadLeft(4, '0') + "-";
			empty += (num8 & 0xFFFF).ToString("X").PadLeft(4, '0');
			empty += num9.ToString("X").PadLeft(8, '0');
			return empty.ToLower();
		}

		public static int Range(int minInclusive, int maxExclusive)
		{
			return UnityEngine.Random.Range(minInclusive, maxExclusive);
		}

		public static float Range(float minInclusive, float maxInclusive)
		{
			return UnityEngine.Random.Range(minInclusive, maxInclusive);
		}
	}
}
