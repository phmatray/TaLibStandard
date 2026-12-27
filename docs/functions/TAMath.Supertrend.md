#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Supertrend Method

| Overloads | |
| :--- | :--- |
| [Supertrend\(double\[\], double\[\], double\[\], int, double\)](TAMath.Supertrend.md#TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Supertrend\(double\[\], double\[\], double\[\], int, double\)') | An ATR\-scaled trailing band that follows price on one side at a time and flips to the other side when the close breaks through it\. The trend rides the lower band while it is up and the upper band while it is down, so the line is usually below price in an uptrend and above it in a downtrend, and the flip is the signal\. Attributed to Olivier Seban\. |
| [Supertrend\(int, int, double\[\], double\[\], double\[\], int, double\)](TAMath.Supertrend.md#TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Supertrend\(int, int, double\[\], double\[\], double\[\], int, double\)') | An ATR\-scaled trailing band that follows price on one side at a time and flips to the other side when the close breaks through it\. The trend rides the lower band while it is up and the upper band while it is down, so the line is usually below price in an uptrend and above it in a downtrend, and the flip is the signal\. Attributed to Olivier Seban\. |
| [Supertrend\(int, int, float\[\], float\[\], float\[\], int, double\)](TAMath.Supertrend.md#TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Supertrend\(int, int, float\[\], float\[\], float\[\], int, double\)') | An ATR\-scaled trailing band that follows price on one side at a time and flips to the other side when the close breaks through it\. The trend rides the lower band while it is up and the upper band while it is down, so the line is usually below price in an uptrend and above it in a downtrend, and the flip is the signal\. Attributed to Olivier Seban\. |

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double)'></a>

## TAMath\.Supertrend\(double\[\], double\[\], double\[\], int, double\) Method

An ATR\-scaled trailing band that follows price on one side at a time and flips to the other side when the close breaks through it\. The trend rides the lower band while it is up and the upper band while it is down, so the line is usually below price in an uptrend and above it in a downtrend, and the flip is the signal\. Attributed to Olivier Seban\.

```csharp
public static TechnicalAnalysis.Functions.SupertrendResult Supertrend(double[] high, double[] low, double[] close, int timePeriod=10, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(double[],double[],double[],int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to set the band width \(default 3; minimum 0\)\.

#### Returns
[SupertrendResult](SupertrendResult.md 'TechnicalAnalysis\.Functions\.SupertrendResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double)'></a>

## TAMath\.Supertrend\(int, int, double\[\], double\[\], double\[\], int, double\) Method

An ATR\-scaled trailing band that follows price on one side at a time and flips to the other side when the close breaks through it\. The trend rides the lower band while it is up and the upper band while it is down, so the line is usually below price in an uptrend and above it in a downtrend, and the flip is the signal\. Attributed to Olivier Seban\.

```csharp
public static TechnicalAnalysis.Functions.SupertrendResult Supertrend(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=10, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,double[],double[],double[],int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to set the band width \(default 3; minimum 0\)\.

#### Returns
[SupertrendResult](SupertrendResult.md 'TechnicalAnalysis\.Functions\.SupertrendResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double)'></a>

## TAMath\.Supertrend\(int, int, float\[\], float\[\], float\[\], int, double\) Method

An ATR\-scaled trailing band that follows price on one side at a time and flips to the other side when the close breaks through it\. The trend rides the lower band while it is up and the upper band while it is down, so the line is usually below price in an uptrend and above it in a downtrend, and the flip is the signal\. Attributed to Olivier Seban\.

```csharp
public static TechnicalAnalysis.Functions.SupertrendResult Supertrend(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=10, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Supertrend(int,int,float[],float[],float[],int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range to set the band width \(default 3; minimum 0\)\.

#### Returns
[SupertrendResult](SupertrendResult.md 'TechnicalAnalysis\.Functions\.SupertrendResult')  
The values, from the bar `BegIdx`\.