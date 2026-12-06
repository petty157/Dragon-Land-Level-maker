using DarkTonic.MasterAudio;
using SocialPoint.ObjectPool;
using UnityEngine;

public class WallCannonGenericSpawnerTrap : WallCannonTrap
{
	[Tooltip(" Rotation Speed")]
	public Vector3 RotationSpeed = Vector3.up;

	[Tooltip("Explote")]
	public bool Explote = true;

	[Tooltip("Need spawn Shadow")]
	public bool ProjectileWithShadow = true;

	private void Start()
	{
		Init();
	}

	protected override void Init()
	{
		string text = NameObjectToShoot;
		if (!ProjectileWithShadow)
		{
			text += "_noShadow";
		}
		text = ResourcesFolderPathHelper.GetFullPath(text, ResourcesFolderPathHelper.PROJECTILES);
		Ball = Resources.Load(text) as GameObject;
		if ((bool)Ball)
		{
			Ball.CreatePool(1);
		}
	}

	private void Update()
	{
		CheckState();
	}

	protected override void SpawnFireball()
	{
		if (SpawnerAnchor != null && Ball != null)
		{
			GameObject gameObject = Ball.Spawn(SpawnerAnchor.transform.position);
			GenericProjectile component = gameObject.GetComponent<GenericProjectile>();
			if ((bool)component)
			{
				component.transform.rotation = base.transform.rotation;
				component.Direction = SpawnerAnchor.transform.forward;
				component.transform.localScale = Vector3.one * CannonBallScale;
				component.AliveTime = LifeTime;
				component.Speed = Speed;
				component.EulerRotation = RotationSpeed;
				component.Explosion = Explote;
				SelectSoundExplosion(component.typeExplosion);
			}
			Shadow component2 = component.GetComponent<Shadow>();
			if ((bool)component2)
			{
				component2.UpdateEveryFrames = BallShadowUpdateFrameRate;
				component2.DelayPositionShadow = component.DelayToAppearShadow;
			}
		}
	}

	private void SelectSoundExplosion(TypeExplosion typeExplosion)
	{
		switch (typeExplosion)
		{
		case TypeExplosion.CANNON:
			MasterAudio.PlaySound3DAtVector3AndForget("GPElementWallCannon", base.transform.position);
			break;
		}
	}
}
