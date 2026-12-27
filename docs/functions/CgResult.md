#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CgResult Class

The result of [Cg\(int, int, double\[\], int\)](TAMath.Cg.md#TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cg\(int, int, double\[\], int\)')\.

```csharp
public record CgResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CgResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CgResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CgResult](CgResult.md 'TechnicalAnalysis\.Functions\.CgResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CgResult\(RetCode, int, int, double\[\]\)](CgResult.CgResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.CgResult\.CgResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](CgResult.Real.md 'TechnicalAnalysis\.Functions\.CgResult\.Real') | Negated center of gravity of the window\. |
