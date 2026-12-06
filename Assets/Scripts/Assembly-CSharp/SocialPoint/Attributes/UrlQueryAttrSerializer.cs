using System;
using System.Collections.Generic;
using System.Text;

namespace SocialPoint.Attributes
{
	public class UrlQueryAttrSerializer
	{
		private const string TokenSeparator = "&";

		private const string TokenAssign = "=";

		private const string TokenGroupStart = "[";

		private const string TokenGroupEnd = "]";

		private string Convert(Attr data, string prefix)
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = true;
			if (data == null)
			{
				data = new AttrEmpty();
			}
			switch (data.AttrType)
			{
			case AttrType.EMPTY:
				if (!string.IsNullOrEmpty(prefix))
				{
					stringBuilder.Append(prefix);
					stringBuilder.Append("=");
				}
				break;
			case AttrType.VALUE:
				if (!string.IsNullOrEmpty(prefix))
				{
					stringBuilder.Append(prefix);
					stringBuilder.Append("=");
				}
				stringBuilder.Append(Uri.EscapeDataString(data.AsValue.ToString()));
				break;
			case AttrType.DICTIONARY:
			{
				flag = true;
				IEnumerator<KeyValuePair<string, Attr>> enumerator2 = data.AsDic.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					KeyValuePair<string, Attr> current2 = enumerator2.Current;
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					string text = Uri.EscapeDataString(current2.Key);
					if (!string.IsNullOrEmpty(prefix))
					{
						text = prefix + "[" + text + "]";
					}
					stringBuilder.Append(Convert(current2.Value, text));
				}
				break;
			}
			case AttrType.LIST:
			{
				flag = true;
				IEnumerator<Attr> enumerator = data.AsList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Attr current = enumerator.Current;
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(Convert(current, (!string.IsNullOrEmpty(prefix)) ? (prefix + "[]") : prefix));
				}
				break;
			}
			}
			return stringBuilder.ToString();
		}

		public byte[] Serialize(Attr attr)
		{
			return Encoding.UTF8.GetBytes(SerializeString(attr));
		}

		public string SerializeString(Attr attr)
		{
			return Convert(attr, string.Empty);
		}
	}
}
