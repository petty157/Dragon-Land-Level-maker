using System;

namespace SocialPoint.Base
{
	public interface IDebugLogger
	{
		void Log(string message);

		void LogWarning(string message);

		void LogError(string message);

		void LogException(Exception exception);
	}
}
