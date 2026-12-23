using System;
using System.Collections;
using System.Collections.Generic;

namespace AMDaemon
{
	/// <summary>
	/// Managed replacement for AMDaemon.NET.LazyCollection&lt;T&gt;. The recovered
	/// simulation never produces a populated collection from the native bridge, so
	/// an empty, indexable collection is the correct managed fallback.
	/// </summary>
	public sealed class LazyCollection<T> : IReadOnlyList<T>
	{
		private static readonly LazyCollection<T> _empty = new LazyCollection<T>(new T[0]);

		public static LazyCollection<T> Empty
		{
			get { return _empty; }
		}

		private readonly T[] _items;

		public LazyCollection(T[] items)
		{
			_items = items ?? new T[0];
		}

		public T this[int index]
		{
			get
			{
				if (index < 0 || index >= _items.Length)
				{
					return default(T);
				}
				return _items[index];
			}
		}

		public int Count
		{
			get { return _items.Length; }
		}

		public IEnumerator<T> GetEnumerator()
		{
			return ((IEnumerable<T>)_items).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _items.GetEnumerator();
		}
	}
}
