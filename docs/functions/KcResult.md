#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## KcResult Class

The result of [Kc\(int, int, double\[\], double\[\], double\[\], int, int, double\)](TAMath.Kc.md#TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Kc\(int, int, double\[\], double\[\], double\[\], int, int, double\)')\.

```csharp
public record KcResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.KcResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → KcResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[KcResult](KcResult.md 'TechnicalAnalysis\.Functions\.KcResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [KcResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](KcResult.KcResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.KcResult\.KcResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [RealLowerBand](KcResult.RealLowerBand.md 'TechnicalAnalysis\.Functions\.KcResult\.RealLowerBand') | Centre line minus the scaled Average True Range\. |
| [RealMiddleBand](KcResult.RealMiddleBand.md 'TechnicalAnalysis\.Functions\.KcResult\.RealMiddleBand') | Exponential moving average of the typical price\. |
| [RealUpperBand](KcResult.RealUpperBand.md 'TechnicalAnalysis\.Functions\.KcResult\.RealUpperBand') | Centre line plus the scaled Average True Range\. |
