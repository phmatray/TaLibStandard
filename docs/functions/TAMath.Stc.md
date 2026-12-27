#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Stc Method

| Overloads | |
| :--- | :--- |
| [Stc\(double\[\], int, int, int\)](TAMath.Stc.md#TechnicalAnalysis.Functions.TAMath.Stc(double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Stc\(double\[\], int, int, int\)') | Schaff Trend Cycle \(Doug Schaff\): a MACD line passed twice through a stochastic, each pass smoothed by half\. Bounded 0 to 100, read against 25 and 75: turning up from below 25 is bullish, turning down from above 75 bearish\. |
| [Stc\(int, int, double\[\], int, int, int\)](TAMath.Stc.md#TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Stc\(int, int, double\[\], int, int, int\)') | Schaff Trend Cycle \(Doug Schaff\): a MACD line passed twice through a stochastic, each pass smoothed by half\. Bounded 0 to 100, read against 25 and 75: turning up from below 25 is bullish, turning down from above 75 bearish\. |
| [Stc\(int, int, float\[\], int, int, int\)](TAMath.Stc.md#TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Stc\(int, int, float\[\], int, int, int\)') | Schaff Trend Cycle \(Doug Schaff\): a MACD line passed twice through a stochastic, each pass smoothed by half\. Bounded 0 to 100, read against 25 and 75: turning up from below 25 is bullish, turning down from above 75 bearish\. |

<a name='TechnicalAnalysis.Functions.TAMath.Stc(double[],int,int,int)'></a>

## TAMath\.Stc\(double\[\], int, int, int\) Method

Schaff Trend Cycle \(Doug Schaff\): a MACD line passed twice through a stochastic, each pass smoothed by half\. Bounded 0 to 100, read against 25 and 75: turning up from below 25 is bullish, turning down from above 75 bearish\.

```csharp
public static TechnicalAnalysis.Functions.StcResult Stc(double[] real, int fastPeriod=23, int slowPeriod=50, int cyclePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Stc(double[],int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input series \(typically close\)

<a name='TechnicalAnalysis.Functions.TAMath.Stc(double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 23; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA \(default 50; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(double[],int,int,int).cyclePeriod'></a>

`cyclePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of both stochastic stages \(default 10; range 2\.\.100000\)\.

#### Returns
[StcResult](StcResult.md 'TechnicalAnalysis\.Functions\.StcResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int)'></a>

## TAMath\.Stc\(int, int, double\[\], int, int, int\) Method

Schaff Trend Cycle \(Doug Schaff\): a MACD line passed twice through a stochastic, each pass smoothed by half\. Bounded 0 to 100, read against 25 and 75: turning up from below 25 is bullish, turning down from above 75 bearish\.

```csharp
public static TechnicalAnalysis.Functions.StcResult Stc(int startIdx, int endIdx, double[] real, int fastPeriod=23, int slowPeriod=50, int cyclePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input series \(typically close\)

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 23; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA \(default 50; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,double[],int,int,int).cyclePeriod'></a>

`cyclePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of both stochastic stages \(default 10; range 2\.\.100000\)\.

#### Returns
[StcResult](StcResult.md 'TechnicalAnalysis\.Functions\.StcResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int)'></a>

## TAMath\.Stc\(int, int, float\[\], int, int, int\) Method

Schaff Trend Cycle \(Doug Schaff\): a MACD line passed twice through a stochastic, each pass smoothed by half\. Bounded 0 to 100, read against 25 and 75: turning up from below 25 is bullish, turning down from above 75 bearish\.

```csharp
public static TechnicalAnalysis.Functions.StcResult Stc(int startIdx, int endIdx, float[] real, int fastPeriod=23, int slowPeriod=50, int cyclePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input series \(typically close\)

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast EMA \(default 23; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow EMA \(default 50; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Stc(int,int,float[],int,int,int).cyclePeriod'></a>

`cyclePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Window of both stochastic stages \(default 10; range 2\.\.100000\)\.

#### Returns
[StcResult](StcResult.md 'TechnicalAnalysis\.Functions\.StcResult')  
The values, from the bar `BegIdx`\.