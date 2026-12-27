#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## FramaResult Class

The result of [Frama\(int, int, double\[\], double\[\], int\)](TAMath.Frama.md#TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Frama\(int, int, double\[\], double\[\], int\)')\.

```csharp
public record FramaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.FramaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → FramaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[FramaResult](FramaResult.md 'TechnicalAnalysis\.Functions\.FramaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [FramaResult\(RetCode, int, int, double\[\]\)](FramaResult.FramaResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.FramaResult\.FramaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](FramaResult.Real.md 'TechnicalAnalysis\.Functions\.FramaResult\.Real') | Adaptive moving average line\. |
