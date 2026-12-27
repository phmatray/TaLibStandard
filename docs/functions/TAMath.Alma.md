#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Alma Method

| Overloads | |
| :--- | :--- |
| [Alma\(double\[\], int, double, double\)](TAMath.Alma.md#TechnicalAnalysis.Functions.TAMath.Alma(double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Alma\(double\[\], int, double, double\)') | Arnaud Legoux Moving Average: the last N inputs weighted by a Gaussian whose peak sits a fraction `offset` of the way from the oldest to the newest bar\. Moving the offset toward 1 puts the peak on recent bars and cuts the lag; moving it toward 0 puts the peak on old bars and lags most\. Smoothing is greatest with the peak mid\-window, near 0\.5\. Sigma sets the width: the Gaussian's standard deviation is `N / sigma` bars, so a larger sigma concentrates the weight around the peak and smooths less\. The weights are non\-negative and sum to one, so the line stays within the range of its window, up to rounding\. At the default shape and a period of 5 or more, it lags about half as much as an `SMA` of the same period and passes about twice its noise\. |
| [Alma\(int, int, double\[\], int, double, double\)](TAMath.Alma.md#TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Alma\(int, int, double\[\], int, double, double\)') | Arnaud Legoux Moving Average: the last N inputs weighted by a Gaussian whose peak sits a fraction `offset` of the way from the oldest to the newest bar\. Moving the offset toward 1 puts the peak on recent bars and cuts the lag; moving it toward 0 puts the peak on old bars and lags most\. Smoothing is greatest with the peak mid\-window, near 0\.5\. Sigma sets the width: the Gaussian's standard deviation is `N / sigma` bars, so a larger sigma concentrates the weight around the peak and smooths less\. The weights are non\-negative and sum to one, so the line stays within the range of its window, up to rounding\. At the default shape and a period of 5 or more, it lags about half as much as an `SMA` of the same period and passes about twice its noise\. |
| [Alma\(int, int, float\[\], int, double, double\)](TAMath.Alma.md#TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Alma\(int, int, float\[\], int, double, double\)') | Arnaud Legoux Moving Average: the last N inputs weighted by a Gaussian whose peak sits a fraction `offset` of the way from the oldest to the newest bar\. Moving the offset toward 1 puts the peak on recent bars and cuts the lag; moving it toward 0 puts the peak on old bars and lags most\. Smoothing is greatest with the peak mid\-window, near 0\.5\. Sigma sets the width: the Gaussian's standard deviation is `N / sigma` bars, so a larger sigma concentrates the weight around the peak and smooths less\. The weights are non\-negative and sum to one, so the line stays within the range of its window, up to rounding\. At the default shape and a period of 5 or more, it lags about half as much as an `SMA` of the same period and passes about twice its noise\. |

<a name='TechnicalAnalysis.Functions.TAMath.Alma(double[],int,double,double)'></a>

## TAMath\.Alma\(double\[\], int, double, double\) Method

Arnaud Legoux Moving Average: the last N inputs weighted by a Gaussian whose peak sits a fraction `offset` of the way from the oldest to the newest bar\. Moving the offset toward 1 puts the peak on recent bars and cuts the lag; moving it toward 0 puts the peak on old bars and lags most\. Smoothing is greatest with the peak mid\-window, near 0\.5\. Sigma sets the width: the Gaussian's standard deviation is `N / sigma` bars, so a larger sigma concentrates the weight around the peak and smooths less\. The weights are non\-negative and sum to one, so the line stays within the range of its window, up to rounding\. At the default shape and a period of 5 or more, it lags about half as much as an `SMA` of the same period and passes about twice its noise\.

```csharp
public static TechnicalAnalysis.Functions.AlmaResult Alma(double[] real, int timePeriod=9, double sigma=6.0, double offset=0.85);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Alma(double[],int,double,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(double[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(double[],int,double,double).sigma'></a>

`sigma` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Divides the period to give the Gaussian's width in bars \(default 6; minimum 0\.01\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(double[],int,double,double).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Position of the peak weight, 0 at the oldest bar and 1 at the newest \(default 0\.85; range 0\.\.1\)\.

#### Returns
[AlmaResult](AlmaResult.md 'TechnicalAnalysis\.Functions\.AlmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double)'></a>

## TAMath\.Alma\(int, int, double\[\], int, double, double\) Method

Arnaud Legoux Moving Average: the last N inputs weighted by a Gaussian whose peak sits a fraction `offset` of the way from the oldest to the newest bar\. Moving the offset toward 1 puts the peak on recent bars and cuts the lag; moving it toward 0 puts the peak on old bars and lags most\. Smoothing is greatest with the peak mid\-window, near 0\.5\. Sigma sets the width: the Gaussian's standard deviation is `N / sigma` bars, so a larger sigma concentrates the weight around the peak and smooths less\. The weights are non\-negative and sum to one, so the line stays within the range of its window, up to rounding\. At the default shape and a period of 5 or more, it lags about half as much as an `SMA` of the same period and passes about twice its noise\.

```csharp
public static TechnicalAnalysis.Functions.AlmaResult Alma(int startIdx, int endIdx, double[] real, int timePeriod=9, double sigma=6.0, double offset=0.85);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double).sigma'></a>

`sigma` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Divides the period to give the Gaussian's width in bars \(default 6; minimum 0\.01\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Position of the peak weight, 0 at the oldest bar and 1 at the newest \(default 0\.85; range 0\.\.1\)\.

#### Returns
[AlmaResult](AlmaResult.md 'TechnicalAnalysis\.Functions\.AlmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double)'></a>

## TAMath\.Alma\(int, int, float\[\], int, double, double\) Method

Arnaud Legoux Moving Average: the last N inputs weighted by a Gaussian whose peak sits a fraction `offset` of the way from the oldest to the newest bar\. Moving the offset toward 1 puts the peak on recent bars and cuts the lag; moving it toward 0 puts the peak on old bars and lags most\. Smoothing is greatest with the peak mid\-window, near 0\.5\. Sigma sets the width: the Gaussian's standard deviation is `N / sigma` bars, so a larger sigma concentrates the weight around the peak and smooths less\. The weights are non\-negative and sum to one, so the line stays within the range of its window, up to rounding\. At the default shape and a period of 5 or more, it lags about half as much as an `SMA` of the same period and passes about twice its noise\.

```csharp
public static TechnicalAnalysis.Functions.AlmaResult Alma(int startIdx, int endIdx, float[] real, int timePeriod=9, double sigma=6.0, double offset=0.85);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 9; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double).sigma'></a>

`sigma` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Divides the period to give the Gaussian's width in bars \(default 6; minimum 0\.01\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alma(int,int,float[],int,double,double).offset'></a>

`offset` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Position of the peak weight, 0 at the oldest bar and 1 at the newest \(default 0\.85; range 0\.\.1\)\.

#### Returns
[AlmaResult](AlmaResult.md 'TechnicalAnalysis\.Functions\.AlmaResult')  
The values, from the bar `BegIdx`\.