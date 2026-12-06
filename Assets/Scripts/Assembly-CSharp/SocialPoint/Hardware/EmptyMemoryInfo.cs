namespace SocialPoint.Hardware
{
	public class EmptyMemoryInfo : IMemoryInfo
	{
		public ulong TotalMemory { get; set; }

		public ulong FreeMemory { get; set; }

		public ulong UsedMemory { get; set; }

		public ulong ActiveMemory { get; set; }

		public override string ToString()
		{
			return InfoToStringExtension.ToString(this);
		}
	}
}
