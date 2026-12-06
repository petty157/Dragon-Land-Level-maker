using System;
using System.Collections;
using System.Collections.Generic;

namespace SocialPoint.Utils
{
	public class PriorityQueue<TPriority, TValue> : IDisposable, IEnumerable, ICloneable, IEnumerable<TValue>
	{
		protected SortedList<TPriority, Queue<TValue>> _queues;

		[Obsolete("iterate over the queue")]
		public IEnumerable<TValue> All
		{
			get
			{
				return (IEnumerable<TValue>)GetEnumerator();
			}
		}

		public int Count
		{
			get
			{
				int num = 0;
				foreach (KeyValuePair<TPriority, Queue<TValue>> queue in _queues)
				{
					num += queue.Value.Count;
				}
				return num;
			}
		}

		public PriorityQueue(IComparer<TPriority> comparer = null)
		{
			_queues = new SortedList<TPriority, Queue<TValue>>(new ReverseComparer<TPriority>(comparer));
		}

		public PriorityQueue(PriorityQueue<TPriority, TValue> other)
		{
			_queues = other.CopyQueues();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		protected SortedList<TPriority, Queue<TValue>> CopyQueues()
		{
			SortedList<TPriority, Queue<TValue>> sortedList = new SortedList<TPriority, Queue<TValue>>(_queues.Comparer);
			foreach (KeyValuePair<TPriority, Queue<TValue>> queue in _queues)
			{
				sortedList[queue.Key] = new Queue<TValue>(queue.Value);
			}
			return sortedList;
		}

		public void Dispose()
		{
			Clear();
		}

		public virtual object Clone()
		{
			return new PriorityQueue<TPriority, TValue>(this);
		}

		public void Add(TPriority priority, TValue obj)
		{
			Queue<TValue> value;
			if (!_queues.TryGetValue(priority, out value))
			{
				value = new Queue<TValue>();
				_queues.Add(priority, value);
			}
			value.Enqueue(obj);
		}

		[Obsolete("Use Add")]
		public void Enqueue(TPriority priority, TValue obj)
		{
			Add(priority, obj);
		}

		public TValue Remove()
		{
			foreach (KeyValuePair<TPriority, Queue<TValue>> queue in _queues)
			{
				if (queue.Value.Count > 0)
				{
					return queue.Value.Dequeue();
				}
			}
			return default(TValue);
		}

		[Obsolete("Use Remove")]
		public TValue Dequeue()
		{
			return Remove();
		}

		public bool Remove(TValue value)
		{
			bool result = false;
			for (int i = 0; i < _queues.Count; i++)
			{
				TPriority key = _queues.Keys[i];
				if (!_queues[key].Contains(value))
				{
					continue;
				}
				result = true;
				Queue<TValue> queue = new Queue<TValue>();
				foreach (TValue item in _queues[key])
				{
					if (!EqualityComparer<TValue>.Default.Equals(item, value))
					{
						queue.Enqueue(item);
					}
				}
				_queues[key] = queue;
			}
			return result;
		}

		public IEnumerator<TValue> GetEnumerator()
		{
			foreach (KeyValuePair<TPriority, Queue<TValue>> queue in _queues)
			{
				foreach (TValue item in queue.Value)
				{
					yield return item;
				}
			}
		}

		public void Clear()
		{
			_queues.Clear();
		}
	}
}
