using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using SocialPoint.Base;
using UnityEngine;

namespace SocialPoint.Network
{
	public class CurlHttpConnection : BaseYieldHttpConnection
	{
		private const char kHeaderEnd = '\n';

		private const char kHeaderSeparator = ':';

		private byte[] _body;

		public string _headers;

		private int _respCode;

		private int _connectionId;

		private bool _dataReceived;

		private double _downloadSize;

		private double _downloadSpeed;

		private double _connectTime;

		private double _totalTime;

		private HttpRequest _request;

		private HttpResponseDelegate _delegate;

		private Error _error;

		private bool _cancelled;

		public CurlHttpConnection(int connectionId, HttpRequest req, HttpResponseDelegate del)
		{
            DL_LevelMakerReleaseSafety.RequireLocalFile(req == null || req.Url == null ? null : req.Url.AbsoluteUri, "native HTTP connection");
			_connectionId = connectionId;
			_request = req;
			_delegate = del;
			_dataReceived = false;
			Send(_connectionId, _request);
		}

		public override IEnumerator Update()
		{
			while (!_dataReceived)
			{
				int isFinished = CurlBridge.SPUnityCurlUpdate(_connectionId);
				if (isFinished == 1)
				{
					ReceiveData();
					break;
				}
				yield return null;
			}
		}

		public override void RemoveEvent()
		{
			_delegate = null;
		}

		private int GetResponseErrorCode(int code)
		{
			switch ((CurlError)code)
			{
			case CurlError.CURLE_UNSUPPORTED_PROTOCOL:
			case CurlError.CURLE_FAILED_INIT:
			case CurlError.CURLE_URL_MALFORMAT:
				return 400;
			case CurlError.CURLE_COULDNT_RESOLVE_PROXY:
			case CurlError.CURLE_COULDNT_RESOLVE_HOST:
			case CurlError.CURLE_COULDNT_CONNECT:
			case CurlError.CURLE_REMOTE_ACCESS_DENIED:
			case CurlError.CURLE_HTTP_RETURNED_ERROR:
			case CurlError.CURLE_SSL_CONNECT_ERROR:
			case CurlError.CURLE_TOO_MANY_REDIRECTS:
			case CurlError.CURLE_PEER_FAILED_VERIFICATION:
			case CurlError.CURLE_GOT_NOTHING:
			case CurlError.CURLE_SEND_ERROR:
			case CurlError.CURLE_RECV_ERROR:
			case CurlError.CURLE_REMOTE_DISK_FULL:
			case CurlError.CURLE_REMOTE_FILE_EXISTS:
				return 475;
			case CurlError.CURLE_SSL_ENGINE_NOTFOUND:
			case CurlError.CURLE_SSL_ENGINE_SETFAILED:
			case CurlError.CURLE_SSL_CERTPROBLEM:
			case CurlError.CURLE_SSL_CIPHER:
			case CurlError.CURLE_SSL_CACERT:
			case CurlError.CURLE_USE_SSL_FAILED:
			case CurlError.CURLE_SSL_ENGINE_INITFAILED:
			case CurlError.CURLE_SSL_PINNEDPUBKEYNOTMATCH:
				return 476;
			case CurlError.CURLE_OPERATION_TIMEDOUT:
				return 408;
			case CurlError.CURLE_ABORTED_BY_CALLBACK:
				return 409;
			default:
				return 600 + code;
			}
		}

		public HttpResponse getResponse()
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			if (_headers != null)
			{
				string[] array = _headers.Split('\n');
				for (int i = 1; i < array.Length; i++)
				{
					if (array[i].Length >= 3)
					{
						string[] array2 = array[i].Split(':');
						if (array2.Length >= 2)
						{
							dictionary.Add(array2[0].Trim(), array2[1].Trim());
						}
					}
				}
			}
			HttpResponse httpResponse = new HttpResponse(_respCode, dictionary);
			if (_cancelled)
			{
				httpResponse.Error = new Error(409, "Connection was cancelled");
			}
			else if (!Error.IsNullOrEmpty(_error))
			{
				httpResponse.Error = _error;
				httpResponse.StatusCode = _error.Code;
			}
			else if (httpResponse.HasError)
			{
				httpResponse.Error = new Error(httpResponse.StatusCode, "HTTP Server responded with error code.");
			}
			httpResponse.OriginalBody = _body;
			httpResponse.DownloadSize = _downloadSize;
			httpResponse.DownloadSpeed = _downloadSpeed;
			httpResponse.ConnectionDuration = _connectTime;
			httpResponse.TransferDuration = _totalTime - _connectTime;
			return httpResponse;
		}

		public override void Cancel()
		{
			_cancelled = true;
			ReceiveData();
		}

		private static CurlBridge.RequestStruct CreateRequestStruct(HttpRequest request, int id = 0)
		{
			CurlBridge.RequestStruct result = default(CurlBridge.RequestStruct);
			string text = string.Empty;
			string text2 = string.Empty;
			if (request.Url != null)
			{
				text = request.Url.GetLeftPart(UriPartial.Path);
				text2 = request.Url.Query;
				if (!string.IsNullOrEmpty(text) && text.EndsWith("/"))
				{
					text = text.Substring(0, text.Length - 1);
				}
				if (!string.IsNullOrEmpty(text2) && text2.StartsWith("?"))
				{
					text2 = text2.Substring(1);
				}
			}
			result.Id = id;
			result.Url = text;
			result.Query = text2;
			result.Method = request.Method.ToString();
			result.Timeout = (int)request.Timeout;
			result.ActivityTimeout = (int)request.ActivityTimeout;
			result.Proxy = request.Proxy;
			result.Headers = request.ToStringHeaders();
			result.Body = request.Body;
			result.BodyLength = ((request.Body != null) ? request.Body.Length : 0);
			return result;
		}

		private void Send(int id, HttpRequest req)
		{
			CurlBridge.RequestStruct data = CreateRequestStruct(req, id);
			if (CurlBridge.SPUnityCurlSend(data) == 0)
			{
				ReceiveData();
			}
		}

		private void ReceiveData()
		{
			_dataReceived = true;
			int num = CurlBridge.SPUnityCurlGetBodyLength(_connectionId);
			int num2 = CurlBridge.SPUnityCurlGetHeadersLength(_connectionId);
			_connectTime = CurlBridge.SPUnityCurlGetConnectTime(_connectionId);
			_totalTime = CurlBridge.SPUnityCurlGetTotalTime(_connectionId);
			_downloadSize = CurlBridge.SPUnityCurlGetDownloadSize(_connectionId);
			_downloadSpeed = CurlBridge.SPUnityCurlGetDownloadSpeed(_connectionId);
			_respCode = CurlBridge.SPUnityCurlGetResponseCode(_connectionId);
			_error = null;
			int num3 = CurlBridge.SPUnityCurlGetErrorCode(_connectionId);
			if (num3 != 0)
			{
				int num4 = CurlBridge.SPUnityCurlGetErrorLength(_connectionId);
				byte[] array = new byte[num4];
				CurlBridge.SPUnityCurlGetError(_connectionId, array);
				_error = new Error(GetResponseErrorCode(num3), Encoding.ASCII.GetString(array));
				Debug.Log("[CURL ERROR] " + _error.ToString());
			}
			_body = new byte[0];
			if (num > 0)
			{
				_body = new byte[num];
				CurlBridge.SPUnityCurlGetBody(_connectionId, _body);
			}
			_headers = string.Empty;
			if (num2 > 0)
			{
				byte[] array2 = new byte[num2];
				CurlBridge.SPUnityCurlGetHeaders(_connectionId, array2);
				_headers = Encoding.ASCII.GetString(array2);
			}
			CurlBridge.SPUnityCurlDestroyConn(_connectionId);
			HttpResponse httpResponse = null;
			try
			{
				httpResponse = getResponse();
			}
			catch (Exception ex)
			{
				Debug.LogError(ex.ToString());
				return;
			}
			if (_delegate != null)
			{
				_delegate(httpResponse);
			}
		}
	}
}
