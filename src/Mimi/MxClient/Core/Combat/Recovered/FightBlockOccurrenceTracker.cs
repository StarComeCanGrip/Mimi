using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;


namespace MxClient.Core.Combat.Recovered;

internal sealed class FightBlockOccurrenceTracker
{
	[CompilerGenerated]
	private sealed class ReadIterator : IEnumerable<(FightBlock Block, int Order)>, IEnumerable, IEnumerator<(FightBlock Block, int Order)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (FightBlock Block, int Order) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private FightResult result;

		public FightResult _003C_003E3__result;

		public FightBlockOccurrenceTracker _003C_003E4__this;

		private Dictionary<(byte, string), int> _003Coccurrences_003E5__2;

		private int _003Corder_003E5__3;

		private List<FightBlock>.Enumerator _003C_003E7__wrap3;

		(FightBlock Block, int Order) IEnumerator<(FightBlock Block, int Order)>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public ReadIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3)
			{
				if (num != 1)
				{
					return;
				}
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				FightBlockOccurrenceTracker osD1EFHbEudAtlRu3qLS2 = _003C_003E4__this;
				if (num == 0)
				{
					_003C_003E1__state = -1;
					if (result.Round < osD1EFHbEudAtlRu3qLS2.WjWHb6E9GEf)
					{
						return false;
					}
					if (result.Round != osD1EFHbEudAtlRu3qLS2.WjWHb6E9GEf)
					{
						osD1EFHbEudAtlRu3qLS2.R9gHbGnYWlt.Clear();
						osD1EFHbEudAtlRu3qLS2.WjWHb6E9GEf = result.Round;
					}
					_003Coccurrences_003E5__2 = new Dictionary<(byte, string), int>();
					_003Corder_003E5__3 = 0;
					_003C_003E7__wrap3 = result.Blocks.GetEnumerator();
					_003C_003E1__state = -3;
				}
				else
				{
					if (num != 1)
					{
						return false;
					}
					_003C_003E1__state = -3;
				}
				while (_003C_003E7__wrap3.MoveNext())
				{
					FightBlock current = _003C_003E7__wrap3.Current;
					if (current.Value is AttackResInfo)
					{
						_003Corder_003E5__3++;
					}
					else if (!(current.Value is BuffAffect))
					{
						continue;
					}
					(byte, string) key = (current.Tag, JsonSerializer.Serialize(current.Value));
					int num3 = (_003Coccurrences_003E5__2[key] = _003Coccurrences_003E5__2.GetValueOrDefault(key) + 1);
					int num5 = num3;
					if (osD1EFHbEudAtlRu3qLS2.R9gHbGnYWlt.GetValueOrDefault(key) < num5)
					{
						osD1EFHbEudAtlRu3qLS2.R9gHbGnYWlt[key] = num5;
						_003C_003E2__current = (Block: current, Order: _003Corder_003E5__3);
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap3 = default(List<FightBlock>.Enumerator);
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap3/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<(FightBlock Block, int Order)> IEnumerable<(FightBlock Block, int Order)>.GetEnumerator()
		{
			ReadIterator _003CRead_003Ed__4;
			if (_003C_003E1__state == -2)
			{
				if (_003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
				{
					_003C_003E1__state = 0;
					_003CRead_003Ed__4 = this;
					goto IL_0027;
				}
			}
			_003CRead_003Ed__4 = new ReadIterator(0)
			{
				_003C_003E4__this = _003C_003E4__this
			};
			goto IL_0027;
			IL_0027:
			_003CRead_003Ed__4.result = _003C_003E3__result;
			return _003CRead_003Ed__4;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(FightBlock, int)>)this).GetEnumerator();
		}

		static ReadIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Dictionary<(byte, string), int> R9gHbGnYWlt;

	private uint WjWHb6E9GEf;

	public void EjiHbK1rPca()
	{
		R9gHbGnYWlt.Clear();
		WjWHb6E9GEf = 0u;
	}

	[IteratorStateMachine(typeof(ReadIterator))]
	public IEnumerable<(FightBlock, int)> jhIHbPSdaYp(FightResult P_0)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new ReadIterator(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__result = P_0
		};
	}

	public FightBlockOccurrenceTracker()
	{
		R9gHbGnYWlt = new Dictionary<(byte, string), int>();
	}

	static FightBlockOccurrenceTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
