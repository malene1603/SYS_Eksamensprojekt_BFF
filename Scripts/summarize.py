"""Laver en læsbar markdown-tabel ud fra en af ClientSim's CSV-filer.

Brug:
    python3 scripts/summarize.py results/latency.csv

Hver række i CSV-filen er ét målt kald. Kolonnerne (efter position) er:
    scenario, client, mode, netDelayMs, run, latencyMs, bytes, ok, partial
Scriptet grupperer rækkerne og udregner median, p95, min og max pr. gruppe.
Første række springes over (overskriften), så det virker uanset hvad den hedder.
"""
import csv
import math
import statistics
import sys
from collections import OrderedDict


def p95(values):
    ordered = sorted(values)
    index = min(len(ordered) - 1, math.ceil(len(ordered) * 0.95) - 1)
    return ordered[index]


def main(path):
    groups = OrderedDict()
    with open(path, newline="") as f:
        reader = csv.reader(f)
        next(reader)  # spring overskriften over
        for row in reader:
            if len(row) < 9:
                continue
            scenario, client, mode, net, _run, ms, size, ok, partial = row[:9]
            key = (scenario, client, mode, int(net))
            g = groups.setdefault(key, {"ms": [], "bytes": 0, "ok": 0, "partial": 0, "n": 0})
            g["ms"].append(float(ms))
            g["bytes"] = int(size)
            g["ok"] += ok == "True"
            g["partial"] += partial == "True"
            g["n"] += 1

    print("| Scenarie | Klient | Mode | Net (ms) | Median (ms) | p95 (ms) | Min | Max | Bytes | OK | Partial |")
    print("|---|---|---|---|---|---|---|---|---|---|---|")
    for (scenario, client, mode, net), g in groups.items():
        ms = g["ms"]
        print(
            f"| {scenario} | {client} | {mode} | {net} | {statistics.median(ms):.0f} | {p95(ms):.0f} "
            f"| {min(ms):.0f} | {max(ms):.0f} | {g['bytes']} | {g['ok']}/{g['n']} | {g['partial']} |"
        )


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit("Brug: python3 scripts/summarize.py results/<fil>.csv")
    main(sys.argv[1])