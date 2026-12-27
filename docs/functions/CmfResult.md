#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CmfResult Class

The result of [Cmf\(int, int, double\[\], double\[\], double\[\], double\[\], int\)](TAMath.Cmf.md#TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmf\(int, int, double\[\], double\[\], double\[\], double\[\], int\)')\.

```csharp
public record CmfResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CmfResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CmfResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CmfResult](CmfResult.md 'TechnicalAnalysis\.Functions\.CmfResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CmfResult\(RetCode, int, int, double\[\]\)](CmfResult.CmfResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.CmfResult\.CmfResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](CmfResult.Real.md 'TechnicalAnalysis\.Functions\.CmfResult\.Real') | Chaikin money flow, in the range \-1 to \+1\. |
