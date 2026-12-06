using UnityEngine;

public class PlatformDisappearParameters : MonoBehaviour
{
	public bool HaveTriggerAsigned;

	public float time = 2f;

	public Transform parentPath;

	public bool PlayerCanPositioned = true;

	public BoxCollider PlatformCollider;

	public Vector3 shakePosition;

	public float timeWaitingBeforeDisappearPlatform;

	public float timeShaking;

	public float DelayTimeAppear = 2f;
}
