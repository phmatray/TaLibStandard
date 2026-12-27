#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Asi Method

| Overloads | |
| :--- | :--- |
| [Asi\(double\[\], double\[\], double\[\], double\[\], double\)](TAMath.Asi.md#TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Asi\(double\[\], double\[\], double\[\], double\[\], double\)') | Wilder's Accumulative Swing Index: the running total of the Swing Index \(SI\), a line meant to trace the market's real swings through the noise of the daily closes\. Wilder draws trendlines and breakout points on it as on a price chart: a breakout of the ASI that the price has not confirmed yet is his signal\. J\. Welles Wilder Jr\. introduced both in 1978\. The line starts at 0 on the first bar of the requested range, so only its shape carries meaning, not its level\. |
| [Asi\(int, int, double\[\], double\[\], double\[\], double\[\], double\)](TAMath.Asi.md#TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Asi\(int, int, double\[\], double\[\], double\[\], double\[\], double\)') | Wilder's Accumulative Swing Index: the running total of the Swing Index \(SI\), a line meant to trace the market's real swings through the noise of the daily closes\. Wilder draws trendlines and breakout points on it as on a price chart: a breakout of the ASI that the price has not confirmed yet is his signal\. J\. Welles Wilder Jr\. introduced both in 1978\. The line starts at 0 on the first bar of the requested range, so only its shape carries meaning, not its level\. |
| [Asi\(int, int, float\[\], float\[\], float\[\], float\[\], double\)](TAMath.Asi.md#TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Asi\(int, int, float\[\], float\[\], float\[\], float\[\], double\)') | Wilder's Accumulative Swing Index: the running total of the Swing Index \(SI\), a line meant to trace the market's real swings through the noise of the daily closes\. Wilder draws trendlines and breakout points on it as on a price chart: a breakout of the ASI that the price has not confirmed yet is his signal\. J\. Welles Wilder Jr\. introduced both in 1978\. The line starts at 0 on the first bar of the requested range, so only its shape carries meaning, not its level\. |

<a name='TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double)'></a>

## TAMath\.Asi\(double\[\], double\[\], double\[\], double\[\], double\) Method

Wilder's Accumulative Swing Index: the running total of the Swing Index \(SI\), a line meant to trace the market's real swings through the noise of the daily closes\. Wilder draws trendlines and breakout points on it as on a price chart: a breakout of the ASI that the price has not confirmed yet is his signal\. J\. Welles Wilder Jr\. introduced both in 1978\. The line starts at 0 on the first bar of the requested range, so only its shape carries meaning, not its level\.

```csharp
public static TechnicalAnalysis.Functions.AsiResult Asi(double[] open, double[] high, double[] low, double[] close, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(double[],double[],double[],double[],double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[AsiResult](AsiResult.md 'TechnicalAnalysis\.Functions\.AsiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double)'></a>

## TAMath\.Asi\(int, int, double\[\], double\[\], double\[\], double\[\], double\) Method

Wilder's Accumulative Swing Index: the running total of the Swing Index \(SI\), a line meant to trace the market's real swings through the noise of the daily closes\. Wilder draws trendlines and breakout points on it as on a price chart: a breakout of the ASI that the price has not confirmed yet is his signal\. J\. Welles Wilder Jr\. introduced both in 1978\. The line starts at 0 on the first bar of the requested range, so only its shape carries meaning, not its level\.

```csharp
public static TechnicalAnalysis.Functions.AsiResult Asi(int startIdx, int endIdx, double[] open, double[] high, double[] low, double[] close, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,double[],double[],double[],double[],double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[AsiResult](AsiResult.md 'TechnicalAnalysis\.Functions\.AsiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double)'></a>

## TAMath\.Asi\(int, int, float\[\], float\[\], float\[\], float\[\], double\) Method

Wilder's Accumulative Swing Index: the running total of the Swing Index \(SI\), a line meant to trace the market's real swings through the noise of the daily closes\. Wilder draws trendlines and breakout points on it as on a price chart: a breakout of the ASI that the price has not confirmed yet is his signal\. J\. Welles Wilder Jr\. introduced both in 1978\. The line starts at 0 on the first bar of the requested range, so only its shape carries meaning, not its level\.

```csharp
public static TechnicalAnalysis.Functions.AsiResult Asi(int startIdx, int endIdx, float[] open, float[] high, float[] low, float[] close, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).open'></a>

`open` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Asi(int,int,float[],float[],float[],float[],double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[AsiResult](AsiResult.md 'TechnicalAnalysis\.Functions\.AsiResult')  
The values, from the bar `BegIdx`\.