namespace SocialPoint.Hardware
{
	public class EmptyStorageInfo : IStorageInfo
	{
		public ulong TotalStorage { get; set; }

		public ulong FreeStorage { get; set; }

		public ulong UsedStorage { get; set; }

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
