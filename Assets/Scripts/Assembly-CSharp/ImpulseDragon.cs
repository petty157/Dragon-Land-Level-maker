using System;
using System.Collections;
using UnityEngine;

public class ImpulseDragon : MonoBehaviour
{
	public float timeFly = 7f;

	public float offsetPositionUp = 60f;

	public float offsetPositionForward = 40f;

	private bool _flare;

	private bool _isFirstEnter = true;

	private bool _isFirstEnterFlare = true;

	private bool _flared;

	private ProxyPlayer _dCC;

	public bool Flare
	{
		get
		{
			return _flare;
		}
		set
		{
			_flare = value;
		}
	}

	private void Start()
	{
		ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(GameObject.FindGameObjectWithTag("Player").GetComponent<DragonCharacterController>());
		_dCC = proxyPlayer;
	}

	private void Update()
	{
		if (_flare)
		{
			StartCoroutine(onFlared());
		}
	}

	private bool isInsideCone(Transform player)
	{
		float num = Mathf.Cos((float)Math.PI / 6f);
		Vector3 normalized = (base.transform.position - player.position).normalized;
		return Vector3.Dot(player.forward, normalized) > num;
	}

	public IEnumerator onFlared()
	{
		if (isInsideCone(_dCC.GetDragon().transform) && Vector3.Distance(_dCC.GetDragon().transform.position, base.transform.position) > 4f && _isFirstEnterFlare)
		{
			ParticleSystem p = base.transform.Find("particle").GetComponent<ParticleSystem>();
			_isFirstEnterFlare = false;
			yield return new WaitForSeconds(1.5f);
			_flared = true;
			p.startColor = Color.white;
		}
	}

	private IEnumerator onStartJump()
	{
		ParticleSystem p = base.transform.Find("particle").GetComponent<ParticleSystem>();
		p.startSpeed *= 3f;
		p.maxParticles *= 3;
		p.emissionRate *= 3f;
		yield return new WaitForSeconds(2f);
		GameObject g = UnityEngine.Object.Instantiate(ResourcesEx.Load("ImpactPlatformFlare")) as GameObject;
		g.transform.position = p.transform.position + Vector3.up * 3f;
		base.transform.parent.GetComponent<MeshCollider>().enabled = false;
		_dCC.GetDragon().transform.rotation = base.transform.rotation;
		iTween.MoveTo(_dCC.GetDragon().gameObject, iTween.Hash("position", _dCC.GetDragon().transform.position + Vector3.up * offsetPositionUp + _dCC.GetDragon().transform.forward * offsetPositionForward, "time", timeFly, "oncomplete", "onRestoreControl", "oncompletetarget", base.gameObject, "easetype", "easeOutQuad"));
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player" && _isFirstEnter && _flared)
		{
			_isFirstEnter = false;
			StartCoroutine(onStartJump());
		}
	}

	private void OnAdvance()
	{
		iTween.MoveTo(_dCC.GetDragon().gameObject, iTween.Hash("position", _dCC.GetDragon().transform.position, "time", 3f, "oncomplete", "onRestoreControl", "oncompletetarget", base.gameObject, "easetype", "easeOutQuad"));
	}

	private void onRestoreControl()
	{
		base.transform.parent.GetComponent<MeshCollider>().enabled = true;
	}
}
