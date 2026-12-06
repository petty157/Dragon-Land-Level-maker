namespace SocialPoint.Social
{
	public class GameCenterUserVerification
	{
		public string Url { get; private set; }

		public byte[] Signature { get; private set; }

		public byte[] Salt { get; private set; }

		public ulong Time { get; private set; }

		public GameCenterUserVerification()
		{
		}

		public GameCenterUserVerification(string url, byte[] signature, byte[] salt, ulong time)
		{
			Url = url;
			Signature = signature;
			Salt = salt;
			Time = time;
		}

		public override string ToString()
		{
			return string.Format("[GameCenterUserVerification: Url={0}, Signature={1}, Salt={2}, Time={3}]", Url, Signature.ToString(), Salt.ToString(), Time.ToString());
		}
	}
}
