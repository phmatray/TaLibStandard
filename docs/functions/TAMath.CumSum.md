#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.CumSum Method

| Overloads | |
| :--- | :--- |
| [CumSum\(double\[\]\)](TAMath.CumSum.md#TechnicalAnalysis.Functions.TAMath.CumSum(double[]) 'TechnicalAnalysis\.Functions\.TAMath\.CumSum\(double\[\]\)') | Cumulative Sum: the running total of a series from the anchor bar forward\. A math primitive rather than an indicator — it is the one operation between the shipped corpus and three named classical breadth indicators: the A/D Line is `CUMSUM(SUB(advances, declines))`, the A/D Volume Line is `CUMSUM(SUB(advancingVolume, decliningVolume))`, and the McClellan Summation Index is `CUMSUM` of the McClellan Oscillator\. [SUM](https://ta-lib.org/functions/sum 'https://ta\-lib\.org/functions/sum') is a \<i\>rolling window\</i\> over `timePeriod` bars; `CUMSUM` has no window — every bar since the anchor contributes\. |
| [CumSum\(int, int, double\[\]\)](TAMath.CumSum.md#TechnicalAnalysis.Functions.TAMath.CumSum(int,int,double[]) 'TechnicalAnalysis\.Functions\.TAMath\.CumSum\(int, int, double\[\]\)') | Cumulative Sum: the running total of a series from the anchor bar forward\. A math primitive rather than an indicator — it is the one operation between the shipped corpus and three named classical breadth indicators: the A/D Line is `CUMSUM(SUB(advances, declines))`, the A/D Volume Line is `CUMSUM(SUB(advancingVolume, decliningVolume))`, and the McClellan Summation Index is `CUMSUM` of the McClellan Oscillator\. [SUM](https://ta-lib.org/functions/sum 'https://ta\-lib\.org/functions/sum') is a \<i\>rolling window\</i\> over `timePeriod` bars; `CUMSUM` has no window — every bar since the anchor contributes\. |
| [CumSum\(int, int, float\[\]\)](TAMath.CumSum.md#TechnicalAnalysis.Functions.TAMath.CumSum(int,int,float[]) 'TechnicalAnalysis\.Functions\.TAMath\.CumSum\(int, int, float\[\]\)') | Cumulative Sum: the running total of a series from the anchor bar forward\. A math primitive rather than an indicator — it is the one operation between the shipped corpus and three named classical breadth indicators: the A/D Line is `CUMSUM(SUB(advances, declines))`, the A/D Volume Line is `CUMSUM(SUB(advancingVolume, decliningVolume))`, and the McClellan Summation Index is `CUMSUM` of the McClellan Oscillator\. [SUM](https://ta-lib.org/functions/sum 'https://ta\-lib\.org/functions/sum') is a \<i\>rolling window\</i\> over `timePeriod` bars; `CUMSUM` has no window — every bar since the anchor contributes\. |

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(double[])'></a>

## TAMath\.CumSum\(double\[\]\) Method

Cumulative Sum: the running total of a series from the anchor bar forward\. A math primitive rather than an indicator — it is the one operation between the shipped corpus and three named classical breadth indicators: the A/D Line is `CUMSUM(SUB(advances, declines))`, the A/D Volume Line is `CUMSUM(SUB(advancingVolume, decliningVolume))`, and the McClellan Summation Index is `CUMSUM` of the McClellan Oscillator\. [SUM](https://ta-lib.org/functions/sum 'https://ta\-lib\.org/functions/sum') is a \<i\>rolling window\</i\> over `timePeriod` bars; `CUMSUM` has no window — every bar since the anchor contributes\.

```csharp
public static TechnicalAnalysis.Functions.CumSumResult CumSum(double[] real);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(double[]).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source series \(canonically a per\-bar net figure, e\.g\. advances − declines\)

#### Returns
[CumSumResult](CumSumResult.md 'TechnicalAnalysis\.Functions\.CumSumResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,double[])'></a>

## TAMath\.CumSum\(int, int, double\[\]\) Method

Cumulative Sum: the running total of a series from the anchor bar forward\. A math primitive rather than an indicator — it is the one operation between the shipped corpus and three named classical breadth indicators: the A/D Line is `CUMSUM(SUB(advances, declines))`, the A/D Volume Line is `CUMSUM(SUB(advancingVolume, decliningVolume))`, and the McClellan Summation Index is `CUMSUM` of the McClellan Oscillator\. [SUM](https://ta-lib.org/functions/sum 'https://ta\-lib\.org/functions/sum') is a \<i\>rolling window\</i\> over `timePeriod` bars; `CUMSUM` has no window — every bar since the anchor contributes\.

```csharp
public static TechnicalAnalysis.Functions.CumSumResult CumSum(int startIdx, int endIdx, double[] real);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,double[]).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source series \(canonically a per\-bar net figure, e\.g\. advances − declines\)

#### Returns
[CumSumResult](CumSumResult.md 'TechnicalAnalysis\.Functions\.CumSumResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,float[])'></a>

## TAMath\.CumSum\(int, int, float\[\]\) Method

Cumulative Sum: the running total of a series from the anchor bar forward\. A math primitive rather than an indicator — it is the one operation between the shipped corpus and three named classical breadth indicators: the A/D Line is `CUMSUM(SUB(advances, declines))`, the A/D Volume Line is `CUMSUM(SUB(advancingVolume, decliningVolume))`, and the McClellan Summation Index is `CUMSUM` of the McClellan Oscillator\. [SUM](https://ta-lib.org/functions/sum 'https://ta\-lib\.org/functions/sum') is a \<i\>rolling window\</i\> over `timePeriod` bars; `CUMSUM` has no window — every bar since the anchor contributes\.

```csharp
public static TechnicalAnalysis.Functions.CumSumResult CumSum(int startIdx, int endIdx, float[] real);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.CumSum(int,int,float[]).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source series \(canonically a per\-bar net figure, e\.g\. advances − declines\)

#### Returns
[CumSumResult](CumSumResult.md 'TechnicalAnalysis\.Functions\.CumSumResult')  
The values, from the bar `BegIdx`\.