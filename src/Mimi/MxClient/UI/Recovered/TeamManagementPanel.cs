using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Pet;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class TeamManagementPanel : UserControl
{
	private struct Scheme(string P_0, string P_1, int P_2, string P_3, string P_4, int P_5, string P_6, string P_7, int P_8, int P_9, int P_10, int P_11, int P_12, int P_13) : IEquatable<Scheme>
	{
		[CompilerGenerated]
		private string tMu0DMiWZrZ = P_0;

		[CompilerGenerated]
		private string uYv0DS08Xsx = P_1;

		[CompilerGenerated]
		private int hqp0DxbmKtf = P_2;

		[CompilerGenerated]
		private string Wuc0DcKqnp7 = P_3;

		[CompilerGenerated]
		private string iRY0Drk1lqH = P_4;

		[CompilerGenerated]
		private int cDo0D5lvEQ8 = P_5;

		[CompilerGenerated]
		private string KZ00DLQUwgQ = P_6;

		[CompilerGenerated]
		private string BRx0D865asd = P_7;

		[CompilerGenerated]
		private int CI80DOy6O1g = P_8;

		[CompilerGenerated]
		private int i6I0DDuf4J8 = P_9;

		[CompilerGenerated]
		private int zY50DJ6dHmx = P_10;

		[CompilerGenerated]
		private int gh60DdqmaaL = P_11;

		[CompilerGenerated]
		private int l6Y0DYVGZ9V = P_12;

		[CompilerGenerated]
		private int d3w0D4Hwb5i = P_13;

		[SpecialName]
		[CompilerGenerated]
		public string eSy0O3YoulZ()
		{
			return tMu0DMiWZrZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xZd0OV5LHhd(string P_0)
		{
			tMu0DMiWZrZ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string oYa0OIn4UUB()
		{
			return uYv0DS08Xsx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hYe0OW7Tdw7(string P_0)
		{
			uYv0DS08Xsx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Xkp0OvWK30Y()
		{
			return hqp0DxbmKtf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AJd0OBlXXhn(int P_0)
		{
			hqp0DxbmKtf = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string M9O0OZ9tUB7()
		{
			return Wuc0DcKqnp7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Ow10OUZMqDv(string P_0)
		{
			Wuc0DcKqnp7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string mDI0OtpuuxR()
		{
			return iRY0Drk1lqH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void MVu0OwJgiKJ(string P_0)
		{
			iRY0Drk1lqH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int AWk0OhthB2A()
		{
			return cDo0D5lvEQ8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XfQ0OXyDkIK(int P_0)
		{
			cDo0D5lvEQ8 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string Frm0OQ6x6bK()
		{
			return KZ00DLQUwgQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tIF0ONtYudj(string P_0)
		{
			KZ00DLQUwgQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string Auq0O9DxgPM()
		{
			return BRx0D865asd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void v6Q0OkTQ67M(string P_0)
		{
			BRx0D865asd = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int S5h0OsmKFmK()
		{
			return CI80DOy6O1g;
		}

		[SpecialName]
		[CompilerGenerated]
		public void a8Q0OTHjs2E(int P_0)
		{
			CI80DOy6O1g = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int C7l0O1VQO0m()
		{
			return i6I0DDuf4J8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void u8f0Of5nXKk(int P_0)
		{
			i6I0DDuf4J8 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int RfH0Dbx724b()
		{
			return zY50DJ6dHmx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rRm0DyxaFIV(int P_0)
		{
			zY50DJ6dHmx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int HE20DHMpCw0()
		{
			return gh60DdqmaaL;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Cni0D0BM0bt(int P_0)
		{
			gh60DdqmaaL = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int IRi0DuO4fxS()
		{
			return l6Y0DYVGZ9V;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eJu0DKiU2Lk(int P_0)
		{
			l6Y0DYVGZ9V = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Ms20DGbfASp()
		{
			return d3w0D4Hwb5i;
		}

		[SpecialName]
		[CompilerGenerated]
		public void wbs0D6pRyU2(int P_0)
		{
			d3w0D4Hwb5i = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Scheme");
			stringBuilder.Append(" { ");
			if (ROS0OnXOoLk(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ROS0OnXOoLk(StringBuilder P_0)
		{
			P_0.Append("FoodType = ");
			P_0.Append((object?)eSy0O3YoulZ());
			P_0.Append(", FoodItem = ");
			P_0.Append((object?)oYa0OIn4UUB());
			P_0.Append(", FoodCount = ");
			P_0.Append(Xkp0OvWK30Y().ToString());
			P_0.Append(", HealthType = ");
			P_0.Append((object?)M9O0OZ9tUB7());
			P_0.Append(", HealthItem = ");
			P_0.Append((object?)mDI0OtpuuxR());
			P_0.Append(", HealthCount = ");
			P_0.Append(AWk0OhthB2A().ToString());
			P_0.Append(", ActivityType = ");
			P_0.Append((object?)Frm0OQ6x6bK());
			P_0.Append(", ActivityItem = ");
			P_0.Append((object?)Auq0O9DxgPM());
			P_0.Append(", ActivityCount = ");
			P_0.Append(S5h0OsmKFmK().ToString());
			P_0.Append(", Atk = ");
			P_0.Append(C7l0O1VQO0m().ToString());
			P_0.Append(", Ma = ");
			P_0.Append(RfH0Dbx724b().ToString());
			P_0.Append(", Hp = ");
			P_0.Append(HE20DHMpCw0().ToString());
			P_0.Append(", Def = ");
			P_0.Append(IRi0DuO4fxS().ToString());
			P_0.Append(", Md = ");
			P_0.Append(Ms20DGbfASp().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Scheme P_0, Scheme P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Scheme P_0, Scheme P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((((((((((EqualityComparer<string>.Default.GetHashCode(tMu0DMiWZrZ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(uYv0DS08Xsx)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(hqp0DxbmKtf)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Wuc0DcKqnp7)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(iRY0Drk1lqH)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(cDo0D5lvEQ8)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(KZ00DLQUwgQ)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(BRx0D865asd)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CI80DOy6O1g)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(i6I0DDuf4J8)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(zY50DJ6dHmx)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(gh60DdqmaaL)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(l6Y0DYVGZ9V)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(d3w0D4Hwb5i);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Scheme)
			{
				return Equals((Scheme)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Scheme P_0)
		{
			if (EqualityComparer<string>.Default.Equals(tMu0DMiWZrZ, P_0.tMu0DMiWZrZ) && EqualityComparer<string>.Default.Equals(uYv0DS08Xsx, P_0.uYv0DS08Xsx) && EqualityComparer<int>.Default.Equals(hqp0DxbmKtf, P_0.hqp0DxbmKtf) && EqualityComparer<string>.Default.Equals(Wuc0DcKqnp7, P_0.Wuc0DcKqnp7) && EqualityComparer<string>.Default.Equals(iRY0Drk1lqH, P_0.iRY0Drk1lqH) && EqualityComparer<int>.Default.Equals(cDo0D5lvEQ8, P_0.cDo0D5lvEQ8) && EqualityComparer<string>.Default.Equals(KZ00DLQUwgQ, P_0.KZ00DLQUwgQ) && EqualityComparer<string>.Default.Equals(BRx0D865asd, P_0.BRx0D865asd) && EqualityComparer<int>.Default.Equals(CI80DOy6O1g, P_0.CI80DOy6O1g) && EqualityComparer<int>.Default.Equals(i6I0DDuf4J8, P_0.i6I0DDuf4J8) && EqualityComparer<int>.Default.Equals(zY50DJ6dHmx, P_0.zY50DJ6dHmx) && EqualityComparer<int>.Default.Equals(gh60DdqmaaL, P_0.gh60DdqmaaL) && EqualityComparer<int>.Default.Equals(l6Y0DYVGZ9V, P_0.l6Y0DYVGZ9V))
			{
				return EqualityComparer<int>.Default.Equals(d3w0D4Hwb5i, P_0.d3w0D4Hwb5i);
			}
			return false;
		}

		[CompilerGenerated]
		public void zQo0OalDoSt(out string P_0, out string P_1, out int P_2, out string P_3, out string P_4, out int P_5, out string P_6, out string P_7, out int P_8, out int P_9, out int P_10, out int P_11, out int P_12, out int P_13)
		{
			P_0 = eSy0O3YoulZ();
			P_1 = oYa0OIn4UUB();
			P_2 = Xkp0OvWK30Y();
			P_3 = M9O0OZ9tUB7();
			P_4 = mDI0OtpuuxR();
			P_5 = AWk0OhthB2A();
			P_6 = Frm0OQ6x6bK();
			P_7 = Auq0O9DxgPM();
			P_8 = S5h0OsmKFmK();
			P_9 = C7l0O1VQO0m();
			P_10 = RfH0Dbx724b();
			P_11 = HE20DHMpCw0();
			P_12 = IRi0DuO4fxS();
			P_13 = Ms20DGbfASp();
		}

		static Scheme()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope218_0
	{
		public int Wg00DtqfvFZ;

		public TeamManagementPanel Rtb0DwQPnvU;

		static CallbackScope218_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope228_0
	{
		public GroupBox A260D2xQgZp;

		public TeamManagementPanel Wxq0D9UfAqT;

		internal void VYt0DCQZQLX(string caption, int top, ComboBox type, ComboBox item, NumericUpDown count)
		{
			(ComboBox, int, int)[] array = new(ComboBox, int, int)[2]
			{
				(type, 44, 66),
				(item, 116, 94)
			};
			for (int i = 0; i < array.Length; i++)
			{
				(ComboBox, int, int) tuple = array[i];
				ComboBox item2 = tuple.Item1;
				int item3 = tuple.Item2;
				int item4 = tuple.Item3;
				item2.Font = zsZyPfAA1uh();
				item2.DropDownStyle = ComboBoxStyle.DropDownList;
				item2.SetBounds(item3, top, item4, item2.PreferredHeight);
				A260D2xQgZp.Controls.Add(item2);
			}
			Label label = EHnyuRwo8tM(A260D2xQgZp, caption, 8, top, 32);
			label.Height = type.Height;
			label.TextAlign = ContentAlignment.MiddleLeft;
			count.Font = zsZyPfAA1uh();
			count.Width = 40;
			count.Location = new Point(216, top + (type.Height - count.Height) / 2);
		}

		static CallbackScope228_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope233_0
	{
		public GroupBox Y4P0DkB5WvQ;
	}

	[CompilerGenerated]
	private sealed class CallbackScope238_0
	{
		public TeamPet pvk0DsKhoMl;

		static CallbackScope238_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope243_0
	{
		public Action AIv0DAnQNi8;

		static CallbackScope243_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope262_0
	{
		public PetOption q8m0DztDxMa;

		static CallbackScope262_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private float Iuty6ohMiEq;

	private readonly ComboBox _intimacyPetSelector;

	private readonly Button _refreshIntimacyPetsButton;

	private readonly CheckBox _autoForgetCheckBox;

	private readonly CheckBox _autoBuyCheckBox;

	private readonly Button _forgetIntimacyButton;

	private readonly Button _startIntimacyButton;

	private readonly Button _stopIntimacyButton;

	private readonly ComboBox Kaiy68aEGX5;

	private readonly ComboBox bcTy6OglAif;

	private readonly NumericUpDown TUby6DtkNIN;

	private readonly ComboBox WSXy6JRWLdN;

	private readonly ComboBox cPPy6doBdjp;

	private readonly NumericUpDown llby6YWbc5X;

	private readonly ComboBox RbMy64Ekm6a;

	private readonly ComboBox Nv1y6e7ifAr;

	private readonly NumericUpDown bY8y6isuiTK;

	private readonly ComboBox c3Gy6F0xcIS;

	private readonly CheckBox ealy67KsI4e;

	private readonly ComboBox BVRy6nee5oW;

	private readonly ComboBox XlTy6a9Mh1L;

	private readonly ComboBox OKyy63EFWF5;

	private readonly ComboBox Ap7y6VNACXb;

	private readonly ComboBox OTYy6l1w71N;

	private static readonly string[] KNNy6IUO9G8;

	private readonly List<PetOption> aqRy6W7YmEk;

	private readonly List<Button> Ge7y6qlL4oi;

	[CompilerGenerated]
	private Action? wrSy6vYpmrT;

	[CompilerGenerated]
	private Action? GX3y6UNcYrH;

	[CompilerGenerated]
	private Action? FpVy6mAbdBV;

	[CompilerGenerated]
	private Action? GkVy6tGlMIp;

	[CompilerGenerated]
	private Action? mHOy6wEDJ8m;

	private readonly ComboBox vXwy6CKXD21;

	private readonly ComboBox Jh2y6hUPASn;

	private readonly NumericUpDown Qfay6X0p9UL;

	private readonly NumericUpDown O86y6RnFtcA;

	private readonly NumericUpDown[] DLUy6QZ5n3o;

	private readonly NumericUpDown[] WMWy6NpdjIs;

	private readonly Label[] Jp6y62SeFTl;

	private static readonly int[] zj1y697Cgxk;

	private static readonly string[] e0Ry6kkiZ6e;

	private readonly Button laXy6paRixH;

	private readonly Button dihy6sbMqfv;

	private readonly ComboBox AeGy6TGblZG;

	private readonly Button BoNy6Ary0jS;

	private readonly Button WXKy61RrXW4;

	private readonly TextBox[] G7Ay6fsX5Ye;

	private readonly NumericUpDown[] PcBy6zPSVZW;

	private Label? AZkyob2CoWp;

	private TeamPet? qMsyoyF2jc7;

	private bool SSEyogsK8q9;

	private bool VvOyoHOlOvD;

	private bool i4Fyo03qcqw;

	private bool mgmyoE7uyXY;

	private string S4MyouqNekl;

	[CompilerGenerated]
	private Action? rZsyoKSqorj;

	[CompilerGenerated]
	private Action? uIRyoPwO5ed;

	[CompilerGenerated]
	private Action? xxnyoGLZ5yT;

	[CompilerGenerated]
	private Action? SGdyo6weumG;

	private readonly List<GroupBox> _intimacyGroups;

	private readonly List<GroupBox> vZbyoMDIKkY;

	private readonly List<GroupBox> m7iyoSqmq3l;

	private readonly Label m3SyoxTYBov;

	private Button? emLyoc5THor;

	private Button? vW6yorKlNDS;

	private readonly List<GroupBox> FsEyo5wsImJ;

	private readonly ComboBox L5qyoLjE1EG;

	private readonly TextBox UFdyo8P3Oj1;

	private readonly CheckBox fwEyoOyJiPN;

	private ReorderableLineupControl OFKyoDHRXZL;

	private readonly Label[] raRyoJN7DZP;

	private readonly List<Button> U3vyodkxsGR;

	private readonly List<Button> K3nyoYbGkHs;

	private readonly ToolTip t9nyo4ePsKr;

	private bool hfRyoeEhyrV;

	private bool HcLyoipU420;

	[CompilerGenerated]
	private Action? YsWyoFoHmgX;

	[CompilerGenerated]
	private Action<string>? zBtyo7yJ9h0;

	[CompilerGenerated]
	private Action<string>? C0NyoniwXEV;

	[CompilerGenerated]
	private Action<string>? L1iyoaDeMUe;

	[CompilerGenerated]
	private Action<string, string>? nb5yo3sEIkl;

	[CompilerGenerated]
	private Action<string>? eShyoVTeLEr;

	[CompilerGenerated]
	private Action? dNVyolg2xa9;

	[CompilerGenerated]
	private Action? dkWyoIIJZav;

	[CompilerGenerated]
	private Action? acByoWMLaCT;

	[CompilerGenerated]
	private Action<int[]>? d5Byoqc836c;

	[CompilerGenerated]
	private Action<bool>? NdVyovFRggu;

	private static readonly string[] WrTyoBmlohp;

	private readonly UiTransitionAnimator kH4yojGpYTI;

	private int k1OyoZXw98j;

	private static readonly Dictionary<(string, int), Image> BCGyoULVwbh;

	public PetOption? SelectedIntimacyPet => _intimacyPetSelector.SelectedItem as PetOption;

	public string? IntimacyFoodName => bcTy6OglAif.SelectedItem as string;

	public string? IntimacyHealthItemName
	{
		get
		{
			if (GetHealthItemIndex() != 2)
			{
				return null;
			}
			return cPPy6doBdjp.SelectedItem as string;
		}
	}

	public string? IntimacyActivityItemName
	{
		get
		{
			if (GetActivityItemIndex() != 2)
			{
				return null;
			}
			return Nv1y6e7ifAr.SelectedItem as string;
		}
	}

	public PetOption? LvVyPvairM6 => vXwy6CKXD21.SelectedItem as PetOption;

	public string? hMtyPj5KVMt => Jh2y6hUPASn.SelectedItem as string;

	public PetOption? iugyPQ3s6XJ => AeGy6TGblZG.SelectedItem as PetOption;

	public string? kgMyPsb4ira => L5qyoLjE1EG.SelectedItem as string;

	public event Action? CAXyGuwhEBW
	{
		[CompilerGenerated]
		add
		{
			Action action = wrSy6vYpmrT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref wrSy6vYpmrT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = wrSy6vYpmrT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref wrSy6vYpmrT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? IntimacyTrainingRequested;

	public event Action? IntimacyStopRequested;

	public event Action? IntimacyForgetRequested;

	public event Action? obxyGL7k6QB
	{
		[CompilerGenerated]
		add
		{
			Action action = GX3y6UNcYrH;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GX3y6UNcYrH, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GX3y6UNcYrH;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GX3y6UNcYrH, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? bNpyGDnpTx2
	{
		[CompilerGenerated]
		add
		{
			Action action = FpVy6mAbdBV;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FpVy6mAbdBV, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = FpVy6mAbdBV;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FpVy6mAbdBV, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? oUCyGYd3M6j
	{
		[CompilerGenerated]
		add
		{
			Action action = GkVy6tGlMIp;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref GkVy6tGlMIp, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GkVy6tGlMIp;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref GkVy6tGlMIp, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? PPXyGibfiv8
	{
		[CompilerGenerated]
		add
		{
			Action action = mHOy6wEDJ8m;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref mHOy6wEDJ8m, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = mHOy6wEDJ8m;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref mHOy6wEDJ8m, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? LoByGnB8uoM
	{
		[CompilerGenerated]
		add
		{
			Action action = rZsyoKSqorj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref rZsyoKSqorj, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = rZsyoKSqorj;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref rZsyoKSqorj, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? KPayGVmcKdG
	{
		[CompilerGenerated]
		add
		{
			Action action = uIRyoPwO5ed;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref uIRyoPwO5ed, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = uIRyoPwO5ed;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref uIRyoPwO5ed, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? aHVyGWbM4KG
	{
		[CompilerGenerated]
		add
		{
			Action action = xxnyoGLZ5yT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref xxnyoGLZ5yT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = xxnyoGLZ5yT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref xxnyoGLZ5yT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? peOyGBtixH0
	{
		[CompilerGenerated]
		add
		{
			Action action = SGdyo6weumG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref SGdyo6weumG, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = SGdyo6weumG;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref SGdyo6weumG, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? tSfyGU6DVr5
	{
		[CompilerGenerated]
		add
		{
			Action action = YsWyoFoHmgX;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref YsWyoFoHmgX, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = YsWyoFoHmgX;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref YsWyoFoHmgX, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? Jg5yGwIgynM
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = zBtyo7yJ9h0;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref zBtyo7yJ9h0, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = zBtyo7yJ9h0;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref zBtyo7yJ9h0, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? JxUyGXakm8k
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = C0NyoniwXEV;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref C0NyoniwXEV, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = C0NyoniwXEV;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref C0NyoniwXEV, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? H8NyGN0kvom
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = L1iyoaDeMUe;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref L1iyoaDeMUe, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = L1iyoaDeMUe;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref L1iyoaDeMUe, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, string>? LfJyGkoWds8
	{
		[CompilerGenerated]
		add
		{
			Action<string, string> action = nb5yo3sEIkl;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref nb5yo3sEIkl, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, string> action = nb5yo3sEIkl;
			Action<string, string> action2;
			do
			{
				action2 = action;
				Action<string, string> value2 = (Action<string, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref nb5yo3sEIkl, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? XKgyGTYrR4J
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = eShyoVTeLEr;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref eShyoVTeLEr, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = eShyoVTeLEr;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref eShyoVTeLEr, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? OjsyGfFjWGF
	{
		[CompilerGenerated]
		add
		{
			Action action = dNVyolg2xa9;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref dNVyolg2xa9, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = dNVyolg2xa9;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref dNVyolg2xa9, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? zYFy6yirOhs
	{
		[CompilerGenerated]
		add
		{
			Action action = dkWyoIIJZav;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref dkWyoIIJZav, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = dkWyoIIJZav;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref dkWyoIIJZav, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? BuNy60ThTns
	{
		[CompilerGenerated]
		add
		{
			Action action = acByoWMLaCT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref acByoWMLaCT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = acByoWMLaCT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref acByoWMLaCT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int[]>? aHoy6KXFb05
	{
		[CompilerGenerated]
		add
		{
			Action<int[]> action = d5Byoqc836c;
			Action<int[]> action2;
			do
			{
				action2 = action;
				Action<int[]> value2 = (Action<int[]>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref d5Byoqc836c, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int[]> action = d5Byoqc836c;
			Action<int[]> action2;
			do
			{
				action2 = action;
				Action<int[]> value2 = (Action<int[]>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref d5Byoqc836c, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool>? sM6y669lrof
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = NdVyovFRggu;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref NdVyovFRggu, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = NdVyovFRggu;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref NdVyovFRggu, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	public int GetIntimacyTargetIndex()
	{
		return Math.Max(0, c3Gy6F0xcIS.SelectedIndex);
	}

	[SpecialName]
	public int GetFoodCount()
	{
		return (int)TUby6DtkNIN.Value;
	}

	[SpecialName]
	public int GetHealthItemCount()
	{
		return (int)llby6YWbc5X.Value;
	}

	[SpecialName]
	public int GetActivityItemCount()
	{
		return (int)bY8y6isuiTK.Value;
	}

	[SpecialName]
	public bool IsAutoBuyEnabled()
	{
		return _autoBuyCheckBox.Checked;
	}

	[SpecialName]
	public bool IsAutoForgetEnabled()
	{
		return _autoForgetCheckBox.Checked;
	}

	[SpecialName]
	public long GetFoodItemId()
	{
		return L0qyuUZ6NFG(IntimacyFoodName);
	}

	[SpecialName]
	public long GetHealthItemId()
	{
		return L0qyuUZ6NFG(IntimacyHealthItemName);
	}

	[SpecialName]
	public long GetActivityItemId()
	{
		return L0qyuUZ6NFG(IntimacyActivityItemName);
	}

	[SpecialName]
	public int GetFoodIndex()
	{
		return EaPyumiGv4m(IntimacyFoodName);
	}

	[SpecialName]
	public int GetHealthItemIndex()
	{
		return WSXy6JRWLdN.SelectedIndex;
	}

	[SpecialName]
	public int GetActivityItemIndex()
	{
		return RbMy64Ekm6a.SelectedIndex;
	}

	[SpecialName]
	public int sChyPDEuZoK()
	{
		return cdEyutwghBD(IntimacyFoodName);
	}

	[SpecialName]
	public int mwgyPdbXPnV()
	{
		return cdEyutwghBD(IntimacyHealthItemName);
	}

	[SpecialName]
	public int mZryP4xWD0k()
	{
		return cdEyutwghBD(IntimacyActivityItemName);
	}

	private static int xYLyujSlyED(ComboBox P_0)
	{
		return P_0.SelectedIndex switch
		{
			2 => 20, 
			1 => 10, 
			_ => 0, 
		};
	}

	private static void nBoyuZ7xqqW(ComboBox P_0, int P_1)
	{
		if (P_0.Items.Count == 0)
		{
			ComboBox.ObjectCollection items = P_0.Items;
			object[] kNNy6IUO9G = KNNy6IUO9G8;
			object[] items2 = kNNy6IUO9G;
			items.AddRange(items2);
		}
		P_0.SelectedIndex = ((P_1 >= 20) ? 2 : ((P_1 >= 10) ? 1 : 0));
	}

	[SpecialName]
	public int GetIntimacyAttack()
	{
		return xYLyujSlyED(BVRy6nee5oW);
	}

	[SpecialName]
	public int GetIntimacyMagicAttack()
	{
		return xYLyujSlyED(XlTy6a9Mh1L);
	}

	[SpecialName]
	public int GetIntimacyHp()
	{
		return xYLyujSlyED(OKyy63EFWF5);
	}

	[SpecialName]
	public int GetIntimacyDefense()
	{
		return xYLyujSlyED(Ap7y6VNACXb);
	}

	[SpecialName]
	public int GetIntimacyMagicDefense()
	{
		return xYLyujSlyED(OTYy6l1w71N);
	}

	[SpecialName]
	public int LZwyPZGvPhY()
	{
		return (int)Qfay6X0p9UL.Value;
	}

	[SpecialName]
	public int QqWyPmhORpf()
	{
		return (int)O86y6RnFtcA.Value;
	}

	[SpecialName]
	public int[] f36yPwHqese()
	{
		return DLUy6QZ5n3o.Select((NumericUpDown n) => (int)n.Value).ToArray();
	}

	[SpecialName]
	public int[] AHcyPh4petC()
	{
		return WMWy6NpdjIs.Select((NumericUpDown n) => (int)n.Value).ToArray();
	}

	private static long L0qyuUZ6NFG(string? P_0)
	{
		return SpiritTrainClient.ItemByName(P_0)?.Id ?? 0;
	}

	private static int EaPyumiGv4m(string? P_0)
	{
		return SpiritTrainClient.ItemByName(P_0)?.Index ?? 0;
	}

	private static int cdEyutwghBD(string? P_0)
	{
		return SpiritTrainClient.ItemByName(P_0)?.Type ?? (-1);
	}

	[SpecialName]
	public bool ufRyPNIZOf6()
	{
		if (base.Visible && !HcLyoipU420)
		{
			return k1OyoZXw98j == 2;
		}
		return false;
	}

	[SpecialName]
	public int[] XdvyP9kJ4OH()
	{
		return PcBy6zPSVZW.Select((NumericUpDown n) => (int)n.Value).ToArray();
	}

	[SpecialName]
	public bool w7DyPTBIEwO()
	{
		return fwEyoOyJiPN.Checked;
	}

	[SpecialName]
	public void SbcyPA1jY5m(bool P_0)
	{
		fwEyoOyJiPN.Checked = P_0;
	}

	public TeamManagementPanel()
	{
		Iuty6ohMiEq = 1f;
		_intimacyPetSelector = new ComboBox();
		_refreshIntimacyPetsButton = new Button();
		_autoForgetCheckBox = new CheckBox();
		_autoBuyCheckBox = new CheckBox();
		_forgetIntimacyButton = new Button();
		_startIntimacyButton = new Button();
		_stopIntimacyButton = new Button();
		Kaiy68aEGX5 = new ComboBox();
		bcTy6OglAif = new ComboBox();
		TUby6DtkNIN = new NumericUpDown();
		WSXy6JRWLdN = new ComboBox();
		cPPy6doBdjp = new ComboBox();
		llby6YWbc5X = new NumericUpDown();
		RbMy64Ekm6a = new ComboBox();
		Nv1y6e7ifAr = new ComboBox();
		bY8y6isuiTK = new NumericUpDown();
		c3Gy6F0xcIS = new ComboBox();
		ealy67KsI4e = new CheckBox();
		BVRy6nee5oW = new ComboBox();
		XlTy6a9Mh1L = new ComboBox();
		OKyy63EFWF5 = new ComboBox();
		Ap7y6VNACXb = new ComboBox();
		OTYy6l1w71N = new ComboBox();
		aqRy6W7YmEk = new List<PetOption>();
		Ge7y6qlL4oi = new List<Button>();
		vXwy6CKXD21 = new ComboBox();
		Jh2y6hUPASn = new ComboBox();
		Qfay6X0p9UL = new NumericUpDown();
		O86y6RnFtcA = new NumericUpDown();
		DLUy6QZ5n3o = new NumericUpDown[6];
		WMWy6NpdjIs = new NumericUpDown[6];
		Jp6y62SeFTl = new Label[6];
		laXy6paRixH = new Button();
		dihy6sbMqfv = new Button();
		AeGy6TGblZG = new ComboBox();
		BoNy6Ary0jS = new Button();
		WXKy61RrXW4 = new Button();
		G7Ay6fsX5Ye = new TextBox[6];
		PcBy6zPSVZW = new NumericUpDown[6];
		S4MyouqNekl = "请先刷新背包";
		_intimacyGroups = new List<GroupBox>();
		vZbyoMDIKkY = new List<GroupBox>();
		m7iyoSqmq3l = new List<GroupBox>();
		m3SyoxTYBov = new Label();
		FsEyo5wsImJ = new List<GroupBox>();
		L5qyoLjE1EG = new ComboBox();
		UFdyo8P3Oj1 = new TextBox();
		fwEyoOyJiPN = new CheckBox();
		raRyoJN7DZP = new Label[6];
		U3vyodkxsGR = new List<Button>();
		K3nyoYbGkHs = new List<Button>();
		t9nyo4ePsKr = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		kH4yojGpYTI = new UiTransitionAnimator();
		base.Disposed += delegate
		{
			kH4yojGpYTI.Dispose();
		};
		base.AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		base.Bounds = ClientControlLayoutDefaults.hCbyHesKAi1;
		qikyuwCbHj3();
		cw0yuN9xfm7();
		tpWyu2ctewc();
		rvCyus58AWB();
		jQTyuTvFdyH();
		E57yufRAIqp();
		cnUyKHGxCBu();
		mxDyukp4nw2();
		m3SyoxTYBov.Left = 120;
		m3SyoxTYBov.Top = 46;
		m3SyoxTYBov.Width = 500;
		m3SyoxTYBov.Height = 24;
		m3SyoxTYBov.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		m3SyoxTYBov.ForeColor = Color.FromArgb(136, 136, 136);
		m3SyoxTYBov.Visible = false;
		base.Controls.Add(m3SyoxTYBov);
		vheyuhXhxUp(0);
		ThemedControlPainter.
			Tmcy8QTP58K(this);
	}

	[SpecialName]
	private static Font zsZyPfAA1uh()
	{
		return ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
	}

	[SpecialName]
	private static Font WRhyGbKoUR8()
	{
		return ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);
	}

	private void qikyuwCbHj3()
	{
		Button button = new Button
		{
			Text = "★ 加点管理",
			Left = 4,
			Top = 4,
			Width = 82,
			Height = 26,
			FlatStyle = FlatStyle.Flat,
			TextAlign = ContentAlignment.MiddleLeft,
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f, FontStyle.Bold),
			BackColor = Color.White,
			ForeColor = Color.FromArgb(26, 26, 26),
			Cursor = Cursors.Hand
		};
		button.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
		button.Click += delegate
		{
			sOdyuCbxjaj(P_0: false);
		};
		base.Controls.Add(button);
		emLyoc5THor = button;
		Button button2 = new Button
		{
			Text = "☆ 阵容管理",
			Left = 4,
			Top = 35,
			Width = 82,
			Height = 26,
			FlatStyle = FlatStyle.Flat,
			TextAlign = ContentAlignment.MiddleLeft,
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f),
			BackColor = Color.FromArgb(236, 236, 236),
			ForeColor = Color.FromArgb(102, 102, 102),
			Cursor = Cursors.Hand
		};
		button2.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
		button2.Click += delegate
		{
			sOdyuCbxjaj(P_0: true);
		};
		base.Controls.Add(button2);
		vW6yorKlNDS = button2;
		for (int num = 0; num < WrTyoBmlohp.Length; num++)
		{
			CallbackScope218_0 CS_0024_003C_003E8__locals4 = new CallbackScope218_0();
			CS_0024_003C_003E8__locals4.Rtb0DwQPnvU = this;
			Button button3 = new Button
			{
				Text = "☆ " + WrTyoBmlohp[num],
				Left = 91,
				Top = 4 + num * 31,
				Width = 82,
				Height = 26,
				FlatStyle = FlatStyle.Flat,
				TextAlign = ContentAlignment.MiddleLeft,
				Font = zsZyPfAA1uh(),
				BackColor = Color.FromArgb(236, 236, 236),
				Cursor = Cursors.Hand
			};
			button3.FlatAppearance.BorderColor = Color.FromArgb(200, 200, 200);
			CS_0024_003C_003E8__locals4.Wg00DtqfvFZ = num;
			button3.Click += delegate
			{
				CS_0024_003C_003E8__locals4.Rtb0DwQPnvU.vheyuhXhxUp(CS_0024_003C_003E8__locals4.Wg00DtqfvFZ);
			};
			Ge7y6qlL4oi.Add(button3);
			base.Controls.Add(button3);
		}
	}

	private void sOdyuCbxjaj(bool P_0)
	{
		bool flag = P_0 != HcLyoipU420;
		kH4yojGpYTI.La0JE8eue3(P_0: true);
		HcLyoipU420 = P_0;
		uCQyK4qRvTo(emLyoc5THor, !P_0, "加点管理");
		uCQyK4qRvTo(vW6yorKlNDS, P_0, "阵容管理");
		foreach (Button item in Ge7y6qlL4oi)
		{
			item.Visible = !P_0;
		}
		foreach (GroupBox item2 in FsEyo5wsImJ)
		{
			item2.Visible = P_0;
		}
		if (!P_0)
		{
			vheyuhXhxUp(k1OyoZXw98j);
		}
		else
		{
			foreach (GroupBox item3 in _intimacyGroups)
			{
				item3.Visible = false;
			}
			foreach (GroupBox item4 in vZbyoMDIKkY)
			{
				item4.Visible = false;
			}
			foreach (GroupBox item5 in m7iyoSqmq3l)
			{
				item5.Visible = false;
			}
			m3SyoxTYBov.Visible = false;
			YsWyoFoHmgX?.Invoke();
		}
		if (flag && !base.IsDisposed)
		{
			List<GroupBox> p_ = (P_0 ? FsEyo5wsImJ : ((k1OyoZXw98j == 0) ? _intimacyGroups : ((k1OyoZXw98j == 1) ? vZbyoMDIKkY : m7iyoSqmq3l)));
			kH4yojGpYTI.MrLJyrfN6L(this, p_);
		}
	}

	private void vheyuhXhxUp(int P_0)
	{
		bool flag = P_0 != k1OyoZXw98j;
		kH4yojGpYTI.La0JE8eue3(P_0: true);
		k1OyoZXw98j = P_0;
		if (HcLyoipU420)
		{
			return;
		}
		for (int i = 0; i < Ge7y6qlL4oi.Count; i++)
		{
			bool flag2 = i == P_0;
			Ge7y6qlL4oi[i].Text = (flag2 ? "★ " : "☆ ") + WrTyoBmlohp[i];
			Ge7y6qlL4oi[i].BackColor = (flag2 ? Color.White : Color.FromArgb(236, 236, 236));
			Ge7y6qlL4oi[i].ForeColor = (flag2 ? Color.FromArgb(26, 26, 26) : Color.FromArgb(102, 102, 102));
		}
		List<GroupBox> list = P_0 switch
		{
			1 => vZbyoMDIKkY, 
			0 => _intimacyGroups, 
			_ => m7iyoSqmq3l, 
		};
		foreach (GroupBox item in _intimacyGroups)
		{
			item.Visible = P_0 == 0;
		}
		foreach (GroupBox item2 in vZbyoMDIKkY)
		{
			item2.Visible = P_0 == 1;
		}
		foreach (GroupBox item3 in m7iyoSqmq3l)
		{
			item3.Visible = P_0 == 2;
		}
		m3SyoxTYBov.Visible = list.Count == 0;
		if (P_0 == 2)
		{
			rZsyoKSqorj?.Invoke();
		}
		if (flag)
		{
			kH4yojGpYTI.MrLJyrfN6L(this, list);
		}
	}

	private GroupBox Group(string text, int left, int width, List<GroupBox> page)
	{
		GroupBox groupBox = new GroupBox
		{
			Text = text,
			Left = left,
			Top = 2,
			Width = width,
			Height = 126,
			Font = WRhyGbKoUR8(),
			ForeColor = Color.FromArgb(68, 68, 68),
			BackColor = Color.Transparent
		};
		base.Controls.Add(groupBox);
		page.Add(groupBox);
		return groupBox;
	}

	private static ComboBox hIPyuXQXM6Q(Control P_0, int P_1, int P_2, int P_3, string[] P_4)
	{
		ComboBox comboBox = new ComboBox
		{
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 23,
			DropDownStyle = ComboBoxStyle.DropDownList,
			Font = zsZyPfAA1uh()
		};
		comboBox.Items.AddRange(P_4);
		if (comboBox.Items.Count > 0)
		{
			comboBox.SelectedIndex = 0;
		}
		P_0.Controls.Add(comboBox);
		return comboBox;
	}

	private static Label EHnyuRwo8tM(Control P_0, string P_1, int P_2, int P_3, int P_4 = 44)
	{
		Label label = new Label
		{
			Text = P_1,
			Left = P_2,
			Top = P_3,
			Width = P_4,
			Height = 18,
			Font = WRhyGbKoUR8(),
			ForeColor = Color.FromArgb(68, 68, 68)
		};
		P_0.Controls.Add(label);
		return label;
	}

	private static NumericUpDown jRYyuQQvMlS(Control P_0, int P_1, int P_2, int P_3 = 46, int P_4 = 999)
	{
		NumericUpDown numericUpDown = new NumericUpDown
		{
			Left = P_1,
			Top = P_2,
			Width = P_3,
			Height = 23,
			Font = zsZyPfAA1uh(),
			Minimum = 0m,
			Maximum = P_4,
			Value = 0m
		};
		P_0.Controls.Add(numericUpDown);
		return numericUpDown;
	}

	private void cw0yuN9xfm7()
	{
		GroupBox groupBox = Group("背包宠物", 178, 226, _intimacyGroups);
		_intimacyPetSelector.Left = 8;
		_intimacyPetSelector.Top = 21;
		_intimacyPetSelector.Width = 144;
		_intimacyPetSelector.Height = 23;
		_intimacyPetSelector.DropDownStyle = ComboBoxStyle.DropDownList;
		_intimacyPetSelector.Font = zsZyPfAA1uh();
		groupBox.Controls.Add(_intimacyPetSelector);
		_refreshIntimacyPetsButton.Text = "获取";
		_refreshIntimacyPetsButton.Left = 158;
		_refreshIntimacyPetsButton.Top = 20;
		_refreshIntimacyPetsButton.Width = 60;
		_refreshIntimacyPetsButton.Height = 24;
		_refreshIntimacyPetsButton.FlatStyle = FlatStyle.System;
		_refreshIntimacyPetsButton.Font = zsZyPfAA1uh();
		_refreshIntimacyPetsButton.Click += delegate
		{
			wrSy6vYpmrT?.Invoke();
		};
		groupBox.Controls.Add(_refreshIntimacyPetsButton);
		_autoForgetCheckBox.Text = "自动遗忘";
		_autoForgetCheckBox.Bounds = new Rectangle(8, 50, 100, 24);
		_autoForgetCheckBox.Font = zsZyPfAA1uh();
		groupBox.Controls.Add(_autoForgetCheckBox);
		_autoBuyCheckBox.Text = "自动购买";
		_autoBuyCheckBox.Bounds = new Rectangle(118, 50, 100, 24);
		_autoBuyCheckBox.Font = zsZyPfAA1uh();
		_autoBuyCheckBox.Checked = true;
		groupBox.Controls.Add(_autoBuyCheckBox);
		_forgetIntimacyButton.Text = "遗忘";
		_forgetIntimacyButton.Bounds = new Rectangle(164, 81, 54, 26);
		_forgetIntimacyButton.FlatStyle = FlatStyle.System;
		_forgetIntimacyButton.Font = zsZyPfAA1uh();
		_forgetIntimacyButton.Click += delegate
		{
			IntimacyForgetRequested?.Invoke();
		};
		groupBox.Controls.Add(_forgetIntimacyButton);
		_startIntimacyButton.Text = "开始培养";
		_startIntimacyButton.Bounds = new Rectangle(8, 81, 72, 26);
		_startIntimacyButton.FlatStyle = FlatStyle.System;
		_startIntimacyButton.Font = zsZyPfAA1uh();
		_startIntimacyButton.Click += delegate
		{
			IntimacyTrainingRequested?.Invoke();
		};
		groupBox.Controls.Add(_startIntimacyButton);
		_stopIntimacyButton.Text = "停止培养";
		_stopIntimacyButton.Bounds = new Rectangle(86, 81, 72, 26);
		_stopIntimacyButton.FlatStyle = FlatStyle.System;
		_stopIntimacyButton.Font = zsZyPfAA1uh();
		_stopIntimacyButton.Enabled = false;
		_stopIntimacyButton.Click += delegate
		{
			IntimacyStopRequested?.Invoke();
		};
		groupBox.Controls.Add(_stopIntimacyButton);
	}

	private void tpWyu2ctewc()
	{
		CallbackScope228_0 CS_0024_003C_003E8__locals21 = new CallbackScope228_0();
		CS_0024_003C_003E8__locals21.Wxq0D9UfAqT = this;
		CS_0024_003C_003E8__locals21.A260D2xQgZp = Group("培养方案", 410, 264, _intimacyGroups);
		string[] array = new string[3] { "零食", "正餐", "补品" };
		string[] array2 = new string[3] { "休息", "运动", "治疗" };
		string[] array3 = new string[1] { "圣水" };
		string[] array4 = new string[3] { "称赞", "游玩", "礼物" };
		string[] array5 = new string[1] { "海洋之心" };
		CS_0024_003C_003E8__locals21.VYt0DCQZQLX("饮食:", 21, Kaiy68aEGX5, bcTy6OglAif, TUby6DtkNIN);
		ComboBox.ObjectCollection items = Kaiy68aEGX5.Items;
		object[] array6 = array;
		object[] items2 = array6;
		items.AddRange(items2);
		Kaiy68aEGX5.SelectedIndex = 0;
		Kaiy68aEGX5.SelectedIndexChanged += delegate
		{
			CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.SjZyu9o5yVd();
		};
		SjZyu9o5yVd();
		TUby6DtkNIN.Minimum = 0m;
		TUby6DtkNIN.Maximum = 99m;
		TUby6DtkNIN.Value = 3m;
		CS_0024_003C_003E8__locals21.A260D2xQgZp.Controls.Add(TUby6DtkNIN);
		CS_0024_003C_003E8__locals21.VYt0DCQZQLX("健康:", 49, WSXy6JRWLdN, cPPy6doBdjp, llby6YWbc5X);
		ComboBox.ObjectCollection items3 = WSXy6JRWLdN.Items;
		array6 = array2;
		items2 = array6;
		items3.AddRange(items2);
		WSXy6JRWLdN.SelectedIndex = 2;
		ComboBox.ObjectCollection items4 = cPPy6doBdjp.Items;
		array6 = array3;
		items2 = array6;
		items4.AddRange(items2);
		cPPy6doBdjp.SelectedIndex = 0;
		llby6YWbc5X.Minimum = 0m;
		llby6YWbc5X.Maximum = 99m;
		llby6YWbc5X.Value = 3m;
		CS_0024_003C_003E8__locals21.A260D2xQgZp.Controls.Add(llby6YWbc5X);
		WSXy6JRWLdN.SelectedIndexChanged += delegate
		{
			CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.cPPy6doBdjp.Enabled = CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.GetHealthItemIndex() == 2;
			CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.cPPy6doBdjp.SelectedIndex = ((!CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.cPPy6doBdjp.Enabled) ? (-1) : 0);
		};
		CS_0024_003C_003E8__locals21.VYt0DCQZQLX("活力:", 77, RbMy64Ekm6a, Nv1y6e7ifAr, bY8y6isuiTK);
		ComboBox.ObjectCollection items5 = RbMy64Ekm6a.Items;
		array6 = array4;
		items2 = array6;
		items5.AddRange(items2);
		RbMy64Ekm6a.SelectedIndex = 2;
		ComboBox.ObjectCollection items6 = Nv1y6e7ifAr.Items;
		array6 = array5;
		items2 = array6;
		items6.AddRange(items2);
		Nv1y6e7ifAr.SelectedIndex = 0;
		RbMy64Ekm6a.SelectedIndexChanged += delegate
		{
			CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.Nv1y6e7ifAr.Enabled = CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.GetActivityItemIndex() == 2;
			CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.Nv1y6e7ifAr.SelectedIndex = ((!CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.Nv1y6e7ifAr.Enabled) ? (-1) : 0);
		};
		ealy67KsI4e.CheckedChanged += delegate
		{
			if (CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.ealy67KsI4e.Checked)
			{
				CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.mxDyukp4nw2();
			}
		};
		c3Gy6F0xcIS.SelectedIndexChanged += delegate
		{
			if (CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.ealy67KsI4e.Checked)
			{
				CS_0024_003C_003E8__locals21.Wxq0D9UfAqT.mxDyukp4nw2();
			}
		};
		bY8y6isuiTK.Minimum = 0m;
		bY8y6isuiTK.Maximum = 99m;
		bY8y6isuiTK.Value = 3m;
		CS_0024_003C_003E8__locals21.A260D2xQgZp.Controls.Add(bY8y6isuiTK);
	}

	private void SjZyu9o5yVd()
	{
		bcTy6OglAif.Items.Clear();
		ComboBox.ObjectCollection items = bcTy6OglAif.Items;
		object[] array = (from item in SpiritTrainClient.Items
			where item.Type == 0 && item.Index == Kaiy68aEGX5.SelectedIndex
			select item.Name).ToArray();
		object[] items2 = array;
		items.AddRange(items2);
		if (bcTy6OglAif.Items.Count > 0)
		{
			bcTy6OglAif.SelectedIndex = 0;
		}
	}

	private void mxDyukp4nw2()
	{
		int selectedIndex = c3Gy6F0xcIS.SelectedIndex;
		if (selectedIndex >= 0 && selectedIndex <= 3)
		{
			Scheme scheme = c3Gy6F0xcIS.SelectedIndex switch
			{
				2 => new Scheme("正餐", "火花便当", 3, "治疗", "圣水", 3, "礼物", "海洋之心", 3, 20, 0, 20, 10, 0), 
				1 => new Scheme("补品", "金豌豆", 4, "治疗", "圣水", 3, "礼物", "海洋之心", 3, 0, 0, 20, 10, 20), 
				0 => new Scheme("零食", "云朵棉花糖", 3, "治疗", "圣水", 3, "礼物", "海洋之心", 3, 0, 0, 20, 20, 10), 
				_ => new Scheme("补品", "金豌豆", 4, "休息", "", 18, "礼物", "海洋之心", 3, 0, 20, 20, 0, 10), 
			};
			eWjyupMUkrJ(Kaiy68aEGX5, scheme.eSy0O3YoulZ());
			eWjyupMUkrJ(bcTy6OglAif, scheme.oYa0OIn4UUB());
			TUby6DtkNIN.Value = scheme.Xkp0OvWK30Y();
			eWjyupMUkrJ(WSXy6JRWLdN, scheme.M9O0OZ9tUB7());
			eWjyupMUkrJ(cPPy6doBdjp, scheme.mDI0OtpuuxR());
			llby6YWbc5X.Value = scheme.AWk0OhthB2A();
			eWjyupMUkrJ(RbMy64Ekm6a, scheme.Frm0OQ6x6bK());
			eWjyupMUkrJ(Nv1y6e7ifAr, scheme.Auq0O9DxgPM());
			bY8y6isuiTK.Value = scheme.S5h0OsmKFmK();
			nBoyuZ7xqqW(BVRy6nee5oW, scheme.C7l0O1VQO0m());
			nBoyuZ7xqqW(XlTy6a9Mh1L, scheme.RfH0Dbx724b());
			nBoyuZ7xqqW(OKyy63EFWF5, scheme.HE20DHMpCw0());
			nBoyuZ7xqqW(Ap7y6VNACXb, scheme.IRi0DuO4fxS());
			nBoyuZ7xqqW(OTYy6l1w71N, scheme.Ms20DGbfASp());
		}
	}

	private static void eWjyupMUkrJ(ComboBox P_0, string P_1)
	{
		int num = 0;
		while (true)
		{
			if (num >= P_0.Items.Count)
			{
				return;
			}
			if (!string.Equals(P_0.Items[num] as string, P_1, StringComparison.Ordinal))
			{
				num++;
				continue;
			}
			break;
		}
		P_0.SelectedIndex = num;
	}

	private void rvCyus58AWB()
	{
		CallbackScope233_0 P_ = new CallbackScope233_0
		{
			Y4P0DkB5WvQ = Group("培养目标", 680, 270, _intimacyGroups)
		};
		EHnyuRwo8tM(P_.Y4P0DkB5WvQ, "目标关系:", 8, 24, 60);
		c3Gy6F0xcIS.Left = 72;
		c3Gy6F0xcIS.Top = 21;
		c3Gy6F0xcIS.Width = 190;
		c3Gy6F0xcIS.DropDownStyle = ComboBoxStyle.DropDownList;
		c3Gy6F0xcIS.Font = zsZyPfAA1uh();
		ComboBox.ObjectCollection items = c3Gy6F0xcIS.Items;
		object[] array = new string[5] { "亲密 (精力+10,防御+10)", "不弃 (精力+10,魔抗+10)", "形影 (精力+10,攻击+10)", "灵犀 (精力+10,魔攻+10)", "友好 (无增益)" };
		object[] items2 = array;
		items.AddRange(items2);
		c3Gy6F0xcIS.SelectedIndex = 0;
		P_.Y4P0DkB5WvQ.Controls.Add(c3Gy6F0xcIS);
		ealy67KsI4e.Text = "自动推荐";
		ealy67KsI4e.Left = 8;
		ealy67KsI4e.Top = 50;
		ealy67KsI4e.Width = 82;
		ealy67KsI4e.Font = WRhyGbKoUR8();
		P_.Y4P0DkB5WvQ.Controls.Add(ealy67KsI4e);
		MYqyKak9tMY(BVRy6nee5oW, "攻击:", 1, 49, 0, ref P_);
		MYqyKak9tMY(XlTy6a9Mh1L, "魔攻:", 2, 49, 0, ref P_);
		MYqyKak9tMY(OKyy63EFWF5, "精力:", 0, 77, 2, ref P_);
		MYqyKak9tMY(Ap7y6VNACXb, "防御:", 1, 77, 2, ref P_);
		MYqyKak9tMY(OTYy6l1w71N, "魔抗:", 2, 77, 1, ref P_);
		ealy67KsI4e.Checked = true;
	}

	private void jQTyuTvFdyH()
	{
		GroupBox groupBox = Group("背包宠物", 176, 180, vZbyoMDIKkY);
		EHnyuRwo8tM(groupBox, "宠物:", 8, 24, 36);
		vXwy6CKXD21.Left = 44;
		vXwy6CKXD21.Top = 21;
		vXwy6CKXD21.Width = 128;
		vXwy6CKXD21.Height = 23;
		vXwy6CKXD21.DropDownStyle = ComboBoxStyle.DropDownList;
		vXwy6CKXD21.Font = zsZyPfAA1uh();
		vXwy6CKXD21.SelectionChangeCommitted += delegate
		{
			mHOy6wEDJ8m?.Invoke();
		};
		groupBox.Controls.Add(vXwy6CKXD21);
		EHnyuRwo8tM(groupBox, "道具:", 8, 52, 36);
		Jh2y6hUPASn.Left = 44;
		Jh2y6hUPASn.Top = 49;
		Jh2y6hUPASn.Width = 128;
		Jh2y6hUPASn.Height = 23;
		Jh2y6hUPASn.DropDownStyle = ComboBoxStyle.DropDownList;
		Jh2y6hUPASn.Font = zsZyPfAA1uh();
		ComboBox.ObjectCollection items = Jh2y6hUPASn.Items;
		object[] array = new string[4] { "开心豆", "果儿糖", "黄金果儿糖", "蜂王蜜" };
		object[] items2 = array;
		items.AddRange(items2);
		Jh2y6hUPASn.SelectedIndex = 0;
		groupBox.Controls.Add(Jh2y6hUPASn);
		laXy6paRixH.Text = "开始改造";
		laXy6paRixH.Left = 6;
		laXy6paRixH.Top = 82;
		laXy6paRixH.Width = 54;
		laXy6paRixH.Height = 26;
		laXy6paRixH.FlatStyle = FlatStyle.System;
		laXy6paRixH.Font = zsZyPfAA1uh();
		laXy6paRixH.Click += delegate
		{
			GX3y6UNcYrH?.Invoke();
		};
		groupBox.Controls.Add(laXy6paRixH);
		dihy6sbMqfv.Text = "停止改造";
		dihy6sbMqfv.Left = 63;
		dihy6sbMqfv.Top = 82;
		dihy6sbMqfv.Width = 54;
		dihy6sbMqfv.Height = 26;
		dihy6sbMqfv.FlatStyle = FlatStyle.System;
		dihy6sbMqfv.Font = zsZyPfAA1uh();
		dihy6sbMqfv.Enabled = false;
		dihy6sbMqfv.Click += delegate
		{
			GkVy6tGlMIp?.Invoke();
		};
		groupBox.Controls.Add(dihy6sbMqfv);
		Button button = new Button
		{
			Text = "获取背包",
			Left = 120,
			Top = 82,
			Width = 54,
			Height = 26,
			FlatStyle = FlatStyle.System,
			Font = zsZyPfAA1uh()
		};
		button.Click += delegate
		{
			FpVy6mAbdBV?.Invoke();
		};
		groupBox.Controls.Add(button);
		GroupBox groupBox2 = Group("执行设置", 362, 120, vZbyoMDIKkY);
		EHnyuRwo8tM(groupBox2, "上限次数:", 8, 20, 70);
		Qfay6X0p9UL.Left = 8;
		Qfay6X0p9UL.Top = 38;
		Qfay6X0p9UL.Width = 90;
		Qfay6X0p9UL.Height = 23;
		Qfay6X0p9UL.Minimum = 1m;
		Qfay6X0p9UL.Maximum = 9999m;
		Qfay6X0p9UL.Value = 999m;
		Qfay6X0p9UL.Font = zsZyPfAA1uh();
		groupBox2.Controls.Add(Qfay6X0p9UL);
		EHnyuRwo8tM(groupBox2, "冷却时间:", 8, 66, 70);
		O86y6RnFtcA.Left = 8;
		O86y6RnFtcA.Top = 84;
		O86y6RnFtcA.Width = 90;
		O86y6RnFtcA.Height = 23;
		O86y6RnFtcA.Minimum = 100m;
		O86y6RnFtcA.Maximum = 99999m;
		O86y6RnFtcA.Value = 1000m;
		O86y6RnFtcA.Font = zsZyPfAA1uh();
		groupBox2.Controls.Add(O86y6RnFtcA);
		EHnyuRwo8tM(groupBox2, "ms", 98, 87, 21);
		GroupBox groupBox3 = Group("目标范围", 488, 330, vZbyoMDIKkY);
		string[] array2 = new string[6] { "攻击", "防御", "魔攻", "魔抗", "速度", "精力" };
		for (int num = 0; num < array2.Length; num++)
		{
			int num2 = num % 2;
			int num3 = num / 2;
			int num4 = 8 + num2 * 162;
			int num5 = 20 + num3 * 30;
			EHnyuRwo8tM(groupBox3, array2[num] + ":", num4, num5, 38);
			DLUy6QZ5n3o[num] = new NumericUpDown
			{
				Left = num4 + 40,
				Top = num5 - 3,
				Width = 44,
				Height = 23,
				Minimum = 0m,
				Maximum = 31m,
				Value = 10m,
				Font = zsZyPfAA1uh()
			};
			groupBox3.Controls.Add(DLUy6QZ5n3o[num]);
			EHnyuRwo8tM(groupBox3, "~", num4 + 86, num5, 10);
			WMWy6NpdjIs[num] = new NumericUpDown
			{
				Left = num4 + 100,
				Top = num5 - 3,
				Width = 44,
				Height = 23,
				Minimum = 0m,
				Maximum = 31m,
				Value = 31m,
				Font = zsZyPfAA1uh()
			};
			groupBox3.Controls.Add(WMWy6NpdjIs[num]);
		}
		GroupBox p_ = Group("当前天赋", 824, 125, vZbyoMDIKkY);
		for (int num6 = 0; num6 < e0Ry6kkiZ6e.Length; num6++)
		{
			int num7 = num6 % 2;
			int num8 = num6 / 2;
			int num9 = 7 + num7 * 58;
			int p_2 = 20 + num8 * 30;
			EHnyuRwo8tM(p_, e0Ry6kkiZ6e[num6], num9, p_2, 30).TextAlign = ContentAlignment.MiddleLeft;
			Jp6y62SeFTl[num6] = EHnyuRwo8tM(p_, "--", num9 + 30, p_2, 24);
			Jp6y62SeFTl[num6].TextAlign = ContentAlignment.MiddleRight;
		}
	}

	public void y5AyuAj9NrU(IReadOnlyList<ushort> P_0)
	{
		for (int i = 0; i < Jp6y62SeFTl.Length; i++)
		{
			if (Jp6y62SeFTl[i] != null)
			{
				int num = zj1y697Cgxk[i];
				Jp6y62SeFTl[i].Text = ((num < P_0.Count) ? P_0[num].ToString() : "--");
			}
		}
	}

	public void dJuyu1Rl6QI(bool P_0, bool P_1 = false)
	{
		laXy6paRixH.Enabled = !P_0;
		dihy6sbMqfv.Enabled = P_0 && !P_1;
		vXwy6CKXD21.Enabled = !P_0;
	}

	private void E57yufRAIqp()
	{
		GroupBox groupBox = Group("当前努力", 176, 310, m7iyoSqmq3l);
		AeGy6TGblZG.SetBounds(8, 22, 146, 23);
		AeGy6TGblZG.DropDownStyle = ComboBoxStyle.DropDownList;
		AeGy6TGblZG.DisplayMember = "SlotLabel";
		AeGy6TGblZG.Font = zsZyPfAA1uh();
		AeGy6TGblZG.SelectedIndexChanged += delegate
		{
			if (!i4Fyo03qcqw)
			{
				xxnyoGLZ5yT?.Invoke();
			}
		};
		groupBox.Controls.Add(AeGy6TGblZG);
		BoNy6Ary0jS.Text = "分配";
		BoNy6Ary0jS.SetBounds(240, 21, 62, 24);
		BoNy6Ary0jS.FlatStyle = FlatStyle.System;
		BoNy6Ary0jS.Font = zsZyPfAA1uh();
		groupBox.Controls.Add(BoNy6Ary0jS);
		BoNy6Ary0jS.Click += delegate
		{
			SGdyo6weumG?.Invoke();
		};
		WXKy61RrXW4.Text = "刷新背包";
		WXKy61RrXW4.SetBounds(160, 21, 74, 24);
		WXKy61RrXW4.FlatStyle = FlatStyle.System;
		WXKy61RrXW4.Font = zsZyPfAA1uh();
		WXKy61RrXW4.Click += delegate
		{
			uIRyoPwO5ed?.Invoke();
		};
		groupBox.Controls.Add(WXKy61RrXW4);
		string[] array = new string[6] { "精力", "攻击", "防御", "魔攻", "魔抗", "速度" };
		int[] array2 = new int[6] { 5, 0, 1, 2, 3, 4 };
		GroupBox p_ = Group("目标数值", 492, 250, m7iyoSqmq3l);
		for (int num = 0; num < array.Length; num++)
		{
			int num2 = array2[num];
			int num3 = 8 + num % 3 * 100;
			int num4 = 52 + num / 3 * 25;
			EHnyuRwo8tM(groupBox, array[num] + ":", num3, num4);
			TextBox textBox = new TextBox
			{
				Text = "--",
				Font = zsZyPfAA1uh(),
				ReadOnly = true,
				TabStop = false,
				TextAlign = HorizontalAlignment.Center,
				BorderStyle = BorderStyle.FixedSingle
			};
			textBox.SetBounds(num3 + 46, num4 - 3, 38, 21);
			groupBox.Controls.Add(textBox);
			G7Ay6fsX5Ye[num2] = textBox;
			int num5 = 8 + num % 2 * 120;
			int num6 = 20 + num / 2 * 30;
			EHnyuRwo8tM(p_, array[num] + ":", num5, num6, 36);
			NumericUpDown numericUpDown = jRYyuQQvMlS(p_, num5 + 38, num6 - 3, 58, 255);
			numericUpDown.ValueChanged += delegate
			{
				R9ayKgUFbHN();
			};
			PcBy6zPSVZW[num2] = numericUpDown;
		}
		AZkyob2CoWp = EHnyuRwo8tM(groupBox, "请先刷新背包", 8, 102, 292);
		R9ayKgUFbHN();
	}

	public void LfiyuzPh4Fd(TeamPet? P_0, bool P_1 = true)
	{
		CallbackScope238_0 CS_0024_003C_003E8__locals6 = new CallbackScope238_0();
		CS_0024_003C_003E8__locals6.pvk0DsKhoMl = qMsyoyF2jc7;
		qMsyoyF2jc7 = (((object)P_0 != null && P_0.Efforts.Count == 6) ? P_0 : null);
		bool flag;
		if ((object)CS_0024_003C_003E8__locals6.pvk0DsKhoMl != null && CS_0024_003C_003E8__locals6.pvk0DsKhoMl.CatchTime != 0)
		{
			TeamPet teamPet = qMsyoyF2jc7;
			if ((object)teamPet != null && CS_0024_003C_003E8__locals6.pvk0DsKhoMl.CatchTime == teamPet.CatchTime)
			{
				flag = CS_0024_003C_003E8__locals6.pvk0DsKhoMl.Species == teamPet.Species;
				goto IL_00bd;
			}
		}
		flag = false;
		goto IL_00bd;
		IL_00bd:
		bool flag2 = P_1 && flag && PcBy6zPSVZW.Where((NumericUpDown input, int i) => input.Value != (decimal)CS_0024_003C_003E8__locals6.pvk0DsKhoMl.Efforts[i]).Any();
		VvOyoHOlOvD = true;
		try
		{
			for (int num = 0; num < PcBy6zPSVZW.Length; num++)
			{
				byte? b = qMsyoyF2jc7?.Efforts[num];
				G7Ay6fsX5Ye[num].Text = b?.ToString() ?? "--";
				if (!flag2)
				{
					PcBy6zPSVZW[num].Value = b.GetValueOrDefault();
				}
			}
		}
		finally
		{
			VvOyoHOlOvD = false;
		}
		R9ayKgUFbHN();
	}

	public void RhjyKbxRESp(bool P_0)
	{
		SSEyogsK8q9 = P_0;
		R9ayKgUFbHN();
	}

	public void J0EyKyxU0GP(string P_0, bool P_1 = false)
	{
		if (!(S4MyouqNekl == P_0) || mgmyoE7uyXY != P_1)
		{
			S4MyouqNekl = P_0;
			mgmyoE7uyXY = P_1;
			R9ayKgUFbHN();
		}
	}

	private void R9ayKgUFbHN()
	{
		if (VvOyoHOlOvD || AZkyob2CoWp == null)
		{
			return;
		}
		bool flag = SSEyogsK8q9 || mgmyoE7uyXY;
		WXKy61RrXW4.Enabled = !flag;
		AeGy6TGblZG.Enabled = !flag && AeGy6TGblZG.Items.Count > 0;
		NumericUpDown[] pcBy6zPSVZW = PcBy6zPSVZW;
		for (int i = 0; i < pcBy6zPSVZW.Length; i++)
		{
			pcBy6zPSVZW[i].Enabled = !flag && (qMsyoyF2jc7?.EffortAvailable).HasValue;
		}
		BoNy6Ary0jS.Enabled = false;
		if (!SSEyogsK8q9)
		{
			if (!mgmyoE7uyXY)
			{
				ushort? num = qMsyoyF2jc7?.EffortAvailable;
				ushort? num2 = num;
				if (num2.HasValue)
				{
					ushort valueOrDefault = num2.GetValueOrDefault();
					int[] array = XdvyP9kJ4OH();
					EffortPlan plan;
					string text = EffortAllocationPlanner.s6Ny14UooON(qMsyoyF2jc7, array, out plan);
					BoNy6Ary0jS.Enabled = (object)plan != null;
					AZkyob2CoWp.Text = (array.SequenceEqual(((IEnumerable<byte>)qMsyoyF2jc7.Efforts).Select((Func<byte, int>)((byte value) => value))) ? $"已分配 {array.Sum()}/{510} 点 · 剩余 {valueOrDefault} 点" : (((object)plan == null) ? text : (plan.qf3y1KNCPbF() ? $"重分 · 遗忘果实 1 个 · 损失 {plan.ERmy16bOBg6()} 点 · 属性果实 {plan.BZvy1rxar8C().Sum((EffortFruit f) => f.v6UyA92E76P())} 个" : $"剩余 {valueOrDefault} 点 · 分配 {plan.gtPy1SyTVdi().Sum()} 点 · 属性果实 {plan.BZvy1rxar8C().Sum((EffortFruit f) => f.v6UyA92E76P())} 个")));
					return;
				}
			}
			AZkyob2CoWp.Text = S4MyouqNekl;
		}
		else
		{
			AZkyob2CoWp.Text = "正在与服务端核对努力值…";
		}
	}

	private void cnUyKHGxCBu()
	{
		GroupBox groupBox = Group("阵容选择", 92, 290, FsEyo5wsImJ);
		EHnyuRwo8tM(groupBox, "方案:", 8, 24, 40);
		L5qyoLjE1EG.Left = 48;
		L5qyoLjE1EG.Top = 21;
		L5qyoLjE1EG.Width = 150;
		L5qyoLjE1EG.Height = 23;
		L5qyoLjE1EG.DropDownStyle = ComboBoxStyle.DropDownList;
		L5qyoLjE1EG.Font = zsZyPfAA1uh();
		L5qyoLjE1EG.SelectedIndexChanged += delegate
		{
			string text = kgMyPsb4ira;
			if (text != null)
			{
				UFdyo8P3Oj1.Text = text;
				zBtyo7yJ9h0?.Invoke(text);
			}
			QQbyKElTnr9();
		};
		groupBox.Controls.Add(L5qyoLjE1EG);
		uDdyK0o28Et(groupBox, "确认带宠", 204, 20, delegate
		{
			string text = kgMyPsb4ira;
			if (text != null)
			{
				C0NyoniwXEV?.Invoke(text);
			}
		}, 76, P_6: true);
		EHnyuRwo8tM(groupBox, "名称:", 8, 52, 40);
		UFdyo8P3Oj1.Left = 48;
		UFdyo8P3Oj1.Top = 49;
		UFdyo8P3Oj1.Width = 150;
		UFdyo8P3Oj1.Height = 23;
		UFdyo8P3Oj1.Font = zsZyPfAA1uh();
		groupBox.Controls.Add(UFdyo8P3Oj1);
		uDdyK0o28Et(groupBox, "重新命名", 204, 48, delegate
		{
			string text = kgMyPsb4ira;
			if (text != null)
			{
				nb5yo3sEIkl?.Invoke(text, UFdyo8P3Oj1.Text);
			}
		}, 76, P_6: true);
		EHnyuRwo8tM(groupBox, "选项:", 8, 82, 40);
		fwEyoOyJiPN.Text = "记录装备";
		fwEyoOyJiPN.Left = 48;
		fwEyoOyJiPN.Top = 80;
		fwEyoOyJiPN.Width = 76;
		fwEyoOyJiPN.Font = WRhyGbKoUR8();
		t9nyo4ePsKr.SetToolTip(fwEyoOyJiPN, "勾上再点「储存方案」：同时记下每只宠物穿的装备；以后「确认带宠」带完会自动穿好");
		fwEyoOyJiPN.CheckedChanged += delegate
		{
			NdVyovFRggu?.Invoke(fwEyoOyJiPN.Checked);
		};
		groupBox.Controls.Add(fwEyoOyJiPN);
		uDdyK0o28Et(groupBox, "储存方案", 126, 76, delegate
		{
			L1iyoaDeMUe?.Invoke(UFdyo8P3Oj1.Text);
		});
		uDdyK0o28Et(groupBox, "删除方案", 204, 76, delegate
		{
			string text = kgMyPsb4ira;
			if (text != null)
			{
				eShyoVTeLEr?.Invoke(text);
			}
		}, 76, P_6: true);
		GroupBox groupBox2 = Group("阵容预览", 388, 300, FsEyo5wsImJ);
		EHnyuRwo8tM(groupBox2, "当前\n阵容", 6, 26, 32).Height = 34;
		EHnyuRwo8tM(groupBox2, "方案\n预览", 6, 74, 32).Height = 34;
		OFKyoDHRXZL = new ReorderableLineupControl
		{
			Left = 40,
			Top = 17,
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 7f)
		};
		OFKyoDHRXZL.kifyYUayy82 += delegate(int[] P_0)
		{
			d5Byoqc836c?.Invoke(P_0);
		};
		groupBox2.Controls.Add(OFKyoDHRXZL);
		for (int num = 0; num < 6; num++)
		{
			raRyoJN7DZP[num] = ng5yKuAKpFf(groupBox2, 40 + num * 43, 66);
		}
		GroupBox p_ = Group("阵容操作", 694, 200, FsEyo5wsImJ);
		uDdyK0o28Et(p_, "一键入库", 8, 22, delegate
		{
			dNVyolg2xa9?.Invoke();
		}, 88);
		uDdyK0o28Et(p_, "刷新背包", 102, 22, delegate
		{
			dkWyoIIJZav?.Invoke();
		}, 88);
		uDdyK0o28Et(p_, "装备管理", 8, 54, delegate
		{
			acByoWMLaCT?.Invoke();
		}, 182);
		foreach (GroupBox item in FsEyo5wsImJ)
		{
			item.Visible = false;
		}
		QQbyKElTnr9();
	}

	private void uDdyK0o28Et(Control P_0, string P_1, int P_2, int P_3, Action P_4, int P_5 = 76, bool P_6 = false)
	{
		CallbackScope243_0 CS_0024_003C_003E8__locals2 = new CallbackScope243_0();
		CS_0024_003C_003E8__locals2.AIv0DAnQNi8 = P_4;
		Button button = new Button
		{
			Text = P_1,
			Left = P_2,
			Top = P_3,
			Width = P_5,
			Height = 25,
			FlatStyle = FlatStyle.System,
			Font = zsZyPfAA1uh()
		};
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals2.AIv0DAnQNi8();
		};
		P_0.Controls.Add(button);
		U3vyodkxsGR.Add(button);
		if (P_6)
		{
			K3nyoYbGkHs.Add(button);
		}
	}

	private void QQbyKElTnr9()
	{
		bool flag = kgMyPsb4ira != null;
		foreach (Button item in U3vyodkxsGR)
		{
			item.Enabled = !hfRyoeEhyrV && (!K3nyoYbGkHs.Contains(item) || flag);
		}
		L5qyoLjE1EG.Enabled = !hfRyoeEhyrV;
	}

	private static Label ng5yKuAKpFf(Control P_0, int P_1, int P_2)
	{
		Label label = new Label
		{
			Left = P_1,
			Top = P_2,
			Width = 40,
			Height = 40,
			BorderStyle = BorderStyle.FixedSingle,
			TextAlign = ContentAlignment.MiddleCenter,
			ImageAlign = ContentAlignment.MiddleCenter,
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 7f),
			BackColor = Color.White,
			ForeColor = Color.FromArgb(51, 51, 51),
			AutoEllipsis = true
		};
		P_0.Controls.Add(label);
		return label;
	}

	internal static Image? B28yKKNitLR(string? P_0, int P_1)
	{
		if (!string.IsNullOrEmpty(P_0) && P_1 > 4)
		{
			if (!BCGyoULVwbh.TryGetValue((P_0, P_1), out var value))
			{
				try
				{
					using MemoryStream stream = new MemoryStream(File.ReadAllBytes(P_0));
					using Image image = Image.FromStream(stream);
					Bitmap bitmap = new Bitmap(P_1, P_1);
					using (Graphics graphics = Graphics.FromImage(bitmap))
					{
						graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
						graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
						graphics.DrawImage(image, new Rectangle(0, 0, P_1, P_1));
					}
					BCGyoULVwbh[(P_0, P_1)] = bitmap;
					return bitmap;
				}
				catch
				{
					return null;
				}
			}
			return value;
		}
		return null;
	}

	public void ACcyKPr7cPW(IReadOnlyList<string> P_0, string? select = null)
	{
		string text = select ?? kgMyPsb4ira;
		L5qyoLjE1EG.Items.Clear();
		foreach (string item in P_0)
		{
			L5qyoLjE1EG.Items.Add(item);
		}
		int num = ((text != null) ? L5qyoLjE1EG.Items.IndexOf(text) : (-1));
		L5qyoLjE1EG.SelectedIndex = num;
		if (num < 0)
		{
			UFdyo8P3Oj1.Text = "";
			mpoyKMYIl95(Array.Empty<(string, string)>());
		}
		QQbyKElTnr9();
	}

	public bool nW5yKGT9YUd(IReadOnlyList<(string, string?)> pets)
	{
		return OFKyoDHRXZL.wisyY7uJ0Og(pets.Select<(string, string), (string, Image)>(((string, string) P_0) => (P_0.Item1, B28yKKNitLR(P_0.Item2, AdXyGguFkew()))).ToList());
	}

	[SpecialName]
	private int AdXyGguFkew()
	{
		return (int)Math.Round(38f * Iuty6ohMiEq);
	}

	public void GSuyK6oW8WD()
	{
		OFKyoDHRXZL.JbjyYnO5Ti1();
	}

	public void xMVyKobUyy7(string P_0, string? icon)
	{
		OFKyoDHRXZL.g5XyYa18sLn(P_0, B28yKKNitLR(icon, AdXyGguFkew()));
	}

	public void mpoyKMYIl95(IReadOnlyList<(string, string?)> pets)
	{
		l4ZyKSCJRkw(raRyoJN7DZP, pets);
	}

	private void l4ZyKSCJRkw(Label[] P_0, IReadOnlyList<(string, string?)> pets)
	{
		for (int i = 0; i < P_0.Length; i++)
		{
			Label label = P_0[i];
			if (label != null)
			{
				string text;
				string p_;
				if (i < pets.Count)
				{
					(text, p_) = pets[i];
				}
				else
				{
					text = "";
					p_ = null;
				}
				Image image = (label.Image = B28yKKNitLR(p_, Math.Min(label.ClientSize.Width, label.ClientSize.Height) - 2));
				label.Text = ((image == null) ? text : "");
				t9nyo4ePsKr.SetToolTip(label, text);
			}
		}
	}

	public void dChyKxQ4rfF(bool P_0)
	{
		hfRyoeEhyrV = P_0;
		OFKyoDHRXZL.LBSyYvEcYxa(P_0);
		QQbyKElTnr9();
	}

	public void t3fyKcMnhYf(float P_0)
	{
		Iuty6ohMiEq = UiScaleManager.UMdyFOqwu84(P_0);
		UiScaleManager.mX9yFJiLYjF(this, Iuty6ohMiEq);
		dRdyKrZFHGp();
		Invalidate();
	}

	private void dRdyKrZFHGp()
	{
		Control parent = _autoBuyCheckBox.Parent;
		if (parent != null)
		{
			int num = Math.Max(2, (int)Math.Round(5f * Iuty6ohMiEq));
			int top = Math.Max(_intimacyPetSelector.Bottom, _refreshIntimacyPetsButton.Bottom) + num;
			_autoForgetCheckBox.Top = top;
			_autoBuyCheckBox.Top = top;
			int num2 = Math.Max(_autoForgetCheckBox.Bottom, _autoBuyCheckBox.Bottom) + num;
			Button[] array = new Button[3] { _startIntimacyButton, _stopIntimacyButton, _forgetIntimacyButton };
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Top = num2;
			}
			int num3 = num2 + _startIntimacyButton.Height + Math.Max(2, (int)Math.Round(6f * Iuty6ohMiEq));
			if (parent.Height < num3)
			{
				parent.Height = num3;
			}
		}
	}

	public void t5NyK5kn0tt(int P_0)
	{
		vheyuhXhxUp(P_0);
	}

	public void lGvyKLeSN8Z(IEnumerable<string> P_0)
	{
		fHvyK8mboAo(P_0.Select((string n) => new PetOption(0, n)));
	}

	public void fHvyK8mboAo(IEnumerable<PetOption> P_0)
	{
		PetOption[] array = P_0.ToArray();
		if (!aqRy6W7YmEk.SequenceEqual(array))
		{
			aqRy6W7YmEk.Clear();
			aqRy6W7YmEk.AddRange(array);
			ILnyKOkQRgs(_intimacyPetSelector, array, P_2: true);
			ILnyKOkQRgs(vXwy6CKXD21, array);
			i4Fyo03qcqw = true;
			try
			{
				ILnyKOkQRgs(AeGy6TGblZG, array, P_2: true);
			}
			finally
			{
				i4Fyo03qcqw = false;
			}
			if (array.Length == 0)
			{
				LfiyuzPh4Fd(null);
			}
		}
	}

	private static void ILnyKOkQRgs(ComboBox P_0, PetOption[] P_1, bool P_2 = false)
	{
		CallbackScope262_0 CS_0024_003C_003E8__locals9 = new CallbackScope262_0();
		CS_0024_003C_003E8__locals9.q8m0DztDxMa = P_0.SelectedItem as PetOption;
		P_0.BeginUpdate();
		try
		{
			P_0.Items.Clear();
			P_0.Items.AddRange(P_1);
			if (P_1.Length == 0)
			{
				return;
			}
			int num = Array.IndexOf(P_1, CS_0024_003C_003E8__locals9.q8m0DztDxMa);
			if (num < 0 && P_2 && (object)CS_0024_003C_003E8__locals9.q8m0DztDxMa != null && CS_0024_003C_003E8__locals9.q8m0DztDxMa.CatchTime != 0)
			{
				num = Array.FindIndex(P_1, (PetOption p) => p.Id == CS_0024_003C_003E8__locals9.q8m0DztDxMa.Id && p.CatchTime == CS_0024_003C_003E8__locals9.q8m0DztDxMa.CatchTime);
			}
			if (num < 0 && (object)CS_0024_003C_003E8__locals9.q8m0DztDxMa != null && (!P_2 || CS_0024_003C_003E8__locals9.q8m0DztDxMa.CatchTime == 0))
			{
				num = Array.FindIndex(P_1, (PetOption p) => p.Id == CS_0024_003C_003E8__locals9.q8m0DztDxMa.Id);
			}
			P_0.SelectedIndex = Math.Max(0, num);
		}
		finally
		{
			P_0.EndUpdate();
		}
	}

	public void SetIntimacyRunning(bool running)
	{
		_intimacyPetSelector.Enabled = !running;
		_refreshIntimacyPetsButton.Enabled = !running;
		_autoBuyCheckBox.Enabled = !running;
		_autoForgetCheckBox.Enabled = !running;
		_forgetIntimacyButton.Enabled = !running;
		foreach (var group in _intimacyGroups.Skip(1))
			group.Enabled = !running;
		_startIntimacyButton.Enabled = !running;
		_stopIntimacyButton.Enabled = running;
	}

	static TeamManagementPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		KNNy6IUO9G8 = new string[3] { "0", "10", "20" };
		zj1y697Cgxk = new int[6] { 5, 0, 2, 1, 3, 4 };
		e0Ry6kkiZ6e = new string[6] { "精力", "攻击", "魔攻", "防御", "魔抗", "速度" };
		WrTyoBmlohp = new string[3] { "亲密培养", "天赋改造", "努力分配" };
		BCGyoULVwbh = new Dictionary<(string, int), Image>();
	}

	[CompilerGenerated]
	private void ArZyKJPai5Y(object? _, EventArgs P_1)
	{
		kH4yojGpYTI.Dispose();
	}

	[CompilerGenerated]
	private void afgyKdt51Du(object? _, EventArgs P_1)
	{
		sOdyuCbxjaj(P_0: false);
	}

	[CompilerGenerated]
	private void r27yKYpD5SE(object? _, EventArgs P_1)
	{
		sOdyuCbxjaj(P_0: true);
	}

	[CompilerGenerated]
	private void uCQyK4qRvTo(Button? b, bool P_1, string P_2)
	{
		if (b != null)
		{
			b.Text = (P_1 ? "★ " : "☆ ") + P_2;
			b.BackColor = (P_1 ? Color.White : Color.FromArgb(236, 236, 236));
			b.ForeColor = (P_1 ? Color.FromArgb(26, 26, 26) : Color.FromArgb(102, 102, 102));
			b.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f, P_1 ? FontStyle.Bold : FontStyle.Regular);
			if (Math.Abs(Iuty6ohMiEq - 1f) >= 0.001f)
			{
				b.Font = new Font(b.Font.FontFamily, b.Font.Size * Iuty6ohMiEq, b.Font.Style, b.Font.Unit);
			}
		}
	}

	[CompilerGenerated]
	private void eCGyKeuF4Zh(object? _, EventArgs P_1)
	{
		wrSy6vYpmrT?.Invoke();
	}

	[CompilerGenerated]
	private void QrpyKig0ZF8(object? _, EventArgs P_1)
	{
		IntimacyForgetRequested?.Invoke();
	}

	[CompilerGenerated]
	private void NUZyKF6RcL8(object? _, EventArgs P_1)
	{
		IntimacyTrainingRequested?.Invoke();
	}

	[CompilerGenerated]
	private void WPpyK71sVWw(object? _, EventArgs P_1)
	{
		IntimacyStopRequested?.Invoke();
	}

	[CompilerGenerated]
	private bool L7lyKn7Vdbf(SpiritTrainItem P_0)
	{
		if (P_0.Type == 0)
		{
			return P_0.Index == Kaiy68aEGX5.SelectedIndex;
		}
		return false;
	}

	[CompilerGenerated]
	internal static void MYqyKak9tMY(ComboBox P_0, string P_1, int P_2, int P_3, int P_4, ref CallbackScope233_0 P_5)
	{
		int num = 8 + P_2 * 86;
		EHnyuRwo8tM(P_5.Y4P0DkB5WvQ, P_1, num, P_3 + 3, 34);
		P_0.SetBounds(num + 34, P_3, 48, 23);
		P_0.DropDownStyle = ComboBoxStyle.DropDownList;
		P_0.Font = zsZyPfAA1uh();
		ComboBox.ObjectCollection items = P_0.Items;
		object[] kNNy6IUO9G = KNNy6IUO9G8;
		object[] items2 = kNNy6IUO9G;
		items.AddRange(items2);
		P_0.SelectedIndex = P_4;
		P_5.Y4P0DkB5WvQ.Controls.Add(P_0);
	}

	[CompilerGenerated]
	private void KFtyK3ufkL0(object? _, EventArgs P_1)
	{
		mHOy6wEDJ8m?.Invoke();
	}

	[CompilerGenerated]
	private void L9myKVMEDHG(object? _, EventArgs P_1)
	{
		GX3y6UNcYrH?.Invoke();
	}

	[CompilerGenerated]
	private void oGIyKlBlUAU(object? _, EventArgs P_1)
	{
		GkVy6tGlMIp?.Invoke();
	}

	[CompilerGenerated]
	private void QkhyKIcg9qv(object? _, EventArgs P_1)
	{
		FpVy6mAbdBV?.Invoke();
	}

	[CompilerGenerated]
	private void oIXyKWfvftn(object? _, EventArgs P_1)
	{
		if (!i4Fyo03qcqw)
		{
			xxnyoGLZ5yT?.Invoke();
		}
	}

	[CompilerGenerated]
	private void Vp7yKqU3Im6(object? _, EventArgs P_1)
	{
		SGdyo6weumG?.Invoke();
	}

	[CompilerGenerated]
	private void fPtyKvL3VOa(object? _, EventArgs P_1)
	{
		uIRyoPwO5ed?.Invoke();
	}

	[CompilerGenerated]
	private void wdXyKBGMZyv(object? _, EventArgs P_1)
	{
		R9ayKgUFbHN();
	}

	[CompilerGenerated]
	private void EZlyKjIFRmq(object? _, EventArgs P_1)
	{
		string text = kgMyPsb4ira;
		if (text != null)
		{
			UFdyo8P3Oj1.Text = text;
			zBtyo7yJ9h0?.Invoke(text);
		}
		QQbyKElTnr9();
	}

	[CompilerGenerated]
	private void IYdyKZHUmAN()
	{
		string text = kgMyPsb4ira;
		if (text != null)
		{
			C0NyoniwXEV?.Invoke(text);
		}
	}

	[CompilerGenerated]
	private void RaPyKUH7XYI()
	{
		string text = kgMyPsb4ira;
		if (text != null)
		{
			nb5yo3sEIkl?.Invoke(text, UFdyo8P3Oj1.Text);
		}
	}

	[CompilerGenerated]
	private void f6VyKmp1wUp(object? _, EventArgs P_1)
	{
		NdVyovFRggu?.Invoke(fwEyoOyJiPN.Checked);
	}

	[CompilerGenerated]
	private void B9OyKtpc1p6()
	{
		L1iyoaDeMUe?.Invoke(UFdyo8P3Oj1.Text);
	}

	[CompilerGenerated]
	private void Lt4yKwIP2LA()
	{
		string text = kgMyPsb4ira;
		if (text != null)
		{
			eShyoVTeLEr?.Invoke(text);
		}
	}

	[CompilerGenerated]
	private void CyJyKC6oTXl(int[] P_0)
	{
		d5Byoqc836c?.Invoke(P_0);
	}

	[CompilerGenerated]
	private void P5gyKhwlZQA()
	{
		dNVyolg2xa9?.Invoke();
	}

	[CompilerGenerated]
	private void UM4yKXItfXu()
	{
		dkWyoIIJZav?.Invoke();
	}

	[CompilerGenerated]
	private void VUIyKRRv4fQ()
	{
		acByoWMLaCT?.Invoke();
	}

	[CompilerGenerated]
	private (string, Image) QxVyKQ71njk((string, string) P_0)
	{
		return (P_0.Item1, B28yKKNitLR(P_0.Item2, AdXyGguFkew()));
	}
}
