#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cmf Method

| Overloads | |
| :--- | :--- |
| [Cmf\(double\[\], double\[\], double\[\], double\[\], int\)](TAMath.Cmf.md#TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmf\(double\[\], double\[\], double\[\], double\[\], int\)') | Chaikin Money Flow: over a trailing window of `timePeriod` bars, the sum of each bar's money flow volume divided by the sum of its volume\. The result is a ratio in `[-1, +1]`\. A bar's money flow volume is its volume scaled by where the close sat inside the bar's range: a close at the high contributes the full volume, a close at the low contributes minus the full volume, and a close at the midpoint contributes nothing\. Summing that over a window and dividing by the window's volume answers "over these N bars, what share of the traded volume closed near the top of its range?" Above zero is accumulation, below zero is distribution, and the distance from zero measures conviction\. Because the divisor is the window's own volume, the output is comparable across instruments and across time in a way a raw accumulation total is not\. Created by Marc Chaikin, who also authored the [AD](https://ta-lib.org/functions/ad 'https://ta\-lib\.org/functions/ad') line this shares its per\-bar multiplier with\. CMF is that same multiplier summed over a fixed window and normalised, where AD accumulates it from the start of the series without bound\. |
| [Cmf\(int, int, double\[\], double\[\], double\[\], double\[\], int\)](TAMath.Cmf.md#TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmf\(int, int, double\[\], double\[\], double\[\], double\[\], int\)') | Chaikin Money Flow: over a trailing window of `timePeriod` bars, the sum of each bar's money flow volume divided by the sum of its volume\. The result is a ratio in `[-1, +1]`\. A bar's money flow volume is its volume scaled by where the close sat inside the bar's range: a close at the high contributes the full volume, a close at the low contributes minus the full volume, and a close at the midpoint contributes nothing\. Summing that over a window and dividing by the window's volume answers "over these N bars, what share of the traded volume closed near the top of its range?" Above zero is accumulation, below zero is distribution, and the distance from zero measures conviction\. Because the divisor is the window's own volume, the output is comparable across instruments and across time in a way a raw accumulation total is not\. Created by Marc Chaikin, who also authored the [AD](https://ta-lib.org/functions/ad 'https://ta\-lib\.org/functions/ad') line this shares its per\-bar multiplier with\. CMF is that same multiplier summed over a fixed window and normalised, where AD accumulates it from the start of the series without bound\. |
| [Cmf\(int, int, float\[\], float\[\], float\[\], float\[\], int\)](TAMath.Cmf.md#TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmf\(int, int, float\[\], float\[\], float\[\], float\[\], int\)') | Chaikin Money Flow: over a trailing window of `timePeriod` bars, the sum of each bar's money flow volume divided by the sum of its volume\. The result is a ratio in `[-1, +1]`\. A bar's money flow volume is its volume scaled by where the close sat inside the bar's range: a close at the high contributes the full volume, a close at the low contributes minus the full volume, and a close at the midpoint contributes nothing\. Summing that over a window and dividing by the window's volume answers "over these N bars, what share of the traded volume closed near the top of its range?" Above zero is accumulation, below zero is distribution, and the distance from zero measures conviction\. Because the divisor is the window's own volume, the output is comparable across instruments and across time in a way a raw accumulation total is not\. Created by Marc Chaikin, who also authored the [AD](https://ta-lib.org/functions/ad 'https://ta\-lib\.org/functions/ad') line this shares its per\-bar multiplier with\. CMF is that same multiplier summed over a fixed window and normalised, where AD accumulates it from the start of the series without bound\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int)'></a>

## TAMath\.Cmf\(double\[\], double\[\], double\[\], double\[\], int\) Method

Chaikin Money Flow: over a trailing window of `timePeriod` bars, the sum of each bar's money flow volume divided by the sum of its volume\. The result is a ratio in `[-1, +1]`\. A bar's money flow volume is its volume scaled by where the close sat inside the bar's range: a close at the high contributes the full volume, a close at the low contributes minus the full volume, and a close at the midpoint contributes nothing\. Summing that over a window and dividing by the window's volume answers "over these N bars, what share of the traded volume closed near the top of its range?" Above zero is accumulation, below zero is distribution, and the distance from zero measures conviction\. Because the divisor is the window's own volume, the output is comparable across instruments and across time in a way a raw accumulation total is not\. Created by Marc Chaikin, who also authored the [AD](https://ta-lib.org/functions/ad 'https://ta\-lib\.org/functions/ad') line this shares its per\-bar multiplier with\. CMF is that same multiplier summed over a fixed window and normalised, where AD accumulates it from the start of the series without bound\.

```csharp
public static TechnicalAnalysis.Functions.CmfResult Cmf(double[] high, double[] low, double[] close, double[] volume, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(double[],double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 20; range 2\.\.100000\)\.

#### Returns
[CmfResult](CmfResult.md 'TechnicalAnalysis\.Functions\.CmfResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int)'></a>

## TAMath\.Cmf\(int, int, double\[\], double\[\], double\[\], double\[\], int\) Method

Chaikin Money Flow: over a trailing window of `timePeriod` bars, the sum of each bar's money flow volume divided by the sum of its volume\. The result is a ratio in `[-1, +1]`\. A bar's money flow volume is its volume scaled by where the close sat inside the bar's range: a close at the high contributes the full volume, a close at the low contributes minus the full volume, and a close at the midpoint contributes nothing\. Summing that over a window and dividing by the window's volume answers "over these N bars, what share of the traded volume closed near the top of its range?" Above zero is accumulation, below zero is distribution, and the distance from zero measures conviction\. Because the divisor is the window's own volume, the output is comparable across instruments and across time in a way a raw accumulation total is not\. Created by Marc Chaikin, who also authored the [AD](https://ta-lib.org/functions/ad 'https://ta\-lib\.org/functions/ad') line this shares its per\-bar multiplier with\. CMF is that same multiplier summed over a fixed window and normalised, where AD accumulates it from the start of the series without bound\.

```csharp
public static TechnicalAnalysis.Functions.CmfResult Cmf(int startIdx, int endIdx, double[] high, double[] low, double[] close, double[] volume, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,double[],double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 20; range 2\.\.100000\)\.

#### Returns
[CmfResult](CmfResult.md 'TechnicalAnalysis\.Functions\.CmfResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int)'></a>

## TAMath\.Cmf\(int, int, float\[\], float\[\], float\[\], float\[\], int\) Method

Chaikin Money Flow: over a trailing window of `timePeriod` bars, the sum of each bar's money flow volume divided by the sum of its volume\. The result is a ratio in `[-1, +1]`\. A bar's money flow volume is its volume scaled by where the close sat inside the bar's range: a close at the high contributes the full volume, a close at the low contributes minus the full volume, and a close at the midpoint contributes nothing\. Summing that over a window and dividing by the window's volume answers "over these N bars, what share of the traded volume closed near the top of its range?" Above zero is accumulation, below zero is distribution, and the distance from zero measures conviction\. Because the divisor is the window's own volume, the output is comparable across instruments and across time in a way a raw accumulation total is not\. Created by Marc Chaikin, who also authored the [AD](https://ta-lib.org/functions/ad 'https://ta\-lib\.org/functions/ad') line this shares its per\-bar multiplier with\. CMF is that same multiplier summed over a fixed window and normalised, where AD accumulates it from the start of the series without bound\.

```csharp
public static TechnicalAnalysis.Functions.CmfResult Cmf(int startIdx, int endIdx, float[] high, float[] low, float[] close, float[] volume, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmf(int,int,float[],float[],float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 20; range 2\.\.100000\)\.

#### Returns
[CmfResult](CmfResult.md 'TechnicalAnalysis\.Functions\.CmfResult')  
The values, from the bar `BegIdx`\.