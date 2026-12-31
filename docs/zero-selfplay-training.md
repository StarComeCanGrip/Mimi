# 从零训练一个会同时选招的对战 AI

> **给接手的 AI**　请在一个新目录里实现并运行下面的训练流程。允许使用目标游戏的规则模拟器和合法取得的起始局面。从随机初始化开始，不读取现成模型或既有训练集。先跑通文末独立示例，再替换成目标游戏。交付源码、词表、训练配置、每代数据统计、最佳检查点、换边评测报告和可复现命令。如果缺少真实规则，列出缺口，把示例结果和目标游戏结果分开。

只需转发这一个 Markdown 文件。文末附完整 Python 代码，不依赖 Mimi、私人战报、已有权重或外部模型服务。目标是让另一套项目训练出自己的策略与价值网络。具体胜率取决于规则实现、局面覆盖和计算预算。

## 1. 先跑一个完整闭环

在空目录将文末唯一的 Python 代码块保存为 `train_demo.py`。使用 Python 3.10 以上和 PyTorch 2.2 以上。以下命令在已激活的独立 Python 环境中执行。

~~~sh
python -m pip install torch
python train_demo.py
~~~

示例游戏有轻击、消耗蓄力的重击、恢复蓄力的格挡。双方同时选择，然后共同结算。脚本在 CPU 上生成训练局、训练两代、按验证集选检查点，再让新模型和无网络搜索换边对战。输出首行是新建的临时目录，里面的 `gen1.pt` 和 `gen2.pt` 都由本次训练产生。脚本只会读回它刚写出的最佳检查点。需要长期保留时改成自己的独立实验目录。

**读结果**　`rows` 统计双方有效决策行。`validation CE+MSE` 是验证集两项损失之和，越低越好。`W/L/D/unfinished` 依次是模型胜、负、平、未决。示例只做 8 对换边局，平局可能很多，第二代也可能退步。跑通这一关只说明数据和代码能闭环。

## 2. 将示例换成你的游戏

先把模拟器写成可以独立测试的模块。示例中的状态是不可变元组，真实实现可用深拷贝或可恢复的状态帧。搜索分支不能改动对战本体。

| 要替换的接口 | 输入与输出 | 验收条件 |
| --- | --- | --- |
| `starts` | 可重建的初始局面或行动前快照 | 不含下一步真实出招、未来随机结果或最终胜负 |
| `legal(s, seat)` | 给指定席位返回合法动作 ID 列表 | 非终局至少一项。受控、PP 用尽、换人限制都生效 |
| `step(s,a,b,rng)` | 同时提交两个动作，生成新状态 | 两边只看行动前信息。结算先手、伤害、减伤、回复、PP、状态与换人。区分自然回合和补位 |
| `terminal(s)` | 从固定席位 0 看，胜 +1、负 −1、平 0、未结束 None | 同归于尽可以是平局。达到算力上限时单独标未决 |
| `encode(s, seat)` | 从指定席位看见的定长特征 | 自己排前，对方排后。不可见信息必须使用统一估计或未知标记 |
| `action_key(s,seat,move)` | 可执行动作映射到网络词表下标 | 保留原动作供模拟器执行。演示的三个 ID 恰好等于词表下标 |

先写确定性测试。给定状态、动作和种子应能重复得到相同后继。将两条搜索分支按相反顺序求值，根局面应逐字段不变。可用一个真实结算记录对照单步。规则未实现、随机状态没有正确恢复或合法动作不一致时，隔离出错对局并报告原因，防止错误标签进入训练。

目标有补位时，增加 `advanced_turn` 返回值。补位双方仍在同一个搜索节点选动作，存活方仅有等待，阵亡方选替补。补位消耗一个树深步骤，自然回合计数保持不变。受控导致的正常回合停动依然消耗自然回合。为每局分别维护决策步数和已结算自然回合数。

## 3. 数据拆分和动作词表

没有历史战报也能训练。先按规则生成合法初始阵容和局面，把同源局面、换边副本和全部续局划入同一组，然后按组分训练、验证、测试。记录来源 ID、种子、规则版本。若追求陌生阵容泛化，应按阵容组合另做留出测试。

原实验从 7 场历史对战提取 244 个行动前局面，前 5 场的 146 个用于生成训练局，第 6 场的 20 个用于生成验证局，第 7 场的 78 个留作评测。历史局面只提供起点。训练标签来自之后模拟出的搜索分布和终局胜负。新项目不需要这 7 场记录。

**词表只从训练组建立一次。** 原实验将未知、等待放在下标 0、1，后接去重排序的负物种 ID 和正技能 ID。比如要换到第 3 个位置，模拟器接收 −3，网络使用那个位置对应的负物种 ID。原始可执行动作一直保存在树节点中。两个动作落到同一词表项时，训练目标累加访问占比。若游戏允许同种角色重复且配置不同，建议改用含队伍位置的动作编码，重新生成词表和全部样本。模型、词表和特征版本一起保存。

## 4. 如何确定模型大小

用 `K` 表示词表大小，`D` 表示输入维度。附录只用 5 个特征、3 个动作。迁移时将硬编码的 `D,K` 改成由编码器和词表推导。下面给出本项目的六宠、四技能示例，方便另一位 AI 按相同架构实现。

| 位置 | 特征 |
| --- | --- |
| 全局 4 维 | min(回合/100,1)、回合奇偶、场地 ID/20、剩余场地回合/8 |
| 每方 0–6 | 前台精力/800、护盾/400、阵亡标记、异常数量/4、两种血脉标记各 1 维、最长有效防控/8（永久计 1） |
| 每方 7–16 | 7 个强化等级各除以 6、免疫负面、束缚、硬控 |
| 每方 17–19 | 存活数/6、存活总精力/4800、存活宠物总 PP/150 |
| 每方随后三个 K 维区段 | 当前物种独热向量、存活宠物按物种累加精力/800、前台携带技能按动作下标写入 (PP+1)/12，未携带为 0 |

`D = 4 + 2 × (20 + 3K)`。原实验 K=66、D=440，网络是 `Linear(440,64) → ReLU → Linear(64,67)`。前 66 个原始输出为策略 logits，最后一个取 tanh 得到价值。两项任务共享隐藏层。新游戏应按实际量纲调整分母，并保存特征顺序。若需要区分异常种类、持续回合或多个相同物种，就扩展编码并重训。

## 5. 让树搜索产生教师信号

每个节点为两边各维护一张动作统计表。每项存先验 P、访问数 N、累计收益 W。双方分别依照自己的统计表选动作，任何一方都不能先看到对方本次所选动作。每次从根状态的独立副本向下推演。实际结算、搜索模拟和探索采样使用分离的随机数流。

~~~text
无网络时 P = 1 / 合法动作数
有网络时 P = softmax(合法动作的 logits)
仅在自我对弈的根节点混入探索噪声，P = 0.75 × P + 0.25 × Dirichlet(1,…,1)
访问过的动作 Q = W/N，未访问的动作 Q = 0
优先分 = Q + 1.65 × P × sqrt(1 + 节点访问数) / (1 + N)
选择最高分，完全同分时随机打破平局
~~~

同时结算后，按双方动作和随机后继区分子节点。附录直接把完整后继元组放进键里，真实游戏需包含所有会改变后续结算的状态，例如印记、同速结果导致的状态差异和技能回补。遇到新节点先展开并评估，已有节点继续搜索，每次最多 12 个决策步。终局优先用真实结果。

~~~text
V = (tanh(席位0价值原始输出) - tanh(席位1价值原始输出)) / 2
无网络时非终局叶子返回 0，有网络时返回 V
回传时席位0所选动作 W += 结果，席位1所选动作 W -= 结果
双方所选动作各增加一次访问，节点只增加一次访问
~~~

每层含双方同时行动，回传只按席位改符号。训练自我对弈时同一棵树可产出双方分布。不同控制器对测时应各搜一棵树，只取各自控制席位的动作。评测关闭根节点噪声。下表和第 7 节的历史数据来自早期混合评分实验，复现本版时应重新测量。

## 6. 训练标签和两代迭代

1. 第一次关闭网络，使用均匀先验和零初值产生自我对弈。每次出招前保存双方各自的特征与根访问分布。某一方只有一个合法动作时，只跳过这一方的样本。
2. 目标策略 π 是各动作访问数除以实际根访问次数。非法项写 −1，合法但未访问写 0。例子中访问数为 12、4、非法，目标就是 `[0.75, 0.25, -1]`。探索出招和训练标签分开，不能用最后选中的单招覆盖分布。
3. 自我对弈开始的前 12 个自然回合按访问数平方归一化抽招，此后每步有 15% 概率继续探索。其他时候按访问数最大选招，同票按平均价值。评测关闭出招探索。
4. 直到终局才回填标签 z。席位 0 赢则该方所有样本填 +1，对方填 −1，平局双方填 0。原实验上限为累计模拟 150 个自然回合或 190 个决策步，触及上限仍未结束，丢弃整局待写样本。附录用 40 步快速检查。
5. 每行依次存 `D 个特征 | K 个策略目标 | 1 个终局值`，可用小端 float32。原实验每行 507 个数。训练时先屏蔽非法 logits，策略用软目标交叉熵，价值用 tanh 输出与 z 的均方误差，等权相加。附录的 `loss`、`fit` 可直接作为模板。
6. 用第一轮训练数据训练 gen1。让 gen1 引导第二轮自我对弈。合并两轮数据，**重新随机初始化网络**训练 gen2。原实验每次训练用 PyTorch 种子 413、AdamW、学习率 0.002、批量 1024、16 个 epoch。每轮打乱，保留固定验证集上 CE+MSE 最小的检查点。测试集只用于最终比较。

| 原实验阶段 | 起点 | 模拟预算 | 起始种子 | 产出 |
| --- | --- | --- | --- | --- |
| 第一轮无网络自我对弈 | 训练组 | 1,920 局，每步 64 次访问 | 30000 | 127,798 行 |
| 固定验证集，无网络 | 验证组 | 384 局，每步 64 次 | 40000 | 27,818 行 |
| 第二轮 gen1 引导 | 训练组 | 1,440 局，每步 80 次 | 50000 | 106,081 行 |
| gen2 重新训练 | 两轮合并 | 233,879 行 | 413 | 原实验选中第 10 轮 |

这些是一次历史实验的规模与结果。新游戏从附录规模开始，跑通后逐步扩大局面覆盖和预算。样本量与最佳轮次应由本次运行产生。

## 7. 怎样知道模型有没有用

对同一留出局面和环境种子打两次，交换有网络与无网络控制器的席位。两局都从相同状态开始，保持规则、随机抽取顺序和预算一致。对照组使用均匀先验，非终局叶子返回零。报告网络视角的胜、负、平、未决、每步访问数和耗时。已决胜率按 胜/(胜+负) 计算，无胜负时写“无可计算结果”。

先比较相同访问次数，再比较相同时间。附录实现第一组。第二组需要用单调时钟分别给每个控制器计时，让搜索至少覆盖双方较多一侧的合法动作数，再按预算停止，记录实际访问数和超时量。原实验每组 312 对换边局。每步 128 次访问时网络胜 386、负 233、未决 5，已决胜率 62.4%。约 5 毫秒预算时胜 277、负 339、未决 8，已决胜率 45.0%。固定访问的收益可能被推理开销抵消。两组都来自同一场留出战报的多个快照，不能把这些续局当成独立实战，也不能据此声称击败其他 AI 引擎。

**接手 AI 的交付检查**

- 先给出示例运行命令与两代实际输出，再说明替换了哪些环境接口、还缺哪些规则。没有运行过的实验明确写“未运行”。
- 验证各方根访问数之和分别等于该步预算，非法动作从不执行，每行非负策略项和为 1。用同一局双方样本核对终局符号相反。
- 输出训练、验证、测试来源交集检查，逐代记录完成局、未决局、有效行数、验证损失及选中轮次。保存词表、配置、种子、规则版本和权重。
- 从磁盘重新加载本次训练的检查点，比较固定输入的原始输出。若跨语言导出，记录最大绝对误差。提交换边明细与两种预算报告，若退步保留基线并分析原因。
- 文末示例验证训练闭环。要声称适用于目标游戏，还必须完成目标游戏的模拟器接入、重新采样、训练和独立评测。

## 附录　可运行的最小训练示例

~~~python
"""Python 3.10+ / PyTorch. Standalone simultaneous-move self-play smoke test."""
import math
import random
import tempfile
from pathlib import Path

import torch
from torch import nn

torch.set_num_threads(1)
torch.manual_seed(413)
D, K = 5, 3
# state = (turn, hp0, hp1, charge0, charge1), side is 0 or 1
# 0 = strike, 1 = heavy (costs one charge), 2 = brace (regain one)
def legal(s, i):
    return [0, 1, 2] if s[3+i] else [0, 2]

def encode(s, i):
    j = 1-i
    return [s[0]/20, s[1+i]/12, s[3+i]/2, s[1+j]/12, s[3+j]/2]

def step(s, a, b, rng):
    assert a in legal(s, 0) and b in legal(s, 1)
    # One shared, independent shock per turn affects both attacks equally.
    bonus = rng.randrange(2)
    def hit(m, response):
        return max(0, (2, 5, 0)[m] + (bonus if m != 2 else 0)
                   - (4 if response == 2 else 0))
    def charge(q, m):
        return min(2, q + (0, -1, 1)[m])
    return (s[0]+1, max(0, s[1]-hit(b, a)), max(0, s[2]-hit(a, b)),
            charge(s[3], a), charge(s[4], b))

def terminal(s):
    if min(s[1:3]) == 0:
        return int(s[1] > 0) - int(s[2] > 0)
    return None

def model():
    return nn.Sequential(nn.Linear(D, 64), nn.ReLU(), nn.Linear(64, K+1))

@torch.no_grad()
def search(root, net, budget, seed, self_play=False):
    rng = random.Random(seed)
    def expand(s):
        raw = (net(torch.tensor([encode(s, i) for i in (0, 1)], dtype=torch.float32))
               if net is not None else torch.zeros(2, K+1))
        arms = []
        for i in (0, 1):
            moves = legal(s, i)
            probs = raw[i, moves].softmax(0).tolist()
            # [prior, visits, sum of returns from this seat's perspective]
            arms.append({m: [p, 0, 0.0]
                         for m, p in zip(moves, probs)})
        v = (raw[0, -1].tanh()-raw[1, -1].tanh()).item()/2
        return arms, {}, v

    def pick(row):
        scale = 1.65 * math.sqrt(1 + sum(x[1] for x in row.values()))
        def key(m):
            p, n, w = row[m]
            return (w/n if n else 0) + scale*p/(1+n)
        peak = max(map(key, row))
        return rng.choice([m for m in row if key(m) == peak])

    def visit(node, s, depth):
        arms, children, _ = node
        a, b = map(pick, arms)
        t = step(s, a, b, rng)
        v = terminal(t)
        if v is None:
            key = (a, b, t)  # includes the complete successor in this small game
            if key not in children:
                children[key] = expand(t)
                v = children[key][2]
            elif depth+1 >= 12:
                v = children[key][2]
            else:
                v = visit(children[key], t, depth+1)
        for row, move, sign in ((arms[0], a, 1), (arms[1], b, -1)):
            row[move][1] += 1
            row[move][2] += sign*v
        return v

    tree = expand(root)
    if self_play:
        for row in tree[0]:
            noise = [rng.expovariate(1) for _ in row]
            for item, x in zip(row.values(), noise):
                item[0] = 0.75*item[0] + 0.25*x/sum(noise)
    for _ in range(budget):
        visit(tree, root, 0)
    for row in tree[0]:
        assert sum(x[1] for x in row.values()) == budget
    return tree[0]

def play(start, seed, net, budget, seat=None):
    s = start
    env, policy = random.Random(seed), random.Random(seed ^ 137)
    pending = []
    for t in range(40):
        key = seed*397 + t*7919
        if seat is None:
            rows = search(s, net, budget, key, self_play=True)
        else:
            # Two independent searches. Each controller sees only the pre-move state.
            rows = [search(s, net if i == seat else None, budget,
                           key if i == 0 else ~key)[i] for i in (0, 1)]
        explore = seat is None and (t < 12 or policy.random() < 0.15)
        pair = []
        for i, row in enumerate(rows):
            pi = [-1.0]*K
            for m, (_, n, _) in row.items():
                pi[m] = n/budget
            if seat is None and len(row) >= 2:
                pending.append((encode(s, i), pi, 1-2*i))
            if explore:
                move = policy.choices(list(row), weights=[r[1]**2 for r in row.values()])[0]
            else:
                move = max(row, key=lambda m: (row[m][1], row[m][2]/max(1, row[m][1])))
            pair.append(move)
        s = step(s, *pair, env)
        z = terminal(s)
        if z is not None:
            return z, [x+p+[sign*z] for x, p, sign in pending]
    return None, []

def generate(starts, count, budget, seed, net=None):
    rows = []
    for i in range(count):
        _, batch = play(starts[i % len(starts)], seed+i, net, budget)
        rows.extend(batch)
    assert rows
    data = torch.tensor(rows, dtype=torch.float32)
    p = data[:, D:-1]
    assert torch.isfinite(data).all() and data.shape[1] == D+K+1
    assert torch.allclose(p.clamp_min(0).sum(1), torch.ones(len(rows)))
    assert all(z in (-1, 0, 1) for z in data[:, -1].tolist())
    return data

def loss(net, data):
    p = data[:, D:-1]
    out = net(data[:, :D])
    logits = out[:, :-1].masked_fill(p < 0, -1e6)
    ce = -(p.clamp_min(0)*logits.log_softmax(1)).sum(1).mean()
    mse = (out[:, -1].tanh()-data[:, -1]).square().mean()
    return ce+mse

def fit(data, valid, path):
    torch.manual_seed(413)
    net = model()
    opt = torch.optim.AdamW(net.parameters(), lr=0.002)
    best = math.inf
    for epoch in range(1, 17):
        net.train()
        for ix in torch.randperm(len(data)).split(1024):
            opt.zero_grad(set_to_none=True)
            loss(net, data[ix]).backward()
            opt.step()
        net.eval()
        with torch.no_grad():
            v = loss(net, valid).item()
        if v < best:
            best = v
            torch.save(net.state_dict(), path)
    net.load_state_dict(torch.load(path, map_location="cpu", weights_only=True))
    print(path.name, "rows", len(data), "validation CE+MSE", round(best, 5))
    return net.eval()

if __name__ == "__main__":
    out = Path(tempfile.mkdtemp(prefix="duel-training-"))
    print("outputs", out)
    tr = [(0, 12, 12, 1, 1), (0, 9, 11, 2, 0), (0, 11, 9, 0, 2)]
    va = [(0, 10, 10, 1, 0)]
    test = (0, 11, 12, 2, 1)
    a = generate(tr, 48, 16, 30000)
    valid = generate(va, 12, 16, 40000)
    gen1 = fit(a, valid, out/"gen1.pt")
    b = generate(tr, 36, 20, 50000, gen1)
    gen2 = fit(torch.cat([a, b]), valid, out/"gen2.pt")
    results = []
    for seed in range(60000, 60008):
        for seat in (0, 1):
            z, _ = play(test, seed, gen2, 32, seat)
            results.append(None if z is None else z*(1-2*seat))
    print("W/L/D/unfinished", [results.count(z) for z in (1, -1, 0, None)])
~~~
