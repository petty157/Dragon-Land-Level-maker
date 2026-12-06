using System.Collections.Generic;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Social
{
	public class FacebookGraphQuery : FacebookRequest
	{
		public enum MethodType
		{
			GET = 0,
			POST = 1,
			DELETE = 2
		}

		public string Path { get; set; }

		public MethodType Method { get; set; }

		public AttrDic Response { get; set; }

		public AttrDic Params { get; set; }

		public Dictionary<string, string> FlatParams
		{
			get
			{
				byte[] array = new UrlQueryAttrSerializer().Serialize(Params);
				return StringUtils.QueryToDictionary(array.ToString());
			}
		}

		public FacebookGraphQuery()
		{
			Response = new AttrDic();
			Params = new AttrDic();
		}

		public FacebookGraphQuery(string path, MethodType method)
			: this()
		{
			Path = path;
			Method = method;
		}

		public void AddParam(string key, string value)
		{
			Params.SetValue(key, value);
		}

		public bool HasResponse()
		{
			return Response.Count > 0;
		}
	}
}
