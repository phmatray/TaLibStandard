#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## RvolResult Class

The result of [Rvol\(int, int, double\[\], int\)](TAMath.Rvol.md#TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvol\(int, int, double\[\], int\)')\.

```csharp
public record RvolResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.RvolResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → RvolResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[RvolResult](RvolResult.md 'TechnicalAnalysis\.Functions\.RvolResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [RvolResult\(RetCode, int, int, double\[\]\)](RvolResult.RvolResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.RvolResult\.RvolResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](RvolResult.Real.md 'TechnicalAnalysis\.Functions\.RvolResult\.Real') | Ratio of the current bar's volume to the average of the preceding window\. |
