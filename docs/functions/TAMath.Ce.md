#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ce Method

| Overloads | |
| :--- | :--- |
| [Ce\(double\[\], double\[\], double\[\], int, double\)](TAMath.Ce.md#TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Ce\(double\[\], double\[\], double\[\], int, double\)') | Le Beau's Chandelier Exit, a two\-line volatility stop\. The highest high of the window is offset down, and the lowest low up, by a multiple of the Average True Range, so each line hangs from the recent extreme at a distance that widens as the true range grows\. The long line is the exit for a long position and hangs below the recent highs; the short line is the mirror for a short position, above the recent lows\. |
| [Ce\(int, int, double\[\], double\[\], double\[\], int, double\)](TAMath.Ce.md#TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Ce\(int, int, double\[\], double\[\], double\[\], int, double\)') | Le Beau's Chandelier Exit, a two\-line volatility stop\. The highest high of the window is offset down, and the lowest low up, by a multiple of the Average True Range, so each line hangs from the recent extreme at a distance that widens as the true range grows\. The long line is the exit for a long position and hangs below the recent highs; the short line is the mirror for a short position, above the recent lows\. |
| [Ce\(int, int, float\[\], float\[\], float\[\], int, double\)](TAMath.Ce.md#TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Ce\(int, int, float\[\], float\[\], float\[\], int, double\)') | Le Beau's Chandelier Exit, a two\-line volatility stop\. The highest high of the window is offset down, and the lowest low up, by a multiple of the Average True Range, so each line hangs from the recent extreme at a distance that widens as the true range grows\. The long line is the exit for a long position and hangs below the recent highs; the short line is the mirror for a short position, above the recent lows\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double)'></a>

## TAMath\.Ce\(double\[\], double\[\], double\[\], int, double\) Method

Le Beau's Chandelier Exit, a two\-line volatility stop\. The highest high of the window is offset down, and the lowest low up, by a multiple of the Average True Range, so each line hangs from the recent extreme at a distance that widens as the true range grows\. The long line is the exit for a long position and hangs below the recent highs; the short line is the mirror for a short position, above the recent lows\.

```csharp
public static TechnicalAnalysis.Functions.CeResult Ce(double[] high, double[] low, double[] close, int timePeriod=22, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 22; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(double[],double[],double[],int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the lines \(default 3; minimum 0\)\.

#### Returns
[CeResult](CeResult.md 'TechnicalAnalysis\.Functions\.CeResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double)'></a>

## TAMath\.Ce\(int, int, double\[\], double\[\], double\[\], int, double\) Method

Le Beau's Chandelier Exit, a two\-line volatility stop\. The highest high of the window is offset down, and the lowest low up, by a multiple of the Average True Range, so each line hangs from the recent extreme at a distance that widens as the true range grows\. The long line is the exit for a long position and hangs below the recent highs; the short line is the mirror for a short position, above the recent lows\.

```csharp
public static TechnicalAnalysis.Functions.CeResult Ce(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=22, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 22; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,double[],double[],double[],int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the lines \(default 3; minimum 0\)\.

#### Returns
[CeResult](CeResult.md 'TechnicalAnalysis\.Functions\.CeResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double)'></a>

## TAMath\.Ce\(int, int, float\[\], float\[\], float\[\], int, double\) Method

Le Beau's Chandelier Exit, a two\-line volatility stop\. The highest high of the window is offset down, and the lowest low up, by a multiple of the Average True Range, so each line hangs from the recent extreme at a distance that widens as the true range grows\. The long line is the exit for a long position and hangs below the recent highs; the short line is the mirror for a short position, above the recent lows\.

```csharp
public static TechnicalAnalysis.Functions.CeResult Ce(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=22, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 22; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ce(int,int,float[],float[],float[],int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the lines \(default 3; minimum 0\)\.

#### Returns
[CeResult](CeResult.md 'TechnicalAnalysis\.Functions\.CeResult')  
The values, from the bar `BegIdx`\.