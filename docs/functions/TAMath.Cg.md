#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cg Method

| Overloads | |
| :--- | :--- |
| [Cg\(double\[\], int\)](TAMath.Cg.md#TechnicalAnalysis.Functions.TAMath.Cg(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cg\(double\[\], int\)') | John Ehlers' Center of Gravity oscillator: the balance point of the last `timePeriod` values, each weighted by its value and placed at its position counting back from the current bar, which is position 1, negated so that it rises with price\. It is smooth and has essentially no lag\. Ehlers reads turning points from it and trades its crossings with a copy of itself delayed by one bar\. For a positive series it stays between \-timePeriod and \-1, and a flat window sits at the midpoint, \-\(timePeriod\+1\)/2\. |
| [Cg\(int, int, double\[\], int\)](TAMath.Cg.md#TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cg\(int, int, double\[\], int\)') | John Ehlers' Center of Gravity oscillator: the balance point of the last `timePeriod` values, each weighted by its value and placed at its position counting back from the current bar, which is position 1, negated so that it rises with price\. It is smooth and has essentially no lag\. Ehlers reads turning points from it and trades its crossings with a copy of itself delayed by one bar\. For a positive series it stays between \-timePeriod and \-1, and a flat window sits at the midpoint, \-\(timePeriod\+1\)/2\. |
| [Cg\(int, int, float\[\], int\)](TAMath.Cg.md#TechnicalAnalysis.Functions.TAMath.Cg(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cg\(int, int, float\[\], int\)') | John Ehlers' Center of Gravity oscillator: the balance point of the last `timePeriod` values, each weighted by its value and placed at its position counting back from the current bar, which is position 1, negated so that it rises with price\. It is smooth and has essentially no lag\. Ehlers reads turning points from it and trades its crossings with a copy of itself delayed by one bar\. For a positive series it stays between \-timePeriod and \-1, and a flat window sits at the midpoint, \-\(timePeriod\+1\)/2\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cg(double[],int)'></a>

## TAMath\.Cg\(double\[\], int\) Method

John Ehlers' Center of Gravity oscillator: the balance point of the last `timePeriod` values, each weighted by its value and placed at its position counting back from the current bar, which is position 1, negated so that it rises with price\. It is smooth and has essentially no lag\. Ehlers reads turning points from it and trades its crossings with a copy of itself delayed by one bar\. For a positive series it stays between \-timePeriod and \-1, and a flat window sits at the midpoint, \-\(timePeriod\+1\)/2\.

```csharp
public static TechnicalAnalysis.Functions.CgResult Cg(double[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cg(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 10; range 2\.\.100000\)\.

#### Returns
[CgResult](CgResult.md 'TechnicalAnalysis\.Functions\.CgResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int)'></a>

## TAMath\.Cg\(int, int, double\[\], int\) Method

John Ehlers' Center of Gravity oscillator: the balance point of the last `timePeriod` values, each weighted by its value and placed at its position counting back from the current bar, which is position 1, negated so that it rises with price\. It is smooth and has essentially no lag\. Ehlers reads turning points from it and trades its crossings with a copy of itself delayed by one bar\. For a positive series it stays between \-timePeriod and \-1, and a flat window sits at the midpoint, \-\(timePeriod\+1\)/2\.

```csharp
public static TechnicalAnalysis.Functions.CgResult Cg(int startIdx, int endIdx, double[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 10; range 2\.\.100000\)\.

#### Returns
[CgResult](CgResult.md 'TechnicalAnalysis\.Functions\.CgResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,float[],int)'></a>

## TAMath\.Cg\(int, int, float\[\], int\) Method

John Ehlers' Center of Gravity oscillator: the balance point of the last `timePeriod` values, each weighted by its value and placed at its position counting back from the current bar, which is position 1, negated so that it rises with price\. It is smooth and has essentially no lag\. Ehlers reads turning points from it and trades its crossings with a copy of itself delayed by one bar\. For a positive series it stays between \-timePeriod and \-1, and a flat window sits at the midpoint, \-\(timePeriod\+1\)/2\.

```csharp
public static TechnicalAnalysis.Functions.CgResult Cg(int startIdx, int endIdx, float[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to measure\.

<a name='TechnicalAnalysis.Functions.TAMath.Cg(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window \(default 10; range 2\.\.100000\)\.

#### Returns
[CgResult](CgResult.md 'TechnicalAnalysis\.Functions\.CgResult')  
The values, from the bar `BegIdx`\.