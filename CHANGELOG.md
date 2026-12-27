# Changelog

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
