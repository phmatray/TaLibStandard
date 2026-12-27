#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SkewResult Class

The result of [Skew\(int, int, double\[\], int\)](TAMath.Skew.md#TechnicalAnalysis.Functions.TAMath.Skew(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Skew\(int, int, double\[\], int\)')\.

```csharp
public record SkewResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SkewResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SkewResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SkewResult](SkewResult.md 'TechnicalAnalysis\.Functions\.SkewResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SkewResult\(RetCode, int, int, double\[\]\)](SkewResult.SkewResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.SkewResult\.SkewResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](SkewResult.Real.md 'TechnicalAnalysis\.Functions\.SkewResult\.Real') | Skewness of the trailing window, or 0 where the window has no spread\. |
