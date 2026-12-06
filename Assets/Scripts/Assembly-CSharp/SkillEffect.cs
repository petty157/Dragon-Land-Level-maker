using UnityEngine;

public class SkillEffect : MonoBehaviour
{
	private bool _haveStartShield;

	private bool _haveStartAcrobat;

	private bool _haveStartAttack;

	private float _percTimeBooster;

	private int _numHits;

	private float _percStartAcrobat;

	private void Init()
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(UserState.Instance.CurrentDragonID);
		_numHits = (int)dragonOwnedById.StatAttackNumber();
		_percTimeBooster = dragonOwnedById.StatBoosterDuration();
	}

	private void Start()
	{
		Init();
		if (_haveStartShield)
		{
			ItemData itemById = GameData.Instance.GetItemById(2);
			PowerUpItem powerup = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemById.ItemType, itemById.ItemCategory);
			GetComponent<DragonCharacterController>().PowerUpDragonController.PickedUpPowerUpWithId(powerup, true);
		}
		if (_haveStartAttack && (bool)GetComponent<DragonInputsController>().GetJoystickController().FireButton)
		{
			ItemData itemById2 = GameData.Instance.GetItemById(0);
			PowerUpItem powerUpItem = GameData.Instance.ItemManager.FindPowerUpByTypeAndCategory(itemById2.ItemType, itemById2.ItemCategory);
			CheckSkillsDragon(powerUpItem, true);
			GetComponent<DragonCharacterController>().PowerUpDragonController.PickedUpPowerUpWithId(powerUpItem, true);
		}
		if (_haveStartAcrobat && _percStartAcrobat > 0f)
		{
			GetComponent<DragonCharacterController>().DragonMovementController.kJumpSpeedMax += _percStartAcrobat * GetComponent<DragonCharacterController>().DragonMovementController.kJumpSpeedMax;
		}
	}

	public void CheckSkillsDragon(PowerUpItem powerUp, bool reload)
	{
		if (powerUp != null)
		{
			switch (powerUp.ItemType)
			{
			case PowerUpType.ATTACK:
			case PowerUpType.SPECIAL_ATTACK:
			{
				int num = (int)((ActivePowerUpItem)powerUp).RemainingUses;
				((ActivePowerUpItem)powerUp).SetHits((!reload) ? (_numHits + num) : _numHits);
				break;
			}
			case PowerUpType.TURBO:
			case PowerUpType.INVULNERABLE:
				((PassivePowerUpItem)powerUp).AddExtraTime(_percTimeBooster * powerUp.Duration);
				break;
			case PowerUpType.SHIELD:
				break;
			}
		}
	}
}
