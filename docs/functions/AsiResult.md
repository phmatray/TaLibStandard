#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AsiResult Class

The result of [Asi\(int, int, double\[\], double\[\], double\[\], double\[\], double\)](TAMath.Asi.md#TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Asi\(int, int, double\[\], double\[\], double\[\], double\[\], double\)')\.

```csharp
public record AsiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AsiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AsiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AsiResult](AsiResult.md 'TechnicalAnalysis\.Functions\.AsiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AsiResult\(RetCode, int, int, double\[\]\)](AsiResult.AsiResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.AsiResult\.AsiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](AsiResult.Real.md 'TechnicalAnalysis\.Functions\.AsiResult\.Real') | Running total of the swing index from the first bar of the range\. |
