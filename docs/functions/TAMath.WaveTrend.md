#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.WaveTrend Method

| Overloads | |
| :--- | :--- |
| [WaveTrend\(double\[\], double\[\], double\[\], int, int, int\)](TAMath.WaveTrend.md#TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.WaveTrend\(double\[\], double\[\], double\[\], int, int, int\)') | WaveTrend Oscillator: how far the typical price sits from its own exponential average, divided by an exponential average of that distance and by Lambert's CCI constant, then smoothed\. The reading is the plain stochastic's complaint answered a different way — rather than bounding the oscillator by construction, it scales it by how far price has recently been travelling, so the same numeric level means the same thing in a quiet market and a fast one\. The oscillator line and its short simple average cross; the crossings that matter are the ones beyond the extremes, which the author draws at ±53 and ±60\. |
| [WaveTrend\(int, int, double\[\], double\[\], double\[\], int, int, int\)](TAMath.WaveTrend.md#TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.WaveTrend\(int, int, double\[\], double\[\], double\[\], int, int, int\)') | WaveTrend Oscillator: how far the typical price sits from its own exponential average, divided by an exponential average of that distance and by Lambert's CCI constant, then smoothed\. The reading is the plain stochastic's complaint answered a different way — rather than bounding the oscillator by construction, it scales it by how far price has recently been travelling, so the same numeric level means the same thing in a quiet market and a fast one\. The oscillator line and its short simple average cross; the crossings that matter are the ones beyond the extremes, which the author draws at ±53 and ±60\. |
| [WaveTrend\(int, int, float\[\], float\[\], float\[\], int, int, int\)](TAMath.WaveTrend.md#TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.WaveTrend\(int, int, float\[\], float\[\], float\[\], int, int, int\)') | WaveTrend Oscillator: how far the typical price sits from its own exponential average, divided by an exponential average of that distance and by Lambert's CCI constant, then smoothed\. The reading is the plain stochastic's complaint answered a different way — rather than bounding the oscillator by construction, it scales it by how far price has recently been travelling, so the same numeric level means the same thing in a quiet market and a fast one\. The oscillator line and its short simple average cross; the crossings that matter are the ones beyond the extremes, which the author draws at ±53 and ±60\. |

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int)'></a>

## TAMath\.WaveTrend\(double\[\], double\[\], double\[\], int, int, int\) Method

WaveTrend Oscillator: how far the typical price sits from its own exponential average, divided by an exponential average of that distance and by Lambert's CCI constant, then smoothed\. The reading is the plain stochastic's complaint answered a different way — rather than bounding the oscillator by construction, it scales it by how far price has recently been travelling, so the same numeric level means the same thing in a quiet market and a fast one\. The oscillator line and its short simple average cross; the crossings that matter are the ones beyond the extremes, which the author draws at ±53 and ±60\.

```csharp
public static TechnicalAnalysis.Functions.WaveTrendResult WaveTrend(double[] high, double[] low, double[] close, int channelPeriod=10, int averagePeriod=21, int signalPeriod=4);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int).channelPeriod'></a>

`channelPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the price channel, used by both the average and the deviation \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int).averagePeriod'></a>

`averagePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing for the oscillator line \(default 21; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(double[],double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average making the signal line \(default 4; range 1\.\.100000\)\.

#### Returns
[WaveTrendResult](WaveTrendResult.md 'TechnicalAnalysis\.Functions\.WaveTrendResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int)'></a>

## TAMath\.WaveTrend\(int, int, double\[\], double\[\], double\[\], int, int, int\) Method

WaveTrend Oscillator: how far the typical price sits from its own exponential average, divided by an exponential average of that distance and by Lambert's CCI constant, then smoothed\. The reading is the plain stochastic's complaint answered a different way — rather than bounding the oscillator by construction, it scales it by how far price has recently been travelling, so the same numeric level means the same thing in a quiet market and a fast one\. The oscillator line and its short simple average cross; the crossings that matter are the ones beyond the extremes, which the author draws at ±53 and ±60\.

```csharp
public static TechnicalAnalysis.Functions.WaveTrendResult WaveTrend(int startIdx, int endIdx, double[] high, double[] low, double[] close, int channelPeriod=10, int averagePeriod=21, int signalPeriod=4);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).channelPeriod'></a>

`channelPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the price channel, used by both the average and the deviation \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).averagePeriod'></a>

`averagePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing for the oscillator line \(default 21; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,double[],double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average making the signal line \(default 4; range 1\.\.100000\)\.

#### Returns
[WaveTrendResult](WaveTrendResult.md 'TechnicalAnalysis\.Functions\.WaveTrendResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int)'></a>

## TAMath\.WaveTrend\(int, int, float\[\], float\[\], float\[\], int, int, int\) Method

WaveTrend Oscillator: how far the typical price sits from its own exponential average, divided by an exponential average of that distance and by Lambert's CCI constant, then smoothed\. The reading is the plain stochastic's complaint answered a different way — rather than bounding the oscillator by construction, it scales it by how far price has recently been travelling, so the same numeric level means the same thing in a quiet market and a fast one\. The oscillator line and its short simple average cross; the crossings that matter are the ones beyond the extremes, which the author draws at ±53 and ±60\.

```csharp
public static TechnicalAnalysis.Functions.WaveTrendResult WaveTrend(int startIdx, int endIdx, float[] high, float[] low, float[] close, int channelPeriod=10, int averagePeriod=21, int signalPeriod=4);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).channelPeriod'></a>

`channelPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the price channel, used by both the average and the deviation \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).averagePeriod'></a>

`averagePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing for the oscillator line \(default 21; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.WaveTrend(int,int,float[],float[],float[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the simple average making the signal line \(default 4; range 1\.\.100000\)\.

#### Returns
[WaveTrendResult](WaveTrendResult.md 'TechnicalAnalysis\.Functions\.WaveTrendResult')  
The values, from the bar `BegIdx`\.