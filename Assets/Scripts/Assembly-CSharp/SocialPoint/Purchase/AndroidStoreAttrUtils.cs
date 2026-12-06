using System.Collections.Generic;
using SocialPoint.Attributes;

namespace SocialPoint.Purchase
{
	public class AndroidStoreAttrUtils
	{
		public delegate T AndroidStoreObjectFromAttrDic<T>(AttrDic dict);

		public static List<T> AndroidStoreListFromJson<T>(string json, AndroidStoreObjectFromAttrDic<T> ObjectBuilder)
		{
			List<T> list = new List<T>();
			JsonAttrParser jsonAttrParser = new JsonAttrParser();
			Attr attr = jsonAttrParser.ParseString(json);
			if (attr.AttrType == AttrType.LIST)
			{
				AttrList asList = attr.AsList;
				for (int i = 0; i < asList.Count; i++)
				{
					Attr attr2 = asList[i];
					if (attr2.AttrType == AttrType.DICTIONARY)
					{
						list.Add(ObjectBuilder(attr2.AsDic));
					}
				}
			}
			return list;
		}

		public static T AndroidStoreObjectFromJson<T>(string json, AndroidStoreObjectFromAttrDic<T> ObjectBuilder)
		{
			JsonAttrParser jsonAttrParser = new JsonAttrParser();
			Attr attr = jsonAttrParser.ParseString(json);
			AttrDic attrDic = null;
			if (attr.AttrType == AttrType.DICTIONARY)
			{
				attrDic = attr.AsDic;
			}
			return (!(attrDic == null)) ? ObjectBuilder(attrDic) : default(T);
		}
	}
}
