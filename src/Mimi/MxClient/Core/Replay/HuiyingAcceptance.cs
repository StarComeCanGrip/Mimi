using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Replay;

public sealed record HuiyingAcceptance
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Replay.HuiyingAcceptance).TypeHandle);
		}
	}

	public int Version { get; init; }

	public bool Enabled { get; init; }

	public bool Bag { get; init; }

	public bool Warehouse { get; init; }

	public bool Pokedex { get; init; }

	public bool Battles { get; init; }

	public bool Profile { get; init; }

	public bool FlashReplay { get; init; }

	public bool SyncPaused { get; init; }

	public bool ProductDefault { get; init; }

	public HuiyingAcceptance(int Version, bool Enabled, bool Bag = false, bool Warehouse = false, bool Pokedex = false, bool Battles = false, bool Profile = false, bool FlashReplay = false, bool SyncPaused = false, bool ProductDefault = false)
	{
		this.Version = Version;
		this.Enabled = Enabled;
		this.Bag = Bag;
		this.Warehouse = Warehouse;
		this.Pokedex = Pokedex;
		this.Battles = Battles;
		this.Profile = Profile;
		this.FlashReplay = FlashReplay;
		this.SyncPaused = SyncPaused;
		this.ProductDefault = ProductDefault;
	}

	internal HuiyingAcceptance KeepLockedAgreement(HuiyingAcceptance? previous)
	{
		return this with
		{
			Enabled = true,
			ProductDefault = (previous?.ProductDefault ?? ProductDefault)
		};
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HuiyingAcceptance");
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
		builder.Append("Version = ");
		builder.Append(Version.ToString());
		builder.Append(", Enabled = ");
		builder.Append(Enabled.ToString());
		builder.Append(", Bag = ");
		builder.Append(Bag.ToString());
		builder.Append(", Warehouse = ");
		builder.Append(Warehouse.ToString());
		builder.Append(", Pokedex = ");
		builder.Append(Pokedex.ToString());
		builder.Append(", Battles = ");
		builder.Append(Battles.ToString());
		builder.Append(", Profile = ");
		builder.Append(Profile.ToString());
		builder.Append(", FlashReplay = ");
		builder.Append(FlashReplay.ToString());
		builder.Append(", SyncPaused = ");
		builder.Append(SyncPaused.ToString());
		builder.Append(", ProductDefault = ");
		builder.Append(ProductDefault.ToString());
		return true;
	}

	[CompilerGenerated]
	private HuiyingAcceptance(HuiyingAcceptance original)
	{
		Version = original.Version;
		Enabled = original.Enabled;
		Bag = original.Bag;
		Warehouse = original.Warehouse;
		Pokedex = original.Pokedex;
		Battles = original.Battles;
		Profile = original.Profile;
		FlashReplay = original.FlashReplay;
		SyncPaused = original.SyncPaused;
		ProductDefault = original.ProductDefault;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Version, out bool Enabled, out bool Bag, out bool Warehouse, out bool Pokedex, out bool Battles, out bool Profile, out bool FlashReplay, out bool SyncPaused, out bool ProductDefault)
	{
		Version = this.Version;
		Enabled = this.Enabled;
		Bag = this.Bag;
		Warehouse = this.Warehouse;
		Pokedex = this.Pokedex;
		Battles = this.Battles;
		Profile = this.Profile;
		FlashReplay = this.FlashReplay;
		SyncPaused = this.SyncPaused;
		ProductDefault = this.ProductDefault;
	}

	static HuiyingAcceptance()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
