#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CeResult Class

The result of [Ce\(int, int, double\[\], double\[\], double\[\], int, double\)](TAMath.Ce.md#TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Ce\(int, int, double\[\], double\[\], double\[\], int, double\)')\.

```csharp
public record CeResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CeResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CeResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CeResult](CeResult.md 'TechnicalAnalysis\.Functions\.CeResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CeResult\(RetCode, int, int, double\[\], double\[\]\)](CeResult.CeResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.CeResult\.CeResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [RealLong](CeResult.RealLong.md 'TechnicalAnalysis\.Functions\.CeResult\.RealLong') | Highest high less the multiple of the Average True Range; the stop for a long position\. |
| [RealShort](CeResult.RealShort.md 'TechnicalAnalysis\.Functions\.CeResult\.RealShort') | Lowest low plus the multiple of the Average True Range; the stop for a short position\. |
