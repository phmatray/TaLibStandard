![TaLibStandard banner](.github/banner.png)

# TaLibStandard
[![Sparkline](https://stars.medv.io/phmatray/TaLibStandard.svg)](https://stars.medv.io/phmatray/TaLibStandard)

A modern and robust C# Technical Analysis library based on the original open-source [TA-Lib](https://ta-lib.org) by Mario Fortier, using Generic Math and supporting Double, Float, and Decimal data types.

---

[![phmatray - TaLibStandard](https://img.shields.io/static/v1?label=phmatray&message=TaLibStandard&color=blue&logo=github)](https://github.com/phmatray/TaLibStandard "Go to GitHub repo")
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](./LICENSE)
[![stars - TaLibStandard](https://img.shields.io/github/stars/phmatray/TaLibStandard?style=social)](https://github.com/phmatray/TaLibStandard)
[![forks - TaLibStandard](https://img.shields.io/github/forks/phmatray/TaLibStandard?style=social)](https://github.com/phmatray/TaLibStandard)

[![GitHub tag](https://img.shields.io/github/tag/phmatray/TaLibStandard?include_prereleases=&sort=semver&color=blue)](https://github.com/phmatray/TaLibStandard/releases/)
[![issues - TaLibStandard](https://img.shields.io/github/issues/phmatray/TaLibStandard)](https://github.com/phmatray/TaLibStandard/issues)
[![GitHub pull requests](https://img.shields.io/github/issues-pr/phmatray/TaLibStandard)](https://github.com/phmatray/TaLibStandard/pulls)
[![GitHub contributors](https://img.shields.io/github/contributors/phmatray/TaLibStandard)](https://github.com/phmatray/TaLibStandard/graphs/contributors)
[![GitHub last commit](https://img.shields.io/github/last-commit/phmatray/TaLibStandard)](https://github.com/phmatray/TaLibStandard/commits/master)
[![CI/CD](https://github.com/phmatray/TaLibStandard/actions/workflows/ci-cd.yml/badge.svg)](https://github.com/phmatray/TaLibStandard/actions/workflows/ci-cd.yml)
[![codecov](https://codecov.io/gh/phmatray/TaLibStandard/branch/main/graph/badge.svg?token=041C4QKW6O)](https://app.codecov.io/gh/phmatray/TaLibStandard/tree/main)

---

## 📝 Table of Contents

<!-- TOC -->
* [TaLibStandard](#talibstandard)
  * [📝 Table of Contents](#-table-of-contents)
  * [📚 Introduction](#-introduction)
  * [🎯 Goal](#-goal)
  * [🏁 Getting started](#-getting-started)
  * [📌 Features](#-features)
    * [Roadmap (next features)](#roadmap-next-features)
  * [📄 Documentation](#-documentation)
  * [📖 Guides](#-guides)
  * [🔬 Proved and checked](#-proved-and-checked)
  * [📥 Installation](#-installation)
    * [📋 Prerequisites](#-prerequisites)
    * [🚀 We use the latest C# features](#-we-use-the-latest-c-features)
    * [📦 NuGet Packages](#-nuget-packages)
    * [🧪 Tests Specifications](#-tests-specifications)
  * [💾 Installation](#-installation-1)
  * [🧑‍💻 Usage](#-usage)
  * [🧩 Samples](#-samples)
  * [⚡ Benchmarks](#-benchmarks)
  * [📊 Code Quality](#-code-quality)
  * [❓ Issues and Feature Requests](#-issues-and-feature-requests)
  * [🤝 Contributing](#-contributing)
  * [🌟 Contributors](#-contributors)
  * [✉️ Contact](#-contact)
  * [📝 Release notes](#-release-notes)
  * [📜 License](#-license)
<!-- TOC -->

## 📚 Introduction

TaLibStandard is a modern interpretation of the widely used [TA-Lib](https://ta-lib.org), reimagined in C# 14. It is designed to be reliable, efficient, and user-friendly for developers performing financial market analysis. It has the 250 functions of TA-Lib 0.8.4: 189 indicators, from moving averages to SuperTrend, Ichimoku and Keltner channels, and 61 candlestick patterns. The addition of .NET's Generic Math feature allows for a richer, more flexible library that can handle a variety of number types.

## 🎯 Goal

The primary objective of TaLibStandard is to provide a comprehensive, feature-rich and accessible library for conducting technical analysis on financial market data.

## 🏁 Getting started

```csharp
using TechnicalAnalysis.Candles;
using TechnicalAnalysis.Common;
using TechnicalAnalysis.Functions;

Prices prices = new(open, high, low, close, volume);        // or Prices.From(quotes, q => q.Open, ...)

double[] rsi = prices.Rsi(14);                              // rsi[i] is the RSI of bar i
var (macd, signal, histogram) = prices.Macd();
int[] hammer = prices.CdlHammer();                          // 100 where there is a hammer
```

Each output has one value for each bar, `NaN` for the first bars, which have none. `TAMath` and `TACandle` have the same
functions on arrays, without the copy.

To get started with TaLibStandard, read the [getting started guide](./docs/guides/getting-started.md) —
it covers installation, your first indicator, and the output-alignment rule that everything else depends
on. Then clone the repository and explore the runnable projects in the [`samples`](./samples) directory
(see [Samples](#-samples)). For a comprehensive overview of the library's capabilities, refer to the
[indicator catalog](./docs/indicators/README.md) or the flat list of
[available functions](./docs/functions.md).

## 📌 Features

* [x] Support for Double, Float, and Decimal data types, with the help of .NET's Generic Math
* [x] With some basic tests (coverage: >= 80%)
* [x] .NET Exception handling (BREAKING CHANGE)

### Roadmap (next features)

* [ ] Comprehensive API documentation that is easy to understand
* [x] High-Level API for common use cases
* [ ] Support for more data types
* [ ] Support for more functions
* [ ] More tests
* [x] More examples — see [Samples](#-samples)
* [x] Add a Benchmark project — see [Benchmarks](#-benchmarks)
* [ ] Create a gRPC server to expose the library as a service

## 📄 Documentation

**TaLibStandard** provides a [COMPLETE DOCUMENTATION](https://github.com/phmatray/TaLibStandard/blob/main/docs/README.md) of the library.

All summaries are written in English. If you want to help us translate the documentation, please open an issue to
discuss it.

> **Note:** The documentation is generated using [Doraku/DefaultDocumentation]() tool. It is generated automatically when the project is built.

## 📖 Guides

Hand-written guides live in [`docs/guides`](./docs/guides), and every public entry point is catalogued in
[`docs/indicators`](./docs/indicators/README.md).

| Guide | What it covers |
|-------|----------------|
| [🏁 Getting started](./docs/guides/getting-started.md) | Installation, your first indicator, and the three things that trip everyone up: `RetCode`, `BegIdx`/`NBElement` output alignment, and the `double` / `float` / `decimal` story. **Start here.** |
| [📋 Indicator catalog](./docs/indicators/README.md) | Every `TAMath` and `TACandle` entry point, grouped by category, with signatures, defaults, outputs and links to the generated API pages. |
| [📡 Real-time streaming](./docs/guides/real-time-streaming.md) | Ticks → bars → indicators over SignalR and raw WebSocket: architecture, message contracts, warm-up semantics and production notes. |
| [📉 Backtesting](./docs/guides/backtesting.md) | The engine model, the structurally enforced no-look-ahead guarantee, the cost model, every metric with its formula, and how to write your own strategy. |
| [📈 TradingView integration](./docs/guides/tradingview-integration.md) | Pine Script `ta.*` → `TAMath` mapping, parity caveats, UDF datafeed and Lightweight Charts wiring, alert-webhook security. |
| [⚡ Benchmarks](./docs/guides/benchmarks.md) | What the benchmark suite measures, how to run it, how to read BenchmarkDotNet output, and the measured results. |

## 🔬 Proved and checked

A wrong indicator looks like a right one, so the numbers are guarded in four ways, at every build:

| Guard | What it establishes | Where it applies |
|---|---|---|
| **Proof** | For every input, not only the tested ones: no index out of range, the loops end, and the result is the one the contract defines, from the bars of its window only | The core of `Max`, `Min`, `MinMax`, `MaxIndex`, `MinIndex` and `MinMaxIndex` |
| **Match with a proof** | A faster version gives, to the last bit, what the proved one gives. By tests, so on the tested inputs only | `LinearReg`, `LinearRegSlope`, `LinearRegAngle`, `LinearRegIntercept` and `Tsf` |
| **Reference** | The values of TA-Lib 0.8.4, on four markets chosen for the hard cases (flat, tiny and gridded prices, rare patterns), and with every type of moving average | All 250 functions but `ZigZag`, which here follows another algorithm |
| **No look-ahead** | A value does not change when later bars arrive | The same functions, on the same markets |

The proofs are made by [Probatum](https://atypical-consulting.github.io/Probatum/), a C# compiler with contracts, from
[`src/TechnicalAnalysis.Proved`](./src/TechnicalAnalysis.Proved): the build fails when one does not hold. Probatum is
experimental, and a proof is as good as its contract: read them, they are short. They do not cover the code that calls
the core, which validates the arguments and fills the output. You need nothing to use the packages.

Version 3.0.0 and earlier return wrong numbers, with `RetCode.Success`, for `Atr`, the EMA family (`Ema`,
`Macd`, `MacdExt`, `MacdFix`, `Dema`, `Tema`, `T3`, `Apo`, `Ppo`, `Trix`), `Rsi` on a flat series, the linear
regressions, `Tsf`, `Kama`, `BollingerBands` around a long `Mama`, and seven candlestick patterns. The next version fixes them: upgrade.
The comparison with TA-Lib is in
[`Golden`](./tests/TechnicalAnalysis.Functions.UnitTests/Golden).

91 of the functions are TA-Lib's own C#, imported by
[a script](./src/TechnicalAnalysis.Functions/TaLib/import.py) under its BSD license
([notice](./THIRD-PARTY-NOTICES.txt)); the others are written here.

## 📥 Installation

### 📋 Prerequisites

- .NET 10 or .NET 11 to use the packages; the .NET 11 SDK to build this repository
- A C# IDE (Visual Studio, JetBrains Rider, etc.)
- A C# compiler (dotnet CLI, etc.)

### 🚀 We use the latest C# features

This library targets .NET 10 and .NET 11 and uses the latest C# features. It is written in C# 14.0 and uses the new `init`
properties, `record` types, `switch` expressions, `using` declarations and more.

I invite you to read the [C# 14.0 documentation](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14) to
learn more about these features.

### 📦 NuGet Packages

| Package Name                         | NuGet Version Badge                                                                                                                                      | NuGet Downloads Badge                                                                                                                                     | Package Explorer                                                            |
|--------------------------------------|----------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------------------------------------------------------------------------------------|-----------------------------------------------------------------------------|
| Atypical.TechnicalAnalysis.Candles   | [![NuGet](https://img.shields.io/nuget/v/Atypical.TechnicalAnalysis.Candles.svg)](https://www.nuget.org/packages/Atypical.TechnicalAnalysis.Candles)     | [![NuGet](https://img.shields.io/nuget/dt/Atypical.TechnicalAnalysis.Candles.svg)](https://www.nuget.org/packages/Atypical.TechnicalAnalysis.Candles)     | [Explore](https://nuget.info/packages/Atypical.TechnicalAnalysis.Candles)   |
| Atypical.TechnicalAnalysis.Functions | [![NuGet](https://img.shields.io/nuget/v/Atypical.TechnicalAnalysis.Functions.svg)](https://www.nuget.org/packages/Atypical.TechnicalAnalysis.Functions) | [![NuGet](https://img.shields.io/nuget/dt/Atypical.TechnicalAnalysis.Functions.svg)](https://www.nuget.org/packages/Atypical.TechnicalAnalysis.Functions) | [Explore](https://nuget.info/packages/Atypical.TechnicalAnalysis.Functions) |
| Atypical.TechnicalAnalysis.Core      | [![NuGet](https://img.shields.io/nuget/v/Atypical.TechnicalAnalysis.Common.svg)](https://www.nuget.org/packages/Atypical.TechnicalAnalysis.Common)       | [![NuGet](https://img.shields.io/nuget/dt/Atypical.TechnicalAnalysis.Common.svg)](https://www.nuget.org/packages/Atypical.TechnicalAnalysis.Common)       | [Explore](https://nuget.info/packages/Atypical.TechnicalAnalysis.Common)    |

This table is automatically updated regularly the latest developments and releases in the Atypical Technical Analysis suite.

### 🧪 Tests Specifications

  * Target framework : .NET 11
  * Language version : C# 14
  * xUnit and Shouldly 

## 💾 Installation

To install TaLibStandard, you can use the NuGet package manager. Run the following command in your terminal:

```shell
dotnet add package Atypical.TechnicalAnalysis.Candles
dotnet add package Atypical.TechnicalAnalysis.Functions
```

## 🧑‍💻 Usage

TaLibStandard exposes two APIs on the same indicator: a low-level `TAFunc` API that mirrors the
original TA-Lib C signature (`ref`/`in` parameters, pre-allocated output arrays), and a higher-level
`TAMath` API that wraps it and returns a strongly-typed result record.

### High-level API (`TAMath`)

```csharp
using TechnicalAnalysis.Functions;

double[] closingPrices = [.. /* your OHLCV data */];

RsiResult result = TAMath.Rsi(closingPrices, timePeriod: 14);

double[] rsi = result.Align(result.Real); // rsi[i] belongs to closingPrices[i], NaN during the warm-up
double latestRsi = rsi[^1];
```

### Real time (`Live`)

For bars that arrive one at a time. Each of the 91 indicators keeps only what it needs between two bars, and gives the
values that `TAMath` gives on the whole series. `Live.Of` follows 71 others, those that depend only on the last bars, and
`LiveCandle` the 61 candlestick patterns.

```csharp
using TechnicalAnalysis.Candles;
using TechnicalAnalysis.Common;
using TechnicalAnalysis.Functions;

var rsi = Live.Rsi(14);
foreach (double past in history)
{
    rsi.Update(past);
}

double forming = rsi.Peek(lastTrade);     // the bar still moves: nothing is kept
double closed = rsi.Update(close);        // the bar is closed

var stochastic = Live.Stoch();
var (k, d) = stochastic.Update(new LiveBar(open, high, low, close));

var slope = Live.Of(prices => prices.LinearRegSlope(14));
double value = slope.Update(new LiveBar(open, high, low, close));

var hammer = LiveCandle.Of(TACandle.CdlHammer);
bool found = hammer.Update(new LiveBar(open, high, low, close)) != 0;
```

See [Real-time streaming](./docs/guides/real-time-streaming.md#-one-bar-at-a-time).

### Low-level API (`TAFunc`) — original TA-Lib signature

```csharp
using TechnicalAnalysis.Functions;

double[] closes = [.. data.Select(d => (double)d.Close)];
double[] outReal = new double[closes.Length];
int outBegIdx = 0;
int outNbElement = 0;
int period = 14;

RetCode result = TAFunc.Rsi(
    0, closes.Length - 1,
    in closes,
    in period,
    ref outBegIdx,
    ref outNbElement,
    ref outReal);

double[] rsiValues = outReal.Take(outNbElement).ToArray();
```

### Candlestick pattern recognition

```csharp
using TechnicalAnalysis.Candles;

// Detects the "Short Line" candle pattern over the given OHLC arrays
CandleIndicatorResult pattern = TACandle.CdlShortLine(
    0, closes.Length - 1, opens, highs, lows, closes);
```

Both `TAFunc` and `TAMath` overloads are generic-math friendly and accept `double[]` or `float[]`
inputs. See the [full function list](./docs/functions.md) for every available indicator and
candlestick pattern, and the [Demo.BlazorWasm](./Demo.BlazorWasm) project for a working end-to-end
example that charts these indicators.

> **Without `Align`, one rule matters before anything else.** `TAMath` fills its output array from index `0`, not
> from the input index it corresponds to. Output element `k` describes **input index `BegIdx + k`**, for
> `k` in `[0, NBElement)`; everything from `NBElement` onwards is a meaningless zero. Getting this wrong
> shifts every signal in time, silently. The [getting started guide](./docs/guides/getting-started.md)
> works through it with a hand-checkable example.

## 🧩 Samples

Runnable projects, all completely offline — no market data provider, no API key, no network calls.

| Sample | Run it | Guide |
|--------|--------|-------|
| [**Real-time streaming**](./samples/TechnicalAnalysis.Samples.RealTime)<br/>ASP.NET Core server: synthetic tick feed → OHLCV bars → seven indicators (eleven series) per closed bar, published over a SignalR hub *and* a raw WebSocket, plus a zero-dependency browser dashboard. | `dotnet run --project samples/TechnicalAnalysis.Samples.RealTime -c Release`<br/>then open <http://localhost:5199> | [📡 Real-time streaming](./docs/guides/real-time-streaming.md) |
| [**Real-time console client**](./samples/TechnicalAnalysis.Samples.RealTime.Client)<br/>SignalR client for the server above; exercises both the group-push and the server-streaming paths. | `dotnet run --project samples/TechnicalAnalysis.Samples.RealTime.Client -c Release -- --symbol GLOBEX` | [📡 Real-time streaming](./docs/guides/real-time-streaming.md) |
| [**Backtesting**](./samples/TechnicalAnalysis.Samples.Backtesting)<br/>Bar-by-bar engine with a structurally enforced no-look-ahead guarantee, a commission/slippage cost model, a full metrics suite and five strategies compared side by side. | `dotnet run --project samples/TechnicalAnalysis.Samples.Backtesting -c Release` | [📉 Backtesting](./docs/guides/backtesting.md) |
| [**Blazor WebAssembly demo**](./Demo.BlazorWasm)<br/>Interactive browser demo charting the indicators. | `dotnet run --project Demo.BlazorWasm` | — |

## ⚡ Benchmarks

[`benchmarks/TechnicalAnalysis.Benchmarks`](./benchmarks/TechnicalAnalysis.Benchmarks) is a
BenchmarkDotNet suite of **119 benchmarks** over deterministic synthetic market data at three series
lengths (1 000 / 10 000 / 100 000), all with `[MemoryDiagnoser]`. Every indicator in the overlap,
momentum and volatility/volume suites is measured **twice** — once through the allocation-free `TAFunc`
API and once through the ergonomic `TAMath` API — so the cost of convenience is a number rather than a
guess. Candlestick patterns are measured on `double`, `float` **and** `decimal` to price the
generic-math design.

```shell
# see what is there, without running anything
dotnet run --project benchmarks/TechnicalAnalysis.Benchmarks -c Release -- --list flat

# prove every benchmark computes something valid (fast; not a measurement)
dotnet run --project benchmarks/TechnicalAnalysis.Benchmarks -c Release -- --selfcheck

# one suite
dotnet run --project benchmarks/TechnicalAnalysis.Benchmarks -c Release -- --anyCategories Momentum
```

An optional sixth suite compares the managed port head to head against the original TA-Lib C library
through P/Invoke, with an equivalence assertion that runs *before* anything is timed. It is enabled
automatically when the native library is found and silently skipped when it is not, so the suite has no
native dependency.

See the [benchmarks guide](./docs/guides/benchmarks.md) for the full switch reference, the native
install instructions per platform, how to read every output column, the measured results and the
methodology caveats.

## 📊 Code Quality

Every pull request builds with the .NET analyzers on and warnings as errors, runs the unit tests on Linux, Windows and macOS, and compares the packages with the last release for API breaks.

## ❓ Issues and Feature Requests

For reporting bugs or suggesting new features, kindly submit these as an issue to the [TaLibStandard Repository](https://github.com/phmatray/TaLibStandard/issues). We value your contributions, but before submitting an issue, please ensure it is not a duplicate of an existing one.

<!-- portfolio-techstack:start -->

## Tech Stack

- **.NET 10** and **.NET 11**
- Microsoft.AspNetCore.Components.WebAssembly
- Microsoft.AspNetCore.Components.WebAssembly.DevServer
- Microsoft.DotNet.HotReload.WebAssembly.Browser
- DaisyBlazor
- Ducky
- TradingView Lightweight Charts
- PublishSPAforGitHubPages.Build
- DefaultDocumentation

<!-- portfolio-techstack:end -->

## 🤝 Contributing

We welcome contributions from the community! If you'd like to contribute to TaLibStandard, please fork the repository and submit a pull request. For major changes, please open an issue first to discuss what you would like to change.

## 🌟 Contributors

[![Contributors](https://contrib.rocks/image?repo=phmatray/TaLibStandard)](http://contrib.rocks)

## ✉️ Contact

You can contact us by opening an issue on this repository.

## 📝 Release notes

See [CHANGELOG.md](CHANGELOG.md). To upgrade from v2.x, see [Migration from v2 to v3](#migration-from-v2-to-v3).

## Migration from v2 to v3

### Prerequisites
- **Update to .NET 10 SDK:** Download from [dotnet.microsoft.com](https://dotnet.microsoft.com/download)
- **Update project target framework:**
  ```xml
  <TargetFramework>net10.0</TargetFramework>
  ```

### Breaking Changes

1. **Framework Requirement**
   - Minimum version: .NET 10.0
   - Projects targeting .NET 9 or earlier must upgrade

2. **Package Dependencies**
   - If you reference TaLibStandard packages, ensure your project can target .NET 10.0
   - Update any conflicting package versions

### API Compatibility
- **No API breaking changes** - All public method signatures remain the same
- **No behavioral changes** - All algorithms produce identical results
- Code that worked with v2.x will work with v3.0 after framework upgrade

### Testing Your Migration
```csharp
// No code changes needed - same API as v2.x
var rsiResult = TAFunc.Rsi(0, closePrices.Length - 1, closePrices, 14,
    ref outBegIdx, ref outNBElement, ref rsiValues);
```

## 📜 License

[MIT](./LICENSE), from version 3.3.0 on. Earlier versions stay under GPL-3.0-or-later. Parts come from TA-Lib, under the
BSD license: see [THIRD-PARTY-NOTICES.txt](./THIRD-PARTY-NOTICES.txt).
