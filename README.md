# Mimi · 奶龙微端 78.91

**本项目以学习和技术交流为主。** 维护者分享源码，供大家研究 Windows 桌面开发、对战数据分析和 AI 终端接入。维护者不销售本软件，也不以此盈利。

本项目是基于乘物游心「天机微端」修改的 Windows 桌面微端，包含恢复的原程序代码及后续修改，并非游戏官方产品。详见[原作者致谢](docs/致谢乘物游心.txt)。

**修改后的代码须开源。** 据维护者转述，这是原作者对修改版提出的要求。维护者的 MIT 许可只覆盖其有权许可的贡献，不是整个微端的统一许可证。详见[许可与来源说明](docs/许可与来源说明.md)。

## 对战 Skill 需要自行调试

仓库附带实时选招 Skill [mimi-battle-turn](.agents/skills/mimi-battle-turn/SKILL.md)。**请根据自己的阵容、配招和实战表现调整规则。** 建议先用本地推荐或手动选招核对几个关键回合，再决定是否启用联动。

- 通用选招规则在 [SKILL.md](.agents/skills/mimi-battle-turn/SKILL.md)。宠物、天气和技能的专项说明可从[资料索引](.agents/skills/mimi-battle-turn/references/index.md)查找，连招条件在 [combos.json](.agents/skills/mimi-battle-turn/references/combos.json)。
- 主程序在编译时嵌入规则。修改后需重新构建主程序并重启微端。新增宠物资料时，还要在 [Mimi.csproj](src/Mimi/Mimi.csproj) 中登记对应的资源名。
- [离线对线测试](tests/CombatRecoveryChecks/对线测试.md) 可比较俄尔对不同原阵位的协奏进度，以及阿努内战的先后手、四槽 PP 和反制路线。
- 实时选招优先使用 DeepSeek V4 Flash，用户填写 API key 即可，Base URL 默认 DeepSeek 官方地址。Claude Code 与 OMP `pi` 可作为自定义终端。启用后会把选招规则和当局数据发给配置的模型服务，可能消耗额度。见 [AI 终端接入与离线回放](docs/AI终端接入.md) 和 [使用说明](docs/使用说明.txt)。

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

## AI 对战接口

实时选招优先使用 DeepSeek V4 Flash，用户只需填写 API key，Base URL 默认 DeepSeek 官方地址。key 在本机当前 Windows 用户下加密保存。Claude Code、OMP `pi`、请求格式与安全复核见 [AI 接口与接入说明](docs/AI终端接入.md)。

## 灿灿号训练

[战斗模拟与训练代码](tests/CombatRecoveryChecks/Simulation/Zero/)和[配招表](src/Mimi/MxClient/Core/Combat/Simulation/Zero/TrainingMoves.json)随源码提供。仓库不分发模型权重。项目引用的内置 `league38.net` 和可选的 `Models/*.net` 需在本地另行准备。训练方法见[自博弈训练说明](docs/zero-selfplay-training.md)。

## 构建边界

原工程面向 Windows x64，使用 .NET 8 SDK 和 C# 12。这个包不是可运行的微端，也不能直接构建整个解决方案。可以从独立的回放工作进程开始：

```powershell
dotnet build .\src\ReplayVideoWorker\ReplayVideoWorker.csproj -c Release
```

主程序和安全组件的项目文件保留原引用。依赖目录中的 DLL、图标及品牌图片、内嵌运行时资源、安全组件的二进制资源、游戏数据库、SWF 和视频运行环境均未打包。请对照两个项目文件核对各项来源和使用许可。战斗标记内嵌图片已替换为空资源接口，宿主仍可按原逻辑读取本地提供的外部图片。

历史文档中的完整安装包说明不代表这些内容已随本源码包分发。不要把本机的账号配置、证书、日志、抓包、回放或整个运行目录提交到公开仓库。

