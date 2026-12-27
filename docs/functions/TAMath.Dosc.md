#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Dosc Method

| Overloads | |
| :--- | :--- |
| [Dosc\(double\[\], int, int, int, int\)](TAMath.Dosc.md#TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Dosc\(double\[\], int, int, int, int\)') | Derivative Oscillator: Wilder's RSI, smoothed by two exponential averages in series, with a simple average of that smoothed line subtracted from it\. Constance Brown's reading is that the RSI's own swings are too noisy to time with, so she smooths it twice and then plots the distance from its own average as a histogram — MACD's histogram construction, applied to a smoothed RSI rather than to price\. The result is in RSI points, centred on zero: crossings of the zero line mark the turn, and the height measures how far the smoothed RSI has run from its mean\. |
| [Dosc\(int, int, double\[\], int, int, int, int\)](TAMath.Dosc.md#TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Dosc\(int, int, double\[\], int, int, int, int\)') | Derivative Oscillator: Wilder's RSI, smoothed by two exponential averages in series, with a simple average of that smoothed line subtracted from it\. Constance Brown's reading is that the RSI's own swings are too noisy to time with, so she smooths it twice and then plots the distance from its own average as a histogram — MACD's histogram construction, applied to a smoothed RSI rather than to price\. The result is in RSI points, centred on zero: crossings of the zero line mark the turn, and the height measures how far the smoothed RSI has run from its mean\. |
| [Dosc\(int, int, float\[\], int, int, int, int\)](TAMath.Dosc.md#TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Dosc\(int, int, float\[\], int, int, int, int\)') | Derivative Oscillator: Wilder's RSI, smoothed by two exponential averages in series, with a simple average of that smoothed line subtracted from it\. Constance Brown's reading is that the RSI's own swings are too noisy to time with, so she smooths it twice and then plots the distance from its own average as a histogram — MACD's histogram construction, applied to a smoothed RSI rather than to price\. The result is in RSI points, centred on zero: crossings of the zero line mark the turn, and the height measures how far the smoothed RSI has run from its mean\. |

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int)'></a>

## TAMath\.Dosc\(double\[\], int, int, int, int\) Method

Derivative Oscillator: Wilder's RSI, smoothed by two exponential averages in series, with a simple average of that smoothed line subtracted from it\. Constance Brown's reading is that the RSI's own swings are too noisy to time with, so she smooths it twice and then plots the distance from its own average as a histogram — MACD's histogram construction, applied to a smoothed RSI rather than to price\. The result is in RSI points, centred on zero: crossings of the zero line mark the turn, and the height measures how far the smoothed RSI has run from its mean\.

```csharp
public static TechnicalAnalysis.Functions.DoscResult Dosc(double[] real, int timePeriod=14, int firstPeriod=5, int secondPeriod=3, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input series, usually the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI \(default 14; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the RSI \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(double[],int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average subtracted from the smoothed line \(default 9; range 2\.\.100000\)\.

#### Returns
[DoscResult](DoscResult.md 'TechnicalAnalysis\.Functions\.DoscResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int)'></a>

## TAMath\.Dosc\(int, int, double\[\], int, int, int, int\) Method

Derivative Oscillator: Wilder's RSI, smoothed by two exponential averages in series, with a simple average of that smoothed line subtracted from it\. Constance Brown's reading is that the RSI's own swings are too noisy to time with, so she smooths it twice and then plots the distance from its own average as a histogram — MACD's histogram construction, applied to a smoothed RSI rather than to price\. The result is in RSI points, centred on zero: crossings of the zero line mark the turn, and the height measures how far the smoothed RSI has run from its mean\.

```csharp
public static TechnicalAnalysis.Functions.DoscResult Dosc(int startIdx, int endIdx, double[] real, int timePeriod=14, int firstPeriod=5, int secondPeriod=3, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input series, usually the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI \(default 14; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the RSI \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,double[],int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average subtracted from the smoothed line \(default 9; range 2\.\.100000\)\.

#### Returns
[DoscResult](DoscResult.md 'TechnicalAnalysis\.Functions\.DoscResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int)'></a>

## TAMath\.Dosc\(int, int, float\[\], int, int, int, int\) Method

Derivative Oscillator: Wilder's RSI, smoothed by two exponential averages in series, with a simple average of that smoothed line subtracted from it\. Constance Brown's reading is that the RSI's own swings are too noisy to time with, so she smooths it twice and then plots the distance from its own average as a histogram — MACD's histogram construction, applied to a smoothed RSI rather than to price\. The result is in RSI points, centred on zero: crossings of the zero line mark the turn, and the height measures how far the smoothed RSI has run from its mean\.

```csharp
public static TechnicalAnalysis.Functions.DoscResult Dosc(int startIdx, int endIdx, float[] real, int timePeriod=14, int firstPeriod=5, int secondPeriod=3, int signalPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input series, usually the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI \(default 14; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the RSI \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Dosc(int,int,float[],int,int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average subtracted from the smoothed line \(default 9; range 2\.\.100000\)\.

#### Returns
[DoscResult](DoscResult.md 'TechnicalAnalysis\.Functions\.DoscResult')  
The values, from the bar `BegIdx`\.