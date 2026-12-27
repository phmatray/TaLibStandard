#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.SqzMom\(this Prices, int, double, int, double, double, double\) Method

TTM Squeeze Momentum, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SqzMom\.

```csharp
public static (double[] Momentum,int[] Squeeze) SqzMom(this TechnicalAnalysis.Common.Prices prices, int bbPeriod=20, double nbDev=2.0, int kcPeriod=20, double factorWide=2.0, double factorNormal=1.5, double factorNarrow=1.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).bbPeriod'></a>

`bbPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Bollinger Band window \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Number of standard deviations the Bollinger Bands are placed at \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).kcPeriod'></a>

`kcPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Keltner Channel, the true\-range mean and the regression \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).factorWide'></a>

`factorWide` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width, in true\-range means, of the widest channel \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).factorNormal'></a>

`factorNormal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the classic channel \(default 1\.5; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.SqzMom(thisTechnicalAnalysis.Common.Prices,int,double,int,double,double,double).factorNarrow'></a>

`factorNarrow` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the tightest channel \(default 1; minimum 0\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.