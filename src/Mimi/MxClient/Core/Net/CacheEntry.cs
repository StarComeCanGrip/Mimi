using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public readonly struct CacheEntry : IEquatable<CacheEntry>
{
	[CompilerGenerated]
	private readonly bool oiQggW7pvSS;

	[CompilerGenerated]
	private readonly long QSMggq71nQM;

	[CompilerGenerated]
	private readonly long x77ggvZchZl;

	[CompilerGenerated]
	private readonly string QA7ggBXDyNh;

	public bool Hit
	{
		[CompilerGenerated]
		get
		{
			return oiQggW7pvSS;
		}
		[CompilerGenerated]
		init
		{
			oiQggW7pvSS = value;
		}
	}

	public long Size
	{
		[CompilerGenerated]
		get
		{
			return QSMggq71nQM;
		}
		[CompilerGenerated]
		init
		{
			QSMggq71nQM = value;
		}
	}

	public long ExpireFileTime
	{
		[CompilerGenerated]
		get
		{
			return x77ggvZchZl;
		}
		[CompilerGenerated]
		init
		{
			x77ggvZchZl = value;
		}
	}

	public string LocalFile
	{
		[CompilerGenerated]
		get
		{
			return QA7ggBXDyNh;
		}
		[CompilerGenerated]
		init
		{
			QA7ggBXDyNh = value;
		}
	}

	public CacheEntry(bool Hit, long Size, long ExpireFileTime, string LocalFile)
	{
		oiQggW7pvSS = Hit;
		QSMggq71nQM = Size;
		x77ggvZchZl = ExpireFileTime;
		QA7ggBXDyNh = LocalFile;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CacheEntry");
		stringBuilder.Append(" { ");
		if (iifggIEgxLU(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool iifggIEgxLU(StringBuilder P_0)
	{
		P_0.Append("Hit = ");
		P_0.Append(Hit.ToString());
		P_0.Append(", Size = ");
		P_0.Append(Size.ToString());
		P_0.Append(", ExpireFileTime = ");
		P_0.Append(ExpireFileTime.ToString());
		P_0.Append(", LocalFile = ");
		P_0.Append((object?)LocalFile);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(CacheEntry left, CacheEntry right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(CacheEntry left, CacheEntry right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<bool>.Default.GetHashCode(oiQggW7pvSS) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(QSMggq71nQM)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(x77ggvZchZl)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(QA7ggBXDyNh);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is CacheEntry)
		{
			return Equals((CacheEntry)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(CacheEntry other)
	{
		while (true)
		{
			IL_00db:
			int num;
			if (!EqualityComparer<bool>.Default.Equals(oiQggW7pvSS, other.oiQggW7pvSS))
			{
				num = 10;
				goto IL_002e;
			}
			goto IL_0077;
			IL_002e:
			int num2 = num;
			while (true)
			{
				switch (num2)
				{
				case 991:
					break;
				case 0:
					goto end_IL_0070;
				default:
					goto IL_00db;
				case 1:
				case 3:
				case 10:
					goto end_IL_00db;
				}
				continue;
				end_IL_0070:
				break;
			}
			goto IL_0077;
			IL_0077:
			if (EqualityComparer<long>.Default.Equals(QSMggq71nQM, other.QSMggq71nQM))
			{
				if (!EqualityComparer<long>.Default.Equals(x77ggvZchZl, other.x77ggvZchZl))
				{
					break;
				}
				return EqualityComparer<string>.Default.Equals(QA7ggBXDyNh, other.QA7ggBXDyNh);
			}
			num = 3;
			goto IL_002e;
			end_IL_00db:
			break;
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Hit, out long Size, out long ExpireFileTime, out string LocalFile)
	{
		Hit = this.Hit;
		Size = this.Size;
		ExpireFileTime = this.ExpireFileTime;
		LocalFile = this.LocalFile;
	}

	static CacheEntry()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
