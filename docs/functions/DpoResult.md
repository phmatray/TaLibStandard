#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## DpoResult Class

The result of [Dpo\(int, int, double\[\], int\)](TAMath.Dpo.md#TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Dpo\(int, int, double\[\], int\)')\.

```csharp
public record DpoResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.DpoResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → DpoResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DpoResult](DpoResult.md 'TechnicalAnalysis\.Functions\.DpoResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [DpoResult\(RetCode, int, int, double\[\]\)](DpoResult.DpoResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.DpoResult\.DpoResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](DpoResult.Real.md 'TechnicalAnalysis\.Functions\.DpoResult\.Real') | Detrended Price Oscillator value, in the units of the input\. |
