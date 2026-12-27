#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Chop Method

| Overloads | |
| :--- | :--- |
| [Chop\(double\[\], double\[\], double\[\], int\)](TAMath.Chop.md#TechnicalAnalysis.Functions.TAMath.Chop(double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Chop\(double\[\], double\[\], double\[\], int\)') | Choppiness Index: a trend\-versus\-consolidation gauge, the true range travelled over a window against the height of the box its bars span\. Devised by Bill Dreiss\. Log\-scaled so that a straight run reads 0 and bars that each fill the whole box read 100\. Like ADX and VHF it measures whether the market is trending, not in which direction: low values mean a directional run, high values sideways chop\. |
| [Chop\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.Chop.md#TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Chop\(int, int, double\[\], double\[\], double\[\], int\)') | Choppiness Index: a trend\-versus\-consolidation gauge, the true range travelled over a window against the height of the box its bars span\. Devised by Bill Dreiss\. Log\-scaled so that a straight run reads 0 and bars that each fill the whole box read 100\. Like ADX and VHF it measures whether the market is trending, not in which direction: low values mean a directional run, high values sideways chop\. |
| [Chop\(int, int, float\[\], float\[\], float\[\], int\)](TAMath.Chop.md#TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Chop\(int, int, float\[\], float\[\], float\[\], int\)') | Choppiness Index: a trend\-versus\-consolidation gauge, the true range travelled over a window against the height of the box its bars span\. Devised by Bill Dreiss\. Log\-scaled so that a straight run reads 0 and bars that each fill the whole box read 100\. Like ADX and VHF it measures whether the market is trending, not in which direction: low values mean a directional run, high values sideways chop\. |

<a name='TechnicalAnalysis.Functions.TAMath.Chop(double[],double[],double[],int)'></a>

## TAMath\.Chop\(double\[\], double\[\], double\[\], int\) Method

Choppiness Index: a trend\-versus\-consolidation gauge, the true range travelled over a window against the height of the box its bars span\. Devised by Bill Dreiss\. Log\-scaled so that a straight run reads 0 and bars that each fill the whole box read 100\. Like ADX and VHF it measures whether the market is trending, not in which direction: low values mean a directional run, high values sideways chop\.

```csharp
public static TechnicalAnalysis.Functions.ChopResult Chop(double[] high, double[] low, double[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Chop(double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 14; range 2\.\.100000\)\.

#### Returns
[ChopResult](ChopResult.md 'TechnicalAnalysis\.Functions\.ChopResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int)'></a>

## TAMath\.Chop\(int, int, double\[\], double\[\], double\[\], int\) Method

Choppiness Index: a trend\-versus\-consolidation gauge, the true range travelled over a window against the height of the box its bars span\. Devised by Bill Dreiss\. Log\-scaled so that a straight run reads 0 and bars that each fill the whole box read 100\. Like ADX and VHF it measures whether the market is trending, not in which direction: low values mean a directional run, high values sideways chop\.

```csharp
public static TechnicalAnalysis.Functions.ChopResult Chop(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 14; range 2\.\.100000\)\.

#### Returns
[ChopResult](ChopResult.md 'TechnicalAnalysis\.Functions\.ChopResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int)'></a>

## TAMath\.Chop\(int, int, float\[\], float\[\], float\[\], int\) Method

Choppiness Index: a trend\-versus\-consolidation gauge, the true range travelled over a window against the height of the box its bars span\. Devised by Bill Dreiss\. Log\-scaled so that a straight run reads 0 and bars that each fill the whole box read 100\. Like ADX and VHF it measures whether the market is trending, not in which direction: low values mean a directional run, high values sideways chop\.

```csharp
public static TechnicalAnalysis.Functions.ChopResult Chop(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Chop(int,int,float[],float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 14; range 2\.\.100000\)\.

#### Returns
[ChopResult](ChopResult.md 'TechnicalAnalysis\.Functions\.ChopResult')  
The values, from the bar `BegIdx`\.