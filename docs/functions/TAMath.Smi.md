#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Smi Method

| Overloads | |
| :--- | :--- |
| [Smi\(double\[\], double\[\], double\[\], int, int, int, int\)](TAMath.Smi.md#TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Smi\(double\[\], double\[\], double\[\], int, int, int, int\)') | Stochastic Momentum Index: where the close sits relative to the \<b\>midpoint\</b\> of the recent high/low range, double\-smoothed\. Lane's stochastic measures the close against the bottom of the range; Blau measures it against the middle, then smooths numerator and denominator separately with two exponential averages before dividing, which is what buys the low\-lag, smooth\-contoured curve\. The result runs \-100 to \+100 rather than 0 to 100, so the zero line is the reference: positive means the close is above the midpoint of its range, negative below\. Extreme readings mark overbought and oversold conditions, and crossings of the signal line are the usual trade trigger\. |
| [Smi\(int, int, double\[\], double\[\], double\[\], int, int, int, int\)](TAMath.Smi.md#TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Smi\(int, int, double\[\], double\[\], double\[\], int, int, int, int\)') | Stochastic Momentum Index: where the close sits relative to the \<b\>midpoint\</b\> of the recent high/low range, double\-smoothed\. Lane's stochastic measures the close against the bottom of the range; Blau measures it against the middle, then smooths numerator and denominator separately with two exponential averages before dividing, which is what buys the low\-lag, smooth\-contoured curve\. The result runs \-100 to \+100 rather than 0 to 100, so the zero line is the reference: positive means the close is above the midpoint of its range, negative below\. Extreme readings mark overbought and oversold conditions, and crossings of the signal line are the usual trade trigger\. |
| [Smi\(int, int, float\[\], float\[\], float\[\], int, int, int, int\)](TAMath.Smi.md#TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Smi\(int, int, float\[\], float\[\], float\[\], int, int, int, int\)') | Stochastic Momentum Index: where the close sits relative to the \<b\>midpoint\</b\> of the recent high/low range, double\-smoothed\. Lane's stochastic measures the close against the bottom of the range; Blau measures it against the middle, then smooths numerator and denominator separately with two exponential averages before dividing, which is what buys the low\-lag, smooth\-contoured curve\. The result runs \-100 to \+100 rather than 0 to 100, so the zero line is the reference: positive means the close is above the midpoint of its range, negative below\. Extreme readings mark overbought and oversold conditions, and crossings of the signal line are the usual trade trigger\. |

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int)'></a>

## TAMath\.Smi\(double\[\], double\[\], double\[\], int, int, int, int\) Method

Stochastic Momentum Index: where the close sits relative to the \<b\>midpoint\</b\> of the recent high/low range, double\-smoothed\. Lane's stochastic measures the close against the bottom of the range; Blau measures it against the middle, then smooths numerator and denominator separately with two exponential averages before dividing, which is what buys the low\-lag, smooth\-contoured curve\. The result runs \-100 to \+100 rather than 0 to 100, so the zero line is the reference: positive means the close is above the midpoint of its range, negative below\. Extreme readings mark overbought and oversold conditions, and crossings of the signal line are the usual trade trigger\.

```csharp
public static TechnicalAnalysis.Functions.SmiResult Smi(double[] high, double[] low, double[] close, int timePeriod=13, int fastPeriod=2, int slowPeriod=25, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the high/low range \(default 13; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(double[],double[],double[],int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the signal line \(default 9; range 2\.\.100000\)\.

#### Returns
[SmiResult](SmiResult.md 'TechnicalAnalysis\.Functions\.SmiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int)'></a>

## TAMath\.Smi\(int, int, double\[\], double\[\], double\[\], int, int, int, int\) Method

Stochastic Momentum Index: where the close sits relative to the \<b\>midpoint\</b\> of the recent high/low range, double\-smoothed\. Lane's stochastic measures the close against the bottom of the range; Blau measures it against the middle, then smooths numerator and denominator separately with two exponential averages before dividing, which is what buys the low\-lag, smooth\-contoured curve\. The result runs \-100 to \+100 rather than 0 to 100, so the zero line is the reference: positive means the close is above the midpoint of its range, negative below\. Extreme readings mark overbought and oversold conditions, and crossings of the signal line are the usual trade trigger\.

```csharp
public static TechnicalAnalysis.Functions.SmiResult Smi(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=13, int fastPeriod=2, int slowPeriod=25, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the high/low range \(default 13; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the signal line \(default 9; range 2\.\.100000\)\.

#### Returns
[SmiResult](SmiResult.md 'TechnicalAnalysis\.Functions\.SmiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int)'></a>

## TAMath\.Smi\(int, int, float\[\], float\[\], float\[\], int, int, int, int\) Method

Stochastic Momentum Index: where the close sits relative to the \<b\>midpoint\</b\> of the recent high/low range, double\-smoothed\. Lane's stochastic measures the close against the bottom of the range; Blau measures it against the middle, then smooths numerator and denominator separately with two exponential averages before dividing, which is what buys the low\-lag, smooth\-contoured curve\. The result runs \-100 to \+100 rather than 0 to 100, so the zero line is the reference: positive means the close is above the midpoint of its range, negative below\. Extreme readings mark overbought and oversold conditions, and crossings of the signal line are the usual trade trigger\.

```csharp
public static TechnicalAnalysis.Functions.SmiResult Smi(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=13, int fastPeriod=2, int slowPeriod=25, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the high/low range \(default 13; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Smi(int,int,float[],float[],float[],int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the signal line \(default 9; range 2\.\.100000\)\.

#### Returns
[SmiResult](SmiResult.md 'TechnicalAnalysis\.Functions\.SmiResult')  
The values, from the bar `BegIdx`\.