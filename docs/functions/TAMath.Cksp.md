#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cksp Method

| Overloads | |
| :--- | :--- |
| [Cksp\(double\[\], double\[\], double\[\], int, double, int\)](TAMath.Cksp.md#TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cksp\(double\[\], double\[\], double\[\], int, double, int\)') | Chande and Kroll's two\-line volatility stop\. The highest high is offset down, and the lowest low up, by a multiple of the Average True Range, and each line then takes the extreme of its own recent values, so it moves only when a new extreme enters the stop window or an old one leaves it\. Price above both lines reads as an uptrend and price below both as a downtrend\. |
| [Cksp\(int, int, double\[\], double\[\], double\[\], int, double, int\)](TAMath.Cksp.md#TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cksp\(int, int, double\[\], double\[\], double\[\], int, double, int\)') | Chande and Kroll's two\-line volatility stop\. The highest high is offset down, and the lowest low up, by a multiple of the Average True Range, and each line then takes the extreme of its own recent values, so it moves only when a new extreme enters the stop window or an old one leaves it\. Price above both lines reads as an uptrend and price below both as a downtrend\. |
| [Cksp\(int, int, float\[\], float\[\], float\[\], int, double, int\)](TAMath.Cksp.md#TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cksp\(int, int, float\[\], float\[\], float\[\], int, double, int\)') | Chande and Kroll's two\-line volatility stop\. The highest high is offset down, and the lowest low up, by a multiple of the Average True Range, and each line then takes the extreme of its own recent values, so it moves only when a new extreme enters the stop window or an old one leaves it\. Price above both lines reads as an uptrend and price below both as a downtrend\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int)'></a>

## TAMath\.Cksp\(double\[\], double\[\], double\[\], int, double, int\) Method

Chande and Kroll's two\-line volatility stop\. The highest high is offset down, and the lowest low up, by a multiple of the Average True Range, and each line then takes the extreme of its own recent values, so it moves only when a new extreme enters the stop window or an old one leaves it\. Price above both lines reads as an uptrend and price below both as a downtrend\.

```csharp
public static TechnicalAnalysis.Functions.CkspResult Cksp(double[] high, double[] low, double[] close, int timePeriod=10, double multiplier=1.0, int stopPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the first stops \(default 1; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(double[],double[],double[],int,double,int).stopPeriod'></a>

`stopPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window over which each first stop takes its extreme \(default 9; range 1\.\.100000\)\.

#### Returns
[CkspResult](CkspResult.md 'TechnicalAnalysis\.Functions\.CkspResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int)'></a>

## TAMath\.Cksp\(int, int, double\[\], double\[\], double\[\], int, double, int\) Method

Chande and Kroll's two\-line volatility stop\. The highest high is offset down, and the lowest low up, by a multiple of the Average True Range, and each line then takes the extreme of its own recent values, so it moves only when a new extreme enters the stop window or an old one leaves it\. Price above both lines reads as an uptrend and price below both as a downtrend\.

```csharp
public static TechnicalAnalysis.Functions.CkspResult Cksp(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=10, double multiplier=1.0, int stopPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the first stops \(default 1; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,double[],double[],double[],int,double,int).stopPeriod'></a>

`stopPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window over which each first stop takes its extreme \(default 9; range 1\.\.100000\)\.

#### Returns
[CkspResult](CkspResult.md 'TechnicalAnalysis\.Functions\.CkspResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int)'></a>

## TAMath\.Cksp\(int, int, float\[\], float\[\], float\[\], int, double, int\) Method

Chande and Kroll's two\-line volatility stop\. The highest high is offset down, and the lowest low up, by a multiple of the Average True Range, and each line then takes the extreme of its own recent values, so it moves only when a new extreme enters the stop window or an old one leaves it\. Price above both lines reads as an uptrend and price below both as a downtrend\.

```csharp
public static TechnicalAnalysis.Functions.CkspResult Cksp(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=10, double multiplier=1.0, int stopPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of the highest high and lowest low, and smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to offset the first stops \(default 1; minimum 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cksp(int,int,float[],float[],float[],int,double,int).stopPeriod'></a>

`stopPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window over which each first stop takes its extreme \(default 9; range 1\.\.100000\)\.

#### Returns
[CkspResult](CkspResult.md 'TechnicalAnalysis\.Functions\.CkspResult')  
The values, from the bar `BegIdx`\.