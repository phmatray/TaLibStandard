#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SortinoResult Class

The result of [Sortino\(int, int, double\[\], int, double, double\)](TAMath.Sortino.md#TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sortino\(int, int, double\[\], int, double, double\)')\.

```csharp
public record SortinoResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SortinoResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SortinoResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SortinoResult](SortinoResult.md 'TechnicalAnalysis\.Functions\.SortinoResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SortinoResult\(RetCode, int, int, double\[\]\)](SortinoResult.SortinoResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.SortinoResult\.SortinoResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](SortinoResult.Real.md 'TechnicalAnalysis\.Functions\.SortinoResult\.Real') | Annualized Sortino ratio of the trailing window, or \+Inf or NaN where the window has no return below the MAR\. |
