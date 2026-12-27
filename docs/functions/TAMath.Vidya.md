#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Vidya Method

| Overloads | |
| :--- | :--- |
| [Vidya\(double\[\], int, int\)](TAMath.Vidya.md#TechnicalAnalysis.Functions.TAMath.Vidya(double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Vidya\(double\[\], int, int\)') | Variable Index Dynamic Average \(Tushar Chande\): an EMA whose smoothing factor is scaled every bar by the absolute value of the Chande Momentum Oscillator\. It follows the price like an EMA in a one\-way move and stops moving when up and down moves balance, so it flattens out in consolidations\. |
| [Vidya\(int, int, double\[\], int, int\)](TAMath.Vidya.md#TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Vidya\(int, int, double\[\], int, int\)') | Variable Index Dynamic Average \(Tushar Chande\): an EMA whose smoothing factor is scaled every bar by the absolute value of the Chande Momentum Oscillator\. It follows the price like an EMA in a one\-way move and stops moving when up and down moves balance, so it flattens out in consolidations\. |
| [Vidya\(int, int, float\[\], int, int\)](TAMath.Vidya.md#TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Vidya\(int, int, float\[\], int, int\)') | Variable Index Dynamic Average \(Tushar Chande\): an EMA whose smoothing factor is scaled every bar by the absolute value of the Chande Momentum Oscillator\. It follows the price like an EMA in a one\-way move and stops moving when up and down moves balance, so it flattens out in consolidations\. |

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(double[],int,int)'></a>

## TAMath\.Vidya\(double\[\], int, int\) Method

Variable Index Dynamic Average \(Tushar Chande\): an EMA whose smoothing factor is scaled every bar by the absolute value of the Chande Momentum Oscillator\. It follows the price like an EMA in a one\-way move and stops moving when up and down moves balance, so it flattens out in consolidations\.

```csharp
public static TechnicalAnalysis.Functions.VidyaResult Vidya(double[] real, int timePeriod=12, int cmoPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(double[],int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The EMA length whose alpha the CMO scales \(default 12; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(double[],int,int).cmoPeriod'></a>

`cmoPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes in the CMO \(default 9; range 2\.\.100000\)\.

#### Returns
[VidyaResult](VidyaResult.md 'TechnicalAnalysis\.Functions\.VidyaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int)'></a>

## TAMath\.Vidya\(int, int, double\[\], int, int\) Method

Variable Index Dynamic Average \(Tushar Chande\): an EMA whose smoothing factor is scaled every bar by the absolute value of the Chande Momentum Oscillator\. It follows the price like an EMA in a one\-way move and stops moving when up and down moves balance, so it flattens out in consolidations\.

```csharp
public static TechnicalAnalysis.Functions.VidyaResult Vidya(int startIdx, int endIdx, double[] real, int timePeriod=12, int cmoPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The EMA length whose alpha the CMO scales \(default 12; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,double[],int,int).cmoPeriod'></a>

`cmoPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes in the CMO \(default 9; range 2\.\.100000\)\.

#### Returns
[VidyaResult](VidyaResult.md 'TechnicalAnalysis\.Functions\.VidyaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int)'></a>

## TAMath\.Vidya\(int, int, float\[\], int, int\) Method

Variable Index Dynamic Average \(Tushar Chande\): an EMA whose smoothing factor is scaled every bar by the absolute value of the Chande Momentum Oscillator\. It follows the price like an EMA in a one\-way move and stops moving when up and down moves balance, so it flattens out in consolidations\.

```csharp
public static TechnicalAnalysis.Functions.VidyaResult Vidya(int startIdx, int endIdx, float[] real, int timePeriod=12, int cmoPeriod=9);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The EMA length whose alpha the CMO scales \(default 12; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Vidya(int,int,float[],int,int).cmoPeriod'></a>

`cmoPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes in the CMO \(default 9; range 2\.\.100000\)\.

#### Returns
[VidyaResult](VidyaResult.md 'TechnicalAnalysis\.Functions\.VidyaResult')  
The values, from the bar `BegIdx`\.