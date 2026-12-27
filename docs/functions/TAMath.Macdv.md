#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Macdv Method

| Overloads | |
| :--- | :--- |
| [Macdv\(double\[\], double\[\], double\[\], int, int, int\)](TAMath.Macdv.md#TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Macdv\(double\[\], double\[\], double\[\], int, int, int\)') | MACD\-V, Alex Spiroglou's volatility\-normalised MACD: the spread of a fast and a slow EMA of the close over the Average True Range, times 100\. Like MACD it comes with an EMA\-smoothed signal line and their histogram\. Dividing by the ATR expresses momentum in units of the instrument's own volatility, so one reading means the same thing across instruments, timeframes and volatility regimes, where the raw MACD spread does not\. Spiroglou reads the line in ranges: beyond 150 or \-150 is an overextended move, between \-50 and 50 a ranging market, and the bands in between a trend\. |
| [Macdv\(int, int, double\[\], double\[\], double\[\], int, int, int\)](TAMath.Macdv.md#TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Macdv\(int, int, double\[\], double\[\], double\[\], int, int, int\)') | MACD\-V, Alex Spiroglou's volatility\-normalised MACD: the spread of a fast and a slow EMA of the close over the Average True Range, times 100\. Like MACD it comes with an EMA\-smoothed signal line and their histogram\. Dividing by the ATR expresses momentum in units of the instrument's own volatility, so one reading means the same thing across instruments, timeframes and volatility regimes, where the raw MACD spread does not\. Spiroglou reads the line in ranges: beyond 150 or \-150 is an overextended move, between \-50 and 50 a ranging market, and the bands in between a trend\. |
| [Macdv\(int, int, float\[\], float\[\], float\[\], int, int, int\)](TAMath.Macdv.md#TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Macdv\(int, int, float\[\], float\[\], float\[\], int, int, int\)') | MACD\-V, Alex Spiroglou's volatility\-normalised MACD: the spread of a fast and a slow EMA of the close over the Average True Range, times 100\. Like MACD it comes with an EMA\-smoothed signal line and their histogram\. Dividing by the ATR expresses momentum in units of the instrument's own volatility, so one reading means the same thing across instruments, timeframes and volatility regimes, where the raw MACD spread does not\. Spiroglou reads the line in ranges: beyond 150 or \-150 is an overextended move, between \-50 and 50 a ranging market, and the bands in between a trend\. |

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int)'></a>

## TAMath\.Macdv\(double\[\], double\[\], double\[\], int, int, int\) Method

MACD\-V, Alex Spiroglou's volatility\-normalised MACD: the spread of a fast and a slow EMA of the close over the Average True Range, times 100\. Like MACD it comes with an EMA\-smoothed signal line and their histogram\. Dividing by the ATR expresses momentum in units of the instrument's own volatility, so one reading means the same thing across instruments, timeframes and volatility regimes, where the raw MACD spread does not\. Spiroglou reads the line in ranges: beyond 150 or \-150 is an overextended move, between \-50 and 50 a ranging market, and the bands in between a trend\.

```csharp
public static TechnicalAnalysis.Functions.MacdvResult Macdv(double[] high, double[] low, double[] close, int fastPeriod=12, int slowPeriod=26, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 12; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA and of the Average True Range \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(double[],double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[MacdvResult](MacdvResult.md 'TechnicalAnalysis\.Functions\.MacdvResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int)'></a>

## TAMath\.Macdv\(int, int, double\[\], double\[\], double\[\], int, int, int\) Method

MACD\-V, Alex Spiroglou's volatility\-normalised MACD: the spread of a fast and a slow EMA of the close over the Average True Range, times 100\. Like MACD it comes with an EMA\-smoothed signal line and their histogram\. Dividing by the ATR expresses momentum in units of the instrument's own volatility, so one reading means the same thing across instruments, timeframes and volatility regimes, where the raw MACD spread does not\. Spiroglou reads the line in ranges: beyond 150 or \-150 is an overextended move, between \-50 and 50 a ranging market, and the bands in between a trend\.

```csharp
public static TechnicalAnalysis.Functions.MacdvResult Macdv(int startIdx, int endIdx, double[] high, double[] low, double[] close, int fastPeriod=12, int slowPeriod=26, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 12; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA and of the Average True Range \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,double[],double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[MacdvResult](MacdvResult.md 'TechnicalAnalysis\.Functions\.MacdvResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int)'></a>

## TAMath\.Macdv\(int, int, float\[\], float\[\], float\[\], int, int, int\) Method

MACD\-V, Alex Spiroglou's volatility\-normalised MACD: the spread of a fast and a slow EMA of the close over the Average True Range, times 100\. Like MACD it comes with an EMA\-smoothed signal line and their histogram\. Dividing by the ATR expresses momentum in units of the instrument's own volatility, so one reading means the same thing across instruments, timeframes and volatility regimes, where the raw MACD spread does not\. Spiroglou reads the line in ranges: beyond 150 or \-150 is an overextended move, between \-50 and 50 a ranging market, and the bands in between a trend\.

```csharp
public static TechnicalAnalysis.Functions.MacdvResult Macdv(int startIdx, int endIdx, float[] high, float[] low, float[] close, int fastPeriod=12, int slowPeriod=26, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 12; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA and of the Average True Range \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Macdv(int,int,float[],float[],float[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the signal line \(default 9; range 1\.\.100000\)\.

#### Returns
[MacdvResult](MacdvResult.md 'TechnicalAnalysis\.Functions\.MacdvResult')  
The values, from the bar `BegIdx`\.