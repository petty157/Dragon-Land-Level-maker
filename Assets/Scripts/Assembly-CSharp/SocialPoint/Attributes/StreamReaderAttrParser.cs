using System.Runtime.Serialization;
using System.Text;

namespace SocialPoint.Attributes
{
	public abstract class StreamReaderAttrParser : IAttrParser
	{
		protected abstract IStreamReader CreateStreamReader(string data);

		public Attr Parse(byte[] data)
		{
			return ParseString(Encoding.UTF8.GetString(data));
		}

		private static bool IsEmptyString(string data)
		{
			foreach (char c in data)
			{
				if (c > ' ')
				{
					return false;
				}
				if (c != ' ' && c != '\t' && c != '\n' && c != '\r' && c != 0)
				{
					return false;
				}
			}
			return true;
		}

		public Attr ParseString(string data)
		{
			try
			{
				IStreamReader streamReader = CreateStreamReader(data);
				if (data == null || IsEmptyString(data))
				{
					return new AttrEmpty();
				}
				Attr attr = null;
				streamReader.Read();
				attr = streamReader.ParseElement();
				if (attr == null)
				{
					attr = new AttrEmpty();
				}
				if (!streamReader.Read())
				{
					return attr;
				}
			}
			catch
			{
			}
			throw new SerializationException(string.Format("Error reading data: {0}", data));
		}
	}
}
