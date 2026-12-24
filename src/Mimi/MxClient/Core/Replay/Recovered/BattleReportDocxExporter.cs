using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Replay.Recovered;

internal static class BattleReportDocxExporter
{
	private static readonly XNamespace t3LgehG0G9I;

	private static readonly XNamespace BpEgeXhpkDn;

	private static readonly XNamespace v6RgeRcF7kB;

	internal static void MLogeU7D5Fs(Stream P_0, BattleReportSnapshot P_1)
	{
		if (P_1.kJDgelUZM5Q.Count != 0)
		{
			int num2 = P_1.kJDgelUZM5Q.Max<(int, string)>(((int Round, string Text) line) => line.Round);
			object obj;
			if (!P_1.JJpgeI9tyuP())
			{
				obj = "记录截至本次导出";
			}
			else
			{
				obj = "对局已结束";
			}
			string text = (string)obj;
			string text2 = "战斗播报 · " + text;
			XElement xElement = new XElement(t3LgehG0G9I + "body", wTSgetNqCMx("战斗播报", "ReportTitle"), wTSgetNqCMx((num2 > 0) ? $"{text2} · 至第 {num2} 回合" : text2, "ReportMeta"));
			int num3 = 0;
			foreach (var item in P_1.kJDgelUZM5Q)
			{
				if (item.Item1 > 0 && item.Item1 != num3)
				{
					xElement.Add(wTSgetNqCMx($"第 {item.Item1} 回合", "ReportRound"));
				}
				num3 = item.Item1;
				xElement.Add(wTSgetNqCMx(item.Item2));
			}
			xElement.Add(new XElement(t3LgehG0G9I + "sectPr", new XElement(t3LgehG0G9I + "pgSz", new XAttribute(t3LgehG0G9I + "w", 11906), new XAttribute(t3LgehG0G9I + "h", 16838)), new XElement(t3LgehG0G9I + "pgMar", new XAttribute(t3LgehG0G9I + "top", 1000), new XAttribute(t3LgehG0G9I + "bottom", 1000), new XAttribute(t3LgehG0G9I + "left", 1080), new XAttribute(t3LgehG0G9I + "right", 1080), new XAttribute(t3LgehG0G9I + "header", 500), new XAttribute(t3LgehG0G9I + "footer", 500), new XAttribute(t3LgehG0G9I + "gutter", 0))));
			using ZipArchive zipArchive = new ZipArchive(P_0, ZipArchiveMode.Create, leaveOpen: true);
			dVkgeCVnJ6r(zipArchive, "[Content_Types].xml", new XElement(v6RgeRcF7kB + "Types", new XElement(v6RgeRcF7kB + "Default", new XAttribute("Extension", "rels"), new XAttribute("ContentType", "application/vnd.openxmlformats-package.relationships+xml")), new XElement(v6RgeRcF7kB + "Override", new XAttribute("PartName", "/word/document.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml")), new XElement(v6RgeRcF7kB + "Override", new XAttribute("PartName", "/word/styles.xml"), new XAttribute("ContentType", "application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml"))));
			dVkgeCVnJ6r(zipArchive, "_rels/.rels", Relationship("officeDocument", "word/document.xml"));
			dVkgeCVnJ6r(zipArchive, "word/_rels/document.xml.rels", Relationship("styles", "styles.xml"));
			dVkgeCVnJ6r(zipArchive, "word/styles.xml", new XElement(t3LgehG0G9I + "styles", new XAttribute(XNamespace.Xmlns + "w", t3LgehG0G9I.NamespaceName), VgWgem6woU7("Normal", "正文", 22, "202731", 0, 95), VgWgem6woU7("ReportTitle", "播报标题", 44, "172333", 0, 150, true), VgWgem6woU7("ReportMeta", "对局信息", 20, "525C69", 0, 180, false, true), VgWgem6woU7("ReportRound", "回合标题", 26, "244168", 140, 65, true, false, 1)));
			dVkgeCVnJ6r(zipArchive, "word/document.xml", new XElement(t3LgehG0G9I + "document", new XAttribute(XNamespace.Xmlns + "w", t3LgehG0G9I), xElement));
			return;
		}
		throw new ArgumentException("当前没有可以导出的战斗播报。");
	}

	private static XElement Relationship(string type, string target)
	{
		return new XElement(BpEgeXhpkDn + "Relationships", new XElement(BpEgeXhpkDn + "Relationship", new XAttribute("Id", "rId1"), new XAttribute("Type", "http://schemas.openxmlformats.org/officeDocument/2006/relationships/" + type), new XAttribute("Target", target)));
	}

	private static XElement VgWgem6woU7(string P_0, string P_1, int P_2, string P_3, int P_4, int P_5, bool P_6 = false, bool P_7 = false, int? P_8 = null)
	{
		bool flag = P_0 == "Normal";
		XName name = t3LgehG0G9I + "style";
		object[] obj = new object[8]
		{
			new XAttribute(t3LgehG0G9I + "type", "paragraph"),
			new XAttribute(t3LgehG0G9I + "styleId", P_0),
			flag ? new XAttribute(t3LgehG0G9I + "default", 1) : null,
			new XElement(t3LgehG0G9I + "name", new XAttribute(t3LgehG0G9I + "val", P_1)),
			flag ? null : new XElement(t3LgehG0G9I + "basedOn", new XAttribute(t3LgehG0G9I + "val", "Normal")),
			new XElement(t3LgehG0G9I + "qFormat"),
			null,
			null
		};
		XName name2 = t3LgehG0G9I + "pPr";
		object[] obj2 = new object[4]
		{
			(P_6 || P_7) ? new XElement(t3LgehG0G9I + "keepNext") : null,
			new XElement(t3LgehG0G9I + "widowControl"),
			new XElement(t3LgehG0G9I + "spacing", new XAttribute(t3LgehG0G9I + "before", P_4), new XAttribute(t3LgehG0G9I + "after", P_5), new XAttribute(t3LgehG0G9I + "line", 300), new XAttribute(t3LgehG0G9I + "lineRule", "auto")),
			null
		};
		object obj3;
		if (P_8.HasValue)
		{
			int valueOrDefault = P_8.GetValueOrDefault();
			obj3 = new XElement(t3LgehG0G9I + "outlineLvl", new XAttribute(t3LgehG0G9I + "val", valueOrDefault));
		}
		else
		{
			obj3 = null;
		}
		obj2[3] = obj3;
		obj[6] = new XElement(name2, obj2);
		obj[7] = new XElement(t3LgehG0G9I + "rPr", new XElement(t3LgehG0G9I + "rFonts", new XAttribute(t3LgehG0G9I + "ascii", "Calibri"), new XAttribute(t3LgehG0G9I + "hAnsi", "Calibri"), new XAttribute(t3LgehG0G9I + "eastAsia", "Microsoft YaHei")), P_6 ? new XElement(t3LgehG0G9I + "b") : null, new XElement(t3LgehG0G9I + "color", new XAttribute(t3LgehG0G9I + "val", P_3)), new XElement(t3LgehG0G9I + "sz", new XAttribute(t3LgehG0G9I + "val", P_2)), new XElement(t3LgehG0G9I + "szCs", new XAttribute(t3LgehG0G9I + "val", P_2)), new XElement(t3LgehG0G9I + "lang", new XAttribute(t3LgehG0G9I + "eastAsia", "zh-CN")));
		return new XElement(name, obj);
	}

	private static XElement wTSgetNqCMx(string P_0, string P_1 = "Normal")
	{
		XElement xElement = new XElement(t3LgehG0G9I + "p", new XElement(t3LgehG0G9I + "pPr", new XElement(t3LgehG0G9I + "pStyle", new XAttribute(t3LgehG0G9I + "val", P_1))));
		foreach (var item in P_0.ReplaceLineEndings("\n").Split('\n').Select((string line, int index) => (line, index)))
		{
			var (text, _) = item;
			if (item.Item2 > 0)
			{
				xElement.Add(new XElement(t3LgehG0G9I + "r", new XElement(t3LgehG0G9I + "br")));
			}
			int num = 0;
			int num4;
			foreach (var (num2, num3) in BattleBroadcast.FbUgJrpwCiX(text))
			{
				if (num2 > num)
				{
					num4 = num;
					xElement.Add(ePAgewvMAdF(text.Substring(num4, num2 - num4)));
				}
				xElement.Add(ePAgewvMAdF(text.Substring(num2, num3), true));
				num = num2 + num3;
			}
			if (num < text.Length)
			{
			}
			else if (text.Length != 0)
			{
				continue;
			}
			string text2 = text;
			num4 = num;
			xElement.Add(ePAgewvMAdF(text2.Substring(num4, text2.Length - num4)));
		}
		return xElement;
	}

	private static XElement ePAgewvMAdF(string P_0, bool P_1 = false)
	{
		return new XElement(t3LgehG0G9I + "r", P_1 ? new XElement(t3LgehG0G9I + "rPr", new XElement(t3LgehG0G9I + "color", new XAttribute(t3LgehG0G9I + "val", "D02A2A"))) : null, new XElement(t3LgehG0G9I + "t", new XAttribute(XNamespace.Xml + "space", "preserve"), Regex.Replace(P_0, "[^\\u0009\\u0020-\\uD7FF\\uE000-\\uFFFD]|[\\uD800-\\uDBFF][\\uDC00-\\uDFFF]", (Match match) => (match.Length != 2) ? "\ufffd" : match.Value)));
	}

	private static void dVkgeCVnJ6r(ZipArchive P_0, string P_1, XElement P_2)
	{
		using Stream output = P_0.CreateEntry(P_1).Open();
		using XmlWriter writer = XmlWriter.Create(output);
		P_2.Save(writer);
	}

	static BattleReportDocxExporter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		t3LgehG0G9I = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
		BpEgeXhpkDn = "http://schemas.openxmlformats.org/package/2006/relationships";
		v6RgeRcF7kB = "http://schemas.openxmlformats.org/package/2006/content-types";
	}
}
