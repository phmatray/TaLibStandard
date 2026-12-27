#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AccBandsResult Class

The result of [AccBands\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.AccBands.md#TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AccBands\(int, int, double\[\], double\[\], double\[\], int\)')\.

```csharp
public record AccBandsResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AccBandsResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AccBandsResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AccBandsResult](AccBandsResult.md 'TechnicalAnalysis\.Functions\.AccBandsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AccBandsResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](AccBandsResult.AccBandsResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.AccBandsResult\.AccBandsResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [RealLowerBand](AccBandsResult.RealLowerBand.md 'TechnicalAnalysis\.Functions\.AccBandsResult\.RealLowerBand') | SMA of the range\-scaled low band\. |
| [RealMiddleBand](AccBandsResult.RealMiddleBand.md 'TechnicalAnalysis\.Functions\.AccBandsResult\.RealMiddleBand') | SMA of the close\. |
| [RealUpperBand](AccBandsResult.RealUpperBand.md 'TechnicalAnalysis\.Functions\.AccBandsResult\.RealUpperBand') | SMA of the range\-scaled high band\. |
