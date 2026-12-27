#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Pvo\(this Prices, int, int, MAType\) Method

Percentage Volume Oscillator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Pvo\.

```csharp
public static double[] Pvo(this TechnicalAnalysis.Common.Prices prices, int fastPeriod=12, int slowPeriod=26, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Ema);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pvo(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pvo(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast MA \(default 12; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pvo(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow MA \(default 26; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Pvo(thisTechnicalAnalysis.Common.Prices,int,int,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving average type used for both MAs \(default 1 = EMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
One value for each bar\.