using System;

namespace SocialPoint.Utils
{
	public abstract class BaseMemberAttributeObserver<T, A> : IDisposable, ICloneable, IMemberAttributeObserver<A> where T : class where A : Attribute
	{
		public bool Supports(object obj, A attr)
		{
			return obj as T != null;
		}

		public object Apply(object obj, A attr)
		{
			T val = obj as T;
			if (val == null)
			{
				throw new InvalidOperationException(string.Format("Argument needs to be of type {0}", typeof(T).FullName));
			}
			return ApplyType(val, attr);
		}

		public virtual void Dispose()
		{
		}

		public abstract object Clone();

		protected abstract T ApplyType(T obj, A attr);
	}
}
