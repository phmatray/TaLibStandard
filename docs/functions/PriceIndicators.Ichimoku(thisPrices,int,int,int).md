#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Ichimoku\(this Prices, int, int, int\) Method

Ichimoku Kinko Hyo, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ichimoku\.

```csharp
public static (double[] TenkanSen,double[] KijunSen,double[] SenkouSpanA,double[] SenkouSpanB) Ichimoku(this TechnicalAnalysis.Common.Prices prices, int tenkanPeriod=9, int kijunPeriod=26, int senkouBPeriod=52);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ichimoku(thisTechnicalAnalysis.Common.Prices,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ichimoku(thisTechnicalAnalysis.Common.Prices,int,int,int).tenkanPeriod'></a>

`tenkanPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the conversion line \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ichimoku(thisTechnicalAnalysis.Common.Prices,int,int,int).kijunPeriod'></a>

`kijunPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the base line, and the forward shift of the two spans \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Ichimoku(thisTechnicalAnalysis.Common.Prices,int,int,int).senkouBPeriod'></a>

`senkouBPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second leading span \(default 52; range 2\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.