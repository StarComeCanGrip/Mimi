using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.UI.Wallpaper;

internal sealed class WallpaperProject : IEquatable<WallpaperProject>
{

	[CompilerGenerated]
	private Type hMyAWO8ine
	{
		[CompilerGenerated]
		get
		{
			return typeof(WallpaperProject);
		}
	}

	public string Title { get; init; }

	public string Kind { get; init; }

	public string? Preview { get; set; }

	public string? Video { get; set; }

	public string? SourcePreview { get; set; }

	public string? SourceVideo { get; set; }

	public WallpaperProject(string Title, string Kind, string? P_2, string? P_3, string? P_4 = null, string? P_5 = null)
	{
		this.Title = Title;
		this.Kind = Kind;
		this.Preview = P_2;
		this.Video = P_3;
		this.SourcePreview = P_4;
		this.SourceVideo = P_5;
	}

	public override string ToString()
	{
		return Title + "  [" + Kind + "]";
	}

	[CompilerGenerated]
	private bool bsYA3QCVfI(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Title = ");
		P_0.Append((object?)Title);
		P_0.Append(", Kind = ");
		P_0.Append((object?)Kind);
		P_0.Append(", Preview = ");
		P_0.Append((object?)Preview);
		P_0.Append(", Video = ");
		P_0.Append((object?)Video);
		P_0.Append(", SourcePreview = ");
		P_0.Append((object?)SourcePreview);
		P_0.Append(", SourceVideo = ");
		P_0.Append((object?)SourceVideo);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WallpaperProject? P_0, WallpaperProject? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WallpaperProject? P_0, WallpaperProject? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(hMyAWO8ine) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Title)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Preview)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Video)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.SourcePreview)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.SourceVideo);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as WallpaperProject);
	}

	[CompilerGenerated]
	public bool Equals(WallpaperProject? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && hMyAWO8ine == P_0.hMyAWO8ine && EqualityComparer<string>.Default.Equals(this.Title, P_0.Title) && EqualityComparer<string>.Default.Equals(this.Kind, P_0.Kind) && EqualityComparer<string>.Default.Equals(this.Preview, P_0.Preview) && EqualityComparer<string>.Default.Equals(this.Video, P_0.Video) && EqualityComparer<string>.Default.Equals(this.SourcePreview, P_0.SourcePreview))
			{
				return EqualityComparer<string>.Default.Equals(this.SourceVideo, P_0.SourceVideo);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public WallpaperProject jOwAVxQ2V6()
	{
		return new WallpaperProject(this);
	}

	[CompilerGenerated]
	private WallpaperProject(WallpaperProject original)
	{
		this.Title = original.Title;
		this.Kind = original.Kind;
		this.Preview = original.Preview;
		this.Video = original.Video;
		this.SourcePreview = original.SourcePreview;
		this.SourceVideo = original.SourceVideo;
	}

	[CompilerGenerated]
	public void jVPAljDIjS(out string Title, out string Kind, out string? P_2, out string? P_3, out string? P_4, out string? P_5)
	{
		Title = this.Title;
		Kind = this.Kind;
		P_2 = Preview;
		P_3 = Video;
		P_4 = SourcePreview;
		P_5 = SourceVideo;
	}

	static WallpaperProject()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
