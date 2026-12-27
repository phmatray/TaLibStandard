#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## HaResult Class

The result of [Ha\(int, int, double\[\], double\[\], double\[\], double\[\]\)](TAMath.Ha.md#TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ha\(int, int, double\[\], double\[\], double\[\], double\[\]\)')\.

```csharp
public record HaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.HaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → HaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[HaResult](HaResult.md 'TechnicalAnalysis\.Functions\.HaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [HaResult\(RetCode, int, int, double\[\], double\[\], double\[\], double\[\]\)](HaResult.HaResult(RetCode,int,int,double[],double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.HaResult\.HaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [HAClose](HaResult.HAClose.md 'TechnicalAnalysis\.Functions\.HaResult\.HAClose') | Heikin\-Ashi close\. |
| [HAHigh](HaResult.HAHigh.md 'TechnicalAnalysis\.Functions\.HaResult\.HAHigh') | Heikin\-Ashi high\. |
| [HALow](HaResult.HALow.md 'TechnicalAnalysis\.Functions\.HaResult\.HALow') | Heikin\-Ashi low\. |
| [HAOpen](HaResult.HAOpen.md 'TechnicalAnalysis\.Functions\.HaResult\.HAOpen') | Heikin\-Ashi open\. |
