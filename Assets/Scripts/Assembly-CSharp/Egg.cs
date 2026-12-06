using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Egg : ISpawnerElement
{
	private void Start()
	{
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.EGGS);
		ParticleManager.Instance.CreatePoolParticles(ParticleGroup.COMBO);
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	private void OnEnable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	private void OnDisable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveEgg(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "Player")
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component != null && component.DragonMovementController.GetYSpeed() < 0f)
			{
				component.GetCollisionController().HitEnemy(null);
				component.GetComboController().IncreaseCombo();
				OnHit(component.gameObject);
			}
		}
	}

	public virtual void OnHit(GameObject player)
	{
		OnCreateCoin(player);
		GetComponent<Collider>().enabled = false;
		base.transform.parent.GetComponent<Collider>().enabled = false;
		EnemyMagnetZone componentInChildren = base.transform.parent.GetComponentInChildren<EnemyMagnetZone>();
		if ((bool)componentInChildren)
		{
			componentInChildren.GetComponent<Collider>().enabled = false;
			Object.Destroy(componentInChildren.gameObject);
		}
		Object.Destroy(base.transform.parent.gameObject, 1.5f);
	}

	private IEnumerator createObject(GameObject player)
	{
		MasterAudio.PlaySoundAndForget("LVLEggBreak");
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.EGG, base.transform.parent.position + Vector3.up * 0.5f);
		yield return new WaitForSeconds(0f);
		SpawnWithCoin(player);
	}

	private void OnCreateCoin(GameObject player)
	{
		base.transform.parent.gameObject.GetComponent<MeshRenderer>().enabled = false;
		StartCoroutine(createObject(player));
	}
}
