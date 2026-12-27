#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PviResult Class

The result of [Pvi\(int, int, double\[\], double\[\]\)](TAMath.Pvi.md#TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvi\(int, int, double\[\], double\[\]\)')\.

```csharp
public record PviResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PviResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PviResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PviResult](PviResult.md 'TechnicalAnalysis\.Functions\.PviResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PviResult\(RetCode, int, int, double\[\]\)](PviResult.PviResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PviResult\.PviResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PviResult.Real.md 'TechnicalAnalysis\.Functions\.PviResult\.Real') | Cumulative positive volume index \(seeded at 1000\) |
