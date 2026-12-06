using System;
using System.Collections;
using System.IO;
using System.Net;
using System.Threading;
using UnityEngine;

namespace SocialPoint.Network
{
	public class WebAsync
	{
		private float _timeout;

		private bool _readingResponse;

		public bool IsResponseTimeOut;

		public bool IsResponseCompleted;

		public WebRequest WebRequest;

		public WebResponse WebResponse;

		public byte[] BufferRead = new byte[1024];

		public string ErrorMessage;

		public MemoryStream ResponseBody = new MemoryStream();

		public bool IsUrlcheckingCompleted;

		public bool IsUrlMissing;

		public WebAsync(float timeout = 10f)
		{
			_timeout = timeout;
		}

		public IEnumerator SetPostData(HttpWebRequest webRequest, byte[] postData)
		{
			IAsyncResult asyncResult = null;
			try
			{
				asyncResult = webRequest.BeginGetRequestStream(GetRequestStreamCallback, webRequest);
			}
			catch (WebException ex)
			{
				WebException webException = ex;
				Debug.Log("[WebAsync] Error message while getting stream from request '" + webRequest.RequestUri.ToString() + "': " + webException.Message);
				ErrorMessage = webException.Message;
				yield break;
			}
			if (_timeout > 0f)
			{
				ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, ScanTimeoutCallback, webRequest, (int)(_timeout * 1000f), true);
			}
			while (!asyncResult.IsCompleted)
			{
				yield return null;
			}
			try
			{
				Stream stream = webRequest.EndGetRequestStream(asyncResult);
				stream.Write(postData, 0, postData.Length);
				stream.Close();
			}
			catch (WebException ex2)
			{
				Debug.Log("[WebAsync] Error message while getting stream from request '" + webRequest.RequestUri.ToString() + "': " + ex2.Message);
				ErrorMessage = ex2.Message;
			}
		}

		public IEnumerator GetResponseText(HttpWebResponse webRequest)
		{
			_readingResponse = true;
			Stream stream = null;
			while (stream == null)
			{
				stream = webRequest.GetResponseStream();
				yield return null;
			}
			stream.BeginRead(BufferRead, 0, 1024, ReadCallBack, webRequest);
			while (_readingResponse)
			{
				yield return null;
			}
		}

		private static void GetRequestStreamCallback(IAsyncResult asyncResult)
		{
		}

		private void ReadCallBack(IAsyncResult asyncResult)
		{
			HttpWebResponse httpWebResponse = (HttpWebResponse)asyncResult.AsyncState;
			Stream responseStream = httpWebResponse.GetResponseStream();
			int num = responseStream.EndRead(asyncResult);
			try
			{
				if (num > 0)
				{
					ResponseBody.Write(BufferRead, 0, num);
					responseStream.BeginRead(BufferRead, 0, BufferRead.Length, ReadCallBack, httpWebResponse);
				}
				else
				{
					_readingResponse = false;
					responseStream.Close();
				}
			}
			catch (Exception ex)
			{
				ErrorMessage = ex.Message;
				_readingResponse = false;
			}
		}

		public IEnumerator GetResponse(HttpWebRequest webRequest)
		{
			IsResponseCompleted = false;
			WebRequest = webRequest;
			IAsyncResult asyncResult = webRequest.BeginGetResponse(GetResponseCallback, this);
			ThreadPool.RegisterWaitForSingleObject(asyncResult.AsyncWaitHandle, ScanTimeoutCallback, this, (int)(_timeout * 1000f), true);
			while (!asyncResult.IsCompleted)
			{
				yield return null;
			}
			IsResponseCompleted = true;
		}

		private void GetResponseCallback(IAsyncResult asyncResult)
		{
			try
			{
				WebResponse = WebRequest.EndGetResponse(asyncResult);
			}
			catch (WebException ex)
			{
				WebResponse = ex.Response;
				ErrorMessage = "From callback, " + ex.Message;
			}
		}

		private void ScanTimeoutCallback(object obj, bool timedOut)
		{
			if (timedOut)
			{
				WebAsync webAsync = (WebAsync)obj;
				if (webAsync != null)
				{
					IsResponseTimeOut = true;
					webAsync.WebRequest.Abort();
				}
			}
			else
			{
				RegisteredWaitHandle registeredWaitHandle = (RegisteredWaitHandle)obj;
				if (registeredWaitHandle != null)
				{
					registeredWaitHandle.Unregister(null);
				}
			}
		}
	}
}
