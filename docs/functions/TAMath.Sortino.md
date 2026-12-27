#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Sortino Method

| Overloads | |
| :--- | :--- |
| [Sortino\(double\[\], int, double, double\)](TAMath.Sortino.md#TechnicalAnalysis.Functions.TAMath.Sortino(double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sortino\(double\[\], int, double, double\)') | The rolling Sortino ratio: the mean return in excess of a minimum acceptable return \(MAR\), divided by the downside deviation, over a trailing window, scaled to a year\. It is the Sharpe ratio with upside volatility taken out of the denominator: only returns below the MAR count as risk\. Above 0 the window's returns beat the MAR on average; the larger the value, the more return per unit of downside\. |
| [Sortino\(int, int, double\[\], int, double, double\)](TAMath.Sortino.md#TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sortino\(int, int, double\[\], int, double, double\)') | The rolling Sortino ratio: the mean return in excess of a minimum acceptable return \(MAR\), divided by the downside deviation, over a trailing window, scaled to a year\. It is the Sharpe ratio with upside volatility taken out of the denominator: only returns below the MAR count as risk\. Above 0 the window's returns beat the MAR on average; the larger the value, the more return per unit of downside\. |
| [Sortino\(int, int, float\[\], int, double, double\)](TAMath.Sortino.md#TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Sortino\(int, int, float\[\], int, double, double\)') | The rolling Sortino ratio: the mean return in excess of a minimum acceptable return \(MAR\), divided by the downside deviation, over a trailing window, scaled to a year\. It is the Sharpe ratio with upside volatility taken out of the denominator: only returns below the MAR count as risk\. Above 0 the window's returns beat the MAR on average; the larger the value, the more return per unit of downside\. |

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(double[],int,double,double)'></a>

## TAMath\.Sortino\(double\[\], int, double, double\) Method

The rolling Sortino ratio: the mean return in excess of a minimum acceptable return \(MAR\), divided by the downside deviation, over a trailing window, scaled to a year\. It is the Sharpe ratio with upside volatility taken out of the denominator: only returns below the MAR count as risk\. Above 0 the window's returns beat the MAR on average; the larger the value, the more return per unit of downside\.

```csharp
public static TechnicalAnalysis.Functions.SortinoResult Sortino(double[] real, int timePeriod=20, double mar=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(double[],int,double,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price series; its returns are computed internally\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(double[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(double[],int,double,double).mar'></a>

`mar` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Minimum acceptable return per bar; returns below it are the downside \(default 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(double[],int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[SortinoResult](SortinoResult.md 'TechnicalAnalysis\.Functions\.SortinoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double)'></a>

## TAMath\.Sortino\(int, int, double\[\], int, double, double\) Method

The rolling Sortino ratio: the mean return in excess of a minimum acceptable return \(MAR\), divided by the downside deviation, over a trailing window, scaled to a year\. It is the Sharpe ratio with upside volatility taken out of the denominator: only returns below the MAR count as risk\. Above 0 the window's returns beat the MAR on average; the larger the value, the more return per unit of downside\.

```csharp
public static TechnicalAnalysis.Functions.SortinoResult Sortino(int startIdx, int endIdx, double[] real, int timePeriod=20, double mar=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price series; its returns are computed internally\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double).mar'></a>

`mar` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Minimum acceptable return per bar; returns below it are the downside \(default 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,double[],int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[SortinoResult](SortinoResult.md 'TechnicalAnalysis\.Functions\.SortinoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double)'></a>

## TAMath\.Sortino\(int, int, float\[\], int, double, double\) Method

The rolling Sortino ratio: the mean return in excess of a minimum acceptable return \(MAR\), divided by the downside deviation, over a trailing window, scaled to a year\. It is the Sharpe ratio with upside volatility taken out of the denominator: only returns below the MAR count as risk\. Above 0 the window's returns beat the MAR on average; the larger the value, the more return per unit of downside\.

```csharp
public static TechnicalAnalysis.Functions.SortinoResult Sortino(int startIdx, int endIdx, float[] real, int timePeriod=20, double mar=0.0, double annualization=252.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price series; its returns are computed internally\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of returns in the window; one price more is read \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double).mar'></a>

`mar` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Minimum acceptable return per bar; returns below it are the downside \(default 0\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Sortino(int,int,float[],int,double,double).annualization'></a>

`annualization` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Bars per year; the per\-bar ratio is multiplied by its square root \(default 252; minimum 0\)\.

#### Returns
[SortinoResult](SortinoResult.md 'TechnicalAnalysis\.Functions\.SortinoResult')  
The values, from the bar `BegIdx`\.