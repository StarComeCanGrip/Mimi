"""Build the offline forum reference from saved public thread pages, never from battle data."""
import argparse
from collections import defaultdict
from pathlib import Path
import datetime
import json
import re
import unicodedata

HERE = Path(__file__).resolve().parent
ROOT = HERE.parents[3]
DATA = ROOT / "content/protocol/combat/data"
THREAD = "https://17roco.gamebbs.qq.com/forum.php?mod=viewthread&tid=152843"
HEADER = re.compile(r"^([^\s●]{1,16})\s+\S{1,7}(?:物理|魔法|变化|威力).*?(?:PP|先手值)", re.I)
ALIAS = re.compile(r"^([^—]{1,15})——(.+)$")
SKIP = re.compile(
    r"^(?:.*你可能还想看|部分(?:配置|专属)技能的效果，请分别参考|点击查看|(?:宠物|技能)(?:上线|增强)时间"
    r"|（\S+，拼音.*）$|\*相对原版改动或新增的部分已标注为粉色)"
)
# The original post sometimes uses the icon for an earlier form.
SPECIES = {"极丶先锋君主": 2374, "安琪": 2429, "洛基": 2428}
PAIRS = {3422: 3423, 3411: 3412}
# Typos, obsolete spellings and ambiguous skill names matched against the local catalog.
SPELLING = {
    "衔溟缀淞": 4001, "斫魂驱魔": 3996, "软喵翻滚": 3990, "斧冲刺": 3948,
    "奇屋冒险": 3905, "浑浊波纹": 3894, "喵喵随意拳": 3629, "不蠹": 3471,
    "Dc03冲击": 3049, "孤霜傲光": 2989, "怀霜凌云": 2227, "宵练飞雪": 2231,
    "通灵咒缚": 1642, "暴走冲锋": 1253, "夸父追日": 3531, "骤雨疾风": 3566,
    "幻光千影": 1753, "光风霁月": 1754, "冰冻": 331, "圣藤控制": 1009,
    "不屈意志": 1330, "嗜血": 1231,
}
# These three tables repeat another title over a different skill description.
CAPTIONS = {
    (2998, "倍道而进 翼系物理 威力100 PP8 先手值8"): 2831,
    (3046, "诡影撕裂 恶魔系物理 威力100 PP9 先手值9"): 2928,
    (2552, "趁势击 水系变化 PP8 先手值9"): 1960,
}


def clean(s):
    return "".join(c for c in s if unicodedata.category(c) != "Cf").strip()


def catalog(file):
    records = json.loads((DATA / file).read_text(encoding="utf-8-sig"))
    return {row["id"]: clean(row["name"]) for row in records}


pets = catalog("spirits.json")
skills = catalog("spirit_skills.json")
by_name = defaultdict(set)
for key, value in skills.items():
    by_name[value].add(key)


def skill_id(species, line, name):
    if (species, line) in CAPTIONS:
        return CAPTIONS[species, line]
    if name in SPELLING:
        return SPELLING[name]
    ids = by_name[name]
    if len(ids) != 1:
        raise ValueError(f"Review unmatched/ambiguous skill {species} {line}: {ids}")
    return next(iter(ids))


def parse_body(species, lines):
    traits = []
    body = traits
    moves = {}
    for line in lines:
        if SKIP.match(line):
            continue
        title, reference = HEADER.match(line), ALIAS.match(line)
        if not (title or reference):
            body.append(line)
            continue
        key = skill_id(species, line, (title or reference)[1])
        move = moves.setdefault(key, {"Id": key, "Name": skills[key], "Text": []})
        body = move["Text"]
        if reference:
            body.append(f"效果参照{reference[2]}。")
        else:
            if "ForumHeader" in move:
                raise ValueError(f"Duplicate title {species} {line}")
            move["ForumHeader"] = line
    for move in moves.values():
        move["Text"] = "\n".join(move["Text"])
        if not move["Text"]:
            raise ValueError(f"Missing description {species} {move}")
    if not moves:
        raise ValueError(f"No skills {species}")
    return "\n".join(traits), list(moves.values())


def extract_table(table):
    icons = [int(m[1]) for url in table.xpath(".//img/@file")
             if (m := re.search(r"combat/icons/(\d+)", url))]
    for br in table.xpath(".//br"):
        br.tail = "\n" + (br.tail or "")
    lines = [re.sub(r"\s+", " ", clean(line)) for line in table.text_content().splitlines()
             if clean(line)]
    first = SPECIES.get(lines[0], icons[0])
    ids = [first]
    if first in PAIRS:
        if icons[1] != PAIRS[first]:
            raise ValueError(f"Unexpected joint table {icons}")
        ids.append(icons[1])
    for i, key in enumerate(ids):
        if pets[key] not in lines[i]:
            raise ValueError(f"Unexpected species {key} {lines[i]}")
        traits, moves = parse_body(key, lines[len(ids):])
        yield {"Species": key, "Name": pets[key], "Traits": traits, "Moves": moves}


def extract(src, pages):
    from lxml import html
    for n in range(1, pages + 1):
        path = src / f"forum152843-{n}.html"
        tree = html.fromstring(path.read_text(encoding="utf-8-sig"))
        floors = {e.get("id"): e.text_content() for e in tree.xpath('//*[starts-with(@id,"postnum")]')}
        anchors = set(tree.xpath('//@id'))
        count = 0
        for post in tree.xpath('//*[starts-with(@id,"postmessage_")]'):
            pid = int(post.get("id").split("_")[-1])
            tables = post.xpath('.//table[not(ancestor::table[contains(@class,"t_table")])]')
            if not tables:
                continue
            if f"pid{pid}" not in anchors:
                raise ValueError(f"Missing anchor {pid} in {path}")
            label = floors[f"postnum{pid}"].strip()
            floor = {"楼主": 1, "沙发": 2, "板凳": 3, "地板": 4}.get(label) or int(label.rstrip("楼"))
            status = "".join(post.xpath('.//*[@class="pstatus"]//text()'))
            date = re.search(r"于\s*(\d+-\d+-\d+)", status)
            updated = datetime.datetime.strptime(date[1], "%Y-%m-%d").date().isoformat() if date else ""
            for table in tables:
                for entry in extract_table(table):
                    count += 1
                    yield dict(entry, Page=n, Floor=floor, PostId=pid, Updated=updated)
        if not count:
            raise ValueError(f"No tables in {path}")


def index(entries):
    rows = [
        "# 152843 帖宠物技能测试索引", "",
        f"来源为洛克王国官方论坛版主团（含官方UP团）[《【宠物测试】宠物技能&血脉效果解析》]({THREAD})，以最新游戏效果为准。",
        "按宠物序号或技能名查找，楼层链接可查看原帖。技能包括文中推荐的备选招式，参照项以 ※ 标记。", "",
        "| 序号 | 宠物 | 技能（技能编号） | 来源 |",
        "| ---: | --- | --- | --- |",
    ]
    for e in sorted(entries, key=lambda entry: -entry["Species"]):
        label = f"第{e['Page']}页 {e['Floor']}楼"
        url = f"{THREAD}&page={e['Page']}#pid{e['PostId']}"
        names = "、".join(f"{m['Name']}（{m['Id']}）" + ("" if "ForumHeader" in m else "※")
                          for m in e["Moves"])
        rows.append(f"| {e['Species']} | {e['Name']} | {names} | [{label}]({url}) |")
    return "\n".join(rows) + "\n"


def validate(entries, pages):
    # A partial or expired HTML response should not overwrite a complete snapshot.
    if {e["Page"] for e in entries} != set(range(1, pages + 1)):
        raise ValueError("Page coverage mismatch")
    if len({e["Species"] for e in entries}) < 958 or len({e["PostId"] for e in entries}) < 282:
        raise ValueError("Fewer species or posts than the initial snapshot. Check the input.")
    if sum(len(e["Moves"]) for e in entries) < 3229:
        raise ValueError("Fewer skills than the initial snapshot. Check the input.")
    seen = set()
    for e in entries:
        key = (e["Species"], e["PostId"])
        if key in seen or min(e["Species"], e["Page"], e["PostId"], e["Floor"]) <= 0:
            raise ValueError(f"Invalid source or duplicate entry {key}")
        seen.add(key)
        if e["Updated"]:
            datetime.date.fromisoformat(e["Updated"])
        ids = {m["Id"] for m in e["Moves"]}
        if pets[e["Species"]] != e["Name"] or not ids or len(ids) != len(e["Moves"]):
            raise ValueError(f"Review record {e['Species']}")
        for m in e["Moves"]:
            if skills[m["Id"]] != m["Name"] or not m["Text"].strip():
                raise ValueError(f"Review skill {m['Id']}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--src", type=Path, default=ROOT / "artifacts")
    parser.add_argument("--pages", type=int, default=10)
    parser.add_argument("--check", action="store_true", help="Check the shipped JSON and index offline")
    args = parser.parse_args()
    output = HERE / "forum-152843.json"
    markdown = HERE / "INDEX.md"
    entries = (json.loads(output.read_text(encoding="utf-8")) if args.check
               else list(extract(args.src, args.pages)))
    validate(entries, args.pages)
    moves = [m for e in entries for m in e["Moves"]]
    print(len(entries), "records,", len({e["Species"] for e in entries}), "species,",
          len(moves), "skills,", len({m["Id"] for m in moves}), "distinct")
    if args.check:
        if markdown.read_text(encoding="utf-8") != index(entries):
            raise ValueError("Outdated Markdown index")
        return
    markdown.write_text(index(entries), encoding="utf-8", newline="\n")
    output.write_text(json.dumps(entries, ensure_ascii=False, indent=2) + "\n",
                      encoding="utf-8", newline="\n")


if __name__ == "__main__":
    main()
