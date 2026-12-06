using DarkTonic.MasterAudio;
using UnityEngine;

public class EggPenguin : Egg
{
	public enum TypeEggEnum
	{
		NONE = 0,
		PENGUIN = 1,
		BOMB = 2
	}

	private CoreographyPenguin.NeedOverrideEgg _needOverrideEgg;

	private CoreographyPenguin.OverrideEgg _callbackOverrideEgg;

	private CoreographyPenguin.BreakEggs _breakEgg;

	private CoreographyPenguin.CallbackBombCreate _callbackCreateBomb;

	private CoreographyPenguin.CallbackBombDestroy _callbackDestroyBomb;

	private PenguinBoss.BossCanDestroyEgg _canDestroyEggs;

	private EnemyKickingBomb.RemoveKickingBall _callbackRemoveKickingBomb;

	private EnemyKickingBomb.AddKickingBall _callbackAddKickingBomb;

	private bool _spawned;

	public TypeEggEnum TypeEgg = TypeEggEnum.PENGUIN;

	public GameObject TargetBomb;

	public void Init(TypeEggEnum typeEgg, CoreographyPenguin.NeedOverrideEgg needOverrideEgg, CoreographyPenguin.OverrideEgg callbackOverrideNeeg, CoreographyPenguin.BreakEggs callbackBreakEgg, CoreographyPenguin.CallbackBombCreate callbackCreateBomb, CoreographyPenguin.CallbackBombDestroy callbackDestroyBomb, PenguinBoss.BossCanDestroyEgg canDestroyEggs, EnemyKickingBomb.RemoveKickingBall callbackRemoveKickingBomb, EnemyKickingBomb.AddKickingBall callbackAddKickingBomb)
	{
		TypeEgg = typeEgg;
		_needOverrideEgg = needOverrideEgg;
		_callbackOverrideEgg = callbackOverrideNeeg;
		_breakEgg = callbackBreakEgg;
		_callbackCreateBomb = callbackCreateBomb;
		_callbackDestroyBomb = callbackDestroyBomb;
		_canDestroyEggs = canDestroyEggs;
		_callbackRemoveKickingBomb = callbackRemoveKickingBomb;
		_callbackAddKickingBomb = callbackAddKickingBomb;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 0.5f);
	}

	public void Init(TypeEggEnum typeEgg)
	{
		TypeEgg = typeEgg;
	}

	private void Start()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	private void OnEnable()
	{
		_spawned = false;
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.AddEgg(this);
		}
	}

	private void OnDisable()
	{
		if ((bool)IGameController.IGCInstance)
		{
			IGameController.IGCInstance.RemoveEgg(this);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			DragonCharacterController component = other.GetComponent<DragonCharacterController>();
			if (component.DragonMovementController.GetYSpeed() <= 0f)
			{
				MasterAudio.PlaySoundAndForget("LVLEggBreak");
				BreakEgg(other.gameObject);
				component.DragonMovementController.ResetJumpCounterAir();
				component.DragonMovementController.JumpOverride(1f);
				component.DragonComboController.EggDestroyed();
			}
		}
		else if (other.CompareTag("Enemy") && other.GetComponent<IEnemy>().Tier == IEnemy.EnemyTier.TBOSS && (_canDestroyEggs == null || _canDestroyEggs()))
		{
			DestroyEgg();
		}
	}

	public void OverrideEgg()
	{
		if (_needOverrideEgg != null && _needOverrideEgg())
		{
			TypeEggEnum typeEggEnum = _callbackOverrideEgg();
			if (typeEggEnum != TypeEggEnum.NONE)
			{
				TypeEgg = typeEggEnum;
			}
		}
	}

	public override void OnHit(GameObject player)
	{
		BreakEgg(player);
	}

	public void DestroyEgg()
	{
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 0.5f);
		if (_breakEgg != null)
		{
			_breakEgg(this);
		}
	}

	public void BreakEgg(GameObject other)
	{
		if (_spawned)
		{
			return;
		}
		_spawned = true;
		ParticleManager.Instance.SpawnParticle(ParticleManager.ParticleType.SPAWN, base.transform.position + Vector3.up * 0.5f);
		OverrideEgg();
		if (TypeEgg == TypeEggEnum.BOMB)
		{
			EnemyKickingBomb enemyKickingBomb = null;
			if (_callbackAddKickingBomb != null)
			{
				enemyKickingBomb = _callbackAddKickingBomb();
				enemyKickingBomb.transform.position = base.transform.position;
				enemyKickingBomb.transform.rotation = Quaternion.identity;
			}
			else
			{
				enemyKickingBomb = (Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Kicking_Bomb", ResourcesFolderPathHelper.ENEMY)), base.transform.position, Quaternion.identity) as GameObject).GetComponent<EnemyKickingBomb>();
			}
			Vector3 targetPoint = ((!(TargetBomb != null)) ? (other.transform.position + other.transform.forward * 20f) : TargetBomb.transform.position);
			enemyKickingBomb.Init(1.5f, 6f, 15f, 8f, targetPoint, base.transform.position, 75f, null, _callbackRemoveKickingBomb, _callbackRemoveKickingBomb == null);
			enemyKickingBomb.SetAffectPlayer(false);
			if (_callbackDestroyBomb != null)
			{
				enemyKickingBomb.SetCallbackKickingBomb(_callbackDestroyBomb);
			}
			if (_callbackCreateBomb != null)
			{
				_callbackCreateBomb(enemyKickingBomb);
			}
		}
		else if (TypeEgg == TypeEggEnum.PENGUIN)
		{
			RoamBehavior component = (Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath("Enemy_Walker_Penguin_Tier1", ResourcesFolderPathHelper.ENEMY)), base.transform.position, Quaternion.identity) as GameObject).GetComponent<RoamBehavior>();
			component.CanFall = false;
			component.RandomPath = true;
			component.RoamRadius = 5f;
		}
		if (_breakEgg != null)
		{
			_breakEgg(this);
		}
		else
		{
			Object.Destroy(base.gameObject);
		}
	}
}
