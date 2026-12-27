#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## IbsResult Class

The result of [Ibs\(int, int, double\[\], double\[\], double\[\]\)](TAMath.Ibs.md#TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ibs\(int, int, double\[\], double\[\], double\[\]\)')\.

```csharp
public record IbsResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.IbsResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → IbsResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[IbsResult](IbsResult.md 'TechnicalAnalysis\.Functions\.IbsResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [IbsResult\(RetCode, int, int, double\[\]\)](IbsResult.IbsResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.IbsResult\.IbsResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](IbsResult.Real.md 'TechnicalAnalysis\.Functions\.IbsResult\.Real') | Position of the close within the bar's range, 0 to 1 on a bar with range\. |
