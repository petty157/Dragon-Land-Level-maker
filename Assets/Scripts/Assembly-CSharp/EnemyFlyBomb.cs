using System.Collections.Generic;
using UnityEngine;

public class EnemyFlyBomb : EnemyFly
{
	public string bombResource;

	public Transform HelperBomb;

	public float ExplosionAreaBomb = 3f;

	private Animator FlyingBombAni;

	public bool StartWithBomb = true;

	public List<float> Timings = new List<float>();

	public float TimeToRespawn = 2f;

	private bool _canRespawn = true;

	private float _deltaTimeToExplosion;

	private GameObject _bomb;

	private int _indexToThrow;

	protected override void Start()
	{
		FlyingBombAni = EnemyVisual.GetComponent<Animator>();
		base.Start();
		if (StartWithBomb)
		{
			InstantiateBomb();
			_canRespawn = false;
		}
	}

	protected override void Update()
	{
		base.Update();
		if (!IsDead())
		{
			if ((bool)GameController.instance && GameController.instance.LevelStarted)
			{
				_deltaTimeToExplosion += Time.deltaTime;
			}
			if (_deltaTimeToExplosion >= Timings[_indexToThrow % Timings.Count] && (bool)_bomb)
			{
				_indexToThrow++;
				_bomb.transform.parent = null;
				EnemyBomb component = _bomb.GetComponent<EnemyBomb>();
				component.DetachShadow();
				component.Owner = GetComponent<IEnemy>();
				component.expensiveShadow = ExpensiveShadow;
				_deltaTimeToExplosion = 0f;
				_canRespawn = true;
				Object.Destroy(_bomb, 2f);
				_bomb = null;
				FlyingBombAni.SetBool("Attack", true);
			}
			if (_deltaTimeToExplosion >= TimeToRespawn && !_bomb && _canRespawn)
			{
				_canRespawn = false;
				InstantiateBomb();
				FlyingBombAni.SetBool("Attack", false);
			}
		}
	}

	private void InstantiateBomb()
	{
		if (!IsDead() && !string.IsNullOrEmpty(bombResource))
		{
			_bomb = Object.Instantiate(Resources.Load(ResourcesFolderPathHelper.GetFullPath(bombResource, ResourcesFolderPathHelper.PROJECTILES)) as GameObject);
			_bomb.transform.parent = HelperBomb.transform;
			_bomb.GetComponent<EnemyBomb>().ExplosionArea = ExplosionAreaBomb;
			_bomb.transform.localPosition = Vector3.down * 0.5f;
			_bomb.transform.localRotation = HelperBomb.rotation;
		}
	}

	public override EnemyType GetEnemyType()
	{
		return EnemyType.BOMBER;
	}
}
