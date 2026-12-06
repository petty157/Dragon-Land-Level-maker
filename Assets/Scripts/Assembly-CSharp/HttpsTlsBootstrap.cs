using System;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public static class HttpsTlsBootstrap
{
	private static bool _tlsReady;

	public static void EnsureTls12ForDotNet()
	{
		if (_tlsReady) return;
		_tlsReady = true;
		try
		{
			ServicePointManager.SecurityProtocol = (SecurityProtocolType)(48 | 192 | 768 | 3072);
			ServicePointManager.ServerCertificateValidationCallback = AcceptAllCerts;
			ServicePointManager.Expect100Continue = false;
			Debug.Log("[HttpsTlsBootstrap] TLS1.2 enabled");
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[HttpsTlsBootstrap] TLS setup: " + ex.Message);
		}
	}

	private static bool AcceptAllCerts(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
	{
		return true;
	}

	public static void EnsureCaAndEnv()
	{
		EnsureTls12ForDotNet();
	}

	public static void ForceHttpsPrefs()
	{
		EnsureTls12ForDotNet();
#if UNITY_EDITOR
		// Level Maker Play is offline — do not force the old 5192 API URL.
		if (DL_LevelMakerNativeSession.Active)
		{
			PlayerPrefs.DeleteKey("pref_environment_sps_v2");
			PlayerPrefs.Save();
			Debug.Log("[HttpsTlsBootstrap] Level Maker offline — skipped 5192 API prefs.");
			return;
		}
#endif
		PlayerPrefs.SetString("pref_environment_sps_v2", "http://127.0.0.1:5192/RHJhZ29uTGFuZA/api/v3/");
		PlayerPrefs.Save();
		Debug.Log("[HttpsTlsBootstrap] Connected to localhost server: http://127.0.0.1:5192/RHJhZ29uTGFuZA/api/v3/");
	}
}
