using System;
using UnityEngine;

public class CoreographySamurai : MonoBehaviour
{
	[Serializable]
	public class Step
	{
		[SerializeField]
		public float StaticRotationTime = 2f;

		[SerializeField]
		public float JumpToCenterTime = 2f;

		[SerializeField]
		public float PrechargeTime = 2f;

		[SerializeField]
		public float AccelTime = 2f;

		[SerializeField]
		public float ChargeSpeed = 10f;

		[Tooltip("Degrees rotated by the enemy per frame")]
		[SerializeField]
		public float RotationInCharge = 5f;

		[Tooltip("-1 is infinite, 0 straight line, 1 chases player 1 second")]
		[SerializeField]
		public float TimeChasePlayer;

		[SerializeField]
		public float TimeStunned = 2f;

		[SerializeField]
		public float DelayBeforeTwister = 2f;

		[SerializeField]
		public float FadeTwisterTime = 2f;

		[SerializeField]
		public int NumberShurikensPerWave = 8;

		[SerializeField]
		public int NumberWaves = 1;

		[SerializeField]
		public int NumberShurikensPerWaveFollowingPlayer = 4;

		[SerializeField]
		public int NumberWavesFollowingPlayer = 2;

		[SerializeField]
		[Tooltip("0, all at same time. 0,2 small delay between them")]
		public float DelayBetweenShurikens = 0.5f;

		[SerializeField]
		public float DelayBetweenWaves = 2f;

		[SerializeField]
		public float DelayBetweenShurikensFollowPlayer = 0.5f;

		[SerializeField]
		public float DelayBetweenWavesFollowPlayer = 2f;

		[SerializeField]
		public bool AimPlayer;

		[SerializeField]
		public float VelocityShuriken = 7f;

		[SerializeField]
		public float LifeTimeShuriken = 3f;
	}

	public delegate bool ChargingShuriken(bool followPlayer);

	private const float kTimeSpawnShuriken = 0.5f;

	public SamuraiBoss Samurai;

	public string NamePrefabProjectile = "Shuriken";

	public GameObject Walls;

	[SerializeField]
	public Step[] Steps;

	public GameObject EndPositionTarget;

	private int _step;

	private Vector3 _endPosition = Vector3.zero;

	private bool _spawnShurikens = true;

	private float _deltaTime;

	private int _maxShurikens;

	public bool StepsIsValid
	{
		get
		{
			return Steps != null;
		}
	}

	private void Start()
	{
		BossPresentationDialogEffect component = GetComponent<BossPresentationDialogEffect>();
		component.SetCallbackEndCinatic(InitCoregraphy);
		SetMaxShurikens();
	}

	private void SetMaxShurikens()
	{
		if (StepsIsValid)
		{
			for (int i = 0; i < Steps.Length; i++)
			{
				_maxShurikens = Mathf.Max(_maxShurikens, Steps[i].NumberShurikensPerWave);
			}
		}
	}

	public void InitCoregraphy()
	{
		if (StepsIsValid)
		{
			Walls.SetActive(true);
			_endPosition = EndPositionTarget.transform.position;
			_endPosition = PhysicsHelper.GetGroundCollision(_endPosition, 10f);
			AddParameters();
			Samurai.Init();
		}
	}

	private bool NeedSpawnShuriken(bool followPlayer)
	{
		return (followPlayer && Steps[_step].NumberWavesFollowingPlayer > 0) || (!followPlayer && Steps[_step].NumberWaves > 0);
	}

	private void IncrementStep()
	{
		if (StepsIsValid)
		{
			_step++;
			_step = Mathf.Min(_step, Steps.Length - 1);
			AddParameters();
		}
	}

	private void AddParameters()
	{
		Step step = Steps[_step];
		Samurai.InitParameters(step.NumberShurikensPerWave, step.NumberWaves, step.NumberShurikensPerWaveFollowingPlayer, step.NumberWavesFollowingPlayer, step.PrechargeTime, step.StaticRotationTime, step.JumpToCenterTime, step.ChargeSpeed, step.AccelTime, step.RotationInCharge, step.TimeChasePlayer, step.DelayBeforeTwister, step.FadeTwisterTime, step.DelayBetweenWaves, step.DelayBetweenShurikens, step.AimPlayer, step.DelayBetweenWavesFollowPlayer, step.DelayBetweenShurikensFollowPlayer, NamePrefabProjectile, step.VelocityShuriken, step.LifeTimeShuriken, step.TimeStunned, _endPosition, IncrementStep, NeedSpawnShuriken);
	}

	private void Update()
	{
		if (!_spawnShurikens)
		{
			return;
		}
		if (!StepsIsValid)
		{
			_spawnShurikens = false;
			return;
		}
		_deltaTime += Time.deltaTime;
		if (_deltaTime > 0.5f)
		{
			_deltaTime = 0f;
			_spawnShurikens = Samurai.SpawnShurikenInPool(_maxShurikens, NamePrefabProjectile);
		}
	}
}
