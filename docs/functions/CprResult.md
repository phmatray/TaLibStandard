#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CprResult Class

The result of [Cpr\(int, int, double\[\], double\[\], double\[\]\)](TAMath.Cpr.md#TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Cpr\(int, int, double\[\], double\[\], double\[\]\)')\.

```csharp
public record CprResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CprResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CprResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CprResult](CprResult.md 'TechnicalAnalysis\.Functions\.CprResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CprResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](CprResult.CprResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.CprResult\.CprResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [RealLowerBand](CprResult.RealLowerBand.md 'TechnicalAnalysis\.Functions\.CprResult\.RealLowerBand') | The lower of the two outer lines\. |
| [RealMiddleBand](CprResult.RealMiddleBand.md 'TechnicalAnalysis\.Functions\.CprResult\.RealMiddleBand') | The central pivot\. |
| [RealUpperBand](CprResult.RealUpperBand.md 'TechnicalAnalysis\.Functions\.CprResult\.RealUpperBand') | The higher of the two outer lines\. |
