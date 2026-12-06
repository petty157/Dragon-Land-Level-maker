using System.Runtime.InteropServices;

namespace SocialPoint.Network
{
	public class CurlBridge
	{
		public struct RequestStruct
		{
			public int Id;

			[MarshalAs(UnmanagedType.LPStr)]
			public string Url;

			[MarshalAs(UnmanagedType.LPStr)]
			public string Query;

			[MarshalAs(UnmanagedType.LPStr)]
			public string Method;

			public int Timeout;

			public int ActivityTimeout;

			[MarshalAs(UnmanagedType.LPStr)]
			public string Proxy;

			[MarshalAs(UnmanagedType.LPStr)]
			public string Headers;

			[MarshalAs(UnmanagedType.LPArray)]
			public byte[] Body;

			public int BodyLength;
		}

		private const string PluginModuleName = "sp_unity_curl";

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlGetError(int id, byte[] data);

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlGetBody(int id, byte[] data);

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlGetHeaders(int id, byte[] data);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetResponseCode(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetErrorCode(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetErrorLength(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetBodyLength(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetHeadersLength(int id);

		[DllImport("sp_unity_curl")]
		public static extern double SPUnityCurlGetConnectTime(int id);

		[DllImport("sp_unity_curl")]
		public static extern double SPUnityCurlGetTotalTime(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetDownloadSize(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlGetDownloadSpeed(int id);

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlInit();

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlDestroy();

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlCreateConn();

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlDestroyConn(int id);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlSend(RequestStruct data);

		[DllImport("sp_unity_curl")]
		public static extern int SPUnityCurlUpdate(int id);

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlOnApplicationPause(bool pause);

		[DllImport("sp_unity_curl")]
		public static extern void SPUnityCurlSetConfig(string name);
	}
}
