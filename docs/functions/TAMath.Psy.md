#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Psy Method

| Overloads | |
| :--- | :--- |
| [Psy\(double\[\], int\)](TAMath.Psy.md#TechnicalAnalysis.Functions.TAMath.Psy(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Psy\(double\[\], int\)') | Psychological Line \(PSY\) measures the percentage of bars in a trailing window that closed strictly higher than the previous bar\. Bounded in \[0, 100\], it tracks short\-term buying sentiment: readings above 75 are commonly treated as overbought and readings below 25 as oversold\. |
| [Psy\(int, int, double\[\], int\)](TAMath.Psy.md#TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Psy\(int, int, double\[\], int\)') | Psychological Line \(PSY\) measures the percentage of bars in a trailing window that closed strictly higher than the previous bar\. Bounded in \[0, 100\], it tracks short\-term buying sentiment: readings above 75 are commonly treated as overbought and readings below 25 as oversold\. |
| [Psy\(int, int, float\[\], int\)](TAMath.Psy.md#TechnicalAnalysis.Functions.TAMath.Psy(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Psy\(int, int, float\[\], int\)') | Psychological Line \(PSY\) measures the percentage of bars in a trailing window that closed strictly higher than the previous bar\. Bounded in \[0, 100\], it tracks short\-term buying sentiment: readings above 75 are commonly treated as overbought and readings below 25 as oversold\. |

<a name='TechnicalAnalysis.Functions.TAMath.Psy(double[],int)'></a>

## TAMath\.Psy\(double\[\], int\) Method

Psychological Line \(PSY\) measures the percentage of bars in a trailing window that closed strictly higher than the previous bar\. Bounded in \[0, 100\], it tracks short\-term buying sentiment: readings above 75 are commonly treated as overbought and readings below 25 as oversold\.

```csharp
public static TechnicalAnalysis.Functions.PsyResult Psy(double[] real, int timePeriod=12);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Psy(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing bar\-to\-bar changes counted \(default 12; range 1\.\.100000\)\.

#### Returns
[PsyResult](PsyResult.md 'TechnicalAnalysis\.Functions\.PsyResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int)'></a>

## TAMath\.Psy\(int, int, double\[\], int\) Method

Psychological Line \(PSY\) measures the percentage of bars in a trailing window that closed strictly higher than the previous bar\. Bounded in \[0, 100\], it tracks short\-term buying sentiment: readings above 75 are commonly treated as overbought and readings below 25 as oversold\.

```csharp
public static TechnicalAnalysis.Functions.PsyResult Psy(int startIdx, int endIdx, double[] real, int timePeriod=12);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing bar\-to\-bar changes counted \(default 12; range 1\.\.100000\)\.

#### Returns
[PsyResult](PsyResult.md 'TechnicalAnalysis\.Functions\.PsyResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,float[],int)'></a>

## TAMath\.Psy\(int, int, float\[\], int\) Method

Psychological Line \(PSY\) measures the percentage of bars in a trailing window that closed strictly higher than the previous bar\. Bounded in \[0, 100\], it tracks short\-term buying sentiment: readings above 75 are commonly treated as overbought and readings below 25 as oversold\.

```csharp
public static TechnicalAnalysis.Functions.PsyResult Psy(int startIdx, int endIdx, float[] real, int timePeriod=12);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Psy(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing bar\-to\-bar changes counted \(default 12; range 1\.\.100000\)\.

#### Returns
[PsyResult](PsyResult.md 'TechnicalAnalysis\.Functions\.PsyResult')  
The values, from the bar `BegIdx`\.