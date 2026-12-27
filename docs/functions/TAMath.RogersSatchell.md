#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.RogersSatchell Method

| Overloads | |
| :--- | :--- |
| [RogersSatchell\(double\[\], double\[\], double\[\], double\[\], int, double\)](TAMath.RogersSatchell.md#TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.RogersSatchell\(double\[\], double\[\], double\[\], double\[\], int, double\)') | Rogers\-Satchell volatility: a range\-based estimator that reads one bar's open, high, low and close as a single unbiased estimate of that bar's variance, then reports the root of the mean over the last `n` bars, scaled to periods per year\. What separates it from the other range estimators is that it is unbiased \<b\>whatever the drift\</b\>\. A bar that opens at its low and closes at its high has travelled in one direction and dispersed nothing around that path, and this estimator reads it as exactly zero, where Parkinson and Garman\-Klass read a wide range as volatility\. The price of that is a blind spot of its own: the estimator has no close\-to\-open term, so overnight gaps are invisible to it\. Read the output as a fraction in log\-return units, not price units and not percent\. At an `annualization` of 252 it is an annualised figure for daily bars; pass 1 to leave the per\-bar figure, 52 for weekly bars, 12 for monthly\. |
| [RogersSatchell\(int, int, double\[\], double\[\], double\[\], double\[\], int, double\)](TAMath.RogersSatchell.md#TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.RogersSatchell\(int, int, double\[\], double\[\], double\[\], double\[\], int, double\)') | Rogers\-Satchell volatility: a range\-based estimator that reads one bar's open, high, low and close as a single unbiased estimate of that bar's variance, then reports the root of the mean over the last `n` bars, scaled to periods per year\. What separates it from the other range estimators is that it is unbiased \<b\>whatever the drift\</b\>\. A bar that opens at its low and closes at its high has travelled in one direction and dispersed nothing around that path, and this estimator reads it as exactly zero, where Parkinson and Garman\-Klass read a wide range as volatility\. The price of that is a blind spot of its own: the estimator has no close\-to\-open term, so overnight gaps are invisible to it\. Read the output as a fraction in log\-return units, not price units and not percent\. At an `annualization` of 252 it is an annualised figure for daily bars; pass 1 to leave the per\-bar figure, 52 for weekly bars, 12 for monthly\. |
| [RogersSatchell\(int, int, float\[\], float\[\], float\[\], float\[\], int, double\)](TAMath.RogersSatchell.md#TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.RogersSatchell\(int, int, float\[\], float\[\], float\[\], float\[\], int, double\)') | Rogers\-Satchell volatility: a range\-based estimator that reads one bar's open, high, low and close as a single unbiased estimate of that bar's variance, then reports the root of the mean over the last `n` bars, scaled to periods per year\. What separates it from the other range estimators is that it is unbiased \<b\>whatever the drift\</b\>\. A bar that opens at its low and closes at its high has travelled in one direction and dispersed nothing around that path, and this estimator reads it as exactly zero, where Parkinson and Garman\-Klass read a wide range as volatility\. The price of that is a blind spot of its own: the estimator has no close\-to\-open term, so overnight gaps are invisible to it\. Read the output as a fraction in log\-return units, not price units and not percent\. At an `annualization` of 252 it is an annualised figure for daily bars; pass 1 to leave the per\-bar figure, 52 for weekly bars, 12 for monthly\. |

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double)'></a>

## TAMath\.RogersSatchell\(double\[\], double\[\], double\[\], double\[\], int, double\) Method

Rogers\-Satchell volatility: a range\-based estimator that reads one bar's open, high, low and close as a single unbiased estimate of that bar's variance, then reports the root of the mean over the last `n` bars, scaled to periods per year\. What separates it from the other range estimators is that it is unbiased \<b\>whatever the drift\</b\>\. A bar that opens at its low and closes at its high has travelled in one direction and dispersed nothing around that path, and this estimator reads it as exactly zero, where Parkinson and Garman\-Klass read a wide range as volatility\. The price of that is a blind spot of its own: the estimator has no close\-to\-open term, so overnight gaps are invisible to it\. Read the output as a fraction in log\-return units, not price units and not percent\. At an `annualization` of 252 it is an annualised figure for daily bars; pass 1 to leave the per\-bar figure, 52 for weekly bars, 12 for monthly\.

```csharp
public static TechnicalAnalysis.Functions.RogersSatchellResult RogersSatchell(double[] open, double[] high, double[] low, double[] close, int timePeriod=10, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window\. `n = 1` is the paper's own single\-bar estimator \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(double[],double[],double[],double[],int,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Periods per year\. Pass 1 for the per\-bar figure \(default 252; minimum 0\)\.

#### Returns
[RogersSatchellResult](RogersSatchellResult.md 'TechnicalAnalysis\.Functions\.RogersSatchellResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double)'></a>

## TAMath\.RogersSatchell\(int, int, double\[\], double\[\], double\[\], double\[\], int, double\) Method

Rogers\-Satchell volatility: a range\-based estimator that reads one bar's open, high, low and close as a single unbiased estimate of that bar's variance, then reports the root of the mean over the last `n` bars, scaled to periods per year\. What separates it from the other range estimators is that it is unbiased \<b\>whatever the drift\</b\>\. A bar that opens at its low and closes at its high has travelled in one direction and dispersed nothing around that path, and this estimator reads it as exactly zero, where Parkinson and Garman\-Klass read a wide range as volatility\. The price of that is a blind spot of its own: the estimator has no close\-to\-open term, so overnight gaps are invisible to it\. Read the output as a fraction in log\-return units, not price units and not percent\. At an `annualization` of 252 it is an annualised figure for daily bars; pass 1 to leave the per\-bar figure, 52 for weekly bars, 12 for monthly\.

```csharp
public static TechnicalAnalysis.Functions.RogersSatchellResult RogersSatchell(int startIdx, int endIdx, double[] open, double[] high, double[] low, double[] close, int timePeriod=10, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window\. `n = 1` is the paper's own single\-bar estimator \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,double[],double[],double[],double[],int,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Periods per year\. Pass 1 for the per\-bar figure \(default 252; minimum 0\)\.

#### Returns
[RogersSatchellResult](RogersSatchellResult.md 'TechnicalAnalysis\.Functions\.RogersSatchellResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double)'></a>

## TAMath\.RogersSatchell\(int, int, float\[\], float\[\], float\[\], float\[\], int, double\) Method

Rogers\-Satchell volatility: a range\-based estimator that reads one bar's open, high, low and close as a single unbiased estimate of that bar's variance, then reports the root of the mean over the last `n` bars, scaled to periods per year\. What separates it from the other range estimators is that it is unbiased \<b\>whatever the drift\</b\>\. A bar that opens at its low and closes at its high has travelled in one direction and dispersed nothing around that path, and this estimator reads it as exactly zero, where Parkinson and Garman\-Klass read a wide range as volatility\. The price of that is a blind spot of its own: the estimator has no close\-to\-open term, so overnight gaps are invisible to it\. Read the output as a fraction in log\-return units, not price units and not percent\. At an `annualization` of 252 it is an annualised figure for daily bars; pass 1 to leave the per\-bar figure, 52 for weekly bars, 12 for monthly\.

```csharp
public static TechnicalAnalysis.Functions.RogersSatchellResult RogersSatchell(int startIdx, int endIdx, float[] open, float[] high, float[] low, float[] close, int timePeriod=10, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).open'></a>

`open` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window\. `n = 1` is the paper's own single\-bar estimator \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.RogersSatchell(int,int,float[],float[],float[],float[],int,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Periods per year\. Pass 1 for the per\-bar figure \(default 252; minimum 0\)\.

#### Returns
[RogersSatchellResult](RogersSatchellResult.md 'TechnicalAnalysis\.Functions\.RogersSatchellResult')  
The values, from the bar `BegIdx`\.