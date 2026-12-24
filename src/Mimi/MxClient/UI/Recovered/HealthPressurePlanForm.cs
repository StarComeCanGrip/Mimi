using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class HealthPressurePlanForm : ClientSurfaceForm
{
	internal sealed class Selection : IEquatable<Selection>
	{

		[CompilerGenerated]
		private Type nAv0JwjhRvM
		{
			[CompilerGenerated]
			get
			{
				return typeof(Selection);
			}
		}

		public TeamPet Pet { get; init; }

		[CompilerGenerated]
		private int CCA0J2P2PGb;

		public Selection(TeamPet P_0, int P_1)
		{
			this.Pet = P_0;
			CCA0J2P2PGb = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Ert0JXN0SRY()
		{
			return CCA0J2P2PGb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void wC20JRO7GBP(int P_0)
		{
			CCA0J2P2PGb = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Selection");
			stringBuilder.Append(" { ");
			if (wAe0JZjAT8T(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool wAe0JZjAT8T(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Pet = ");
			P_0.Append(Pet);
			P_0.Append(", TargetHp = ");
			P_0.Append(Ert0JXN0SRY().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Selection? P_0, Selection? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Selection? P_0, Selection? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(nAv0JwjhRvM) * -1521134295 + EqualityComparer<TeamPet>.Default.GetHashCode(this.Pet)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CCA0J2P2PGb);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Selection);
		}

		[CompilerGenerated]
		public bool Equals(Selection? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && nAv0JwjhRvM == P_0.nAv0JwjhRvM && EqualityComparer<TeamPet>.Default.Equals(this.Pet, P_0.Pet))
				{
					return EqualityComparer<int>.Default.Equals(CCA0J2P2PGb, P_0.CCA0J2P2PGb);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Selection fdF0JUNAjXO()
		{
			return new Selection(this);
		}

		[CompilerGenerated]
		private Selection(Selection P_0)
		{
			this.Pet = P_0.Pet;
			CCA0J2P2PGb = P_0.CCA0J2P2PGb;
		}

		[CompilerGenerated]
		public void Afh0JmG39l8(out TeamPet P_0, out int P_1)
		{
			P_0 = Pet;
			P_1 = Ert0JXN0SRY();
		}

		static Selection()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed class Snapshot : IEquatable<Snapshot>
	{
		[CompilerGenerated]
		private TeamPet[] AHd0dHQwybT;

		[CompilerGenerated]
		private int? cbU0d042dku;

		[CompilerGenerated]
		private Type TtS0JA3wtc2
		{
			[CompilerGenerated]
			get
			{
				return typeof(Snapshot);
			}
		}

		public Snapshot(TeamPet[] P_0, int? P_1)
		{
			AHd0dHQwybT = P_0;
			cbU0d042dku = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public TeamPet[] uUC0J1dnVXy()
		{
			return AHd0dHQwybT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void twN0JfGdBis(TeamPet[] P_0)
		{
			AHd0dHQwybT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? Ojh0dbiPmV6()
		{
			return cbU0d042dku;
		}

		[SpecialName]
		[CompilerGenerated]
		public void oaf0dyqg2Tk(int? P_0)
		{
			cbU0d042dku = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Snapshot");
			stringBuilder.Append(" { ");
			if (cVv0JkkAlVe(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool cVv0JkkAlVe(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Team = ");
			P_0.Append(uUC0J1dnVXy());
			P_0.Append(", GuardianHp = ");
			P_0.Append(Ojh0dbiPmV6().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Snapshot? P_0, Snapshot? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Snapshot? P_0, Snapshot? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Type>.Default.GetHashCode(TtS0JA3wtc2) * -1521134295 + EqualityComparer<TeamPet[]>.Default.GetHashCode(AHd0dHQwybT)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(cbU0d042dku);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Snapshot);
		}

		[CompilerGenerated]
		public bool Equals(Snapshot? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && TtS0JA3wtc2 == P_0.TtS0JA3wtc2 && EqualityComparer<TeamPet[]>.Default.Equals(AHd0dHQwybT, P_0.AHd0dHQwybT))
				{
					return EqualityComparer<int?>.Default.Equals(cbU0d042dku, P_0.cbU0d042dku);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Snapshot dmr0JpCc51n()
		{
			return new Snapshot(this);
		}

		[CompilerGenerated]
		private Snapshot(Snapshot P_0)
		{
			AHd0dHQwybT = P_0.AHd0dHQwybT;
			cbU0d042dku = P_0.cbU0d042dku;
		}

		[CompilerGenerated]
		public void RwQ0JsaF5HV(out TeamPet[] P_0, out int? P_1)
		{
			P_0 = uUC0J1dnVXy();
			P_1 = Ojh0dbiPmV6();
		}

		static Snapshot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed record PetPreference
	{
		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(PetPreference);
			}
		}

		public int Species { get; init; }

		public uint CatchTime { get; init; }

		public int Slot { get; init; }

		public bool RegularPicked { get; init; }

		public bool SnowPicked { get; init; }

		public int TargetHp { get; init; }

		public PetPreference(int Species, uint CatchTime, int Slot, bool RegularPicked, bool SnowPicked, int TargetHp)
		{
			this.Species = Species;
			this.CatchTime = CatchTime;
			this.Slot = Slot;
			this.RegularPicked = RegularPicked;
			this.SnowPicked = SnowPicked;
			this.TargetHp = TargetHp;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PetPreference");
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
			builder.Append("Species = ");
			builder.Append(Species.ToString());
			builder.Append(", CatchTime = ");
			builder.Append(CatchTime.ToString());
			builder.Append(", Slot = ");
			builder.Append(Slot.ToString());
			builder.Append(", RegularPicked = ");
			builder.Append(RegularPicked.ToString());
			builder.Append(", SnowPicked = ");
			builder.Append(SnowPicked.ToString());
			builder.Append(", TargetHp = ");
			builder.Append(TargetHp.ToString());
			return true;
		}

		[CompilerGenerated]
		private PetPreference(PetPreference original)
		{
			Species = original.Species;
			CatchTime = original.CatchTime;
			Slot = original.Slot;
			RegularPicked = original.RegularPicked;
			SnowPicked = original.SnowPicked;
			TargetHp = original.TargetHp;
		}

		[CompilerGenerated]
		public void Deconstruct(out int Species, out uint CatchTime, out int Slot, out bool RegularPicked, out bool SnowPicked, out int TargetHp)
		{
			Species = this.Species;
			CatchTime = this.CatchTime;
			Slot = this.Slot;
			RegularPicked = this.RegularPicked;
			SnowPicked = this.SnowPicked;
			TargetHp = this.TargetHp;
		}

		static PetPreference()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed record Preferences
	{
		[CompilerGenerated]
		private Type EqualityContract
		{
			[CompilerGenerated]
			get
			{
				return typeof(Preferences);
			}
		}

		public PressureMode Mode { get; init; }

		public PetPreference[] Pets { get; init; }

		public Preferences(PressureMode Mode, PetPreference[] Pets)
		{
			this.Mode = Mode;
			this.Pets = Pets;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Preferences");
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
			builder.Append("Mode = ");
			builder.Append(Mode.ToString());
			builder.Append(", Pets = ");
			builder.Append(Pets);
			return true;
		}

		[CompilerGenerated]
		private Preferences(Preferences original)
		{
			Mode = original.Mode;
			Pets = original.Pets;
		}

		[CompilerGenerated]
		public void Deconstruct(out PressureMode Mode, out PetPreference[] Pets)
		{
			Mode = this.Mode;
			Pets = this.Pets;
		}

		static Preferences()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PlanEditorState
	{



		public Preferences RememberedPreferences;

		public Func<TeamPet, string> FormatPet;

		public Func<Task<Snapshot?>> ReadTeam;

		public HealthPressurePlanForm Owner;

		public ComboBox ModeSelector;

		public (CheckBox, NumericUpDown)[] Rows;

		public Dictionary<(int, uint, int), bool> SnowSelections;

		public Dictionary<(int, uint, int), bool> RegularSelections;

		public Dictionary<(int, uint, int), decimal> TargetValues;

		public Button StartButton;

		public bool Refreshing;

		public bool RefreshFailed;

		public int? GuardHpBonus;

		public Label StatusLabel;

		public Label InstructionsLabel;

		public Label TargetLabel;

		public int PreviousModeIndex;

		public Button RefreshButton;



		internal void CaptureSelections(int shownMode)
		{
			(CheckBox, NumericUpDown)[] array = Rows;
			for (int i = 0; i < array.Length; i++)
			{
				(CheckBox, NumericUpDown) tuple = array[i];
				if (!(tuple.Item1.Tag is TeamPet teamPet))
				{
					continue;
				}
				(int, uint, int) key = vKrySJm0max(teamPet);
				if (shownMode != 2)
				{
					RegularSelections[key] = tuple.Item1.Checked;
					if (shownMode == 0)
					{
						TargetValues[key] = tuple.Item2.Value;
					}
				}
				else if (P1nySdhGcEm(teamPet))
				{
					SnowSelections[key] = tuple.Item1.Checked;
				}
			}
		}

		internal void UpdateStartAvailability(bool updateText = true)
		{
			int num = Rows.Count(((CheckBox Pick, NumericUpDown Target) row) => row.Pick.Tag is TeamPet);
			int num2 = Rows.Count(((CheckBox Pick, NumericUpDown Target) row) => P1nySdhGcEm(row.Pick.Tag as TeamPet));
			bool flag = Rows.All(((CheckBox Pick, NumericUpDown Target) row) => !(row.Pick.Tag is TeamPet teamPet) || teamPet.CatchTime != 0);
			StartButton.Enabled = !Refreshing && !RefreshFailed && flag && (ModeSelector.SelectedIndex != 0 || GuardHpBonus.HasValue) && ((ModeSelector.SelectedIndex == 2) ? (num2 > 0) : (num > 0));
			if (!(!updateText | Refreshing))
			{
				StatusLabel.Text = (RefreshFailed ? "背包尚未刷新成功，请重新刷新。" : ((ModeSelector.SelectedIndex == 2) ? ((num2 > 0) ? $"背包有 {num2} 只光之雪莉，本次只处理勾选项。" : "请先携带光之雪莉并刷新背包，确认实例后开始。") : ((ModeSelector.SelectedIndex == 0 && !GuardHpBonus.HasValue) ? "未读到当前守护加血，请刷新背包后再开始。" : ((num > 0) ? $"背包有 {num} 只宠物，本次只处理勾选项。" : "还没有背包数据。"))));
			}
		}

		internal void ApplyModeToRows()
		{
			bool flag = ModeSelector.SelectedIndex == 1;
			bool flag2 = ModeSelector.SelectedIndex == 2;
			(CheckBox, NumericUpDown)[] array = Rows;
			for (int i = 0; i < array.Length; i++)
			{
				(CheckBox, NumericUpDown) tuple = array[i];
				if (!(tuple.Item1.Tag is TeamPet teamPet))
				{
					tuple.Item1.Checked = false;
					var (checkBox, _) = tuple;
					bool flag3 = (tuple.Item2.Enabled = false);
					bool enabled = flag3;
					checkBox.Enabled = enabled;
				}
				else
				{
					(int, uint, int) key = vKrySJm0max(teamPet);
					bool flag5 = !flag2 || P1nySdhGcEm(teamPet);
					tuple.Item1.Enabled = flag5;
					tuple.Item1.Checked = ((!flag2) ? RegularSelections.GetValueOrDefault(key) : (flag5 && (SnowSelections.TryGetValue(key, out var value) ? value : ((object)RememberedPreferences == null))));
					tuple.Item2.Value = (flag2 ? 40m : (flag ? 1m : TargetValues.GetValueOrDefault(key)));
					tuple.Item2.Enabled = ModeSelector.SelectedIndex == 0 && tuple.Item1.Checked;
				}
			}
			UpdateStartAvailability();
		}

		internal void UpdateModeInstructions()
		{
			Label label = InstructionsLabel;
			int selectedIndex = ModeSelector.SelectedIndex;
			string text;
			if (selectedIndex != 1)
			{
				if (selectedIndex == 2)
				{
					text = "仅处理原背包光之雪莉：裸血40，战内90（守护+50）。\n借用辅助；按本方案所需补购普通HP药剂。\n辅助须已带技能，缺技请手动配置，不自动换技。\n结束归还辅助并恢复原队伍。";
				}
				else
				{
					object obj;
					if (!GuardHpBonus.HasValue)
					{
						obj = "正在读取本人守护加血，未知时不按50换算。\n读取后自动换算背包目标、按实际剩血补药。\n需压低时最多1场并恢复血脉，不反复压血。";
					}
					else
					{
						int valueOrDefault = GuardHpBonus.GetValueOrDefault();
						obj = $"对局血量 = 背包血量 + 守护{valueOrDefault}；已自动适配。\n需压低时临时卸血脉，最多1场后还原。\n按实际剩血补药；填0保持阵亡，其他须大于{valueOrDefault}。\n优先库存，缺额补购；不能精确达到会提示。";
					}
					text = (string)obj;
				}
			}
			else
			{
				text = "支持满6只背包和多选，逐只处理，辅助自动借还，最后恢复原队伍。最终背包1血须守护加50。\n辅助会耗HP/PP，按库存补药；缺技能时提示手动配置。";
			}
			label.Text = text;
			TargetLabel.Text = ((ModeSelector.SelectedIndex == 0) ? "对局血量" : "裸血目标");
			(CheckBox, NumericUpDown)[] array = Rows;
			for (selectedIndex = 0; selectedIndex < array.Length; selectedIndex++)
			{
				(CheckBox, NumericUpDown) tuple = array[selectedIndex];
				if (tuple.Item1.Tag is TeamPet arg)
				{
					tuple.Item2.AccessibleName = FormatPet(arg) + " " + TargetLabel.Text;
				}
			}
			Button button = StartButton;
			selectedIndex = ModeSelector.SelectedIndex;
			text = ((selectedIndex == 1) ? "开始压背包一血" : ((selectedIndex != 2) ? "开始压血" : "开始压90血"));
			button.Text = text;
		}

		internal void ChangeMode()
		{
			CaptureSelections(PreviousModeIndex);
			PreviousModeIndex = ModeSelector.SelectedIndex;
			ApplyModeToRows();
			UpdateModeInstructions();
		}

		internal void OnModeChanged(object? _, EventArgs unusedArgument1)
		{
			ChangeMode();
		}

		internal void PopulateRows(TeamPet[] team)
		{
			CaptureSelections(ModeSelector.SelectedIndex);
			for (int i = 0; i < Rows.Length; i++)
			{
				var (checkBox, numericUpDown) = Rows[i];
				object obj = (checkBox.Tag = ((i < team.Length) ? team[i] : null));
				TeamPet teamPet = (TeamPet)obj;
				bool flag = (numericUpDown.Visible = (object)teamPet != null);
				bool visible = flag;
				checkBox.Visible = visible;
				if ((object)teamPet == null)
				{
					checkBox.Checked = false;
					flag = (numericUpDown.Enabled = false);
					visible = flag;
					checkBox.Enabled = visible;
				}
				else
				{
					checkBox.Text = FormatPet(teamPet);
					numericUpDown.AccessibleName = checkBox.Text + " " + TargetLabel.Text;
				}
			}
			ApplyModeToRows();
		}

		internal async Task RefreshTeamAsync()
		{
			if (ReadTeam == null || !RefreshButton.Enabled)
			{
				return;
			}
			Refreshing = true;
			bool succeeded = false;
			RefreshButton.Enabled = StartButton.Enabled = false;
			StatusLabel.Text = "正在读取背包…";
			try
			{
				Snapshot? snapshot = await ReadTeam();
				if (!Owner.IsDisposed)
				{
					GuardHpBonus = snapshot?.Ojh0dbiPmV6();
					UpdateModeInstructions();
					if (snapshot == null)
					{
						StatusLabel.Text = "没收到背包数据。进游戏场景后再刷新。";
					}
					else
					{
						succeeded = true;
						RefreshFailed = false;
						PopulateRows(snapshot.uUC0J1dnVXy());
					}
				}
			}
			finally
			{
				if (!Owner.IsDisposed)
				{
					Refreshing = false;
					RefreshFailed = !succeeded;
					RefreshButton.Enabled = true;
					UpdateStartAvailability(succeeded);
				}
			}
		}

		internal async void OnShown(object? sender, EventArgs e)
		{
			await RefreshTeamAsync();
		}

		internal async void OnRefreshClicked(object? sender, EventArgs e)
		{
			await RefreshTeamAsync();
		}

		internal void AcceptPlan(object? sender, EventArgs e)
		{
			if (Refreshing || RefreshFailed || (ModeSelector.SelectedIndex == 0 && !GuardHpBonus.HasValue))
			{
				Owner.DialogResult = DialogResult.None;
				return;
			}
			bool snowMode = ModeSelector.SelectedIndex == 2;
			Selection[] selections = Rows
				.Where(row => row.Item1.Checked && row.Item1.Tag is TeamPet && (!snowMode || P1nySdhGcEm(row.Item1.Tag as TeamPet)))
				.Select(row => new Selection((TeamPet)row.Item1.Tag, snowMode ? 40 : (int)row.Item2.Value))
				.ToArray();
			if (selections.Length == 0)
			{
				StatusLabel.Text = snowMode ? "请至少勾选一只已确认实例的光之雪莉。" : "请至少勾选一只宠物。";
				Owner.DialogResult = DialogResult.None;
				return;
			}
			Selection? incompatible = ModeSelector.SelectedIndex == 0 ? selections.FirstOrDefault(CannotPrepareTarget) : null;
			if (incompatible != null)
			{
				StatusLabel.Text = $"{incompatible.Pet.Slot}号目标无法精确配药（守护+{GuardHpBonus}），请调整目标。";
				Owner.DialogResult = DialogResult.None;
				return;
			}
			Owner.jVkySFsgZuL(selections);
			Owner.n4uySlafF3R(GuardHpBonus);
			CaptureSelections(ModeSelector.SelectedIndex);
			Owner.YUiyS38yqLW = new Preferences(ModeSelector.SelectedIndex switch
			{
				2 => PressureMode.SnowForty,
				1 => PressureMode.OneHp,
				_ => PressureMode.Potions
			}, Rows.Where(row => row.Item1.Tag is TeamPet pet && pet.CatchTime != 0).Select(CreatePetPreference).ToArray());
			int targetHp = ModeSelector.SelectedIndex == 1 ? 1 : (ModeSelector.SelectedIndex == 2 ? 40 : 0);
			int[] slots = selections.Select(selection => selection.Pet.Slot).ToArray();
			PressureMode mode = ModeSelector.SelectedIndex == 1 ? PressureMode.OneHp : (ModeSelector.SelectedIndex == 2 ? PressureMode.SnowForty : PressureMode.Potions);
			Owner.y2bySevVlad = new PressurePlan(targetHp, slots, 6, 1, 16842754u, null, null, mode);
		}

		internal bool CannotPrepareTarget(Selection p)
		{
			return !PressurePotions.CanPrepareBattleTarget(p.Ert0JXN0SRY(), GuardHpBonus.Value, p.Pet.BagMaxHp, p.Pet.BagHp);
		}

		internal PetPreference CreatePetPreference((CheckBox Pick, NumericUpDown Target) row)
		{
			TeamPet teamPet = (TeamPet)row.Pick.Tag;
			(int, uint, int) key = vKrySJm0max(teamPet);
			bool value;
			return new PetPreference(teamPet.Species, teamPet.CatchTime, teamPet.Slot, RegularSelections.GetValueOrDefault(key), SnowSelections.TryGetValue(key, out value) ? value : ((object)RememberedPreferences == null && P1nySdhGcEm(teamPet)), (int)TargetValues.GetValueOrDefault(key));
		}

		static PlanEditorState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public PressurePlan? y2bySevVlad { get; private set; }

	[CompilerGenerated]
	private Selection[] NhOySqjmShR;

	public Preferences? YUiyS38yqLW { get; private set; }

	[CompilerGenerated]
	private int? QwaySBghpfT;

	[SpecialName]
	[CompilerGenerated]
	public Selection[] EeXySidiqFA()
	{
		return NhOySqjmShR;
	}

	[SpecialName]
	[CompilerGenerated]
	private void jVkySFsgZuL(Selection[] P_0)
	{
		NhOySqjmShR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? rbEySVnWiQi()
	{
		return QwaySBghpfT;
	}

	[SpecialName]
	[CompilerGenerated]
	private void n4uySlafF3R(int? P_0)
	{
		QwaySBghpfT = P_0;
	}

	public HealthPressurePlanForm(TeamPet[] team, Func<TeamPet, string> formatPet, Func<Task<Snapshot?>>? refreshTeam = null, PressureMode mode = PressureMode.Potions, Preferences? remembered = null)
	{
		NhOySqjmShR = Array.Empty<Selection>();
		PlanEditorState state = new PlanEditorState();
		state.RememberedPreferences = remembered;
		state.FormatPet = formatPet;
		state.ReadTeam = refreshTeam;
		state.Owner = this;
		Text = "奶龙微端 · 自定义压血方案";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(420, 386);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		base.Controls.Add(new Label
		{
			Text = "压血方式",
			Bounds = new Rectangle(18, 14, 72, 23)
		});
		state.ModeSelector = new ComboBox
		{
			Bounds = new Rectangle(92, 10, 205, 27),
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		state.ModeSelector.Items.AddRange(new object[3] { "普通压血（药剂）", "压背包一血（自动找辅助）", "光雪压90血（固定扣血）" });
		ComboBox comboBox = state.ModeSelector;
		comboBox.SelectedIndex = mode switch
		{
			PressureMode.OneHp => 1, 
			PressureMode.SnowForty => 2, 
			_ => 0, 
		};
		base.Controls.Add(state.ModeSelector);
		state.StatusLabel = new Label
		{
			Bounds = new Rectangle(18, 45, 384, 22),
			AutoEllipsis = true
		};
		state.RefreshButton = new Button
		{
			Text = "刷新背包",
			Bounds = new Rectangle(305, 10, 97, 28)
		};
		state.StartButton = new Button
		{
			Text = "开始压血",
			Bounds = new Rectangle(202, 342, 96, 30),
			DialogResult = DialogResult.OK
		};
		Button button = new Button
		{
			Text = "取消",
			Bounds = new Rectangle(308, 342, 94, 30),
			DialogResult = DialogResult.Cancel
		};
		state.InstructionsLabel = new Label
		{
			Bounds = new Rectangle(18, 248, 384, 85)
		};
		state.TargetLabel = new Label
		{
			Text = "最终血量",
			Bounds = new Rectangle(320, 72, 82, 19)
		};
		state.Rows = new(CheckBox, NumericUpDown)[6];
		base.Controls.AddRange(new Control[7]
		{
			state.StatusLabel,
			state.RefreshButton,
			state.StartButton,
			button,
			new Label
			{
				Text = "背包宠物",
				Bounds = new Rectangle(18, 72, 268, 19)
			},
			state.TargetLabel,
			state.InstructionsLabel
		});
		for (int i = 0; i < state.Rows.Length; i++)
		{
			int y = 91 + i * 26;
			CheckBox pick = new CheckBox
			{
				Bounds = new Rectangle(18, y, 295, 25),
				AutoEllipsis = true
			};
			NumericUpDown target = new NumericUpDown
			{
				Bounds = new Rectangle(320, y, 82, 24),
				Maximum = 65585m,
				Enabled = false
			};
			pick.CheckedChanged += (_, _) => target.Enabled = pick.Checked && state.ModeSelector.SelectedIndex == 0;
			state.Rows[i] = (pick, target);
			base.Controls.Add(pick);
			base.Controls.Add(target);
		}
		base.AcceptButton = state.StartButton;
		base.CancelButton = button;
		state.TargetValues = new Dictionary<(int, uint, int), decimal>();
		state.RegularSelections = new Dictionary<(int, uint, int), bool>();
		state.SnowSelections = new Dictionary<(int, uint, int), bool>();
		state.PreviousModeIndex = state.ModeSelector.SelectedIndex;
		state.Refreshing = false;
		state.RefreshFailed = false;
		state.GuardHpBonus = null;
		foreach (IGrouping<(int, uint), PetPreference> item in from p in (state.RememberedPreferences?.Pets ?? Array.Empty<PetPreference>()).Where(p => p != null && p.CatchTime != 0 && p.Species > 0 && p.TargetHp >= 0 && p.TargetHp <= 65585)
			group p by (p.Species, p.CatchTime))
		{
			if (item.Count() == 1)
			{
				PetPreference petPreference = item.Single();
				(int, uint, int) key = (petPreference.Species, petPreference.CatchTime, 0);
				state.RegularSelections[key] = petPreference.RegularPicked;
				state.SnowSelections[key] = petPreference.SnowPicked;
				state.TargetValues[key] = petPreference.TargetHp;
			}
		}
		state.ModeSelector.SelectedIndexChanged += state.OnModeChanged;
		state.ChangeMode();
		state.RefreshButton.Enabled = state.ReadTeam != null;
		state.PopulateRows(team);
		base.Shown += state.OnShown;
		state.RefreshButton.Click += state.OnRefreshClicked;
		state.StartButton.Click += state.AcceptPlan;
	}

	[CompilerGenerated]
	internal static (int, uint, int) vKrySJm0max(TeamPet pet)
	{
		return (pet.Species, pet.CatchTime, (pet.CatchTime == 0) ? pet.Slot : 0);
	}

	[CompilerGenerated]
	internal static bool P1nySdhGcEm(TeamPet? P_0)
	{
		if ((object)P_0 != null && P_0.Species == 2368)
		{
			return P_0.CatchTime != 0;
		}
		return false;
	}

	static HealthPressurePlanForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
