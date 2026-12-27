#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.UlcerRoll Method

| Overloads | |
| :--- | :--- |
| [UlcerRoll\(double\[\], int\)](TAMath.UlcerRoll.md#TechnicalAnalysis.Functions.TAMath.UlcerRoll(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.UlcerRoll\(double\[\], int\)') | The Ulcer Index over a rolling high: the root mean square of the last N percent drawdowns, each taken from the highest value of the N bars ending there\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\. |
| [UlcerRoll\(int, int, double\[\], int\)](TAMath.UlcerRoll.md#TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.UlcerRoll\(int, int, double\[\], int\)') | The Ulcer Index over a rolling high: the root mean square of the last N percent drawdowns, each taken from the highest value of the N bars ending there\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\. |
| [UlcerRoll\(int, int, float\[\], int\)](TAMath.UlcerRoll.md#TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.UlcerRoll\(int, int, float\[\], int\)') | The Ulcer Index over a rolling high: the root mean square of the last N percent drawdowns, each taken from the highest value of the N bars ending there\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(double[],int)'></a>

## TAMath\.UlcerRoll\(double\[\], int\) Method

The Ulcer Index over a rolling high: the root mean square of the last N percent drawdowns, each taken from the highest value of the N bars ending there\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\.

```csharp
public static TechnicalAnalysis.Functions.UlcerRollResult UlcerRoll(double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input price series\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars in the rolling high, and drawdowns in the mean \(default 14; range 2\.\.10000\)\.

#### Returns
[UlcerRollResult](UlcerRollResult.md 'TechnicalAnalysis\.Functions\.UlcerRollResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int)'></a>

## TAMath\.UlcerRoll\(int, int, double\[\], int\) Method

The Ulcer Index over a rolling high: the root mean square of the last N percent drawdowns, each taken from the highest value of the N bars ending there\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\.

```csharp
public static TechnicalAnalysis.Functions.UlcerRollResult UlcerRoll(int startIdx, int endIdx, double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input price series\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars in the rolling high, and drawdowns in the mean \(default 14; range 2\.\.10000\)\.

#### Returns
[UlcerRollResult](UlcerRollResult.md 'TechnicalAnalysis\.Functions\.UlcerRollResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,float[],int)'></a>

## TAMath\.UlcerRoll\(int, int, float\[\], int\) Method

The Ulcer Index over a rolling high: the root mean square of the last N percent drawdowns, each taken from the highest value of the N bars ending there\. It reads downside volatility only: 0 while the series keeps making new highs, rising with the depth and the duration of declines; upside swings do not count\. The Ulcer Index is the denominator of the Martin ratio \(Ulcer Performance Index\)\.

```csharp
public static TechnicalAnalysis.Functions.UlcerRollResult UlcerRoll(int startIdx, int endIdx, float[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Input price series\.

<a name='TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars in the rolling high, and drawdowns in the mean \(default 14; range 2\.\.10000\)\.

#### Returns
[UlcerRollResult](UlcerRollResult.md 'TechnicalAnalysis\.Functions\.UlcerRollResult')  
The values, from the bar `BegIdx`\.