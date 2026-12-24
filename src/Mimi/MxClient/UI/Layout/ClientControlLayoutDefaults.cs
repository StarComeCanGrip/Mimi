using System.Drawing;
using Mimi.Deobfuscation;

namespace MxClient.UI.Layout;

internal static class ClientControlLayoutDefaults
{
	public static readonly Rectangle pVdyHd04ooa;

	public static readonly Rectangle khLyHYsv89Z;

	public static readonly Rectangle j3NyH470GU9;

	public static readonly Rectangle hCbyHesKAi1;

	public static readonly Rectangle xrfyHiqhFjH;

	public static readonly Rectangle N3WyHFrcT9o;

	public static readonly string cbxyH7ytgUm;

	public static readonly SkillButtonLayout[] nQ6yHniKxyw;

	public static readonly ToggleRegionLayout[] jkLyHa4fPe6;

	public static readonly CombatPanelLayout[] j3xyH3CtlMi;

	public static readonly (MxRect, string)[] FfTyHVTidn3;

	static ClientControlLayoutDefaults()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		pVdyHd04ooa = new MxRect(0, 0, 959, 30).R;
		khLyHYsv89Z = new MxRect(0, 30, 959, 559).R;
		j3NyH470GU9 = new MxRect(0, 589, 936, 23).R;
		hCbyHesKAi1 = new MxRect(2, 613, 953, 130).R;
		xrfyHiqhFjH = new MxRect(4, 615, 950, 128).R;
		N3WyHFrcT9o = new MxRect(0, 747, 959, 18).R;
		cbxyH7ytgUm = "[奶龙微端]亲爱的用户，进入定格状态成功。";
		nQ6yHniKxyw = new SkillButtonLayout[]
		{
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(2, 4, 63, 21),
				LDiygRLaMF3 = "刷新重登"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(65, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(71, 4, 63, 21),
				LDiygRLaMF3 = "更换房间"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(134, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(140, 4, 63, 21),
				LDiygRLaMF3 = "修复白屏"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(203, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(209, 4, 63, 21),
				LDiygRLaMF3 = "清除卡圈"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(272, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(209, 4, 63, 21),
				LDiygRLaMF3 = "清理缓存"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(272, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(278, 4, 63, 21),
				LDiygRLaMF3 = "优化内存"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(341, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(347, 4, 63, 21),
				LDiygRLaMF3 = "打开音乐"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(410, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "toolbutton",
				HJAygXl7XQ0 = new MxRect(416, 4, 63, 21),
				LDiygRLaMF3 = "收起拓展"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "sep",
				HJAygXl7XQ0 = new MxRect(479, 2, 6, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "check",
				HJAygXl7XQ0 = new MxRect(507, 5, 69, 19),
				LDiygRLaMF3 = "剧院免时"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "check",
				HJAygXl7XQ0 = new MxRect(582, 5, 67, 19),
				LDiygRLaMF3 = "自动回血"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "push",
				HJAygXl7XQ0 = new MxRect(655, 3, 64, 24),
				LDiygRLaMF3 = "宠物恢复"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "line",
				HJAygXl7XQ0 = new MxRect(723, 2, 3, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "combo",
				HJAygXl7XQ0 = new MxRect(730, 4, 72, 22),
				LDiygRLaMF3 = "102",
				B87ygNu51TB = new MxRect(733, 7, 50, 16)
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "push",
				HJAygXl7XQ0 = new MxRect(806, 3, 36, 24),
				LDiygRLaMF3 = "跳转"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "line",
				HJAygXl7XQ0 = new MxRect(846, 2, 3, 26),
				LDiygRLaMF3 = ""
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "push",
				HJAygXl7XQ0 = new MxRect(853, 3, 50, 24),
				LDiygRLaMF3 = "压防控"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "push",
				HJAygXl7XQ0 = new MxRect(907, 3, 50, 24),
				LDiygRLaMF3 = "压精力"
			},
			new SkillButtonLayout
			{
				RsXyghm5kTB = "check",
				HJAygXl7XQ0 = new MxRect(436, 5, 67, 19),
				LDiygRLaMF3 = "保持Q弹"
			}
		};
		jkLyHa4fPe6 = new ToggleRegionLayout[12]
		{
			new ToggleRegionLayout
			{
				TabName = "基础设置",
				qw3ygsFxW1V = new MxRect(0, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "计数助手",
				qw3ygsFxW1V = new MxRect(72, 589, 72, 23),
				foOygTYYTL0 = true
			},
			new ToggleRegionLayout
			{
				TabName = "对战助手",
				qw3ygsFxW1V = new MxRect(144, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "宠物助手",
				qw3ygsFxW1V = new MxRect(216, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "改模助手",
				qw3ygsFxW1V = new MxRect(288, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "娱乐助手",
				qw3ygsFxW1V = new MxRect(360, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "查询助手",
				qw3ygsFxW1V = new MxRect(432, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "回放助手",
				qw3ygsFxW1V = new MxRect(504, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "外观助手",
				qw3ygsFxW1V = new MxRect(576, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "折叠顶栏",
				qw3ygsFxW1V = new MxRect(648, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "联系对方",
				qw3ygsFxW1V = new MxRect(720, 589, 72, 23)
			},
			new ToggleRegionLayout
			{
				TabName = "加入社群",
				qw3ygsFxW1V = new MxRect(792, 589, 72, 23)
			}
		};
		j3xyH3CtlMi = new CombatPanelLayout[6]
		{
			new CombatPanelLayout
			{
				iktyHGCL7YQ = new MxRect(4, 615, 156, 128),
				FWlyH6RWU1T = true,
				iltyHoOFDUf = new MxRect(9, 618, 147, 15),
				YyvyHMj9pWa = "♀  [灵犀]  塞勒姆",
				f2IyHSrL5u0 = new SkillRegionLayout[4]
				{
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(9, 634, 60, 19),
						Hj2ygzDt4eB = "瑶阶惊鸿",
						e2uyHbBP68Q = new MxRect(70, 634, 43, 19),
						xweyHymdX5D = "4"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(9, 654, 60, 20),
						Hj2ygzDt4eB = "萦空咏叹",
						e2uyHbBP68Q = new MxRect(70, 654, 43, 20),
						xweyHymdX5D = "9",
						j8hyHg3qibm = true
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(9, 675, 60, 19),
						Hj2ygzDt4eB = "宣叙凝华",
						e2uyHbBP68Q = new MxRect(70, 675, 43, 19),
						xweyHymdX5D = "8"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(9, 695, 60, 19),
						Hj2ygzDt4eB = "璇花点韶",
						e2uyHbBP68Q = new MxRect(70, 695, 43, 19),
						xweyHymdX5D = "4"
					}
				},
				OO7yHx9vecA = new MxRect(114, 636, 40, 16),
				mOsyHcC9OUB = 88,
				sbPyHrxlQ4n = "88%",
				wB9yH5GME08 = new MxRect(114, 654, 40, 15),
				V1XyHLK41wK = "588",
				UEPyH8yVh1b = new TextRegionLayout
				{
					TewyHEfiVah = new MxRect(110, 671, 48, 43),
					GQ0yHukvZqL = "assets/watcher/pet_0.png"
				},
				YiLyHOdDqfh = new TextRegionLayout[3]
				{
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(77, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_0_0.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(104, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_0_1.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(131, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_0_2.png"
					}
				}
			},
			new CombatPanelLayout
			{
				iktyHGCL7YQ = new MxRect(163, 615, 156, 128),
				iltyHoOFDUf = new MxRect(168, 618, 147, 15),
				YyvyHMj9pWa = "♀  [不弃]  琴澜鸣鹤",
				f2IyHSrL5u0 = new SkillRegionLayout[4]
				{
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(168, 634, 60, 19),
						Hj2ygzDt4eB = "桂枻斫澜",
						e2uyHbBP68Q = new MxRect(229, 634, 43, 19),
						xweyHymdX5D = "10"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(168, 654, 60, 20),
						Hj2ygzDt4eB = "扬灵翩仙",
						e2uyHbBP68Q = new MxRect(229, 654, 43, 20),
						xweyHymdX5D = "12"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(168, 675, 60, 19),
						Hj2ygzDt4eB = "浮影撷秀",
						e2uyHbBP68Q = new MxRect(229, 675, 43, 19),
						xweyHymdX5D = "6"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(168, 695, 60, 19),
						Hj2ygzDt4eB = "平波鹤唳",
						e2uyHbBP68Q = new MxRect(229, 695, 43, 19),
						xweyHymdX5D = "12"
					}
				},
				OO7yHx9vecA = new MxRect(273, 636, 40, 16),
				mOsyHcC9OUB = 100,
				sbPyHrxlQ4n = "100%",
				wB9yH5GME08 = new MxRect(273, 654, 40, 15),
				V1XyHLK41wK = "676",
				UEPyH8yVh1b = new TextRegionLayout
				{
					TewyHEfiVah = new MxRect(269, 671, 48, 43),
					GQ0yHukvZqL = "assets/watcher/pet_1.png"
				},
				YiLyHOdDqfh = new TextRegionLayout[3]
				{
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(236, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_1_0.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(263, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_1_1.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(290, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_1_2.png"
					}
				}
			},
			new CombatPanelLayout
			{
				iktyHGCL7YQ = new MxRect(322, 615, 155, 128),
				iltyHoOFDUf = new MxRect(327, 618, 146, 15),
				YyvyHMj9pWa = "♂  [灵犀]  寂夜魔王",
				f2IyHSrL5u0 = new SkillRegionLayout[4]
				{
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(327, 634, 60, 19),
						Hj2ygzDt4eB = "呼星唤魅",
						e2uyHbBP68Q = new MxRect(388, 634, 42, 19),
						xweyHymdX5D = "12"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(327, 654, 60, 20),
						Hj2ygzDt4eB = "寂愁不寐",
						e2uyHbBP68Q = new MxRect(388, 654, 42, 20),
						xweyHymdX5D = "6"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(327, 675, 60, 19),
						Hj2ygzDt4eB = "堕魂冥焰",
						e2uyHbBP68Q = new MxRect(388, 675, 42, 19),
						xweyHymdX5D = "10"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(327, 695, 60, 19),
						Hj2ygzDt4eB = "漆骨生花",
						e2uyHbBP68Q = new MxRect(388, 695, 42, 19),
						xweyHymdX5D = "10"
					}
				},
				OO7yHx9vecA = new MxRect(431, 636, 40, 16),
				mOsyHcC9OUB = 100,
				sbPyHrxlQ4n = "100%",
				wB9yH5GME08 = new MxRect(431, 654, 40, 15),
				V1XyHLK41wK = "661",
				UEPyH8yVh1b = new TextRegionLayout
				{
					TewyHEfiVah = new MxRect(428, 671, 48, 43),
					GQ0yHukvZqL = "assets/watcher/pet_2.png"
				},
				YiLyHOdDqfh = new TextRegionLayout[3]
				{
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(395, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_2_0.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(422, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_2_1.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(449, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_2_2.png"
					}
				}
			},
			new CombatPanelLayout
			{
				iktyHGCL7YQ = new MxRect(480, 615, 156, 128),
				iltyHoOFDUf = new MxRect(485, 618, 147, 15),
				YyvyHMj9pWa = "♀  [灵犀]  弥迹辛西娅",
				f2IyHSrL5u0 = new SkillRegionLayout[4]
				{
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(485, 634, 60, 19),
						Hj2ygzDt4eB = "瑰姿沐兰",
						e2uyHbBP68Q = new MxRect(546, 634, 43, 19),
						xweyHymdX5D = "6"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(485, 654, 60, 20),
						Hj2ygzDt4eB = "皓彩泽芳",
						e2uyHbBP68Q = new MxRect(546, 654, 43, 20),
						xweyHymdX5D = "12"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(485, 675, 60, 19),
						Hj2ygzDt4eB = "含英游仙",
						e2uyHbBP68Q = new MxRect(546, 675, 43, 19),
						xweyHymdX5D = "12"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(485, 695, 60, 19),
						Hj2ygzDt4eB = "星临苏物",
						e2uyHbBP68Q = new MxRect(546, 695, 43, 19),
						xweyHymdX5D = "8"
					}
				},
				OO7yHx9vecA = new MxRect(590, 636, 40, 16),
				mOsyHcC9OUB = 100,
				sbPyHrxlQ4n = "100%",
				wB9yH5GME08 = new MxRect(590, 654, 40, 15),
				V1XyHLK41wK = "698",
				UEPyH8yVh1b = new TextRegionLayout
				{
					TewyHEfiVah = new MxRect(586, 671, 48, 43),
					GQ0yHukvZqL = "assets/watcher/pet_3.png"
				},
				YiLyHOdDqfh = new TextRegionLayout[3]
				{
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(553, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_3_0.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(580, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_3_1.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(607, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_3_2.png"
					}
				}
			},
			new CombatPanelLayout
			{
				iktyHGCL7YQ = new MxRect(639, 615, 156, 128),
				iltyHoOFDUf = new MxRect(644, 618, 147, 15),
				YyvyHMj9pWa = "♀  [形影]  厄影潘多拉",
				f2IyHSrL5u0 = new SkillRegionLayout[4]
				{
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(644, 634, 60, 19),
						Hj2ygzDt4eB = "魔能初现",
						e2uyHbBP68Q = new MxRect(705, 634, 43, 19),
						xweyHymdX5D = "6"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(644, 654, 60, 20),
						Hj2ygzDt4eB = "魇梦哀歌",
						e2uyHbBP68Q = new MxRect(705, 654, 43, 20),
						xweyHymdX5D = "12"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(644, 675, 60, 19),
						Hj2ygzDt4eB = "湮沦暗涌",
						e2uyHbBP68Q = new MxRect(705, 675, 43, 19),
						xweyHymdX5D = "10"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(644, 695, 60, 19),
						Hj2ygzDt4eB = "缚影漩涡",
						e2uyHbBP68Q = new MxRect(705, 695, 43, 19),
						xweyHymdX5D = "12"
					}
				},
				OO7yHx9vecA = new MxRect(749, 636, 40, 16),
				mOsyHcC9OUB = 100,
				sbPyHrxlQ4n = "100%",
				wB9yH5GME08 = new MxRect(749, 654, 40, 15),
				V1XyHLK41wK = "653",
				UEPyH8yVh1b = new TextRegionLayout
				{
					TewyHEfiVah = new MxRect(745, 671, 48, 43),
					GQ0yHukvZqL = "assets/watcher/pet_4.png"
				},
				YiLyHOdDqfh = new TextRegionLayout[3]
				{
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(712, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_4_0.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(739, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_4_1.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(766, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_4_2.png"
					}
				}
			},
			new CombatPanelLayout
			{
				iktyHGCL7YQ = new MxRect(798, 615, 156, 128),
				iltyHoOFDUf = new MxRect(803, 618, 147, 15),
				YyvyHMj9pWa = "♂  [灵犀]  巴哈姆特",
				f2IyHSrL5u0 = new SkillRegionLayout[4]
				{
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(803, 634, 60, 19),
						Hj2ygzDt4eB = "山止川行",
						e2uyHbBP68Q = new MxRect(864, 634, 43, 19),
						xweyHymdX5D = "6"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(803, 654, 60, 20),
						Hj2ygzDt4eB = "飞霰流虹",
						e2uyHbBP68Q = new MxRect(864, 654, 43, 20),
						xweyHymdX5D = "12"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(803, 675, 60, 19),
						Hj2ygzDt4eB = "气蕴沧溟",
						e2uyHbBP68Q = new MxRect(864, 675, 43, 19),
						xweyHymdX5D = "10"
					},
					new SkillRegionLayout
					{
						AuWygfcF2fW = new MxRect(803, 695, 60, 19),
						Hj2ygzDt4eB = "腾蛟游龙",
						e2uyHbBP68Q = new MxRect(864, 695, 43, 19),
						xweyHymdX5D = "12"
					}
				},
				OO7yHx9vecA = new MxRect(908, 636, 40, 16),
				mOsyHcC9OUB = 100,
				sbPyHrxlQ4n = "100%",
				wB9yH5GME08 = new MxRect(908, 654, 40, 15),
				V1XyHLK41wK = "699",
				UEPyH8yVh1b = new TextRegionLayout
				{
					TewyHEfiVah = new MxRect(904, 671, 48, 43),
					GQ0yHukvZqL = "assets/watcher/pet_5.png"
				},
				YiLyHOdDqfh = new TextRegionLayout[3]
				{
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(871, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_5_0.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(898, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_5_1.png"
					},
					new TextRegionLayout
					{
						TewyHEfiVah = new MxRect(925, 715, 24, 24),
						GQ0yHukvZqL = "assets/watcher/equip_5_2.png"
					}
				}
			}
		};
		FfTyHVTidn3 = new(MxRect, string)[3]
		{
			(new MxRect(580, 750, 82, 13), "星云天气:3回合"),
			(new MxRect(670, 750, 62, 13), "暴击比=1:0"),
			(new MxRect(740, 750, 215, 13), "对方:顾临渊(2826997494)  守护兽:+39 ")
		};
	}
}
