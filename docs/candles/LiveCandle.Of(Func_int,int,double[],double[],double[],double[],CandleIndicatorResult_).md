#### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md 'Atypical\.TechnicalAnalysis\.Candles')
### [TechnicalAnalysis\.Candles](Atypical.TechnicalAnalysis.Candles.md#TechnicalAnalysis.Candles 'TechnicalAnalysis\.Candles').[LiveCandle](LiveCandle.md 'TechnicalAnalysis\.Candles\.LiveCandle')

## LiveCandle\.Of\(Func\<int,int,double\[\],double\[\],double\[\],double\[\],CandleIndicatorResult\>\) Method

Follows a pattern bar after bar\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,int> Of(System.Func<int,int,double[],double[],double[],double[],TechnicalAnalysis.Common.CandleIndicatorResult> pattern);
```
#### Parameters

<a name='TechnicalAnalysis.Candles.LiveCandle.Of(System.Func_int,int,double[],double[],double[],double[],TechnicalAnalysis.Common.CandleIndicatorResult_).pattern'></a>

`pattern` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')[TechnicalAnalysis\.Common\.CandleIndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.candleindicatorresult 'TechnicalAnalysis\.Common\.CandleIndicatorResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-7 'System\.Func\`7')

A function of [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle'), such as `TACandle.CdlHammer`\. For another penetration than the default, give
a lambda that passes it\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The pattern, before its first bar\. Its value is that of [TACandle](TACandle.md 'TechnicalAnalysis\.Candles\.TACandle'), and 0 until there are enough bars\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The function gives no value, even for a long series\.

### Remarks
The function reads the last bars again for each new one, as many as its lookback\. The candle settings must not change
afterwards: create the pattern again if they do\.