using UnityEngine;

public class VideoAdsGiftItemController : MonoBehaviour
{
	public GameObject Gold;

	public GameObject Gem;

	public GameObject Tick;

	private TweenAlpha _twa;

	public void Init(ResourceData rd, bool given, bool nextUnlock)
	{
		if (_twa != null)
		{
			Object.DestroyImmediate(_twa);
		}
		Tick.SetActive(given);
		Gold.SetActive(rd.TypeResource == GameResourcesManager.ResourceType.GOLD);
		Gem.SetActive(rd.TypeResource == GameResourcesManager.ResourceType.GEMS);
		Gold.GetComponent<UISprite>().alpha = ((!given) ? 0.7f : 1f);
		Gem.GetComponent<UISprite>().alpha = 1f;
		if (nextUnlock && rd.TypeResource == GameResourcesManager.ResourceType.GOLD)
		{
			_twa = TweenAlpha.Begin(Gold, 1f, 1f);
			_twa.from = 0.7f;
			_twa.style = UITweener.Style.PingPong;
		}
		else if (nextUnlock && rd.TypeResource == GameResourcesManager.ResourceType.GEMS)
		{
			_twa = TweenAlpha.Begin(Gem, 0.5f, 1f);
			_twa.from = 0.7f;
			_twa.style = UITweener.Style.PingPong;
		}
	}
}
