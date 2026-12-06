using System;

namespace SocialPoint.Utils
{
	public interface IState : ICloneable
	{
		void OnStateLoad();

		void OnStateUnload();

		void OnStateEnter();

		void OnStateExit();

		void Update();

		void FixedUpdate();
	}
}
