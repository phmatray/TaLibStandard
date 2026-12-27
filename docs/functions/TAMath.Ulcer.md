#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ulcer Method

| Overloads | |
| :--- | :--- |
| [Ulcer\(double\[\], int\)](TAMath.Ulcer.md#TechnicalAnalysis.Functions.TAMath.Ulcer(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ulcer\(double\[\], int\)') | Peter Martin's Ulcer Index: the root mean square of the percent drawdowns from the highest earlier value in each N\-bar window\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\. |
| [Ulcer\(int, int, double\[\], int\)](TAMath.Ulcer.md#TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ulcer\(int, int, double\[\], int\)') | Peter Martin's Ulcer Index: the root mean square of the percent drawdowns from the highest earlier value in each N\-bar window\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\. |
| [Ulcer\(int, int, float\[\], int\)](TAMath.Ulcer.md#TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ulcer\(int, int, float\[\], int\)') | Peter Martin's Ulcer Index: the root mean square of the percent drawdowns from the highest earlier value in each N\-bar window\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(double[],int)'></a>

## TAMath\.Ulcer\(double\[\], int\) Method

Peter Martin's Ulcer Index: the root mean square of the percent drawdowns from the highest earlier value in each N\-bar window\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\.

```csharp
public static TechnicalAnalysis.Functions.UlcerResult Ulcer(double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars in each window \(default 14; range 2\.\.10000\)\.

#### Returns
[UlcerResult](UlcerResult.md 'TechnicalAnalysis\.Functions\.UlcerResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int)'></a>

## TAMath\.Ulcer\(int, int, double\[\], int\) Method

Peter Martin's Ulcer Index: the root mean square of the percent drawdowns from the highest earlier value in each N\-bar window\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\.

```csharp
public static TechnicalAnalysis.Functions.UlcerResult Ulcer(int startIdx, int endIdx, double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars in each window \(default 14; range 2\.\.10000\)\.

#### Returns
[UlcerResult](UlcerResult.md 'TechnicalAnalysis\.Functions\.UlcerResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,float[],int)'></a>

## TAMath\.Ulcer\(int, int, float\[\], int\) Method

Peter Martin's Ulcer Index: the root mean square of the percent drawdowns from the highest earlier value in each N\-bar window\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\.

```csharp
public static TechnicalAnalysis.Functions.UlcerResult Ulcer(int startIdx, int endIdx, float[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars in each window \(default 14; range 2\.\.10000\)\.

#### Returns
[UlcerResult](UlcerResult.md 'TechnicalAnalysis\.Functions\.UlcerResult')  
The values, from the bar `BegIdx`\.