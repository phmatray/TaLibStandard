#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CviResult Class

The result of [Cvi\(int, int, double\[\], double\[\], int, int\)](TAMath.Cvi.md#TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cvi\(int, int, double\[\], double\[\], int, int\)')\.

```csharp
public record CviResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CviResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CviResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CviResult](CviResult.md 'TechnicalAnalysis\.Functions\.CviResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CviResult\(RetCode, int, int, double\[\]\)](CviResult.CviResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.CviResult\.CviResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](CviResult.Real.md 'TechnicalAnalysis\.Functions\.CviResult\.Real') | Percent change of the smoothed high\-low spread\. |
