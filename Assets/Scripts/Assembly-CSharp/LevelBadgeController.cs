using UnityEngine;

public class LevelBadgeController : MonoBehaviour
{
	public UILabel LevelNumber;

	public UILabel LevelUpLabel;

	public ParticleSystem partSystem;

	private int _level;

	public bool move;

	private void Start()
	{
		if (LevelUpLabel != null)
		{
			LevelUpLabel.alpha = 0f;
		}
		if (partSystem != null)
		{
			partSystem.Stop();
		}
	}

	public void SetLevel(int idDragon)
	{
		DragonUserState dragonOwnedById = UserState.Instance.GetDragonOwnedById(idDragon);
		if (dragonOwnedById == null)
		{
			dragonOwnedById = UserState.Instance.GetDragonOwnedById(0);
		}
		_level = dragonOwnedById.Level;
		LevelNumber.SetText(_level.ToString());
	}

	public void IncrementLevel()
	{
		_level++;
		LevelNumber.SetText(_level.ToString());
	}

	public void Bounce()
	{
		TweenScale component = base.gameObject.GetComponent<TweenScale>();
		component.ResetToBeginning();
		component.PlayForward();
		if (LevelUpLabel != null)
		{
			LevelUpLabel.SetKey("tid_endlevel_level_up");
			if (move)
			{
				TweenPosition tweenPosition = TweenPosition.Begin(LevelUpLabel.gameObject, 0.5f, LevelUpLabel.transform.localPosition + Vector3.up * 15f);
				tweenPosition.from = new Vector3(LevelUpLabel.transform.localPosition.x, 13f);
			}
			TweenAlpha tweenAlpha = TweenAlpha.Begin(LevelUpLabel.gameObject, 0.1f, 1f);
			tweenAlpha.from = 0f;
			if (partSystem != null)
			{
				partSystem.Play();
			}
		}
	}
}
