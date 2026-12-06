using System;
using System.Collections;
using SocialPoint.Utils;
using UnityEngine;

namespace SocialPoint.Network
{
	public abstract class BaseYieldHttpClient : IDisposable, IHttpClient
	{
		protected BaseYieldHttpConnection Current;

		protected PriorityQueue<HttpRequestPriority, BaseYieldHttpConnection> Pending;

		private MonoBehaviour _behaviour;

		private Coroutine _update;

		private string _defaultProxy;

		[Obsolete("Please use the RequestSetup event to set default request values")]
		public string DefaultProxy
		{
			set
			{
				_defaultProxy = value;
			}
		}

		public event HttpRequestDelegate RequestSetup;

		public BaseYieldHttpClient(MonoBehaviour behaviour)
		{
			_behaviour = behaviour;
			Pending = new PriorityQueue<HttpRequestPriority, BaseYieldHttpConnection>();
		}

		protected abstract BaseYieldHttpConnection CreateConnection(HttpRequest req, HttpResponseDelegate del);

		protected virtual void SetupHttpRequest(HttpRequest req)
		{
			if (string.IsNullOrEmpty(req.Proxy))
			{
				req.Proxy = _defaultProxy;
			}
			if (this.RequestSetup != null)
			{
				this.RequestSetup(req);
			}
		}

		public virtual void Dispose()
		{
			foreach (BaseYieldHttpConnection item in Pending)
			{
				item.Cancel();
			}
		}

		public virtual IHttpConnection Send(HttpRequest req, HttpResponseDelegate del = null)
		{
            DL_LevelMakerReleaseSafety.RequireLocalFile(req == null || req.Url == null ? null : req.Url.AbsoluteUri, "HTTP transport");
			SetupHttpRequest(req);
			req.BeforeSend();
            DL_LevelMakerReleaseSafety.RequireLocalFile(req.Url == null ? null : req.Url.AbsoluteUri, "configured HTTP transport");
			BaseYieldHttpConnection baseYieldHttpConnection = CreateConnection(req, del);
			Pending.Add(req.Priority, baseYieldHttpConnection);
			if (_update == null)
			{
				_update = _behaviour.StartCoroutine(Update());
			}
			return baseYieldHttpConnection;
		}

		public virtual IEnumerator Update()
		{
			while (Pending.Count > 0)
			{
				Current = Pending.Remove();
				IEnumerator e = Current.Update();
				while (e != null && e.MoveNext() && Current != null)
				{
					yield return e.Current;
				}
				Current = null;
			}
			_update = null;
		}
	}
}
