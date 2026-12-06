using System;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Base;

namespace SocialPoint.Network
{
	public class HttpResponse
	{
		public enum StatusCodeType
		{
			Success = 200,
			NotModified = 304,
			BadRequestError = 400,
			UnauthorizedError = 401,
			PaymentRequiredError = 402,
			ForbiddenError = 403,
			NotFound = 404,
			TimeOutError = 408,
			CancelledError = 409,
			[Obsolete("Use HasUnknownError instead")]
			UnknownError = 470,
			ValidationError = 471,
			BadResponseError = 474,
			ConnectionFailedError = 475,
			SSLError = 476,
			NotAvailableError = 477
		}

		private const string ContentLengthHeader = "Content-Length";

		private const string ContentEncodingHeader = "Content-Encoding";

		private const string CompressGzipContentEncoding = "gzip";

		private const string CompressDeflateContentEncoding = "deflate";

		private const string LastModifiedHeader = "Last-Modified";

		private const string LastModifiedHeaderFormat = "dddd, dd MMMM yyyy HH:mm:ss tt";

		private const int MinServerRecoverableErrorStatusCode = 500;

		public const int MinClientUnknownErrorStatusCode = 600;

		private const string kHeaderSeparator = ": ";

		private const string kNewline = "\n";

		public byte[] OriginalBody;

		private byte[] _body;

		private bool _bodyLoaded;

		public int StatusCode { get; set; }

		public Error Error { get; set; }

		public Dictionary<string, string> Headers { get; set; }

		public byte[] Body
		{
			get
			{
				if (!_bodyLoaded)
				{
					if (!HasHeader("Content-Encoding"))
					{
						_body = OriginalBody;
					}
					else
					{
						string enc = Headers["Content-Encoding"];
						_body = HttpEncoding.Decode(OriginalBody, enc);
					}
					_bodyLoaded = true;
				}
				return _body;
			}
		}

		public bool HasError
		{
			get
			{
				return StatusCode < 200 || StatusCode >= 400;
			}
		}

		public bool HasUnknownError
		{
			get
			{
				return StatusCode >= 600;
			}
		}

		public bool HasConnectionError
		{
			get
			{
				return StatusCode == 408 || StatusCode == 475 || StatusCode == 477;
			}
		}

		public bool HasRecoverableError
		{
			get
			{
				return HasConnectionError || (!HasUnknownError && StatusCode >= 500);
			}
		}

		public string LastModified
		{
			get
			{
				if (!HasHeader("Last-Modified"))
				{
					return null;
				}
				string value = Headers["Last-Modified"];
				return Convert.ToDateTime(value).ToString("dddd, dd MMMM yyyy HH:mm:ss tt");
			}
		}

		public double DownloadSize { get; set; }

		public double DownloadSpeed { get; set; }

		public double Duration
		{
			get
			{
				return ConnectionDuration + TransferDuration;
			}
			set
			{
			}
		}

		public double ConnectionDuration { get; set; }

		public double TransferDuration { get; set; }

		public HttpResponse(int code = 0)
		{
			Error = new Error();
			Headers = new Dictionary<string, string>();
			StatusCode = code;
		}

		public HttpResponse(int code, Dictionary<string, string> headers)
			: this(code)
		{
			Headers = headers;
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

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(StatusCode);
			stringBuilder.Append("\n");
			if (Headers.Count > 0)
			{
				stringBuilder.Append(ToStringHeaders());
				stringBuilder.Append("\n");
			}
			if (Body != null && Body.Length > 0)
			{
				stringBuilder.Append(new ArraySegment<byte>(Body, 0, 100));
				stringBuilder.Append("\n");
			}
			stringBuilder.Append("\n");
			if (Error != null && Error.HasError)
			{
				stringBuilder.Append(Error);
				stringBuilder.Append("\n");
			}
			return stringBuilder.ToString();
		}
	}
}
