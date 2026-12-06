namespace SocialPoint.Json
{
	public static class JsonStreamReaderExtensions
	{
		private const string kMinVersionKey = "MinClient";

		private const string kMaxVersionKey = "MaxClient";

		public static bool CheckVersion(this JsonStreamReader reader, string key, string version)
		{
			if (string.IsNullOrEmpty(version))
			{
				return true;
			}
			if (key == "MinClient" && reader.Token != JsonToken.Null && reader.Value.ToString().CompareTo(version) > 0)
			{
				return false;
			}
			if (key == "MaxClient" && reader.Token != JsonToken.Null && reader.Value.ToString().CompareTo(version) < 0)
			{
				return false;
			}
			return true;
		}
	}
}
