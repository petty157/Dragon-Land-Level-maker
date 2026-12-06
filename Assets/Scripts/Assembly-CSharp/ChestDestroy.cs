using UnityEngine;

public class ChestDestroy : MonoBehaviour
{
	public float destroyTime = 1f;

	private bool _canAnimate = true;

	private Vector3 _originalPosition;

	private float _timeCount;

	private void Start()
	{
		_originalPosition = base.transform.position;
		iTween.RotateBy(base.gameObject, iTween.Hash("y", 30f, "time", destroyTime, "easetype", "easeInOutCubic"));
	}

	private void Update()
	{
		if (_canAnimate)
		{
			_timeCount += Time.deltaTime;
			float t = _timeCount / destroyTime;
			base.transform.localScale = Vector3.Lerp(base.transform.localScale, Vector3.zero, t);
		}
		if (_canAnimate && base.transform.localScale.x <= 0.3f)
		{
			_canAnimate = false;
			ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, _originalPosition, Quaternion.LookRotation(Vector3.up));
			base.gameObject.SetActive(false);
		}
	}
}
