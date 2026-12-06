using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class DynamicBoxRewardRoom : Box
{
	public bool HasMagnet = true;

	public Animator animator;

	private ProxyPlayer _targetHit;

	private ResourceData _resourceData;

	private void Start()
	{
		IdBox = TypeBox.Dynamic;
		if (HasMagnet)
		{
			GameObject gameObject = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("BoxMagnetZone", ResourcesFolderPathHelper.BOXES)), base.transform.parent.position, base.transform.parent.rotation) as GameObject;
			gameObject.transform.parent = base.transform.parent;
			gameObject.transform.position -= Vector3.up * 2f;
		}
	}

	public void InitAnimation(int id)
	{
		StartCoroutine(OnInitAnimation(id));
	}

	private IEnumerator OnInitAnimation(int id)
	{
		yield return new WaitForSeconds((float)id * 0.2f);
	}

	protected override void OnHit()
	{
		if (!_destroyed)
		{
			base.OnHit();
			Init();
			if (_targetHit != null && base.transform.up.y < 0f)
			{
				_targetHit.GetDragon().GetComponent<DragonCharacterController>().DragonMovementController.JumpInstant(_targetHit.GetDragon().GetComponent<DragonCharacterController>().DragonMovementController.kJumpSpeedInstant);
			}
			StartCoroutine(OnDestroyBox());
			StartCoroutine(OnSpawn());
		}
	}

	private IEnumerator OnSpawn()
	{
		yield return new WaitForSeconds(timeRebount / 2f);
		GameRoomRewardController.instance.BreakBox(base.transform.position);
	}

	protected virtual IEnumerator OnDestroyBox()
	{
		yield return new WaitForSeconds(timeRebount);
		EventDelegate.Execute(OnBoxHit);
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak");
		MasterAudio.PlaySoundAndForget("EFSmoke");
		Object.Destroy(Object.Instantiate(Resources.Load("Particle giftbox break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		Object.Destroy(Object.Instantiate(Resources.Load("PFX_giftbox_appears"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 2f);
		Object.Destroy(base.transform.parent.gameObject);
	}

	public override void InstantlyDestroy()
	{
		base.InstantlyDestroy();
		MasterAudio.PlaySoundAndForget("GPElementBoxBreak");
		MasterAudio.PlaySoundAndForget("EFSmoke");
		Object.Destroy(Object.Instantiate(Resources.Load("Particle giftbox break"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 3f);
		Object.Destroy(Object.Instantiate(Resources.Load("PFX_giftbox_appears"), base.transform.parent.position, Quaternion.LookRotation(Vector3.up)), 2f);
		Object.Destroy(base.transform.parent.gameObject);
	}

	private void FixedUpdate()
	{
		UpdatePhysicMovement();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!_hit && other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component.DragonMovementController.GetYSpeed() > 0f)
			{
				ProxyPlayer proxyPlayer = IGameController.IGCInstance.GetProxyPlayer(component);
				_targetHit = proxyPlayer;
				OnHit();
			}
		}
	}

	public override void OnHitPlayer(bool isPhysicAttack = true)
	{
		_targetHit = IGameController.IGCInstance.PlayerControllerProxyRef;
		OnHit();
	}

	protected override void OnFinishActionMovementBox()
	{
		_targetHit = null;
	}

	private void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player") && base.transform.up.y > 0f)
		{
			other.GetComponent<DragonCharacterController>().DragonMovementController.ImpactForceHeight(0f, true);
		}
	}
}
