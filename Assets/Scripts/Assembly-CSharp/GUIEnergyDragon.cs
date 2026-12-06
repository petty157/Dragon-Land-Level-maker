using UnityEngine;

public class GUIEnergyDragon : MonoBehaviour
{
	private const float EffectTime = 0.6f;

	private const float StayTime = 0.3f;

	public UISprite EnergyBarSprite;

	public UISprite EnergyLostSprite;

	private float _energyPercent;

	private float _currentEnergyPercent;

	private int _currentEnergy;

	private int _maxEnergy;

	private Vector3 _scale = Vector3.zero;

	private float _scaleFactor = 1.3f;

	private float _scaleTime = 0.15f;

	private bool _scaling;

	private float _time;

	private int _startWidth;

	private void Start()
	{
		_currentEnergyPercent = 0f;
		_currentEnergy = 0;
		_maxEnergy = 0;
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonMovementController dragonMovementController = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController;
			if (dragonMovementController != null)
			{
				_currentEnergyPercent = dragonMovementController.GetEnergyPercent();
				_currentEnergy = dragonMovementController.Energy;
				_maxEnergy = dragonMovementController.MaxEnergy;
			}
		}
		_startWidth = EnergyBarSprite.width;
		_scale = base.transform.localScale;
	}

	private void Update()
	{
		_time += Time.deltaTime;
		if (IGameController.IGCInstance != null && IGameController.IGCInstance.PlayerControllerProxyRef != null)
		{
			DragonMovementController dragonMovementController = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon().DragonMovementController;
			if (dragonMovementController != null)
			{
				CalcCurrentEnergy(dragonMovementController);
				CalcMaxEnergy(dragonMovementController);
				CalcEnergyPercent(dragonMovementController);
				ShowBarEffect(dragonMovementController);
			}
		}
	}

	private void CalcCurrentEnergy(DragonMovementController dragonMovement)
	{
		_energyPercent = dragonMovement.GetEnergyPercent();
		if (_currentEnergy != dragonMovement.Energy)
		{
			if (dragonMovement.Energy < _currentEnergy)
			{
				_time = 0f;
			}
			_currentEnergy = dragonMovement.Energy;
		}
	}

	private void CalcMaxEnergy(DragonMovementController dragonMovement)
	{
		if (_maxEnergy != dragonMovement.MaxEnergy)
		{
			_maxEnergy = dragonMovement.MaxEnergy;
		}
	}

	private void CalcEnergyPercent(DragonMovementController dragonMovement)
	{
		if (_currentEnergyPercent == _energyPercent)
		{
			return;
		}
		if (Mathf.Abs(_energyPercent - _currentEnergyPercent) < 0.01f)
		{
			_currentEnergyPercent = _energyPercent;
		}
		else if (_energyPercent < _currentEnergyPercent)
		{
			if (_time > 0.3f)
			{
				_currentEnergyPercent = Mathf.MoveTowards(_currentEnergyPercent, _energyPercent, 0.5f * Time.deltaTime);
			}
		}
		else
		{
			_currentEnergyPercent = _energyPercent;
		}
		EnergyLostSprite.width = (int)Mathf.Lerp(EnergyLostSprite.minWidth, _startWidth, _currentEnergyPercent);
		EnergyBarSprite.width = (int)Mathf.Lerp(EnergyBarSprite.minWidth, _startWidth, _energyPercent);
	}

	private void ShowBarEffect(DragonMovementController dragonMovement)
	{
		if (dragonMovement.AbilityCost <= (float)dragonMovement.Energy)
		{
			if (EnergyBarSprite.spriteName != "gr-bar-blue")
			{
				EnergyBarSprite.spriteName = "gr-bar-blue";
			}
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.JoystickControllerRef != null && IGameController.IGCInstance.JoystickControllerRef.FlyButton != null)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.SetBaseColor(Color.white);
			}
		}
		else
		{
			if (EnergyBarSprite.spriteName != "gr-bar-red")
			{
				EnergyBarSprite.spriteName = "gr-bar-red";
			}
			if (IGameController.IGCInstance != null && IGameController.IGCInstance.JoystickControllerRef != null && IGameController.IGCInstance.JoystickControllerRef.FlyButton != null)
			{
				IGameController.IGCInstance.JoystickControllerRef.FlyButton.SetBaseColor(Color.red);
			}
		}
	}

	public void Reload()
	{
		DragonCharacterController dragon = IGameController.IGCInstance.PlayerControllerProxyRef.GetDragon();
		_currentEnergyPercent = dragon.DragonMovementController.GetEnergyPercent();
		EnergyBarSprite.width = (int)Mathf.Lerp(EnergyBarSprite.minWidth, _startWidth, _energyPercent);
		EnergyLostSprite.width = (int)Mathf.Lerp(EnergyLostSprite.minWidth, _startWidth, _currentEnergyPercent);
		_currentEnergy = dragon.DragonMovementController.Energy;
		_maxEnergy = dragon.DragonMovementController.MaxEnergy;
	}

	public void ScaleEffect()
	{
		if (!_scaling)
		{
			_scaling = true;
			iTween.ScaleTo(base.gameObject, iTween.Hash("scale", _scale * _scaleFactor, "time", _scaleTime, "oncomplete", "RestoreScale", "oncompletetarget", base.gameObject, "easetype", "linear", "ignoretimescale", true));
		}
	}

	private void RestoreScale()
	{
		iTween.ScaleTo(base.gameObject, iTween.Hash("scale", _scale, "time", _scaleTime, "easetype", "linear", "ignoretimescale", true, "oncomplete", "ScaleFinished", "oncompletetarget", base.gameObject));
	}

	private void ScaleFinished()
	{
		_scaling = false;
	}
}
