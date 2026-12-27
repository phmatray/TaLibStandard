#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PvtResult Class

The result of [Pvt\(int, int, double\[\], double\[\]\)](TAMath.Pvt.md#TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvt\(int, int, double\[\], double\[\]\)')\.

```csharp
public record PvtResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PvtResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PvtResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PvtResult](PvtResult.md 'TechnicalAnalysis\.Functions\.PvtResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PvtResult\(RetCode, int, int, double\[\]\)](PvtResult.PvtResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PvtResult\.PvtResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PvtResult.Real.md 'TechnicalAnalysis\.Functions\.PvtResult\.Real') | Cumulative price volume trend, seeded at zero\. |
