using UnityEngine;

public class EffectStarsDragon : MonoBehaviour
{
	private GameObject _particle;

	public void AppearParticle()
	{
		_particle = ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN_COIN, base.transform.position);
		_particle.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("GUILevel5"));
		_particle.transform.parent = base.transform;
		_particle.transform.localPosition = Vector3.zero;
		_particle.transform.localScale = Vector3.one;
	}

	private void OnDisable()
	{
		UITweener[] components = GetComponents<UITweener>();
		UITweener[] array = components;
		foreach (UITweener uITweener in array)
		{
			if (uITweener != null)
			{
				Object.Destroy(uITweener);
			}
		}
		base.transform.localScale = Vector3.one;
		base.transform.rotation = Quaternion.identity;
		if (_particle != null)
		{
			Object.Destroy(_particle);
		}
	}
}
