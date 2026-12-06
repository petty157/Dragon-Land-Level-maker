using SocialPoint.Hardware;
using SocialPoint.Network;
using UnityEngine;

namespace SocialPoint.Crash
{
	public class SocialPointCrashReporter : DeviceCrashReporter
	{
		public SocialPointCrashReporter(MonoBehaviour behaviour, IHttpClient client, IDeviceInfo deviceInfo, BreadcrumbManager breadcrumbs = null)
			: base(behaviour, client, deviceInfo, breadcrumbs)
		{
		}
	}
}
