using UnityEngine;

public class NetworkPlayersReadyGUI : MonoBehaviour
{
	public UISprite RP1;

	public UISprite RP2;

	public UISprite RP3;

	public UISprite RP4;

	public void SetPlayerReady(int player)
	{
		switch (player)
		{
		case 1:
			RP1.gameObject.SetActive(true);
			break;
		case 2:
			RP2.gameObject.SetActive(true);
			break;
		case 3:
			RP3.gameObject.SetActive(true);
			break;
		case 4:
			RP4.gameObject.SetActive(true);
			break;
		}
	}
}
