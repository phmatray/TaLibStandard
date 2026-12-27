#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## RmaResult Class

The result of [Rma\(int, int, double\[\], int\)](TAMath.Rma.md#TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rma\(int, int, double\[\], int\)')\.

```csharp
public record RmaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.RmaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → RmaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[RmaResult](RmaResult.md 'TechnicalAnalysis\.Functions\.RmaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [RmaResult\(RetCode, int, int, double\[\]\)](RmaResult.RmaResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.RmaResult\.RmaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](RmaResult.Real.md 'TechnicalAnalysis\.Functions\.RmaResult\.Real') | Wilder's smoothed moving average of the input\. |
