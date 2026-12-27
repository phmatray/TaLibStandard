#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## MedianResult Class

The result of [Median\(int, int, double\[\], int\)](TAMath.Median.md#TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Median\(int, int, double\[\], int\)')\.

```csharp
public record MedianResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.MedianResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → MedianResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[MedianResult](MedianResult.md 'TechnicalAnalysis\.Functions\.MedianResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [MedianResult\(RetCode, int, int, double\[\]\)](MedianResult.MedianResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.MedianResult\.MedianResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](MedianResult.Real.md 'TechnicalAnalysis\.Functions\.MedianResult\.Real') | Median of the trailing window\. |
