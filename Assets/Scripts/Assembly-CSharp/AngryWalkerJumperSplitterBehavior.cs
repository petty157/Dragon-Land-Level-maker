using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryWalkerJumperSplitterBehavior : EnemyBehavior
{
	private const float kMaxRandomRadiusTarget = 5f;

	private const float kMaxDistanceTarget = 5f;

	public float JumpPreparation = 1f;

	public float JumpDuration = 1f;

	public float JumpDistance = 2f;

	public float JumpHeight = 2f;

	public float JumpsDelay = 1f;

	public float RandomRadius = 1f;

	public float RandomTime = 0.2f;

	private GameObject _centerTarget;

	private Vector3 _jumpStart;

	private Vector3 _jumpEnd;

	private bool _preparingJump = true;

	private float _timeCounter;

	private bool _waiting = true;

	private Vector3 _startScale;

	private Vector3 _direction;

	private float _jumpDuration;

	[HideInInspector]
	public float HorizontalPlaneY = 11.652f;

	private GameObject _dustParticles;

	private void Start()
	{
		_startScale = _baseEnemy.EnemyVisual.transform.localScale;
	}

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		_timeCounter = 0f;
		if (_centerTarget == null)
		{
			_centerTarget = GameObject.Find("BossCenter");
		}
		MasterAudio.PlaySoundAndForget("GPEnemyAlert");
		PrepareToChase();
	}

	private void FixedUpdate()
	{
		if (_baseEnemy.UseGravity)
		{
			_baseEnemy.UseGravity = false;
		}
		if (_waiting || _baseEnemy.IsDead())
		{
			return;
		}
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
		Vector3 position = Vector3.Lerp(_jumpStart, _jumpEnd, _timeCounter / _jumpDuration);
		float num = 0f;
		if (_timeCounter < _jumpDuration / 2f)
		{
			float f = _timeCounter / (_jumpDuration / 2f);
			num = Mathf.Lerp(0f, 1f, Mathf.Pow(f, 1f / 3f));
		}
		else
		{
			float num2 = (_timeCounter - _jumpDuration / 2f) / (_jumpDuration / 2f);
			num = Mathf.Lerp(1f, 0f, num2 * num2 * num2);
		}
		position.y += num * JumpHeight;
		GetComponent<Rigidbody>().MovePosition(position);
		if (_timeCounter > _jumpDuration)
		{
			Object.Destroy(Object.Instantiate(Resources.Load("Particle log smash"), base.transform.position + Vector3.up * 0.1f, Quaternion.LookRotation(Vector3.up)), 2f);
			StartCoroutine(WaitAndChaseAgain(JumpsDelay));
			MasterAudio.PlaySoundAndForget("GPBossStomp");
			_movement = Vector3.zero;
		}
	}

	private void InitChase()
	{
		_direction.y = 0f;
		_direction.Normalize();
		_timeCounter = 0f;
		_preparingJump = true;
		_waiting = false;
	}

	private void PrepareToChase()
	{
		InitChase();
		GetPositionsJump();
		CheckCorrectnessPosition();
		UpdateDirection();
	}

	private void UpdateDirection()
	{
		_direction = (_jumpEnd - base.transform.position).normalized;
		_movement = _direction;
	}

	private IEnumerator WaitAndChaseAgain(float seconds)
	{
		_waiting = true;
		yield return new WaitForSeconds(seconds);
		PrepareToChase();
	}

	private void CheckCorrectnessPosition()
	{
		int num = 0;
		int num2 = 20;
		while (!PhysicsHelper.IsGroundCollision(_jumpEnd, 2f) && num < num2)
		{
			num++;
			GetPositionsJump();
		}
		if (num == num2)
		{
			InitChase();
			GetPositionsJumpsFromTarget();
			UpdateDirection();
		}
	}

	private void GetPositionsJumpsFromTarget()
	{
		_jumpDuration = JumpDuration + Random.Range(0f - RandomTime, RandomTime);
		_jumpStart = base.transform.position;
		Vector3 vector = _centerTarget.transform.position - _jumpStart;
		vector.y = 0f;
		_jumpEnd = _centerTarget.transform.position + vector.normalized * 5f;
		_jumpEnd.y = HorizontalPlaneY;
		_jumpEnd.x += Random.Range(-5f, 5f);
		_jumpEnd.z += Random.Range(-5f, 5f);
	}

	private void GetPositionsJump()
	{
		_jumpDuration = JumpDuration + Random.Range(0f - RandomTime, RandomTime);
		_jumpStart = base.transform.position;
		Vector3 vector = _player.GetDragon().transform.position - _jumpStart;
		vector.y = 0f;
		_jumpEnd = _jumpStart + vector.normalized * JumpDistance;
		_jumpEnd.y = HorizontalPlaneY;
		_jumpEnd.x += Random.Range(0f - RandomRadius, RandomRadius);
		_jumpEnd.z += Random.Range(0f - RandomRadius, RandomRadius);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.black;
		Gizmos.DrawSphere(_jumpEnd, 0.5f);
	}
}
