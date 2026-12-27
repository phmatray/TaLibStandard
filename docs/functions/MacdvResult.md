#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## MacdvResult Class

The result of [Macdv\(int, int, double\[\], double\[\], double\[\], int, int, int\)](TAMath.Macdv.md#TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Macdv\(int, int, double\[\], double\[\], double\[\], int, int, int\)')\.

```csharp
public record MacdvResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.MacdvResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → MacdvResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[MacdvResult](MacdvResult.md 'TechnicalAnalysis\.Functions\.MacdvResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [MacdvResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](MacdvResult.MacdvResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.MacdvResult\.MacdvResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [MACDV](MacdvResult.MACDV.md 'TechnicalAnalysis\.Functions\.MacdvResult\.MACDV') | Fast EMA minus slow EMA, divided by the Average True Range, times 100\. |
| [MACDVHist](MacdvResult.MACDVHist.md 'TechnicalAnalysis\.Functions\.MacdvResult\.MACDVHist') | MACD\-V minus signal line\. |
| [MACDVSignal](MacdvResult.MACDVSignal.md 'TechnicalAnalysis\.Functions\.MacdvResult\.MACDVSignal') | EMA of the MACD\-V line\. |
