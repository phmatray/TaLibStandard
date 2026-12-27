#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## TsiResult Class

The result of [Tsi\(int, int, double\[\], int, int\)](TAMath.Tsi.md#TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Tsi\(int, int, double\[\], int, int\)')\.

```csharp
public record TsiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.TsiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → TsiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[TsiResult](TsiResult.md 'TechnicalAnalysis\.Functions\.TsiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [TsiResult\(RetCode, int, int, double\[\]\)](TsiResult.TsiResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.TsiResult\.TsiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](TsiResult.Real.md 'TechnicalAnalysis\.Functions\.TsiResult\.Real') | True Strength Index, \-100 to \+100\. |
