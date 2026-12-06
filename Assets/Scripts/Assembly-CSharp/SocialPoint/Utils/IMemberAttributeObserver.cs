using System;

namespace SocialPoint.Utils
{
	public interface IMemberAttributeObserver<A> : IDisposable, ICloneable where A : Attribute
	{
		bool Supports(object obj, A attr);

		object Apply(object obj, A attr);
	}
}
