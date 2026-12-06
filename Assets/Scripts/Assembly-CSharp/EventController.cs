using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventController : MonoBehaviour
{
	public static EventController instance;

	private Dictionary<string, Vector3> CameraPosPlatform;

	private void Awake()
	{
		instance = this;
		CameraPosPlatform = new Dictionary<string, Vector3>();
		CameraPosPlatform["moving_03"] = new Vector3(55f, 29f, 12f);
		CameraPosPlatform["moving_04"] = new Vector3(-2f, 22f, 19f);
		CameraPosPlatform["moving_05"] = new Vector3(-15f, 24f, -8f);
	}

	public void EventPlatformActivate(MovingPlatform platform)
	{
		DisableAllCameraModes();
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		BasicCinematic basicCinematic = Camera.main.gameObject.AddComponent<BasicCinematic>();
		basicCinematic.position = CameraPosPlatform[platform.gameObject.name];
		basicCinematic.orientation = platform.gameObject.transform;
		StartCoroutine(ReturnCameraToNormalAfter(3f));
	}

	private IEnumerator ReturnCameraToNormalAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		BasicCinematic component = Camera.main.GetComponent<BasicCinematic>();
		if ((bool)component)
		{
			component.enabled = false;
			Object.Destroy(component);
		}
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = false;
	}

	public void LevelComplete(ProxyPlayer player)
	{
		if (MultiplayerGameController.instance != null)
		{
			if (NetworkGameController.instance != null)
			{
				LevelCompleteMultiplayer(player);
			}
			else
			{
				LevelCompleteSinglePlayer(player);
			}
		}
		else
		{
			LevelCompleteSinglePlayer(player);
		}
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController.DisablePad();
	}

	private void LevelCompleteSinglePlayer(ProxyPlayer player)
	{
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().GetInputController().IgnoreInput = true;
		DisableAllCameraModes();
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.DisableCamera();
		}
		GameObject gameObject = new GameObject("FinalCamDest");
		gameObject.transform.parent = player.GetDragon().transform;
		gameObject.transform.position = player.GetDragon().transform.position + player.GetDragon().transform.forward * 4f + Vector3.up * 1.5f;
		RotateAroundCinematic rotateAroundCinematic = Camera.main.gameObject.AddComponent<RotateAroundCinematic>();
		rotateAroundCinematic.Pivot = player.GetDragon().transform;
		rotateAroundCinematic.Destination = gameObject.transform;
		rotateAroundCinematic.Orientation = player.GetDragon().transform;
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DisableShadow();
		StartCoroutine(PlayerFinishesLevelAfter(1f));
	}

	private void LevelCompleteMultiplayer(ProxyPlayer winnerPlayer)
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		dragon.GetInputController().IgnoreInput = true;
		DisableAllCameraModes();
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.DisableCamera();
		}
		GameObject gameObject = new GameObject("FinalCamDest");
		gameObject.transform.position = dragon.transform.position + dragon.transform.forward * 4f + Vector3.up * 1.5f;
		RotateAroundCinematic rotateAroundCinematic = Camera.main.gameObject.AddComponent<RotateAroundCinematic>();
		rotateAroundCinematic.Pivot = dragon.transform;
		rotateAroundCinematic.Destination = gameObject.transform;
		rotateAroundCinematic.Orientation = dragon.transform;
		bool flag = IGameController.IGCInstance.Is2DLevel || (bool)Camera.main.GetComponent<CameraRailAutomatic>();
		if ((bool)GameController.instance && flag)
		{
			rotateAroundCinematic.HorizontalDeltaIncrement = 10f;
		}
		IGameController.IGCInstance.LevelEnd(true);
	}

	private IEnumerator PlayerFinishesLevelAfter(float seconds)
	{
		yield return new WaitForSeconds(seconds);
		IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().SetAnimatorTrigger("LevelUp");
	}

	private void DisableAllCameraModes()
	{
		CameraThirdPerson component = Camera.main.GetComponent<CameraThirdPerson>();
		if ((bool)component)
		{
			component.enabled = false;
		}
		SecondCameraThirdPerson component2 = Camera.main.GetComponent<SecondCameraThirdPerson>();
		if ((bool)component2)
		{
			component2.enabled = false;
		}
		CameraFixedOrientation component3 = Camera.main.GetComponent<CameraFixedOrientation>();
		if ((bool)component3)
		{
			component3.enabled = false;
		}
		CameraOrientativeTrigger component4 = Camera.main.GetComponent<CameraOrientativeTrigger>();
		if ((bool)component4)
		{
			component4.enabled = false;
		}
	}
}
