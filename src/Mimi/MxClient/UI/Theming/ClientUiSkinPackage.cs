using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;
using MxClient.Core;



namespace MxClient.UI.Theming;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
internal sealed class ClientUiSkinPackage : IEquatable<ClientUiSkinPackage>
{

	[CompilerGenerated]
	private Type at7yBrM23n6
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.UI.Theming.ClientUiSkinPackage).TypeHandle);
		}
	}

	public int SchemaVersion { get; init; }

	public string Kind { get; init; }

	public string ChromeStyle { get; init; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
	public string? D6tyB4DPJuS { get; init; }

	public ClientUiSkin? ClientUi { get; init; }

	public static bool KswyB6M8b1l(string P_0)
	{
		using JsonDocument jsonDocument = JsonDocument.Parse(P_0);
		JsonElement value = jsonDocument.RootElement;
		if (value.ValueKind == JsonValueKind.Object)
		{
			if (jsonDocument.RootElement.TryGetProperty("SchemaVersion", out value) || jsonDocument.RootElement.TryGetProperty("Kind", out value))
			{
				return true;
			}
			return jsonDocument.RootElement.TryGetProperty("ClientUi", out value);
		}
		return false;
	}

	public static bool XBsyBoug3fD(AppConfig P_0, string P_1)
	{
		if (P_1.Length <= 8192)
		{
			try
			{
				ClientUiSkinPackage rgMTc7yBPvfQ0XmkJAXb2 = JsonSerializer.Deserialize<ClientUiSkinPackage>(P_1);
				if ((object)rgMTc7yBPvfQ0XmkJAXb2 != null && rgMTc7yBPvfQ0XmkJAXb2.Kind == "tianji-client-ui")
				{
					ClientUiSkin clientUiSkin = rgMTc7yBPvfQ0XmkJAXb2.ClientUi;
					if ((object)clientUiSkin != null && clientUiSkin.IsValid())
					{
						string text = rgMTc7yBPvfQ0XmkJAXb2.D6tyB4DPJuS;
						bool flag;
						if (text == null || text == "card-workspace")
						{
							flag = true;
						}
						else
						{
							flag = false;
						}
						if (!flag)
						{
							return false;
						}
						bool flag2 = rgMTc7yBPvfQ0XmkJAXb2.D6tyB4DPJuS == "card-workspace";
						if (rgMTc7yBPvfQ0XmkJAXb2.SchemaVersion != ((!flag2) ? 1 : 2) || rgMTc7yBPvfQ0XmkJAXb2.ChromeStyle != (flag2 ? "client-ui-only-v2" : "client-ui-only-v1"))
						{
							return false;
						}
						P_0.ClientUiTheme = clientUiSkin;
						P_0.SelectedBuiltInTheme = null;
						P_0.ClientUiCardWorkspace = flag2;
						return true;
					}
				}
				return false;
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	public static string PJ1yBM5bwEE(ClientUiSkin P_0, bool P_1 = false)
	{
		return JsonSerializer.Serialize(new ClientUiSkinPackage
		{
			SchemaVersion = ((!P_1) ? 1 : 2),
			Kind = "tianji-client-ui",
			ChromeStyle = (P_1 ? "client-ui-only-v2" : "client-ui-only-v1"),
			D6tyB4DPJuS = (P_1 ? "card-workspace" : null),
			ClientUi = P_0
		}, new JsonSerializerOptions
		{
			WriteIndented = true,
			Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
		});
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ClientUiSkinPackage");
		stringBuilder.Append(" { ");
		if (!dgOyBSOOUdq(stringBuilder))
		{
		}
		else
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool dgOyBSOOUdq(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("SchemaVersion = ");
		P_0.Append(SchemaVersion.ToString());
		P_0.Append(", Kind = ");
		P_0.Append((object?)Kind);
		P_0.Append(", ChromeStyle = ");
		P_0.Append((object?)ChromeStyle);
		P_0.Append(", Layout = ");
		P_0.Append((object?)D6tyB4DPJuS);
		P_0.Append(", ClientUi = ");
		P_0.Append(ClientUi);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ClientUiSkinPackage? P_0, ClientUiSkinPackage? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ClientUiSkinPackage? P_0, ClientUiSkinPackage? P_1)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(at7yBrM23n6) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.SchemaVersion)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.ChromeStyle)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.D6tyB4DPJuS)) * -1521134295 + EqualityComparer<ClientUiSkin>.Default.GetHashCode(this.ClientUi);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as ClientUiSkinPackage);
	}

	[CompilerGenerated]
	public bool Equals(ClientUiSkinPackage? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && at7yBrM23n6 == P_0.at7yBrM23n6 && EqualityComparer<int>.Default.Equals(this.SchemaVersion, P_0.SchemaVersion))
			{
				if (EqualityComparer<string>.Default.Equals(this.Kind, P_0.Kind) && EqualityComparer<string>.Default.Equals(this.ChromeStyle, P_0.ChromeStyle) && EqualityComparer<string>.Default.Equals(this.D6tyB4DPJuS, P_0.D6tyB4DPJuS))
				{
					return EqualityComparer<ClientUiSkin>.Default.Equals(this.ClientUi, P_0.ClientUi);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public ClientUiSkinPackage sVUyBx0mudH()
	{
		return new ClientUiSkinPackage(this);
	}

	[CompilerGenerated]
	private ClientUiSkinPackage(ClientUiSkinPackage P_0)
	{
		this.SchemaVersion = P_0.SchemaVersion;
		this.Kind = P_0.Kind;
		this.ChromeStyle = P_0.ChromeStyle;
		this.D6tyB4DPJuS = P_0.D6tyB4DPJuS;
		this.ClientUi = P_0.ClientUi;
	}

	public ClientUiSkinPackage()
	{
		this.Kind = "";
		this.ChromeStyle = "";
	}

	static ClientUiSkinPackage()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
