#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SharpeResult Class

The result of [Sharpe\(int, int, double\[\], int, double, double\)](TAMath.Sharpe.md#TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sharpe\(int, int, double\[\], int, double, double\)')\.

```csharp
public record SharpeResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SharpeResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SharpeResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SharpeResult](SharpeResult.md 'TechnicalAnalysis\.Functions\.SharpeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SharpeResult\(RetCode, int, int, double\[\]\)](SharpeResult.SharpeResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.SharpeResult\.SharpeResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](SharpeResult.Real.md 'TechnicalAnalysis\.Functions\.SharpeResult\.Real') | Annualized Sharpe ratio of the trailing window, or ±Inf or NaN where the window has no spread\. |
