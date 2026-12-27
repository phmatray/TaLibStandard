#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## DoscResult Class

The result of [Dosc\(int, int, double\[\], int, int, int, int\)](TAMath.Dosc.md#TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Dosc\(int, int, double\[\], int, int, int, int\)')\.

```csharp
public record DoscResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.DoscResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → DoscResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DoscResult](DoscResult.md 'TechnicalAnalysis\.Functions\.DoscResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [DoscResult\(RetCode, int, int, double\[\]\)](DoscResult.DoscResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.DoscResult\.DoscResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](DoscResult.Real.md 'TechnicalAnalysis\.Functions\.DoscResult\.Real') | Derivative Oscillator, in RSI points, centred on zero\. |
