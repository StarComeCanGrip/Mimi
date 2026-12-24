using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class RecruitText
{
	public static string Make(RecruitMsg m, int id = 0)
	{
		string result;
		switch (m)
		{
		case RecruitMsg.Invite:
			if (id != 0)
			{
				result = $"{"[Tianji]BP-"}Invite({id})";
				break;
			}
			goto default;
		case RecruitMsg.Pick:
			result = $"{"[Tianji]BP-"}Pick({id})";
			break;
		case RecruitMsg.Ban:
			result = $"{"[Tianji]BP-"}Ban({id})";
			break;
		default:
			result = "[Tianji]BP-" + m;
			break;
		}
		return result;
	}

	public static bool TryParse(string text, out RecruitMsg m, out int id)
	{
		m = RecruitMsg.Invite;
		id = 0;
		if (RecruitWire.IsOurs(text))
		{
			string text2 = text;
			int length = "[Tianji]BP-".Length;
			string text3 = text2.Substring(length, text2.Length - length);
			int num = text3.IndexOf('(');
			if (!Enum.TryParse<RecruitMsg>((num < 0) ? text3 : text3.Substring(0, num), out m) || !Enum.IsDefined(m))
			{
				return false;
			}
			RecruitMsg recruitMsg = m;
			if ((uint)(recruitMsg - 3) <= 1u)
			{
				if (num >= 0 && text3.EndsWith(')'))
				{
					text2 = text3;
					length = num + 1;
					if (int.TryParse(text2.Substring(length, text2.Length - 1 - length), out id))
					{
						goto IL_01b0;
					}
				}
				return false;
			}
			if (m != RecruitMsg.Invite || num < 0)
			{
				goto IL_01b0;
			}
			if (text3.EndsWith(')'))
			{
				text2 = text3;
				length = num + 1;
				if (int.TryParse(text2.Substring(length, text2.Length - 1 - length), out id))
				{
					goto IL_01b0;
				}
			}
			return false;
		}
		return false;
		IL_01b0:
		return true;
	}

	static RecruitText()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
