#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Vortex Method

| Overloads | |
| :--- | :--- |
| [Vortex\(double\[\], double\[\], double\[\], int\)](TAMath.Vortex.md#TechnicalAnalysis.Functions.TAMath.Vortex(double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vortex\(double\[\], double\[\], double\[\], int\)') | Vortex Indicator: Etienne Botes and Douglas Siepman's two\-line trend indicator \(\<i\>Technical Analysis of Stocks &amp; Commodities\</i\> 28:1, January 2010\)\. Positive and negative "vortex movement" — the reach from today's high to yesterday's low and from today's low to yesterday's high — each summed over the period and normalized by the summed true range\. A \+VI line crossing above −VI is the bullish signal the authors describe; the two lines are conventionally plotted together\. |
| [Vortex\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.Vortex.md#TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vortex\(int, int, double\[\], double\[\], double\[\], int\)') | Vortex Indicator: Etienne Botes and Douglas Siepman's two\-line trend indicator \(\<i\>Technical Analysis of Stocks &amp; Commodities\</i\> 28:1, January 2010\)\. Positive and negative "vortex movement" — the reach from today's high to yesterday's low and from today's low to yesterday's high — each summed over the period and normalized by the summed true range\. A \+VI line crossing above −VI is the bullish signal the authors describe; the two lines are conventionally plotted together\. |
| [Vortex\(int, int, float\[\], float\[\], float\[\], int\)](TAMath.Vortex.md#TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vortex\(int, int, float\[\], float\[\], float\[\], int\)') | Vortex Indicator: Etienne Botes and Douglas Siepman's two\-line trend indicator \(\<i\>Technical Analysis of Stocks &amp; Commodities\</i\> 28:1, January 2010\)\. Positive and negative "vortex movement" — the reach from today's high to yesterday's low and from today's low to yesterday's high — each summed over the period and normalized by the summed true range\. A \+VI line crossing above −VI is the bullish signal the authors describe; the two lines are conventionally plotted together\. |

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(double[],double[],double[],int)'></a>

## TAMath\.Vortex\(double\[\], double\[\], double\[\], int\) Method

Vortex Indicator: Etienne Botes and Douglas Siepman's two\-line trend indicator \(\<i\>Technical Analysis of Stocks &amp; Commodities\</i\> 28:1, January 2010\)\. Positive and negative "vortex movement" — the reach from today's high to yesterday's low and from today's low to yesterday's high — each summed over the period and normalized by the summed true range\. A \+VI line crossing above −VI is the bullish signal the authors describe; the two lines are conventionally plotted together\.

```csharp
public static TechnicalAnalysis.Functions.VortexResult Vortex(double[] high, double[] low, double[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the rolling sums \(default 14; range 1\.\.100000\)\.

#### Returns
[VortexResult](VortexResult.md 'TechnicalAnalysis\.Functions\.VortexResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int)'></a>

## TAMath\.Vortex\(int, int, double\[\], double\[\], double\[\], int\) Method

Vortex Indicator: Etienne Botes and Douglas Siepman's two\-line trend indicator \(\<i\>Technical Analysis of Stocks &amp; Commodities\</i\> 28:1, January 2010\)\. Positive and negative "vortex movement" — the reach from today's high to yesterday's low and from today's low to yesterday's high — each summed over the period and normalized by the summed true range\. A \+VI line crossing above −VI is the bullish signal the authors describe; the two lines are conventionally plotted together\.

```csharp
public static TechnicalAnalysis.Functions.VortexResult Vortex(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the rolling sums \(default 14; range 1\.\.100000\)\.

#### Returns
[VortexResult](VortexResult.md 'TechnicalAnalysis\.Functions\.VortexResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int)'></a>

## TAMath\.Vortex\(int, int, float\[\], float\[\], float\[\], int\) Method

Vortex Indicator: Etienne Botes and Douglas Siepman's two\-line trend indicator \(\<i\>Technical Analysis of Stocks &amp; Commodities\</i\> 28:1, January 2010\)\. Positive and negative "vortex movement" — the reach from today's high to yesterday's low and from today's low to yesterday's high — each summed over the period and normalized by the summed true range\. A \+VI line crossing above −VI is the bullish signal the authors describe; the two lines are conventionally plotted together\.

```csharp
public static TechnicalAnalysis.Functions.VortexResult Vortex(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Vortex(int,int,float[],float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the rolling sums \(default 14; range 1\.\.100000\)\.

#### Returns
[VortexResult](VortexResult.md 'TechnicalAnalysis\.Functions\.VortexResult')  
The values, from the bar `BegIdx`\.