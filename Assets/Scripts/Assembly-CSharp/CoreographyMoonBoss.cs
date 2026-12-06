using System.Collections.Generic;
using SocialPoint.ObjectPool;
using UnityEngine;

public class CoreographyMoonBoss : MonoBehaviour
{
	public delegate void AddDestroyableGroundCallback(GameObject ground);

	public delegate GameObject GetGroundCallback(GameObject player, float distance);

	public delegate Vector3 GetSpawnAsteroid(GameObject player);

	public delegate void ReleaseGroundCallback(GameObject ground);

	public delegate void InstantiateProjectileCallback(bool isAsteroid, bool needApplyHeight, Vector3 positionEnd, Vector3 positionStart, GameObject groundToDestroy);

	private const float kOffsetHeightShadowInGround = 2f;

	private const float kSizeShadow = 1.6f;

	private const int kNumberStartRocks = 5;

	private const float kOffsetHeight = 10f;

	private const float kTimeSpawnShuriken = 0.5f;

	private const float kOffsetShadow = 0.01f;

	private const string kShadowName = "EnemyShadow";

	public MoonBoss Boss;

	public string NameRockPrefab = "Rock";

	public string NameAsteroidPrefab = "Asteroid";

	[SerializeField]
	public StepBossMoon[] Steps;

	public Transform NonDestroyableGround;

	public Transform SpawnProjectilesPoints;

	private List<GroundDestroyed> _groundDestroyed = new List<GroundDestroyed>();

	private List<GameObject> _groundBlockedToChosen = new List<GameObject>();

	private int _step;

	private GameObject _asteroidPrefab;

	private GameObject _rockPrefab;

	private GameObject _shadowPrefab;

	public bool StepsIsValid
	{
		get
		{
			return Steps != null;
		}
	}

	private void Start()
	{
		if (Steps.Length > 0)
		{
			for (int i = 0; i < Steps.Length; i++)
			{
				for (int j = 0; j < Steps[i].GroundToBreak.Count; j++)
				{
					_groundDestroyed.Add(new GroundDestroyed(Steps[i].GroundToBreak[j]));
				}
			}
		}
		_asteroidPrefab = Resources.Load(ResourcesFolderPathHelper.GetFullPath(NameAsteroidPrefab, ResourcesFolderPathHelper.PROJECTILES)) as GameObject;
		_asteroidPrefab.CreatePool(5);
		_rockPrefab = Resources.Load(ResourcesFolderPathHelper.GetFullPath(NameRockPrefab, ResourcesFolderPathHelper.PROJECTILES)) as GameObject;
		_rockPrefab.CreatePool(5);
		_shadowPrefab = Resources.Load(ResourcesFolderPathHelper.GetFullPath("EnemyShadow", ResourcesFolderPathHelper.ENEMY_PARTICLES)) as GameObject;
		_shadowPrefab.CreatePool(5);
		BossPresentationDialogEffect component = GetComponent<BossPresentationDialogEffect>();
		component.SetCallbackEndCinatic(InitCoregraphy);
	}

	private bool ExistInStep(GameObject ground)
	{
		List<GameObject> groundToBreak = Steps[_step].GroundToBreak;
		for (int i = 0; i < groundToBreak.Count; i++)
		{
			if (groundToBreak[i] == ground)
			{
				return true;
			}
		}
		return false;
	}

	private void AddGroundDestroyed(GameObject ground)
	{
		if (!ExistInStep(ground))
		{
			return;
		}
		for (int i = 0; i < _groundDestroyed.Count; i++)
		{
			if (_groundDestroyed[i].IsSameGameObject(ground))
			{
				_groundDestroyed[i].IsDestroyed = true;
			}
		}
		RemoveFromList(ground);
	}

	private bool IsDestroyedGround(GameObject ground)
	{
		for (int i = 0; i < _groundDestroyed.Count; i++)
		{
			if (_groundDestroyed[i].IsSameGameObject(ground))
			{
				return _groundDestroyed[i].IsDestroyed;
			}
		}
		return false;
	}

	public void InitCoregraphy()
	{
		if (StepsIsValid)
		{
			AddParameters();
			Boss.ResetBlockShoot();
			Boss.Init();
		}
	}

	private void IncrementStep()
	{
		if (!StepsIsValid)
		{
			return;
		}
		if (_step + 1 < Steps.Length)
		{
			for (int i = 0; i < Steps[_step].GroundToBreak.Count; i++)
			{
				Steps[_step + 1].GroundToBreak.Add(Steps[_step].GroundToBreak[i]);
			}
		}
		_step++;
		_step = Mathf.Min(_step, Steps.Length - 1);
		AddParameters();
	}

	private GameObject GetGround(GameObject player, float distanceMax)
	{
		GameObject gameObject = null;
		float num = 1E+09f;
		List<GameObject> groundToBreak = Steps[_step].GroundToBreak;
		for (int i = 0; i < groundToBreak.Count; i++)
		{
			float num2 = Vector3.SqrMagnitude(groundToBreak[i].transform.position - player.transform.position);
			if (groundToBreak[i].activeSelf && num2 < distanceMax * distanceMax && num2 < num && !IsDestroyedGround(groundToBreak[i]) && !_groundBlockedToChosen.Contains(groundToBreak[i]))
			{
				gameObject = groundToBreak[i];
				num = num2;
			}
		}
		_groundBlockedToChosen.Add(gameObject);
		return gameObject;
	}

	private void ReleaseGround(GameObject ground)
	{
		if (_groundBlockedToChosen.Contains(ground))
		{
			_groundBlockedToChosen.Remove(ground);
		}
	}

	private GameObject GetGroundRock(GameObject player, float distanceMax)
	{
		GameObject gameObject = null;
		float num = 1E+09f;
		for (int i = 0; i < NonDestroyableGround.childCount; i++)
		{
			GameObject gameObject2 = NonDestroyableGround.GetChild(i).gameObject;
			float num2 = Vector3.SqrMagnitude(gameObject2.transform.position - player.transform.position);
			if (num2 < num && !_groundBlockedToChosen.Contains(gameObject2))
			{
				gameObject = gameObject2;
				num = num2;
			}
		}
		_groundBlockedToChosen.Add(gameObject);
		return gameObject;
	}

	private Vector3 GetStartPoint(GameObject dragon)
	{
		if (SpawnProjectilesPoints == null || SpawnProjectilesPoints.childCount == 0)
		{
			return Vector3.zero;
		}
		float num = 1E+10f;
		Vector3 result = Vector3.zero;
		for (int i = 0; i < SpawnProjectilesPoints.childCount; i++)
		{
			Transform child = SpawnProjectilesPoints.GetChild(i);
			float num2 = Vector3.SqrMagnitude(dragon.transform.position - child.position);
			if (num2 < num)
			{
				num = num2;
				result = child.position;
			}
		}
		return result;
	}

	private void RemoveFromList(GameObject ground)
	{
		Steps[_step].GroundToBreak.Remove(ground);
	}

	private void InstantiateProjectile(bool isAsteroid, bool applyOffsetHeight, Vector3 positionEnd, Vector3 positionStart, GameObject groundToDestroy)
	{
		GameObject gameObject = null;
		gameObject = ((!isAsteroid) ? _rockPrefab.Spawn(positionStart) : _asteroidPrefab.Spawn(positionStart));
		gameObject.SetActive(true);
		Asteroid component = gameObject.GetComponent<Asteroid>();
		positionEnd = PhysicsHelper.GetGroundCollision(positionEnd, 20f, 10f);
		Vector3 vector = ((!applyOffsetHeight) ? positionEnd : (positionEnd + Vector3.up));
		float num = Random.Range(Steps[_step].ProjectileLifeTimeMin, Steps[_step].ProjectileLifeTimeMax);
		float speed = Vector3.Distance(vector, positionStart) / num;
		Vector3 normalized = (vector - positionStart).normalized;
		if ((bool)component)
		{
			GameObject gameObject2 = _shadowPrefab.Spawn(positionEnd + Vector3.up * 0.01f);
			if (!PhysicsHelper.IsGroundCollision(positionEnd + Vector3.up * 0.01f, 2f))
			{
				gameObject2.gameObject.SetActive(false);
			}
			gameObject2.transform.localScale = Vector3.one * 1.6f;
			component.Init(positionStart, normalized, speed, isAsteroid, false, gameObject2, ReleaseGround, groundToDestroy);
			gameObject.transform.rotation = Quaternion.LookRotation(normalized);
		}
	}

	private void AddParameters()
	{
		StepBossMoon stepBossMoon = Steps[_step];
		Boss.InitParameters(stepBossMoon.TimeDashAttack, stepBossMoon.NumberDashAttack, stepBossMoon.TimeBetweenDashes, stepBossMoon.DelayDash, stepBossMoon.NumAsteroidsBetweenBurst, stepBossMoon.WaitBetweenBurts, stepBossMoon.TimeMinBetweenAsteroids, stepBossMoon.TimeMaxBetweenAsteroids, stepBossMoon.TimeDelayStartAsteroids, stepBossMoon.RadiusToBreakGround, stepBossMoon.GroundToBreak.Count, stepBossMoon.NumMaxAsteroid, stepBossMoon.PercentageAsteroids, stepBossMoon.DistanceToPredictionMovement, RemoveFromList, GetGround, GetGroundRock, GetStartPoint, InstantiateProjectile, IncrementStep);
	}
}
