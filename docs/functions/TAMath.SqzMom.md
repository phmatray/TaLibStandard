#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.SqzMom Method

| Overloads | |
| :--- | :--- |
| [SqzMom\(double\[\], double\[\], double\[\], int, double, int, double, double, double\)](TAMath.SqzMom.md#TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.SqzMom\(double\[\], double\[\], double\[\], int, double, int, double, double, double\)') | John Carter's TTM Squeeze, in the form LazyBear published on TradingView in 2014\. Volatility compression is read by comparing the Bollinger Bands against a Keltner Channel: when the bands sit inside the channel the market is coiled, and when they push outside it the coil has released\. LazyBear replaced Carter's simple momentum with a linear regression of the close against a Donchian/SMA anchor, which is the histogram that StockCharts, ta4j and trading\-signals compute, and pandas\-ta with `lazybear=True`\. "Squeeze Pro" tests the bands against three Keltner widths instead of one, so compression becomes a level rather than a boolean\. `Squeeze` carries that level: 3, 2 and 1 for the narrow, normal and wide channels, \-1 once the bands are outside the wide channel, and 0 in between\. The classic squeeze\-on flag is `Squeeze >= 2`, and with `wide == normal` the three states are exactly LazyBear's on / off / none\. |
| [SqzMom\(int, int, double\[\], double\[\], double\[\], int, double, int, double, double, double\)](TAMath.SqzMom.md#TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.SqzMom\(int, int, double\[\], double\[\], double\[\], int, double, int, double, double, double\)') | John Carter's TTM Squeeze, in the form LazyBear published on TradingView in 2014\. Volatility compression is read by comparing the Bollinger Bands against a Keltner Channel: when the bands sit inside the channel the market is coiled, and when they push outside it the coil has released\. LazyBear replaced Carter's simple momentum with a linear regression of the close against a Donchian/SMA anchor, which is the histogram that StockCharts, ta4j and trading\-signals compute, and pandas\-ta with `lazybear=True`\. "Squeeze Pro" tests the bands against three Keltner widths instead of one, so compression becomes a level rather than a boolean\. `Squeeze` carries that level: 3, 2 and 1 for the narrow, normal and wide channels, \-1 once the bands are outside the wide channel, and 0 in between\. The classic squeeze\-on flag is `Squeeze >= 2`, and with `wide == normal` the three states are exactly LazyBear's on / off / none\. |
| [SqzMom\(int, int, float\[\], float\[\], float\[\], int, double, int, double, double, double\)](TAMath.SqzMom.md#TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.SqzMom\(int, int, float\[\], float\[\], float\[\], int, double, int, double, double, double\)') | John Carter's TTM Squeeze, in the form LazyBear published on TradingView in 2014\. Volatility compression is read by comparing the Bollinger Bands against a Keltner Channel: when the bands sit inside the channel the market is coiled, and when they push outside it the coil has released\. LazyBear replaced Carter's simple momentum with a linear regression of the close against a Donchian/SMA anchor, which is the histogram that StockCharts, ta4j and trading\-signals compute, and pandas\-ta with `lazybear=True`\. "Squeeze Pro" tests the bands against three Keltner widths instead of one, so compression becomes a level rather than a boolean\. `Squeeze` carries that level: 3, 2 and 1 for the narrow, normal and wide channels, \-1 once the bands are outside the wide channel, and 0 in between\. The classic squeeze\-on flag is `Squeeze >= 2`, and with `wide == normal` the three states are exactly LazyBear's on / off / none\. |

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double)'></a>

## TAMath\.SqzMom\(double\[\], double\[\], double\[\], int, double, int, double, double, double\) Method

John Carter's TTM Squeeze, in the form LazyBear published on TradingView in 2014\. Volatility compression is read by comparing the Bollinger Bands against a Keltner Channel: when the bands sit inside the channel the market is coiled, and when they push outside it the coil has released\. LazyBear replaced Carter's simple momentum with a linear regression of the close against a Donchian/SMA anchor, which is the histogram that StockCharts, ta4j and trading\-signals compute, and pandas\-ta with `lazybear=True`\. "Squeeze Pro" tests the bands against three Keltner widths instead of one, so compression becomes a level rather than a boolean\. `Squeeze` carries that level: 3, 2 and 1 for the narrow, normal and wide channels, \-1 once the bands are outside the wide channel, and 0 in between\. The classic squeeze\-on flag is `Squeeze >= 2`, and with `wide == normal` the three states are exactly LazyBear's on / off / none\.

```csharp
public static TechnicalAnalysis.Functions.SqzMomResult SqzMom(double[] high, double[] low, double[] close, int bbPeriod=20, double nbDev=2.0, int kcPeriod=20, double factorWide=2.0, double factorNormal=1.5, double factorNarrow=1.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Closing price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).bbPeriod'></a>

`bbPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Bollinger Band window \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Number of standard deviations the Bollinger Bands are placed at \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).kcPeriod'></a>

`kcPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Keltner Channel, the true\-range mean and the regression \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).factorWide'></a>

`factorWide` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width, in true\-range means, of the widest channel \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).factorNormal'></a>

`factorNormal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the classic channel \(default 1\.5; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(double[],double[],double[],int,double,int,double,double,double).factorNarrow'></a>

`factorNarrow` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the tightest channel \(default 1; minimum 0\)\.

#### Returns
[SqzMomResult](SqzMomResult.md 'TechnicalAnalysis\.Functions\.SqzMomResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double)'></a>

## TAMath\.SqzMom\(int, int, double\[\], double\[\], double\[\], int, double, int, double, double, double\) Method

John Carter's TTM Squeeze, in the form LazyBear published on TradingView in 2014\. Volatility compression is read by comparing the Bollinger Bands against a Keltner Channel: when the bands sit inside the channel the market is coiled, and when they push outside it the coil has released\. LazyBear replaced Carter's simple momentum with a linear regression of the close against a Donchian/SMA anchor, which is the histogram that StockCharts, ta4j and trading\-signals compute, and pandas\-ta with `lazybear=True`\. "Squeeze Pro" tests the bands against three Keltner widths instead of one, so compression becomes a level rather than a boolean\. `Squeeze` carries that level: 3, 2 and 1 for the narrow, normal and wide channels, \-1 once the bands are outside the wide channel, and 0 in between\. The classic squeeze\-on flag is `Squeeze >= 2`, and with `wide == normal` the three states are exactly LazyBear's on / off / none\.

```csharp
public static TechnicalAnalysis.Functions.SqzMomResult SqzMom(int startIdx, int endIdx, double[] high, double[] low, double[] close, int bbPeriod=20, double nbDev=2.0, int kcPeriod=20, double factorWide=2.0, double factorNormal=1.5, double factorNarrow=1.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Closing price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).bbPeriod'></a>

`bbPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Bollinger Band window \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Number of standard deviations the Bollinger Bands are placed at \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).kcPeriod'></a>

`kcPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Keltner Channel, the true\-range mean and the regression \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).factorWide'></a>

`factorWide` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width, in true\-range means, of the widest channel \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).factorNormal'></a>

`factorNormal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the classic channel \(default 1\.5; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double).factorNarrow'></a>

`factorNarrow` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the tightest channel \(default 1; minimum 0\)\.

#### Returns
[SqzMomResult](SqzMomResult.md 'TechnicalAnalysis\.Functions\.SqzMomResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double)'></a>

## TAMath\.SqzMom\(int, int, float\[\], float\[\], float\[\], int, double, int, double, double, double\) Method

John Carter's TTM Squeeze, in the form LazyBear published on TradingView in 2014\. Volatility compression is read by comparing the Bollinger Bands against a Keltner Channel: when the bands sit inside the channel the market is coiled, and when they push outside it the coil has released\. LazyBear replaced Carter's simple momentum with a linear regression of the close against a Donchian/SMA anchor, which is the histogram that StockCharts, ta4j and trading\-signals compute, and pandas\-ta with `lazybear=True`\. "Squeeze Pro" tests the bands against three Keltner widths instead of one, so compression becomes a level rather than a boolean\. `Squeeze` carries that level: 3, 2 and 1 for the narrow, normal and wide channels, \-1 once the bands are outside the wide channel, and 0 in between\. The classic squeeze\-on flag is `Squeeze >= 2`, and with `wide == normal` the three states are exactly LazyBear's on / off / none\.

```csharp
public static TechnicalAnalysis.Functions.SqzMomResult SqzMom(int startIdx, int endIdx, float[] high, float[] low, float[] close, int bbPeriod=20, double nbDev=2.0, int kcPeriod=20, double factorWide=2.0, double factorNormal=1.5, double factorNarrow=1.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Closing price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).bbPeriod'></a>

`bbPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Bollinger Band window \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Number of standard deviations the Bollinger Bands are placed at \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).kcPeriod'></a>

`kcPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the Keltner Channel, the true\-range mean and the regression \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).factorWide'></a>

`factorWide` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width, in true\-range means, of the widest channel \(default 2; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).factorNormal'></a>

`factorNormal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the classic channel \(default 1\.5; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,float[],float[],float[],int,double,int,double,double,double).factorNarrow'></a>

`factorNarrow` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Keltner width of the tightest channel \(default 1; minimum 0\)\.

#### Returns
[SqzMomResult](SqzMomResult.md 'TechnicalAnalysis\.Functions\.SqzMomResult')  
The values, from the bar `BegIdx`\.