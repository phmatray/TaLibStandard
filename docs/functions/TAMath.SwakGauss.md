#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.SwakGauss Method

| Overloads | |
| :--- | :--- |
| [SwakGauss\(double\[\], int\)](TAMath.SwakGauss.md#TechnicalAnalysis.Functions.TAMath.SwakGauss(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakGauss\(double\[\], int\)') | The Gaussian row of John Ehlers' Swiss Army Knife filter: a two\-pole low\-pass smoother whose impulse response approximates a Gaussian, so it lags price without the overshoot a sharper filter leaves behind a turn\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price rather than oscillating around zero\. The cutoff period sets how much is removed: cycles far shorter than it are attenuated smoothly, cycles far longer pass essentially untouched, and there is no band in between where the filter rings\. The alpha is the one the Gaussian construction asks for, not the exponential\-moving\-average alpha\. Ehlers notes that the same shape can be had by taking an EMA of an EMA, but that doing so "leaves the computation of the correct alpha to be a little nebulous", and gives these coefficients instead\. `TA_EMA` cannot stand in: its alpha is `2/(n+1)` for whole `n`, and at a cutoff period of 20 this filter's alpha is 0\.38217, which would ask for `n = 4.233`\. |
| [SwakGauss\(int, int, double\[\], int\)](TAMath.SwakGauss.md#TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakGauss\(int, int, double\[\], int\)') | The Gaussian row of John Ehlers' Swiss Army Knife filter: a two\-pole low\-pass smoother whose impulse response approximates a Gaussian, so it lags price without the overshoot a sharper filter leaves behind a turn\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price rather than oscillating around zero\. The cutoff period sets how much is removed: cycles far shorter than it are attenuated smoothly, cycles far longer pass essentially untouched, and there is no band in between where the filter rings\. The alpha is the one the Gaussian construction asks for, not the exponential\-moving\-average alpha\. Ehlers notes that the same shape can be had by taking an EMA of an EMA, but that doing so "leaves the computation of the correct alpha to be a little nebulous", and gives these coefficients instead\. `TA_EMA` cannot stand in: its alpha is `2/(n+1)` for whole `n`, and at a cutoff period of 20 this filter's alpha is 0\.38217, which would ask for `n = 4.233`\. |
| [SwakGauss\(int, int, float\[\], int\)](TAMath.SwakGauss.md#TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakGauss\(int, int, float\[\], int\)') | The Gaussian row of John Ehlers' Swiss Army Knife filter: a two\-pole low\-pass smoother whose impulse response approximates a Gaussian, so it lags price without the overshoot a sharper filter leaves behind a turn\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price rather than oscillating around zero\. The cutoff period sets how much is removed: cycles far shorter than it are attenuated smoothly, cycles far longer pass essentially untouched, and there is no band in between where the filter rings\. The alpha is the one the Gaussian construction asks for, not the exponential\-moving\-average alpha\. Ehlers notes that the same shape can be had by taking an EMA of an EMA, but that doing so "leaves the computation of the correct alpha to be a little nebulous", and gives these coefficients instead\. `TA_EMA` cannot stand in: its alpha is `2/(n+1)` for whole `n`, and at a cutoff period of 20 this filter's alpha is 0\.38217, which would ask for `n = 4.233`\. |

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(double[],int)'></a>

## TAMath\.SwakGauss\(double\[\], int\) Method

The Gaussian row of John Ehlers' Swiss Army Knife filter: a two\-pole low\-pass smoother whose impulse response approximates a Gaussian, so it lags price without the overshoot a sharper filter leaves behind a turn\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price rather than oscillating around zero\. The cutoff period sets how much is removed: cycles far shorter than it are attenuated smoothly, cycles far longer pass essentially untouched, and there is no band in between where the filter rings\. The alpha is the one the Gaussian construction asks for, not the exponential\-moving\-average alpha\. Ehlers notes that the same shape can be had by taking an EMA of an EMA, but that doing so "leaves the computation of the correct alpha to be a little nebulous", and gives these coefficients instead\. `TA_EMA` cannot stand in: its alpha is `2/(n+1)` for whole `n`, and at a cutoff period of 20 this filter's alpha is 0\.38217, which would ask for `n = 4.233`\.

```csharp
public static TechnicalAnalysis.Functions.SwakGaussResult SwakGauss(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more \(default 20; range 2\.\.10000\)\.

#### Returns
[SwakGaussResult](SwakGaussResult.md 'TechnicalAnalysis\.Functions\.SwakGaussResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int)'></a>

## TAMath\.SwakGauss\(int, int, double\[\], int\) Method

The Gaussian row of John Ehlers' Swiss Army Knife filter: a two\-pole low\-pass smoother whose impulse response approximates a Gaussian, so it lags price without the overshoot a sharper filter leaves behind a turn\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price rather than oscillating around zero\. The cutoff period sets how much is removed: cycles far shorter than it are attenuated smoothly, cycles far longer pass essentially untouched, and there is no band in between where the filter rings\. The alpha is the one the Gaussian construction asks for, not the exponential\-moving\-average alpha\. Ehlers notes that the same shape can be had by taking an EMA of an EMA, but that doing so "leaves the computation of the correct alpha to be a little nebulous", and gives these coefficients instead\. `TA_EMA` cannot stand in: its alpha is `2/(n+1)` for whole `n`, and at a cutoff period of 20 this filter's alpha is 0\.38217, which would ask for `n = 4.233`\.

```csharp
public static TechnicalAnalysis.Functions.SwakGaussResult SwakGauss(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more \(default 20; range 2\.\.10000\)\.

#### Returns
[SwakGaussResult](SwakGaussResult.md 'TechnicalAnalysis\.Functions\.SwakGaussResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,float[],int)'></a>

## TAMath\.SwakGauss\(int, int, float\[\], int\) Method

The Gaussian row of John Ehlers' Swiss Army Knife filter: a two\-pole low\-pass smoother whose impulse response approximates a Gaussian, so it lags price without the overshoot a sharper filter leaves behind a turn\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price rather than oscillating around zero\. The cutoff period sets how much is removed: cycles far shorter than it are attenuated smoothly, cycles far longer pass essentially untouched, and there is no band in between where the filter rings\. The alpha is the one the Gaussian construction asks for, not the exponential\-moving\-average alpha\. Ehlers notes that the same shape can be had by taking an EMA of an EMA, but that doing so "leaves the computation of the correct alpha to be a little nebulous", and gives these coefficients instead\. `TA_EMA` cannot stand in: its alpha is `2/(n+1)` for whole `n`, and at a cutoff period of 20 this filter's alpha is 0\.38217, which would ask for `n = 4.233`\.

```csharp
public static TechnicalAnalysis.Functions.SwakGaussResult SwakGauss(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakGauss(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more \(default 20; range 2\.\.10000\)\.

#### Returns
[SwakGaussResult](SwakGaussResult.md 'TechnicalAnalysis\.Functions\.SwakGaussResult')  
The values, from the bar `BegIdx`\.