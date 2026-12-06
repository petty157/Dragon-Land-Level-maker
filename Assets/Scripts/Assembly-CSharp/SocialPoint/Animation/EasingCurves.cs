using System;
using UnityEngine;

namespace SocialPoint.Animation
{
	public static class EasingCurves
	{
		public enum EaseType
		{
			easeInQuad = 0,
			easeOutQuad = 1,
			easeInOutQuad = 2,
			easeInCubic = 3,
			easeOutCubic = 4,
			easeInOutCubic = 5,
			easeInQuart = 6,
			easeOutQuart = 7,
			easeInOutQuart = 8,
			easeInQuint = 9,
			easeOutQuint = 10,
			easeInOutQuint = 11,
			easeInSine = 12,
			easeOutSine = 13,
			easeInOutSine = 14,
			easeInExpo = 15,
			easeOutExpo = 16,
			easeInOutExpo = 17,
			easeInCirc = 18,
			easeOutCirc = 19,
			easeInOutCirc = 20,
			linear = 21,
			spring = 22,
			easeInBounce = 23,
			easeOutBounce = 24,
			easeInOutBounce = 25,
			easeInBack = 26,
			easeOutBack = 27,
			easeInOutBack = 28,
			easeInElastic = 29,
			easeOutElastic = 30,
			easeInOutElastic = 31
		}

		public static float applyEasingCurve(float start, float end, float value, EaseType easeType)
		{
			switch (easeType)
			{
			case EaseType.easeInQuad:
				return easeInQuad(start, end, value);
			case EaseType.easeOutQuad:
				return easeOutQuad(start, end, value);
			case EaseType.easeInOutQuad:
				return easeInOutQuad(start, end, value);
			case EaseType.easeInCubic:
				return easeInCubic(start, end, value);
			case EaseType.easeOutCubic:
				return easeOutCubic(start, end, value);
			case EaseType.easeInOutCubic:
				return easeInOutCubic(start, end, value);
			case EaseType.easeInQuart:
				return easeInQuart(start, end, value);
			case EaseType.easeOutQuart:
				return easeOutQuart(start, end, value);
			case EaseType.easeInOutQuart:
				return easeInOutQuart(start, end, value);
			case EaseType.easeInQuint:
				return easeInQuint(start, end, value);
			case EaseType.easeOutQuint:
				return easeOutQuint(start, end, value);
			case EaseType.easeInOutQuint:
				return easeInOutQuint(start, end, value);
			case EaseType.easeInSine:
				return easeInSine(start, end, value);
			case EaseType.easeOutSine:
				return easeOutSine(start, end, value);
			case EaseType.easeInOutSine:
				return easeInOutSine(start, end, value);
			case EaseType.easeInExpo:
				return easeInExpo(start, end, value);
			case EaseType.easeOutExpo:
				return easeOutExpo(start, end, value);
			case EaseType.easeInOutExpo:
				return easeInOutExpo(start, end, value);
			case EaseType.easeInCirc:
				return easeInCirc(start, end, value);
			case EaseType.easeOutCirc:
				return easeOutCirc(start, end, value);
			case EaseType.easeInOutCirc:
				return easeInOutCirc(start, end, value);
			case EaseType.linear:
				return linear(start, end, value);
			case EaseType.spring:
				return spring(start, end, value);
			case EaseType.easeInBounce:
				return easeInBounce(start, end, value);
			case EaseType.easeOutBounce:
				return easeOutBounce(start, end, value);
			case EaseType.easeInOutBounce:
				return easeInOutBounce(start, end, value);
			case EaseType.easeInBack:
				return easeInBack(start, end, value);
			case EaseType.easeOutBack:
				return easeOutBack(start, end, value);
			case EaseType.easeInOutBack:
				return easeInOutBack(start, end, value);
			case EaseType.easeInElastic:
				return easeInElastic(start, end, value);
			case EaseType.easeOutElastic:
				return easeOutElastic(start, end, value);
			case EaseType.easeInOutElastic:
				return easeInOutElastic(start, end, value);
			default:
				return linear(start, end, value);
			}
		}

		public static float linear(float start, float end, float value)
		{
			return Mathf.Lerp(start, end, value);
		}

		public static float clerp(float start, float end, float value)
		{
			float num = 0f;
			float num2 = 360f;
			float num3 = Mathf.Abs((num2 - num) * 0.5f);
			float num4 = 0f;
			float num5 = 0f;
			if (end - start < 0f - num3)
			{
				num5 = (num2 - start + end) * value;
				return start + num5;
			}
			if (end - start > num3)
			{
				num5 = (0f - (num2 - end + start)) * value;
				return start + num5;
			}
			return start + (end - start) * value;
		}

		public static float spring(float start, float end, float value)
		{
			value = Mathf.Clamp01(value);
			value = (Mathf.Sin(value * (float)Math.PI * (0.2f + 2.5f * value * value * value)) * Mathf.Pow(1f - value, 2.2f) + value) * (1f + 1.2f * (1f - value));
			return start + (end - start) * value;
		}

		public static float easeInQuad(float start, float end, float value)
		{
			end -= start;
			return end * value * value + start;
		}

		public static float easeOutQuad(float start, float end, float value)
		{
			end -= start;
			return (0f - end) * value * (value - 2f) + start;
		}

		public static float easeInOutQuad(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value + start;
			}
			value -= 1f;
			return (0f - end) * 0.5f * (value * (value - 2f) - 1f) + start;
		}

		public static float easeInCubic(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value + start;
		}

		public static float easeOutCubic(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * (value * value * value + 1f) + start;
		}

		public static float easeInOutCubic(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value + start;
			}
			value -= 2f;
			return end * 0.5f * (value * value * value + 2f) + start;
		}

		public static float easeInQuart(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value * value + start;
		}

		public static float easeOutQuart(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return (0f - end) * (value * value * value * value - 1f) + start;
		}

		public static float easeInOutQuart(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value * value + start;
			}
			value -= 2f;
			return (0f - end) * 0.5f * (value * value * value * value - 2f) + start;
		}

		public static float easeInQuint(float start, float end, float value)
		{
			end -= start;
			return end * value * value * value * value * value + start;
		}

		public static float easeOutQuint(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * (value * value * value * value * value + 1f) + start;
		}

		public static float easeInOutQuint(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * value * value * value * value * value + start;
			}
			value -= 2f;
			return end * 0.5f * (value * value * value * value * value + 2f) + start;
		}

		public static float easeInSine(float start, float end, float value)
		{
			end -= start;
			return (0f - end) * Mathf.Cos(value * ((float)Math.PI / 2f)) + end + start;
		}

		public static float easeOutSine(float start, float end, float value)
		{
			end -= start;
			return end * Mathf.Sin(value * ((float)Math.PI / 2f)) + start;
		}

		public static float easeInOutSine(float start, float end, float value)
		{
			end -= start;
			return (0f - end) * 0.5f * (Mathf.Cos((float)Math.PI * value) - 1f) + start;
		}

		public static float easeInExpo(float start, float end, float value)
		{
			end -= start;
			return end * Mathf.Pow(2f, 10f * (value - 1f)) + start;
		}

		public static float easeOutExpo(float start, float end, float value)
		{
			end -= start;
			return end * (0f - Mathf.Pow(2f, -10f * value) + 1f) + start;
		}

		public static float easeInOutExpo(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return end * 0.5f * Mathf.Pow(2f, 10f * (value - 1f)) + start;
			}
			value -= 1f;
			return end * 0.5f * (0f - Mathf.Pow(2f, -10f * value) + 2f) + start;
		}

		public static float easeInCirc(float start, float end, float value)
		{
			end -= start;
			return (0f - end) * (Mathf.Sqrt(1f - value * value) - 1f) + start;
		}

		public static float easeOutCirc(float start, float end, float value)
		{
			value -= 1f;
			end -= start;
			return end * Mathf.Sqrt(1f - value * value) + start;
		}

		public static float easeInOutCirc(float start, float end, float value)
		{
			value /= 0.5f;
			end -= start;
			if (value < 1f)
			{
				return (0f - end) * 0.5f * (Mathf.Sqrt(1f - value * value) - 1f) + start;
			}
			value -= 2f;
			return end * 0.5f * (Mathf.Sqrt(1f - value * value) + 1f) + start;
		}

		public static float easeInBounce(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			return end - easeOutBounce(0f, end, num - value) + start;
		}

		public static float easeOutBounce(float start, float end, float value)
		{
			value /= 1f;
			end -= start;
			if (value < 0.36363637f)
			{
				return end * (7.5625f * value * value) + start;
			}
			if (value < 0.72727275f)
			{
				value -= 0.54545456f;
				return end * (7.5625f * value * value + 0.75f) + start;
			}
			if ((double)value < 0.9090909090909091)
			{
				value -= 0.8181818f;
				return end * (7.5625f * value * value + 0.9375f) + start;
			}
			value -= 21f / 22f;
			return end * (7.5625f * value * value + 63f / 64f) + start;
		}

		public static float easeInOutBounce(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			if (value < num * 0.5f)
			{
				return easeInBounce(0f, end, value * 2f) * 0.5f + start;
			}
			return easeOutBounce(0f, end, value * 2f - num) * 0.5f + end * 0.5f + start;
		}

		public static float easeInBack(float start, float end, float value)
		{
			end -= start;
			value /= 1f;
			float num = 1.70158f;
			return end * value * value * ((num + 1f) * value - num) + start;
		}

		public static float easeOutBack(float start, float end, float value)
		{
			float num = 1.70158f;
			end -= start;
			value -= 1f;
			return end * (value * value * ((num + 1f) * value + num) + 1f) + start;
		}

		public static float easeInOutBack(float start, float end, float value)
		{
			float num = 1.70158f;
			end -= start;
			value /= 0.5f;
			if (value < 1f)
			{
				num *= 1.525f;
				return end * 0.5f * (value * value * ((num + 1f) * value - num)) + start;
			}
			value -= 2f;
			num *= 1.525f;
			return end * 0.5f * (value * value * ((num + 1f) * value + num) + 2f) + start;
		}

		public static float punch(float amplitude, float value)
		{
			float num = 9f;
			if (value == 0f)
			{
				return 0f;
			}
			if (value == 1f)
			{
				return 0f;
			}
			float num2 = 0.3f;
			num = num2 / ((float)Math.PI * 2f) * Mathf.Asin(0f);
			return amplitude * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * 1f - num) * ((float)Math.PI * 2f) / num2);
		}

		public static float easeInElastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			float num4 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num) == 1f)
			{
				return start + end;
			}
			if (num4 == 0f || num4 < Mathf.Abs(end))
			{
				num4 = end;
				num3 = num2 / 4f;
			}
			else
			{
				num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
			}
			return 0f - num4 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + start;
		}

		public static float easeOutElastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			float num4 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num) == 1f)
			{
				return start + end;
			}
			if (num4 == 0f || num4 < Mathf.Abs(end))
			{
				num4 = end;
				num3 = num2 * 0.25f;
			}
			else
			{
				num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
			}
			return num4 * Mathf.Pow(2f, -10f * value) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) + end + start;
		}

		public static float easeInOutElastic(float start, float end, float value)
		{
			end -= start;
			float num = 1f;
			float num2 = num * 0.3f;
			float num3 = 0f;
			float num4 = 0f;
			if (value == 0f)
			{
				return start;
			}
			if ((value /= num * 0.5f) == 2f)
			{
				return start + end;
			}
			if (num4 == 0f || num4 < Mathf.Abs(end))
			{
				num4 = end;
				num3 = num2 / 4f;
			}
			else
			{
				num3 = num2 / ((float)Math.PI * 2f) * Mathf.Asin(end / num4);
			}
			if (value < 1f)
			{
				return -0.5f * (num4 * Mathf.Pow(2f, 10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2)) + start;
			}
			return num4 * Mathf.Pow(2f, -10f * (value -= 1f)) * Mathf.Sin((value * num - num3) * ((float)Math.PI * 2f) / num2) * 0.5f + end + start;
		}
	}
}
