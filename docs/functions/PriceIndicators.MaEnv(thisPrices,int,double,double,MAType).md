#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.MaEnv\(this Prices, int, double, double, MAType\) Method

Moving Average Envelope, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MaEnv\.

```csharp
public static (double[] RealUpperBand,double[] RealMiddleBand,double[] RealLowerBand) MaEnv(this TechnicalAnalysis.Common.Prices prices, int timePeriod=20, double percentUp=10.0, double percentDn=10.0, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Sma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.MaEnv(thisTechnicalAnalysis.Common.Prices,int,double,double,TechnicalAnalysis.Common.MAType).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.MaEnv(thisTechnicalAnalysis.Common.Prices,int,double,double,TechnicalAnalysis.Common.MAType).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Periods of the moving average \(default 20; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.MaEnv(thisTechnicalAnalysis.Common.Prices,int,double,double,TechnicalAnalysis.Common.MAType).percentUp'></a>

`percentUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average added to form the upper band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.MaEnv(thisTechnicalAnalysis.Common.Prices,int,double,double,TechnicalAnalysis.Common.MAType).percentDn'></a>

`percentDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percent of the moving average subtracted to form the lower band \(default 10\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.MaEnv(thisTechnicalAnalysis.Common.Prices,int,double,double,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving\-average type for the middle band \(default 0 = SMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.