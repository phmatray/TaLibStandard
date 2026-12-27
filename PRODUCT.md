# Product

<!-- impeccable:product-schema 1 -->

## Platform

web

## Stack
Existing Blazor WebAssembly app (`Demo.BlazorWasm`), rebuilt on two of the owner's own libraries at the owner's request: **Ducky** (state) and **DaisyBlazor** (Tailwind v4 + daisyUI v5 components); charts by TradingView Lightweight Charts. MudBlazor and the hand-written D3 script go away. Deployed to GitHub Pages under `/TaLibStandard/`.

## Users
.NET developers who need a technical-analysis function in their own code. They arrive with an indicator or pattern in mind, want to see what it computes, tune its parameters, and leave with a C# call that works. (Inferred from the confirmed site role; not separately interviewed.)

## Product Purpose
TaLibStandard is a C# port of TA-Lib. The public site is, by the owner's decision, an **interactive reference**: find an entry point, see it computed live by the real library running in the browser, set its parameters, copy the matching C#. Overview and installation lead there. Success is a developer finding an indicator, trusting its output and copying the call.

## Positioning
The page runs the shipped C# code, not a JavaScript imitation. What the chart shows is what `TAMath` and `TACandle` return, including the bar the output starts on (`BegIdx`) and how many values are valid (`NBElement`).

## Operating Context
Developers read it next to an editor. They compare results with TA-Lib, TradingView or their own numbers. Output arrays are packed: element `k` describes input bar `BegIdx + k`; misreading this shifts every signal in time.

## Capabilities and Constraints
- 189 indicator entry points (`TAMath`) and 61 candlestick patterns (`TACandle`), 250 in total; source of truth is the code, catalogued in `docs/indicators/README.md`.
- `TAMath` takes `double[]` or `float[]` and computes in `double`. Only `TACandle` is generic (`IFloatingPoint<T>`), so `decimal` works for patterns, not for indicators.
- .NET 10 and .NET 11. No native dependency. GPL-3.0-or-later.
- NuGet packages: `Atypical.TechnicalAnalysis.Functions`, `.Candles`, `.Common`. `Atypical.TechnicalAnalysis` was not found on NuGet and must not be advertised.
- All market data on the site is synthetic, deterministic and labelled as such; no network data.
- Links must stay inside the `/TaLibStandard/` base path. The version online on 2026-12-27 dates from January and breaks this rule.
- The tests compare every function with TA-Lib 0.8.4, except `ZigZag`, which follows another algorithm. `HtDcPhase`, `HtSine` and `HtTrendMode` return rounding noise on a price that has not moved for a cycle, as TA-Lib does; their pages say so.

## Brand Commitments
Name: TaLibStandard. No commercial offer, pricing or licence sales on the site (owner's decision). Site copy is in English, as today.

## Evidence on Hand
The library itself, its XML documentation, the guides under `docs/guides`, the benchmark guide, a deterministic synthetic market generator. No testimonials, customer names or adoption claims: do not invent any.

## Product Principles
1. Compute it, do not describe it: every claim about an indicator is shown by the library running.
2. Alignment is never implicit: the first valid bar is always visible.
3. The code is the exit: every view ends in a C# call that reproduces it.
4. State defects where the reader meets them.
