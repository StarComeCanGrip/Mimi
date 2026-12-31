# Mimi · 奶龙微端 78.91

**本项目以学习和技术交流为主。** 维护者分享源码，供大家研究 Windows 桌面开发、对战数据分析和 AI 终端接入。维护者不销售本软件，也不以此盈利。

本项目是基于乘物游心「天机微端」修改的 Windows 桌面微端，包含恢复的原程序代码及后续修改，并非游戏官方产品。详见[原作者致谢](docs/致谢乘物游心.txt)。

**修改后的代码须开源。** 据维护者转述，这是原作者对修改版提出的要求。维护者的 MIT 许可只覆盖其有权许可的贡献，不是整个微端的统一许可证。详见[许可与来源说明](docs/许可与来源说明.md)。

## 为什么实时选招改用本地模型

最初我们试过让在线大语言模型（LLM）逐回合选招。每回合把双方阵容、技能规则和当前局面发过去，等它回答该点哪个技能、该换哪只宠物。**实战里最先卡住的是首字延迟。** 有时对局已经进入选招倒计时，模型的第一个字还没回来。即便只要求它回复一个技能编号，也省不掉前面的等待。靠这条路线做实时推荐，跟不上对战节奏。

现在实时对战主推 **AI 助手 → 灿灿号 · 本地模型**。准备好权重后，选招全程在本机完成，无需 API Key。实际耗时取决于硬件、局面复杂度和搜索次数。

### 灿灿号怎么选招

灿灿号借鉴了 AlphaZero 的自我博弈和树搜索思路。洛克王国里，双方先各自选好动作，再按先手值和速度结算。这一点直接决定了搜索怎么做。

1. **列出双方能做的动作。** [战斗模拟器](src/Mimi/MxClient/Core/Combat/Simulation/BattleSimulation.cs)根据双方阵容、精力、PP、控制状态和换宠限制，列出各自能用的技能和可换上的宠物。
2. **估计哪些选择值得多算。** [策略与价值网络](tests/CombatRecoveryChecks/Simulation/Zero/team_train.py)同时看场上对位和后排阵容，给出各动作的初始偏好和当前局面的胜负估计。
3. **让双方同时选招，向后推演。** [树搜索](src/Mimi/MxClient/Core/Combat/Simulation/Zero/ZeroSearch.Tree.cs)让双方在看不到对方本回合选择的情况下各选一个动作，再模拟先后手、伤害波动、控制、换宠和后续回合。微端默认每次推荐搜索 4,096 次，最后给出一个技能或换宠建议。

当前的混合模型用了两层注意力。第一层把双方最多 12 只宠物放在一起，学习场上对位、后排接替和队友配合。第二层从我方当前出战宠物的角度，结合对手各个技能槽的剩余 PP，判断哪些招式最值得留意。

举个例子，同样是让海芙约特和对手互耗，如果后排有能给它回血的队友，保住它就可能换来第二次上场的机会。换一套没有续航的阵容，这笔交换就可能亏。训练时让模型从整局胜负里学习这种差别。

### 怎么训练和检查退步

离线训练用 CUDA 并行跑[六对六自我博弈](tests/CombatRecoveryChecks/Simulation/Zero/ZeroGpuSelfPlay.cs)，用搜索产生的动作分布和整局胜负[训练网络](tests/CombatRecoveryChecks/Simulation/Zero/unified_fit.py)。还会从同一局面固定对手的选择，尝试我方的两种出招，分别打到终局，比较哪种选择更有利。

添加宠物或技能时，先扩展模型词表，检查旧局面的预测有没有意外变化。续训时混入历史对局，保留全参数训练。候选模型还要与现役模型用同一批新阵容换边对打，分别检查全宠池、旧阵容和当期系别。未通过验收的候选保留供复查。

模拟器的规则覆盖和面板估计会影响推荐。遇到明显不合理的选择，可以先用[离线对线测试](tests/CombatRecoveryChecks/对线测试.md)核对先手、伤害、PP 和状态持续时间。模拟胜率仅供比较版本。

## 源码导航

按功能查找文件请看[主程序目录导读](docs/主程序目录导读.md)。

重构前先看[业务需求与验收清单](docs/business-requirements.md)和[模块依赖、迁移顺序与本地对照方法](docs/migration-architecture.md)。

| 目录 | 用途 |
| --- | --- |
| `src/Mimi` | Windows Forms 主程序、战斗模型、战报和界面 |
| `src/Mimi/MxClient/UI/AI` | AI 助手、推荐控制台与人机对弈入口 |
| `src/Mimi/MxClient/Core/Combat` | 战斗状态、规则、结算、推荐与本地模拟 |
| `src/Mimi/MxClient/UI/BattleAssistant` | 宠物标记、条件提示和卡片显示 |
| `src/Mimi/MxClient/UI/Rendering` | 动画、文字和控件绘制 |
| `src/Mimi.Security` | 原工程引用的安全组件源码 |
| `src/ReplayVideoWorker` | 独立的视频封装进程 |
| `content/replay-video` | 回放导出脚本和页面源码，不含播放器二进制与游戏素材 |
| `tests`、`scripts`、`tools` | 检查项目、构建脚本和维护工具 |

## 可选的在线 AI 与 Skill

在线推荐入口仍然保留。选择 DeepSeek V4 Flash 或配置 Claude Code、OMP `pi` 等终端后，选招规则和当局数据可能发给所配置的模型服务并产生费用。接入方法见 [AI 终端接入与离线回放](docs/AI终端接入.md)。

在线选招用的 [mimi-battle-turn](.agents/skills/mimi-battle-turn/SKILL.md) 提供[宠物和场地资料](.agents/skills/mimi-battle-turn/references/index.md)及[连招条件](.agents/skills/mimi-battle-turn/references/combos.json)。修改嵌入规则后需重新编译并重启微端。新增资料需在 [Mimi.csproj](src/Mimi/Mimi.csproj) 中登记。修改提示词不会更新灿灿号的模型权重。

## 训练源码和模型权重

[战斗模拟与训练代码](tests/CombatRecoveryChecks/Simulation/Zero/)和[配招表](src/Mimi/MxClient/Core/Combat/Simulation/Zero/TrainingMoves.json)随源码提供。仓库不分发模型权重。项目引用的内置 `league38.net` 和可选的 `Models/*.net` 需在本地另行准备。训练方法见[自博弈训练说明](docs/zero-selfplay-training.md)。

## 构建边界

原工程面向 Windows x64，使用 .NET 8 SDK 和 C# 12。这个包不是可运行的微端，也不能直接构建整个解决方案。可以从独立的回放工作进程开始：

```powershell
dotnet build .\src\ReplayVideoWorker\ReplayVideoWorker.csproj -c Release
```

主程序和安全组件的项目文件保留原引用。依赖目录中的 DLL、图标及品牌图片、内嵌运行时资源、安全组件的二进制资源、游戏数据库、SWF 和视频运行环境均未打包。请对照两个项目文件核对各项来源和使用许可。战斗标记内嵌图片已替换为空资源接口，宿主仍可按原逻辑读取本地提供的外部图片。

历史文档中的完整安装包说明不代表这些内容已随本源码包分发。不要把本机的账号配置、证书、日志、抓包、回放或整个运行目录提交到公开仓库。

