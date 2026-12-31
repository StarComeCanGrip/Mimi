"""Aggregate matched full-team scenarios. Do not mix removal and action studies."""
import csv
from collections import Counter
from pathlib import Path

OUT = Path(__file__).resolve().parents[4] / "artifacts/League"


def read(suffix):
    with (OUT / f"queen_suo{suffix}.csv").open(encoding="ascii") as f:
        rows = list(csv.DictReader(f))
    keys = set()
    for r in rows:
        key = tuple(r[k] for k in ("study", "mask", "guard", "plan", "reply"))
        assert key not in keys
        keys.add(key)
        for k in list(r)[5:]:
            r[k] = int(r[k])
        assert r["wins"] + r["losses"] + r["draws"] == r["n"]
        assert 0 <= r["twoHandled"] <= r["twoAlive"] <= r["n"]
        assert r["reserve"] <= r["alive"] <= r["n"]
        assert r["turns"] <= 100 * r["n"]
        if r["study"] == "0" and r["reply"] == "exit" and r["guard"] != "0":
            assert r["escape"] == r["n"]
    assert len(keys) == 1698
    return rows


def summary(rows, study, plan, mask=0, guard=None, reply=None):
    total = Counter()
    for r in rows:
        if r["study"] != str(study) or r["plan"] != plan or r["mask"] != str(mask):
            continue
        if guard is not None and r["guard"] != str(guard) or reply and r["reply"] != reply:
            continue
        total.update({k: v for k, v in r.items() if isinstance(v, int)})
    assert total["n"] > 0
    return total


def rate(r, key="wins"):
    return f'{100*r[key]/r["n"]:.1f}%'


def report():
    base, gear, full, spent = [read(s) for s in ("", "_gear", "_dec29", "_dec29r5")]
    n = sum(r["n"] for data in (base, gear, full, spent) for r in data)
    lines = ["# 毒后的三个对位怎么分配", "",
             f"共 {n:,} 次模拟，四套输入各 {n//4:,} 次，使用相同种子做对照。单局最多 100 回合，双倒或到限未决均不计胜。比例只用于比较同一情景内的路线。", "",
             "12 月 29 日一场胜局中，我方毒后对恶魔伯爵先后用了寂灭、娑罗、寂灭、幻魅，第 5 回合换恶灵总长。对方毒后第 17 回合才登场，没有毒后内战，对方也没有娑儿或恶豹。下表均为假设对局。", "",
             "我方沿用这场的六宠面板与配招，毒后、恶豹、恶灵总长、娑儿、德罗拉、微笑柴可。满资源毒后 710 血，娑罗、寂灭、幻魅、虚弱分别 5、10、8、6 PP。第 5 回合版仅将毒后改为 468 血和 3、7、3、6 PP，其他成员仍按开局。对方固定娑儿、恶豹、毒后、恶灵总长、食猴鹰、微笑柴可，使用加装备模板。", "",
             "## 实战首发复盘", "",
             "对面恶魔伯爵（2941）首轮用 14 厄镜坠月防驱逐。毒后 10 寂灭没有删掉这招，但把 15 堕落治疗从 4 压到 2。第二轮应比较直接换 4 号恶灵总长和先用幻魅再换。直接换能趁早站场，旧宠免恐仍会被双龙淬火删招，月龙轮尾同 8 需按旧宠排速。幻魅先压输出要付一轮时间。若决定再用寂灭，明确目标是清掉堕落治疗，再评估转场。", "",
             "实战第 3 轮寂灭后堕落治疗归零。第 4 轮幻魅，第 5 轮毒后吃双龙后换出，第 6 轮恶灵总长用骸灵贯穿，对面转路西法。伯爵一走就清除它身上的虚弱。若提前上总长，双龙可能仍有 PP，先比较囚界保行动，不能照搬第 6 轮出招。以上为局面复核，未将伯爵纳入下方模拟。", "",
             "## 先看互废以后谁能收场", "",
             "每格 1,458 局，双方各从后三个位置选择一只作为前台，交叉九种首发。各列在开局移除指定资源，其他状态不变。互废用双方对应宠物都倒下近似，不包含达成交换的代价和概率。", "",
             "|我方毒后|存活恶豹|保持原状|只断敌琪花|只失我毒后|我毒后换敌娑儿|只去敌毒后|双方毒后都倒|",
             "|---|---|---:|---:|---:|---:|---:|---:|"]
    for title, rows in (("满资源",full),("第 5 回合",spent)):
        for mask, label in enumerate(("双方","仅敌方","仅我方","均无")):
            values = [rate(summary(rows,1,p,mask)) for p in ("intact","cutHerb","loseQ","loseBoth","loseEnemyQ","tradeQ")]
            lines.append("|"+"|".join([title,label]+values)+"|")
    lines += ["", "我方恶豹在而敌恶豹已倒时，毒后交换的机会成本下降。我方恶豹先倒而敌恶豹还在时，优先保留接手。只去掉敌毒后还会减少对方一个队员，整队胜率变化不能全部归因于恶豹。", "",
              "## 对娑儿", "",
              "双方全员存活，每行 3,780 局。娑儿无保护、刚用瘴满雾、刚用萌生枝三种起点，各测七种应对。第一次碰面结束取任一方换走、倒下或达到上限。断琪花只计娑儿存活且琪花空，保留双招只计毒后存活且娑罗、寂灭均有 PP，仍需判断能否出手。", "",
              "|起点|我方策略|整局胜率|未决或双倒|平均整局回合|首次对位至少十轮|断琪花|保留双招|",
              "|---|---|---:|---:|---:|---:|---:|---:|"]
    def line(title,label,r):
        values = [title,label,rate(r),rate(r,"draws"),f'{r["turns"]/r["n"]:.1f}',rate(r,"tenPlus"),rate(r,"herbEmpty"),rate(r,"reserve")]
        lines.append("|"+"|".join(values)+"|")
    plans = {"auto":"原模拟策略","pivot":"尽早尝试换人","weakPivot":"优先虚弱无力再换人","charmPivot":"优先幻魅再换人","drain":"虚弱后继续删招","seal":"优先寂灭","charm":"虚弱与幻魅交替","cut":"断琪花再转场","budget":"为恶豹留招，必要时提前撤"}
    for title,rows in (("满资源",full),("第 5 回合",spent)):
        for p,label in plans.items():
            line(title,label,summary(rows,0,p))
    lines += ["", "留招方案在敌恶豹存活且娑罗余量不超过 2、寂灭不超过 4 或血量不足一半时尝试提前撤。这里只测这组阈值，实战看实际斩杀、删回和换点。被束缚时先比较幻魅解缚，敌方仍能再缚。虚弱未命中也自耗。", "",
              "### 断琪花再转场遇到不同应对", "",
              "|起点|娑儿策略|整局胜率|未决或双倒|平均整局回合|首次对位至少十轮|断琪花|保留双招|",
              "|---|---|---:|---:|---:|---:|---:|---:|"]
    for title,rows in (("满资源",full),("第 5 回合",spent)):
        for key,label in (("auto","原模拟策略"),("herb","优先琪花"),("vine","优先毒草"),("mist","续瘴满雾"),("branch","续萌生枝"),("mix","看上轮招改用毒草或琪花，续萌生枝"),("exit","尽早撤退")):
            line(title,label,summary(rows,0,"cut",reply=key))
    lines += ["", "## 毒后对恶豹", "",
              "按本次指定规则，幻魅削威力 66% 一回合，虚弱无力命中削威力 40% 三回合。后生效的虚弱覆盖前者。有效期内施加方主动换下或阵亡，效果持续到目标离场。测试覆盖两种持续期、换人失败、阵亡补位、同轮双方换人、返场和未命中。", "",
              "每行 1,620 局，敌方按原模拟策略、孤爪后蓄力进攻、孤爪后三重消耗三种路线。已强化时设孤爪余 4、物攻 +1、血月余 3。只统计双方仍对位到第二轮且我方毒后活过第二轮的占比，提前换走不计入。", "",
              "|毒后|恶豹|虚弱后寂灭|幻魅后寂灭|连续寂灭|连续娑罗|",
              "|---|---|---:|---:|---:|---:|"]
    for title,rows in (("满资源",full),("第 5 回合",spent)):
        for g in (0,1):
            values = [rate(summary(rows,2,p,guard=g),"twoAlive") for p in ("weakSeal","charmSeal","sealExit","reflect")]
            lines.append("|"+"|".join([title,"已有孤爪和蓄力" if g else "双方刚上"]+values)+"|")
    lines += ["", "9 虚弱慢于三重，满速同 9 也慢于恶豹。寂灭只倒置出手时已经存在的正强。能活两轮不等于能单杀或成功撤退。", "",
              "## 毒后内战", "",
              "每行 1,620 局，敌方原模拟策略、前两轮互抢寂灭、寂灭后幻魅等权。脚本只指定我方起手或换人意图。", "",
              "|起点|我方策略|整局胜率|首次对位结束仍有娑罗和寂灭|曾尝试换人失败|","|---|---|---:|---:|---:|"]
    for title,rows in (("满资源",full),("第 5 回合",spent)):
        for p,label in (("auto","原模拟策略"),("duel","寂灭后再寂灭"),("cleanse","寂灭后幻魅"),("pivot","能走就尝试换人")):
            r=summary(rows,3,p)
            lines.append(f'|{title}|{label}|{rate(r)}|{rate(r,"reserve")}|{rate(r,"blocked")}|')
    lines += ["","## 对照与局限","","昨天的毒后队另测原面板和加装备两版。下表每格 3,780 局，均是对娑儿的整队胜率。","","|模板|尽早换人|虚弱后换人|继续删招|断琪花转场|留招提前撤|","|---|---:|---:|---:|---:|---:|"]
    for title,rows in (("原面板",base),("加装备",gear),("今日满资源",full),("今日第 5 回合",spent)):
        lines.append("|"+title+"|"+"|".join(rate(summary(rows,0,p)) for p in ("pivot","weakPivot","drain","cut","budget"))+"|")
    lines += ["","恶豹蓄力冲锋按正强化等级总和与负强化等级绝对值总和比较。前者严格较大才强制重置并穿透免疫负面。无负强化按 0 计。测试覆盖只有正强化、正负总等级相等、项数与总等级判断相反及仅免异常等情形。", "",
              "不同队伍的排序会变化。脚本分支等权，复用原六回合开局先验，首次对位后回到原整队策略。伤害、状态持续、血脉、换宠和装备简化。非必中技能一半场次按约两成落空施压，另一半不加随机落空。没有按真人选招频率和命中率标定，重复种子与确定性分支不能视为独立实战样本，小幅领先不宜当作稳定优势。"]
    (OUT/"毒后长回合对位.md").write_text("\n".join(lines)+"\n",encoding="utf-8")
    print(n, "simulations checked")


if __name__ == "__main__":
    report()
