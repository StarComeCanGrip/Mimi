"""Mimi v1 JSON adapter for a CLI that takes a UTF-8 prompt on stdin."""
import json
import os
import subprocess
import sys


def main():
    request = json.load(sys.stdin.buffer)
    if request["version"] != 1 or request["role"] not in ("turn", "strategy"):
        raise ValueError("Unsupported Mimi request")
    if len(sys.argv) < 2:
        raise ValueError("Pass the CLI executable and its arguments after this script")
    # Replace this block for a provider SDK or a different terminal protocol.
    prompt = "\n".join((
        request["instructions"],
        "按此 JSON Schema 输出单个对象。",
        json.dumps(request["schema"], ensure_ascii=False),
        json.dumps(request["context"], ensure_ascii=False),
    ))
    env = dict(os.environ, MIMI_REASONING_EFFORT=request.get("reasoningEffort", "high"))
    reply = subprocess.run(
        sys.argv[1:], input=prompt.encode("utf-8"), stdout=subprocess.PIPE, check=True, env=env,
    ).stdout.decode("utf-8-sig").replace("\r\n", "\n").strip()
    if reply.startswith(("```json\n", "```\n")) and reply.endswith("```"):
        reply = reply.split("\n", 1)[1][:-3]
    answer = json.loads(reply)
    if set(answer) != set(request["schema"]["required"]):
        raise ValueError("Unexpected answer fields")
    sys.stdout.buffer.write(json.dumps(answer, ensure_ascii=False).encode("utf-8"))


if __name__ == "__main__":
    main()
