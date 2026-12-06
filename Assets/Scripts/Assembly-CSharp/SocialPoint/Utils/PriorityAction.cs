using System;
using System.Collections.Generic;

namespace SocialPoint.Utils
{
	public class PriorityAction<T> : PriorityQueue<T, Action>
	{
		private Action<T> _defaultAction;

		public PriorityAction()
			: base((IComparer<T>)null)
		{
		}

		public PriorityAction(PriorityAction<T> other)
			: base((PriorityQueue<T, Action>)other)
		{
		}

		public override object Clone()
		{
			return new PriorityAction<T>(this);
		}

		public void Add(Action<T> action)
		{
			_defaultAction = (Action<T>)Delegate.Combine(_defaultAction, action);
		}

		public void Remove(Action<T> action)
		{
			_defaultAction = (Action<T>)Delegate.Remove(_defaultAction, action);
		}

		public void Run()
		{
			SortedList<T, Queue<Action>> sortedList = CopyQueues();
			foreach (KeyValuePair<T, Queue<Action>> item in sortedList)
			{
				if (_defaultAction != null)
				{
					_defaultAction(item.Key);
				}
				foreach (Action item2 in item.Value)
				{
					if (item2 != null)
					{
						item2();
					}
				}
			}
		}
	}
	public class PriorityAction : PriorityAction<int>
	{
		public PriorityAction()
		{
		}

		public PriorityAction(PriorityAction other)
			: base((PriorityAction<int>)other)
		{
		}
	}
}
