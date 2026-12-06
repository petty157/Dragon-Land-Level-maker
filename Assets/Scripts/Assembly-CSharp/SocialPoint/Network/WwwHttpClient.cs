using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Network
{
	/// <summary>
	/// PC/Editor HTTP via Unity WWW (native curl on Windows) — Mono HttpWebRequest often gets CF 403.
	/// </summary>
	public class WwwHttpClient : BaseYieldHttpClient
	{
		public WwwHttpClient(MonoBehaviour behaviour)
			: base(behaviour)
		{
		}

		public override IHttpConnection Send(HttpRequest request, HttpResponseDelegate del = null)
		{
#if UNITY_EDITOR
			// Fail before request setup, queuing or WWW creation. A feature that still
			// requires a server must be reported, never supplied a fabricated response.
			if (DL_LevelMakerNativeSession.Active &&
			    (request.Url == null || !request.Url.IsFile || request.Url.IsUnc))
                DL_PrivateRuntimeAudit.RejectNetwork("WwwHttpClient.Send");
#endif
			return base.Send(request, del);
		}

		protected override BaseYieldHttpConnection CreateConnection(HttpRequest req, HttpResponseDelegate del)
		{
			return new WwwHttpConnection(req, del);
		}
	}

	public class WwwHttpConnection : BaseYieldHttpConnection
	{
		private HttpRequest _req;
		private HttpResponseDelegate _delegate;
		private WWW _www;
		private bool _cancelled;

		public WwwHttpConnection(HttpRequest req, HttpResponseDelegate del)
		{
			_req = req;
			_delegate = del;
		}

		public override void RemoveEvent()
		{
			_delegate = null;
		}

		public override void Cancel()
		{
			_cancelled = true;
			if (_www != null)
			{
				_www.Dispose();
				_www = null;
			}
		}

		public override IEnumerator Update()
		{
			string url = _req.Url.ToString();
			byte[] body = _req.Body;
			Dictionary<string, string> headers = new Dictionary<string, string>();
			if (_req.Headers != null)
			{
				foreach (KeyValuePair<string, string> h in _req.Headers)
				{
					// WWW sets Content-Type from post; skip hop-by-hop / restricted that break WWW
					if (string.Equals(h.Key, "Accept-Encoding", StringComparison.OrdinalIgnoreCase))
					{
						continue;
					}
					headers[h.Key] = h.Value;
				}
			}
			if (!headers.ContainsKey("User-Agent"))
			{
				headers["User-Agent"] = "Dalvik/2.1.0 (Linux; U; Android 10; DragonLandEditor)";
			}
			if (!headers.ContainsKey("Accept"))
			{
				headers["Accept"] = "application/json";
			}

			Debug.Log(string.Format("[WwwHttp] {0} {1} bodyLen={2}", _req.Method, url, body != null ? body.Length : 0));

			if (_req.Method == HttpRequest.MethodType.POST || _req.Method == HttpRequest.MethodType.PUT)
			{
				if (body == null)
				{
					body = new byte[0];
				}
				_www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"), body, headers);
			}
			else
			{
				_www = new WWW(DL_LevelMakerReleaseSafety.LocalFile(url, "local asset request"), null, headers);
			}

			while (!_cancelled && _www != null && !_www.isDone)
			{
				yield return null;
			}

			if (_cancelled || _www == null)
			{
				Notify(409, "Cancelled", null);
				yield break;
			}

			int status = 200;
			string statusText = "OK";
			string err = _www.error;
			byte[] respBody = _www.bytes;
			Dictionary<string, string> respHeaders = new Dictionary<string, string>();
			if (_www.responseHeaders != null)
			{
				foreach (KeyValuePair<string, string> h in _www.responseHeaders)
				{
					respHeaders[h.Key] = h.Value;
					if (string.Equals(h.Key, "STATUS", StringComparison.OrdinalIgnoreCase) ||
					    string.Equals(h.Key, "NULL", StringComparison.OrdinalIgnoreCase))
					{
						// e.g. "HTTP/1.1 403 Forbidden"
						ParseStatusLine(h.Value, out status, out statusText);
					}
				}
			}

			if (!string.IsNullOrEmpty(err))
			{
				// WWW packs "403 Forbidden" / "404 Not Found" into error even when body exists
				int codeFromErr;
				if (TryParseLeadingStatus(err, out codeFromErr))
				{
					status = codeFromErr;
					statusText = err;
				}
				else if (respBody == null || respBody.Length == 0)
				{
					Debug.LogError(string.Format("[WwwHttp] fail err={0} url={1}", err, url));
					Notify(475, err, null);
					_www.Dispose();
					_www = null;
					yield break;
				}
			}

			if (status >= 400)
			{
				string preview = respBody != null && respBody.Length > 0 ? Encoding.UTF8.GetString(respBody, 0, Math.Min(200, respBody.Length)) : "";
				Debug.LogError(string.Format("[WwwHttp] HTTP {0} {1} url={2} body={3}", status, statusText, url, preview));
			}
			else
			{
				Debug.Log(string.Format("[WwwHttp] HTTP {0} bytes={1}", status, respBody != null ? respBody.Length : 0));
			}

			if (_delegate != null)
			{
				HttpResponse httpResponse = new HttpResponse(status, respHeaders);
				if (httpResponse.HasError)
				{
					httpResponse.Error = new Error(status, statusText);
				}
				httpResponse.OriginalBody = respBody ?? new byte[0];
				_delegate(httpResponse);
			}

			_www.Dispose();
			_www = null;
		}

		private void Notify(int statusCode, string errorMessage, byte[] body)
		{
			if (_delegate == null)
			{
				return;
			}
			HttpResponse httpResponse = new HttpResponse(statusCode);
			httpResponse.Error = new Error(statusCode, errorMessage);
			httpResponse.OriginalBody = body ?? new byte[0];
			_delegate(httpResponse);
		}

		private static void ParseStatusLine(string line, out int status, out string text)
		{
			status = 200;
			text = "OK";
			if (string.IsNullOrEmpty(line))
			{
				return;
			}
			// "HTTP/1.1 403 Forbidden"
			string[] parts = line.Split(new char[] { ' ' }, 3);
			if (parts.Length >= 2)
			{
				int.TryParse(parts[1], out status);
			}
			if (parts.Length >= 3)
			{
				text = parts[2];
			}
		}

		private static bool TryParseLeadingStatus(string err, out int code)
		{
			code = 0;
			if (string.IsNullOrEmpty(err) || err.Length < 3)
			{
				return false;
			}
			if (char.IsDigit(err[0]) && char.IsDigit(err[1]) && char.IsDigit(err[2]))
			{
				return int.TryParse(err.Substring(0, 3), out code);
			}
			return false;
		}
	}
}
