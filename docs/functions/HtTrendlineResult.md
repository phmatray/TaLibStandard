#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## HtTrendlineResult Class

Represents the result of the Hilbert Transform \- Instantaneous Trendline \(HT\_TRENDLINE\) calculation\.
This indicator creates a smooth trendline by removing the dominant cycle component from price data,
effectively filtering out short\-term fluctuations to reveal the underlying trend\.

```csharp
public record HtTrendlineResult : TechnicalAnalysis.Common.SingleOutputResult, System.IEquatable<TechnicalAnalysis.Functions.HtTrendlineResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → [TechnicalAnalysis\.Common\.SingleOutputResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.singleoutputresult 'TechnicalAnalysis\.Common\.SingleOutputResult') → HtTrendlineResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[HtTrendlineResult](HtTrendlineResult.md 'TechnicalAnalysis\.Functions\.HtTrendlineResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

### Remarks
The [TechnicalAnalysis\.Common\.SingleOutputResult\.Real](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.singleoutputresult.real 'TechnicalAnalysis\.Common\.SingleOutputResult\.Real') array holds the instantaneous trendline values\.
These values represent a smoothed version of the price with dominant cycles filtered out,
providing a clear view of the underlying trend direction and strength\.

| Constructors | |
| :--- | :--- |
| [HtTrendlineResult\(RetCode, int, int, double\[\]\)](HtTrendlineResult.HtTrendlineResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.HtTrendlineResult\.HtTrendlineResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Initializes a new instance of the [HtTrendlineResult](HtTrendlineResult.md 'TechnicalAnalysis\.Functions\.HtTrendlineResult') class\. |
