#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## IchimokuResult Class

The result of [Ichimoku\(int, int, double\[\], double\[\], int, int, int\)](TAMath.Ichimoku.md#TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ichimoku\(int, int, double\[\], double\[\], int, int, int\)')\.

```csharp
public record IchimokuResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.IchimokuResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → IchimokuResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[IchimokuResult](IchimokuResult.md 'TechnicalAnalysis\.Functions\.IchimokuResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [IchimokuResult\(RetCode, int, int, double\[\], double\[\], double\[\], double\[\]\)](IchimokuResult.IchimokuResult(RetCode,int,int,double[],double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.IchimokuResult\.IchimokuResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [KijunSen](IchimokuResult.KijunSen.md 'TechnicalAnalysis\.Functions\.IchimokuResult\.KijunSen') | Base line\. |
| [SenkouSpanA](IchimokuResult.SenkouSpanA.md 'TechnicalAnalysis\.Functions\.IchimokuResult\.SenkouSpanA') | First leading span, drawn ahead by the base period\. |
| [SenkouSpanB](IchimokuResult.SenkouSpanB.md 'TechnicalAnalysis\.Functions\.IchimokuResult\.SenkouSpanB') | Second leading span, drawn ahead by the base period\. |
| [TenkanSen](IchimokuResult.TenkanSen.md 'TechnicalAnalysis\.Functions\.IchimokuResult\.TenkanSen') | Conversion line\. |
