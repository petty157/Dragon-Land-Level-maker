using UnityEngine;

public class RewardCellController : MonoBehaviour
{
	private enum PhaseCoreo
	{
		NONE = 0,
		WAIT_PARTICLE = 1,
		SCALING_UP = 2,
		SCALING_DOWN = 3,
		WAIT = 4,
		SCALING_DOWN_AND_MOVE_POSITION = 5,
		END = 6
	}

	private const float kFactorWaitParticle = 0.01f;

	private const float kFactorScalingUp = 0.29f;

	private const float kFactorWait = 0.25f;

	private const float kFactorMovement = 0.35f;

	private const float kVelocityIncrement = 2f;

	private const float kVelocityDecrement = 0.5f;

	private const float kVelocityRotation = 720f;

	private const float kMaxAccelRotation = 2f;

	private const float kMinAccelRotation = 0.05f;

	private const float kScaleReward = 160f;

	private const float kFactorScaleStart = 2f;

	private const float kFactorScaleDown = 1.5f;

	private float kTimeWaitParticle = 0.5f;

	private float kTimeScalingUp = 0.5f;

	private float kTimeWait = 0.5f;

	private float kTimeScalingDownAndMovePosition = 0.5f;

	[HideInInspector]
	public ResourceData reward;

	public UILabel number;

	public UIWidget dummy;

	[HideInInspector]
	public Vector3 EndPosition;

	private GameObject _rewardObject;

	private float _deltaTime;

	private Vector3 _startScale = Vector3.zero;

	private Vector3 _localPosition = Vector3.zero;

	private float _accelerationRotation;

	private PhaseCoreo _phase;

	private void Start()
	{
		number.SetText("x" + PrototypeHelper.FormatValueWithPoints(GemCurrencyMult.DisplayValue(reward)) + " " + GameResourcesManager.GetResourceLocalized(reward));
		string gachaPrefab = GameResourcesManager.GetGachaPrefab(reward.TypeResource, reward.Type);
		_rewardObject = Object.Instantiate(Resources.Load(gachaPrefab)) as GameObject;
		_rewardObject.transform.SetParent(dummy.transform);
		_rewardObject.transform.localScale = Vector3.one * 160f;
		_rewardObject.transform.localPosition = Vector3.zero;
		_rewardObject.gameObject.SetActive(false);
		_rewardObject.transform.ChangeLayerAndChildrens(base.gameObject.layer);
	}

	public void Init(float timeCoreo)
	{
		GameObject gameObject = Object.Instantiate(Resources.Load("PFX_DiamondSplash_sutil"), dummy.transform.position, Quaternion.identity) as GameObject;
		gameObject.transform.ChangeLayerAndChildrens(dummy.gameObject.layer);
		gameObject.transform.localScale = Vector3.one * 0.5f;
		_phase = PhaseCoreo.WAIT_PARTICLE;
		_startScale = base.transform.localScale;
		_rewardObject.gameObject.SetActive(true);
		kTimeWaitParticle = timeCoreo * 0.01f;
		kTimeScalingUp = timeCoreo * 0.29f;
		kTimeWait = timeCoreo * 0.25f;
		kTimeScalingDownAndMovePosition = timeCoreo * 0.35f;
	}

	private void UpdateStateScalingUp()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime > kTimeScalingUp)
		{
			_deltaTime = 0f;
			_phase = PhaseCoreo.SCALING_DOWN;
			_startScale = base.transform.localScale;
			GetComponent<TweenScale>().PlayForward();
			return;
		}
		if (GetAcceleration() < 2f)
		{
			_accelerationRotation += Time.deltaTime * 2f;
		}
		float num = _deltaTime / kTimeScalingUp;
		base.transform.localScale = Vector3.Lerp(_startScale, Vector3.one * 2f, num * num * num);
		_rewardObject.transform.Rotate(Vector3.up * Mathf.Min(GetAcceleration(), 2f) * 720f * Time.deltaTime);
	}

	private void UpdateStateWaiting()
	{
		_deltaTime += Time.deltaTime;
		if (GetAcceleration() < 2f)
		{
			_accelerationRotation += Time.deltaTime * 2f;
		}
		_rewardObject.transform.Rotate(Vector3.up * Mathf.Min(GetAcceleration(), 2f) * 720f * Time.deltaTime);
		if (_deltaTime > kTimeWait)
		{
			_deltaTime = 0f;
			_phase = PhaseCoreo.SCALING_DOWN_AND_MOVE_POSITION;
			_localPosition = base.transform.localPosition;
			_startScale = base.transform.localScale;
		}
	}

	private float GetAcceleration()
	{
		return _accelerationRotation * _accelerationRotation * _accelerationRotation;
	}

	private void UpdateScalingDownAndMovePosition()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime > kTimeScalingDownAndMovePosition)
		{
			_deltaTime = 0f;
			_phase = PhaseCoreo.END;
		}
		else
		{
			float num = _deltaTime / kTimeScalingDownAndMovePosition;
			base.transform.localPosition = Vector3.Lerp(_localPosition, EndPosition, num * num * num);
			base.transform.localScale = Vector3.Lerp(_startScale, Vector3.one, num * num * num);
		}
		if (_deltaTime > kTimeScalingDownAndMovePosition * 0.5f)
		{
			_accelerationRotation -= Time.deltaTime * 0.5f;
			_rewardObject.transform.Rotate(Vector3.up * Mathf.Max(GetAcceleration(), 0.05f) * 720f * Time.deltaTime);
		}
		else
		{
			_rewardObject.transform.Rotate(Vector3.up * Mathf.Min(GetAcceleration(), 2f) * 720f * Time.deltaTime);
		}
	}

	private void UpdateRotationEndPosition()
	{
		_accelerationRotation -= Time.deltaTime * 0.5f;
		_rewardObject.transform.Rotate(Vector3.up * Mathf.Max(GetAcceleration(), 0.05f) * 720f * Time.deltaTime);
	}

	private void UpdateWaitParticle()
	{
		_deltaTime += Time.deltaTime;
		if (_deltaTime > kTimeWaitParticle)
		{
			_deltaTime = 0f;
			_phase = PhaseCoreo.SCALING_UP;
		}
	}

	private void UpdateStateScalingDown()
	{
		_rewardObject.transform.Rotate(Vector3.up * Mathf.Min(GetAcceleration(), 2f) * 720f * Time.deltaTime);
	}

	public void ChangeToMove()
	{
		_deltaTime = 0f;
		_phase = PhaseCoreo.WAIT;
	}

	private void CheckStates()
	{
		switch (_phase)
		{
		case PhaseCoreo.WAIT_PARTICLE:
			UpdateWaitParticle();
			break;
		case PhaseCoreo.SCALING_UP:
			UpdateStateScalingUp();
			break;
		case PhaseCoreo.SCALING_DOWN:
			UpdateStateScalingDown();
			break;
		case PhaseCoreo.WAIT:
			UpdateStateWaiting();
			break;
		case PhaseCoreo.SCALING_DOWN_AND_MOVE_POSITION:
			UpdateScalingDownAndMovePosition();
			break;
		case PhaseCoreo.END:
			UpdateRotationEndPosition();
			break;
		}
	}

	private void Update()
	{
		CheckStates();
	}
}
