#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Percentile Method

| Overloads | |
| :--- | :--- |
| [Percentile\(double\[\], int, double\)](TAMath.Percentile.md#TechnicalAnalysis.Functions.TAMath.Percentile(double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Percentile\(double\[\], int, double\)') | Rolling percentile by the nearest\-rank method: sort the trailing window ascending and report the value whose 1\-based ordinal rank is the P\-th percentile of the window size\. The result is always a value that actually occurred in the window, never an interpolation, so it stays on the price scale and never invents a level the series never traded at\. At P = 50 with an odd window it is the rolling median; at the extremes it degenerates to the rolling minimum and maximum\. |
| [Percentile\(int, int, double\[\], int, double\)](TAMath.Percentile.md#TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Percentile\(int, int, double\[\], int, double\)') | Rolling percentile by the nearest\-rank method: sort the trailing window ascending and report the value whose 1\-based ordinal rank is the P\-th percentile of the window size\. The result is always a value that actually occurred in the window, never an interpolation, so it stays on the price scale and never invents a level the series never traded at\. At P = 50 with an odd window it is the rolling median; at the extremes it degenerates to the rolling minimum and maximum\. |
| [Percentile\(int, int, float\[\], int, double\)](TAMath.Percentile.md#TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Percentile\(int, int, float\[\], int, double\)') | Rolling percentile by the nearest\-rank method: sort the trailing window ascending and report the value whose 1\-based ordinal rank is the P\-th percentile of the window size\. The result is always a value that actually occurred in the window, never an interpolation, so it stays on the price scale and never invents a level the series never traded at\. At P = 50 with an odd window it is the rolling median; at the extremes it degenerates to the rolling minimum and maximum\. |

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(double[],int,double)'></a>

## TAMath\.Percentile\(double\[\], int, double\) Method

Rolling percentile by the nearest\-rank method: sort the trailing window ascending and report the value whose 1\-based ordinal rank is the P\-th percentile of the window size\. The result is always a value that actually occurred in the window, never an interpolation, so it stays on the price scale and never invents a level the series never traded at\. At P = 50 with an odd window it is the rolling median; at the extremes it degenerates to the rolling minimum and maximum\.

```csharp
public static TechnicalAnalysis.Functions.PercentileResult Percentile(double[] real, int timePeriod=100, double percentile=50.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(double[],int,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source series to take the percentile of\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the trailing window \(default 100; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(double[],int,double).percentile'></a>

`percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percentage position within the sorted window \(default 50; range 0\.\.100\)\.

#### Returns
[PercentileResult](PercentileResult.md 'TechnicalAnalysis\.Functions\.PercentileResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double)'></a>

## TAMath\.Percentile\(int, int, double\[\], int, double\) Method

Rolling percentile by the nearest\-rank method: sort the trailing window ascending and report the value whose 1\-based ordinal rank is the P\-th percentile of the window size\. The result is always a value that actually occurred in the window, never an interpolation, so it stays on the price scale and never invents a level the series never traded at\. At P = 50 with an odd window it is the rolling median; at the extremes it degenerates to the rolling minimum and maximum\.

```csharp
public static TechnicalAnalysis.Functions.PercentileResult Percentile(int startIdx, int endIdx, double[] real, int timePeriod=100, double percentile=50.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source series to take the percentile of\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the trailing window \(default 100; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,double[],int,double).percentile'></a>

`percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percentage position within the sorted window \(default 50; range 0\.\.100\)\.

#### Returns
[PercentileResult](PercentileResult.md 'TechnicalAnalysis\.Functions\.PercentileResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double)'></a>

## TAMath\.Percentile\(int, int, float\[\], int, double\) Method

Rolling percentile by the nearest\-rank method: sort the trailing window ascending and report the value whose 1\-based ordinal rank is the P\-th percentile of the window size\. The result is always a value that actually occurred in the window, never an interpolation, so it stays on the price scale and never invents a level the series never traded at\. At P = 50 with an odd window it is the rolling median; at the extremes it degenerates to the rolling minimum and maximum\.

```csharp
public static TechnicalAnalysis.Functions.PercentileResult Percentile(int startIdx, int endIdx, float[] real, int timePeriod=100, double percentile=50.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source series to take the percentile of\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the trailing window \(default 100; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Percentile(int,int,float[],int,double).percentile'></a>

`percentile` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Percentage position within the sorted window \(default 50; range 0\.\.100\)\.

#### Returns
[PercentileResult](PercentileResult.md 'TechnicalAnalysis\.Functions\.PercentileResult')  
The values, from the bar `BegIdx`\.