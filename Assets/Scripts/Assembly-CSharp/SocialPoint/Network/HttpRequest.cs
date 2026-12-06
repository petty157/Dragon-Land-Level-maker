using System;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Attributes;
using SocialPoint.Utils;

namespace SocialPoint.Network
{
	public class HttpRequest
	{
		public enum MethodType
		{
			GET = 0,
			POST = 1,
			PUT = 2,
			HEAD = 3,
			DELETE = 4
		}

		private const char AcceptEncodingSeparator = ',';

		public const string AcceptHeader = "Accept";

		public const string AcceptEncodingHeader = "Accept-Encoding";

		public const string ContentTypeHeader = "Content-Type";

		public const string ContentEncodingHeader = "Content-Encoding";

		public const string ContentTypeUrlencoded = "application/x-www-form-urlencoded";

		public const string ContentTypeJson = "application/json";

		private const string kHeaderSeparator = ": ";

		private const string kLineSeparator = " ";

		private const string kNewline = "\n";

		private const string AttrKeyUrl = "url";

		private const string AttrKeyMethod = "method";

		private const string AttrKeyHeaders = "headers";

		private const string AttrKeyBody = "body";

		private const string AttrKeyTimeout = "timeout";

		private const string AttrKeyActivityTimeout = "activity_timeout";

		private const string AttrKeyProxy = "proxy";

		public string BodyEncoding;

		public HttpRequestPriority Priority;

		public Uri Url;

		public MethodType Method;

		public Dictionary<string, string> Headers;

		public byte[] Body;

		public float Timeout;

		public float ActivityTimeout;

		public string Proxy;

		public bool ParamsInBody
		{
			get
			{
				if (Method != MethodType.POST)
				{
					return false;
				}
				if (Body == null || Body.Length == 0)
				{
					return true;
				}
				if (!HasHeader("Content-Type"))
				{
					return false;
				}
				return Headers["Content-Type"] == "application/x-www-form-urlencoded";
			}
		}

		public AttrDic Params
		{
			get
			{
				if (ParamsInBody)
				{
					return BodyParams;
				}
				return QueryParams;
			}
			set
			{
				if (ParamsInBody)
				{
					BodyParams = value;
				}
				else
				{
					QueryParams = value;
				}
			}
		}

		public AttrDic QueryParams
		{
			get
			{
				if (Url == null || Url.Query == null)
				{
					return null;
				}
				return new UrlQueryAttrParser().ParseString(Url.Query).AsDic;
			}
			set
			{
				if (Url == null)
				{
					Url = new Uri("///");
				}
				UriBuilder uriBuilder = new UriBuilder(Url);
				uriBuilder.Query = new UrlQueryAttrSerializer().SerializeString(value);
				Url = uriBuilder.Uri;
			}
		}

		public AttrDic BodyParams
		{
			get
			{
				if (Body == null)
				{
					return null;
				}
				return new UrlQueryAttrParser().Parse(Body).AsDic;
			}
			set
			{
				if (value == null)
				{
					Body = null;
				}
				else
				{
					Body = new UrlQueryAttrSerializer().Serialize(value);
				}
				if (!HasHeader("Content-Type"))
				{
					AddHeader("Content-Type", "application/x-www-form-urlencoded");
				}
			}
		}

		public Dictionary<string, string> FlatParams
		{
			get
			{
				if (Url == null || Url.Query == null)
				{
					return null;
				}
				return StringUtils.QueryToDictionary(Url.Query);
			}
		}

		public List<string> AcceptEncodings
		{
			get
			{
				if (!HasHeader("Accept-Encoding"))
				{
					return null;
				}
				return new List<string>(Headers["Accept-Encoding"].Split(','));
			}
		}

		public bool CompressBody
		{
			get
			{
				return HttpEncoding.IsCompressed(BodyEncoding);
			}
			set
			{
				if (value)
				{
					BodyEncoding = HttpEncoding.DefaultBodyCompression;
				}
				else
				{
					BodyEncoding = null;
				}
			}
		}

		public bool AcceptCompressed
		{
			get
			{
				List<string> acceptEncodings = AcceptEncodings;
				if (acceptEncodings == null)
				{
					return false;
				}
				string[] compressedEncodings = HttpEncoding.CompressedEncodings;
				foreach (string item in compressedEncodings)
				{
					if (acceptEncodings.Contains(item))
					{
						return true;
					}
				}
				return false;
			}
			set
			{
				List<string> list = AcceptEncodings;
				if (list == null)
				{
					list = new List<string>();
				}
				string[] compressedEncodings = HttpEncoding.CompressedEncodings;
				foreach (string item in compressedEncodings)
				{
					if (value)
					{
						if (!list.Contains(item))
						{
							list.Add(item);
						}
					}
					else
					{
						list.Remove(item);
					}
				}
				list.RemoveAll((string str) => str == null || str.Trim().Length == 0);
				if (list.Count == 0)
				{
					RemoveHeader("Accept-Encoding");
				}
				else
				{
					Headers["Accept-Encoding"] = string.Join(','.ToString(), list.ToArray());
				}
			}
		}

		public HttpRequest()
		{
			Priority = HttpRequestPriority.Normal;
			Headers = new Dictionary<string, string>();
			Timeout = 0f;
			ActivityTimeout = 0f;
			AcceptCompressed = true;
		}

		public HttpRequest(Attr data)
			: this()
		{
			FromAttr(data);
		}

		public HttpRequest(HttpRequest other)
			: this()
		{
			FromAttr(other.ToAttr());
			Priority = other.Priority;
		}

		public HttpRequest(Uri url, MethodType method = MethodType.GET)
			: this()
		{
			Url = url;
			Method = method;
		}

		public HttpRequest(string url, MethodType method = MethodType.GET)
			: this(new Uri(url), method)
		{
		}

		public void BeforeSend()
		{
			Body = HttpEncoding.Encode(Body, BodyEncoding);
			if (!string.IsNullOrEmpty(BodyEncoding) && !HasHeader("Content-Encoding"))
			{
				AddHeader("Content-Encoding", BodyEncoding);
			}
			if (Timeout == 0f)
			{
				Timeout = 60f;
			}
		}

		public void AddHeader(string key, string value)
		{
			Headers.Add(key, value);
		}

		public bool HasHeader(string key)
		{
			return Headers.ContainsKey(key) && Headers[key] != null;
		}

		public void RemoveHeader(string key)
		{
			Headers.Remove(key);
		}

		public void AddParam(string key, Attr value)
		{
			AttrDic attrDic = Params;
			if (attrDic == null)
			{
				attrDic = new AttrDic();
			}
			attrDic[key] = value;
			Params = attrDic;
		}

		public void AddParam(string key, string value)
		{
			AttrDic attrDic = Params;
			if (attrDic == null)
			{
				attrDic = new AttrDic();
			}
			attrDic.SetValue(key, value);
			Params = attrDic;
		}

		public bool HasParam(string key)
		{
			AttrDic attrDic = Params;
			if (attrDic == null)
			{
				return false;
			}
			return attrDic.ContainsKey(key);
		}

		public void RemoveParam(string key)
		{
			AttrDic attrDic = Params;
			if (attrDic != null)
			{
				attrDic.Remove(key);
				Params = attrDic;
			}
		}

		public void RemoveQueryParam(string key)
		{
			AttrDic queryParams = QueryParams;
			if (queryParams != null)
			{
				queryParams.Remove(key);
				QueryParams = queryParams;
			}
		}

		public void AddQueryParam(string key, Attr value)
		{
			AttrDic attrDic = QueryParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic();
			}
			attrDic[key] = value;
			QueryParams = attrDic;
		}

		public void AddQueryParam(string key, string value)
		{
			AttrDic attrDic = QueryParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic();
			}
			attrDic.SetValue(key, value);
			QueryParams = attrDic;
		}

		public bool HasQueryParam(string key)
		{
			AttrDic queryParams = QueryParams;
			if (queryParams == null)
			{
				return false;
			}
			return queryParams.ContainsKey(key);
		}

		public void AddBodyParam(string key, Attr value)
		{
			AttrDic attrDic = BodyParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic();
			}
			attrDic[key] = value;
			BodyParams = attrDic;
		}

		public void AddBodyParam(string key, string value)
		{
			AttrDic attrDic = BodyParams;
			if (attrDic == null)
			{
				attrDic = new AttrDic();
			}
			attrDic.SetValue(key, value);
			BodyParams = attrDic;
		}

		public bool HasBodyParam(string key)
		{
			AttrDic bodyParams = BodyParams;
			if (bodyParams == null)
			{
				return false;
			}
			return bodyParams.ContainsKey(key);
		}

		public void RemoveBodyParam(string key)
		{
			AttrDic bodyParams = BodyParams;
			if (bodyParams != null)
			{
				bodyParams.Remove(key);
				BodyParams = bodyParams;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(Method);
			stringBuilder.Append(" ");
			stringBuilder.Append(Url);
			stringBuilder.Append("\n");
			if (Headers.Count > 0)
			{
				stringBuilder.Append(ToStringHeaders());
				stringBuilder.Append("\n");
			}
			if (Body.Length > 0)
			{
				stringBuilder.Append(Body);
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		public string ToStringHeaders()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (KeyValuePair<string, string> header in Headers)
			{
				stringBuilder.Append(header.Key);
				stringBuilder.Append(": ");
				stringBuilder.Append(header.Value);
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}

		public Attr ToAttr()
		{
			AttrDic attrDic = new AttrDic();
			if (Url != null)
			{
				attrDic.SetValue("url", Url.ToString());
			}
			attrDic.SetValue("method", Method.ToString());
			AttrDic attrDic2 = new AttrDic();
			attrDic.Set("headers", attrDic2);
			Dictionary<string, string>.Enumerator enumerator = Headers.GetEnumerator();
			while (enumerator.MoveNext())
			{
				attrDic2.SetValue(enumerator.Current.Key, enumerator.Current.Value);
			}
			if (Body != null)
			{
				attrDic.SetValue("body", Convert.ToBase64String(Body));
			}
			attrDic.SetValue("timeout", Timeout);
			attrDic.SetValue("activity_timeout", ActivityTimeout);
			if (Proxy != null)
			{
				attrDic.SetValue("proxy", Proxy);
			}
			return attrDic;
		}

		public void FromAttr(Attr data)
		{
			AttrDic asDic = data.AsDic;
			Url = null;
			if (asDic.ContainsKey("url"))
			{
				Url = new Uri(asDic.Get("url").AsValue.ToString());
			}
			Method = (MethodType)(int)Enum.Parse(typeof(MethodType), asDic.Get("method").AsValue.ToString());
			foreach (KeyValuePair<string, Attr> item in asDic.Get("headers").AsDic)
			{
				AddHeader(item.Key, item.Value.AsValue.ToString());
			}
			Body = null;
			if (asDic.ContainsKey("body"))
			{
				Body = Convert.FromBase64String(asDic.Get("body").AsValue.ToString());
			}
			Timeout = asDic.Get("timeout").AsValue.ToInt();
			ActivityTimeout = asDic.Get("activity_timeout").AsValue.ToInt();
			if (asDic.ContainsKey("proxy"))
			{
				Proxy = asDic.Get("proxy").AsValue.ToString();
			}
		}
	}
}
