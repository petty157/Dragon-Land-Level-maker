using UnityEngine;

public class BezierCurve
{
	[SerializeField]
	protected Vector3 _v0;

	[SerializeField]
	protected Vector3 _v1;

	[SerializeField]
	protected Vector3 _v2;

	[SerializeField]
	protected Vector3 _v3;

	[SerializeField]
	protected int _precacheDistanceDivisions;

	[SerializeField]
	protected float[] _precacheDistance;

	public float distance
	{
		get
		{
			return _precacheDistance[_precacheDistanceDivisions - 1];
		}
	}

	public BezierCurve(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
	{
		_precacheDistanceDivisions = 100;
		Set(v0, v1, v2, v3);
	}

	public void Set(Vector3 v0, Vector3 v1, Vector3 v2, Vector3 v3)
	{
		_v0 = v0;
		_v1 = v1;
		_v2 = v2;
		_v3 = v3;
		PrecacheDistance();
	}

	public Vector3 Eval(float t)
	{
		float num = Mathf.Pow(1f - t, 3f);
		float num2 = Mathf.Pow(1f - t, 2f);
		float num3 = Mathf.Pow(t, 2f);
		float num4 = Mathf.Pow(t, 3f);
		if (t < 0f)
		{
			t = 0f;
		}
		else if (t > 1f)
		{
			t = 1f;
		}
		return new Vector3(num * _v0.x + 3f * num2 * t * _v1.x + 3f * (1f - t) * num3 * _v2.x + num4 * _v3.x, num * _v0.y + 3f * num2 * t * _v1.y + 3f * (1f - t) * num3 * _v2.y + num4 * _v3.y, num * _v0.z + 3f * num2 * t * _v1.z + 3f * (1f - t) * num3 * _v2.z + num4 * _v3.z);
	}

	public Vector3 EvalDerivative(float t)
	{
		float num = Mathf.Pow(1f - t, 2f);
		float num2 = Mathf.Pow(t, 2f);
		if (t < 0f)
		{
			t = 0f;
		}
		else if (t > 1f)
		{
			t = 1f;
		}
		return new Vector3(3f * num * (_v1.x - _v0.x) + 6f * (1f - t) * t * (_v2.x - _v1.x) + 3f * num2 * (_v3.x - _v2.x), 3f * num * (_v1.y - _v0.y) + 6f * (1f - t) * t * (_v2.y - _v1.y) + 3f * num2 * (_v3.y - _v2.y), 3f * num * (_v1.z - _v0.z) + 6f * (1f - t) * t * (_v2.z - _v1.z) + 3f * num2 * (_v3.z - _v2.z));
	}

	public Vector4 GetAtDistance(float distance)
	{
		float a = 0f;
		float num = 0f;
		float num2 = 2f;
		Vector3 vector = Vector3.zero;
		if (distance >= 0f)
		{
			for (int i = 0; i < _precacheDistance.Length; i++)
			{
				num = _precacheDistance[i];
				if (num >= distance)
				{
					float t = Mathf.InverseLerp(a, num, distance);
					num2 = Mathf.Lerp((float)i / (float)_precacheDistance.Length, ((float)i + 1f) / (float)_precacheDistance.Length, t);
					break;
				}
			}
		}
		if (num2 <= 1f)
		{
			vector = Eval(num2);
		}
		return new Vector4(vector.x, vector.y, vector.z, num2);
	}

	protected void PrecacheDistance()
	{
		Vector3 a = Vector3.zero;
		_precacheDistance = new float[_precacheDistanceDivisions];
		float num = 1f / (float)_precacheDistanceDivisions;
		float num2 = num;
		for (int i = 0; i < _precacheDistanceDivisions; i++)
		{
			Vector3 vector = Eval(num2);
			_precacheDistance[i] = Vector3.Distance(a, vector);
			if (i != 0)
			{
				_precacheDistance[i] += _precacheDistance[i - 1];
			}
			num2 += num;
			a = vector;
		}
	}
}
