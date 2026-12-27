#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.AvgDev Method

| Overloads | |
| :--- | :--- |
| [AvgDev\(double\[\], int\)](TAMath.AvgDev.md#TechnicalAnalysis.Functions.TAMath.AvgDev(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AvgDev\(double\[\], int\)') | Rolling average absolute deviation of a series from its own simple moving average over the last N periods\. Measures dispersion around the window mean\. Higher values indicate greater spread\. |
| [AvgDev\(int, int, double\[\], int\)](TAMath.AvgDev.md#TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AvgDev\(int, int, double\[\], int\)') | Rolling average absolute deviation of a series from its own simple moving average over the last N periods\. Measures dispersion around the window mean\. Higher values indicate greater spread\. |
| [AvgDev\(int, int, float\[\], int\)](TAMath.AvgDev.md#TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AvgDev\(int, int, float\[\], int\)') | Rolling average absolute deviation of a series from its own simple moving average over the last N periods\. Measures dispersion around the window mean\. Higher values indicate greater spread\. |

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(double[],int)'></a>

## TAMath\.AvgDev\(double\[\], int\) Method

Rolling average absolute deviation of a series from its own simple moving average over the last N periods\. Measures dispersion around the window mean\. Higher values indicate greater spread\.

```csharp
public static TechnicalAnalysis.Functions.AvgDevResult AvgDev(double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

source series\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window length \(default 14; range 2\.\.100000\)\.

#### Returns
[AvgDevResult](AvgDevResult.md 'TechnicalAnalysis\.Functions\.AvgDevResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int)'></a>

## TAMath\.AvgDev\(int, int, double\[\], int\) Method

Rolling average absolute deviation of a series from its own simple moving average over the last N periods\. Measures dispersion around the window mean\. Higher values indicate greater spread\.

```csharp
public static TechnicalAnalysis.Functions.AvgDevResult AvgDev(int startIdx, int endIdx, double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

source series\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window length \(default 14; range 2\.\.100000\)\.

#### Returns
[AvgDevResult](AvgDevResult.md 'TechnicalAnalysis\.Functions\.AvgDevResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,float[],int)'></a>

## TAMath\.AvgDev\(int, int, float\[\], int\) Method

Rolling average absolute deviation of a series from its own simple moving average over the last N periods\. Measures dispersion around the window mean\. Higher values indicate greater spread\.

```csharp
public static TechnicalAnalysis.Functions.AvgDevResult AvgDev(int startIdx, int endIdx, float[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

source series\.

<a name='TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window length \(default 14; range 2\.\.100000\)\.

#### Returns
[AvgDevResult](AvgDevResult.md 'TechnicalAnalysis\.Functions\.AvgDevResult')  
The values, from the bar `BegIdx`\.