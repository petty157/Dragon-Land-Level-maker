public class OfferWallData
{
	public bool Enable { get; private set; }

	public OfferWallData(bool enableForAndroid, bool enableForIOS)
	{
		Enable = enableForAndroid;
	}
}
