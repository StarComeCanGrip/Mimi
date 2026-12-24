using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace Mimi.Deobfuscation;

internal sealed class ReadOnlyArrayAdapter<V93L53HZNI6llkViVJ2p> : IEnumerable, ICollection, IList, IEnumerable<V93L53HZNI6llkViVJ2p>, IReadOnlyCollection<V93L53HZNI6llkViVJ2p>, IReadOnlyList<V93L53HZNI6llkViVJ2p>, ICollection<V93L53HZNI6llkViVJ2p>, IList<V93L53HZNI6llkViVJ2p>
{
	[CompilerGenerated]
	private readonly V93L53HZNI6llkViVJ2p[] KO6HZ18IXec;

	int ICollection.Count => KO6HZ18IXec.Length;

	bool ICollection.IsSynchronized => false;

	object ICollection.SyncRoot => this;

	object? IList.this[int P_0]
	{
		get
		{
			return KO6HZ18IXec[P_0];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	bool IList.IsFixedSize => true;

	bool IList.IsReadOnly => true;

	int IReadOnlyCollection<V93L53HZNI6llkViVJ2p>.Count => KO6HZ18IXec.Length;

	V93L53HZNI6llkViVJ2p IReadOnlyList<V93L53HZNI6llkViVJ2p>.this[int P_0] => KO6HZ18IXec[P_0];

	int ICollection<V93L53HZNI6llkViVJ2p>.Count => KO6HZ18IXec.Length;

	bool ICollection<V93L53HZNI6llkViVJ2p>.IsReadOnly => true;

	V93L53HZNI6llkViVJ2p IList<V93L53HZNI6llkViVJ2p>.this[int P_0]
	{
		get
		{
			return KO6HZ18IXec[P_0];
		}
		set
		{
			throw new NotSupportedException();
		}
	}

	public ReadOnlyArrayAdapter(V93L53HZNI6llkViVJ2p[] P_0)
	{
		KO6HZ18IXec = P_0;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable)KO6HZ18IXec).GetEnumerator();
	}

	void ICollection.CopyTo(Array array, int P_1)
	{
		((ICollection)KO6HZ18IXec).CopyTo(array, P_1);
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
		return ((IList)KO6HZ18IXec).Contains(value);
	}

	int IList.IndexOf(object? value)
	{
		return ((IList)KO6HZ18IXec).IndexOf(value);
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

	IEnumerator<V93L53HZNI6llkViVJ2p> IEnumerable<V93L53HZNI6llkViVJ2p>.GetEnumerator()
	{
		return ((IEnumerable<V93L53HZNI6llkViVJ2p>)KO6HZ18IXec).GetEnumerator();
	}

	void ICollection<V93L53HZNI6llkViVJ2p>.Add(V93L53HZNI6llkViVJ2p ccZ33bHZ9rIULOOgPnSC)
	{
		throw new NotSupportedException();
	}

	void ICollection<V93L53HZNI6llkViVJ2p>.Clear()
	{
		throw new NotSupportedException();
	}

	bool ICollection<V93L53HZNI6llkViVJ2p>.Contains(V93L53HZNI6llkViVJ2p dnNkZoHZk2wiWbgPK1ok)
	{
		return ((ICollection<V93L53HZNI6llkViVJ2p>)KO6HZ18IXec).Contains(dnNkZoHZk2wiWbgPK1ok);
	}

	void ICollection<V93L53HZNI6llkViVJ2p>.CopyTo(V93L53HZNI6llkViVJ2p[] array, int P_1)
	{
		((ICollection<V93L53HZNI6llkViVJ2p>)KO6HZ18IXec).CopyTo(array, P_1);
	}

	bool ICollection<V93L53HZNI6llkViVJ2p>.Remove(V93L53HZNI6llkViVJ2p E0QPRVHZp9FZtCOi0kHQ)
	{
		throw new NotSupportedException();
	}

	int IList<V93L53HZNI6llkViVJ2p>.IndexOf(V93L53HZNI6llkViVJ2p mVteLFHZTNLyoV40XvZc)
	{
		return ((IList<V93L53HZNI6llkViVJ2p>)KO6HZ18IXec).IndexOf(mVteLFHZTNLyoV40XvZc);
	}

	void IList<V93L53HZNI6llkViVJ2p>.Insert(int P_0, V93L53HZNI6llkViVJ2p pIHWLnHZAdY0Mw7GWRu6)
	{
		throw new NotSupportedException();
	}

	void IList<V93L53HZNI6llkViVJ2p>.RemoveAt(int P_0)
	{
		throw new NotSupportedException();
	}

	static ReadOnlyArrayAdapter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
