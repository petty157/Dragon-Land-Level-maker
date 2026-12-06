using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class EnemyChallengeDoor : MonoBehaviour
{
	public string effectParticleOpen;

	public List<IEnemy> EnemyList;

	public Collider Blocker;

	private bool _opened;

	private void Update()
	{
		if (!_opened && AreAllEnemiesDead())
		{
			_opened = true;
			OpenDoor();
		}
	}

	private bool AreAllEnemiesDead()
	{
		for (int i = 0; i < EnemyList.Count; i++)
		{
			if (EnemyList[i] != null)
			{
				return false;
			}
		}
		return true;
	}

	private void OpenDoor()
	{
		MasterAudio.PlaySound3DAtVector3("LVLElementalDoor", base.transform.position);
		base.transform.parent.Find("PRP_Elemental_Gate").GetComponent<Animator>().SetTrigger("open");
		StartCoroutine(OnThrowParticle());
		Object.Destroy(base.gameObject, 3.5f);
	}

	private IEnumerator OnThrowParticle()
	{
		yield return new WaitForSeconds(2.5f);
		Object.Instantiate(Resources.Load(effectParticleOpen) as GameObject, base.transform.parent.Find("PRP_Elemental_Gate").position + Vector3.up * 1.5f, Quaternion.identity);
		Blocker.gameObject.SetActive(false);
	}
}
