using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class BlockedDragon : MonoBehaviour
{
	private int _idDragonUnlocked = 1;

	private GameObject _dragonUnlocked;

	public void setIdDragonUnlocked(int id)
	{
		if (id > 0)
		{
			_idDragonUnlocked = id;
		}
		LoadDragonInCage();
	}

	private void LoadDragonInCage()
	{
		string prefabGUIName = GameData.Instance.GetDragonById(_idDragonUnlocked).PrefabGUIName;
		GameObject gameObject = Object.Instantiate(Resources.Load(prefabGUIName)) as GameObject;
		SkinEffect componentInChildren = gameObject.GetComponentInChildren<SkinEffect>();
		if ((bool)componentInChildren)
		{
			componentInChildren.LoadDefaultShader = true;
		}
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero + Vector3.up * 0.2f;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		_dragonUnlocked = gameObject;
		_dragonUnlocked.transform.ChangeLayerAndChildrens(LayerMask.NameToLayer("Default"));
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			GameObject gameObject = other.gameObject;
			gameObject.GetComponent<DragonCharacterController>().GetInputController().IgnoreInput = false;
			gameObject.GetComponent<DragonCharacterController>().DragonMovementController.DisablePad();
			Camera.main.transform.LookAt(base.transform.position - Vector3.up * 2f);
			Camera main = Camera.main;
			if (main.GetComponent<CameraOrientativeTrigger>().enabled)
			{
				main.GetComponent<CameraOrientativeTrigger>().enabled = false;
			}
			else
			{
				main.GetComponent<CameraThirdPerson>().enabled = false;
			}
			Vector3 normalized = (Camera.main.transform.position - base.transform.position).normalized;
			iTween.MoveTo(main.gameObject, iTween.Hash("position", base.transform.position + normalized * 5f + Vector3.up * 3f, "time", 2f, "oncomplete", "onDestroyCage", "oncompletetarget", base.gameObject));
			if (PrototypeHelper.CanSendFunnelBossLevel())
			{
				EventTrackerHelper.Funnel("GameEvent", EventsIds.EventCollectCageLevel4);
			}
			SharedDataDragon.Instance.DragonUnlocked = _idDragonUnlocked;
			GameController.instance.GameMode.GameWins(5f);
			MasterAudio.PlaySoundAndForget("EFFreeDragon");
		}
	}

	private void onDestroyCage()
	{
		GetComponent<MeshRenderer>().enabled = false;
		Animator componentInChildren = _dragonUnlocked.GetComponentInChildren<Animator>();
		componentInChildren.SetTrigger("LevelUp");
		GameObject gameObject = Object.Instantiate(ResourcesEx.Load("sparkCoinUnlocked"), _dragonUnlocked.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.localScale *= 4f;
	}

	private IEnumerator AppearTextUnlocked()
	{
		yield return new WaitForSeconds(1f);
		GameObject text = Object.Instantiate(Resources.Load("TextUnlocked"), _dragonUnlocked.transform.position, _dragonUnlocked.transform.rotation) as GameObject;
		text.transform.Rotate(Vector3.up * 180f);
	}
}
