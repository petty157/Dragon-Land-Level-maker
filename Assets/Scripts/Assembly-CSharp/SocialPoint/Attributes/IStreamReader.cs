namespace SocialPoint.Attributes
{
	public interface IStreamReader
	{
		StreamToken Token { get; }

		object Value { get; }

		bool Read();
	}
}
