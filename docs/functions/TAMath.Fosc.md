#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Fosc Method

| Overloads | |
| :--- | :--- |
| [Fosc\(double\[\], int\)](TAMath.Fosc.md#TechnicalAnalysis.Functions.TAMath.Fosc(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fosc\(double\[\], int\)') | Forecast Oscillator: the percentage by which the close deviates from the Time Series Forecast that was made one bar earlier for the current bar\. Positive means price came in above what the regression projected, negative below; the value oscillates around zero and crosses it whenever price meets its own forecast\. Persistent readings far from zero say the trend is running ahead of, or lagging, its regression line\. |
| [Fosc\(int, int, double\[\], int\)](TAMath.Fosc.md#TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fosc\(int, int, double\[\], int\)') | Forecast Oscillator: the percentage by which the close deviates from the Time Series Forecast that was made one bar earlier for the current bar\. Positive means price came in above what the regression projected, negative below; the value oscillates around zero and crosses it whenever price meets its own forecast\. Persistent readings far from zero say the trend is running ahead of, or lagging, its regression line\. |
| [Fosc\(int, int, float\[\], int\)](TAMath.Fosc.md#TechnicalAnalysis.Functions.TAMath.Fosc(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fosc\(int, int, float\[\], int\)') | Forecast Oscillator: the percentage by which the close deviates from the Time Series Forecast that was made one bar earlier for the current bar\. Positive means price came in above what the regression projected, negative below; the value oscillates around zero and crosses it whenever price meets its own forecast\. Persistent readings far from zero say the trend is running ahead of, or lagging, its regression line\. |

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(double[],int)'></a>

## TAMath\.Fosc\(double\[\], int\) Method

Forecast Oscillator: the percentage by which the close deviates from the Time Series Forecast that was made one bar earlier for the current bar\. Positive means price came in above what the regression projected, negative below; the value oscillates around zero and crosses it whenever price meets its own forecast\. Persistent readings far from zero say the trend is running ahead of, or lagging, its regression line\.

```csharp
public static TechnicalAnalysis.Functions.FoscResult Fosc(double[] real, int timePeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the regression window \(default 5; range 2\.\.100000\)\.

#### Returns
[FoscResult](FoscResult.md 'TechnicalAnalysis\.Functions\.FoscResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int)'></a>

## TAMath\.Fosc\(int, int, double\[\], int\) Method

Forecast Oscillator: the percentage by which the close deviates from the Time Series Forecast that was made one bar earlier for the current bar\. Positive means price came in above what the regression projected, negative below; the value oscillates around zero and crosses it whenever price meets its own forecast\. Persistent readings far from zero say the trend is running ahead of, or lagging, its regression line\.

```csharp
public static TechnicalAnalysis.Functions.FoscResult Fosc(int startIdx, int endIdx, double[] real, int timePeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the regression window \(default 5; range 2\.\.100000\)\.

#### Returns
[FoscResult](FoscResult.md 'TechnicalAnalysis\.Functions\.FoscResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,float[],int)'></a>

## TAMath\.Fosc\(int, int, float\[\], int\) Method

Forecast Oscillator: the percentage by which the close deviates from the Time Series Forecast that was made one bar earlier for the current bar\. Positive means price came in above what the regression projected, negative below; the value oscillates around zero and crosses it whenever price meets its own forecast\. Persistent readings far from zero say the trend is running ahead of, or lagging, its regression line\.

```csharp
public static TechnicalAnalysis.Functions.FoscResult Fosc(int startIdx, int endIdx, float[] real, int timePeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fosc(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the regression window \(default 5; range 2\.\.100000\)\.

#### Returns
[FoscResult](FoscResult.md 'TechnicalAnalysis\.Functions\.FoscResult')  
The values, from the bar `BegIdx`\.