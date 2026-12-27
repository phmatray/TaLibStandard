#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Sharpe Method

| Overloads | |
| :--- | :--- |
| [Sharpe\(double\[\], int, double, double\)](TAMath.Sharpe.md#TechnicalAnalysis.Functions.TAMath.Sharpe(double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sharpe\(double\[\], int, double, double\)') | The rolling Sharpe ratio: the mean return in excess of a risk\-free rate, divided by the standard deviation of that excess return, over a trailing window\. A drift\-over\-volatility measure of the series itself, scaled to a year\. Above 0 the window's returns beat the risk\-free rate on average; the larger the value, the more return per unit of volatility\. |
| [Sharpe\(int, int, double\[\], int, double, double\)](TAMath.Sharpe.md#TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sharpe\(int, int, double\[\], int, double, double\)') | The rolling Sharpe ratio: the mean return in excess of a risk\-free rate, divided by the standard deviation of that excess return, over a trailing window\. A drift\-over\-volatility measure of the series itself, scaled to a year\. Above 0 the window's returns beat the risk\-free rate on average; the larger the value, the more return per unit of volatility\. |
| [Sharpe\(int, int, float\[\], int, double, double\)](TAMath.Sharpe.md#TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sharpe\(int, int, float\[\], int, double, double\)') | The rolling Sharpe ratio: the mean return in excess of a risk\-free rate, divided by the standard deviation of that excess return, over a trailing window\. A drift\-over\-volatility measure of the series itself, scaled to a year\. Above 0 the window's returns beat the risk\-free rate on average; the larger the value, the more return per unit of volatility\. |

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(double[],int,double,double)'></a>

## TAMath\.Sharpe\(double\[\], int, double, double\) Method

The rolling Sharpe ratio: the mean return in excess of a risk\-free rate, divided by the standard deviation of that excess return, over a trailing window\. A drift\-over\-volatility measure of the series itself, scaled to a year\. Above 0 the window's returns beat the risk\-free rate on average; the larger the value, the more return per unit of volatility\.

```csharp
public static TechnicalAnalysis.Functions.SharpeResult Sharpe(double[] real, int timePeriod=20, double riskFreeRate=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(double[],int,double,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price series; its returns are computed internally\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(double[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(double[],int,double,double).riskFreeRate'></a>

`riskFreeRate` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Risk\-free return per bar, subtracted from each return \(default 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(double[],int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[SharpeResult](SharpeResult.md 'TechnicalAnalysis\.Functions\.SharpeResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double)'></a>

## TAMath\.Sharpe\(int, int, double\[\], int, double, double\) Method

The rolling Sharpe ratio: the mean return in excess of a risk\-free rate, divided by the standard deviation of that excess return, over a trailing window\. A drift\-over\-volatility measure of the series itself, scaled to a year\. Above 0 the window's returns beat the risk\-free rate on average; the larger the value, the more return per unit of volatility\.

```csharp
public static TechnicalAnalysis.Functions.SharpeResult Sharpe(int startIdx, int endIdx, double[] real, int timePeriod=20, double riskFreeRate=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price series; its returns are computed internally\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double).riskFreeRate'></a>

`riskFreeRate` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Risk\-free return per bar, subtracted from each return \(default 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,double[],int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[SharpeResult](SharpeResult.md 'TechnicalAnalysis\.Functions\.SharpeResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double)'></a>

## TAMath\.Sharpe\(int, int, float\[\], int, double, double\) Method

The rolling Sharpe ratio: the mean return in excess of a risk\-free rate, divided by the standard deviation of that excess return, over a trailing window\. A drift\-over\-volatility measure of the series itself, scaled to a year\. Above 0 the window's returns beat the risk\-free rate on average; the larger the value, the more return per unit of volatility\.

```csharp
public static TechnicalAnalysis.Functions.SharpeResult Sharpe(int startIdx, int endIdx, float[] real, int timePeriod=20, double riskFreeRate=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price series; its returns are computed internally\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double).riskFreeRate'></a>

`riskFreeRate` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Risk\-free return per bar, subtracted from each return \(default 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sharpe(int,int,float[],int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[SharpeResult](SharpeResult.md 'TechnicalAnalysis\.Functions\.SharpeResult')  
The values, from the bar `BegIdx`\.