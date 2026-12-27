#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Vwma Method

| Overloads | |
| :--- | :--- |
| [Vwma\(double\[\], double\[\], int\)](TAMath.Vwma.md#TechnicalAnalysis.Functions.TAMath.Vwma(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vwma\(double\[\], double\[\], int\)') | Volume Weighted Moving Average: the mean price over a trailing window of `timePeriod` bars, each bar weighted by its own volume\. Heavily traded bars pull the average toward their price; quiet bars barely move it\. Read like any moving average — price above is strength, below is weakness\. Against a plain [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma') of the same window it leads on high\-volume moves and lags on low\-volume drift, so the gap between the two lines measures how volume\-confirmed a move is\. It has no attributable inventor — charting\-package folklore — and every published definition agrees, so there is no competing variant\. |
| [Vwma\(int, int, double\[\], double\[\], int\)](TAMath.Vwma.md#TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vwma\(int, int, double\[\], double\[\], int\)') | Volume Weighted Moving Average: the mean price over a trailing window of `timePeriod` bars, each bar weighted by its own volume\. Heavily traded bars pull the average toward their price; quiet bars barely move it\. Read like any moving average — price above is strength, below is weakness\. Against a plain [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma') of the same window it leads on high\-volume moves and lags on low\-volume drift, so the gap between the two lines measures how volume\-confirmed a move is\. It has no attributable inventor — charting\-package folklore — and every published definition agrees, so there is no competing variant\. |
| [Vwma\(int, int, float\[\], float\[\], int\)](TAMath.Vwma.md#TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vwma\(int, int, float\[\], float\[\], int\)') | Volume Weighted Moving Average: the mean price over a trailing window of `timePeriod` bars, each bar weighted by its own volume\. Heavily traded bars pull the average toward their price; quiet bars barely move it\. Read like any moving average — price above is strength, below is weakness\. Against a plain [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma') of the same window it leads on high\-volume moves and lags on low\-volume drift, so the gap between the two lines measures how volume\-confirmed a move is\. It has no attributable inventor — charting\-package folklore — and every published definition agrees, so there is no competing variant\. |

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(double[],double[],int)'></a>

## TAMath\.Vwma\(double\[\], double\[\], int\) Method

Volume Weighted Moving Average: the mean price over a trailing window of `timePeriod` bars, each bar weighted by its own volume\. Heavily traded bars pull the average toward their price; quiet bars barely move it\. Read like any moving average — price above is strength, below is weakness\. Against a plain [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma') of the same window it leads on high\-volume moves and lags on low\-volume drift, so the gap between the two lines measures how volume\-confirmed a move is\. It has no attributable inventor — charting\-package folklore — and every published definition agrees, so there is no competing variant\.

```csharp
public static TechnicalAnalysis.Functions.VwmaResult Vwma(double[] real, double[] volume, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(double[],double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(double[],double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the weighting window \(default 30; range 1\.\.100000\)\.

#### Returns
[VwmaResult](VwmaResult.md 'TechnicalAnalysis\.Functions\.VwmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int)'></a>

## TAMath\.Vwma\(int, int, double\[\], double\[\], int\) Method

Volume Weighted Moving Average: the mean price over a trailing window of `timePeriod` bars, each bar weighted by its own volume\. Heavily traded bars pull the average toward their price; quiet bars barely move it\. Read like any moving average — price above is strength, below is weakness\. Against a plain [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma') of the same window it leads on high\-volume moves and lags on low\-volume drift, so the gap between the two lines measures how volume\-confirmed a move is\. It has no attributable inventor — charting\-package folklore — and every published definition agrees, so there is no competing variant\.

```csharp
public static TechnicalAnalysis.Functions.VwmaResult Vwma(int startIdx, int endIdx, double[] real, double[] volume, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the weighting window \(default 30; range 1\.\.100000\)\.

#### Returns
[VwmaResult](VwmaResult.md 'TechnicalAnalysis\.Functions\.VwmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int)'></a>

## TAMath\.Vwma\(int, int, float\[\], float\[\], int\) Method

Volume Weighted Moving Average: the mean price over a trailing window of `timePeriod` bars, each bar weighted by its own volume\. Heavily traded bars pull the average toward their price; quiet bars barely move it\. Read like any moving average — price above is strength, below is weakness\. Against a plain [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma') of the same window it leads on high\-volume moves and lags on low\-volume drift, so the gap between the two lines measures how volume\-confirmed a move is\. It has no attributable inventor — charting\-package folklore — and every published definition agrees, so there is no competing variant\.

```csharp
public static TechnicalAnalysis.Functions.VwmaResult Vwma(int startIdx, int endIdx, float[] real, float[] volume, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwma(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the weighting window \(default 30; range 1\.\.100000\)\.

#### Returns
[VwmaResult](VwmaResult.md 'TechnicalAnalysis\.Functions\.VwmaResult')  
The values, from the bar `BegIdx`\.