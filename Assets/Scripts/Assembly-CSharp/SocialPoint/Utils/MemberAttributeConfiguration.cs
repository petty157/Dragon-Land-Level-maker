using System;
using System.Collections.Generic;
using System.Reflection;

namespace SocialPoint.Utils
{
	public class MemberAttributeConfiguration<A> : IDisposable where A : Attribute
	{
		private const BindingFlags MemberBindingFlags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

		private IList<IMemberAttributeObserver<A>> _prototypes;

		private IDictionary<A, IMemberAttributeObserver<A>> _observers;

		public MemberAttributeConfiguration(List<IMemberAttributeObserver<A>> prototypes = null)
		{
			_observers = new Dictionary<A, IMemberAttributeObserver<A>>();
			if (prototypes == null)
			{
				prototypes = new List<IMemberAttributeObserver<A>>();
			}
			_prototypes = prototypes;
		}

		public virtual void Dispose()
		{
			foreach (IMemberAttributeObserver<A> prototype in _prototypes)
			{
				prototype.Dispose();
			}
			_prototypes.Clear();
			foreach (KeyValuePair<A, IMemberAttributeObserver<A>> observer in _observers)
			{
				observer.Value.Dispose();
			}
			_observers.Clear();
		}

		public void AddObserver(IMemberAttributeObserver<A> observer)
		{
			if (observer == null)
			{
				throw new ArgumentNullException("observer");
			}
			if (!_prototypes.Contains(observer))
			{
				_prototypes.Add(observer);
			}
		}

		private object Apply(object prop, A attr)
		{
			IMemberAttributeObserver<A> value = null;
			if (!_observers.TryGetValue(attr, out value))
			{
				foreach (IMemberAttributeObserver<A> prototype in _prototypes)
				{
					if (prototype.Supports(prop, attr))
					{
						value = (IMemberAttributeObserver<A>)prototype.Clone();
						_observers.Add(attr, value);
						break;
					}
				}
			}
			if (value != null)
			{
				return value.Apply(prop, attr);
			}
			throw new InvalidOperationException(string.Format("Could not find any way to manage object of type '{0}'.", prop.GetType().FullName));
		}

		public void Apply(object obj)
		{
			if (obj == null)
			{
				return;
			}
			Type type = obj.GetType();
			PropertyInfo[] properties = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (PropertyInfo propertyInfo in properties)
			{
				object[] customAttributes = propertyInfo.GetCustomAttributes(typeof(A), true);
				foreach (object obj2 in customAttributes)
				{
					A attr = (A)obj2;
					object value = propertyInfo.GetValue(obj, null);
					value = Apply(value, attr);
					propertyInfo.SetValue(obj, value, null);
				}
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			foreach (FieldInfo fieldInfo in fields)
			{
				object[] customAttributes2 = fieldInfo.GetCustomAttributes(typeof(A), true);
				foreach (object obj3 in customAttributes2)
				{
					A attr2 = (A)obj3;
					object value2 = fieldInfo.GetValue(obj);
					value2 = Apply(value2, attr2);
					fieldInfo.SetValue(obj, value2);
				}
			}
		}
	}
}
