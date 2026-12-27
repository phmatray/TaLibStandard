#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.SwakBp\(this Prices, int, double\) Method

Swiss Army Knife: Band\-Pass, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SwakBp\.

```csharp
public static double[] SwakBp(this TechnicalAnalysis.Common.Prices prices, int timePeriod=20, double delta=0.1);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.SwakBp(thisTechnicalAnalysis.Common.Prices,int,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SwakBp(thisTechnicalAnalysis.Common.Prices,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Centre period of the band; the filter passes this one untouched \(default 20; range 5\.\.2000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SwakBp(thisTechnicalAnalysis.Common.Prices,int,double).delta'></a>

`delta` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Half\-bandwidth as a fraction of the centre period; smaller is a narrower band and a longer settling transient \(default 0\.1; range 0\.05\.\.0\.5\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.