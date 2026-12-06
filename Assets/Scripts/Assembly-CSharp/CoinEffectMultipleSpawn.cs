using UnityEngine;

public class CoinEffectMultipleSpawn : MonoBehaviour
{
	private const float kPickDistanceSqrt = 0.5f;

	private const float kMaxTime = 0.2f;

	private const float kVelocityRad = 900f;

	private const float kFactoryScale = 12f;

	private bool _end;

	private Vector3 FollowAntiForce = Vector3.zero;

	private float _followTime;

	private float kAntiForce = 15f;

	private float kFollowForce = 200f;

	private Vector3 _localScale = Vector3.one;

	[HideInInspector]
	public ProxyPlayer Target;

	private void Start()
	{
		_localScale = base.transform.localScale;
		Vector3 vector = base.transform.position - Target.GetDragon().transform.position;
		vector.y = Mathf.Max(0f, vector.y);
		FollowAntiForce = vector + Vector3.up * Random.Range(0.3f, 0.6f) + Vector3.right * Random.Range(-0.5f, 0.5f) + Vector3.forward * Random.Range(-0.5f, 0.5f);
		FollowAntiForce = FollowAntiForce.normalized * kAntiForce;
	}

	private void Update()
	{
		if (Target == null && !_end)
		{
			_end = true;
			CherryPicked();
		}
		if (!_end)
		{
			_followTime += Time.deltaTime;
			base.transform.Rotate(Vector3.up * 900f * Time.deltaTime);
			Vector3 vector = Target.GetDragon().transform.position + Vector3.up * 0.5f - base.transform.position;
			Vector3 vector2 = FollowAntiForce;
			vector2 += vector.normalized * _followTime * kFollowForce;
			vector2 *= Time.deltaTime;
			if (vector2.sqrMagnitude > vector.sqrMagnitude)
			{
				vector2 = vector;
			}
			base.transform.position += vector2;
			base.transform.localScale = Vector3.Lerp(_localScale, Vector3.zero, Time.deltaTime * 12f);
			if (vector.sqrMagnitude < 0.5f)
			{
				CherryPicked();
			}
		}
	}

	private void CherryPicked()
	{
		_end = true;
		IGameController.IGCInstance.PlaySoundCoin();
		if ((bool)GameController.instance)
		{
			GameController.instance.CoinPicked();
		}
		if (!ScreenResolution.Instance.IsLowResolution)
		{
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.COIN, base.transform.position);
		}
		Object.DestroyImmediate(base.gameObject);
	}
}
