#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PercentileResult Class

The result of [Percentile\(int, int, double\[\], int, double\)](TAMath.Percentile.md#TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Percentile\(int, int, double\[\], int, double\)')\.

```csharp
public record PercentileResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PercentileResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PercentileResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PercentileResult](PercentileResult.md 'TechnicalAnalysis\.Functions\.PercentileResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PercentileResult\(RetCode, int, int, double\[\]\)](PercentileResult.PercentileResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PercentileResult\.PercentileResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PercentileResult.Real.md 'TechnicalAnalysis\.Functions\.PercentileResult\.Real') | The value at the requested rank within the trailing window\. |
