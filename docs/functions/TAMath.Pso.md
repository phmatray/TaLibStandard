#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Pso Method

| Overloads | |
| :--- | :--- |
| [Pso\(double\[\], double\[\], double\[\], int, int\)](TAMath.Pso.md#TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Pso\(double\[\], double\[\], double\[\], int, int\)') | Premier Stochastic Oscillator: a short\-period Fast %K, recentred on zero and rescaled, double\-smoothed and then squashed into the range \-1 to \+1\. Leibfarth's reading is that the plain stochastic spends most of its life pinned at one end or the other, so the extremes stop meaning anything; the two exponential passes strip the bar\-to\-bar noise out of it, and the squash gives back a scale on which the extremes are rare again\. Readings beyond ±0\.9 are the extremes, and ±0\.2 the band Leibfarth watches for the crossing back toward the middle\. |
| [Pso\(int, int, double\[\], double\[\], double\[\], int, int\)](TAMath.Pso.md#TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Pso\(int, int, double\[\], double\[\], double\[\], int, int\)') | Premier Stochastic Oscillator: a short\-period Fast %K, recentred on zero and rescaled, double\-smoothed and then squashed into the range \-1 to \+1\. Leibfarth's reading is that the plain stochastic spends most of its life pinned at one end or the other, so the extremes stop meaning anything; the two exponential passes strip the bar\-to\-bar noise out of it, and the squash gives back a scale on which the extremes are rare again\. Readings beyond ±0\.9 are the extremes, and ±0\.2 the band Leibfarth watches for the crossing back toward the middle\. |
| [Pso\(int, int, float\[\], float\[\], float\[\], int, int\)](TAMath.Pso.md#TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Pso\(int, int, float\[\], float\[\], float\[\], int, int\)') | Premier Stochastic Oscillator: a short\-period Fast %K, recentred on zero and rescaled, double\-smoothed and then squashed into the range \-1 to \+1\. Leibfarth's reading is that the plain stochastic spends most of its life pinned at one end or the other, so the extremes stop meaning anything; the two exponential passes strip the bar\-to\-bar noise out of it, and the squash gives back a scale on which the extremes are rare again\. Readings beyond ±0\.9 are the extremes, and ±0\.2 the band Leibfarth watches for the crossing back toward the middle\. |

<a name='TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int)'></a>

## TAMath\.Pso\(double\[\], double\[\], double\[\], int, int\) Method

Premier Stochastic Oscillator: a short\-period Fast %K, recentred on zero and rescaled, double\-smoothed and then squashed into the range \-1 to \+1\. Leibfarth's reading is that the plain stochastic spends most of its life pinned at one end or the other, so the extremes stop meaning anything; the two exponential passes strip the bar\-to\-bar noise out of it, and the squash gives back a scale on which the extremes are rare again\. Readings beyond ±0\.9 are the extremes, and ±0\.2 the band Leibfarth watches for the crossing back toward the middle\.

```csharp
public static TechnicalAnalysis.Functions.PsoResult Pso(double[] high, double[] low, double[] close, int fastKPeriod=8, int emaPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Time period for building the Fast\-K line \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(double[],double[],double[],int,int).emaPeriod'></a>

`emaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of each of the two smoothing passes \(default 5; range 1\.\.100000\)\.

#### Returns
[PsoResult](PsoResult.md 'TechnicalAnalysis\.Functions\.PsoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int)'></a>

## TAMath\.Pso\(int, int, double\[\], double\[\], double\[\], int, int\) Method

Premier Stochastic Oscillator: a short\-period Fast %K, recentred on zero and rescaled, double\-smoothed and then squashed into the range \-1 to \+1\. Leibfarth's reading is that the plain stochastic spends most of its life pinned at one end or the other, so the extremes stop meaning anything; the two exponential passes strip the bar\-to\-bar noise out of it, and the squash gives back a scale on which the extremes are rare again\. Readings beyond ±0\.9 are the extremes, and ±0\.2 the band Leibfarth watches for the crossing back toward the middle\.

```csharp
public static TechnicalAnalysis.Functions.PsoResult Pso(int startIdx, int endIdx, double[] high, double[] low, double[] close, int fastKPeriod=8, int emaPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Time period for building the Fast\-K line \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,double[],double[],double[],int,int).emaPeriod'></a>

`emaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of each of the two smoothing passes \(default 5; range 1\.\.100000\)\.

#### Returns
[PsoResult](PsoResult.md 'TechnicalAnalysis\.Functions\.PsoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int)'></a>

## TAMath\.Pso\(int, int, float\[\], float\[\], float\[\], int, int\) Method

Premier Stochastic Oscillator: a short\-period Fast %K, recentred on zero and rescaled, double\-smoothed and then squashed into the range \-1 to \+1\. Leibfarth's reading is that the plain stochastic spends most of its life pinned at one end or the other, so the extremes stop meaning anything; the two exponential passes strip the bar\-to\-bar noise out of it, and the squash gives back a scale on which the extremes are rare again\. Readings beyond ±0\.9 are the extremes, and ±0\.2 the band Leibfarth watches for the crossing back toward the middle\.

```csharp
public static TechnicalAnalysis.Functions.PsoResult Pso(int startIdx, int endIdx, float[] high, float[] low, float[] close, int fastKPeriod=8, int emaPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Time period for building the Fast\-K line \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pso(int,int,float[],float[],float[],int,int).emaPeriod'></a>

`emaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of each of the two smoothing passes \(default 5; range 1\.\.100000\)\.

#### Returns
[PsoResult](PsoResult.md 'TechnicalAnalysis\.Functions\.PsoResult')  
The values, from the bar `BegIdx`\.