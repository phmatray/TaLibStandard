#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CkspResult Class

The result of [Cksp\(int, int, double\[\], double\[\], double\[\], int, double, int\)](TAMath.Cksp.md#TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cksp\(int, int, double\[\], double\[\], double\[\], int, double, int\)')\.

```csharp
public record CkspResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CkspResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CkspResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CkspResult](CkspResult.md 'TechnicalAnalysis\.Functions\.CkspResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CkspResult\(RetCode, int, int, double\[\], double\[\]\)](CkspResult.CkspResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.CkspResult\.CkspResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [HighStop](CkspResult.HighStop.md 'TechnicalAnalysis\.Functions\.CkspResult\.HighStop') | Highest of the recent first high stops; usually plotted as the short stop\. |
| [LowStop](CkspResult.LowStop.md 'TechnicalAnalysis\.Functions\.CkspResult\.LowStop') | Lowest of the recent first low stops; usually plotted as the long stop\. |
