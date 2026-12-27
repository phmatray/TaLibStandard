#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Median Method

| Overloads | |
| :--- | :--- |
| [Median\(double\[\], int\)](TAMath.Median.md#TechnicalAnalysis.Functions.TAMath.Median(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Median\(double\[\], int\)') | The middle order statistic of the trailing window: the central value when `timePeriod` is odd, the mean of the two central values when it is even\. A robust measure of central tendency — unlike [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), a single spike moves it by at most one rank however large the spike is, which is what makes it useful as a filter rather than as a level\. Not to be confused with [MEDPRICE](https://ta-lib.org/functions/medprice 'https://ta\-lib\.org/functions/medprice'), which is `(High + Low) / 2` of one bar and is not an order statistic\. |
| [Median\(int, int, double\[\], int\)](TAMath.Median.md#TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Median\(int, int, double\[\], int\)') | The middle order statistic of the trailing window: the central value when `timePeriod` is odd, the mean of the two central values when it is even\. A robust measure of central tendency — unlike [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), a single spike moves it by at most one rank however large the spike is, which is what makes it useful as a filter rather than as a level\. Not to be confused with [MEDPRICE](https://ta-lib.org/functions/medprice 'https://ta\-lib\.org/functions/medprice'), which is `(High + Low) / 2` of one bar and is not an order statistic\. |
| [Median\(int, int, float\[\], int\)](TAMath.Median.md#TechnicalAnalysis.Functions.TAMath.Median(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Median\(int, int, float\[\], int\)') | The middle order statistic of the trailing window: the central value when `timePeriod` is odd, the mean of the two central values when it is even\. A robust measure of central tendency — unlike [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), a single spike moves it by at most one rank however large the spike is, which is what makes it useful as a filter rather than as a level\. Not to be confused with [MEDPRICE](https://ta-lib.org/functions/medprice 'https://ta\-lib\.org/functions/medprice'), which is `(High + Low) / 2` of one bar and is not an order statistic\. |

<a name='TechnicalAnalysis.Functions.TAMath.Median(double[],int)'></a>

## TAMath\.Median\(double\[\], int\) Method

The middle order statistic of the trailing window: the central value when `timePeriod` is odd, the mean of the two central values when it is even\. A robust measure of central tendency — unlike [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), a single spike moves it by at most one rank however large the spike is, which is what makes it useful as a filter rather than as a level\. Not to be confused with [MEDPRICE](https://ta-lib.org/functions/medprice 'https://ta\-lib\.org/functions/medprice'), which is `(High + Low) / 2` of one bar and is not an order statistic\.

```csharp
public static TechnicalAnalysis.Functions.MedianResult Median(double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Median(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to take the median of\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 2\.\.10000\)\.

#### Returns
[MedianResult](MedianResult.md 'TechnicalAnalysis\.Functions\.MedianResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int)'></a>

## TAMath\.Median\(int, int, double\[\], int\) Method

The middle order statistic of the trailing window: the central value when `timePeriod` is odd, the mean of the two central values when it is even\. A robust measure of central tendency — unlike [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), a single spike moves it by at most one rank however large the spike is, which is what makes it useful as a filter rather than as a level\. Not to be confused with [MEDPRICE](https://ta-lib.org/functions/medprice 'https://ta\-lib\.org/functions/medprice'), which is `(High + Low) / 2` of one bar and is not an order statistic\.

```csharp
public static TechnicalAnalysis.Functions.MedianResult Median(int startIdx, int endIdx, double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to take the median of\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 2\.\.10000\)\.

#### Returns
[MedianResult](MedianResult.md 'TechnicalAnalysis\.Functions\.MedianResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,float[],int)'></a>

## TAMath\.Median\(int, int, float\[\], int\) Method

The middle order statistic of the trailing window: the central value when `timePeriod` is odd, the mean of the two central values when it is even\. A robust measure of central tendency — unlike [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), a single spike moves it by at most one rank however large the spike is, which is what makes it useful as a filter rather than as a level\. Not to be confused with [MEDPRICE](https://ta-lib.org/functions/medprice 'https://ta\-lib\.org/functions/medprice'), which is `(High + Low) / 2` of one bar and is not an order statistic\.

```csharp
public static TechnicalAnalysis.Functions.MedianResult Median(int startIdx, int endIdx, float[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to take the median of\.

<a name='TechnicalAnalysis.Functions.TAMath.Median(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values in the window \(default 30; range 2\.\.10000\)\.

#### Returns
[MedianResult](MedianResult.md 'TechnicalAnalysis\.Functions\.MedianResult')  
The values, from the bar `BegIdx`\.