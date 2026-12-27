#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Imi Method

| Overloads | |
| :--- | :--- |
| [Imi\(double\[\], double\[\], int\)](TAMath.Imi.md#TechnicalAnalysis.Functions.TAMath.Imi(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Imi\(double\[\], double\[\], int\)') | Intraday Momentum Index: an RSI\-like 0\-100 oscillator built from the open\-to\-close body of each bar\. Over a rolling window it ratios cumulative up\-body moves against total up\+down body moves\. |
| [Imi\(int, int, double\[\], double\[\], int\)](TAMath.Imi.md#TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Imi\(int, int, double\[\], double\[\], int\)') | Intraday Momentum Index: an RSI\-like 0\-100 oscillator built from the open\-to\-close body of each bar\. Over a rolling window it ratios cumulative up\-body moves against total up\+down body moves\. |
| [Imi\(int, int, float\[\], float\[\], int\)](TAMath.Imi.md#TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Imi\(int, int, float\[\], float\[\], int\)') | Intraday Momentum Index: an RSI\-like 0\-100 oscillator built from the open\-to\-close body of each bar\. Over a rolling window it ratios cumulative up\-body moves against total up\+down body moves\. |

<a name='TechnicalAnalysis.Functions.TAMath.Imi(double[],double[],int)'></a>

## TAMath\.Imi\(double\[\], double\[\], int\) Method

Intraday Momentum Index: an RSI\-like 0\-100 oscillator built from the open\-to\-close body of each bar\. Over a rolling window it ratios cumulative up\-body moves against total up\+down body moves\.

```csharp
public static TechnicalAnalysis.Functions.ImiResult Imi(double[] open, double[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Imi(double[],double[],int).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rolling window length for the up/down body sums \(default 14; range 2\.\.100000\)\.

#### Returns
[ImiResult](ImiResult.md 'TechnicalAnalysis\.Functions\.ImiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int)'></a>

## TAMath\.Imi\(int, int, double\[\], double\[\], int\) Method

Intraday Momentum Index: an RSI\-like 0\-100 oscillator built from the open\-to\-close body of each bar\. Over a rolling window it ratios cumulative up\-body moves against total up\+down body moves\.

```csharp
public static TechnicalAnalysis.Functions.ImiResult Imi(int startIdx, int endIdx, double[] open, double[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rolling window length for the up/down body sums \(default 14; range 2\.\.100000\)\.

#### Returns
[ImiResult](ImiResult.md 'TechnicalAnalysis\.Functions\.ImiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int)'></a>

## TAMath\.Imi\(int, int, float\[\], float\[\], int\) Method

Intraday Momentum Index: an RSI\-like 0\-100 oscillator built from the open\-to\-close body of each bar\. Over a rolling window it ratios cumulative up\-body moves against total up\+down body moves\.

```csharp
public static TechnicalAnalysis.Functions.ImiResult Imi(int startIdx, int endIdx, float[] open, float[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int).open'></a>

`open` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Imi(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Rolling window length for the up/down body sums \(default 14; range 2\.\.100000\)\.

#### Returns
[ImiResult](ImiResult.md 'TechnicalAnalysis\.Functions\.ImiResult')  
The values, from the bar `BegIdx`\.