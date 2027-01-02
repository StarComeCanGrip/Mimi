# Mimi 双路 AI 接入与回放

实时端负责选招，全局端负责跨回合战术。两路可以共用一个终端，也可以分别使用不同的 CLI、模型或本地程序。默认保持本地推荐。开启 AI 后，实时端无需等全局端返回。

## 默认优先 DeepSeek

没有配置自定义 `turn` 或 `strategy` 终端时，Mimi 优先直连 DeepSeek V4 Flash。启用 AI 推荐时只需填写个人 DeepSeek API key，Base URL 固定为 `https://api.deepseek.com`。选择 Flash 是为了让实时回合尽量跟上游戏节奏。配置了自定义终端后，自定义终端优先。

DeepSeek harnessless（DSHN）不需要 Codex、Claude、OMP/pi 或 CC Switch 作为中间层。API key 由 Windows 当前用户 DPAPI 加密后保存在 `%LOCALAPPDATA%\Mimi\deepseek-key.bin`，不会写进 `tianji.config`、`advice.json`、命令行或日志。启用 AI 时确认框会说明实际 provider。

## 配置入口

DeepSeek 默认不需要创建配置文件。开启「AI推荐」时填写 API key，Base URL 自动使用官方地址。key 经当前 Windows 用户 DPAPI 加密后保存，重启后继续使用。Claude Code 或 OMP `pi` 作为自定义 CLI 时，才需要配置 `%LOCALAPPDATA%\Mimi\advice.json`。确认框会显示两路程序和参数。修改文件后需要关闭再开启推荐，配置不会热切换。

```json
{
  "turn": {
    "file": "D:\\Tools\\fast-ai.exe",
    "args": ["--quiet"],
    "format": "prompt"
  },
  "strategy": {
    "file": "D:\\Tools\\python.exe",
    "args": ["D:\\Mimi\\scripts\\advice_adapter.py", "D:\\Tools\\planner.exe", "--quiet"],
    "format": "json"
  }
}
```

- 未配置自定义 CLI 时，DeepSeek 直连承担实时选招和全局分析，不需要安装或登录 Codex。两路 CLI 都配置后也可完全脱离 DeepSeek。自定义配置不完整时，缺少的一路仍可使用 Codex CLI。配置无效时拒绝启用，运行时出错保留本地判断。
- `file` 是现有 .exe 的绝对路径，`args` 每项为一个参数，无需额外引号。工作目录为程序所在目录。脚本通过解释器启动。微端不拼接 shell 命令，不展开路径变量。程序应支持无窗口、非交互调用。
- 只使用可信程序。外部程序以当前用户权限运行，自己管理模型、认证、工具权限和数据留存。参数会出现在确认框和进程命令行，请勿写入密钥。建议关闭终端的工具调用、联网搜索和自动读取工作区功能。两路可能并发，需能处理独立会话。

## 标准输入和输出

每个请求启动一个进程。微端向标准输入写入 UTF-8 并关闭输入。读取至 EOF。返回单个 UTF-8 JSON 对象后正常退出，退出码为 0。整个标准输出最多 1024 个字符，诊断信息写到标准错误。不要附带 Markdown、进度或其他日志。

内置 Codex 使用 `model_reasoning_effort="high"`。外部终端格式会收到进程环境变量 `MIMI_REASONING_EFFORT=high`。第三方终端需把它映射到相应模型参数，或在 `args` 中填写该终端支持的高推理强度选项。DeepSeek V4 Flash 快速档使用 `thinking=disabled`，优先保障回合时限。

`format` 默认是 `json`，输入为一个对象。用 `prompt` 时直接接收完整提示词，最后一行是局面 JSON。两种模式的输出相同。可改写 [Python 适配器](../scripts/advice_adapter.py)，其中演示了把结构化请求转发给读取提示词的 CLI，并处理 Markdown 代码块。

## Claude Code、OMP `pi` 和 DeepSeek harnessless

### Claude Code

Claude Code 可通过自定义终端接入。让适配器以非交互模式调用 `claude`，将 Mimi 提示词传入 stdin，并要求只输出 Mimi 的 JSON。Claude Code 的可执行文件、print 模式和 JSON 输出参数会随安装方式变化，先用本机 `claude --help` 核实。若 CLI 结果带有状态包装或 Markdown，适配器应提取答案对象后再输出。不要启用代码修改、shell 或联网工具。

Claude Code 认证由 Claude Code 自己管理。不要把 Anthropic key 填入 Mimi 的 `advice.json` 或命令行参数。外部终端进程以当前 Windows 用户权限运行。

### OMP `pi`

OMP 的 `pi` 也可作为自定义终端。通过适配器以非交互方式调用 `pi`，把 Mimi 的 prompt 交给当前配置的 model/provider，再将模型响应规范成 Mimi 期待的单个 JSON 对象。`pi` 的启动选项和 provider 设置由本机安装版本决定，使用 `pi --help` 及对应 provider 文档确认。

Mimi 终端配置要求 `file` 指向现有 `.exe`。如果本机 `pi` 入口是 `.cmd` 或 shell 函数，不要把它直接填入 `file`。可使用一个可信的 `.exe` 包装程序，再由它安全启动 pi CLI。包装程序应分离 stdout 与 stderr，不接收任意模型生成的命令，也不打开工具权限。

### DeepSeek harnessless（DSHN）

这是推荐的实时路径。在微端打开「AI推荐」并输入个人 DeepSeek API key 即可。Base URL 固定为 `https://api.deepseek.com`，实时模型固定为 `deepseek-v4-flash`，不需要安装 Codex CLI、配置 CC Switch 或编辑 `advice.json`。

Mimi 使用 DeepSeek Chat Completions API，并设置 `response_format` 为 JSON object、`thinking` 为 disabled。提示词包含本局战斗规则和状态，schema 中的 `slot` 枚举只允许本回合动作。格式无效时会请求纠正一次，动作仍会经过本地安全复核。正常返回仍可能被拒绝，Mimi 不会执行越界动作。

核心请求形状如下，Mimi 会填入完整 prompt 和按局面生成的动作 schema：

```json
{
  "model": "deepseek-v4-flash",
  "thinking": {"type": "disabled"},
  "response_format": {"type": "json_object"},
  "messages": [
    {"role": "system", "content": "遵循战斗规则，只返回允许的 JSON 动作"},
    {"role": "user", "content": "Mimi 生成的规则与当前战斗状态"}
  ]
}
```

响应时间与效果取决于模型服务、网络、提示词长度和账户额度。优先使用 DeepSeek 是速度取舍，不代表每次策略都是最优。DeepSeek 官方接口文档见[模型与价格](https://api-docs.deepseek.com/quick_start/pricing)、[JSON 输出](https://api-docs.deepseek.com/guides/json_mode)和[思考模式](https://api-docs.deepseek.com/guides/thinking_mode)。

| JSON 输入字段 | 含义 |
| --- | --- |
| version | 当前为 1 |
| role | turn 或 strategy |
| reasoningEffort | 两路均请求 high，实际支持取决于终端和模型 |
| instructions | 主 Skill、按角色加载的专精与输出要求 |
| context.Battle | 双方前台排在各自数组首项，Index 是原阵位，Round 从 0 起。OpeningPlan 是最近仍有效的全局计划，可能缺失 |
| context.Battle.Mine[].PanelSpeed、Panel | 背包实测速度和物攻 Attack、物防 Defense、魔攻 MagicAttack、魔防 MagicDefense。按本方阵位、种类、等级和技能顺序匹配，缺项保留未知 |
| 双方宠物的 MaxSpeedEstimate、CrystalExcited | 100 级满速面板估值和水晶自身激发态。缺失代表未知。战斗中的形态加成另计 |
| context.Battle.Forecast.SpeedOrder | 双方前台同先手时的速度比较，已计速度等级和确认的磁能激发。激发态按（面板速度 + 150）× 等级倍率取整，双方同满速时顺序未定 |
| context.Battle.Forecast.Intent | 当前对手最近至多四轮首个疑似主动招 Recent、主猜技能编号 Likely、依据 Basis 和备选 Alternatives。证据不足时省略 Likely |
| context.Battle.Forecast.Orpheus | 俄尔的抢杀、保命或对速判断。Scales 按敌招基础先手列出我方技能结算后的层数，8 表示协奏，流徵括号内为未先受伤且命中的分支 |
| context.SkillRules、TalentRules | 已展开的技能与觉醒血脉资料 |
| context.MirrorPairs | 按同种存活宠物配对的双方原阵位。没有匹配时省略 |
| context.Combos、SwitchLines | 可选的前台和接场路线 |
| context.MineVsRival、RivalVsMine | 双向属性克制 |
| schema | 本请求的输出 JSON Schema，实时端的 slot 枚举已按局面生成 |

实时端只能选择 `AllowedSlots` 中的正整数或 `AllowedSwitches` 中阵位的负数。理由建议 18 字以内，最多 24 字。例如换入我方三号位时返回

```json
{"slot":-3,"reason":"接住控制，保留后排反制"}
```

全局端只给 120 字以内的条件计划，例如

```json
{"plan":"留我方五号阿努断敌方典籍，若队友能安全击倒就保留阿努。敌俄尔仍在，避免让六号位送协奏。"}
```

文本使用字母、数字和常用中文标点，勿含换行。字段数量、类型、可选动作和当前战况都会复核。全局回复没有操作权限。外部终端收到的局面与内置 Codex 共用同一份投影，不附本地出招、账号、昵称、历史战报或对局时间戳。

若当前局面是水晶 295 速并已觉醒激发，速度等级为 0，按 445 与阿努满速估值 386 比较。同为 10 先手时可以争取在典籍前行动，9 先手荷旋仍要防典籍。梦境、强制行动和技能先手修正单独核对。被赋予的电子和额外耗 PP 都不能证明自身激发。

## 调度与取消

AI 联动开启后在当前窗口跨局保持。每局结束时清除本局预约和待执行的点选，手动进入下一局后自动恢复联动。需要自动匹配时使用「AI挂机」。点击「停止联动」可随时关闭，重启微端后默认关闭。

联动通过现有的战斗快照接收事件。完整战报结算后可预选，首轮资源加载确认或选招开放通知到达后可执行普通动作。阵亡补位在完整战报确认阵亡且允许换宠后可执行。实时结果先到就缓存，后到则复核最新快照后立即尝试点选。全局计划回调不触发点选。

每条对战通知最多触发一次常规点选。只有操作栏明确返回 Waiting 或 SelectionBarClosed 时，才通过已有的应急预约检查在同一回合补点。每次复核对局、回合、双方出战位、技能或换宠目标和可用性。手动预约优先，停止联动或建议失效时清除 AI 预约。Unavailable 会结束预约，等待新的有效对战通知。AI 只点选操作栏，直接应急提交由用户手动触发。已点选、已手动选择或返回结果不明时禁止重复提交。补位按阵亡位置单独计次。

- 加载或上一轮战报结算后提前推理。开栏后复核预选，局面一致就沿用原请求。已提交、已确认、进入结算、换宠、进入新回合或对局结束时撤销失效的实时请求。短暂隐藏显示不取消有效请求。
- AI 联动和挂机等待实时选招时，控制台的「本地参考」不参与点选。预选过期或回复未通过复核时，按最新局面重新请求一次。开栏后约 8 秒仍在等待且有安全可执行的本地动作时，使用该动作。重算不延长等待时间。模型调用失败或重算仍无效时也只执行通过复核的本地动作。唯一替补直接换入。
- 在控制台查看「已点选」一行，核对实际技能或换宠目标、建议来源及本地回退原因。仅开启推荐时，仍可用「执行推荐」手动点选当前显示的建议。
- 每局结束后在可安全读取背包的空闲阶段刷新队伍。开局直接使用能匹配的近期数据，缺失时照常推理。背包面板或前台水晶形态变化时重新评估未提交的决策。重复收到相同面板不会重复请求。
- 全局端启动前合并 250 毫秒内的变化。新局、存活阵容、配招、血脉或协奏改变会重新规划。已知技能槽耗空或恢复、跨越四分之一血线立即撤销过期计划，这类变化合并到距上次请求至少 3 回合时再算。规划失败后同样间隔重试。已提交本轮操作时可以继续规划，关闭 AI 或结束对局时取消。
- 计划按对局和请求版本隔离。更新不会回头改已提交的行动。实时端根据当前威胁、PP 与实际换入成本独立决定。接口不开放点击、命令执行或远程监听端口。

## 离线验证

在仓库根目录执行，需要 .NET 8、Windows 和微端本地 data 资料。最后一个命令默认读取本机成品对局 JSON，也可在参数末尾指定目录。

```powershell
dotnet build src/Mimi/Mimi.csproj
dotnet run --project tests/CombatRecoveryChecks -- src/Mimi/bin/Debug/net8.0-windows --advice
dotnet run --project tests/CombatRecoveryChecks -- src/Mimi/bin/Debug/net8.0-windows --advice-replay
```

`--advice` 包含模拟延迟、失效回调、状态取消及独立进程通信测试。`--advice-replay` 只使用行动前局面和此前已见信息，借历史动作筛选我方施放或换宠步骤。实时回复用本地建议模拟，全局回复用版本标记，验证两路请求内容、刷新、复用、合法性和内战配对。回放不会加载个人终端配置、发送历史记录或操作游戏。它不能衡量真实模型耗时或改招后的胜率。

回放中的主猜统计只计对手四招均已知、至少两招有确认 PP、当轮仅有一条对手主动技能记录且没有换宠的可决策步骤。命中指技能编号相同。旧记录缺少的背包面板和激发状态不会按后来对局补齐。
