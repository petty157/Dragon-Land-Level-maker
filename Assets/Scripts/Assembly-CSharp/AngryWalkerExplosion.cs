using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class AngryWalkerExplosion : AngryWalkerBehavior
{
	public GameObject PatcilesEffect;

	private bool startToMove;

	private Animator _anim;

	public override void Init(BehaviorController behaviorController, ProxyPlayer player)
	{
		base.Init(behaviorController, player);
		StartCoroutine(OnStartToMove());
		_anim = _behaviorController.enVisual.GetComponent<Animator>();
		MasterAudio.PlaySoundAndForget("GPEnemyKamikazeAlert");
		PatcilesEffect.gameObject.SetActive(true);
	}

	private IEnumerator OnStartToMove()
	{
		yield return new WaitForSeconds(1f);
		startToMove = true;
	}

	private void FixedUpdate()
	{
		Vector3 movement = _movement;
		_timeCounter += Time.deltaTime;
		Vector3 vector = _player.GetDragon().transform.position - base.transform.position;
		vector.y = 0f;
		vector.Normalize();
		float num = Vector3.Angle(movement, vector);
		if (num > MaxRotation)
		{
			_movement = Vector3.Lerp(movement.normalized, vector, MaxRotation / num).normalized * CurrentSpeed();
		}
		else
		{
			_movement = vector * CurrentSpeed();
		}
		if ((!_anim || !_anim.GetBool("Die")) && startToMove)
		{
			GetComponent<Rigidbody>().MovePosition(GetComponent<Rigidbody>().position + _movement * Time.fixedDeltaTime * _baseEnemy.GetSpeedModifierFactor());
		}
		if (PhysicsHelper.HaveTurnAround(base.transform, _behaviorController.CanFall) && base.transform.up.y > 0f)
		{
			base.transform.Rotate(Vector3.up * 180f);
			_movement = -_movement;
		}
	}
}
