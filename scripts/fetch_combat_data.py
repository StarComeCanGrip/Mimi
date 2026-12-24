"""手动保存一份奶龙兼容的战斗 JSON 数据。来源可以是公开的 HTTPS 目录或本地导出目录。"""

import argparse
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
from datetime import datetime
from pathlib import Path
from urllib.parse import urlsplit
from urllib.request import urlopen
from uuid import uuid4


# 文件名、清单中的计数名，以及奶龙读取的数据形状。
TABLES = {
    "spirit_skills": ("skills", list),
    "spirits": ("spirits", list),
    "items": ("items", list),
    "combat_items": ("combatItems", list),
    "weathers": ("weathers", list),
    "skill_desc": ("skillDesc", dict),
    "talents": ("talents", dict),
}


def save_snapshot(source, output):
    remote = source.lower().startswith("https://")
    if remote:
        url = urlsplit(source)
        if not url.hostname or url.query or url.fragment:
            raise ValueError("请传入公开的 HTTPS 数据目录地址，不含查询参数或片段。")
    elif not Path(source).is_dir():
        raise ValueError("来源须为已有的本地导出目录或公开的 HTTPS 数据目录。")

    def fetch(name):
        if remote:
            with urlopen(source.rstrip("/") + "/" + name, timeout=30) as response:
                return response.read()
        return (Path(source) / name).read_bytes()

    manifest = fetch("manifest.json")
    metadata = json.loads(manifest)
    counts = metadata.get("counts") if isinstance(metadata, dict) else None
    if not isinstance(counts, dict):
        raise ValueError("manifest.json 缺少奶龙数据清单的 counts 字段。")

    output.mkdir(parents=True, exist_ok=True)
    snapshot = output / (datetime.now().strftime("%Y%m%d-%H%M%S-") + uuid4().hex[:8])
    stage = Path(tempfile.mkdtemp(prefix=".partial-", dir=output))
    try:
        for table, (count_key, shape) in TABLES.items():
            name = table + ".json"
            raw = fetch(name)
            rows = json.loads(raw)
            if not isinstance(rows, shape) or not rows or len(rows) != counts.get(count_key):
                raise ValueError(f"{name} 的结构或条目数与清单不符。")
            if shape is list and any(not isinstance(row, dict) or "id" not in row for row in rows):
                raise ValueError(f"{name} 存在缺少 id 的条目。")
            (stage / name).write_bytes(raw)
        if fetch("manifest.json") != manifest:
            raise ValueError("读取期间来源清单发生变化，请重新运行。")
        (stage / "manifest.json").write_bytes(manifest)
        stage.rename(snapshot)
    finally:
        if stage.exists():
            shutil.rmtree(stage)
    return snapshot


def save_game_cache(output):
    cache = Path(os.environ.get("LOCALAPPDATA", "")) / "Microsoft/Windows/INetCache/IE"
    if not cache.is_dir():
        raise ValueError("找不到游戏缓存，请先启动游戏并等待资源加载完成。")

    def newest(stem, extension):
        pattern = re.compile(re.escape(stem) + r"(?:\[\d+\])?\." + extension, re.IGNORECASE)
        matches = [p for p in cache.glob(f"*/{stem}*.{extension}") if pattern.fullmatch(p.name)]
        if not matches:
            raise ValueError(f"游戏缓存里没有 {stem}.{extension}，请先进入游戏。")
        return max(matches, key=lambda p: p.stat().st_mtime_ns)

    angel = newest("Angel", "bin")
    combat = newest("CombatConfig", "xml")
    project = Path(__file__).resolve().parents[1] / "tools/ExportCombatCache/ExportCombatCache.csproj"
    output.mkdir(parents=True, exist_ok=True)
    snapshot = output / (datetime.now().strftime("%Y%m%d-%H%M%S-") + uuid4().hex[:8])
    with tempfile.TemporaryDirectory(prefix=".partial-", dir=output) as stage:
        build = project.parents[2] / "artifacts/ExportCombatCache"
        subprocess.run(["dotnet", "build", str(project), "-o", str(build), "--nologo", "-v:q"], check=True)
        subprocess.run(["dotnet", str(build / "ExportCombatCache.dll"), str(angel), str(combat), stage], check=True)
        (Path(stage) / "next").rename(snapshot)
    return snapshot


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("source", nargs="?", help="留空读取本机游戏缓存，或指定包含七张 JSON 表和清单的目录")
    parser.add_argument("--output", type=Path, default=Path(__file__).resolve().parents[1] / "artifacts" / "combat-data",
                        help="快照存放目录（默认 artifacts/combat-data）")
    args = parser.parse_args()
    try:
        snapshot = save_snapshot(args.source, args.output) if args.source else save_game_cache(args.output)
    except (OSError, ValueError, subprocess.CalledProcessError) as error:
        print(f"抓取失败：{error}", file=sys.stderr)
        return 1
    print(f"已保存数据表和清单：{snapshot}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
