#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CtiResult Class

The result of [Cti\(int, int, double\[\], int\)](TAMath.Cti.md#TechnicalAnalysis.Functions.TAMath.Cti(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cti\(int, int, double\[\], int\)')\.

```csharp
public record CtiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CtiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CtiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CtiResult](CtiResult.md 'TechnicalAnalysis\.Functions\.CtiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CtiResult\(RetCode, int, int, double\[\]\)](CtiResult.CtiResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.CtiResult\.CtiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](CtiResult.Real.md 'TechnicalAnalysis\.Functions\.CtiResult\.Real') | Correlation against the ramp, in \-1\.\.\+1\. |
