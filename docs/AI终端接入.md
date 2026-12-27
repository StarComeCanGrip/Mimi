# Mimi 双路 AI 接入与回放

实时端负责选招，全局端负责跨回合战术。两路可以共用一个终端，也可以分别使用不同的 CLI、模型或本地程序。默认保持本地推荐。开启 AI 后，实时端无需等全局端返回。

## 配置入口

把配置保存为 `%LOCALAPPDATA%\Mimi\advice.json`，在微端重新启用「AI推荐」。确认框会显示两路程序和参数。修改文件后需要关闭再开启推荐，配置不会热切换。下面的路径和参数为示例，按自己的可执行文件和非交互参数替换。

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

- 两路都配置即可完全脱离 Codex。未配置的一路使用内置 Codex CLI，需要本机安装并登录 npm 版 Windows x64 Codex。配置存在但无效时拒绝启用，运行时出错保留本地判断，不向其他服务转发。
- `file` 是现有 .exe 的绝对路径，`args` 每项为一个参数，无需额外引号。工作目录为程序所在目录。脚本通过解释器启动。微端不拼接 shell 命令，不展开路径变量。程序应支持无窗口、非交互调用。
- 只使用可信程序。外部程序以当前用户权限运行，自己管理模型、认证、工具权限和数据留存。参数会出现在确认框和进程命令行，请勿写入密钥。建议关闭终端的工具调用、联网搜索和自动读取工作区功能。两路可能并发，需能处理独立会话。

## 标准输入和输出

每个请求启动一个进程。微端向标准输入写入 UTF-8 并关闭输入。读取至 EOF。返回单个 UTF-8 JSON 对象后正常退出，退出码为 0。整个标准输出最多 1024 个字符，诊断信息写到标准错误。不要附带 Markdown、进度或其他日志。

两路内置 Codex 都使用 `model_reasoning_effort="high"`。两种外部终端格式都会收到进程环境变量 `MIMI_REASONING_EFFORT=high`。第三方终端需把它映射到相应模型参数，或在 `args` 中填写该终端支持的高推理强度选项。

`format` 默认是 `json`，输入为一个对象。用 `prompt` 时直接接收完整提示词，最后一行是局面 JSON。两种模式的输出相同。可改写 [Python 适配器](../scripts/advice_adapter.py)，其中演示了把结构化请求转发给读取提示词的 CLI，并处理 Markdown 代码块。

| JSON 输入字段 | 含义 |
| --- | --- |
| version | 当前为 1 |
| role | turn 或 strategy |
| reasoningEffort | 两路均请求 high，实际支持取决于终端和模型 |
| instructions | 主 Skill、按角色加载的专精与输出要求 |
| context.Battle | 双方前台排在各自数组首项，Index 是原阵位，Round 从 0 起。OpeningPlan 是最近仍有效的全局计划，可能缺失 |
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

## 调度与取消

- 加载或上一轮战报结算后提前推理。开栏后复核预选，局面一致就沿用原请求。已提交、已确认、进入结算、换宠、进入新回合或对局结束时撤销失效的实时请求。短暂隐藏显示不取消有效请求。
- 两路都不按固定秒数停止。联动等待实时端，唯一替补直接换入。调用失败或回复无效可用本地判断。微端没有可靠的游戏剩余秒数，若终端挂起且局面不变，请手动操作或关闭 AI。手动「执行推荐」仍可立即使用当前显示的建议。终端自身可能另有限时。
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
