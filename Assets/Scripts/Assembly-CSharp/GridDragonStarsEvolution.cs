using UnityEngine;

public class GridDragonStarsEvolution : MonoBehaviour
{
	public enum TypeEvolution
	{
		CURRENT = 0,
		NEXT = 1
	}

	public UIGrid starDragonGrid;

	public UISprite starDragon;

	public TypeEvolution typeEvolution;

	private DragonUserState _dragonUser;

	private void Start()
	{
		if (_dragonUser != null && !(starDragon == null) && !(starDragonGrid == null))
		{
			int num = Mathf.Min(_dragonUser.CapEvolution + ((typeEvolution != TypeEvolution.CURRENT) ? 1 : 0), 8);
			int capStar = num / 3;
			int num2 = num % 3;
			for (int i = 0; i <= num2; i++)
			{
				GameObject gameObject = Object.Instantiate(starDragon.gameObject);
				gameObject.SetActive(true);
				SwitchStar(capStar, gameObject.GetComponent<UISprite>());
				NGUITools.AddChild(starDragonGrid.gameObject, gameObject);
			}
			starDragonGrid.Reposition();
		}
	}

	private void SwitchStar(int capStar, UISprite sprite)
	{
		switch (capStar)
		{
		case 0:
			sprite.spriteName = "ic-star_bronze";
			break;
		case 1:
			sprite.spriteName = "ic-star_silver";
			break;
		case 2:
			sprite.spriteName = "ic-rate";
			break;
		}
	}

	public void SetDragon(DragonUserState dragon)
	{
		_dragonUser = dragon;
	}
}
