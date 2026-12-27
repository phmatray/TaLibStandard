#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CumSumResult Class

The result of [CumSum\(int, int, double\[\]\)](TAMath.CumSum.md#TechnicalAnalysis.Functions.TAMath.CumSum(int,int,double[]) 'TechnicalAnalysis\.Functions\.TAMath\.CumSum\(int, int, double\[\]\)')\.

```csharp
public record CumSumResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CumSumResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CumSumResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CumSumResult](CumSumResult.md 'TechnicalAnalysis\.Functions\.CumSumResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CumSumResult\(RetCode, int, int, double\[\]\)](CumSumResult.CumSumResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.CumSumResult\.CumSumResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](CumSumResult.Real.md 'TechnicalAnalysis\.Functions\.CumSumResult\.Real') | Running total since the anchor bar\. |
