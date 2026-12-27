#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Fisher Method

| Overloads | |
| :--- | :--- |
| [Fisher\(double\[\], double\[\], int\)](TAMath.Fisher.md#TechnicalAnalysis.Functions.TAMath.Fisher(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fisher\(double\[\], double\[\], int\)') | Ehlers' Fisher Transform: an oscillator that reshapes the midpoint's position in its rolling channel into a near\-normal distribution\. Extreme values become rare and turning points sharp, where a plain channel position spends much of its time pinned near the edges\. The output is centred on zero and stays within about ±7\.6: the smoothed position is limited to ±0\.999 before the transform\. A peak or trough marks a likely turn, and the Fisher line crossing its Trigger, the same line one bar later, is the author's entry signal\. |
| [Fisher\(int, int, double\[\], double\[\], int\)](TAMath.Fisher.md#TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fisher\(int, int, double\[\], double\[\], int\)') | Ehlers' Fisher Transform: an oscillator that reshapes the midpoint's position in its rolling channel into a near\-normal distribution\. Extreme values become rare and turning points sharp, where a plain channel position spends much of its time pinned near the edges\. The output is centred on zero and stays within about ±7\.6: the smoothed position is limited to ±0\.999 before the transform\. A peak or trough marks a likely turn, and the Fisher line crossing its Trigger, the same line one bar later, is the author's entry signal\. |
| [Fisher\(int, int, float\[\], float\[\], int\)](TAMath.Fisher.md#TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fisher\(int, int, float\[\], float\[\], int\)') | Ehlers' Fisher Transform: an oscillator that reshapes the midpoint's position in its rolling channel into a near\-normal distribution\. Extreme values become rare and turning points sharp, where a plain channel position spends much of its time pinned near the edges\. The output is centred on zero and stays within about ±7\.6: the smoothed position is limited to ±0\.999 before the transform\. A peak or trough marks a likely turn, and the Fisher line crossing its Trigger, the same line one bar later, is the author's entry signal\. |

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(double[],double[],int)'></a>

## TAMath\.Fisher\(double\[\], double\[\], int\) Method

Ehlers' Fisher Transform: an oscillator that reshapes the midpoint's position in its rolling channel into a near\-normal distribution\. Extreme values become rare and turning points sharp, where a plain channel position spends much of its time pinned near the edges\. The output is centred on zero and stays within about ±7\.6: the smoothed position is limited to ±0\.999 before the transform\. A peak or trough marks a likely turn, and the Fisher line crossing its Trigger, the same line one bar later, is the author's entry signal\.

```csharp
public static TechnicalAnalysis.Functions.FisherResult Fisher(double[] high, double[] low, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the channel the midpoint is located in \(default 10; range 2\.\.100000\)\.

#### Returns
[FisherResult](FisherResult.md 'TechnicalAnalysis\.Functions\.FisherResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int)'></a>

## TAMath\.Fisher\(int, int, double\[\], double\[\], int\) Method

Ehlers' Fisher Transform: an oscillator that reshapes the midpoint's position in its rolling channel into a near\-normal distribution\. Extreme values become rare and turning points sharp, where a plain channel position spends much of its time pinned near the edges\. The output is centred on zero and stays within about ±7\.6: the smoothed position is limited to ±0\.999 before the transform\. A peak or trough marks a likely turn, and the Fisher line crossing its Trigger, the same line one bar later, is the author's entry signal\.

```csharp
public static TechnicalAnalysis.Functions.FisherResult Fisher(int startIdx, int endIdx, double[] high, double[] low, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the channel the midpoint is located in \(default 10; range 2\.\.100000\)\.

#### Returns
[FisherResult](FisherResult.md 'TechnicalAnalysis\.Functions\.FisherResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int)'></a>

## TAMath\.Fisher\(int, int, float\[\], float\[\], int\) Method

Ehlers' Fisher Transform: an oscillator that reshapes the midpoint's position in its rolling channel into a near\-normal distribution\. Extreme values become rare and turning points sharp, where a plain channel position spends much of its time pinned near the edges\. The output is centred on zero and stays within about ±7\.6: the smoothed position is limited to ±0\.999 before the transform\. A peak or trough marks a likely turn, and the Fisher line crossing its Trigger, the same line one bar later, is the author's entry signal\.

```csharp
public static TechnicalAnalysis.Functions.FisherResult Fisher(int startIdx, int endIdx, float[] high, float[] low, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Fisher(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the channel the midpoint is located in \(default 10; range 2\.\.100000\)\.

#### Returns
[FisherResult](FisherResult.md 'TechnicalAnalysis\.Functions\.FisherResult')  
The values, from the bar `BegIdx`\.