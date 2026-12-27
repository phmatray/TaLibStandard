#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## WaveTrendResult Class

The result of [WaveTrend\(int, int, double\[\], double\[\], double\[\], int, int, int\)](TAMath.WaveTrend.md#TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.WaveTrend\(int, int, double\[\], double\[\], double\[\], int, int, int\)')\.

```csharp
public record WaveTrendResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.WaveTrendResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → WaveTrendResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[WaveTrendResult](WaveTrendResult.md 'TechnicalAnalysis\.Functions\.WaveTrendResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [WaveTrendResult\(RetCode, int, int, double\[\], double\[\]\)](WaveTrendResult.WaveTrendResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.WaveTrendResult\.WaveTrendResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [WT1](WaveTrendResult.WT1.md 'TechnicalAnalysis\.Functions\.WaveTrendResult\.WT1') | WaveTrend oscillator line\. |
| [WT2](WaveTrendResult.WT2.md 'TechnicalAnalysis\.Functions\.WaveTrendResult\.WT2') | Simple average of the oscillator line\. |
