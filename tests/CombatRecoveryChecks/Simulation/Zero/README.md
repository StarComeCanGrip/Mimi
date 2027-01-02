# 灿灿号 · 本地人机对弈

离线验证模型能否自己学会选招，参见[关闭搜索的自我对弈与对测](policy-selfplay.md)。

在 Mimi 主窗口点击「AI助手 → 人机练习 → 灿灿号」，通过「对局设置」选择历史阵容、对战模型或调整每步搜索次数。只改次数时从下次决策生效。你指挥原对手的队伍，AI 指挥原我方。点击技能或按数字键 1–4 选招，回车确认。右侧可切换双方队伍，只有「我的队伍」允许换宠。玩家阵亡时自动切回补位，只有 AI 需要补位时确认等待即可。补位不消耗自然回合。勾选「AI 评估」可查看已结算回合的候选访问次数。

希望独立训练一个同类模型时，可阅读[从零训练教程](../../../../docs/zero-selfplay-training.md)。教程中的独立示例使用教学环境，输出不与此窗口的权重格式通用。

对弈无需登录或联网，使用本机模型在 CPU 上推理。每次结算后，双方动作、AI 候选和结算结果都会写入 `artifacts/ZeroTrial/human-games/` 下本局的 JSON 文件，供后续复盘。对弈不会自动训练或改写模型。

## 逐回合复核

先执行 `CombatRecoveryChecks.exe <微端目录> --simulate --zero audit-out <yyyyMMdd> <输出目录>`，再执行 `py -3.13 -X utf8 tests/CombatRecoveryChecks/Simulation/Zero/audit_summary.py <输出目录>/day.jsonl`。每一步从当时的真实快照开始，补位单独计数。缺指令的推演只检查是否存在能复现击倒的合法选择，不计入可比步数。

精力按每个阵位的模拟范围核对，默认容许 2 点取整差，可用 `--tolerance 0` 关闭。范围包括双方独立高低浮动和射石饮羽的随机端点。各槽分开落入范围并不保证同一组随机数能同时复现所有结果。先后手和阵亡按原始推演核对。零剩余回合按无天气处理，重复上报的相同异常按一种比较。

回放另采样威力伤害上下端各放宽 5% 的结果，即 0.76 至 1.05。只调整威力段，按其实际伤害派生的吸血、追加固伤等照常结算。固定额度、护盾、阵亡和 PP 不单独放宽。原始区间外的行动数见 `raw_hp_outside`，诊断后仍超出的见 `hp_outside`。用 `--strict-power` 仅检查原始区间。旧记录没有额外采样时沿用原区间。实战推荐与自博弈仍按 0.8 至 1.0 浮动。

## 微端实战推荐

新安装的微端默认使用「灿灿号 V16-A」，对应第 71 批第一遍的 ZER8 权重，覆盖 127 只宠物。保留「灿灿号 V14-A」与「灿灿号 V14-B」供切换。两版均覆盖 112 只宠物。

在「AI助手 → 灿灿号 · 本地模型」下方选择版本。实战选招和胜率显示同时切换，正在执行的 AI 联动会停止。微端把选择保存在程序目录下的 `模型/当前模型.txt`。已有选择仍有效时优先使用，包括手动选择的内置系别版。缺少选择文件或原模型已移除时加载默认模型。默认模型也缺失或启动校验失败时回退到内置系别版（38 宠）。手动关闭推荐后重启仍保持关闭。

把灿灿号训练器导出的 ZER1 至 ZER9 格式 `.net` 文件放进 `Mimi.exe` 同级的 `模型` 目录，重新展开列表即可选择。文件自带词表和验证向量，不用另配 JSON。Debug 默认路径为 `src/Mimi/bin/Debug/net8.0-windows/模型`。打开人机练习时沿用微端选择，也可在对局设置中临时改用其他模型。训练、对测均不会改写微端的选择。

## 通用模型的全参数训练

系别和天梯共用一套权重。微端直接读当前双方队伍，根据局内状态生成合法动作。通用训练保留每支队伍的六只宠物。`universal` 复用原始对阵，`pool` 在同一赛制内重配对手，留出原始对阵做复测。两者均不依赖每周禁赛名单。新宠物的技能仍需要模拟器能结算。

### CUDA 换边对测

全宠物对测 `all-arena` 和 `iterate_unified.py` 的候选验收默认用显卡。需要 NVIDIA 驱动、CUDA 12 的 NVRTC 和已还原依赖的 .NET 工程。程序将两份权重常驻显存，把不同对局的树节点合批，计算双方的策略和价值。每棵树按原顺序选择动作、模拟、回传。CPU 负责模拟规则、构建特征和管理搜索树。单局实战推荐、训练数据生成和对测是分开的入口。

在项目根目录执行下面的命令可复核第 4 轮保存的 12 局。最后一个位置参数须是新的输出目录，以保留已测结果。脚本将独立构建到 `artifacts/CudaArenaLab` 和 `artifacts/CudaArenaRunner`，不会替换微端文件。

~~~powershell
$ref = 'artifacts/ZeroTrial/extreme-04-4096/regression'
$out = 'artifacts/ZeroTrial/gpu-check/' + (Get-Date -Format 'yyyyMMdd-HHmmssfff')
py -3.13 -X utf8 tests/CombatRecoveryChecks/Simulation/Zero/cuda_arena.py `
  "$ref/held/starts.json" "$ref/ordinary.net" "$ref/live3072.net" $out `
  --visits 64 --reference "$ref/ordinary-vs-live3072.json"
~~~

更换阵容或模型时可省略 `--reference`，搜索预算可设置为 1 到 4096。程序在开局前校验两份模型的 PyTorch 参考向量。结果 JSON 保存阵容与模型的 SHA256、搜索预算、逐局结果和 CUDA 统计。Rows 统计双方视角的网络输入行数，Seconds 包含整局模拟和搜索，不含构建、载入或编译内核。CUDA 不可用时会停止，只有显式的 `cpu-arena` 才使用原 CPU 对测路径做对照。

### 持续 CUDA 训练

在项目根目录使用已有实验数据运行。双击 `scripts/cancan-training.cmd` 可看进度。

~~~powershell
.\scripts\cancan-training.cmd status
.\scripts\cancan-training.cmd pause
.\scripts\cancan-training.cmd start
~~~

要指定累计有效终局数，可在训练停止后运行 `py -3.13 -X utf8 tests/CombatRecoveryChecks/Simulation/Zero/continuous.py start --target 20000`。目标随进度保存，普通 start 续跑会沿用目标，显式指定 `--target 0` 可恢复无限训练。指定目标时，Windows 上的训练进程请求临时阻止空闲自动睡眠，屏幕可正常熄灭。手动休眠、关机或断电仍会中断训练。达到目标后不再预生成新对局，完成复测并停止。最终候选、优化器检查点和检测结果保存在 `artifacts/ZeroTrial/continuous/20000/`，分别为 candidate.net、resume.pt 和 result.json。候选即使未通过也会保存，微端不会自动切换。

暂停会等当前批次和已启动的预生成或复测结束。等状态显示已停止再用 start 续跑。工作目录为 `artifacts/ZeroTrial/continuous`。查看 `status.json` 的 trained、attempts、samples 和 coverage 分别得到累计参与训练的终局数、模拟尝试数、不重复计入回看批次的样本行数、按赛制统计的不同首发组合数。17 是天梯，21 是系别。组合将双方首发顺序视为等价。games.log 记录当前生成进度，cuda.log 记录训练设备与显存，last-test.json 是最近一次复测。未决仅统计尝试次数，原首发组合重新排队。

每批最多 256 个有效终局，每个决策 96 次树搜索，CPU 最多并行 12 局。CUDA 用当前批和上一批做梯度更新，下一批自对弈同时使用最近已提交的权重。需要 CUDA 版 PyTorch，缺少设备会停止并记录失败。每 10,000 局记录一次 milestone.json，继续下一批。只保留 8 个压缩数据槽位和两组交替写入的检查点，磁盘空闲低于 5 GiB 会暂停。首轮在 1,024 局复测，此后每 8 批及每一万局复测。中断时使用上次提交的状态续跑。模型输入、回放及词表的摘要变更会停止续跑，扩词后要重新建立兼容的数据集。

训练的三层网络全部参与更新，.pt 保存完整权重和 AdamW 状态。旧模型提供校准目标。导出 .net 时对共享权重的更新尝试逐次减半，直到旧校准局面价值和合法动作分数的最大偏差都在 1e-5 内，保留新编号对应的完整更新。校准集参与了导出选择，不能当独立泛化测试。导出时的收缩可能很大，训练器按 .pt 继续，供自对弈的 .net 使用收缩后的参数。

复测用同一随机种子与配装交换双方。旧对照为内置 gen2 双方互打。若旧局面的网络首选变化、最大偏移超过 1e-4、旧胜局丢失、旧负场或未决增加、新对局胜场不超过负场与未决之和，或新对局存在同组换边双败，均拒绝输出合格版。只有通过才更新离线 accepted.net。脚本不会修改微端当前模型。手动选择其他 .net 文件仍由使用者决定。

这组实验使用本地 27 份回放路径清单 replays.json、league38 的 gen2.net、mixTrainD 和 mixValidD、ladder10 的 seed.net 和 validC 及两套 schema.json。整队池包含 77 种宠物。编号 2377 仅在历史训练集的形态扩充中出现。每批额外轮换回看 4,096 条历史训练行，按标识重排后合并，其中包括该形态。历史回看不计入新增终局和样本数。生成独立训练程序的命令如下，运行中应避免覆盖这两个目录。

~~~powershell
dotnet build src/Mimi/Mimi.csproj -c Debug -p:Optimize=true -o artifacts/PoolLab
dotnet build tests/CombatRecoveryChecks/CombatRecoveryChecks.csproj -c Release -p:MimiBuildDir=../../artifacts/PoolLab -o artifacts/PoolRunner
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/test_continuous.py
~~~

### 重训和复测存档

独立的一万局训练根目录为 `artifacts/retrain10000`。管理脚本发现这轮的 state.json 后默认管理它，查看上一轮可用 `scripts\cancan-training.cmd status original`。本轮从扩词后尚未混训的 seed.net 开始，使用独立的自对弈种子，换边对测保持原始种子。

每次完整复测后，训练器都将候选文件、完整续训状态、门槛判定和双方对测明细保存到本轮 `artifacts/ZeroTrial/continuous/<有效局数>/`。即使未通过，也能从该目录取回相应的 candidate.net 和 resume.pt。相同局数出现不同权重时，另存到带文件摘要的目录。只有通过检查的候选才更新离线 accepted.net。滚动数据槽仍然只保留最近八批。

### 从任意一组新回放扩词

下面在项目根目录使用 PowerShell。$files 可以是任意数量的微端 BattleExperience JSON 与天机回放 JSONL。每个文件取一场完整 6v6 的初始阵容，不把原有人类选择或胜负当标签。先准备当前模型的路径 $parent 和回放文件路径数组 $files，再运行以下命令。训练输出写到独立工作目录，下一次可直接从同一个通用模型继续。

```powershell
$hostArgs = @("artifacts/ZeroCheck/CombatRecoveryChecks.dll", "artifacts/BattleLabCancan", "--simulate", "--zero", "universal")
$toolsDir = "tests/CombatRecoveryChecks/Simulation/Zero"
$run = "artifacts/ZeroTrial/universal"
dotnet @hostArgs schema $parent @files
py -3.13 "$toolsDir/expand.py" $parent "$run/parent.net"
dotnet @hostArgs train training 1200 96 961000 parent @files
dotnet @hostArgs valid validation 240 96 964000 parent @files
py -3.13 "$toolsDir/train.py" --universal --initialize parent --depth 3 --playoff 2 --validation validation --lr 0.00002 candidate training
foreach ($model in @("candidate_1","candidate_2")) {
    dotnet @hostArgs trial "valid_$model" (3*$files.Count) 96 966000 $model parent @files
}
py -3.13 "$toolsDir/playoff.py" --folder $run candidate_1 candidate_2 --prefixes valid_
$winner = (Get-Content "$run/playoff.json" -Raw | ConvertFrom-Json).challenger
dotnet @hostArgs challenge "test_$winner" (6*$files.Count) 96 968000 $winner parent @files
```

开局按双方首发相对位置拆分，验证和最终测试互斥。验证对战取每场三种首发，最终挑战取另外六种。每组交换两边，复用配装和随机种子。赛制相同的队伍只互相对战。相同历史阵容可出现在多个集合里，结果不能外推到任意新阵容。历史样本多时按来源检查覆盖率，训练和验证需覆盖所有输入文件。

`--hidden` 可以增宽，省略则沿用父模型宽度。所有层都参与反向传播。可用 `--playoff N` 导出 N 个轮次，按整局对战结果选出挑战者。每个赛制分别计算胜场加半个平局占全部尝试的比例，未决不给胜场。多个评测组等权。验证胜出后仍需复查独立测试集和原有胜局。训练程序不会自动替换使用中的权重。

## 历史十场天梯与 38 宠系别对照

`ladder10` 和 `league38` 仅用于复现实验。系别历史库对应毒、翼、恶魔三系，和实时微端的阵容选择无关。对不同词表的样本，先按宠物、技能编号重排特征和可选动作，新增的不可选动作不计入交叉熵。

- 混训命令为 `py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py --ladder10 --initialize retainB --hidden 128 --depth 3 --validation validC --mix-league mixTrainD mixValidD --lr 0.00002 --playoff 2 joint trainC`。
- 系别使用 `league38 trial joint_1 valid_joint_1 1 48 974000`，天梯使用 `ladder10 trial valid_joint_1 30 48 976000 joint_1 retainB` 并追加十场路径。两个轮次用相同种子。之后用 `playoff.py joint_1 joint_2` 选挑战者。
- 最终复测用 `league38 transfer` 和 `ladder10 challenge`，检查旧胜局损失和新胜局。调试指定分歧可用 `league38 trace universalD 0 910000 96` 输出同局逐回合搜索记录。

微端默认先在实时快照上搜索 128 次，再并行复核候选动作，最多续推 32 个决策步，补位也计一步。复核超时或结算不完整时保留原搜索推荐。启动微端前将环境变量 `MIMI_ZERO_SEARCH` 设为 `classic` 可恢复以 4096 次搜索为基础的旧配置。取消该变量后重启即可恢复默认。详见[续推与对照方法](policy-selfplay.md)。

用灿灿号 V16-A 在同一份回放上测得，65 次出招的中位用时约 0.295 秒，5 次补位约 0.233 秒。70 次决策中 63 次完成复核，5 次沿用原搜索，2 次只有一个合法动作。计时只反映该机当时的负载，尚未单独验证续推对胜率的影响。

起点只接受操作栏允许的技能和换宠。缺失 PP 只在模拟副本内估算。技能效果未定时仍会搜索，并列出技能及受影响的访问次数。只在推演实际遇到该技能时截断对应分支。完全未知时保留当前节点的网络估值，部分已知时用价值头评估已结算状态。训练与完整战报回归要求全部技能有结算。词表外提示只说明网络没有对应标签。灿灿号等待、推演失败和阵亡补位均不调用规则推荐代打。

战场上方的胜率条独立于选招。价值网络分别以双方为己方，对出招前的同一局面计算价值。训练时胜、平、负分别记为 1、0、−1，显示值为 `0.5 + (我方价值 - 对方价值) / 4`，平局计半胜。蓝色始终代表玩家，微端使用我方视角，本地练习使用历史对手视角。胜率粗估表示训练词表未覆盖或 PP 有缺失。结算中和终局不沿用旧值。本地战报的 `playerEstimateBefore.Probability` 保存出招前的玩家估值，范围为 0 到 1。

使用下方构建步骤后，运行 `dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero earl` 可在本机复测减速伯爵。测试从最近一场系别阵容移除微笑柴可，将战报中的伯爵排在第一位，保留其他五只。用原首发和轮换首发测试推荐，并核对补位、取消和过期建议。明细写入 `artifacts/ZeroTrial/league30/earl.json`。

## 启动前准备

- 使用 Windows x64 和 .NET 8 SDK。以下 PowerShell 命令均从仓库根目录运行。
- 窗口按 `ZeroTrial.cs` 的十八个时间前缀优先读取 `artifacts/ZeroTrial/imports/` 中的导入战报，再查找 `%LOCALAPPDATA%\Mimi\BattleExperience` 中唯一匹配的战报。至少需要一场可用战报。原版、12 月 29 日版、12 月 30 日版、30 宠版依次使用前 7、8、10、13 场。35 宠版使用前 14 场，加入毁灭重拳后使用前 15 场。36 宠版再加入伊冥和暗黑孔雀女王对局。37 宠版加入 22:49 和 22:55 的两场战报，包含食猴鹰及四个技能。
- `artifacts/ZeroTrial/` 需要配套的词表 `schema.json` 和模型 `gen2.net`。构建不会生成它们。若没有模型，先完成下方离线试验中从 `inspect` 到生成 `gen2.net` 的步骤。

## 构建、检查和启动

首次构建先将录像组件编译到默认目录，供 Mimi 打包时复制。Mimi 使用开启优化的 Debug 构建，Release 对弈宿主引用同一份 `Mimi.dll`。保留两个输出目录及 `BattleLabCancan/data`，主窗口按这些路径查找宿主和战斗数据。

```powershell
dotnet build src/ReplayVideoWorker/ReplayVideoWorker.csproj -c Debug
if ($LASTEXITCODE) { throw "ReplayVideoWorker build failed" }
dotnet build src/Mimi/Mimi.csproj -c Debug -p:Optimize=true -o artifacts/BattleLabCancan
if ($LASTEXITCODE) { throw "Mimi build failed" }
dotnet build tests/CombatRecoveryChecks/CombatRecoveryChecks.csproj -c Release '-p:MimiBuildDir=../../artifacts/BattleLabCancan' -o artifacts/ZeroCheck
if ($LASTEXITCODE) { throw "ZeroCheck build failed" }
```

可先执行窗口自检，验证技能选择、单方及双方补位、等待和存档。检查截图位于 `artifacts/ZeroTrial/window-1280.png` 和 `window-min.png`，测试记录单独保存在 `artifacts/ZeroTrial/window-check/`。

```powershell
dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero window-check
```

从仓库内的 Mimi 构建启动「灿灿号」，或直接运行与按钮相同的命令。

```powershell
dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero window
```

## 38 宠版

当前默认权重为路西法更新版。微端嵌入的 `league38.net` 与窗口的 `league38/gen2.net` 对应本次 `dawn.net`。更新前的本机权重和训练指标备份为 `pre-lucifer.net` 和 `pre-lucifer.json`。印记和形态在路西法登场时使用单独的特征含义，词表保持不变。实战优先读取可见标记，旧录像从已经完成的回合重建。训练和对弈共用结算器。

### 共用结算和复核

- 新技能先明确命中门槛与结算顺序。技能代码负责选攻击类别、威力、倍率、上限和触发条件。威力段共用 `BattleDamageCalculator.ResolvePower`，按浮动、暴击、威力虚弱的顺序计算，再走对应的减伤和护盾流程。暴击一般为两倍。独立固伤没有暴击判定。按威力派生的固伤用 `FixedFromPower` 读取已含暴击的基数，再按比例和上限计算。需按技能区分减伤前与减伤后的基数。
- 例如威力 100 暴击至 200，追加 50% 得 100 固伤。另有固定 50 的固伤仍为 50。诅咒是出招结束后的异常扣血，瘴满雾能保留 1 点精力，之后独立追伤仍能击倒。当前按直接扣精力处理，穿盾规则尚需单独验证。
- 运行 `--simulate --zero audit-day 20261230` 按北京时间读取微端记录，日期后可追加其他战报路径。输出位于 `artifacts/ZeroTrial/audit-20261230/`。每步重新载入真实出招前状态，使用已记录的主动招、暴击和未命中标记做事后复核。缺少指令和模拟器拒绝的动作单列。不得把这些事后信息传入在线搜索。
- `day.jsonl` 保存实战结算和三档模拟结果。`damage-fit.jsonl` 用单次威力段反推对方属性，按场次、阵位、物种和属性分开。只在我方相应面板已知且对方未知时试算，跳过换宠、有盾、暴击、落空、低于 25 的直伤和不能区分的多段。围绕装备和种族先验上下各试 130 点，遇到触边或不连续的解集就放弃。两次以上历史区间有交集时，用历史最佳拟合值的中位数限制在交集内，预测下一次伤害。仅供离线校验，不能唯一确定性格或加点。

### 复现实验

下方命令把初版训练写到单独的文件，防止覆盖默认权重。之前的训练使用当时的结算器，随后的机制修订会影响重新生成的样本。切换权重需要同步模型文件并重新构建。

紫薇莨儿、堇楹仙子和蔓羽毒后共享常驻六免及专属技能结算，保留各自的种族、实际配招、面板和 PP。100 级同先手且无额外速度修正时，满速分别为 355、368、383。双方束缚后仍比较折算后的技能先手值，再比有效速度。

18 份来源中没有堇楹仙子的实战。训练只在轮换首发的全新局面复制相同技能的其他形态，并按对应种族重新生成配点、血量和面板。原局和变体按相同阵位差划分数据。第 2 份来源单独留出。对照组 challenge 使用原阵容，forms 使用替换过形态的阵容。两组均与 37 宠版换边比较。

```powershell
$runner = "artifacts/ZeroCheck/CombatRecoveryChecks.dll"
$lab = "artifacts/BattleLabCancan"
$scripts = "tests/CombatRecoveryChecks/Simulation/Zero"
dotnet $runner $lab --simulate --zero league38 schema
py -3.13 "$scripts/expand.py" artifacts/ZeroTrial/league37/gen2.net artifacts/ZeroTrial/league38/seed.net
dotnet $runner $lab --simulate --zero league38 train teacher 1728 80 854000 seed
dotnet $runner $lab --simulate --zero league38 valid valid 384 80 857000 seed
py -3.13 "$scripts/train.py" --league38 --validation valid --initialize seed --lr 0.0002 base38 teacher
dotnet $runner $lab --simulate --zero league38 challenge final 102 96 862000 base38
dotnet $runner $lab --simulate --zero league38 forms family 56 96 864000 base38
dotnet $runner $lab --simulate --zero league38 train replaytrain 1728 80 902000 base38
dotnet $runner $lab --simulate --zero league38 valid replayvalid 384 80 904000 base38
py -3.13 "$scripts/train.py" --league38 --validation replayvalid --initialize base38 --lr 0.0002 replay38 replaytrain
dotnet $runner $lab --simulate --zero league38 train nexttrain 1440 96 924000 replay38
dotnet $runner $lab --simulate --zero league38 valid nextvalid 336 96 926000 replay38
py -3.13 "$scripts/train.py" --league38 --validation nextvalid --initialize replay38 --lr 0.00018 next38 nexttrain
dotnet $runner $lab --simulate --zero league38 challenge compare38 102 96 932000 next38
dotnet $runner $lab --simulate --zero replay 20261230-145556386
dotnet $runner $lab --simulate --zero audit-day 20261230
py -3.13 "$scripts/audit_report.py" artifacts/ZeroTrial/audit-20261230
```

## 37 宠版

37 宠版用新词表扩展 36 宠权重。新增输入和输出从未知项初始化。旧模型保留过往训练经验，新样本的策略来自纯网络引导的搜索，胜负来自对战终局。复现时在空的 league37 输出目录运行。第一条训练命令建立词表并生成独立冷启动对照数据，增量训练只读取 teacher 和 teachervalid。

```powershell
$runner = "artifacts/ZeroCheck/CombatRecoveryChecks.dll"
$lab = "artifacts/BattleLabCancan"
$dir = "artifacts/ZeroTrial/league37"
$scripts = "tests/CombatRecoveryChecks/Simulation/Zero"
dotnet $runner $lab --simulate --zero league37 train start 3456 64 811000
py -3.13 "$scripts/expand.py" artifacts/ZeroTrial/league36/gen2.net "$dir/seed.net"
dotnet $runner $lab --simulate --zero league37 train teacher 1728 80 816000 seed
dotnet $runner $lab --simulate --zero league37 valid teachervalid 288 80 818000 seed
py -3.13 "$scripts/train.py" --league37 --validation teachervalid --initialize seed --lr 0.0002 gen2 teacher
dotnet $runner $lab --simulate --zero league37 challenge final 102 96 837000 gen2
dotnet $runner $lab --simulate --zero league37 eagle eaglelead 48 128 841000 gen2
dotnet $runner $lab --simulate --zero review37 20261230-144916304
```

## 36 宠随机配点版

所有版本在生成训练和验证样本时，对双方每只宠物独立抽取 25 种性格之一、4 种亲密类型之一，以及六项总和 510、单项 0 到 255 的整数努力值。使用满装备，攻击位和防御位各 90，精力 120。缺失装备方向按种族主攻、较弱防御补齐。每局配置保存在同名 `*.builds.json`。实战和战报复盘沿用原快照。新版网络增加面板和亲密类型输入，旧版不变。

构建后在仓库根目录运行以下命令。训练会覆盖同目录同名数据。固定留出第 2 份战报，另以阵位差 1 和 2 的首发分别验证和对照。对照的每对比赛共享同一份随机配置并交换模型控制方。

```powershell
$runner = "artifacts/ZeroCheck/CombatRecoveryChecks.dll"
$lab = "artifacts/BattleLabCancan"
$trainer = "tests/CombatRecoveryChecks/Simulation/Zero/train.py"
dotnet $runner $lab --simulate --zero league36 train iteration0 3840 80 311000
dotnet $runner $lab --simulate --zero league36 valid valid 640 80 316000
py -3.13 $trainer --league36 gen1 iteration0
dotnet $runner $lab --simulate --zero league36 train iteration1 2160 112 318000 gen1
py -3.13 $trainer --league36 gen2 iteration0 iteration1
dotnet $runner $lab --simulate --zero league36 test holdout 28 96 175000 gen2
dotnet $runner $lab --simulate --zero league36 new newtest 36 96 181000 gen2
dotnet $runner $lab --simulate --zero league36 smoke
dotnet $runner $lab --simulate --zero dark-check
dotnet $runner $lab --simulate --zero review36 20261230-143010508
```

## 12 月 30 日系别版

重新打开窗口后，优先使用 `artifacts/ZeroTrial/league38/` 下的 `gen2.net` 和 `schema.json`。如果缺少这两个文件，窗口会选择已加载的最新版本。可在「对局设置 → 对战模型」切回旧版。换版本会重新开局，回放中的 `model` 字段记录版本。原版模型和词表仍需保留。各版使用相同的选招、搜索和结算逻辑。

加入两场毒系阵容，保留第 2 场作为测试。新词表包含元夕白鄂及战伐杀戮、狂乱、金铠破阵和白羽虎啸。白羽虎啸在瘴气召唤失败时仍净化并强化。狂乱按各段结算时的物攻计算，常规搜索沿用模拟器中值。金铠按最高当前精力抽取，同血靠左，持续两回合，破盾后仍按回合判断。当前战报没有实放金铠与战伐，相关公式按本地技能详解和合成测试核对。

从 9 份训练战报调换首发，按双方阵位差模 6 留出 54 组验证、54 组对照。元夕白鄂专项与综合测试有重叠。详见[训练报告](../../../../artifacts/ZeroTrial/league30/report.md)。从仓库根目录运行下列命令。对照使用旧系别模型和更新后的相同模拟器。此处的 `league30` 是旧版对照模型。

~~~powershell
function Invoke-League30 {
    dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero league30 @args
    if ($LASTEXITCODE) { throw "League30 failed" }
}
Invoke-League30 train train0 3456 80 410000
Invoke-League30 valid valid 648 80 420000
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py --league30 gen1 train0
Invoke-League30 train train1 2592 112 430000 gen1
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py --league30 gen2 train0 train1
Invoke-League30 test holdout 56 128 440000 gen2
Invoke-League30 challenge challenge 108 128 450000 gen2
Invoke-League30 tiger tiger 48 256 460000 gen2
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/check_league29.py --league30
~~~

## 12 月 29 日系别版

该实验只使用前八份战报。第 2 份战报留出 14 个局面，另七份提供 231 个行动前局面，42 组换首发用于验证，另外 42 组用于对照。

以下命令从项目根目录执行，需要原版模型、NumPy 和 PyTorch。重新训练会覆盖系别版同名文件。检查结果和每只宠物、每个技能的覆盖统计见 本机 league29 目录的 report.md。

```powershell
function Invoke-League29 {
    dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero league29 @args
    if ($LASTEXITCODE) { throw "League29 failed" }
}
Invoke-League29 inspect
Invoke-League29 train train0 3072 80 230000
Invoke-League29 valid valid 504 80 240000
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py --league29 gen1 train0
Invoke-League29 train train1 2304 112 250000 gen1
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py --league29 gen2 train0 train1
Invoke-League29 test holdout 112 128 260000 gen2
Invoke-League29 challenge challenge 126 128 270000 gen2
Invoke-League29 challenge deeper 84 512 290000 gen2
Invoke-League29 openings full 8 4096 300000 gen2
Invoke-League29 smoke
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/check_league29.py
```

### 复盘人机对弈

用下面的命令查看最近一局第 12 自然回合的其他选择。程序会校验该回合及之前每一步是否与存档一致，再列出同一 AI 出招、同一随机结果下，玩家各合法动作结算后的状态。只比较该回合，不预测后续胜负。需要保留原始阵容战报和含随机记录的本地对弈存档。

```powershell
$game = Get-ChildItem artifacts/ZeroTrial/human-games/*.json | Sort-Object LastWriteTime -Descending | Select-Object -First 1
dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero branch $game.FullName 12
```

## 毒系对局离线试验（原版）

训练和统计脚本另需 Python 3.13、NumPy 和 PyTorch。试验输出保存在 `artifacts/ZeroTrial/`，同名试验会覆盖之前的文件。已有配套的 `schema.json` 和 `gen2.net` 时，可从 `arena` 开始。`review` 另需 `artifacts/BattleLab20261229/` 下的两份 CUDA 复测记录 `openings.jsonl` 和 `adaptive.jsonl`。`continue` 读取 `review.jsonl`，`check.py` 还需要前面生成的统计文件。对照试验需使用相同版本的战报和技能库。

```powershell
function Invoke-ZeroTrial {
    dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --zero @args
    if ($LASTEXITCODE) { throw "ZeroTrial failed" }
}

Invoke-ZeroTrial inspect
Invoke-ZeroTrial train train0 1920 64 30000
Invoke-ZeroTrial valid valid 384 64 40000
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py gen1 train0
Invoke-ZeroTrial train train1 1440 80 50000 gen1
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/train.py gen2 train0 train1
Invoke-ZeroTrial arena arena 312 128 60000 gen2
Invoke-ZeroTrial timed timed 312 5 70000 gen2
Invoke-ZeroTrial review gen2 16384
Invoke-ZeroTrial deep gen2 131072
Invoke-ZeroTrial continue gen2 96 96
py -3.13 tests/CombatRecoveryChecks/Simulation/Zero/check.py
```

## ZER3 完整队伍训练

1. 以当前部署的网络为父版，用 `expand.py` 扩展词表。保留未知项、跳过动作和原有编号的映射。所有权重一起训练，导出时限制影响原有词表的更新幅度。
2. `--simulate --zero pool-context 批次名 局数 搜索次数 种子 偏移 模型文件 [--focus 种族:技能:对方种族] 回放文件...` 在同一赛制内交叉配队。保留四个技能槽和顺序，按整队阵容隔离原始对阵。定向采样只筛选初始对位，0 表示不限技能或对手。例子为 `--focus 2378:1764:3174` 和 `--focus 3087:3001:0`。双方全程自主搜索。
3. `team_train.py 扩词网络 候选网络 批次名... --parent 现用网络 --device cuda` 按整局划分训练和验证。网络读取双方每只存活宠物的技能与剩余 PP。合并旧样本复习，校准后在留出局面复查预测变化。训练脚本不会替换线上模型。
4. 对同一版模拟器生成系别对照、系别挑战和天梯挑战。原 `promote.py` 参数后追加 `--context 批次名... --incumbent 现用网络`。旧版与现用版的完整阵容都要有有效样本，合法动作首选不得改变，价值与合法动作分数的最大偏差不得超过 0.0001。还需通过整局换边检查。退出码 2 表示拒绝发布。上述结果仅覆盖测试集。
5. 用 `--simulate --zero latency 模型名 --rounds=23,24,25 回放编号` 复查指定回合的实际推荐，不向微端发动作。

## 第 8 轮双向注意力与分支终局训练

ZER6 对场上和后排共 12 个位置计算注意力。每只存活宠物同时读取队友和对方的状态，空位与阵亡位不参与。查询和键各 8 维，值为 16 维，队友偏置也由训练得到。升级时将值投影初始化为零，继承 ZER5 的输出。训练中所有参数都可更新。旧模型仍按原格式推理。

使用同一套物种和配招继续训练时，准备空目录，复制上一轮的 `builds.json`、`schema.json`、`roster.json`、`probes.json`。将 `ordinary.net` 和 `ordinary.pt` 分别复制为 `parent.net` 和 `parent.pt`。以下仿真参数接在测试宿主的 `--simulate --zero` 后。

1. 用 `gpu-loadout-play <目录> 20270118 582` 生成主对局。使用 `gpu-forks <目录> 4 16` 从每场完成局中抽取一个开局、前期或全局决策。按原始随机种子重放前缀，和保存的训练行逐项比较。保持对手当步回应不变，比较实际动作和其余合法动作中访问次数最多的一项。每个分支以相同的 4 个种子续打，双方每步各自按搜索结果选招，预算 16 次。单个分支在 150 个自然回合或 190 步时截止。
2. 运行 `unified_fit.py <目录> --previous <上一轮> --attention-forks --calibrate-value --value-penalty 0.05`。每个种子使用两个终局值之差的一半，缺失或平手的比较计零。配对均值用于调整两个动作相对父版的分数差。主训练仍使用双方的搜索分布与完整对局结果。历史校准集只用于检查升级、价值校准和选轮。验收对局不进入训练。
3. 用两套留出开局分别交换先后阵容的模型控制权。按下一节的说明运行 `all-arena`。对上一轮的文件名用 `incumbent.net`，若另有第 6 轮默认模型则对 `six.net` 也复测。使用 `check_expanded.py <目录> <上一轮> --live-baseline <第6轮目录>` 检查两组对照。模拟规则修正后可另用 `--arena-dir <复测目录>`，开局文件和模型哈希必须一致。

只用一个实际回应和少量随机种子可能高估某些分支。训练中的终局比较不能直接用作实战胜率，也不能证明某个技能选择的因果理由。

## CUDA 全宠配招对照训练

`gpu-self-play` 和 `gpu-loadout-play` 使用同一套对战模拟、网络和搜索。每轮让每种宠物在双方各首发一次，下一轮更换首发对手。抽到同一队伍时重抽，按六只种族编号去重。单独保留两组换边测试阵容。

`gpu-loadout-play` 每六局尝试用一局做配招对照。保持前一局的双方种族、站位、随机面板与起始随机种子，从已有完整配招中替换一只宠物的配招或血脉。双方重新自主选招，后续随机过程可能分岔。没有可替换配招时照常抽一局。两局均按搜索访问分布和各自的终局结果训练，未决局不参与训练。对照组不额外加分。

1. 编译最新模拟器和 CombatRecoveryChecks，准备新的空目录。用 `--simulate --zero all-roster <目录>` 生成配招和技能测量。扩词时运行 `roster_upgrade.py <目录> --previous <原轮> --device cuda`。
2. 运行 `--simulate --zero gpu-loadout-play <目录> <种子> <局数>`。这轮使用种子 20270115 和 1164 局。确认 `play/cuda.json` 中记录了完整推理结果。训练集里的 `pairedWith` 指向前一局，仅允许一次替换。两个验收集不允许出现配招对照复用。
3. 运行 `unified_fit.py <目录> --previous <原轮> --replay <同父模型的补充轮> --value-penalty 0.05 --value-scale 0.67`。没有同父模型数据时省略 `--replay`。训练前检查阵容隔离，训练后检查历史校准集的策略交叉熵和价值均方误差。
4. 放置原轮推理文件 `incumbent.net`，将它和新生成的 `ordinary.net` 复制一份到 `verify`。对主目录和 `verify` 各运行一次 `--simulate --zero all-arena <目录> ordinary incumbent 64`。运行 `check_expanded.py <目录> <原轮>` 检查两组比赛、旧配招子集和历史预测。附加 `--list-as <新名称>` 只将通过的模型加入可选列表。

## ZER7 对手技能注意力

ZER6 对双方存活宠物做注意力计算。ZER7 再用我方场上宠物的表示查询敌方最多 24 个技能。每个技能携带技能向量、PP、是否已知有 PP、是否在场、血量、护盾、防控、束缚和负面免疫信息。空位和已耗尽的技能不参与这条分支，未知 PP 保留。没有可用技能时分支输出为零。新分支在混合层激活前加入 32 维输出，新增 768 个参数。

从同一阵容池的 ZER6 升级时，在新目录内放入上轮的 `ordinary.net` 和 `ordinary.pt`，分别改名为 `parent.net` 和 `parent.pt`。复制上轮的 `schema.json`、`probes.json`、`roster.json`、`builds.json` 和 `rejected.json`。按顺序运行以下命令，前两条使用 CombatRecoveryChecks 的模拟入口。

~~~text
--simulate --zero gpu-loadout-play <新目录> 20270119 582
--simulate --zero gpu-forks <新目录> 4 16
unified_fit.py <新目录> --previous <上轮> --attention-forks --skill-attention --calibrate-value --value-penalty 0.05
~~~

升级时将新分支的输出投影初始化为零，逐行核对历史预测，再用整局胜负、搜索分布和成对续局结果训练所有参数。独立对照可使用同一批自博弈和续局数据，在另一个目录省略 `--skill-attention` 从同一 ZER6 父模型重新训练。对已训练的 ZER7 单独清零 `skill_v.weight` 能测出该分支对当前输出的直接影响，无法替代独立训练对照。

在新目录和 `verify` 下分别对上轮 `incumbent.net` 与现役 `six.net` 做 64 次搜索的换边对测。用 `check_expanded.py <新目录> <上轮> --live-baseline <现役目录>` 验证两组结果、旧配招子集和历史校准。只有全部通过时才可用 `--list-as` 加入模型列表。此操作保留微端当前选择。

### 从同时行动的搜索分布学习对手应对

在同一局内，只有前后两行的公共状态相同、双方状态与队伍特征精确互换、结局符号相反，才使用对方的访问分布。单边被控、强制补位等缺少另一方决策的记录仍用于常规策略和价值训练。无法唯一配对时跳过辅助目标。

`--reply-weight` 控制额外的交叉熵损失。对方使用技能时，按在场宠物对应技能的注意力概率计算。对方换宠时，把该后排宠物可用技能的注意力概率相加，不假定它将使用哪一招。标签来自带根噪声的自博弈搜索，只在训练使用。模型导出格式和微端输入仍为 ZER7。

`--outcome-credit` 在记录了随机选择的回合，用终局结果调整已访问动作的目标分布。对手应对标签始终取调整前的搜索分布。`--ema` 用衰减率 0.99 维护全参数移动平均，在校准和导出时使用，优化器仍更新全部在线参数。

本次试验从第 8 轮开始，`gpu-loadout-play` 使用种子 20270121 和 1164 局，`gpu-forks` 使用 2 对续局和 16 次搜索。训练命令如下。

~~~text
unified_fit.py <新目录> --previous <第8轮目录> --attention-forks --skill-attention --calibrate-value --value-penalty 0.05 --reply-weight 0.055 --outcome-credit --ema --replay <第9轮目录>
~~~

补充回放只取同一父模型生成的训练局。两组留出的换边对测数据不参与训练和轮次选择。重跑时为不同候选保留各自的模型与验收记录。

### 增加训练搜索预算并复用分支结果

`gpu-loadout-play` 和 `gpu-self-play` 在局数后接受可选的每步搜索次数，默认为 64。第 11 轮从通过验收的第 8 轮权重出发，按以下参数生成新数据。独立对测仍统一为双方每步 64 次搜索。

~~~text
--simulate --zero gpu-loadout-play <新目录> 20270123 582 128
--simulate --zero gpu-forks <新目录> 2 32
unified_fit.py <新目录> --previous <第8轮目录> --attention-forks --skill-attention --calibrate-value --value-penalty 0.075 --reply-weight 0.035 --outcome-credit --ema --replay-forks --replay <第10轮目录>
~~~

`--replay-forks` 将补充训练局的成对续局纳入策略损失。先核对父模型、训练阵容、决策行、可用动作与模拟器产生的终局记录，再拼接各组。结果保留在 `fit.json` 的 `forks` 和 `replay_forks`，二者分别记录续局预算和文件校验值。补充训练局的原始搜索分布作为回放样本保存。通过历史校准门槛后，使用新目录本身的两组留出阵容做换边对测。

## 方法

- 用前五场的行动前状态生成训练局，第六场单独生成验证局，第七场按 78 个行动前快照留出。样本允许从中盘或补位开始。根节点按当时可操作栏过滤，缺失 PP 沿用现有估计。模拟器若标记技能部分实现或结算不明就中止试验。
- 双方独立按 PUCT 选择，再一起用 BattleSimulation 结算。分支按联合动作、同速和相关抽签结果拆开。每次最多走 12 个决策步骤，补位消耗一步树深，不消耗自然回合。模拟整局每步重新搜，任一队全灭才记结果。150 自然回合或 190 步仍未结束则记未决，训练时整局丢弃。
- 冷启动使用均匀先验与零估值。加载网络后对合法动作做 softmax，非终局用双方价值头输出差的一半。只有生成自对弈样本时才在根节点混入 25% 的狄利克雷噪声。训练用双方的根访问分布和实际模拟终局结果，跳过唯一合法动作的训练行。输入包括当前宠物、血量、护盾、异常、强化、防控、印记、种族和技能 PP 等。按训练集建立动作词表，未见种族或技能共享未知索引，仍按原 ID 结算。
- PyTorch 训练一个 64 隐藏单元的双头 MLP，选验证集价值均方误差加策略交叉熵最低的轮次。C# 用 CPU 推理，加载时用 PyTorch 测试向量交叉检查。训练数据各行按特征、访问概率、终局值排列，均为 float32，非法动作标为 -1。
- arena 每个种子交换控制方再打一局，用相同的环境随机流。timed 用每方每步毫秒数作软上限，至少覆盖根动作，受调度影响。review 和 deep 每个决策软上限 14.9 秒。continue 只固定我方首个动作，对方同一随机种子下独立选择，之后双方都用同一续打策略，每步 96 次搜索。
- 威力段按 0.8 至 1.0 浮动。实战模拟和自对弈为双方独立抽样，同一方同一自然回合共用一次浮动。树搜索使用 0.8、0.9、1.0 三档，权重为 1、4、1。固伤不独立判暴。部分印记、面板和 PP 依赖推断。
- 用 `--simulate --zero audit-files 文件1.jsonl 文件2.jsonl` 离线读取各文件首场战斗。每一步从该步前盘面重算，输出到 `artifacts/ZeroTrial/audit-files/day.jsonl`。低中高三档共享实战暴击和未命中记录，未强制重放先后手。它们只是三次抽样，不能用来证明某个伤害绝对不可能。
