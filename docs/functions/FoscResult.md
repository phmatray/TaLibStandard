#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## FoscResult Class

The result of [Fosc\(int, int, double\[\], int\)](TAMath.Fosc.md#TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fosc\(int, int, double\[\], int\)')\.

```csharp
public record FoscResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.FoscResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → FoscResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[FoscResult](FoscResult.md 'TechnicalAnalysis\.Functions\.FoscResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [FoscResult\(RetCode, int, int, double\[\]\)](FoscResult.FoscResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.FoscResult\.FoscResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](FoscResult.Real.md 'TechnicalAnalysis\.Functions\.FoscResult\.Real') | Percentage deviation of the close from the previous bar's forecast\. |
