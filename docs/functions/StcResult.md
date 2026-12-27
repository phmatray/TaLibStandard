#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## StcResult Class

The result of [Stc\(int, int, double\[\], int, int, int\)](TAMath.Stc.md#TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Stc\(int, int, double\[\], int, int, int\)')\.

```csharp
public record StcResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.StcResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → StcResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[StcResult](StcResult.md 'TechnicalAnalysis\.Functions\.StcResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [StcResult\(RetCode, int, int, double\[\]\)](StcResult.StcResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.StcResult\.StcResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](StcResult.Real.md 'TechnicalAnalysis\.Functions\.StcResult\.Real') | Schaff Trend Cycle, from 0 to 100\. |
