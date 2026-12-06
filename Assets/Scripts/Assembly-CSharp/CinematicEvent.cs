using System;
using UnityEngine;

[Serializable]
public class CinematicEvent
{
	[SerializeField]
	public int ExecutionOrder;

	[SerializeField]
	public CinematicEventController.TYPE_EVENT TypeEvent;

	[SerializeField]
	public CinematicEventController.TYPE_ANIMATION TypeAnimation = CinematicEventController.TYPE_ANIMATION.TRIGGER;

	[SerializeField]
	public GameObject Target;

	[SerializeField]
	public GameObject StartPoint;

	[SerializeField]
	public GameObject EndPoint;

	[SerializeField]
	public string AnimationToTrigger = string.Empty;

	[SerializeField]
	public string NamePrefabToInstantiate = string.Empty;

	[SerializeField]
	public Animator TargetAnimator;

	[SerializeField]
	public float DelayInit;

	[SerializeField]
	public float TimeAction = 2f;

	[SerializeField]
	public int IntValueAnimator;

	[SerializeField]
	public bool BoolValueAnimator = true;

	[SerializeField]
	public float FloatValueAnimator;

	[SerializeField]
	public MeshRenderer Mesh;

	[SerializeField]
	public Vector2 OffsetTile = Vector2.one;

	[SerializeField]
	public CinematicEventController.EASE EaseType;

	[SerializeField]
	public CinematicEventController.TYPE_SPAWN TypeSpawn;

	[SerializeField]
	public CinematicEventController.TYPE_MOVEMENT TypeMovement;

	[SerializeField]
	public CinematicEventController.TYPE_INIT_MOVEMENT TypeInitMovement;

	[SerializeField]
	public string nameEvent = string.Empty;
}
