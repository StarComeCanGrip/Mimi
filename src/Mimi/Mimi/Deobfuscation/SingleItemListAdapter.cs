using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace Mimi.Deobfuscation;

internal sealed class SingleItemListAdapter<oYLAcMHZzbsq2iUtT79F> : IEnumerable, ICollection, IList, IEnumerable<oYLAcMHZzbsq2iUtT79F>, IReadOnlyCollection<oYLAcMHZzbsq2iUtT79F>, IReadOnlyList<oYLAcMHZzbsq2iUtT79F>, ICollection<oYLAcMHZzbsq2iUtT79F>, IList<oYLAcMHZzbsq2iUtT79F>
{
	private sealed class SingleItemEnumerator : IDisposable, IEnumerator, IEnumerator<oYLAcMHZzbsq2iUtT79F>
	{
		[CompilerGenerated]
		private readonly oYLAcMHZzbsq2iUtT79F PdRKoTtfLjJ;

		[CompilerGenerated]
		private bool OOUKoAr6hv4;

		object IEnumerator.Current => PdRKoTtfLjJ;

		oYLAcMHZzbsq2iUtT79F IEnumerator<oYLAcMHZzbsq2iUtT79F>.Current => PdRKoTtfLjJ;

		public SingleItemEnumerator(oYLAcMHZzbsq2iUtT79F Rq1lYIKosGnkIQOWmLq3)
		{
			PdRKoTtfLjJ = Rq1lYIKosGnkIQOWmLq3;
		}

		bool IEnumerator.MoveNext()
		{
			if (OOUKoAr6hv4)
			{
				return false;
			}
			return OOUKoAr6hv4 = true;
		}

		void IEnumerator.Reset()
		{
			OOUKoAr6hv4 = false;
		}

		void IDisposable.Dispose()
		{
		}

		static SingleItemEnumerator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private readonly oYLAcMHZzbsq2iUtT79F Ra3HUG5RoWE;

	int ICollection.Count => 1;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	object? IList.this[int P_0]
	{
		get
		{
			if (P_0 != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return Ra3HUG5RoWE;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	bool IList.IsFixedSize => true;

	bool IList.IsReadOnly => true;

	int IReadOnlyCollection<oYLAcMHZzbsq2iUtT79F>.Count => 1;

	oYLAcMHZzbsq2iUtT79F IReadOnlyList<oYLAcMHZzbsq2iUtT79F>.this[int P_0]
	{
		get
		{
			if (P_0 != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return Ra3HUG5RoWE;
		}
	}

	int ICollection<oYLAcMHZzbsq2iUtT79F>.Count => 1;

	bool ICollection<oYLAcMHZzbsq2iUtT79F>.IsReadOnly => true;

	oYLAcMHZzbsq2iUtT79F IList<oYLAcMHZzbsq2iUtT79F>.this[int P_0]
	{
		get
		{
			if (P_0 != 0)
			{
				throw new IndexOutOfRangeException();
			}
			return Ra3HUG5RoWE;
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public SingleItemListAdapter(oYLAcMHZzbsq2iUtT79F jolQuqHUgZV8ThkgVFHd)
	{
		Ra3HUG5RoWE = jolQuqHUgZV8ThkgVFHd;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return new SingleItemEnumerator(Ra3HUG5RoWE);
	}

	void ICollection.CopyTo(Array array, int P_1)
	{
		array.SetValue(Ra3HUG5RoWE, P_1);
	}

	int IList.Add(object? value)
	{
		throw new NotSupportedException();
	}

	void IList.Clear()
	{
		throw new NotSupportedException();
	}

	bool IList.Contains(object? value)
	{
		return EqualityComparer<oYLAcMHZzbsq2iUtT79F>.Default.Equals(Ra3HUG5RoWE, (oYLAcMHZzbsq2iUtT79F)value);
	}

	int IList.IndexOf(object? value)
	{
		if (!EqualityComparer<oYLAcMHZzbsq2iUtT79F>.Default.Equals(Ra3HUG5RoWE, (oYLAcMHZzbsq2iUtT79F)value))
		{
			return -1;
		}
		return 0;
	}

	void IList.Insert(int P_0, object? value)
	{
		throw new NotSupportedException();
	}

	void IList.Remove(object? value)
	{
		throw new NotSupportedException();
	}

	void IList.RemoveAt(int P_0)
	{
		throw new NotSupportedException();
	}

	IEnumerator<oYLAcMHZzbsq2iUtT79F> IEnumerable<oYLAcMHZzbsq2iUtT79F>.GetEnumerator()
	{
		return new SingleItemEnumerator(Ra3HUG5RoWE);
	}

	void ICollection<oYLAcMHZzbsq2iUtT79F>.Add(oYLAcMHZzbsq2iUtT79F bL3GZ2HUHHRrwxdg2rW2)
	{
		throw new NotSupportedException();
	}

	void ICollection<oYLAcMHZzbsq2iUtT79F>.Clear()
	{
		throw new NotSupportedException();
	}

	bool ICollection<oYLAcMHZzbsq2iUtT79F>.Contains(oYLAcMHZzbsq2iUtT79F PKEj1CHU0SxekrCQFyPV)
	{
		return EqualityComparer<oYLAcMHZzbsq2iUtT79F>.Default.Equals(Ra3HUG5RoWE, PKEj1CHU0SxekrCQFyPV);
	}

	void ICollection<oYLAcMHZzbsq2iUtT79F>.CopyTo(oYLAcMHZzbsq2iUtT79F[] array, int P_1)
	{
		array[P_1] = Ra3HUG5RoWE;
	}

	bool ICollection<oYLAcMHZzbsq2iUtT79F>.Remove(oYLAcMHZzbsq2iUtT79F JhSC6lHUEg8GPpkkO0D8)
	{
		throw new NotSupportedException();
	}

	int IList<oYLAcMHZzbsq2iUtT79F>.IndexOf(oYLAcMHZzbsq2iUtT79F MAvIZ8HUKu24sujOFTD9)
	{
		if (!EqualityComparer<oYLAcMHZzbsq2iUtT79F>.Default.Equals(Ra3HUG5RoWE, MAvIZ8HUKu24sujOFTD9))
		{
			return -1;
		}
		return 0;
	}

	void IList<oYLAcMHZzbsq2iUtT79F>.Insert(int P_0, oYLAcMHZzbsq2iUtT79F DJiyPMHUPFpBFpoi6xiR)
	{
		throw new NotSupportedException();
	}

	void IList<oYLAcMHZzbsq2iUtT79F>.RemoveAt(int P_0)
	{
		throw new NotSupportedException();
	}

	static SingleItemListAdapter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
