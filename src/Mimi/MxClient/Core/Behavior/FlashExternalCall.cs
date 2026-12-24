using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class FlashExternalCall
{
	public sealed class Invocation : IEquatable<Invocation>
	{

		[CompilerGenerated]
		private Type PBPK6Y9cxDf
		{
			[CompilerGenerated]
			get
			{
				return typeof(Invocation);
			}
		}

		public string Method { get; init; }

		public int PaymentType { get; init; }

		public uint Account { get; init; }

		public string Mode { get; init; }

		public Invocation(string Method, int PaymentType = -1, uint Account = 0u, string Mode = "")
		{
			this.Method = Method;
			this.PaymentType = PaymentType;
			this.Account = Account;
			this.Mode = Mode;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Invocation");
			stringBuilder.Append(" { ");
			if (PMvK6JMBMYZ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PMvK6JMBMYZ(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Method = ");
			P_0.Append((object?)Method);
			P_0.Append(", PaymentType = ");
			P_0.Append(PaymentType.ToString());
			P_0.Append(", Account = ");
			P_0.Append(Account.ToString());
			P_0.Append(", Mode = ");
			P_0.Append((object?)Mode);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Invocation? left, Invocation? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Invocation? left, Invocation? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(PBPK6Y9cxDf) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Method)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.PaymentType)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Account)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Mode);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Invocation);
		}

		[CompilerGenerated]
		public bool Equals(Invocation? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && PBPK6Y9cxDf == other.PBPK6Y9cxDf && EqualityComparer<string>.Default.Equals(this.Method, other.Method) && EqualityComparer<int>.Default.Equals(this.PaymentType, other.PaymentType) && EqualityComparer<uint>.Default.Equals(this.Account, other.Account))
				{
					return EqualityComparer<string>.Default.Equals(this.Mode, other.Mode);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Invocation(Invocation original)
		{
			this.Method = original.Method;
			this.PaymentType = original.PaymentType;
			this.Account = original.Account;
			this.Mode = original.Mode;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Method, out int PaymentType, out uint Account, out string Mode)
		{
			Method = this.Method;
			PaymentType = this.PaymentType;
			Account = this.Account;
			Mode = this.Mode;
		}

		static Invocation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string PlatformMethod = "get_platfrom_src";

	public const string PlatformResult = "<number>2</number>";

	public const string NullResult = "<null/>";

	public const string OfficialRechargeUrl = "https://pay.qq.com/ipay/index.shtml?c=lkwg&aid=guangwang";

	public const string MatchPermission = "tianjiMatchPermissionV1";

	public const string LegacyCombatUi = "tianjiLegacyCombatUi48";

	public const string LegacyCombatUiFallback = "tianjiLegacyCombatUiFallback";

	public static bool TryParse(string? request, out Invocation? invocation)
	{
		invocation = null;
		if (request == null || request.Length < 1 || request.Length > 32768)
		{
			return false;
		}

		try
		{
			using XmlReader reader = XmlReader.Create(new StringReader(request), new XmlReaderSettings
			{
				DtdProcessing = DtdProcessing.Prohibit,
				XmlResolver = null,
				MaxCharactersInDocument = 32768L
			});
			XElement root = XElement.Load(reader);
			if (root.Name != "invoke" || root.Elements().Count() != 1)
			{
				return false;
			}
			XElement? arguments = root.Element("arguments");
			if (arguments == null)
			{
				return false;
			}
			string? method = (string?)root.Attribute("name");
			switch (method)
			{
			case PlatformMethod:
			case LegacyCombatUi:
			case LegacyCombatUiFallback:
				if (arguments.Elements().Any())
				{
					return false;
				}
				invocation = new Invocation(method);
				return true;

			case MatchPermission:
			{
				XElement[] values = arguments.Elements().ToArray();
				if (values.Length != 2 || values[0].Name != "string" || values[1].Name != "string"
					|| values.Any(value => value.HasElements))
				{
					return false;
				}
				string mode = values[1].Value;
				if (mode != "ladder" && mode != "peak" && mode != "element")
				{
					return false;
				}
				if (!uint.TryParse(values[0].Value, NumberStyles.None, CultureInfo.InvariantCulture, out uint account) || account == 0)
				{
					return false;
				}
				invocation = new Invocation(method, -1, account, mode);
				return true;
			}

			case "startPay":
			{
				if (arguments.Elements().Count() != 1)
				{
					return false;
				}
				XElement? payload = arguments.Element("string");
				if (payload == null || payload.HasElements)
				{
					return false;
				}
				using JsonDocument document = JsonDocument.Parse(payload.Value, new JsonDocumentOptions { MaxDepth = 12 });
				JsonElement value = document.RootElement;
				if (value.ValueKind != JsonValueKind.Object || !value.TryGetProperty("type", out JsonElement type)
					|| !type.TryGetInt32(out int paymentType) || paymentType < 0 || paymentType > 2)
				{
					return false;
				}
				invocation = new Invocation(method, paymentType);
				return true;
			}
			default:
				return false;
			}
		}
		catch (Exception ex) when (ex is XmlException or JsonException or InvalidOperationException or ArgumentException)
		{
			return false;
		}
	}

	static FlashExternalCall()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
