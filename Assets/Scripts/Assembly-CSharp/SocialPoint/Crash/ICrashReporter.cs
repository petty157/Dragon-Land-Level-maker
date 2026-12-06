using System;

namespace SocialPoint.Crash
{
	public interface ICrashReporter : IDisposable
	{
		bool ErrorLogActive { get; set; }

		bool ExceptionLogActive { get; set; }

		bool WasEnabled { get; }

		void ForceCrash();

		void Enable();

		void Disable();

		void ClearUniqueExceptions();

		void ReportHandledException(Exception e);
	}
}
