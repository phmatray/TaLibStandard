#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SupertrendResult Class

The result of [Supertrend\(int, int, double\[\], double\[\], double\[\], int, double\)](TAMath.Supertrend.md#TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Supertrend\(int, int, double\[\], double\[\], double\[\], int, double\)')\.

```csharp
public record SupertrendResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SupertrendResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SupertrendResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SupertrendResult](SupertrendResult.md 'TechnicalAnalysis\.Functions\.SupertrendResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SupertrendResult\(RetCode, int, int, double\[\], int\[\]\)](SupertrendResult.SupertrendResult(RetCode,int,int,double[],int[]).md 'TechnicalAnalysis\.Functions\.SupertrendResult\.SupertrendResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], int\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [SupertrendValue](SupertrendResult.SupertrendValue.md 'TechnicalAnalysis\.Functions\.SupertrendResult\.SupertrendValue') | The SuperTrend line: the band the trend is currently riding\. |
| [Trend](SupertrendResult.Trend.md 'TechnicalAnalysis\.Functions\.SupertrendResult\.Trend') | Trend direction: \+1 while the trend rides the lower band, \-1 while it rides the upper one\. |
