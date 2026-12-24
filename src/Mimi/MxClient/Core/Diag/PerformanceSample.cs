using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;



namespace MxClient.Core.Diag;

internal sealed record PerformanceSample
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diag.PerformanceSample).TypeHandle);
		}
	}

	public bool Active { get; init; }

	public bool? VideoRecordingEnabled { get; init; }

	public bool? VideoRecordingActive { get; init; }

	public bool? MemoryAutoEnabled { get; init; }

	public int? MemoryTrimCount { get; init; }

	public long? MemoryTrimmedBytes { get; init; }

	public int GameViewWidth { get; init; }

	public int GameViewHeight { get; init; }

	public bool InBattle { get; init; }

	public bool PresentationActive { get; init; }

	public bool ReducedInference { get; init; }

	public bool FlashHealthAvailable { get; init; }

	public bool NativeDetailsAvailable { get; init; }

	public int NativeStatus { get; init; }

	public uint NativeBusyMs { get; init; }

	public int RequestedRate { get; init; }

	public int EffectiveRate { get; init; }

	public int Backend { get; init; }

	public int LoadProfile { get; init; }

	public decimal SpeedFactor { get; init; }

	public decimal? PlaybackStageRate { get; set; }

	public int? LadderAnimationPhase { get; set; }

	public long WindowMs { get; init; }

	public long PresentationSession { get; set; }

	public int UiPeakDelayMs { get; set; }

	public int UiP95DelayMs { get; set; }

	public uint UiStalls200Ms { get; init; }

	public int UiPostedSamples { get; set; }

	public int? UiPostedPeakDelayMs { get; set; }

	public uint UiPostedStalls200Ms { get; set; }

	public long? UiTimerAgeMs { get; set; }

	public UiWorkSample[]? HostWork { get; set; }

	public bool? CoachWindowOpen { get; init; }

	public int? CoachQueueDepth { get; set; }

	public int? CoachAnalysisCalls { get; set; }

	public double? CoachAnalysisPeakMs { get; set; }

	public long FlashWindowMs { get; set; }

	public uint FlashFrames { get; init; }

	public uint FlashSlowFrames { get; init; }

	public int FlashPeakGapMs { get; set; }

	public int FlashP95GapMs { get; set; }

	public long? FlashTotalMemoryBytes { get; set; }

	public long? FlashFreeMemoryBytes { get; set; }

	public uint Captured { get; init; }

	public uint Source { get; init; }

	public uint Shown { get; init; }

	public uint Generated { get; init; }

	public uint Inferred { get; init; }

	public uint Late { get; init; }

	public uint Dropped { get; init; }

	public uint CaptureDrops { get; init; }

	public uint QueueDrops { get; init; }

	public uint SwapDrops { get; init; }

	public uint PeakInferUs { get; init; }

	public uint PeakDrawUs { get; init; }

	public uint PeakQueueDelayUs { get; init; }

	public long TraceDropped { get; set; }

	public long TraceFailedBatches { get; set; }

	public long TracePending { get; set; }

	public uint? SourceSkipped { get; init; }

	public uint? SourceQueueDepth { get; init; }

	public uint? PresentationQueueDepth { get; init; }

	public PerformanceSample Normalize()
	{
		PerformanceSample obj = this with
		{
			RequestedRate = Math.Clamp(RequestedRate, 0, 240),
			EffectiveRate = Math.Clamp(EffectiveRate, 0, 240),
			GameViewWidth = Math.Clamp(GameViewWidth, 0, 32768),
			GameViewHeight = Math.Clamp(GameViewHeight, 0, 32768),
			MemoryTrimCount = ((MemoryTrimCount >= 0) ? MemoryTrimCount : ((int?)null)),
			MemoryTrimmedBytes = ((MemoryTrimmedBytes >= 0) ? MemoryTrimmedBytes : ((long?)null)),
			Backend = Math.Clamp(Backend, 0, 16),
			LoadProfile = Math.Clamp(LoadProfile, 0, 16),
			SpeedFactor = Math.Clamp(SpeedFactor, 1m, 4m),
			WindowMs = Math.Clamp(WindowMs, 0L, 3600000L)
		};
		decimal? playbackStageRate = PlaybackStageRate;
		decimal? playbackStageRate2;
		if (playbackStageRate.HasValue)
		{
			decimal valueOrDefault = playbackStageRate.GetValueOrDefault();
			if (valueOrDefault >= 1m && valueOrDefault <= 960m)
			{
				playbackStageRate2 = PlaybackStageRate;
				goto IL_0186;
			}
		}
		playbackStageRate2 = null;
		goto IL_0186;
		IL_0422:
		double? coachAnalysisPeakMs;
		obj.CoachAnalysisPeakMs = (double?)coachAnalysisPeakMs;
		obj.FlashPeakGapMs = Math.Max(0, FlashPeakGapMs);
		obj.FlashP95GapMs = Math.Clamp(FlashP95GapMs, 0, 255);
		obj.FlashTotalMemoryBytes = ((FlashTotalMemoryBytes >= 0) ? FlashTotalMemoryBytes : ((long?)null));
		obj.FlashFreeMemoryBytes = ((FlashFreeMemoryBytes >= 0) ? FlashFreeMemoryBytes : ((long?)null));
		obj.TraceDropped = Math.Max(0L, TraceDropped);
		obj.TraceFailedBatches = Math.Max(0L, TraceFailedBatches);
		obj.TracePending = Math.Max(0L, TracePending);
		return obj;
		IL_0390:
		int? coachQueueDepth;
		obj.CoachQueueDepth = (int?)coachQueueDepth;
		int? coachAnalysisCalls = CoachAnalysisCalls;
		int? coachAnalysisCalls2;
		if (coachAnalysisCalls.HasValue)
		{
			int valueOrDefault2 = coachAnalysisCalls.GetValueOrDefault();
			if (valueOrDefault2 >= 0)
			{
				coachAnalysisCalls2 = Math.Min(valueOrDefault2, 1000000);
				goto IL_03cd;
			}
		}
		coachAnalysisCalls2 = null;
		goto IL_03cd;
		IL_01c2:
		int? ladderAnimationPhase;
		obj.LadderAnimationPhase = (int?)ladderAnimationPhase;
		obj.PresentationSession = Math.Max(0L, PresentationSession);
		obj.FlashWindowMs = Math.Clamp(FlashWindowMs, 0L, 3600000L);
		obj.UiPeakDelayMs = Math.Max(0, UiPeakDelayMs);
		obj.UiP95DelayMs = Math.Clamp(UiP95DelayMs, 0, 255);
		obj.UiPostedSamples = Math.Max(0, UiPostedSamples);
		obj.UiPostedPeakDelayMs = ((UiPostedSamples > 0 && UiPostedPeakDelayMs >= 0) ? UiPostedPeakDelayMs : ((int?)null));
		obj.UiPostedStalls200Ms = ((UiPostedSamples > 0) ? Math.Min(UiPostedStalls200Ms, (uint)UiPostedSamples) : 0u);
		obj.UiTimerAgeMs = ((UiTimerAgeMs >= 0) ? UiTimerAgeMs : ((long?)null));
		obj.HostWork = (from x in HostWork?.Where((UiWorkSample x) => (object)x != null && (uint)x.Kind < 4u).DistinctBy((UiWorkSample x) => x.Kind).Take(4)
			select x.Normalize()).ToArray();
		coachAnalysisCalls = CoachQueueDepth;
		if (coachAnalysisCalls.HasValue)
		{
			int valueOrDefault3 = coachAnalysisCalls.GetValueOrDefault();
			if (valueOrDefault3 >= 0)
			{
				coachQueueDepth = Math.Min(valueOrDefault3, 64);
				goto IL_0390;
			}
		}
		coachQueueDepth = null;
		goto IL_0390;
		IL_0186:
		obj.PlaybackStageRate = playbackStageRate2;
		coachAnalysisCalls = LadderAnimationPhase;
		if (coachAnalysisCalls.HasValue)
		{
			int valueOrDefault4 = coachAnalysisCalls.GetValueOrDefault();
			if (valueOrDefault4 >= 0 && valueOrDefault4 <= 2)
			{
				ladderAnimationPhase = LadderAnimationPhase;
				goto IL_01c2;
			}
		}
		ladderAnimationPhase = null;
		goto IL_01c2;
		IL_03cd:
		obj.CoachAnalysisCalls = coachAnalysisCalls2;
		double? coachAnalysisPeakMs2 = CoachAnalysisPeakMs;
		if (coachAnalysisPeakMs2.HasValue)
		{
			double valueOrDefault5 = coachAnalysisPeakMs2.GetValueOrDefault();
			if (double.IsFinite(valueOrDefault5) && valueOrDefault5 >= 0.0)
			{
				coachAnalysisPeakMs = Math.Min(valueOrDefault5, 3600000.0);
				goto IL_0422;
			}
		}
		coachAnalysisPeakMs = null;
		goto IL_0422;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PerformanceSample");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Active = ");
		builder.Append(Active.ToString());
		builder.Append(", VideoRecordingEnabled = ");
		builder.Append(VideoRecordingEnabled.ToString());
		builder.Append(", VideoRecordingActive = ");
		builder.Append(VideoRecordingActive.ToString());
		builder.Append(", MemoryAutoEnabled = ");
		builder.Append(MemoryAutoEnabled.ToString());
		builder.Append(", MemoryTrimCount = ");
		builder.Append(MemoryTrimCount.ToString());
		builder.Append(", MemoryTrimmedBytes = ");
		builder.Append(MemoryTrimmedBytes.ToString());
		builder.Append(", GameViewWidth = ");
		builder.Append(GameViewWidth.ToString());
		builder.Append(", GameViewHeight = ");
		builder.Append(GameViewHeight.ToString());
		builder.Append(", InBattle = ");
		builder.Append(InBattle.ToString());
		builder.Append(", PresentationActive = ");
		builder.Append(PresentationActive.ToString());
		builder.Append(", ReducedInference = ");
		builder.Append(ReducedInference.ToString());
		builder.Append(", FlashHealthAvailable = ");
		builder.Append(FlashHealthAvailable.ToString());
		builder.Append(", NativeDetailsAvailable = ");
		builder.Append(NativeDetailsAvailable.ToString());
		builder.Append(", NativeStatus = ");
		builder.Append(NativeStatus.ToString());
		builder.Append(", NativeBusyMs = ");
		builder.Append(NativeBusyMs.ToString());
		builder.Append(", RequestedRate = ");
		builder.Append(RequestedRate.ToString());
		builder.Append(", EffectiveRate = ");
		builder.Append(EffectiveRate.ToString());
		builder.Append(", Backend = ");
		builder.Append(Backend.ToString());
		builder.Append(", LoadProfile = ");
		builder.Append(LoadProfile.ToString());
		builder.Append(", SpeedFactor = ");
		builder.Append(SpeedFactor.ToString());
		builder.Append(", PlaybackStageRate = ");
		builder.Append(PlaybackStageRate.ToString());
		builder.Append(", LadderAnimationPhase = ");
		builder.Append(LadderAnimationPhase.ToString());
		builder.Append(", WindowMs = ");
		builder.Append(WindowMs.ToString());
		builder.Append(", PresentationSession = ");
		builder.Append(PresentationSession.ToString());
		builder.Append(", UiPeakDelayMs = ");
		builder.Append(UiPeakDelayMs.ToString());
		builder.Append(", UiP95DelayMs = ");
		builder.Append(UiP95DelayMs.ToString());
		builder.Append(", UiStalls200Ms = ");
		builder.Append(UiStalls200Ms.ToString());
		builder.Append(", UiPostedSamples = ");
		builder.Append(UiPostedSamples.ToString());
		builder.Append(", UiPostedPeakDelayMs = ");
		builder.Append(UiPostedPeakDelayMs.ToString());
		builder.Append(", UiPostedStalls200Ms = ");
		builder.Append(UiPostedStalls200Ms.ToString());
		builder.Append(", UiTimerAgeMs = ");
		builder.Append(UiTimerAgeMs.ToString());
		builder.Append(", HostWork = ");
		builder.Append(HostWork);
		builder.Append(", CoachWindowOpen = ");
		builder.Append(CoachWindowOpen.ToString());
		builder.Append(", CoachQueueDepth = ");
		builder.Append(CoachQueueDepth.ToString());
		builder.Append(", CoachAnalysisCalls = ");
		builder.Append(CoachAnalysisCalls.ToString());
		builder.Append(", CoachAnalysisPeakMs = ");
		builder.Append(CoachAnalysisPeakMs.ToString());
		builder.Append(", FlashWindowMs = ");
		builder.Append(FlashWindowMs.ToString());
		builder.Append(", FlashFrames = ");
		builder.Append(FlashFrames.ToString());
		builder.Append(", FlashSlowFrames = ");
		builder.Append(FlashSlowFrames.ToString());
		builder.Append(", FlashPeakGapMs = ");
		builder.Append(FlashPeakGapMs.ToString());
		builder.Append(", FlashP95GapMs = ");
		builder.Append(FlashP95GapMs.ToString());
		builder.Append(", FlashTotalMemoryBytes = ");
		builder.Append(FlashTotalMemoryBytes.ToString());
		builder.Append(", FlashFreeMemoryBytes = ");
		builder.Append(FlashFreeMemoryBytes.ToString());
		builder.Append(", Captured = ");
		builder.Append(Captured.ToString());
		builder.Append(", Source = ");
		builder.Append(Source.ToString());
		builder.Append(", Shown = ");
		builder.Append(Shown.ToString());
		builder.Append(", Generated = ");
		builder.Append(Generated.ToString());
		builder.Append(", Inferred = ");
		builder.Append(Inferred.ToString());
		builder.Append(", Late = ");
		builder.Append(Late.ToString());
		builder.Append(", Dropped = ");
		builder.Append(Dropped.ToString());
		builder.Append(", CaptureDrops = ");
		builder.Append(CaptureDrops.ToString());
		builder.Append(", QueueDrops = ");
		builder.Append(QueueDrops.ToString());
		builder.Append(", SwapDrops = ");
		builder.Append(SwapDrops.ToString());
		builder.Append(", PeakInferUs = ");
		builder.Append(PeakInferUs.ToString());
		builder.Append(", PeakDrawUs = ");
		builder.Append(PeakDrawUs.ToString());
		builder.Append(", PeakQueueDelayUs = ");
		builder.Append(PeakQueueDelayUs.ToString());
		builder.Append(", TraceDropped = ");
		builder.Append(TraceDropped.ToString());
		builder.Append(", TraceFailedBatches = ");
		builder.Append(TraceFailedBatches.ToString());
		builder.Append(", TracePending = ");
		builder.Append(TracePending.ToString());
		builder.Append(", SourceSkipped = ");
		builder.Append(SourceSkipped.ToString());
		builder.Append(", SourceQueueDepth = ");
		builder.Append(SourceQueueDepth.ToString());
		builder.Append(", PresentationQueueDepth = ");
		builder.Append(PresentationQueueDepth.ToString());
		return true;
	}

	[CompilerGenerated]
	public bool Equals(PerformanceSample? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null)
			{
				while (EqualityContract == other.EqualityContract)
				{
					while (EqualityComparer<bool>.Default.Equals(Active, other.Active) && EqualityComparer<bool?>.Default.Equals(VideoRecordingEnabled, other.VideoRecordingEnabled))
					{
						while (EqualityComparer<bool?>.Default.Equals(VideoRecordingActive, other.VideoRecordingActive))
						{
							while (EqualityComparer<bool?>.Default.Equals(MemoryAutoEnabled, other.MemoryAutoEnabled))
							{
								while (EqualityComparer<int?>.Default.Equals(MemoryTrimCount, other.MemoryTrimCount))
								{
									while (EqualityComparer<long?>.Default.Equals(MemoryTrimmedBytes, other.MemoryTrimmedBytes))
									{
										while (EqualityComparer<int>.Default.Equals(GameViewWidth, other.GameViewWidth))
										{
											while (EqualityComparer<int>.Default.Equals(GameViewHeight, other.GameViewHeight))
											{
												while (EqualityComparer<bool>.Default.Equals(InBattle, other.InBattle) && EqualityComparer<bool>.Default.Equals(PresentationActive, other.PresentationActive))
												{
													int num = 3;
													while (EqualityComparer<bool>.Default.Equals(ReducedInference, other.ReducedInference))
													{
														while (EqualityComparer<bool>.Default.Equals(FlashHealthAvailable, other.FlashHealthAvailable))
														{
															while (EqualityComparer<bool>.Default.Equals(NativeDetailsAvailable, other.NativeDetailsAvailable))
															{
																num = 23;
																while (EqualityComparer<int>.Default.Equals(NativeStatus, other.NativeStatus))
																{
																	while (EqualityComparer<uint>.Default.Equals(NativeBusyMs, other.NativeBusyMs) && EqualityComparer<int>.Default.Equals(RequestedRate, other.RequestedRate) && EqualityComparer<int>.Default.Equals(EffectiveRate, other.EffectiveRate) && EqualityComparer<int>.Default.Equals(Backend, other.Backend) && EqualityComparer<int>.Default.Equals(LoadProfile, other.LoadProfile))
																	{
																		while (EqualityComparer<decimal>.Default.Equals(SpeedFactor, other.SpeedFactor))
																		{
																			while (EqualityComparer<decimal?>.Default.Equals(PlaybackStageRate, other.PlaybackStageRate) && EqualityComparer<int?>.Default.Equals(LadderAnimationPhase, other.LadderAnimationPhase))
																			{
																				while (EqualityComparer<long>.Default.Equals(WindowMs, other.WindowMs) && EqualityComparer<long>.Default.Equals(PresentationSession, other.PresentationSession))
																				{
																					while (EqualityComparer<int>.Default.Equals(UiPeakDelayMs, other.UiPeakDelayMs))
																					{
																						while (EqualityComparer<int>.Default.Equals(UiP95DelayMs, other.UiP95DelayMs))
																						{
																							while (EqualityComparer<uint>.Default.Equals(UiStalls200Ms, other.UiStalls200Ms))
																							{
																								while (EqualityComparer<int>.Default.Equals(UiPostedSamples, other.UiPostedSamples))
																								{
																									while (EqualityComparer<int?>.Default.Equals(UiPostedPeakDelayMs, other.UiPostedPeakDelayMs))
																									{
																										while (true)
																										{
																											IL_0263:
																											int num2;
																											if (!EqualityComparer<uint>.Default.Equals(UiPostedStalls200Ms, other.UiPostedStalls200Ms))
																											{
																												num2 = 30;
																												goto IL_0005;
																											}
																											goto IL_02c2;
																											IL_08a4:
																											if (!EqualityComparer<uint?>.Default.Equals(SourceSkipped, other.SourceSkipped) || !EqualityComparer<uint?>.Default.Equals(SourceQueueDepth, other.SourceQueueDepth))
																											{
																												break;
																											}
																											goto IL_05ad;
																											IL_02c2:
																											if (!EqualityComparer<long?>.Default.Equals(UiTimerAgeMs, other.UiTimerAgeMs))
																											{
																												break;
																											}
																											goto IL_053e;
																											IL_053e:
																											if (!EqualityComparer<UiWorkSample[]>.Default.Equals(HostWork, other.HostWork))
																											{
																												break;
																											}
																											goto IL_07fb;
																											IL_07fb:
																											if (!EqualityComparer<bool?>.Default.Equals(CoachWindowOpen, other.CoachWindowOpen) || !EqualityComparer<int?>.Default.Equals(CoachQueueDepth, other.CoachQueueDepth))
																											{
																												break;
																											}
																											goto IL_0178;
																											IL_05ad:
																											return EqualityComparer<uint?>.Default.Equals(PresentationQueueDepth, other.PresentationQueueDepth);
																											IL_0178:
																											if (!EqualityComparer<int?>.Default.Equals(CoachAnalysisCalls, other.CoachAnalysisCalls))
																											{
																												break;
																											}
																											goto IL_0200;
																											IL_0200:
																											if (!EqualityComparer<double?>.Default.Equals(CoachAnalysisPeakMs, other.CoachAnalysisPeakMs))
																											{
																												break;
																											}
																											num = 60;
																											goto IL_075e;
																											IL_0005:
																											num = num2;
																											while (true)
																											{
																												switch (num)
																												{
																												case 1040:
																													break;
																												case 4:
																													goto end_IL_0006;
																												case 44:
																													goto IL_0178;
																												case 19:
																													goto IL_01a0;
																												case 41:
																													goto IL_01e0;
																												case 31:
																													goto IL_0200;
																												case 27:
																													goto IL_0223;
																												case 3:
																													goto IL_0243;
																												case 39:
																													goto IL_0263;
																												case 32:
																													goto IL_0282;
																												case 26:
																													goto IL_02c2;
																												case 0:
																													goto IL_02e2;
																												case 49:
																													goto IL_0322;
																												case 15:
																													goto IL_0342;
																												case 35:
																													goto IL_03a2;
																												case 23:
																													goto IL_0402;
																												case 50:
																													goto IL_0481;
																												case 38:
																													goto IL_04a1;
																												case 40:
																													goto IL_04be;
																												case 6:
																													goto IL_04de;
																												case 52:
																													goto IL_051e;
																												case 13:
																													goto IL_053e;
																												case 29:
																													goto IL_055b;
																												case 10:
																													goto IL_0573;
																												case 2:
																													goto IL_0590;
																												case 5:
																													goto IL_05ad;
																												default:
																													goto end_IL_0263;
																												case 12:
																													goto IL_05c8;
																												case 16:
																													goto IL_05e5;
																												case 9:
																													goto IL_0605;
																												case 36:
																													goto IL_0622;
																												case 48:
																													goto IL_063c;
																												case 37:
																													goto IL_065c;
																												case 24:
																													goto IL_069e;
																												case 17:
																													goto IL_06de;
																												case 25:
																													goto IL_071e;
																												case 60:
																													goto IL_075e;
																												case 34:
																													goto IL_07db;
																												case 46:
																													goto IL_07fb;
																												case 22:
																													goto IL_0818;
																												case 11:
																													goto IL_0844;
																												case 47:
																													goto IL_0884;
																												case 42:
																													goto IL_08a4;
																												}
																												continue;
																												end_IL_0006:
																												break;
																											}
																											goto IL_0118;
																											IL_075e:
																											if (!EqualityComparer<long>.Default.Equals(FlashWindowMs, other.FlashWindowMs))
																											{
																												break;
																											}
																											goto IL_05c8;
																											IL_05c8:
																											if (!EqualityComparer<uint>.Default.Equals(FlashFrames, other.FlashFrames) || !EqualityComparer<uint>.Default.Equals(FlashSlowFrames, other.FlashSlowFrames) || !EqualityComparer<int>.Default.Equals(FlashPeakGapMs, other.FlashPeakGapMs) || !EqualityComparer<int>.Default.Equals(FlashP95GapMs, other.FlashP95GapMs) || !EqualityComparer<long?>.Default.Equals(FlashTotalMemoryBytes, other.FlashTotalMemoryBytes))
																											{
																												break;
																											}
																											goto IL_03a2;
																											IL_0818:
																											if (!EqualityComparer<uint>.Default.Equals(PeakQueueDelayUs, other.PeakQueueDelayUs))
																											{
																												break;
																											}
																											goto IL_051e;
																											IL_0844:
																											if (!EqualityComparer<uint>.Default.Equals(Late, other.Late))
																											{
																												break;
																											}
																											goto IL_0605;
																											IL_0605:
																											if (!EqualityComparer<uint>.Default.Equals(Dropped, other.Dropped))
																											{
																												break;
																											}
																											goto IL_01e0;
																											IL_01e0:
																											if (!EqualityComparer<uint>.Default.Equals(CaptureDrops, other.CaptureDrops) || !EqualityComparer<uint>.Default.Equals(QueueDrops, other.QueueDrops))
																											{
																												break;
																											}
																											goto IL_065c;
																											IL_03a2:
																											if (!EqualityComparer<long?>.Default.Equals(FlashFreeMemoryBytes, other.FlashFreeMemoryBytes) || !EqualityComparer<uint>.Default.Equals(Captured, other.Captured))
																											{
																												break;
																											}
																											goto IL_0223;
																											IL_051e:
																											if (!EqualityComparer<long>.Default.Equals(TraceDropped, other.TraceDropped) || !EqualityComparer<long>.Default.Equals(TraceFailedBatches, other.TraceFailedBatches) || !EqualityComparer<long>.Default.Equals(TracePending, other.TracePending))
																											{
																												break;
																											}
																											goto IL_08a4;
																											IL_0223:
																											if (!EqualityComparer<uint>.Default.Equals(Source, other.Source) || !EqualityComparer<uint>.Default.Equals(Shown, other.Shown))
																											{
																												break;
																											}
																											goto IL_07db;
																											IL_065c:
																											if (!EqualityComparer<uint>.Default.Equals(SwapDrops, other.SwapDrops) || !EqualityComparer<uint>.Default.Equals(PeakInferUs, other.PeakInferUs) || !EqualityComparer<uint>.Default.Equals(PeakDrawUs, other.PeakDrawUs))
																											{
																												break;
																											}
																											goto IL_0818;
																											IL_07db:
																											if (!EqualityComparer<uint>.Default.Equals(Generated, other.Generated))
																											{
																												break;
																											}
																											if (!EqualityComparer<uint>.Default.Equals(Inferred, other.Inferred))
																											{
																												num2 = 28;
																												goto IL_0005;
																											}
																											goto IL_0844;
																											end_IL_0263:
																											break;
																										}
																										break;
																										IL_01a0:;
																									}
																									break;
																									IL_0282:;
																								}
																								break;
																								IL_0342:;
																							}
																							break;
																							IL_063c:;
																						}
																						break;
																						IL_0622:;
																					}
																					break;
																					IL_0481:;
																				}
																				break;
																				IL_04a1:;
																			}
																			break;
																			IL_0590:;
																		}
																		break;
																		IL_0322:;
																	}
																	break;
																	IL_0402:;
																}
																break;
																IL_05e5:;
															}
															break;
															IL_06de:;
														}
														break;
														IL_0243:;
													}
													break;
													IL_0118:;
												}
												break;
												IL_0884:;
											}
											break;
											IL_04be:;
										}
										break;
										IL_02e2:;
									}
									break;
									IL_0573:;
								}
								break;
								IL_069e:;
							}
							break;
							IL_071e:;
						}
						break;
						IL_04de:;
					}
					break;
					IL_055b:;
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PerformanceSample(PerformanceSample original)
	{
		Active = original.Active;
		VideoRecordingEnabled = original.VideoRecordingEnabled;
		VideoRecordingActive = original.VideoRecordingActive;
		MemoryAutoEnabled = original.MemoryAutoEnabled;
		MemoryTrimCount = original.MemoryTrimCount;
		MemoryTrimmedBytes = original.MemoryTrimmedBytes;
		GameViewWidth = original.GameViewWidth;
		GameViewHeight = original.GameViewHeight;
		InBattle = original.InBattle;
		PresentationActive = original.PresentationActive;
		ReducedInference = original.ReducedInference;
		FlashHealthAvailable = original.FlashHealthAvailable;
		NativeDetailsAvailable = original.NativeDetailsAvailable;
		NativeStatus = original.NativeStatus;
		NativeBusyMs = original.NativeBusyMs;
		RequestedRate = original.RequestedRate;
		EffectiveRate = original.EffectiveRate;
		Backend = original.Backend;
		LoadProfile = original.LoadProfile;
		SpeedFactor = original.SpeedFactor;
		PlaybackStageRate = original.PlaybackStageRate;
		LadderAnimationPhase = original.LadderAnimationPhase;
		WindowMs = original.WindowMs;
		PresentationSession = original.PresentationSession;
		UiPeakDelayMs = original.UiPeakDelayMs;
		UiP95DelayMs = original.UiP95DelayMs;
		UiStalls200Ms = original.UiStalls200Ms;
		UiPostedSamples = original.UiPostedSamples;
		UiPostedPeakDelayMs = original.UiPostedPeakDelayMs;
		UiPostedStalls200Ms = original.UiPostedStalls200Ms;
		UiTimerAgeMs = original.UiTimerAgeMs;
		HostWork = original.HostWork;
		CoachWindowOpen = original.CoachWindowOpen;
		CoachQueueDepth = original.CoachQueueDepth;
		CoachAnalysisCalls = original.CoachAnalysisCalls;
		CoachAnalysisPeakMs = original.CoachAnalysisPeakMs;
		FlashWindowMs = original.FlashWindowMs;
		FlashFrames = original.FlashFrames;
		FlashSlowFrames = original.FlashSlowFrames;
		FlashPeakGapMs = original.FlashPeakGapMs;
		FlashP95GapMs = original.FlashP95GapMs;
		FlashTotalMemoryBytes = original.FlashTotalMemoryBytes;
		FlashFreeMemoryBytes = original.FlashFreeMemoryBytes;
		Captured = original.Captured;
		Source = original.Source;
		Shown = original.Shown;
		Generated = original.Generated;
		Inferred = original.Inferred;
		Late = original.Late;
		Dropped = original.Dropped;
		CaptureDrops = original.CaptureDrops;
		QueueDrops = original.QueueDrops;
		SwapDrops = original.SwapDrops;
		PeakInferUs = original.PeakInferUs;
		PeakDrawUs = original.PeakDrawUs;
		PeakQueueDelayUs = original.PeakQueueDelayUs;
		TraceDropped = original.TraceDropped;
		TraceFailedBatches = original.TraceFailedBatches;
		TracePending = original.TracePending;
		SourceSkipped = original.SourceSkipped;
		SourceQueueDepth = original.SourceQueueDepth;
		PresentationQueueDepth = original.PresentationQueueDepth;
	}

	public PerformanceSample()
	{
		SpeedFactor = 1m;
	}

	static PerformanceSample()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public override int GetHashCode()
	{
		int hash = EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Active!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(VideoRecordingEnabled!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(VideoRecordingActive!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(MemoryAutoEnabled!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(MemoryTrimCount!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(MemoryTrimmedBytes!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(GameViewWidth!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(GameViewHeight!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(InBattle!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(PresentationActive!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ReducedInference!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(FlashHealthAvailable!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NativeDetailsAvailable!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(NativeStatus!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(NativeBusyMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RequestedRate!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(EffectiveRate!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Backend!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LoadProfile!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<decimal>.Default.GetHashCode(SpeedFactor!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<decimal?>.Default.GetHashCode(PlaybackStageRate!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(LadderAnimationPhase!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long>.Default.GetHashCode(WindowMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long>.Default.GetHashCode(PresentationSession!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(UiPeakDelayMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(UiP95DelayMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(UiStalls200Ms!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(UiPostedSamples!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(UiPostedPeakDelayMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(UiPostedStalls200Ms!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(UiTimerAgeMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<global::MxClient.Core.Behavior.UiWorkSample[]>.Default.GetHashCode(HostWork!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<bool?>.Default.GetHashCode(CoachWindowOpen!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CoachQueueDepth!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(CoachAnalysisCalls!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<double?>.Default.GetHashCode(CoachAnalysisPeakMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long>.Default.GetHashCode(FlashWindowMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(FlashFrames!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(FlashSlowFrames!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(FlashPeakGapMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<int>.Default.GetHashCode(FlashP95GapMs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(FlashTotalMemoryBytes!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(FlashFreeMemoryBytes!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Captured!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Source!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Shown!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Generated!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Inferred!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Late!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Dropped!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(CaptureDrops!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(QueueDrops!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(SwapDrops!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(PeakInferUs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(PeakDrawUs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(PeakQueueDelayUs!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TraceDropped!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TraceFailedBatches!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<long>.Default.GetHashCode(TracePending!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint?>.Default.GetHashCode(SourceSkipped!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint?>.Default.GetHashCode(SourceQueueDepth!));
		hash = unchecked(hash * -1521134295 + EqualityComparer<uint?>.Default.GetHashCode(PresentationQueueDepth!));
		return hash;
	}
}
