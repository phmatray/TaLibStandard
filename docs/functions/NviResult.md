#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## NviResult Class

The result of [Nvi\(int, int, double\[\], double\[\]\)](TAMath.Nvi.md#TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Nvi\(int, int, double\[\], double\[\]\)')\.

```csharp
public record NviResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.NviResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → NviResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[NviResult](NviResult.md 'TechnicalAnalysis\.Functions\.NviResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [NviResult\(RetCode, int, int, double\[\]\)](NviResult.NviResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.NviResult\.NviResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](NviResult.Real.md 'TechnicalAnalysis\.Functions\.NviResult\.Real') | Cumulative negative volume index \(seeded at 1000\) |
