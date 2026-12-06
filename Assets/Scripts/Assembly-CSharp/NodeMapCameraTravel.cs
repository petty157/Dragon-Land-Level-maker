using System.Collections;
using UnityEngine;

public class NodeMapCameraTravel : MonoBehaviour
{
	public delegate void Callback();

	public Callback OnPreviousMovement;

	public Callback OnFinishMovement;

	public Vector3 PositionGlobal = Vector3.zero * -1000f;

	public bool Instant;

	private void Start()
	{
		if (OnPreviousMovement != null)
		{
			OnPreviousMovement();
			OnPreviousMovement = null;
		}
		UIController.Instance.LockCamera(true);
		UIController.Instance.EnableBlockScreen(true, PopUpNewWorld.isActive);
		Vector3 vector = base.transform.position;
		if (Instant)
		{
			vector = PositionGlobal;
		}
		iTween.MoveTo(Camera.main.gameObject, iTween.Hash("position", vector, "time", 0.5f, "oncomplete", "OnReturn", "oncompletetarget", base.gameObject));
	}

	private void OnReturn()
	{
		StartCoroutine(OnReturnToDragon());
	}

	private IEnumerator OnReturnToDragon()
	{
		GameObject particle = Object.Instantiate(Resources.Load("PFX_Building_Construct"), base.transform.position, Quaternion.identity) as GameObject;
		particle.transform.ChangeLayerAndChildrens(DLUIController.GUILayer2Dynamic);
		particle.layer = DLUIController.GUILayer2Dynamic;
		float time = ((!Instant) ? 2f : 0f);
		yield return new WaitForSeconds(time);
		Object.Destroy(particle);
		OnFinish();
	}

	private void OnFinish()
	{
		if (OnFinishMovement != null)
		{
			OnFinishMovement();
			OnFinishMovement = null;
		}
		if (!PopUpNewWorld.isActive)
		{
			UIController.Instance.EnableBlockScreen(false);
		}
		if ((bool)TutorialManager.Instance && !TutorialManager.Instance.IsTutorialActive())
		{
			UIController.Instance.UnlockCamera(false);
		}
		Object.Destroy(this);
	}
}
