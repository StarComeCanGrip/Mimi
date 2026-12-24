using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Resources;
using MxClient.Startup;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI.Rendering;

internal sealed class BattlePetCardRenderer
{
	private static readonly ColorMatrix HkkyVA0VOIC;

	private static readonly Dictionary<string, Image> OMZyV10dJNu;

	private readonly List<(Rectangle, string)> x4GyVfp6fUo;

	private readonly List<(Rectangle, string)> hn1yVzLnwOY;

	private readonly List<(Rectangle, string)> VZnylb8JZFS;

	private readonly List<(Rectangle, string)> BSlylyvQPdt;

	public int udoylggr09r;

	public int AQEylHbdxiQ;

	public int beLyl0vef1p;

	public bool HJFylE04nwH;

	public BattlePetCardViewModel[]? Cards;

	[CompilerGenerated]
	private Rectangle[] jf3ylKuBSj6;

	private static readonly Color PfbylPZo4nw;

	private static readonly Color Bi6ylGsMdhl;

	private static readonly Color iu9yl6VcqTQ;

	[SpecialName]
	private static bool ONLyV96LBwR()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return SkinArtworkCache.uaEyIbWa6ZU();
		}
		return false;
	}

	public static int vfByVIODOLx(BattlePetCardViewModel[]? cards)
	{
		if (!ApplicationStartup.GetConfig().FixedMarkBarHeight)
		{
			if (cards == null || cards.Length == 0)
			{
				return 0;
			}
			return cards.Max((BattlePetCardViewModel c) => CardBadgeLayout.ExtraHeight(c.Badges.Count(HVnyVWwjEBI)));
		}
		return CardBadgeLayout.ExtraHeight(0, 156, fixedExpanded: true);
	}

	private static bool HVnyVWwjEBI(BattleBadgeViewModel P_0)
	{
		return P_0.ShowIcon;
	}

	private Rectangle wPhyVq3wAtZ(Rectangle P_0)
	{
		return new Rectangle(P_0.X, P_0.Y, P_0.Width, P_0.Height + udoylggr09r);
	}

	public int LWEyVvdDElQ(int P_0)
	{
		if (!HJFylE04nwH)
		{
			return AQEylHbdxiQ;
		}
		if (!ClientControlLayoutDefaults.j3xyH3CtlMi[P_0].FWlyH6RWU1T)
		{
			return -1;
		}
		return P_0;
	}

	internal static string Readout(string? text, bool showPercent)
	{
		if (text == null)
		{
			return "";
		}
		int num = (showPercent ? text.IndexOf('/') : (-1));
		if (num >= 0 && int.TryParse(text.AsSpan(0, num), out var result) && result >= 0 && int.TryParse(text.AsSpan(num + 1), out var result2) && result2 > 0)
		{
			double num2 = 100.0 * (double)result / (double)result2;
			if (num2 > 0.0 && num2 < 1.0)
			{
				return "<1%";
			}
			if (num2 > 99.0 && num2 < 100.0)
			{
				return ">99%";
			}
			return Math.Round(num2, MidpointRounding.AwayFromZero) + "%";
		}
		return text;
	}

	[SpecialName]
	[CompilerGenerated]
	public Rectangle[] GTMyVptmRLs()
	{
		return jf3ylKuBSj6;
	}

	[SpecialName]
	[CompilerGenerated]
	public void gTDyVsNItta(Rectangle[] P_0)
	{
		jf3ylKuBSj6 = P_0;
	}

	public int kA9yVBrUupQ(Point P_0)
	{
		for (int i = 0; i < GTMyVptmRLs().Length; i++)
		{
			if (wPhyVq3wAtZ(GTMyVptmRLs()[i]).Contains(P_0))
			{
				return i;
			}
		}
		return -1;
	}

	public string? CxeyVjCGYje(Point P_0)
	{
		foreach (var (rectangle, result) in x4GyVfp6fUo)
		{
			if (rectangle.Contains(P_0))
			{
				return result;
			}
		}
		return null;
	}

	public string? H41yVZXJC8K(Point P_0)
	{
		foreach (var (rectangle, result) in hn1yVzLnwOY)
		{
			if (rectangle.Contains(P_0))
			{
				return result;
			}
		}
		return null;
	}

	public string? UrVyVUl1BhD(Point P_0)
	{
		foreach (var (rectangle, result) in VZnylb8JZFS)
		{
			if (!rectangle.Contains(P_0))
			{
				continue;
			}
			return result;
		}
		return null;
	}

	public string? yFwyVmFnfKB(Point P_0)
	{
		foreach (var (rectangle, result) in BSlylyvQPdt)
		{
			if (rectangle.Contains(P_0))
			{
				return result;
			}
		}
		return null;
	}

	public string? cYlyVtpjeRU(Point P_0)
	{
		return CxeyVjCGYje(P_0) ?? H41yVZXJC8K(P_0) ?? UrVyVUl1BhD(P_0) ?? yFwyVmFnfKB(P_0);
	}

	public void TdZyVwMooeI()
	{
		x4GyVfp6fUo.Clear();
		hn1yVzLnwOY.Clear();
		VZnylb8JZFS.Clear();
		BSlylyvQPdt.Clear();
	}

	public void wlcyVCHhesG(Graphics P_0, Rectangle P_1)
	{
		TdZyVwMooeI();
		for (int i = 0; i < GTMyVptmRLs().Length; i++)
		{
			if (wPhyVq3wAtZ(GTMyVptmRLs()[i]).IntersectsWith(P_1))
			{
				fdKyVXN1xNx(P_0, i);
			}
		}
	}

	public void NQkyVhKmSRN(Graphics P_0, int P_1)
	{
		fdKyVXN1xNx(P_0, P_1);
	}

	private void fdKyVXN1xNx(Graphics P_0, int P_1)
	{
		mXVyVRe0r9w(P_0, P_1);
	}

	private void mXVyVRe0r9w(Graphics P_0, int P_1)
	{
		string p_ = null;
		string p_2 = null;
		Color p_3 = default(Color);
		BattleBadgeViewModel battleBadgeViewModel = null;
		BattleBadgeViewModel battleBadgeViewModel2 = null;
		List<BattleBadgeViewModel> list = null;
		int num = 0;
		Rectangle rectangle = default(Rectangle);
		BattleBadgeViewModel battleBadgeViewModel3 = null;
		BattleBadgeViewModel battleBadgeViewModel4 = null;
		BattleBadgeViewModel battleBadgeViewModel5 = null;
		int num2 = 0;
		bool flag = false;
		Rectangle rectangle2 = default(Rectangle);
		string text = null;
		string text2 = null;
		Image image = null;
		int num3 = 0;
		Rectangle rectangle3 = default(Rectangle);
		ImageAttributes imageAttributes = null;
		int num4 = 0;
		string text3 = null;
		BattleBadgeViewModel battleBadgeViewModel6 = null;
		int num5 = 0;
		Rectangle rectangle4 = default(Rectangle);
		int num6 = 0;
		Rectangle rectangle5 = default(Rectangle);
		int num7 = 0;
		Rectangle rectangle6 = default(Rectangle);
		int num8 = 0;
		BattleBadgeViewModel battleBadgeViewModel7 = null;
		int num9 = 0;
		string text4 = null;
		Rectangle rectangle7 = default(Rectangle);
		IEnumerable<string> values = null;
		BattleBadgeViewModel battleBadgeViewModel8 = null;
		Rectangle rectangle8 = default(Rectangle);
		Image image2 = null;
		LinearGradientBrush linearGradientBrush = null;
		Color color = default(Color);
		Color color2 = default(Color);
		SkillRegionLayout skillRegionLayout = null;
		Rectangle rectangle9 = default(Rectangle);
		Rectangle p_4 = default(Rectangle);
		Color color3 = default(Color);
		Color p_5 = default(Color);
		int num10 = 0;
		SkillBlindKind P_2 = SkillBlindKind.Uses;
		while (true)
		{
			CombatPanelLayout combatPanelLayout = ClientControlLayoutDefaults.j3xyH3CtlMi[P_1];
			while (true)
			{
				Rectangle card = wPhyVq3wAtZ(combatPanelLayout.iktyHGCL7YQ.R);
				while (true)
				{
					bool flag2 = LWEyVvdDElQ(P_1) == P_1;
					if (Cards != null)
					{
						goto IL_0130;
					}
					goto IL_0154;
					IL_0154:
					object obj = null;
					goto IL_015a;
					IL_015a:
					BattlePetCardViewModel battlePetCardViewModel = (BattlePetCardViewModel)obj;
					if (battlePetCardViewModel == null)
					{
						battlePetCardViewModel = BattlePetCardViewModel.Placeholder;
					}
					while (true)
					{
						IL_017e:
						if (!flag2)
						{
							goto IL_1f0b;
						}
						Color color4 = ClientThemeManager.qVSy0UllGDZ;
						goto IL_0199;
						IL_1f0b:
						color4 = ClientThemeManager.oluy0jZkiRd;
						goto IL_0199;
						IL_0199:
						Color color5 = color4;
						while (true)
						{
							IL_01a4:
							if (!flag2)
							{
								goto IL_01b8;
							}
							goto IL_1eba;
							IL_1eba:
							Color color6 = ClientThemeManager.IE8y0tlqpsF;
							goto IL_01c2;
							IL_01c2:
							Color p_6 = color6;
							if (!battlePetCardViewModel.IsHighlighted)
							{
								goto IL_01ec;
							}
							goto IL_1e89;
							IL_1e89:
							color5 = ClientThemeManager.eqEy0mk9blk;
							goto IL_1e93;
							IL_1e93:
							if (!ClientThemeManager.DGayE0bpXES)
							{
								goto IL_1ee8;
							}
							Color color7 = Color.FromArgb(155, 134, 78);
							goto IL_1ec7;
							IL_1ee8:
							color7 = Color.FromArgb(212, 180, 106);
							goto IL_1ec7;
							IL_1ec7:
							p_6 = color7;
							goto IL_1ece;
							IL_1ece:
							if (ONLyV96LBwR())
							{
								p_6 = SkinArtworkCache.SjUyILSI3YO;
							}
							goto IL_01ec;
							IL_01b8:
							color6 = ClientThemeManager.USOy0Zv3DHP;
							goto IL_01c2;
							IL_01ec:
							while (true)
							{
								IL_01ec_2:
								if (ClientSkinPalette.HasSkin)
								{
									goto IL_01fd;
								}
								goto IL_026b;
								IL_026b:
								while (true)
								{
									IL_026b_2:
									Rectangle rectangle10 = new Rectangle(card.X, card.Y, card.Width - 1, card.Height - 1);
									while (true)
									{
										IL_0299:
										if (ClientSkinPalette.HasSkin)
										{
											goto IL_02c4;
										}
										ClientThemeManager.QaAy05P3mxZ(P_0, color5, rectangle10, ClientThemeManager.jxQy0F2LrfL(), !battlePetCardViewModel.IsHighlighted);
										goto IL_02f0;
										IL_02c4:
										ClientSkinPalette.DrawSurface(P_0, rectangle10, battlePetCardViewModel.IsHighlighted ? color5 : ClientThemeManager.HW2yH1waNlv(color5), ClientThemeManager.jxQy0F2LrfL());
										goto IL_02f0;
										IL_02f0:
										while (true)
										{
											IL_02f0_2:
											if (ClientSkinPalette.HasSkin)
											{
												goto IL_030b;
											}
											goto IL_1e10;
											IL_1e10:
											if (battlePetCardViewModel.IsHighlighted)
											{
												goto IL_030b;
											}
											goto IL_1e2c;
											IL_030b:
											while (true)
											{
												IL_030b_2:
												if (!ClientSkinPalette.HasSkin)
												{
													goto IL_031f;
												}
												goto IL_0336;
												IL_0336:
												ClientThemeManager.oyPy0LG1BpL(P_0, p_6, rectangle10, ClientThemeManager.jxQy0F2LrfL());
												bool showPercent = beLyl0vef1p == P_1 && !battlePetCardViewModel.IsPlaceholder;
												while (true)
												{
													IL_0366:
													Point point = ClientThemeManager.UDDyE8hs146["cardTitle"];
													while (true)
													{
														IL_037e:
														Rectangle r = combatPanelLayout.iltyHoOFDUf.R;
														while (true)
														{
															IL_1dbf:
															if (battlePetCardViewModel.StatusTooltip.Length <= 0)
															{
																goto IL_03ba;
															}
															goto IL_1d9c;
															IL_1d9c:
															x4GyVfp6fUo.Add((r, battlePetCardViewModel.StatusTooltip));
															goto IL_03ba;
															IL_03ba:
															while (true)
															{
																IL_03ba_2:
																if (battlePetCardViewModel.IsHealingTarget)
																{
																	(p_, p_2) = BattleLogPrefixParser.atwOZ8LDmc(battlePetCardViewModel.DisplayName);
																	goto IL_03f1;
																}
																goto IL_0418;
																IL_03f1:
																ClientThemeManager.H2my0ikcAEq(P_0, p_, p_2, r, Color.Black, ClientThemeManager.XtOy0wdB8lV, P_6: true, point.X, point.Y);
																goto IL_0447;
																IL_0418:
																ClientThemeManager.MLCy0dJJM1f(P_0, battlePetCardViewModel.DisplayName, r, Color.Black, P_4: true, point.X, point.Y);
																goto IL_0447;
																IL_0447:
																while (true)
																{
																	IL_0447_2:
																	Point point2 = ClientThemeManager.UDDyE8hs146["skill"];
																	while (true)
																	{
																		IL_045f:
																		Point point3 = ClientThemeManager.UDDyE8hs146["pp"];
																		while (true)
																		{
																			IL_0477:
																			if (!ClientThemeManager.DGayE0bpXES)
																			{
																				goto IL_1d5d;
																			}
																			goto IL_048e;
																			IL_048e:
																			Color color8 = Color.FromArgb(219, 157, 255);
																			goto IL_04a7;
																			IL_04a7:
																			Color color9 = color8;
																			int num11 = 0;
																			while (true)
																			{
																				IL_04b5:
																				if (num11 < 4)
																				{
																					goto IL_1ad8;
																				}
																				goto IL_04c9;
																				IL_04c9:
																				Rectangle r2 = combatPanelLayout.OO7yHx9vecA.R;
																				ClientThemeManager.QaAy05P3mxZ(P_0, ClientThemeManager.Wipy0RBDAgW, r2, 2);
																				int num12 = (int)Math.Round((double)(r2.Width * Math.Clamp(battlePetCardViewModel.HealthPercent, 0, 100)) / 100.0);
																				while (true)
																				{
																					IL_051e:
																					if (num12 <= 0)
																					{
																						goto IL_053c;
																					}
																					goto IL_196a;
																					IL_196a:
																					if (ClientSkinPalette.HasSkin)
																					{
																						ClientSkinPalette.DrawAccent(P_0, new Rectangle(r2.X, r2.Y, Math.Max(num12, 5), r2.Height), ClientThemeManager.ekTy0NBjrv8);
																						goto IL_053c;
																					}
																					goto IL_1a27;
																					IL_053c:
																					while (true)
																					{
																						IL_053c_2:
																						ClientThemeManager.oyPy0LG1BpL(P_0, ClientThemeManager.uaZy0QaU3hr, r2, 2);
																						while (true)
																						{
																							IL_0559:
																							Point point4 = ClientThemeManager.UDDyE8hs146["bar"];
																							while (true)
																							{
																								IL_0571:
																								ClientThemeManager.MLCy0dJJM1f(P_0, battlePetCardViewModel.HealthPercent + "%", new Rectangle(r2.X + 2, r2.Y, r2.Width - 2, r2.Height), Color.Black, P_4: true, point4.X, point4.Y);
																								while (true)
																								{
																									IL_05cf:
																									Rectangle r3 = combatPanelLayout.wB9yH5GME08.R;
																									while (true)
																									{
																										IL_05e4:
																										if (ClientSkinPalette.HasSkin)
																										{
																											goto IL_191a;
																										}
																										goto IL_05f8;
																										IL_05f8:
																										ClientThemeManager.QaAy05P3mxZ(P_0, ONLyV96LBwR() ? Color.FromArgb(38, 81, 95) : ClientThemeManager.FIky0hwhfRX, r3, 2);
																										goto IL_0626;
																										IL_0626:
																										while (true)
																										{
																											IL_0626_2:
																											Point point5 = ClientThemeManager.UDDyE8hs146["hp"];
																											while (true)
																											{
																												IL_063e:
																												ClientThemeManager.tXRy0YFbY7q(P_0, battlePetCardViewModel.CorpseDrainLabel ?? Readout(battlePetCardViewModel.HealthText, showPercent), r3, Color.White, P_4: true, point5.X, point5.Y);
																												while (true)
																												{
																													IL_067b:
																													Rectangle p_7 = Rectangle.Inflate(combatPanelLayout.UEPyH8yVh1b.TewyHEfiVah.R, -2, -2);
																													string nWjy3lkLm0O = battlePetCardViewModel.PortraitPath;
																													while (true)
																													{
																														IL_06a7:
																														if (nWjy3lkLm0O != null)
																														{
																															goto IL_18bf;
																														}
																														goto IL_06c2;
																														IL_06c2:
																														while (true)
																														{
																															IL_06c2_2:
																															if (battlePetCardViewModel.PortraitPath == null && !battlePetCardViewModel.IsPlaceholder)
																															{
																																goto IL_0700;
																															}
																															p_3 = ClientThemeManager.NOMy0bfvH6q(ClientSkinPalette.HasSkin ? ClientSkinPalette.Edge : Color.Black);
																															goto IL_1897;
																															IL_0700:
																															Rectangle rectangle11 = Rectangle.Inflate(combatPanelLayout.UEPyH8yVh1b.TewyHEfiVah.R, -4, -4);
																															while (true)
																															{
																																IL_0723:
																																if (battlePetCardViewModel.PortraitBadges.Count > 0)
																																{
																																	goto IL_1579;
																																}
																																goto IL_0741;
																																IL_0741:
																																battleBadgeViewModel = battlePetCardViewModel.BloodlineBadge;
																																goto IL_074d;
																																IL_074d:
																																if ((object)battleBadgeViewModel == null)
																																{
																																	goto IL_14c7;
																																}
																																goto IL_0761;
																																IL_0761:
																																if (!battleBadgeViewModel.ShowIcon)
																																{
																																	goto IL_14c7;
																																}
																																object obj2 = battlePetCardViewModel.BloodlineBadge;
																																goto IL_07be;
																																IL_0944:
																																if (text2 == null)
																																{
																																	goto IL_1353;
																																}
																																goto IL_0988;
																																IL_07be:
																																battleBadgeViewModel3 = (BattleBadgeViewModel)obj2;
																																goto IL_07ca;
																																IL_07ca:
																																battleBadgeViewModel = battlePetCardViewModel.MedeaBadge;
																																goto IL_07d6;
																																IL_07d6:
																																if ((object)battleBadgeViewModel == null)
																																{
																																	goto IL_07ea;
																																}
																																goto IL_1283;
																																IL_1283:
																																if (!battleBadgeViewModel.ShowIcon)
																																{
																																	goto IL_07ea;
																																}
																																object obj3 = battlePetCardViewModel.MedeaBadge;
																																goto IL_07f0;
																																IL_1353:
																																if (battlePetCardViewModel.IsPlaceholder)
																																{
																																	goto IL_145a;
																																}
																																goto IL_142c;
																																IL_07f0:
																																battleBadgeViewModel4 = (BattleBadgeViewModel)obj3;
																																goto IL_07fc;
																																IL_07fc:
																																if ((object)battleBadgeViewModel3 == null)
																																{
																																	goto IL_0830;
																																}
																																battleBadgeViewModel5 = battleBadgeViewModel3;
																																goto IL_12e6;
																																IL_145a:
																																ClientThemeManager.epOy0cgQ5eb(P_0, rectangle2, ClientThemeManager.HW2yH1waNlv(Color.FromArgb(160, 160, 160)));
																																goto IL_142c;
																																IL_12e6:
																																if ((object)battleBadgeViewModel4 != null)
																																{
																																	goto IL_1380;
																																}
																																num9 = 16;
																																goto IL_14d0;
																																IL_0988:
																																if (!ClientSkinPalette.HasSkin)
																																{
																																	goto IL_0a5f;
																																}
																																goto IL_0a0e;
																																IL_14d0:
																																rectangle7 = new Rectangle(rectangle11.X, rectangle11.Bottom - num9 - 1, num9, num9);
																																Rectangle p_8 = rectangle7;
																																BattleBadgeViewModel p_9 = battleBadgeViewModel5;
																																string text5 = battleBadgeViewModel5.Icon;
																																BattleBadgeRenderer.EB6oRVgXcR(P_0, p_8, p_9, (text5 != null) ? ipqyV2j807L(text5) : null);
																																goto IL_15f0;
																																IL_0a0e:
																																ClientSkinPalette.DrawSurface(P_0, Rectangle.Inflate(rectangle2, 1, 1), ClientSkinPalette.Panel, 4);
																																goto IL_1229;
																																IL_1229:
																																FNuyVN6mucr(P_0, rectangle2, text2);
																																if (ClientSkinPalette.HasSkin)
																																{
																																	goto IL_142c;
																																}
																																goto IL_1301;
																																IL_0a5f:
																																ClientThemeManager.caEy0MiDoZg(P_0, iu9yl6VcqTQ, Rectangle.Inflate(rectangle2, 1, 1));
																																goto IL_1229;
																																IL_15f0:
																																x4GyVfp6fUo.Add((rectangle7, BattleBadgeRenderer.PnAoXVWQUW(battleBadgeViewModel5)));
																																goto IL_0830;
																																IL_0830:
																																if ((object)battleBadgeViewModel4 != null)
																																{
																																	goto IL_1610;
																																}
																																goto IL_0844;
																																IL_0844:
																																if (!battlePetCardViewModel.ShowTalentIcon())
																																{
																																	goto IL_1867;
																																}
																																goto IL_085d;
																																IL_085d:
																																if (battlePetCardViewModel.SpeciesId == 3141)
																																{
																																	goto IL_17fd;
																																}
																																flag = false;
																																goto IL_089f;
																																IL_1301:
																																ClientThemeManager.epOy0cgQ5eb(P_0, Rectangle.Inflate(rectangle2, 1, 1), ClientThemeManager.HW2yH1waNlv(Bi6ylGsMdhl));
																																goto IL_142c;
																																IL_089f:
																																object obj4 = battlePetCardViewModel.TalentIcon;
																																if (obj4 == null)
																																{
																																	text = battlePetCardViewModel.TalentIconPath;
																																	goto IL_180f;
																																}
																																goto IL_08d4;
																																IL_142c:
																																if (num2 >= battlePetCardViewModel.EquipmentTips.Length)
																																{
																																	goto IL_1454;
																																}
																																object obj5 = battlePetCardViewModel.EquipmentTips[num2];
																																goto IL_1480;
																																IL_08d4:
																																image = (Image)obj4;
																																goto IL_08e0;
																																IL_08e0:
																																if (image == null)
																																{
																																	goto IL_1322;
																																}
																																goto IL_08f4;
																																IL_08f4:
																																num3 = 18;
																																goto IL_08fb;
																																IL_08fb:
																																rectangle3 = new Rectangle(p_7.Right - num3, p_7.Bottom - num3, num3, num3);
																																goto IL_091d;
																																IL_091d:
																																if (image != null)
																																{
																																	ClientThemeManager.caEy0MiDoZg(P_0, Color.FromArgb(51, 51, 51), rectangle3);
																																}
																																goto IL_0958;
																																IL_1454:
																																obj5 = null;
																																goto IL_1480;
																																IL_0958:
																																if (battlePetCardViewModel.TalentIconPath == null)
																																{
																																	goto IL_0971;
																																}
																																goto IL_12c6;
																																IL_12c6:
																																battleBadgeViewModel7 = battlePetCardViewModel.MedeaBadge;
																																if ((object)battleBadgeViewModel7 != null)
																																{
																																	goto IL_138a;
																																}
																																goto IL_0971;
																																IL_0971:
																																if (image != null)
																																{
																																	goto IL_09a2;
																																}
																																goto IL_13b3;
																																IL_13b3:
																																if (flag)
																																{
																																	goto IL_13c1;
																																}
																																goto IL_13d0;
																																IL_13d0:
																																ClientThemeManager.caEy0MiDoZg(P_0, battlePetCardViewModel.ShowTalentPlaceholder ? Color.FromArgb(120, 126, 132) : PfbylPZo4nw, rectangle3);
																																ClientThemeManager.MLCy0dJJM1f(P_0, (battlePetCardViewModel.TalentFallbackText.Length > 0) ? battlePetCardViewModel.TalentFallbackText : "印", rectangle3, Color.White, P_4: true);
																																goto IL_09eb;
																																IL_1480:
																																text4 = (string)obj5;
																																goto IL_148c;
																																IL_148c:
																																if (!string.IsNullOrEmpty(text4))
																																{
																																	hn1yVzLnwOY.Add((rectangle2, text4));
																																}
																																goto IL_151e;
																																IL_14b6:
																																BattleBadgeRenderer.JBIoQUZvgk(P_0, rectangle6, num4);
																																goto IL_1544;
																																IL_151e:
																																num2++;
																																goto IL_186d;
																																IL_152e:
																																if (battlePetCardViewModel.IsHighlighted)
																																{
																																	goto IL_15a8;
																																}
																																goto IL_1639;
																																IL_1544:
																																values = list.Skip(num8).Select(delegate(BattleBadgeViewModel badge)
																																{
																																	string text10 = BattleBadgeRenderer.PnAoXVWQUW(badge).Split('\n')[0].TrimEnd('\r');
																																	return (!string.IsNullOrEmpty(badge.Count)) ? (text10 + "  [" + badge.Count + "]") : text10;
																																});
																																goto IL_1755;
																																IL_09eb:
																																text3 = battlePetCardViewModel.GetTalentTooltip();
																																goto IL_09f7;
																																IL_09f7:
																																if (!flag)
																																{
																																	goto IL_0a2a;
																																}
																																goto IL_136c;
																																IL_136c:
																																text3 = "虹霞翼虫 · 起舞（技能自身标记）\n" + text3;
																																goto IL_0a2a;
																																IL_0a2a:
																																int num13;
																																if (text3.Length > 0)
																																{
																																	VZnylb8JZFS.Add((rectangle3, text3));
																																	num13 = 128;
																																	goto IL_0a7a;
																																}
																																goto IL_1867;
																																IL_15a8:
																																ClientThemeManager.oyPy0LG1BpL(P_0, p_6, new Rectangle(card.X, card.Y, card.Width - 1, card.Height - 1), ClientThemeManager.jxQy0F2LrfL(), 2);
																																goto IL_1639;
																																IL_0a7a:
																																int num14 = num13;
																																while (true)
																																{
																																	switch (num14)
																																	{
																																	case 127:
																																		break;
																																	case 133:
																																		goto IL_0130;
																																	case 33:
																																	case 148:
																																		goto IL_0154;
																																	case 41:
																																	case 89:
																																		goto IL_017e;
																																	case 141:
																																		goto IL_01a4;
																																	case 144:
																																		goto IL_01b8;
																																	case 66:
																																	case 181:
																																		goto IL_01ec_2;
																																	case 150:
																																		goto IL_01fd;
																																	case 140:
																																		goto IL_021a;
																																	case 44:
																																		goto IL_022b;
																																	case 55:
																																		goto IL_0248;
																																	case 117:
																																	case 171:
																																		goto IL_026b_2;
																																	case 61:
																																		goto IL_0299;
																																	case 3:
																																		goto IL_02c4;
																																	case 59:
																																	case 134:
																																		goto IL_02f0_2;
																																	case 96:
																																		goto IL_030b_2;
																																	case 175:
																																		goto IL_031f;
																																	case 119:
																																		goto IL_0366;
																																	case 105:
																																		goto IL_037e;
																																	default:
																																		goto IL_03ba_2;
																																	case 162:
																																		goto IL_03f1;
																																	case 163:
																																		goto IL_0418;
																																	case 9:
																																	case 82:
																																		goto IL_0447_2;
																																	case 42:
																																		goto IL_045f;
																																	case 37:
																																		goto IL_0477;
																																	case 7:
																																	case 107:
																																		goto IL_04b5;
																																	case 178:
																																		goto IL_051e;
																																	case 84:
																																	case 110:
																																		goto IL_053c_2;
																																	case 161:
																																		goto IL_0559;
																																	case 70:
																																		goto IL_0571;
																																	case 146:
																																		goto IL_05cf;
																																	case 92:
																																		goto IL_05e4;
																																	case 78:
																																		goto IL_05f8;
																																	case 152:
																																		goto IL_0626_2;
																																	case 165:
																																		goto IL_063e;
																																	case 52:
																																		goto IL_067b;
																																	case 14:
																																		goto IL_06a7;
																																	case 74:
																																		goto IL_06c2_2;
																																	case 159:
																																		goto IL_0723;
																																	case 147:
																																		goto IL_0741;
																																	case 170:
																																		goto IL_074d;
																																	case 157:
																																		goto IL_0761;
																																	case 25:
																																		goto IL_0783;
																																	case 114:
																																		goto IL_07ca;
																																	case 87:
																																		goto IL_07d6;
																																	case 58:
																																		goto IL_07ea;
																																	case 1:
																																		goto IL_07fc;
																																	case 38:
																																		goto IL_0814;
																																	case 11:
																																		goto IL_0830;
																																	case 94:
																																		goto IL_0844;
																																	case 29:
																																		goto IL_085d;
																																	case 158:
																																		goto IL_087d;
																																	case 76:
																																		goto IL_089f;
																																	case 81:
																																		goto IL_08c5;
																																	case 67:
																																		goto IL_08e0;
																																	case 174:
																																		goto IL_08f4;
																																	case 124:
																																		goto IL_08fb;
																																	case 13:
																																		goto IL_091d;
																																	case 151:
																																		goto IL_0944;
																																	case 8:
																																	case 102:
																																		goto IL_0958;
																																	case 98:
																																	case 104:
																																		goto IL_0971;
																																	case 39:
																																		goto IL_0988;
																																	case 139:
																																		goto IL_09a2;
																																	case 26:
																																		goto IL_09c2;
																																	case 51:
																																		goto IL_09dc;
																																	case 63:
																																		goto IL_09eb;
																																	case 34:
																																		goto IL_09f7;
																																	case 90:
																																		goto IL_0a0e;
																																	case 20:
																																		goto IL_0a5f;
																																	case 164:
																																		battleBadgeViewModel6 = battlePetCardViewModel.PortraitBadges[num5];
																																		goto case 77;
																																	case 153:
																																		num5 = 0;
																																		goto case 116;
																																	case 71:
																																		num5++;
																																		goto case 116;
																																	case 19:
																																		BattleBadgeRenderer.JBIoQUZvgk(P_0, rectangle4, battlePetCardViewModel.PortraitBadges.Count - num6);
																																		goto case 131;
																																	case 177:
																																		rectangle5 = new Rectangle(rectangle11.X + num5 * 19, rectangle11.Y, 18, 18);
																																		goto case 164;
																																	case 116:
																																	case 135:
																																		if (num5 < num6)
																																		{
																																			goto case 177;
																																		}
																																		if (battlePetCardViewModel.PortraitBadges.Count > num6)
																																		{
																																			rectangle4 = new Rectangle(rectangle11.X + 19, rectangle11.Y, 18, 18);
																																			goto case 19;
																																		}
																																		goto IL_0741;
																																	case 77:
																																	{
																																		Rectangle p_10 = rectangle5;
																																		BattleBadgeViewModel p_11 = battleBadgeViewModel6;
																																		string text6 = battleBadgeViewModel6.Icon;
																																		BattleBadgeRenderer.EB6oRVgXcR(P_0, p_10, p_11, (text6 != null) ? ipqyV2j807L(text6) : null);
																																		x4GyVfp6fUo.Add((rectangle5, BattleBadgeRenderer.PnAoXVWQUW(battleBadgeViewModel6)));
																																		goto case 71;
																																	}
																																	case 131:
																																		x4GyVfp6fUo.Add((rectangle4, string.Join("\n", from b in battlePetCardViewModel.PortraitBadges.Skip(num6)
																																			select b.Tip)));
																																		goto IL_0741;
																																	case 154:
																																		num7 = 16;
																																		goto IL_16c7;
																																	case 1169:
																																		continue;
																																	case 28:
																																		goto IL_1229;
																																	case 130:
																																		goto IL_124f;
																																	case 179:
																																		goto IL_1283;
																																	case 69:
																																		goto IL_12a8;
																																	case 93:
																																		goto IL_12c6;
																																	case 132:
																																		goto IL_12e6;
																																	case 113:
																																		goto IL_1301;
																																	case 155:
																																		goto IL_1322;
																																	case 166:
																																		goto IL_133b;
																																	case 100:
																																		goto IL_1353;
																																	case 73:
																																		goto IL_136c;
																																	case 72:
																																		goto IL_1380;
																																	case 85:
																																		goto IL_138a;
																																	case 43:
																																	case 50:
																																		goto IL_13b3;
																																	case 45:
																																		goto IL_13c1;
																																	case 32:
																																		goto IL_13d0;
																																	case 16:
																																	case 57:
																																	case 86:
																																		goto IL_142c;
																																	case 46:
																																		goto IL_1454;
																																	case 88:
																																		goto IL_145a;
																																	case 53:
																																		goto IL_148c;
																																	case 137:
																																		goto IL_14b6;
																																	case 180:
																																		goto IL_14c7;
																																	case 23:
																																		goto IL_14d0;
																																	case 31:
																																		goto IL_151e;
																																	case 118:
																																		goto IL_152e;
																																	case 68:
																																		goto IL_1544;
																																	case 108:
																																		goto IL_1579;
																																	case 138:
																																		goto IL_15a2;
																																	case 143:
																																		goto IL_15a8;
																																	case 62:
																																		goto IL_15f0;
																																	case 145:
																																		goto IL_1610;
																																	case 111:
																																		goto IL_1617;
																																	case 91:
																																	case 97:
																																		goto IL_1639;
																																	case 6:
																																		goto IL_1694;
																																	case 142:
																																		goto IL_16c7;
																																	case 35:
																																		goto IL_16e1;
																																	case 49:
																																		goto IL_16e7;
																																	case 22:
																																		goto IL_1725;
																																	case 80:
																																		goto IL_1755;
																																	case 17:
																																		goto IL_17b4;
																																	case 60:
																																		goto IL_17c5;
																																	case 156:
																																		goto IL_17dd;
																																	case 109:
																																		goto IL_17fd;
																																	case 95:
																																		goto IL_180f;
																																	case 122:
																																		goto IL_182f;
																																	case 21:
																																		goto IL_1835;
																																	case 2:
																																		goto IL_183e;
																																	case 128:
																																		goto IL_1867;
																																	case 0:
																																		goto IL_1897;
																																	case 115:
																																		goto IL_18bf;
																																	case 83:
																																		goto IL_18cb;
																																	case 112:
																																		goto IL_191a;
																																	case 173:
																																		goto IL_196a;
																																	case 75:
																																		goto IL_19ae;
																																	case 47:
																																	case 149:
																																		goto IL_1a27;
																																	case 15:
																																		goto IL_1a4f;
																																	case 65:
																																		goto IL_1a84;
																																	case 188:
																																		goto IL_1ab1;
																																	case 99:
																																		goto IL_1acb;
																																	case 160:
																																		goto IL_1ad8;
																																	case 101:
																																		goto IL_1af7;
																																	case 4:
																																		goto IL_1b06;
																																	case 54:
																																		goto IL_1b2d;
																																	case 172:
																																		goto IL_1b6c;
																																	case 40:
																																		goto IL_1ba6;
																																	case 79:
																																		goto IL_1bda;
																																	case 30:
																																		goto IL_1c4c;
																																	case 5:
																																		goto IL_1c84;
																																	case 129:
																																		goto IL_1c9e;
																																	case 125:
																																		goto IL_1cbe;
																																	case 123:
																																		goto IL_1cc8;
																																	case 27:
																																		goto IL_1cd9;
																																	case 48:
																																		goto IL_1cfa;
																																	case 106:
																																		goto IL_1d31;
																																	case 121:
																																		goto IL_1d47;
																																	case 10:
																																		goto IL_1d5d;
																																	case 103:
																																		goto IL_1d9c;
																																	case 169:
																																		goto IL_1dbf;
																																	case 126:
																																		goto IL_1de0;
																																	case 18:
																																		goto IL_1e10;
																																	case 12:
																																		goto IL_1e2c;
																																	case 136:
																																		goto IL_1e89;
																																	case 64:
																																		goto IL_1e93;
																																	case 36:
																																		goto IL_1eba;
																																	case 24:
																																		goto IL_1ece;
																																	case 56:
																																		goto IL_1ee8;
																																	case 120:
																																		goto IL_1f0b;
																																	case 167:
																																		goto end_IL_010f;
																																	case 168:
																																		goto end_IL_1f2f;
																																	}
																																	break;
																																}
																																break;
																																IL_1639:
																																list = (from b in battlePetCardViewModel.Badges.Where(HVnyVWwjEBI)
																																	orderby b.Priority
																																	select b).ToList();
																																goto IL_17b4;
																																IL_180f:
																																if (text == null)
																																{
																																	goto IL_1835;
																																}
																																obj4 = ipqyV2j807L(text);
																																goto IL_08d4;
																																IL_1835:
																																obj4 = null;
																																goto IL_08d4;
																																IL_1694:
																																string text7 = BattleBadgeRenderer.PnAoXVWQUW(battleBadgeViewModel2);
																																if (text7.Length > 0)
																																{
																																	x4GyVfp6fUo.Add((rectangle, text7));
																																}
																																goto IL_16e7;
																																IL_17fd:
																																flag = battlePetCardViewModel.KnownTalentId == 0;
																																goto IL_089f;
																																IL_1610:
																																battleBadgeViewModel8 = battleBadgeViewModel4;
																																goto IL_1617;
																																IL_1617:
																																if ((object)battleBadgeViewModel3 != null)
																																{
																																	num7 = 10;
																																	goto IL_16c7;
																																}
																																num13 = 154;
																																goto IL_0a7a;
																																IL_16e7:
																																num++;
																																goto IL_183e;
																																IL_17c5:
																																rectangle = CardBadgeLayout.Slot(card, num, list.Count);
																																goto IL_0783;
																																IL_1579:
																																if (battlePetCardViewModel.PortraitBadges.Count > 2)
																																{
																																	goto IL_15a2;
																																}
																																int num15 = battlePetCardViewModel.PortraitBadges.Count;
																																goto IL_15df;
																																IL_15a2:
																																num15 = 1;
																																goto IL_15df;
																																IL_0783:
																																battleBadgeViewModel2 = list[num];
																																Rectangle p_12 = rectangle;
																																BattleBadgeViewModel p_13 = battleBadgeViewModel2;
																																string text8 = battleBadgeViewModel2.Icon;
																																BattleBadgeRenderer.EB6oRVgXcR(P_0, p_12, p_13, (text8 != null) ? ipqyV2j807L(text8) : null);
																																goto IL_1694;
																																IL_15df:
																																num6 = num15;
																																num13 = 153;
																																goto IL_0a7a;
																																IL_14c7:
																																obj2 = null;
																																goto IL_07be;
																																IL_13c1:
																																RWNyVQ7LExu(P_0, rectangle3);
																																goto IL_09eb;
																																IL_138a:
																																Rectangle p_14 = rectangle3;
																																BattleBadgeViewModel battleBadgeViewModel9 = battleBadgeViewModel7 with { HoverOnly = false };
																																BattleBadgeRenderer.EB6oRVgXcR(P_0, p_14, battleBadgeViewModel9, image);
																																goto IL_09eb;
																																IL_1380:
																																num9 = 10;
																																goto IL_14d0;
																																IL_1322:
																																if (battlePetCardViewModel.TalentIconPath == null)
																																{
																																	goto IL_133b;
																																}
																																goto IL_08f4;
																																IL_133b:
																																if (flag)
																																{
																																	goto IL_08f4;
																																}
																																num3 = 16;
																																goto IL_08fb;
																																IL_09c2:
																																if (num4 <= 0)
																																{
																																	return;
																																}
																																goto IL_12a8;
																																IL_16c7:
																																if (!battlePetCardViewModel.ShowTalentIcon())
																																{
																																	goto IL_16e1;
																																}
																																int num16 = 19;
																																goto IL_16f7;
																																IL_16e1:
																																num16 = 1;
																																goto IL_16f7;
																																IL_1755:
																																x4GyVfp6fUo.Add((rectangle6, $"其余 {num4} 个标记：\n" + string.Join("\n", values)));
																																return;
																																IL_16f7:
																																int num17 = num16;
																																rectangle8 = new Rectangle(rectangle11.Right - num17 - num7, rectangle11.Bottom - num7 - 1, num7, num7);
																																goto IL_1725;
																																IL_1725:
																																Rectangle p_15 = rectangle8;
																																BattleBadgeViewModel p_16 = battleBadgeViewModel8;
																																string text9 = battleBadgeViewModel8.Icon;
																																BattleBadgeRenderer.EB6oRVgXcR(P_0, p_15, p_16, (text9 != null) ? ipqyV2j807L(text9) : null);
																																goto IL_17dd;
																																IL_182f:
																																num = 0;
																																goto IL_183e;
																																IL_183e:
																																if (num >= num8)
																																{
																																	num4 = CardBadgeLayout.HiddenCount(list.Count);
																																	goto IL_09c2;
																																}
																																goto IL_17c5;
																																IL_17b4:
																																num8 = CardBadgeLayout.DirectCount(list.Count);
																																goto IL_182f;
																																IL_17dd:
																																x4GyVfp6fUo.Add((rectangle8, BattleBadgeRenderer.PnAoXVWQUW(battleBadgeViewModel8)));
																																goto IL_0844;
																																IL_09a2:
																																if (!battlePetCardViewModel.ShowTalentPlaceholder)
																																{
																																	goto IL_09dc;
																																}
																																imageAttributes = new ImageAttributes();
																																goto IL_124f;
																																IL_09dc:
																																PixelAlignedImageRenderer.Jl72jdLPgw(P_0, image, rectangle3);
																																goto IL_09eb;
																																IL_12a8:
																																rectangle6 = CardBadgeLayout.Slot(card, num8, list.Count);
																																goto IL_14b6;
																																IL_124f:
																																try
																																{
																																	imageAttributes.SetColorMatrix(HkkyVA0VOIC);
																																	PixelAlignedImageRenderer.Jl72jdLPgw(P_0, image, rectangle3, imageAttributes);
																																}
																																finally
																																{
																																	((IDisposable)imageAttributes)?.Dispose();
																																}
																																goto IL_09eb;
																																IL_07ea:
																																obj3 = null;
																																goto IL_07f0;
																																IL_1867:
																																num2 = 0;
																																goto IL_186d;
																																IL_186d:
																																if (num2 >= 3)
																																{
																																	goto IL_152e;
																																}
																																goto IL_0814;
																																IL_0814:
																																if (num2 < combatPanelLayout.YiLyHOdDqfh.Length)
																																{
																																	goto IL_087d;
																																}
																																goto IL_152e;
																																IL_087d:
																																rectangle2 = CardBadgeLayout.EquipmentSlot(card, combatPanelLayout.YiLyHOdDqfh[num2].TewyHEfiVah.R, num2);
																																goto IL_08c5;
																																IL_08c5:
																																text2 = battlePetCardViewModel.EquipmentIcons[num2];
																																goto IL_0944;
																															}
																															break;
																															IL_1897:
																															ClientThemeManager.epOy0cgQ5eb(P_0, p_7, p_3, battlePetCardViewModel.IsPlaceholder ? 18 : 0);
																															goto IL_0700;
																														}
																														break;
																														IL_18bf:
																														image2 = ipqyV2j807L(nWjy3lkLm0O);
																														goto IL_18cb;
																														IL_18cb:
																														if (image2 != null)
																														{
																															TransparentIconRenderer.PWZoZC29vC(P_0, p_7, nWjy3lkLm0O, image2, battlePetCardViewModel.IsDefeated);
																														}
																														goto IL_06c2;
																													}
																													break;
																												}
																												break;
																											}
																											break;
																										}
																										break;
																										IL_191a:
																										ClientSkinPalette.DrawAccent(P_0, r3, Color.FromArgb(23, 105, 170));
																										goto IL_0626;
																									}
																									break;
																								}
																								break;
																							}
																							break;
																						}
																						break;
																					}
																					break;
																					IL_1a27:
																					if (!ONLyV96LBwR())
																					{
																						goto IL_1a4f;
																					}
																					Color color10 = Color.FromArgb(39, 90, 98);
																					goto IL_1a59;
																					IL_1ab1:
																					Color color11 = ClientThemeManager.bqRy02uppba;
																					goto IL_1a48;
																					IL_1a59:
																					color2 = color10;
																					if (!ONLyV96LBwR())
																					{
																						goto IL_1ab1;
																					}
																					color11 = Color.FromArgb(54, 109, 115);
																					goto IL_1a48;
																					IL_1a4f:
																					color10 = ClientThemeManager.ekTy0NBjrv8;
																					goto IL_1a59;
																					IL_1a48:
																					color = color11;
																					goto IL_1a84;
																					IL_1a84:
																					linearGradientBrush = new LinearGradientBrush(new Rectangle(r2.X, r2.Y, r2.Width, 1), color2, color, LinearGradientMode.Horizontal);
																					goto IL_19ae;
																					IL_19ae:
																					try
																					{
																						SmoothingMode smoothingMode = P_0.SmoothingMode;
																						P_0.SmoothingMode = SmoothingMode.AntiAlias;
																						using (GraphicsPath path = ClientThemeManager.VCJy0O4OWI7(new Rectangle(r2.X, r2.Y, Math.Max(num12, 5), r2.Height), 2))
																						{
																							P_0.FillPath(linearGradientBrush, path);
																						}
																						P_0.SmoothingMode = smoothingMode;
																					}
																					finally
																					{
																						((IDisposable)linearGradientBrush)?.Dispose();
																					}
																					goto IL_053c;
																				}
																				break;
																				IL_1acb:
																				Color color12 = Color.Black;
																				goto IL_1cb7;
																				IL_1ad8:
																				if (num11 >= combatPanelLayout.f2IyHSrL5u0.Length)
																				{
																					goto IL_04c9;
																				}
																				goto IL_1af7;
																				IL_1af7:
																				skillRegionLayout = combatPanelLayout.f2IyHSrL5u0[num11];
																				goto IL_1b06;
																				IL_1b06:
																				rectangle9 = CardBadgeLayout.SkillRow(combatPanelLayout.iktyHGCL7YQ.R, skillRegionLayout.AuWygfcF2fW.R, num11);
																				goto IL_1b2d;
																				IL_1b2d:
																				p_4 = CardBadgeLayout.SkillRow(combatPanelLayout.iktyHGCL7YQ.R, skillRegionLayout.e2uyHbBP68Q.R, num11);
																				if (!string.IsNullOrEmpty(battlePetCardViewModel.SkillNames[num11]))
																				{
																					goto IL_1b6c;
																				}
																				goto IL_1bda;
																				IL_1b6c:
																				if (!string.IsNullOrEmpty(battlePetCardViewModel.SkillTips[num11]))
																				{
																					BSlylyvQPdt.Add((rectangle9, battlePetCardViewModel.SkillTips[num11]));
																				}
																				goto IL_1bda;
																				IL_1d31:
																				num11++;
																				continue;
																				IL_1bda:
																				Color color13;
																				if (battlePetCardViewModel.IsControlSkill[num11])
																				{
																					if (!ONLyV96LBwR())
																					{
																						goto IL_1cc8;
																					}
																					color13 = Color.FromArgb(255, 144, 137);
																				}
																				else
																				{
																					color13 = ((!battlePetCardViewModel.IsDamagingSkill[num11]) ? Color.FromArgb(30, 79, 138) : Color.FromArgb(138, 43, 18));
																				}
																				goto IL_1cd2;
																				IL_1ba6:
																				ClientThemeManager.MLCy0dJJM1f(P_0, battlePetCardViewModel.SkillNames[num11] ?? "", rectangle9, color3, P_4: false, point2.X, point2.Y);
																				goto IL_1c84;
																				IL_1cc8:
																				color13 = ClientThemeManager.qfDy0C9AOFC;
																				goto IL_1cd2;
																				IL_1cb7:
																				p_5 = color12;
																				goto IL_1c4c;
																				IL_1c4c:
																				ClientThemeManager.MLCy0dJJM1f(P_0, Readout(battlePetCardViewModel.SkillPpLabels[num11], showPercent), p_4, p_5, P_4: true, point3.X, point3.Y, battlePetCardViewModel.IsConversionTarget);
																				goto IL_1d31;
																				IL_1c9e:
																				if (battlePetCardViewModel.HighlightPp[num11])
																				{
																					goto IL_1cbe;
																				}
																				goto IL_1acb;
																				IL_1cbe:
																				color12 = ClientThemeManager.WuBy0XNRTbA;
																				goto IL_1cb7;
																				IL_1c84:
																				if (!battlePetCardViewModel.IsConversionTarget)
																				{
																					goto IL_1c9e;
																				}
																				color12 = color9;
																				goto IL_1cb7;
																				IL_1cd2:
																				color3 = color13;
																				goto IL_1cd9;
																				IL_1cd9:
																				num10 = battlePetCardViewModel.GetBlindCount(num11, out P_2);
																				if (num10 != 0)
																				{
																					goto IL_1cfa;
																				}
																				goto IL_1ba6;
																				IL_1cfa:
																				SkillBlindTextRenderer.OHkyd8weAuk(P_0, battlePetCardViewModel.SkillNames[num11] ?? "", num10, rectangle9, color3, point2.X, point2.Y, P_7: false, P_2);
																				goto IL_1c84;
																			}
																			break;
																			IL_1d47:
																			color8 = Color.FromArgb(115, 31, 165);
																			goto IL_04a7;
																			IL_1d5d:
																			if (!ONLyV96LBwR())
																			{
																				goto IL_1d47;
																			}
																			goto IL_048e;
																		}
																		break;
																	}
																	break;
																}
																break;
															}
															break;
														}
														break;
													}
													break;
												}
												break;
												IL_1de0:
												ClientThemeManager.oyPy0LG1BpL(P_0, Color.White, Rectangle.Inflate(rectangle10, -1, -1), ClientThemeManager.jxQy0F2LrfL() - 1);
												goto IL_0336;
												IL_031f:
												if (!ONLyV96LBwR())
												{
													goto IL_1de0;
												}
												goto IL_0336;
											}
											break;
											IL_1e2c:
											SkinArtworkCache.EZ3ylNicByL(P_0, new Rectangle(card.X + 3, card.Y + 3, card.Width - 7, 23));
											goto IL_030b;
										}
										break;
									}
									break;
								}
								break;
								IL_01fd:
								if (!battlePetCardViewModel.IsHighlighted)
								{
									goto IL_0248;
								}
								Color color14 = ClientThemeManager.eqEy0mk9blk;
								goto IL_0224;
								IL_0248:
								color14 = ((!flag2) ? ClientSkinPalette.Card : ClientSkinPalette.Selected);
								goto IL_0224;
								IL_021a:
								Color color15 = ClientSkinPalette.Edge;
								goto IL_025d;
								IL_025d:
								p_6 = color15;
								goto IL_026b;
								IL_022b:
								if (!battlePetCardViewModel.IsHighlighted)
								{
									goto IL_021a;
								}
								color15 = ClientSkinPalette.Accent;
								goto IL_025d;
								IL_0224:
								color5 = color14;
								goto IL_022b;
							}
							break;
						}
						break;
					}
					continue;
					IL_0130:
					if (P_1 >= Cards.Length)
					{
						goto IL_0154;
					}
					obj = Cards[P_1];
					goto IL_015a;
					end_IL_010f:
					break;
				}
				continue;
				end_IL_1f2f:
				break;
			}
		}
	}

	private static void RWNyVQ7LExu(Graphics P_0, Rectangle P_1)
	{
		GraphicsState gstate = P_0.Save();
		try
		{
			P_0.TranslateTransform(P_1.X, P_1.Y);
			P_0.ScaleTransform((float)P_1.Width / 24f, (float)P_1.Height / 24f);
			P_0.SmoothingMode = SmoothingMode.AntiAlias;
			using SolidBrush brush = new SolidBrush(Color.FromArgb(39, 59, 85));
			using SolidBrush brush2 = new SolidBrush(Color.FromArgb(88, 215, 225));
			using SolidBrush brush3 = new SolidBrush(Color.FromArgb(224, 128, 239));
			using Pen pen = new Pen(Color.FromArgb(255, 220, 129), 1.2f);
			P_0.FillEllipse(brush, 0, 0, 24, 24);
			P_0.FillEllipse(brush2, 2, 3, 9, 12);
			P_0.FillEllipse(brush2, 5, 12, 6, 8);
			P_0.FillEllipse(brush3, 13, 3, 9, 12);
			P_0.FillEllipse(brush3, 13, 12, 6, 8);
			P_0.DrawLine(pen, 12, 7, 12, 20);
			P_0.DrawLine(pen, 12, 8, 8, 3);
			P_0.DrawLine(pen, 12, 8, 16, 3);
			P_0.DrawEllipse(pen, 0.75f, 0.75f, 22.5f, 22.5f);
		}
		finally
		{
			P_0.Restore(gstate);
		}
	}

	private static void FNuyVN6mucr(Graphics P_0, Rectangle P_1, string P_2)
	{
		Image image = ipqyV2j807L(P_2);
		if (image != null)
		{
			PixelAlignedImageRenderer.Jl72jdLPgw(P_0, image, P_1);
		}
	}

	private static Image? ipqyV2j807L(string P_0)
	{
		if (NamedImageCache.iaAz6eqf2V(P_0, out Image image))
		{
			return image;
		}
		if (!OMZyV10dJNu.TryGetValue(P_0, out var value))
		{
			Image image2 = null;
			try
			{
				using FileStream stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, P_0.Replace('/', Path.DirectorySeparatorChar)));
				using Image original = Image.FromStream(stream);
				image2 = new Bitmap(original);
			}
			catch
			{
			}
			if (image2 != null)
			{
				OMZyV10dJNu[P_0] = image2;
			}
			return image2;
		}
		return value;
	}

	public BattlePetCardRenderer()
	{
		x4GyVfp6fUo = new List<(Rectangle, string)>();
		hn1yVzLnwOY = new List<(Rectangle, string)>();
		VZnylb8JZFS = new List<(Rectangle, string)>();
		BSlylyvQPdt = new List<(Rectangle, string)>();
		AQEylHbdxiQ = -1;
		beLyl0vef1p = -1;
		jf3ylKuBSj6 = ClientControlLayoutDefaults.j3xyH3CtlMi.Select((CombatPanelLayout c) => c.iktyHGCL7YQ.R).ToArray();
	}

	static BattlePetCardRenderer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		HkkyVA0VOIC = new ColorMatrix(new float[5][]
		{
			new float[5] { 0.299f, 0.299f, 0.299f, 0f, 0f },
			new float[5] { 0.587f, 0.587f, 0.587f, 0f, 0f },
			new float[5] { 0.114f, 0.114f, 0.114f, 0f, 0f },
			new float[5] { 0f, 0f, 0f, 1f, 0f },
			new float[5] { 0f, 0f, 0f, 0f, 1f }
		});
		OMZyV10dJNu = new Dictionary<string, Image>();
		PfbylPZo4nw = Color.FromArgb(122, 63, 143);
		Bi6ylGsMdhl = Color.FromArgb(127, 64, 0);
		iu9yl6VcqTQ = Color.FromArgb(255, 192, 127);
	}
}
