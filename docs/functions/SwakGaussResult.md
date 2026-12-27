#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SwakGaussResult Class

The result of [SwakGauss\(int, int, double\[\], int\)](TAMath.SwakGauss.md#TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakGauss\(int, int, double\[\], int\)')\.

```csharp
public record SwakGaussResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SwakGaussResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SwakGaussResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SwakGaussResult](SwakGaussResult.md 'TechnicalAnalysis\.Functions\.SwakGaussResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SwakGaussResult\(RetCode, int, int, double\[\]\)](SwakGaussResult.SwakGaussResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.SwakGaussResult\.SwakGaussResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](SwakGaussResult.Real.md 'TechnicalAnalysis\.Functions\.SwakGaussResult\.Real') | The filtered line, on the same scale as the input\. |
