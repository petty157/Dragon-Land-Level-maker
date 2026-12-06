using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SocialPoint.Attributes
{
	public class UrlQueryAttrParser : IAttrParser
	{
		private const string TokenStart = "?";

		private const string TokenSeparator = "&";

		private const string TokenAssign = "=";

		private const string TokenGroupStart = "[";

		private const string TokenGroupEnd = "]";

		private List<string> SplitName(string name)
		{
			List<string> list = name.Split("[".ToCharArray()).ToList();
			List<string> list2 = new List<string>();
			List<string>.Enumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				list2.Add(Uri.UnescapeDataString(enumerator.Current).Trim("]".ToCharArray()));
			}
			return list2;
		}

		private Attr CreateAttr(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return new AttrList();
			}
			return new AttrDic();
		}

		private bool SetAttr(ref Attr root, List<string> name, Attr value)
		{
			Attr attr = null;
			List<string> list = new List<string>(name);
			if (list.Count == 0)
			{
				return false;
			}
			string text = list.Last();
			list.RemoveAt(list.Count - 1);
			if (list.Count == 0)
			{
				if (string.IsNullOrEmpty(text))
				{
					root.AsList.Add(value);
				}
				else
				{
					root.AsDic.Set(text, value);
				}
				return true;
			}
			string name2 = list.Last();
			if (string.IsNullOrEmpty(text))
			{
				AttrList asList = root.AsList;
				int count = asList.Count;
				if (count > 0)
				{
					attr = asList.Get(count - 1);
				}
				else
				{
					attr = CreateAttr(name2);
					asList.Add(attr);
				}
				return SetAttr(ref attr, list, value);
			}
			AttrDic asDic = root.AsDic;
			if (asDic.ContainsKey(text))
			{
				attr = asDic.Get(text);
			}
			else
			{
				attr = CreateAttr(name2);
				asDic.Set(text, attr);
			}
			return SetAttr(ref attr, list, value);
		}

		public Attr Parse(byte[] data)
		{
			return ParseString(Encoding.UTF8.GetString(data));
		}

		public Attr ParseString(string data)
		{
			Attr root = new AttrDic();
			string text = data.TrimStart("?".ToCharArray());
			List<string> list = text.Split("&".ToCharArray()).ToList();
			List<string>.Enumerator enumerator = list.GetEnumerator();
			while (enumerator.MoveNext())
			{
				string text2 = enumerator.Current.Trim();
				if (text2.Length <= 0)
				{
					continue;
				}
				List<string> list2 = text2.Split("=".ToCharArray()).ToList();
				if (list2.Count < 2)
				{
					AttrDic asDic = root.AsDic;
					if (!asDic.ContainsKey(string.Empty))
					{
						asDic.Set(string.Empty, new AttrList());
					}
					asDic.Get(string.Empty).AsList.AddValue(Uri.UnescapeDataString(list2[0]));
				}
				else
				{
					List<string> name = SplitName(list2[0]);
					SetAttr(ref root, name, new AttrString(Uri.UnescapeDataString(list2[1])));
				}
			}
			return root;
		}
	}
}
