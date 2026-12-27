#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PercentRankResult Class

The result of [PercentRank\(int, int, double\[\], int\)](TAMath.PercentRank.md#TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.PercentRank\(int, int, double\[\], int\)')\.

```csharp
public record PercentRankResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PercentRankResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PercentRankResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PercentRankResult](PercentRankResult.md 'TechnicalAnalysis\.Functions\.PercentRankResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PercentRankResult\(RetCode, int, int, double\[\]\)](PercentRankResult.PercentRankResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PercentRankResult\.PercentRankResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PercentRankResult.Real.md 'TechnicalAnalysis\.Functions\.PercentRankResult\.Real') | Percentage of the preceding window strictly below the current value, 0 to 100\. |
