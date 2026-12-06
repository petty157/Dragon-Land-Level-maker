using System.Collections;
using UnityEngine;

public class EnemyPuffAuras : MonoBehaviour
{
	private const float kOffsetHeightStandard = 0.05f;

	private const float kOffsetHeightFlyers = 0.65f;

	private GameObject _particle;

	private void OnEnable()
	{
		if (!_particle)
		{
			StartCoroutine(OnShowParticle());
		}
	}

	private IEnumerator OnShowParticle()
	{
		yield return new WaitForSeconds(0.1f);
		if (!_particle)
		{
			EnableParticle();
		}
	}

	private void EnableParticle()
	{
		_particle = Object.Instantiate(Resources.Load("PFX_SpecialItem_Hint")) as GameObject;
		_particle.transform.parent = base.transform;
		_particle.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("TransparentFX"));
		RaycastHit hit;
		if (PhysicsHelper.DetectShadowPosition(base.transform, out hit))
		{
			if ((bool)base.gameObject.GetComponent<EnemyFly>())
			{
				_particle.transform.localPosition = -Vector3.up * 0.65f;
			}
			else if (base.gameObject.name.Contains("EN_"))
			{
				_particle.transform.localPosition = Vector3.up * 0.05f;
			}
			else
			{
				_particle.transform.localPosition = Vector3.zero;
			}
		}
		Shadow componentInChildren = GetComponentInChildren<Shadow>();
		if ((bool)componentInChildren)
		{
			Object.Destroy(componentInChildren);
		}
	}
}
