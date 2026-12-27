#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PsoResult Class

The result of [Pso\(int, int, double\[\], double\[\], double\[\], int, int\)](TAMath.Pso.md#TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Pso\(int, int, double\[\], double\[\], double\[\], int, int\)')\.

```csharp
public record PsoResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PsoResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PsoResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PsoResult](PsoResult.md 'TechnicalAnalysis\.Functions\.PsoResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PsoResult\(RetCode, int, int, double\[\]\)](PsoResult.PsoResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PsoResult\.PsoResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PsoResult.Real.md 'TechnicalAnalysis\.Functions\.PsoResult\.Real') | Premier Stochastic Oscillator, \-1 to \+1\. |
