using System;

namespace SocialPoint.Utils
{
	public abstract class CircularBuffer<T>
	{
		protected T[] buffer;

		protected int count;

		public int Count
		{
			get
			{
				return (count <= buffer.Length) ? count : buffer.Length;
			}
		}

		public CircularBuffer(int size)
		{
			buffer = new T[size];
			Reset();
		}

		public void Reset()
		{
			count = 0;
		}

		public void Add(T item)
		{
			int num = count % buffer.Length;
			buffer[num] = item;
			count++;
		}

		public T GetItemAt(int index)
		{
			int num = index % buffer.Length;
			return buffer[num];
		}

		public abstract T Zero();

		public abstract float Magnitude(T a);

		public abstract T Add(T a, T b);

		public abstract T Divide(T a, float b);

		public float GetMagnitude()
		{
			return GetMagnitude(Count);
		}

		public float GetMagnitude(int nSamples)
		{
			float num = 0f;
			int num2 = Math.Min(Count, nSamples);
			if (num2 == 0)
			{
				return num;
			}
			for (int i = 1; i <= num2; i++)
			{
				T val = Zero();
				float num3 = 0f;
				int num4 = count - i;
				if (num4 >= 0)
				{
					int num5 = num4 % buffer.Length;
					val = buffer[num5];
					num3 = Magnitude(val);
				}
				num += num3;
			}
			return num;
		}

		public float GetAverageMagnitude()
		{
			return GetAverageMagnitude(Count);
		}

		public float GetAverageMagnitude(int nSamples)
		{
			float num = 0f;
			int num2 = Math.Min(Count, nSamples);
			if (num2 == 0)
			{
				return num;
			}
			for (int i = 1; i <= num2; i++)
			{
				T val = Zero();
				float num3 = 0f;
				int num4 = count - i;
				if (num4 >= 0)
				{
					int num5 = num4 % buffer.Length;
					val = buffer[num5];
					num3 = Magnitude(val);
				}
				num += num3;
			}
			return num / (float)num2;
		}

		public T GetAverage()
		{
			return GetAverage(Count);
		}

		public T GetAverage(int nSamples)
		{
			T val = default(T);
			int num = Math.Min(Count, nSamples);
			if (num == 0)
			{
				return val;
			}
			for (int i = 1; i <= num; i++)
			{
				T b = Zero();
				int num2 = count - i;
				if (num2 >= 0)
				{
					int num3 = num2 % buffer.Length;
					b = buffer[num3];
				}
				val = Add(val, b);
			}
			return Divide(val, num);
		}
	}
}
