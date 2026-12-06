using System;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryWalkerArizonaBoss : EnemyBehavior
{
	private enum Coreography
	{
		JUMP = 0,
		BOMBS = 1,
		TWISTERS = 2
	}

	public float JumpPreparation = 1f;

	public float JumpDuration = 1f;

	public float JumpHeight = 2f;

	public int Bombs = 10;

	public float BombRadius = 3f;

	public float TimeBTWBombs = 0.5f;

	public float TimeBeforeTwisters = 3f;

	public float TwistersRadius = 3f;

	public float TwistersTime = 10f;

	public int Twisters = 4;

	public float TwistersAngularSpeed = 60f;

	public GameObject BombPrefab;

	public GameObject TwisterPrefab;

	private Coreography _coreo;

	private Vector3 _basePos;

	private bool _preparingJump = true;

	private float _timeCounter;

	private int _bombCoutner;

	private Vector3 _startScale;

	private GameObject _dustParticles;

	private List<GameObject> _twisters;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCounter = 0f;
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
		_movement = Vector3.zero;
		ChangeCoreoState(Coreography.JUMP);
		_startScale = _baseEnemy.EnemyVisual.transform.localScale;
		_twisters = new List<GameObject>();
		_basePos = base.transform.position;
		GUIMain.Instance.ActivateBoss(_baseEnemy, "ic-enemy-walkerbattleship");
	}

	public override Vector3 GetFrameOrientation()
	{
		return _player.GetDragon().transform.position - base.transform.position;
	}

	private void FixedUpdate()
	{
		switch (_coreo)
		{
		case Coreography.JUMP:
			UpdateJump();
			break;
		case Coreography.BOMBS:
			UpdateBombs();
			break;
		case Coreography.TWISTERS:
			UpdateTwisters();
			break;
		}
	}

	private void UpdateJump()
	{
		_timeCounter += Time.deltaTime;
		if (_preparingJump)
		{
			Vector3 startScale = _startScale;
			startScale.y = Mathf.Lerp(_startScale.y, _startScale.y / 2f, _timeCounter / JumpPreparation);
			_baseEnemy.EnemyVisual.transform.localScale = startScale;
			if (_timeCounter > JumpPreparation)
			{
				_timeCounter = 0f;
				_preparingJump = false;
				_baseEnemy.EnemyVisual.transform.localScale = _startScale;
				MasterAudio.PlaySoundAndForget("GPBossJump");
			}
			return;
		}
		Vector3 basePos = _basePos;
		float num = 0f;
		if (_timeCounter < JumpDuration / 2f)
		{
			float f = _timeCounter / (JumpDuration / 2f);
			num = Mathf.Lerp(0f, 1f, Mathf.Pow(f, 1f / 3f));
		}
		else
		{
			float num2 = (_timeCounter - JumpDuration / 2f) / (JumpDuration / 2f);
			num = Mathf.Lerp(1f, 0f, num2 * num2 * num2);
		}
		basePos.y += num * JumpHeight;
		GetComponent<Rigidbody>().MovePosition(basePos);
		if (_timeCounter > JumpDuration)
		{
			UnityEngine.Object.Destroy(UnityEngine.Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, base.transform.rotation), 2f);
			ChangeCoreoState(Coreography.BOMBS);
			MasterAudio.PlaySoundAndForget("GPBossStomp");
		}
	}

	private void UpdateBombs()
	{
		_timeCounter += Time.deltaTime;
		if (_timeCounter >= TimeBTWBombs)
		{
			if (_bombCoutner < Bombs)
			{
				SpawnBomb();
				_bombCoutner++;
				_timeCounter = 0f;
			}
			else if (_timeCounter > TimeBTWBombs + TimeBeforeTwisters)
			{
				ChangeCoreoState(Coreography.TWISTERS);
			}
		}
	}

	private void UpdateTwisters()
	{
		_timeCounter += Time.deltaTime;
		if (_twisters.Count < Twisters)
		{
			MasterAudio.PlaySoundAndForget("GPElementTwister");
			for (int i = _twisters.Count; i < Twisters; i++)
			{
				SpawnTwister();
			}
		}
		for (int j = 0; j < _twisters.Count; j++)
		{
			float num = 360f / (float)_twisters.Count * (float)j;
			num += _timeCounter * TwistersAngularSpeed;
			Vector3 position = base.transform.position;
			position.x += Mathf.Sin(num * ((float)Math.PI / 180f)) * TwistersRadius;
			position.z += Mathf.Cos(num * ((float)Math.PI / 180f)) * TwistersRadius;
			_twisters[j].transform.position = position;
			Vector3 localScale = _twisters[j].transform.localScale;
			if (_timeCounter < TwistersTime / 2f)
			{
				localScale.y = Mathf.Lerp(0f, 1f, _timeCounter / 2f);
			}
			else
			{
				localScale.y = Mathf.Lerp(0f, 1f, (TwistersTime - _timeCounter) / 2f);
			}
			_twisters[j].transform.localScale = localScale;
		}
		if (_timeCounter >= TwistersTime)
		{
			for (int k = 0; k < _twisters.Count; k++)
			{
				UnityEngine.Object.Destroy(_twisters[k]);
			}
			_twisters.Clear();
			ChangeCoreoState(Coreography.JUMP);
		}
	}

	private void ChangeCoreoState(Coreography coreo)
	{
		_coreo = coreo;
		_timeCounter = 0f;
		_bombCoutner = 0;
	}

	private void SpawnBomb()
	{
		MasterAudio.PlaySoundAndForget("GPElementWallCannon");
		Vector3 position = _player.GetDragon().transform.position + _player.GetDragon().transform.forward * _player.GetDragon().DragonMovementController.GetMovementVector().magnitude * _player.GetDragon().DragonMovementController.GetMovementSpeed();
		position.y = base.transform.position.y + 20f;
		position.x += UnityEngine.Random.Range(0f - BombRadius, BombRadius);
		position.z += UnityEngine.Random.Range(0f - BombRadius, BombRadius);
		GameObject gameObject = UnityEngine.Object.Instantiate(BombPrefab, position, Quaternion.LookRotation(Vector3.down)) as GameObject;
		gameObject.SetActive(true);
	}

	private void SpawnTwister()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(TwisterPrefab);
		gameObject.SetActive(true);
		_twisters.Add(gameObject);
	}

	private void OnDestroy()
	{
		if (_twisters != null)
		{
			for (int i = 0; i < _twisters.Count; i++)
			{
				UnityEngine.Object.Destroy(_twisters[i]);
			}
		}
	}

	public override void TakesDamage(int damage)
	{
		if (_coreo == Coreography.TWISTERS)
		{
			_timeCounter = Mathf.Max(_timeCounter, TwistersTime - 2f);
		}
		DragonCharacterController dragon = _player.GetDragon();
		Vector3 vector = dragon.transform.position - base.transform.position;
		vector.y = 0f;
		vector = vector.normalized * 40f;
		dragon.DragonMovementController.AddRepelDirection(vector);
		dragon.DragonMovementController.SetYSpeed(1f);
		if (_baseEnemy.GetLifePercent() <= 0.25f)
		{
			Twisters = 2;
			TwistersTime = 6f;
			Bombs = 12;
			TimeBTWBombs = 0.5f;
			BombRadius = 0.5f;
		}
		else if (_baseEnemy.GetLifePercent() <= 0.5f)
		{
			Twisters = 3;
			TwistersTime = 7f;
			Bombs = 9;
			TimeBTWBombs = 0.75f;
			BombRadius = 1.5f;
		}
		else if (_baseEnemy.GetLifePercent() <= 0.75f)
		{
			Twisters = 4;
			TwistersTime = 8f;
			Bombs = 6;
			TimeBTWBombs = 1f;
			BombRadius = 2.5f;
		}
	}
}
