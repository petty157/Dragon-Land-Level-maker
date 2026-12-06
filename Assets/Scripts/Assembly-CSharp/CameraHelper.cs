using UnityEngine;
using UnityEngine.SceneManagement;

public static class CameraHelper
{
	public static void CameraThirdPersonWithoutRefresh()
	{
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		DesactivateOrientative();
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
	}

	public static void CameraFixedOrientationTriggerWithoutRefresh()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		UpdateTriggersCamera(true);
	}

	public static void CameraThirdPerson()
	{
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		DesactivateOrientative();
		DesactivateSplineCamera();
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		Camera.main.GetComponent<CameraThirdPerson>().setKinematic(false);
		GameObject.FindGameObjectWithTag("GameController").GetComponent<GameController>().LevelStart();
	}

	public static void ChangeCameraToThirdCamera()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = true;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		UpdateTriggersCamera(false);
	}

	public static void CameraThirdPerson2()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		DesactivateOrientative();
		DesactivateSplineCamera();
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = true;
	}

	public static void CameraSpline()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		DesactivateOrientative();
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		Camera.main.GetComponent<SplineCamera>().enabled = true;
	}

	public static void CameraFixedOrientation()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		DesactivateOrientative();
		DesactivateSplineCamera();
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = true;
	}

	public static void CameraFixedOrientationTrigger()
	{
		Camera.main.GetComponent<CameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<SecondCameraThirdPerson>().enabled = false;
		Camera.main.GetComponent<CameraFixedOrientation>().enabled = false;
		DesactivateSplineCamera();
		UpdateTriggersCamera(true);
	}

	private static void DesactivateSplineCamera()
	{
		if (SceneManager.GetActiveScene().name == "Level0Tutorial")
		{
			Camera.main.GetComponent<SplineCamera>().enabled = false;
		}
	}

	private static void DesactivateOrientative()
	{
		if ((bool)Object.FindObjectOfType<NetworkGameController>())
		{
			Camera.main.GetComponent<CameraOrientativeTrigger>().ActivateTriggers = false;
			Camera.main.GetComponent<CameraOrientativeTrigger>().enabled = false;
			UpdateTriggersCamera(false);
		}
	}

	public static void UpdateTriggersCamera(bool active)
	{
		CameraOrientativeThirdPerson[] array = Object.FindObjectsOfType<CameraOrientativeThirdPerson>();
		CameraOrientativeThirdPerson[] array2 = array;
		foreach (CameraOrientativeThirdPerson cameraOrientativeThirdPerson in array2)
		{
			Collider collider = GetCollider(cameraOrientativeThirdPerson.transform);
			if (collider != null)
			{
				collider.enabled = active;
			}
		}
		CameraRailTrigger[] array3 = Object.FindObjectsOfType<CameraRailTrigger>();
		CameraRailTrigger[] array4 = array3;
		foreach (CameraRailTrigger cameraRailTrigger in array4)
		{
			Collider collider2 = GetCollider(cameraRailTrigger.transform);
			if (collider2 != null)
			{
				collider2.enabled = active;
			}
		}
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.EnabledTriggersCamera(active);
		}
	}

	private static Collider GetCollider(Transform child)
	{
		if (child == null)
		{
			return null;
		}
		if (child.GetComponent<Collider>() != null)
		{
			return child.GetComponent<Collider>();
		}
		if (child.childCount > 0 && child.GetChild(0) != null)
		{
			return child.GetChild(0).GetComponent<Collider>();
		}
		return null;
	}

	public static void PrepareWaterCamera(ProxyPlayer player, bool enabled)
	{
		if ((bool)Camera.main.transform.GetComponent<CameraOrientativeTrigger>())
		{
			Camera.main.transform.GetComponent<CameraOrientativeTrigger>().SetWaterCamera(player, enabled);
		}
	}

	public static void PrepareCamerasByWaterDead(ProxyPlayer player, bool needChangeCamera)
	{
		if ((bool)CameraController.Instance && CameraController.Instance.IsCameraScroll())
		{
			CameraController.Instance.SetDeadByCamera();
		}
		if ((bool)CameraController.Instance && needChangeCamera)
		{
			CameraController.Instance.PrepareCameraDead(player);
		}
	}

	public static void RestoreKinematicCamera(bool needChangeCamera)
	{
		if (needChangeCamera && !CameraController.Instance && (bool)Camera.main.transform.GetComponent<CameraOrientativeTrigger>())
		{
			Camera.main.transform.GetComponent<CameraOrientativeTrigger>().CanApplyKinematic = false;
		}
	}

	public static void RestoreTriggerCameraOld(bool needChangeCamera)
	{
		bool flag = !CameraController.Instance;
		if (needChangeCamera && (bool)Camera.main.GetComponent<CameraThirdPerson>() && Camera.main.GetComponent<CameraThirdPerson>().enabled && flag)
		{
			CameraFixedOrientationTriggerWithoutRefresh();
		}
		else if ((bool)CameraController.Instance)
		{
			CameraController.Instance.SwitchToBoundedCameraTrigger();
		}
	}

	public static void RestoreTriggerCameraRevive()
	{
	}

	public static void RestoreParametersCameraScrolling()
	{
		bool flag = false;
		if ((bool)CameraController.Instance)
		{
			CameraController.Instance.RestoreParameters();
			if (CameraController.Instance.IsCameraScroll())
			{
				CameraController.Instance.SetCameraDead(false);
			}
		}
	}

	public static bool IsCameraScroll()
	{
		bool result = false;
		if ((bool)CameraController.Instance)
		{
			return CameraController.Instance.IsCameraScroll();
		}
		return result;
	}
}
