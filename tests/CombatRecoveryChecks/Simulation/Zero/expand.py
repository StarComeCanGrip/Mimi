"""Expand an existing panel-aware Zero network into a larger action vocabulary."""
from pathlib import Path
import argparse
import json
import struct

import numpy as np

# Reserved feature columns in ZeroSearch.Network. Never a playable skill.
BATTLE_CONTEXT = 1 << 16


def new_context_columns(source, target):
    if BATTLE_CONTEXT in source or BATTLE_CONTEXT not in target:
        return []
    count = len(target)
    slot = target.index(BATTLE_CONTEXT)
    return [4 + side * (90 + 3 * count) + 20 + group * count + slot
            for side in range(2) for group in range(3)]


def expand(source, target):
    schema = json.loads((target.parent / "schema.json").read_text())
    if target.resolve() == source.resolve():
        raise ValueError("choose a new checkpoint path")
    labels = schema["ids"]
    m = len(labels)
    width = schema["Width"]
    assert width == 4 + 2 * (90 + 3 * m)
    with source.open("rb") as f:
        magic, size, n = struct.unpack("<iii", f.read(12))
        assert 0x5A455231 <= magic <= 0x5A455237 and size == 4 + 2 * (90 + 3*n)
        keys = np.fromfile(f, "<i4", n).tolist()
        assert schema["panels"] and set(keys) <= set(labels)
        h, = struct.unpack("<i", f.read(4))
        depth = struct.unpack("<i", f.read(4))[0] if magic != 0x5A455231 else 1
        assert 1 <= depth <= 8 and 1 <= h <= 256
        w = np.fromfile(f, "<f4", h * size).reshape(h, size)
        b = np.fromfile(f, "<f4", h)
        layers = [(np.fromfile(f, "<f4", h*h).reshape(h, h), np.fromfile(f, "<f4", h))
                  for _ in range(depth-1)]
        u = np.fromfile(f, "<f4", (n + 1) * h).reshape(n + 1, h)
        c = np.fromfile(f, "<f4", n + 1)
        team = magic >= 0x5A455233
        if team:
            table = np.fromfile(f,"<f4",n*8).reshape(n,8)
            gain = np.fromfile(f,"<f4",n)
            shared = np.fromfile(f,"<f4",16*62+32*(h+(145 if magic>=0x5A455235 else 113 if magic==0x5A455234 else 65)))
            head = np.fromfile(f,"<f4",(n+1)*32).reshape(n+1,32)
            bias = np.fromfile(f,"<f4",n+1)
            query = np.fromfile(f,"<f4",8*33 if magic>=0x5A455234 else 0)
            attention = np.fromfile(f,"<f4",2*8*16+16*16+1 if magic>=0x5A455236 else 0)
            skill_attention = np.fromfile(f,"<f4",2*8*16+32*16 if magic==0x5A455237 else 0)
        test = np.fromfile(f, "<f4", size)
        if team:
            context = np.fromfile(f,"<f4",192).reshape(12,16)
        expected = np.fromfile(f, "<f4", n + 1)
        assert not f.read()
    # Unknown species and skills start at the same weights as the old unknown token.
    # Runtime key 0 is the forced pass at index 1. Missing IDs use index 0.
    if keys[:2] != [-2**31, 0] or labels[:2] != keys[:2] or len(set(labels)) != len(labels):
        raise ValueError("invalid reserved action indices or duplicate IDs")
    lookup = {key: i for i, key in enumerate(keys)}
    slots = [lookup.get(k, 0) for k in labels]
    columns = list(range(4))
    for side in range(2):
        start = 4 + side * (90 + 3 * n)
        columns.extend(range(start, start + 20))
        for group in range(3):
            columns.extend(start + 20 + group * n + i for i in slots)
        columns.extend(range(start + 20 + 3 * n, start + 90 + 3 * n))
    rows = slots + [n]
    x = np.zeros(width, dtype="<f4")
    for i, j in enumerate(columns):
        if j not in columns[:i]:
            x[i] = test[j]
    weights = w[:, columns]
    # New observations have no counterpart in the old network. Start at
    # zero influence, leaving these parameters trainable during self-play.
    weights[:, new_context_columns(keys, labels)] = 0
    activation = np.maximum(0, weights @ x + b)
    for matrix, layer_bias in layers:
        activation = np.maximum(0, matrix @ activation + layer_bias)
    output = u[rows] @ activation + c[rows]
    if not team:
        np.testing.assert_allclose(output, expected[rows], atol=1e-4, rtol=0)
    header = [magic,width,m,*labels,h]+([depth] if magic != 0x5A455231 else [])
    parts = [np.array(header,dtype="<i4"),weights,b,*[p for layer in layers for p in layer],u[rows],c[rows]]
    if team:
        mapping = np.array([0]+[labels.index(k)+1 for k in keys])
        for col in [0,8,10,12,14]:
            context[:,col] = mapping[context[:,col].astype(int)]
        parts.extend([table[slots],gain[slots],shared,head[rows],bias[rows],query,attention,skill_attention,x,context])
    else:
        parts.append(x)
    blob = b"".join(a.tobytes() for a in [*parts,expected[rows]])
    from promote import decode
    decode(blob)
    target.write_bytes(blob)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("source", type=Path)
    parser.add_argument("target", type=Path)
    args = parser.parse_args()
    expand(args.source, args.target)
