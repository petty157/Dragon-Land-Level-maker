using System;
using SocialPoint.Attributes;
using SocialPoint.ServerSync;

namespace SocialPoint.Events
{
	public interface IEventTracker : IDisposable
	{
		event EventDataSetupDelegate DataSetup;

		event EventTrackerErrorDelegate GeneralError;

		void Start();

		void Stop();

		void Reset();

		bool Send();

		void TrackSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		void TrackUrgentSystemEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		void TrackEvent(string eventName, AttrDic data = null, CommandErrorDelegate del = null);

		void TrackFunnel(FunnelOperation op);

		void TrackLevelUp(int lvl, AttrDic data = null);

		void TrackResource(ResourceOperation op);
	}
}
