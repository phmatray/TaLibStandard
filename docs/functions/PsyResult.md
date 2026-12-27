#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PsyResult Class

The result of [Psy\(int, int, double\[\], int\)](TAMath.Psy.md#TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Psy\(int, int, double\[\], int\)')\.

```csharp
public record PsyResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PsyResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PsyResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PsyResult](PsyResult.md 'TechnicalAnalysis\.Functions\.PsyResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PsyResult\(RetCode, int, int, double\[\]\)](PsyResult.PsyResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PsyResult\.PsyResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PsyResult.Real.md 'TechnicalAnalysis\.Functions\.PsyResult\.Real') | Psychological Line value in \[0, 100\]\. |
