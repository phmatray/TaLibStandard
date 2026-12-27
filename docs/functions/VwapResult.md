#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## VwapResult Class

The result of [Vwap\(int, int, double\[\], double\[\], double\[\], double\[\]\)](TAMath.Vwap.md#TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Vwap\(int, int, double\[\], double\[\], double\[\], double\[\]\)')\.

```csharp
public record VwapResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.VwapResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → VwapResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[VwapResult](VwapResult.md 'TechnicalAnalysis\.Functions\.VwapResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [VwapResult\(RetCode, int, int, double\[\]\)](VwapResult.VwapResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.VwapResult\.VwapResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](VwapResult.Real.md 'TechnicalAnalysis\.Functions\.VwapResult\.Real') | Volume weighted average price, cumulative from the first bar of the range\. |
