"""Regenerates golden.json, the reference values of TaLibGoldenTests, from TA-Lib C.

    pip install TA-Lib numpy && python generate.py

Each function runs with its TA-Lib defaults and with one other set of options (and, where it takes a type of
moving average, with each of them), on three markets: a random
walk; a coarse price grid full of ties, halted for a while, where tie-breaking shows; and a price near
0.000000002 that does not move at first, where divisions by zero and absolute thresholds show. The candlestick
patterns also run on "patterns": for each of them, bars where TA-Lib recognises it.
"""
import json
import pathlib

import numpy as np
import talib
from talib import abstract

BARS = 400
STEP = 13  # one value in thirteen is stored; indicators with memory carry an error on to the next ones
ALIAS = {"BBANDS": "BollingerBands", "MA": "MovingAverage", "VAR": "Variance", "TRANGE": "TrueRange",
         "MAVP": "MovingAverageVariablePeriod", "CDLCONCEALBABYSWALL": "CdlConcealBabySwallow"}


def walk(rng):
    close = 100 * np.exp(np.cumsum(rng.normal(0, .015, BARS)))
    open_ = close * np.exp(rng.normal(0, .01, BARS))
    high = np.maximum(open_, close) * (1 + abs(rng.normal(0, .006, BARS)))
    low = np.minimum(open_, close) * (1 - abs(rng.normal(0, .006, BARS)))
    return open_, high, low, close


def grid(rng):
    def step(k):
        return np.round(rng.normal(0, k, BARS) * 2) / 2
    gap, body, open_, close, last = step(1.), step(1.5), np.empty(BARS), np.empty(BARS), 100.
    body[150:210] = gap[150:210] = 0  # a halted market
    for i in range(BARS):
        open_[i] = last + gap[i]
        last = close[i] = open_[i] + body[i]
    up, down = np.maximum(0, step(.8)), np.maximum(0, step(.8))
    up[150:210] = down[150:210] = 0
    return open_, np.maximum(open_, close) + up, np.minimum(open_, close) - down, close


def micro(rng):
    prices = [x * 2e-11 for x in walk(rng)]
    for x in prices:
        x[:150] = 2e-9
    return prices


def patterns():
    """Bars drawn on a grid of integers, from which each pattern takes the first places it is found at."""
    rng = np.random.default_rng(1)
    bars = 1_000_000
    body = rng.choice([0, 1, 2, 8, 20, 40], bars, p=[.12, .18, .2, .2, .15, .15])
    color = np.where(rng.random(bars) < .5, 1, -1)
    same = rng.random(bars) < .6
    gap = rng.choice([-25, -10, -4, -2, -1, 0, 1, 2, 4, 10, 25], bars)
    back = rng.choice([0, 0, .5, 1], bars)
    open_, close = np.empty(bars), np.empty(bars)
    last_open = last = 1000
    for i in range(bars):
        if i and same[i]:
            color[i] = color[i - 1]
        open_[i] = (round(last + (last_open - last) * back[i]) + gap[i] - 300) % 1400 + 300
        close[i] = open_[i] + color[i] * body[i]
        last_open, last = open_[i], close[i]
    up, down = (rng.choice([0, 0, 0, 1, 3, 12, 30], bars) for _ in range(2))
    prices = np.stack([open_, np.maximum(open_, close) + up, np.minimum(open_, close) - down, close])
    windows = []
    for name in talib.get_function_groups()["Pattern Recognition"]:
        hits = np.flatnonzero(getattr(talib, name)(*prices))
        if not len(hits):
            raise ValueError(f"{name} is never found")
        for i in hits[(hits > 20) & (hits < bars - 2)][:2]:
            windows.append(prices[:, i - 18:i + 2])
    return dict(zip(("open", "high", "low", "close"), np.concatenate(windows, axis=1)))


def market(seed, make, digits=6):
    rng = np.random.default_rng(seed)
    open_, high, low, close = (x.round(digits) for x in make(rng))
    return {"open": open_, "high": high, "low": low, "close": close, "other": make(rng)[3].round(digits),
            "unit": (close / 1000).round(digits + 3), "volume": rng.integers(1000, 90000, BARS).astype(float),
            "periods": rng.integers(2, 30, BARS).astype(float)}


def inputs(function):
    names = []
    for key, value in function.input_names.items():
        names += value if isinstance(value, (list, tuple)) else [value if key != "price1" else "other"]
    if function.info["name"] in ("ACOS", "ASIN"):
        return ["unit"]
    return names


def other_options(defaults):
    options = {}
    for name, value in defaults.items():
        if "matype" in name:
            value = 1
        elif name in ("slowperiod", "maxperiod", "timeperiod3"):
            value = 19
        elif name == "timeperiod2":
            value = 11
        elif "period" in name:
            value = 6
        options[name] = value
    return options


def each_average(defaults):
    """The defaults, with each type of moving average: some start before the window of a period does."""
    if any("matype" in name for name in defaults):
        for average in (*range(10), *range(12, 17)):
            yield {name: average if "matype" in name else 40 if name == "timeperiod" else value
                   for name, value in defaults.items()}


def main():
    markets = {"walk": market(7, walk), "grid": market(5, grid), "micro": market(3, micro, 16),
               "patterns": patterns()}
    cases = []
    for name in talib.get_functions():
        function = abstract.Function(name)
        defaults = dict(function.info["parameters"])
        usual = [defaults] + ([other_options(defaults)] if defaults else [])
        for options in usual + [average for average in each_average(defaults) if average not in usual]:
            for key, data in markets.items():
                names = inputs(function)
                if options not in usual and key != "walk":
                    continue
                if key == "patterns" and not name.startswith("CDL"):
                    continue
                result = getattr(talib, name)(*[data[n] for n in names], **options)
                result = result if isinstance(result, tuple) else (result,)
                outputs = {}
                for output, values in zip(function.output_names, result):
                    if values.dtype.kind == "i":  # patterns and indexes: every bar that is not 0
                        outputs[output] = {str(i): int(values[i]) for i in np.flatnonzero(values)}
                    else:
                        valid = np.flatnonzero(np.isfinite(values))
                        keep = sorted({*valid[::STEP].tolist(), *valid[-1:].tolist()})
                        outputs[output] = {str(i): float(values[i]) for i in keep}
                cases.append({"function": ALIAS.get(name, name.replace("_", "")), "market": key, "inputs": names,
                              "options": list(options.values()), "outputs": outputs})
    path = pathlib.Path(__file__).with_name("golden.json")
    with path.open("w", newline="\n") as file:
        file.write('{"taLib": "%s",\n"markets": ' % talib.__ta_version__.decode().split(" ")[0])
        json.dump({k: {n: v.tolist() for n, v in d.items()} for k, d in markets.items()}, file, separators=(",", ":"))
        file.write(',\n"cases": [\n')
        file.write(",\n".join(json.dumps(c, separators=(",", ":")) for c in cases))
        file.write("\n]}\n")


main()
