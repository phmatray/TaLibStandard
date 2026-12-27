#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SsfResult Class

The result of [Ssf\(int, int, double\[\], int\)](TAMath.Ssf.md#TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ssf\(int, int, double\[\], int\)')\.

```csharp
public record SsfResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SsfResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SsfResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SsfResult](SsfResult.md 'TechnicalAnalysis\.Functions\.SsfResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SsfResult\(RetCode, int, int, double\[\]\)](SsfResult.SsfResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.SsfResult\.SsfResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](SsfResult.Real.md 'TechnicalAnalysis\.Functions\.SsfResult\.Real') | The smoothed line, on the same scale as the input\. |
