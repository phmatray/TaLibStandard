#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Kvo Method

| Overloads | |
| :--- | :--- |
| [Kvo\(double\[\], double\[\], double\[\], double\[\], int, int, int\)](TAMath.Kvo.md#TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kvo\(double\[\], double\[\], double\[\], double\[\], int, int, int\)') | Klinger Volume Oscillator: each bar's volume is signed by the direction of its high\-low\-close sum and weighted by where the bar's own range sits inside the cumulative range of the current trend run, then the resulting volume force is smoothed twice and differenced\. Klinger's reading is that volume alone says how much trading happened but not what it accomplished, so he scales it by the share of the trend's accumulated range that this bar actually covered\. The oscillator crosses zero as the balance of that force changes hands, and crosses its own trigger line earlier\. |
| [Kvo\(int, int, double\[\], double\[\], double\[\], double\[\], int, int, int\)](TAMath.Kvo.md#TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kvo\(int, int, double\[\], double\[\], double\[\], double\[\], int, int, int\)') | Klinger Volume Oscillator: each bar's volume is signed by the direction of its high\-low\-close sum and weighted by where the bar's own range sits inside the cumulative range of the current trend run, then the resulting volume force is smoothed twice and differenced\. Klinger's reading is that volume alone says how much trading happened but not what it accomplished, so he scales it by the share of the trend's accumulated range that this bar actually covered\. The oscillator crosses zero as the balance of that force changes hands, and crosses its own trigger line earlier\. |
| [Kvo\(int, int, float\[\], float\[\], float\[\], float\[\], int, int, int\)](TAMath.Kvo.md#TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kvo\(int, int, float\[\], float\[\], float\[\], float\[\], int, int, int\)') | Klinger Volume Oscillator: each bar's volume is signed by the direction of its high\-low\-close sum and weighted by where the bar's own range sits inside the cumulative range of the current trend run, then the resulting volume force is smoothed twice and differenced\. Klinger's reading is that volume alone says how much trading happened but not what it accomplished, so he scales it by the share of the trend's accumulated range that this bar actually covered\. The oscillator crosses zero as the balance of that force changes hands, and crosses its own trigger line earlier\. |

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int)'></a>

## TAMath\.Kvo\(double\[\], double\[\], double\[\], double\[\], int, int, int\) Method

Klinger Volume Oscillator: each bar's volume is signed by the direction of its high\-low\-close sum and weighted by where the bar's own range sits inside the cumulative range of the current trend run, then the resulting volume force is smoothed twice and differenced\. Klinger's reading is that volume alone says how much trading happened but not what it accomplished, so he scales it by the share of the trend's accumulated range that this bar actually covered\. The oscillator crosses zero as the balance of that force changes hands, and crosses its own trigger line earlier\.

```csharp
public static TechnicalAnalysis.Functions.KvoResult Kvo(double[] high, double[] low, double[] close, double[] volume, int fastPeriod=34, int slowPeriod=55, int signalPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the faster smoothing of the volume force \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slower smoothing of the volume force \(default 55; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(double[],double[],double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the trigger line \(default 13; range 2\.\.100000\)\.

#### Returns
[KvoResult](KvoResult.md 'TechnicalAnalysis\.Functions\.KvoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int)'></a>

## TAMath\.Kvo\(int, int, double\[\], double\[\], double\[\], double\[\], int, int, int\) Method

Klinger Volume Oscillator: each bar's volume is signed by the direction of its high\-low\-close sum and weighted by where the bar's own range sits inside the cumulative range of the current trend run, then the resulting volume force is smoothed twice and differenced\. Klinger's reading is that volume alone says how much trading happened but not what it accomplished, so he scales it by the share of the trend's accumulated range that this bar actually covered\. The oscillator crosses zero as the balance of that force changes hands, and crosses its own trigger line earlier\.

```csharp
public static TechnicalAnalysis.Functions.KvoResult Kvo(int startIdx, int endIdx, double[] high, double[] low, double[] close, double[] volume, int fastPeriod=34, int slowPeriod=55, int signalPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the faster smoothing of the volume force \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slower smoothing of the volume force \(default 55; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the trigger line \(default 13; range 2\.\.100000\)\.

#### Returns
[KvoResult](KvoResult.md 'TechnicalAnalysis\.Functions\.KvoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int)'></a>

## TAMath\.Kvo\(int, int, float\[\], float\[\], float\[\], float\[\], int, int, int\) Method

Klinger Volume Oscillator: each bar's volume is signed by the direction of its high\-low\-close sum and weighted by where the bar's own range sits inside the cumulative range of the current trend run, then the resulting volume force is smoothed twice and differenced\. Klinger's reading is that volume alone says how much trading happened but not what it accomplished, so he scales it by the share of the trend's accumulated range that this bar actually covered\. The oscillator crosses zero as the balance of that force changes hands, and crosses its own trigger line earlier\.

```csharp
public static TechnicalAnalysis.Functions.KvoResult Kvo(int startIdx, int endIdx, float[] high, float[] low, float[] close, float[] volume, int fastPeriod=34, int slowPeriod=55, int signalPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume series\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the faster smoothing of the volume force \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slower smoothing of the volume force \(default 55; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kvo(int,int,float[],float[],float[],float[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the trigger line \(default 13; range 2\.\.100000\)\.

#### Returns
[KvoResult](KvoResult.md 'TechnicalAnalysis\.Functions\.KvoResult')  
The values, from the bar `BegIdx`\.