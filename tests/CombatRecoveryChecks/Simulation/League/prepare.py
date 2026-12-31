"""Build the fixed, reviewed event panel from the local catalog."""
from pathlib import Path
import json, re
ROOT = Path(__file__).resolve().parents[4]
OUT = ROOT / 'artifacts/League'
HERE = Path(__file__).parent
OUT.mkdir(parents=True, exist_ok=True)
def db(file):
    return {x["id"]: x for x in json.loads((ROOT/f"content/protocol/combat/data/{file}.json").read_text(encoding="utf-8-sig"))}
# First slot is also used for PP recovery. The third slot of 3087 stays empty.
builds = {
    3366:[3817,3819,3818,3008],3307:[3669,3670,3671,3672],2811:[2447,2448,1992,1994],
    2179:[1460,1458,1459,1442],2744:[2324,2325,2326,2026],2542:[1952,1955,1429,1953],
    3109:[3069,3070,3071,3072],2378:[1763,1761,1762,1438],3174:[3276,3277,3278,3279],
    3087:[3001,3002,0,1438],2604:[1732,1733,1734,2088],2330:[1732,1733,1734,1438],
    2998:[2829,2830,2831,2828],3305:[3653,3654,3655,1457],3250:[3463,3464,3465,3466],
    3443:[3991,3992,1310,3022],3229:[3411,3412,3413,614],2544:[2022,2024,2023,1355]
}
pets, moves = db("spirits"), db("spirit_skills")
banned="寂夜魔王 螣岚 迪斯佩尔 黑小虎 幻鸩毒王 如意毒王 美狄亚 凌羽圣翼王 希柯莉 凯路斯".split()
def prepare():
    chart=(ROOT/"src/Mimi/MxClient/Core/Combat/Catalog/AttrChart.cs").read_text(encoding="utf-8")
    rows=re.findall(r"-?\d+",chart.split("NetgDSrwZGp = new sbyte[21, 21]")[1])
    assert len(rows)==441
    defs=['CONST int matchup[441]={'+','.join(rows)+'};','CONST Spec spec[18]={']
    roster=[]
    for i,(key,slots) in enumerate(builds.items()):
        p=pets[key]
        assert p['features'][0]==(16,8,10)[i//6] and p['name'] not in banned and len(set(slots))==4
        hp,at,df,ma,md,sp=[p["stats"][k] for k in ("hp","atk","def","ma","md","spd")]
        physical=at>ma
        panel=[2*hp+142,2*at+(99 if physical else 36),2*df+36,2*ma+(36 if physical else 99),2*md+36,(sp*2+99)*11//10]
        if physical: panel[3]=panel[3]*9//10
        else: panel[1]=panel[1]*9//10
        if key==3366: panel=[526,449,307,238,282,247]
        meta=[key,*(p['features']+[0])[:2],*panel,sp*2+99]
        acts=[]
        for m in slots:
            if not m: acts.append([0]*6);continue
            s=moves[m]
            acts.append([m,s['speed'],s['ppMax'],s['property'],s['damageType'],int(s['power']) if s['power'].isdigit() else 0])
        defs.append('{'+','.join(map(str,meta))+',{'+','.join('{'+','.join(map(str,a))+'}' for a in acts)+'}},')
        roster.append(dict(species=key,name=p['name'],panel=panel,slots=slots,skills=[moves[m]['name'] if m else '' for m in slots]))
    (OUT/'data.h').write_text('\n'.join(defs+['};','']),encoding='ascii')
    (OUT/'roster.json').write_text(json.dumps(roster,ensure_ascii=False,indent=2),encoding='utf-8')
if __name__=='__main__': prepare()
