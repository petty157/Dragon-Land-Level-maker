using UnityEngine;

public class CameraFollowInsideVolume : CameraDragonLand
{
	private float _elasticity = 0.1f;

	private CameraFollowInsideVolumeTrigger _volume;

	private float _height;

	private float _forwardDistance;

	private float _distanceCameraDragon;

	private float _offsetHeight;

	private bool _lockY;

	private bool _followX;

	private Vector3 _forwardToPlayer = Vector3.zero;

	public void SetVolume(CameraFollowInsideVolumeTrigger volume)
	{
		_lockY = volume.LockY;
		_followX = volume.FollowX;
		_offsetHeight = volume.OffsetHeight;
		_volume = volume;
		Transform dummyPoint = CameraController.Instance.GetDummyPoint();
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		if ((bool)dummyPoint)
		{
			_height = dummyPoint.position.y + _offsetHeight;
			_forwardDistance = Vector3.Distance(dummyPoint.position, dragon.transform.position);
			_forwardToPlayer = (dragon.transform.position - dummyPoint.position).normalized;
			base.transform.rotation = dummyPoint.rotation;
			_distanceCameraDragon = base.transform.position.y - dragon.transform.position.y;
		}
		else
		{
			_height = base.transform.position.y + _offsetHeight;
			_forwardDistance = Vector3.Distance(base.transform.position, dragon.transform.position);
			_forwardToPlayer = (dragon.transform.position - base.transform.position).normalized;
			_distanceCameraDragon = base.transform.position.y - dragon.transform.position.y;
		}
	}

	private void UpdateCameraFixed()
	{
		Vector3 position = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position;
		Vector3 position2 = Camera.main.transform.position;
		position2.y = position.y;
		Vector3 vector = position - position2;
		Vector3 vector2 = Vector3.Project(vector, Camera.main.transform.right);
		position2 = Camera.main.transform.position;
		Vector3 b = Camera.main.transform.position + vector2;
		if (_lockY)
		{
			b.y = _height;
		}
		else
		{
			b.y = _distanceCameraDragon + position.y + _offsetHeight;
		}
		Vector3 position3 = Vector3.Lerp(position2, b, _elasticity);
		position3.y = Mathf.Lerp(position2.y, b.y, _elasticity);
		base.transform.position = position3;
	}

	private void UpdateCameraForward()
	{
		Vector3 position = Camera.main.transform.position;
		Vector3 b = -_forwardToPlayer * _forwardDistance + IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().transform.position + _offsetHeight * Vector3.up;
		Vector3 position2 = Vector3.Lerp(position, b, _elasticity);
		if (_lockY)
		{
			position2.y = _height;
		}
		base.transform.position = position2;
	}

	private void FixedUpdate()
	{
		if ((bool)_volume)
		{
			if (_volume.IsInside())
			{
				UpdateCameraForward();
			}
			else if (_followX)
			{
				UpdateCameraFixed();
			}
		}
	}
}
