#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Kdj Method

| Overloads | |
| :--- | :--- |
| [Kdj\(double\[\], double\[\], double\[\], int, int, MAType, int, MAType\)](TAMath.Kdj.md#TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Kdj\(double\[\], double\[\], double\[\], int, int, TechnicalAnalysis\.Common\.MAType, int, TechnicalAnalysis\.Common\.MAType\)') | The stochastic oscillator as it is drawn on Chinese\-market platforms: the Slow\-%K and Slow\-%D lines plus a third line J that amplifies the gap between them\. K and D are read like any stochastic — above 80 overbought, below 20 oversold, a K/D crossing signalling a momentum shift — while J is a divergence gauge whose excursions outside the 0\-100 band mark the strongest moves\. Both smoothing stages default to Wilder's moving average, which is the smoother the original formula language specifies; selecting a simple moving average for both reproduces the classic Slow Stochastic with a J line attached\. |
| [Kdj\(int, int, double\[\], double\[\], double\[\], int, int, MAType, int, MAType\)](TAMath.Kdj.md#TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Kdj\(int, int, double\[\], double\[\], double\[\], int, int, TechnicalAnalysis\.Common\.MAType, int, TechnicalAnalysis\.Common\.MAType\)') | The stochastic oscillator as it is drawn on Chinese\-market platforms: the Slow\-%K and Slow\-%D lines plus a third line J that amplifies the gap between them\. K and D are read like any stochastic — above 80 overbought, below 20 oversold, a K/D crossing signalling a momentum shift — while J is a divergence gauge whose excursions outside the 0\-100 band mark the strongest moves\. Both smoothing stages default to Wilder's moving average, which is the smoother the original formula language specifies; selecting a simple moving average for both reproduces the classic Slow Stochastic with a J line attached\. |
| [Kdj\(int, int, float\[\], float\[\], float\[\], int, int, MAType, int, MAType\)](TAMath.Kdj.md#TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Kdj\(int, int, float\[\], float\[\], float\[\], int, int, TechnicalAnalysis\.Common\.MAType, int, TechnicalAnalysis\.Common\.MAType\)') | The stochastic oscillator as it is drawn on Chinese\-market platforms: the Slow\-%K and Slow\-%D lines plus a third line J that amplifies the gap between them\. K and D are read like any stochastic — above 80 overbought, below 20 oversold, a K/D crossing signalling a momentum shift — while J is a divergence gauge whose excursions outside the 0\-100 band mark the strongest moves\. Both smoothing stages default to Wilder's moving average, which is the smoother the original formula language specifies; selecting a simple moving average for both reproduces the classic Slow Stochastic with a J line attached\. |

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.Kdj\(double\[\], double\[\], double\[\], int, int, MAType, int, MAType\) Method

The stochastic oscillator as it is drawn on Chinese\-market platforms: the Slow\-%K and Slow\-%D lines plus a third line J that amplifies the gap between them\. K and D are read like any stochastic — above 80 overbought, below 20 oversold, a K/D crossing signalling a momentum shift — while J is a divergence gauge whose excursions outside the 0\-100 band mark the strongest moves\. Both smoothing stages default to Wilder's moving average, which is the smoother the original formula language specifies; selecting a simple moving average for both reproduces the classic Slow Stochastic with a J line attached\.

```csharp
public static TechnicalAnalysis.Functions.KdjResult Kdj(double[] high, double[] low, double[] close, int fastKPeriod=9, int slowKPeriod=3, TechnicalAnalysis.Common.MAType slowKMAType=TechnicalAnalysis.Common.MAType.Rma, int slowDPeriod=3, TechnicalAnalysis.Common.MAType slowDMAType=TechnicalAnalysis.Common.MAType.Rma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Lookback window for the raw stochastic high\-low range \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKPeriod'></a>

`slowKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period turning the raw stochastic into K \(default 3; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKMAType'></a>

`slowKMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type used to smooth into K \(default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDPeriod'></a>

`slowDPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the D signal line \(default 3; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDMAType'></a>

`slowDMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type used for the D line \(default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[KdjResult](KdjResult.md 'TechnicalAnalysis\.Functions\.KdjResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.Kdj\(int, int, double\[\], double\[\], double\[\], int, int, MAType, int, MAType\) Method

The stochastic oscillator as it is drawn on Chinese\-market platforms: the Slow\-%K and Slow\-%D lines plus a third line J that amplifies the gap between them\. K and D are read like any stochastic — above 80 overbought, below 20 oversold, a K/D crossing signalling a momentum shift — while J is a divergence gauge whose excursions outside the 0\-100 band mark the strongest moves\. Both smoothing stages default to Wilder's moving average, which is the smoother the original formula language specifies; selecting a simple moving average for both reproduces the classic Slow Stochastic with a J line attached\.

```csharp
public static TechnicalAnalysis.Functions.KdjResult Kdj(int startIdx, int endIdx, double[] high, double[] low, double[] close, int fastKPeriod=9, int slowKPeriod=3, TechnicalAnalysis.Common.MAType slowKMAType=TechnicalAnalysis.Common.MAType.Rma, int slowDPeriod=3, TechnicalAnalysis.Common.MAType slowDMAType=TechnicalAnalysis.Common.MAType.Rma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Lookback window for the raw stochastic high\-low range \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKPeriod'></a>

`slowKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period turning the raw stochastic into K \(default 3; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKMAType'></a>

`slowKMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type used to smooth into K \(default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDPeriod'></a>

`slowDPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the D signal line \(default 3; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDMAType'></a>

`slowDMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type used for the D line \(default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[KdjResult](KdjResult.md 'TechnicalAnalysis\.Functions\.KdjResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.Kdj\(int, int, float\[\], float\[\], float\[\], int, int, MAType, int, MAType\) Method

The stochastic oscillator as it is drawn on Chinese\-market platforms: the Slow\-%K and Slow\-%D lines plus a third line J that amplifies the gap between them\. K and D are read like any stochastic — above 80 overbought, below 20 oversold, a K/D crossing signalling a momentum shift — while J is a divergence gauge whose excursions outside the 0\-100 band mark the strongest moves\. Both smoothing stages default to Wilder's moving average, which is the smoother the original formula language specifies; selecting a simple moving average for both reproduces the classic Slow Stochastic with a J line attached\.

```csharp
public static TechnicalAnalysis.Functions.KdjResult Kdj(int startIdx, int endIdx, float[] high, float[] low, float[] close, int fastKPeriod=9, int slowKPeriod=3, TechnicalAnalysis.Common.MAType slowKMAType=TechnicalAnalysis.Common.MAType.Rma, int slowDPeriod=3, TechnicalAnalysis.Common.MAType slowDMAType=TechnicalAnalysis.Common.MAType.Rma);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Lookback window for the raw stochastic high\-low range \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKPeriod'></a>

`slowKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period turning the raw stochastic into K \(default 3; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowKMAType'></a>

`slowKMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type used to smooth into K \(default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDPeriod'></a>

`slowDPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the D signal line \(default 3; range 1\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kdj(int,int,float[],float[],float[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType).slowDMAType'></a>

`slowDMAType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

MA type used for the D line \(default 13 = RMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[KdjResult](KdjResult.md 'TechnicalAnalysis\.Functions\.KdjResult')  
The values, from the bar `BegIdx`\.