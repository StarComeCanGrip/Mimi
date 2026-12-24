using System;
using System.Buffers.Binary;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveFlashReplay
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveFlashReplay);
		}
	}

	public int Version { get; init; }

	public ArchiveFlashFrame[] Frames { get; init; }

	public uint[]? SpiritIds { get; init; }

	public uint[]? SkillIds { get; init; }

	public const int MaxFrames = 1024;

	public const int MaxFrameBytes = 262144;

	public const int MaxTotalBytes = 1048576;

	public const int MaxSnapshotBytes = 16777216;

	public ArchiveFlashReplay(int Version, ArchiveFlashFrame[] Frames, uint[]? SpiritIds = null, uint[]? SkillIds = null)
	{
		this.Version = Version;
		this.Frames = Frames;
		this.SpiritIds = SpiritIds;
		this.SkillIds = SkillIds;
	}

	public static bool IsValid(ArchiveFlashReplay? replay)
	{
		if ((object)replay != null && replay.Version == 1)
		{
			ArchiveFlashFrame[] frames = replay.Frames;
			if (frames != null)
			{
				int num = frames.Length;
				if (num >= 2 && num <= 1024)
				{
					ArchiveFlashFrame archiveFlashFrame = replay.Frames[0];
					if ((object)archiveFlashFrame != null && archiveFlashFrame.Command == 720897)
					{
						ArchiveFlashFrame archiveFlashFrame2 = replay.Frames[^1];
						if ((object)archiveFlashFrame2 != null && archiveFlashFrame2.Command == 720900)
						{
							uint[] spiritIds = replay.SpiritIds;
							if (spiritIds != null)
							{
								num = spiritIds.Length;
								if (num > 0 && num <= 64 && !spiritIds.Any((uint id) => (id > 100000 || id == 0) ? true : false) && spiritIds.Distinct().Count() == spiritIds.Length)
								{
									uint[] skillIds = replay.SkillIds;
									if (skillIds != null && skillIds.Length <= 512 && !skillIds.Any((uint id) => (id > 65535 || id == 0) ? true : false) && skillIds.Distinct().Count() == skillIds.Length)
									{
										int num2 = 0;
										uint num3 = 0u;
										for (int num4 = 0; num4 < replay.Frames.Length; num4++)
										{
											ArchiveFlashFrame archiveFlashFrame3 = replay.Frames[num4];
											bool flag = (object)archiveFlashFrame3 == null;
											if (!flag)
											{
												uint command = archiveFlashFrame3.Command;
												bool flag2 = ((command == 720897 || command == 720900 || command == 720903) ? true : false);
												flag = !flag2;
											}
											if (!flag && (num4 <= 0 || archiveFlashFrame3.Command != 720897))
											{
												string bodyHex = archiveFlashFrame3.BodyHex;
												if (bodyHex != null && bodyHex.Length > 0 && (bodyHex.Length & 1) == 0 && bodyHex.Length <= 524288 && bodyHex.All(Uri.IsHexDigit))
												{
													num2 += bodyHex.Length / 2;
													if (num2 <= 1048576 && (archiveFlashFrame3.Command != 720897 || bodyHex.Length >= 16) && (archiveFlashFrame3.Command != 720900 || bodyHex.Length >= 8) && (archiveFlashFrame3.Command != 720903 || bodyHex.Length >= 20))
													{
														if (archiveFlashFrame3.Command != 720900)
														{
															uint? round = archiveFlashFrame3.Round;
															if (round.HasValue)
															{
																uint valueOrDefault = round.GetValueOrDefault();
																if (valueOrDefault != num3)
																{
																	return false;
																}
															}
															continue;
														}
														uint num5 = BinaryPrimitives.ReadUInt32BigEndian(Convert.FromHexString(bodyHex.Substring(0, 8)));
														if (num5 >= num3)
														{
															uint? round = archiveFlashFrame3.Round;
															if (!round.HasValue || round.GetValueOrDefault() == num5)
															{
																num3 = num5;
																continue;
															}
														}
														return false;
													}
													return false;
												}
											}
											return false;
										}
										return true;
									}
								}
							}
						}
					}
				}
			}
		}
		return false;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Version = ");
		builder.Append(Version.ToString());
		builder.Append(", Frames = ");
		builder.Append(Frames);
		builder.Append(", SpiritIds = ");
		builder.Append(SpiritIds);
		builder.Append(", SkillIds = ");
		builder.Append(SkillIds);
		return true;
	}

	[CompilerGenerated]
	private ArchiveFlashReplay(ArchiveFlashReplay original)
	{
		Version = original.Version;
		Frames = original.Frames;
		SpiritIds = original.SpiritIds;
		SkillIds = original.SkillIds;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Version, out ArchiveFlashFrame[] Frames, out uint[]? SpiritIds, out uint[]? SkillIds)
	{
		Version = this.Version;
		Frames = this.Frames;
		SpiritIds = this.SpiritIds;
		SkillIds = this.SkillIds;
	}

	static ArchiveFlashReplay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
