#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Rvir Method

| Overloads | |
| :--- | :--- |
| [Rvir\(double\[\], double\[\], int, int\)](TAMath.Rvir.md#TechnicalAnalysis.Functions.TAMath.Rvir(double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvir\(double\[\], double\[\], int, int\)') | Relative Volatility Index, refined form: Donald Dorsey's 1995 revision of his own indicator, which runs the 1993 RVI over the daily highs and again over the daily lows and averages the two indices\. Output is bounded \[0\.\.100\] and is interpreted like RVI: above 50 the highs and lows have been more volatile while rising than while falling, below 50 the reverse\. Dorsey's stated reason for the revision is that a high and a low carry the day's range, so the pair answers the question the close alone can only approximate\. |
| [Rvir\(int, int, double\[\], double\[\], int, int\)](TAMath.Rvir.md#TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvir\(int, int, double\[\], double\[\], int, int\)') | Relative Volatility Index, refined form: Donald Dorsey's 1995 revision of his own indicator, which runs the 1993 RVI over the daily highs and again over the daily lows and averages the two indices\. Output is bounded \[0\.\.100\] and is interpreted like RVI: above 50 the highs and lows have been more volatile while rising than while falling, below 50 the reverse\. Dorsey's stated reason for the revision is that a high and a low carry the day's range, so the pair answers the question the close alone can only approximate\. |
| [Rvir\(int, int, float\[\], float\[\], int, int\)](TAMath.Rvir.md#TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvir\(int, int, float\[\], float\[\], int, int\)') | Relative Volatility Index, refined form: Donald Dorsey's 1995 revision of his own indicator, which runs the 1993 RVI over the daily highs and again over the daily lows and averages the two indices\. Output is bounded \[0\.\.100\] and is interpreted like RVI: above 50 the highs and lows have been more volatile while rising than while falling, below 50 the reverse\. Dorsey's stated reason for the revision is that a high and a low carry the day's range, so the pair answers the question the close alone can only approximate\. |

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(double[],double[],int,int)'></a>

## TAMath\.Rvir\(double\[\], double\[\], int, int\) Method

Relative Volatility Index, refined form: Donald Dorsey's 1995 revision of his own indicator, which runs the 1993 RVI over the daily highs and again over the daily lows and averages the two indices\. Output is bounded \[0\.\.100\] and is interpreted like RVI: above 50 the highs and lows have been more volatile while rising than while falling, below 50 the reverse\. Dorsey's stated reason for the revision is that a high and a low carry the day's range, so the pair answers the question the close alone can only approximate\.

```csharp
public static TechnicalAnalysis.Functions.RvirResult Rvir(double[] high, double[] low, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(double[],double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs of both indices \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(double[],double[],int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values each standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[RvirResult](RvirResult.md 'TechnicalAnalysis\.Functions\.RvirResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int)'></a>

## TAMath\.Rvir\(int, int, double\[\], double\[\], int, int\) Method

Relative Volatility Index, refined form: Donald Dorsey's 1995 revision of his own indicator, which runs the 1993 RVI over the daily highs and again over the daily lows and averages the two indices\. Output is bounded \[0\.\.100\] and is interpreted like RVI: above 50 the highs and lows have been more volatile while rising than while falling, below 50 the reverse\. Dorsey's stated reason for the revision is that a high and a low carry the day's range, so the pair answers the question the close alone can only approximate\.

```csharp
public static TechnicalAnalysis.Functions.RvirResult Rvir(int startIdx, int endIdx, double[] high, double[] low, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs of both indices \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,double[],double[],int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values each standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[RvirResult](RvirResult.md 'TechnicalAnalysis\.Functions\.RvirResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int)'></a>

## TAMath\.Rvir\(int, int, float\[\], float\[\], int, int\) Method

Relative Volatility Index, refined form: Donald Dorsey's 1995 revision of his own indicator, which runs the 1993 RVI over the daily highs and again over the daily lows and averages the two indices\. Output is bounded \[0\.\.100\] and is interpreted like RVI: above 50 the highs and lows have been more volatile while rising than while falling, below 50 the reverse\. Dorsey's stated reason for the revision is that a high and a low carry the day's range, so the pair answers the question the close alone can only approximate\.

```csharp
public static TechnicalAnalysis.Functions.RvirResult Rvir(int startIdx, int endIdx, float[] high, float[] low, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs of both indices \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvir(int,int,float[],float[],int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values each standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[RvirResult](RvirResult.md 'TechnicalAnalysis\.Functions\.RvirResult')  
The values, from the bar `BegIdx`\.