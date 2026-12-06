using System.Collections;
using SocialPoint.AppEvents;
using UnityEngine;

namespace SocialPoint.Network
{
	public class CurlHttpClient : BaseYieldHttpClient
	{
		private static int _initCount;

		private IAppEvents _appEvents;

		public IAppEvents AppEvents
		{
			set
			{
				DisconnectAppEvents();
				_appEvents = value;
				if (_appEvents != null)
				{
					_appEvents.RegisterWillGoBackground(-1000, OnWillGoBackground);
					_appEvents.WasOnBackground += WasOnBackground;
				}
			}
		}

		public string Config
		{
			set
			{
				CurlBridge.SPUnityCurlSetConfig(value);
			}
		}

		public CurlHttpClient(MonoBehaviour mono)
			: base(mono)
		{
			Init();
		}

		private void DisconnectAppEvents()
		{
			if (_appEvents != null)
			{
				_appEvents.UnregisterWillGoBackground(OnWillGoBackground);
				_appEvents.WasOnBackground -= WasOnBackground;
			}
		}

		private void Init()
		{
			HttpsTlsBootstrap.EnsureCaAndEnv();
			if (_initCount == 0)
			{
				CurlBridge.SPUnityCurlInit();
			}
			_initCount++;
		}

		public override void Dispose()
		{
			base.Dispose();
			DisconnectAppEvents();
			_initCount--;
			if (_initCount <= 0)
			{
				CurlBridge.SPUnityCurlDestroy();
			}
		}

		private void OnWillGoBackground()
		{
			if (Current != null)
			{
				IEnumerator enumerator = Current.Update();
				enumerator.MoveNext();
			}
			CurlBridge.SPUnityCurlOnApplicationPause(true);
		}

		private void WasOnBackground()
		{
			CurlBridge.SPUnityCurlOnApplicationPause(false);
		}

		protected override BaseYieldHttpConnection CreateConnection(HttpRequest req, HttpResponseDelegate del)
		{
			if (_initCount == 0)
			{
				Init();
			}
			int connectionId = CurlBridge.SPUnityCurlCreateConn();
			return new CurlHttpConnection(connectionId, req, del);
		}
	}
}
