#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## DonchianResult Class

The result of [Donchian\(int, int, double\[\], double\[\], int\)](TAMath.Donchian.md#TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Donchian\(int, int, double\[\], double\[\], int\)')\.

```csharp
public record DonchianResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.DonchianResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → DonchianResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DonchianResult](DonchianResult.md 'TechnicalAnalysis\.Functions\.DonchianResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [DonchianResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](DonchianResult.DonchianResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.DonchianResult\.DonchianResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [RealLowerBand](DonchianResult.RealLowerBand.md 'TechnicalAnalysis\.Functions\.DonchianResult\.RealLowerBand') | Lowest low of the window\. |
| [RealMiddleBand](DonchianResult.RealMiddleBand.md 'TechnicalAnalysis\.Functions\.DonchianResult\.RealMiddleBand') | Midpoint of the upper and lower bands\. |
| [RealUpperBand](DonchianResult.RealUpperBand.md 'TechnicalAnalysis\.Functions\.DonchianResult\.RealUpperBand') | Highest high of the window\. |
