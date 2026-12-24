using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class PlaybackPolicy
{
	public static int SceneFrameRate(int frameRateMode)
	{
		return (frameRateMode == 1) ? 42 : ((frameRateMode == 2) ? 60 : 24);
	}

	public static int EffectivePresentationRate(int requestedRate, bool componentAvailable)
	{
		bool flag = componentAvailable;
		if (flag)
		{
			bool flag2 = ((requestedRate == 48 || requestedRate == 60) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			return 24;
		}
		return requestedRate;
	}

	public static decimal BattleSpeedForRate(int rate, decimal configuredSpeed = 1m, bool replaying = false, bool fastReplay = false)
	{
		if (replaying && fastReplay)
		{
			return 4m;
		}
		if (!replaying || configuredSpeed != 1m)
		{
			return Math.Clamp(configuredSpeed, 1m, 4m);
		}
		return rate switch
		{
			48 => 1.10m, 
			60 => 1.20m, 
			_ => 1m, 
		};
	}

	public static PlaybackPreset Resolve(int frameRateMode, int defaultQuality)
	{
		int quality = TheaterPolicy.FlashQuality(defaultQuality);
		return frameRateMode switch
		{
			2 => new PlaybackPreset("极限", quality, 1, 0, BoostPriority: true), 
			1 => new PlaybackPreset("丝滑", quality, 1, 16, BoostPriority: true), 
			_ => new PlaybackPreset("标准", quality, 0, 33, BoostPriority: false), 
		};
	}

	public static string Describe(PlaybackPreset p)
	{
		return $"{p.Name}：画质 {TheaterPolicy.QualityName(p.Quality)} · 定时器 {((p.TimerMs == 0) ? "系统默认" : (p.TimerMs + "ms"))} · 重绘 {((p.RepaintMs == 0) ? "立即" : (p.RepaintMs + "ms"))}" + (p.BoostPriority ? " · 优先级 AboveNormal" : "");
	}

	static PlaybackPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
