"""Summarize directed entry probes without treating search scores as win rates."""
from collections import Counter, defaultdict
from pathlib import Path
import csv
import json

out = Path(__file__).resolve().parents[4] / 'artifacts/League'
names = dict(zip((3174,3366,2744,3109,3250,3443,2378,3305,3307,3229),
                 '恶豹 列车长 阿亚 娑儿 食猴鹰 柴可 毒后 猪蜻蜓 路西法 德罗拉'.split()))
alt = '孤爪后蓄力 囚界后独妙 气功后通臂 萌生枝 蔽日后困兽 谜画后笑而 寂灭 戏法后星瀚 晨星后炼狱 钻石风暴'.split()
normal = '孤爪 囚界 气功 瘴满雾 蔽日 谜画 娑罗 戏法 晨星 幻影神行'.split()
skills = {key:name for p in json.loads((out/'roster.json').read_text(encoding='utf-8'))
          for key,name in zip(p['slots'],p['skills'])}
skills[1033]='冰咆哮'

def load(depth):
    table = defaultdict(list)
    with (out/('entries3.csv' if depth == 3 else 'entries.csv')).open() as f:
        for row in csv.DictReader(f):
            r = {k:int(v) for k,v in row.items()}
            table[r['mine'],r['rival'],r['state']].append(r)
            assert 0 <= r['blocked'] <= r['total'] == 432
            assert 0 <= r['guardBlocked'] <= r['guardTotal'] == 432
            assert 0 <= r['catch'] + r['landed'] <= 108
            assert r['lateCatch'] == 0
    assert len(table) == 300
    for rows in table.values():
        assert sorted(r['gear'] for r in rows) == list(range(4))
    return table

two, three = load(2), load(3)
lines = ['# 后排接场对位实测', '',
    '## 先看换人窗口','',
    '|敌方前台|我方优先比较|失去优势的条件|','|---|---|---|',
    '|列车长|阿亚。怕骸灵先开气功，有保护时用通臂抢在换宠前打双克|主动切入会先吃慢独妙或仗剑烙轨。气功盾和大回复要分别达标|',
    '|德罗拉、柴可|列车长。先用囚界保行动，再找后手独妙补差和倒疗|风暴续段或迷之微笑已能收头，或对方直接撤走|',
    '|食猴鹰|有三强时比较恶豹清强。困兽刚清强时比较列车长反打|低于困兽斩杀线，或对方能补回蔽日|',
    '|阿亚|刚开气功时柴可抢谜画，猪蜻蜓戏法备选|通臂已起，尤其控杀后补位，保护可能慢一拍|',
    '|娑儿|恶豹孤爪后蓄力，或猪蜻蜓戏法后星瀚|旧宠会被毒草束缚，或场地马上被琪花改回|',
    '|蔷薇毒后|初登路西法用晨星，娑儿用萌生枝。都能让先手娑罗没有伤害可返|免迷惑给毒后回槽，不能预支对面断招|',
    '|恶豹、满盾猪蜻蜓、带盾路西法|未见稳定强杀解。依次比较毒后先手返伤、同宠耗盾、猪蜻蜓旅途驱逐|被迫后手、对方续盾、驱逐条件不足时重新选人|',
    '', '## 三轮局面分','',
    '横向找敌方，纵向找我方。每格依次为普通补位和控杀后补位的三轮局面分均值。前两种起手各测四组配装。正分表示短期资源占优，接近零时看具体分支。驱逐会提前结束，得零分。', '',
    '|我方＼敌方|'+'|'.join(names.values())+'|','|---|'+'---:|'*10]

def mean(rows, key):
    return round(sum(r[key] for r in rows)/len(rows))

for a in names:
    cells=[]
    for b in names:
        rows=three[a,b,0]+three[a,b,1]
        cells.append(f"{mean(rows,'score'):+}/{mean(rows,'late'):+}")
    lines.append('|'+names[a]+'|'+'|'.join(cells)+'|')

lines.extend(['','## 如何读下面的对位表','',
    '- 普通补位列为两轮均分 → 三轮均分。括号内是三轮不同配装的最低至最高分。敌方只剩六成血、无盾、保护和场地最多一轮时单列三轮均分。',
    '- 起手列给出三轮搜索里出现最多的我方招式，同频时列出全部。它只比较敌方留场。未计后排价值和持续控制风险，不能直接当作实战指令。后手列只强制第一次对招后出。',
    '- 主动换入列为换宠失败或换入即倒的样本数，分别用无保护、带保护的原宠。每栏共 3456 个样本，含其余九只原宠各七成血、四个敌招、12 组随机情景、两种敌方起手、四种配装。保护模型统一设剩两轮、无盾，不代表每只宠都有这种防控。即使成功也可能损失旧宠的血量与 PP。',
    '- 主动换入后列为换成且存活的分支中，再对招一轮的最低分。与阵亡免费补位分开看。换前原宠的损耗没有并入新宠分数。',
    '- 两边各倒两只，按等最大精力估算全队已损三分之一。阿亚气功达到盾和回满条件。路西法默认携带晨星且首次登场，返场列另测堕落一印无盾。毒后用蔷薇。德罗拉按实装 618/171/367/520/299/401，第四格冰咆哮。列车长勇敢零速，其余满速。除德罗拉外按模拟天赋努力面板另加精力 120、主攻 90，双方独立选物防或魔抗加 90。',
    '- 每轮从可用招式中选对方最不利回应下平均分最高的一招。末轮 6 个固定样本，此前各 12 个，包含同速两序、部分未中与随机血脉。单独测试敌方首轮换向九只替补，原始表 catch 记未能换下次数，landed 记换入者资源受损次数。每行各有 108 次撤退测试。',
    '- 分值按双方当前血量比例、盾、PP、保护、强化和续段等差额估计，单倒 ±2000。盾和治疗可能拉高防守分。控制持续时间、随机命中、形态、换下保留效果有简化，未计整队波及和群疗价值。只用于筛选接场窗口，不能换算成真人胜率。'])

for b,first,second in zip(names,normal,alt):
    lines.extend(['',f'## 对手是{names[b]}','',f'起手 A 为{first}，起手 B 为{second}。六成血情景沿用 A。','',
        '|我方|A 普通补位|B 普通补位|起手 A / B|强制后手 A / B|敌六成血|主动换入受阻 无保护 / 有保护|主动换入后最低分|路西法返场 A / B|',
        '|---|---|---|---|---|---:|---|---:|---|'])
    for a in sorted(names,key=lambda a:-mean(three[a,b,0]+three[a,b,1],'score')):
        x,y=three[a,b,0],three[a,b,1]
        def pair(key):
            return ' / '.join(str(mean(rows,key)) for rows in (x,y))
        def interval(k):
            rows=three[a,b,k]
            values=[r['score'] for r in rows]
            return f"{mean(two[a,b,k],'score')} → {mean(rows,'score')} ({min(values)}～{max(values)})"
        def top(rows):
            counts=Counter(r['move'] for r in rows)
            return '或'.join(skills[k] for k,n in counts.items() if n==max(counts.values()))
        moves=' / '.join(map(top,(x,y)))
        blocked=' / '.join(str(sum(r[key] for r in x+y)) for key in ('blocked','guardBlocked'))
        low=min(min(r['next'],r['guardNext']) for r in x+y)
        cells=[names[a],interval(0),interval(1),moves,pair('late'),str(mean(three[a,b,2],'score')),blocked,
               str(low) if low!=10000 else '无',pair('repeat') if a==3307 else '—']
        lines.append('|'+'|'.join(cells)+'|')
(out/'后上对位.md').write_text('\n'.join(lines)+'\n',encoding='utf-8')
