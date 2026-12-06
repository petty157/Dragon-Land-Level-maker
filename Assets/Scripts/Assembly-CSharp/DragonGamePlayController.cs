using System.Collections;
using UnityEngine;

public class DragonGamePlayController : MonoBehaviour
{
	public enum TypeEffectGamePlay
	{
		Cannon = 0,
		Spring = 1
	}

	private const float kJumpSpeedMax = 1.75f;

	private const float kMovementElasticityJump = 0.05f;

	private DragonCharacterController _dragonCharacterController;

	private bool _applyThirdJump;

	private Vector3 _desiredDirectionGamePlay;

	private GameObject _dustParticle;

	private bool _forceJumpApply;

	public bool IgnoreJumpUntilFallingDownFlag;

	[HideInInspector]
	public float velocityDragon = 7f;

	[HideInInspector]
	public float gravity = -16f;

	[HideInInspector]
	public TypeEffectGamePlay typeEffectGamePlay;

	public bool ForceJumpApply
	{
		get
		{
			return _forceJumpApply;
		}
		set
		{
			_forceJumpApply = value;
		}
	}

	public bool ApplyThirdJump
	{
		get
		{
			return _applyThirdJump;
		}
	}

	public Vector3 DesiredMovementGamePlay
	{
		get
		{
			return _desiredDirectionGamePlay;
		}
		set
		{
			_desiredDirectionGamePlay = value;
		}
	}

	private void Awake()
	{
		_dragonCharacterController = GetComponent<DragonCharacterController>();
	}

	private void Start()
	{
		_applyThirdJump = false;
		_desiredDirectionGamePlay = Vector3.zero;
	}

	private void Update()
	{
		if (IgnoreJumpUntilFallingDownFlag && _dragonCharacterController.DragonMovementController.GetMovementVector().y <= 0.1f)
		{
			IgnoreJumpUntilFallingDownFlag = false;
			_dragonCharacterController.GetInputController().IgnoreJump = false;
		}
	}

	public void SpringJump(Vector3 force)
	{
		typeEffectGamePlay = TypeEffectGamePlay.Spring;
		_dragonCharacterController.DragonMovementController.ImpactForce(1.75f * force);
		_dragonCharacterController.DragonMovementController.ChangeElasticityJump(0.05f);
		_dragonCharacterController.SetAnimatorTrigger("Jump");
		_dragonCharacterController.DragonMovementController.ResetJumpCounterAir();
	}

	public void ElasticJump(float jumpForce)
	{
		typeEffectGamePlay = TypeEffectGamePlay.Spring;
		_dragonCharacterController.DragonMovementController.ImpactForceHeight(jumpForce, false);
		_dragonCharacterController.SetAnimatorTrigger("Jump");
		_dragonCharacterController.DragonMovementController.ResetJumpCounterAir();
		IgnoreJumpUntilFallingDownFlag = true;
		_dragonCharacterController.GetInputController().IgnoreJump = true;
	}

	public void ThrowCannon(Vector3 direction, float forceForward, float ElasticityCurve, float elasticity, float velocity, float gravityV)
	{
		_dragonCharacterController.DragonMovementController.Apply2DMovementInDepth = false;
		typeEffectGamePlay = TypeEffectGamePlay.Cannon;
		Vector3 vector = _dragonCharacterController.DragonMovementController.ImpactForce(direction * forceForward);
		velocityDragon = velocity;
		gravity = gravityV;
		_desiredDirectionGamePlay = vector * elasticity;
		_forceJumpApply = true;
		_dragonCharacterController.DragonMovementController.ChangeElasticityJump(ElasticityCurve);
		_dragonCharacterController.SetAnimatorTrigger("Jump");
		_dragonCharacterController.DragonMovementController.ResetJumpCounterAir();
	}

	public void DisableForce()
	{
		_forceJumpApply = false;
		_desiredDirectionGamePlay = Vector3.zero;
	}

	public void EnableThirdJump(bool enable)
	{
		_applyThirdJump = enable;
	}

	public void EnableThirdJump(bool enable, float time)
	{
		if (enable)
		{
			StartCoroutine(OnEnableThirdJump(time));
		}
		else
		{
			_applyThirdJump = enable;
		}
	}

	public void PauseParticleDust()
	{
		if ((bool)_dustParticle)
		{
			_dustParticle.GetComponent<ParticleSystem>().Stop();
			Object.Destroy(_dustParticle);
		}
	}

	private IEnumerator OnEnableThirdJump(float time)
	{
		_applyThirdJump = true;
		yield return new WaitForSeconds(time);
		_applyThirdJump = false;
	}
}
