#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ha Method

| Overloads | |
| :--- | :--- |
| [Ha\(double\[\], double\[\], double\[\], double\[\]\)](TAMath.Ha.md#TechnicalAnalysis.Functions.TAMath.Ha(double[],double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ha\(double\[\], double\[\], double\[\], double\[\]\)') | Heikin\-Ashi candles: an OHLC\-to\-OHLC transform that replaces each bar with a smoothed synthetic candle\. The synthetic close is the bar's four\-price average, the synthetic open is the midpoint of the previous synthetic candle's own open and close, and the synthetic high and low extend the raw extremes far enough to contain that pair\. Read the result as a trend filter rather than as price: consecutive candles of one colour run longer than on the raw chart, small counter\-trend bars are absorbed, and a candle with no shadow on the trend side is the usual continuation cue\. The cost is that the synthetic open and close are not tradeable prices and gaps disappear entirely, so orders must still be placed against the raw series\. `HA` is recursive: every candle carries the previous one, so the first candle of a request is seeded from its own bar and its influence halves on each bar that follows\. |
| [Ha\(int, int, double\[\], double\[\], double\[\], double\[\]\)](TAMath.Ha.md#TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ha\(int, int, double\[\], double\[\], double\[\], double\[\]\)') | Heikin\-Ashi candles: an OHLC\-to\-OHLC transform that replaces each bar with a smoothed synthetic candle\. The synthetic close is the bar's four\-price average, the synthetic open is the midpoint of the previous synthetic candle's own open and close, and the synthetic high and low extend the raw extremes far enough to contain that pair\. Read the result as a trend filter rather than as price: consecutive candles of one colour run longer than on the raw chart, small counter\-trend bars are absorbed, and a candle with no shadow on the trend side is the usual continuation cue\. The cost is that the synthetic open and close are not tradeable prices and gaps disappear entirely, so orders must still be placed against the raw series\. `HA` is recursive: every candle carries the previous one, so the first candle of a request is seeded from its own bar and its influence halves on each bar that follows\. |
| [Ha\(int, int, float\[\], float\[\], float\[\], float\[\]\)](TAMath.Ha.md#TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ha\(int, int, float\[\], float\[\], float\[\], float\[\]\)') | Heikin\-Ashi candles: an OHLC\-to\-OHLC transform that replaces each bar with a smoothed synthetic candle\. The synthetic close is the bar's four\-price average, the synthetic open is the midpoint of the previous synthetic candle's own open and close, and the synthetic high and low extend the raw extremes far enough to contain that pair\. Read the result as a trend filter rather than as price: consecutive candles of one colour run longer than on the raw chart, small counter\-trend bars are absorbed, and a candle with no shadow on the trend side is the usual continuation cue\. The cost is that the synthetic open and close are not tradeable prices and gaps disappear entirely, so orders must still be placed against the raw series\. `HA` is recursive: every candle carries the previous one, so the first candle of a request is seeded from its own bar and its influence halves on each bar that follows\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ha(double[],double[],double[],double[])'></a>

## TAMath\.Ha\(double\[\], double\[\], double\[\], double\[\]\) Method

Heikin\-Ashi candles: an OHLC\-to\-OHLC transform that replaces each bar with a smoothed synthetic candle\. The synthetic close is the bar's four\-price average, the synthetic open is the midpoint of the previous synthetic candle's own open and close, and the synthetic high and low extend the raw extremes far enough to contain that pair\. Read the result as a trend filter rather than as price: consecutive candles of one colour run longer than on the raw chart, small counter\-trend bars are absorbed, and a candle with no shadow on the trend side is the usual continuation cue\. The cost is that the synthetic open and close are not tradeable prices and gaps disappear entirely, so orders must still be placed against the raw series\. `HA` is recursive: every candle carries the previous one, so the first candle of a request is seeded from its own bar and its influence halves on each bar that follows\.

```csharp
public static TechnicalAnalysis.Functions.HaResult Ha(double[] open, double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ha(double[],double[],double[],double[]).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(double[],double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(double[],double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(double[],double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[HaResult](HaResult.md 'TechnicalAnalysis\.Functions\.HaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[])'></a>

## TAMath\.Ha\(int, int, double\[\], double\[\], double\[\], double\[\]\) Method

Heikin\-Ashi candles: an OHLC\-to\-OHLC transform that replaces each bar with a smoothed synthetic candle\. The synthetic close is the bar's four\-price average, the synthetic open is the midpoint of the previous synthetic candle's own open and close, and the synthetic high and low extend the raw extremes far enough to contain that pair\. Read the result as a trend filter rather than as price: consecutive candles of one colour run longer than on the raw chart, small counter\-trend bars are absorbed, and a candle with no shadow on the trend side is the usual continuation cue\. The cost is that the synthetic open and close are not tradeable prices and gaps disappear entirely, so orders must still be placed against the raw series\. `HA` is recursive: every candle carries the previous one, so the first candle of a request is seeded from its own bar and its influence halves on each bar that follows\.

```csharp
public static TechnicalAnalysis.Functions.HaResult Ha(int startIdx, int endIdx, double[] open, double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,double[],double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[HaResult](HaResult.md 'TechnicalAnalysis\.Functions\.HaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[])'></a>

## TAMath\.Ha\(int, int, float\[\], float\[\], float\[\], float\[\]\) Method

Heikin\-Ashi candles: an OHLC\-to\-OHLC transform that replaces each bar with a smoothed synthetic candle\. The synthetic close is the bar's four\-price average, the synthetic open is the midpoint of the previous synthetic candle's own open and close, and the synthetic high and low extend the raw extremes far enough to contain that pair\. Read the result as a trend filter rather than as price: consecutive candles of one colour run longer than on the raw chart, small counter\-trend bars are absorbed, and a candle with no shadow on the trend side is the usual continuation cue\. The cost is that the synthetic open and close are not tradeable prices and gaps disappear entirely, so orders must still be placed against the raw series\. `HA` is recursive: every candle carries the previous one, so the first candle of a request is seeded from its own bar and its influence halves on each bar that follows\.

```csharp
public static TechnicalAnalysis.Functions.HaResult Ha(int startIdx, int endIdx, float[] open, float[] high, float[] low, float[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]).open'></a>

`open` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ha(int,int,float[],float[],float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[HaResult](HaResult.md 'TechnicalAnalysis\.Functions\.HaResult')  
The values, from the bar `BegIdx`\.