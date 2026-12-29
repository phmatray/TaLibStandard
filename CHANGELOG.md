# Changelog

## [3.6.2](https://github.com/phmatray/TaLibStandard/compare/v3.6.1...v3.6.2) (2026-12-29)


### Fixed

* keep SlowK right in Stoch when the output is an input, and share the window scans ([#154](https://github.com/phmatray/TaLibStandard/issues/154)) ([df08c6f](https://github.com/phmatray/TaLibStandard/commit/df08c6f89fca5d3f990ce7a22f5032b532400982))

## [3.6.1](https://github.com/phmatray/TaLibStandard/compare/v3.6.0...v3.6.1) (2026-12-29)


### Fixed

* keep Live independent of the Metastock compatibility setting ([#150](https://github.com/phmatray/TaLibStandard/issues/150)) ([9ae992b](https://github.com/phmatray/TaLibStandard/commit/9ae992b6d8109c1212a51921f87957ea4262594e))


### Performance

* speed up Variance, Correl, Max, Min, PlusDM, MinusDM, UltOsc and Trix ([#152](https://github.com/phmatray/TaLibStandard/issues/152)) ([aa6ac69](https://github.com/phmatray/TaLibStandard/commit/aa6ac69b6fef0d3817d9c7f675f1bd7d57f27e1d))

## [3.6.0](https://github.com/phmatray/TaLibStandard/compare/v3.5.0...v3.6.0) (2026-12-28)


### Added

* follow SarExt, Mama and the Hilbert transform in Live ([#149](https://github.com/phmatray/TaLibStandard/issues/149)) ([eb7a117](https://github.com/phmatray/TaLibStandard/commit/eb7a11764931fc3bdeda400c8f5f304edecebd84))

## [3.5.0](https://github.com/phmatray/TaLibStandard/compare/v3.4.0...v3.5.0) (2026-12-28)


### Added

* add Live.Of, 71 more indicators one bar at a time ([#145](https://github.com/phmatray/TaLibStandard/issues/145)) ([ddba8a6](https://github.com/phmatray/TaLibStandard/commit/ddba8a6c45177505175c35b40d49d706d68f2b89))
* follow 51 more indicators with a memory in Live ([#146](https://github.com/phmatray/TaLibStandard/issues/146)) ([dfc907d](https://github.com/phmatray/TaLibStandard/commit/dfc907dad736a22d050447d87c8d012b08046829))

## [3.4.0](https://github.com/phmatray/TaLibStandard/compare/v3.3.0...v3.4.0) (2026-12-27)


### Added

* call a function on the bars, prices.Rsi(14), and get one value for each bar ([#142](https://github.com/phmatray/TaLibStandard/issues/142)) ([8bb19e5](https://github.com/phmatray/TaLibStandard/commit/8bb19e5bd47149aacbfb1191df331bb0aac6bb70))
* Live and LiveCandle, indicators and patterns one bar at a time ([#143](https://github.com/phmatray/TaLibStandard/issues/143)) ([d10083d](https://github.com/phmatray/TaLibStandard/commit/d10083dcc4ee03ab62aeac888167ec14a2d10fd6))


### Documentation

* correct TradingView webhook transport and retry guidance ([#125](https://github.com/phmatray/TaLibStandard/issues/125)) ([0b9972d](https://github.com/phmatray/TaLibStandard/commit/0b9972d415720b0342057c1cfb0b98e1285b98c6))

## [3.3.0](https://github.com/phmatray/TaLibStandard/compare/v3.2.0...v3.3.0) (2026-12-27)


### Added

* TaLibStandard is now under the MIT license ([#140](https://github.com/phmatray/TaLibStandard/issues/140)) ([988090e](https://github.com/phmatray/TaLibStandard/commit/988090ee220705ae3a7d0f935efed0cbdb89faaf))


### Performance

* the elementary functions several bars at a time ([#139](https://github.com/phmatray/TaLibStandard/issues/139)) ([6003887](https://github.com/phmatray/TaLibStandard/commit/60038872b34bc49ce4e519c08c975e112cb41b12))

## [3.2.0](https://github.com/phmatray/TaLibStandard/compare/v3.1.1...v3.2.0) (2026-12-27)


### Added

* **demo:** rebuild the site as an interactive reference of the 250 functions ([#138](https://github.com/phmatray/TaLibStandard/issues/138)) ([277e9d3](https://github.com/phmatray/TaLibStandard/commit/277e9d3355c5bda17bb5b96bf22870dc21a771c4))
* the 91 functions of TA-Lib that were missing, and its six other moving averages ([#133](https://github.com/phmatray/TaLibStandard/issues/133)) ([4907406](https://github.com/phmatray/TaLibStandard/commit/4907406bfeceeee1e69a30797619c73fe750fe9e))


### Performance

* compute the classic indicators in one pass, and prove the running extremes ([#137](https://github.com/phmatray/TaLibStandard/issues/137)) ([a34a80e](https://github.com/phmatray/TaLibStandard/commit/a34a80e88ca738164b4a907f05b22c70028aeada))

## [3.1.1](https://github.com/phmatray/TaLibStandard/compare/v3.1.0...v3.1.1) (2026-12-27)


### Fixed

* ship the documentation and the symbols of the proved assembly ([#134](https://github.com/phmatray/TaLibStandard/issues/134)) ([4303500](https://github.com/phmatray/TaLibStandard/commit/430350083b9eb9b4ced6cf9a1c3d87f2f8c9a6d2))

## [3.1.0](https://github.com/phmatray/TaLibStandard/compare/v3.0.0...v3.1.0) (2026-12-27)


### Added

* add benchmarks, real-time and backtesting samples, and the v1.0 docs ([#104](https://github.com/phmatray/TaLibStandard/issues/104)) ([25f4818](https://github.com/phmatray/TaLibStandard/commit/25f481854fa8e7b44058ed2231df1783e37c33b3))
* call every function without indexes, and align its output on the bars ([93e9394](https://github.com/phmatray/TaLibStandard/commit/93e93949012fcb941e26020e9d291f129f45368e))
* **demo:** rebuild the demo site around what the library actually does ([#107](https://github.com/phmatray/TaLibStandard/issues/107)) ([cde1b54](https://github.com/phmatray/TaLibStandard/commit/cde1b5495aed04ee3c3868466881aeccfc9113ff))
* prove the window extremes and the linear regressions with Probatum ([93e9394](https://github.com/phmatray/TaLibStandard/commit/93e93949012fcb941e26020e9d291f129f45368e))


### Fixed

* clear the analyzer warnings in src ([613d250](https://github.com/phmatray/TaLibStandard/commit/613d250a14dc1316ec320206011a56499f9cc05e))
* clear the analyzer warnings in src ([21fad1f](https://github.com/phmatray/TaLibStandard/commit/21fad1fce7fbff26264304a9a8666da7903103ee))
* correct ATR divergence, the EMA seed, and RSI on a flat series ([#105](https://github.com/phmatray/TaLibStandard/issues/105)) ([a047793](https://github.com/phmatray/TaLibStandard/commit/a047793cc3486866d33e82aa4397cbf363e28e0c))
* correct the directional movement seeding off-by-one ([#111](https://github.com/phmatray/TaLibStandard/issues/111)) ([2bd5260](https://github.com/phmatray/TaLibStandard/commit/2bd5260f91265e971e0cd5f7c3fd27f04058c576))
* match TA-Lib 0.8.4 on every ported function ([#132](https://github.com/phmatray/TaLibStandard/issues/132)) ([93e9394](https://github.com/phmatray/TaLibStandard/commit/93e93949012fcb941e26020e9d291f129f45368e))
* unbreak the Debug build of the Blazor demo ([#106](https://github.com/phmatray/TaLibStandard/issues/106)) ([edc636b](https://github.com/phmatray/TaLibStandard/commit/edc636b25b70122685a32ee29689ae6bfd7bce7c))


### Changed

* publish to NuGet via Trusted Publishing, not a long-lived key ([#100](https://github.com/phmatray/TaLibStandard/issues/100)) ([e154280](https://github.com/phmatray/TaLibStandard/commit/e1542808b8e69b077966cbbe3c57cb08e2b48ca2))
* trigger on pull requests to the actual default branch ([#101](https://github.com/phmatray/TaLibStandard/issues/101)) ([d898101](https://github.com/phmatray/TaLibStandard/commit/d898101fce2e7e98c361674e3bb3c9b4a5ec36d0))


### Documentation

* add CI/CD workflow badge to README ([#66](https://github.com/phmatray/TaLibStandard/issues/66)) ([ec5e704](https://github.com/phmatray/TaLibStandard/commit/ec5e704284dd6bd33b1cf04602a930aab11a888a))
* add COMMERCIAL.md with enterprise pricing tiers and licensing strategy ([87572ee](https://github.com/phmatray/TaLibStandard/commit/87572eeec6286c7c189da04352a01b46492a97bd))
* add Tech Stack section derived from project manifests ([1ca267e](https://github.com/phmatray/TaLibStandard/commit/1ca267e9e06b2d31c916e90356cef2f43a713907))
* add Usage section ([a5b2745](https://github.com/phmatray/TaLibStandard/commit/a5b2745694e67bdcc643d4286e66292e9b88fb26))
* use the project's social preview card as the README banner ([#117](https://github.com/phmatray/TaLibStandard/issues/117)) ([f4aa1fb](https://github.com/phmatray/TaLibStandard/commit/f4aa1fbe432e49073fa0517ce02a90b3f8e70fc7))

## [3.0.0](https://github.com/phmatray/TaLibStandard/compare/v2.0.0...v3.0.0) (2026-01-03)

**Breaking Changes:**
- **Upgraded to .NET 10 LTS** - Framework support extended until November 2028
- **C# 14 Language Features** - Utilizing the latest C# capabilities
- **Updated Dependencies** - All major packages updated to .NET 10 compatible versions
- **Minimum .NET Version:** Now requires .NET 10.0 SDK

**Major Improvements:**
- **Code Quality:** Extensive refactoring eliminated ~1,200 lines of duplicated code
- **Validation Consolidation:** Unified validation patterns across 99 indicators
- **Result Classes:** Consolidated result types with inheritance hierarchy
- **Mathematical Functions:** Template-based approach for 60+ math indicators
- **Lookback Validation:** Standardized lookback calculations for 87 indicators
- **Code Cleanup:** Removed unused code and consolidated common patterns

**Performance:**
- All 898 tests passing
- No performance degradation
- Maintained backward compatibility in algorithms

**Documentation:**
- Auto-generated API documentation updated
- All function and candle pattern docs regenerated

## 2.0.0 (2025-06-17)

- Major release with .NET Exception handling

## 1.0.0 (2025-06-18)

- First stable release

## 0.4.0 (2025-06-17)

- Generic Math support

## 0.3.1 (2025-06-17)

- Bug fixes and improvements

## 0.3.0 (2025-06-17)

- Enhanced functionality

## 0.2.0 (2025-06-17)

- Additional indicators

## 0.1.0 (2023-11-26)

- Initial release
