#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## MarketFiResult Class

The result of [MarketFi\(int, int, double\[\], double\[\], double\[\]\)](TAMath.MarketFi.md#TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.MarketFi\(int, int, double\[\], double\[\], double\[\]\)')\.

```csharp
public record MarketFiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.MarketFiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → MarketFiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[MarketFiResult](MarketFiResult.md 'TechnicalAnalysis\.Functions\.MarketFiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [MarketFiResult\(RetCode, int, int, double\[\]\)](MarketFiResult.MarketFiResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.MarketFiResult\.MarketFiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](MarketFiResult.Real.md 'TechnicalAnalysis\.Functions\.MarketFiResult\.Real') | Range travelled per unit of volume, per bar\. |
