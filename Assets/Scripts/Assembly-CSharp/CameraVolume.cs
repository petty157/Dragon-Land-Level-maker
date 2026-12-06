using UnityEngine;

public class CameraVolume : MonoBehaviour
{
	public enum StateCameraVolume
	{
		ADVENTURE = 0,
		LATERAL_ARCADE_2D = 1,
		LATERAL = 2,
		RAILS = 3,
		AUTO_SCROLL = 4,
		STATIC_CAMERA_VOLUME = 5,
		HIDEN_ROOM_FORWARD_INSIDE = 6
	}

	public StateCameraVolume TypeVolumeCamera = StateCameraVolume.LATERAL;

	public float cameraDistance = 10f;

	public float timeTransitionCameraDistance = 2f;

	public float speed = 8f;

	public float speedX = 8f;

	public float elasticity = 0.01f;

	public float elasticityTransition = 0.1f;

	public float elasticityHeight = 0.05f;

	public float tiltDegrees = 33f;

	public float OffsetHeight = 8f;

	public Vector3 OffsetCamera = Vector3.zero;

	public bool LockZ;

	public bool LockX;

	public bool LockY;

	public Transform route;

	public bool LeftDead = true;

	public bool UpDead;

	public bool DownDead;

	public bool RightDead;

	public GameObject Pivot;

	public Vector3 PivotOffset = Vector3.up * 2f;

	private void Start()
	{
		switch (TypeVolumeCamera)
		{
		case StateCameraVolume.ADVENTURE:
		{
			CameraOrientativeThirdPerson cameraOrientativeThirdPerson2 = base.gameObject.AddComponent<CameraOrientativeThirdPerson>();
			cameraOrientativeThirdPerson2.speed = speed;
			cameraOrientativeThirdPerson2.speedX = speedX;
			cameraOrientativeThirdPerson2.offsetCamera = OffsetCamera;
			cameraOrientativeThirdPerson2.TimeZoom = timeTransitionCameraDistance;
			cameraOrientativeThirdPerson2.Elasticity = elasticity;
			cameraOrientativeThirdPerson2.ElasticityTransition = elasticityTransition;
			cameraOrientativeThirdPerson2.zoom = cameraDistance;
			if (Pivot != null)
			{
				cameraOrientativeThirdPerson2.Pivot = Pivot;
				cameraOrientativeThirdPerson2.PivotOffset = PivotOffset;
			}
			break;
		}
		case StateCameraVolume.AUTO_SCROLL:
		{
			CameraRailAutomaticTrigger cameraRailAutomaticTrigger = base.gameObject.AddComponent<CameraRailAutomaticTrigger>();
			cameraRailAutomaticTrigger.TimeBetweenNodes = timeTransitionCameraDistance;
			cameraRailAutomaticTrigger.ElasticityCamera = elasticity;
			cameraRailAutomaticTrigger.Route = route;
			cameraRailAutomaticTrigger.DownDead = DownDead;
			cameraRailAutomaticTrigger.LeftDead = LeftDead;
			cameraRailAutomaticTrigger.RightDead = RightDead;
			cameraRailAutomaticTrigger.UpDead = UpDead;
			break;
		}
		case StateCameraVolume.RAILS:
		{
			CameraBlockedDepthTrigger cameraBlockedDepthTrigger = base.gameObject.AddComponent<CameraBlockedDepthTrigger>();
			cameraBlockedDepthTrigger.TimeZoom = timeTransitionCameraDistance;
			cameraBlockedDepthTrigger.Elasticity = elasticity;
			cameraBlockedDepthTrigger.ElasticityHeight = elasticityHeight;
			cameraBlockedDepthTrigger.TiltDegrees = tiltDegrees;
			cameraBlockedDepthTrigger.LockY = LockY;
			cameraBlockedDepthTrigger.HeightOffset = OffsetHeight;
			cameraBlockedDepthTrigger.CameraDistance = cameraDistance;
			break;
		}
		case StateCameraVolume.LATERAL_ARCADE_2D:
		{
			CameraOrientativeThirdPerson cameraOrientativeThirdPerson = base.gameObject.AddComponent<CameraOrientativeThirdPerson>();
			cameraOrientativeThirdPerson.offsetCamera = OffsetCamera;
			cameraOrientativeThirdPerson.TimeZoom = timeTransitionCameraDistance;
			cameraOrientativeThirdPerson.Elasticity = elasticity;
			cameraOrientativeThirdPerson.ElasticityTransition = elasticityTransition;
			cameraOrientativeThirdPerson.zoom = cameraDistance;
			break;
		}
		case StateCameraVolume.LATERAL:
		{
			CameraFollowOnVolume cameraFollowOnVolume = base.gameObject.AddComponent<CameraFollowOnVolume>();
			cameraFollowOnVolume.TiltDegrees = tiltDegrees;
			cameraFollowOnVolume.TimeZoom = timeTransitionCameraDistance;
			cameraFollowOnVolume.Elasticity = elasticity;
			cameraFollowOnVolume.LockX = LockX;
			cameraFollowOnVolume.LockY = LockY;
			cameraFollowOnVolume.LockZ = LockZ;
			cameraFollowOnVolume.CameraDistance = cameraDistance;
			cameraFollowOnVolume.ElasticityHeight = elasticityHeight;
			cameraFollowOnVolume.HeightOffset = OffsetHeight;
			break;
		}
		case StateCameraVolume.STATIC_CAMERA_VOLUME:
			base.gameObject.AddComponent<StaticCameraVolume>();
			break;
		case StateCameraVolume.HIDEN_ROOM_FORWARD_INSIDE:
		{
			CameraFollowInsideVolumeTrigger cameraFollowInsideVolumeTrigger = base.gameObject.AddComponent<CameraFollowInsideVolumeTrigger>();
			cameraFollowInsideVolumeTrigger.LockY = LockY;
			cameraFollowInsideVolumeTrigger.FollowX = LockX;
			cameraFollowInsideVolumeTrigger.OffsetHeight = OffsetHeight;
			break;
		}
		}
	}
}
