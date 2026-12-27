#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Donchian Method

| Overloads | |
| :--- | :--- |
| [Donchian\(double\[\], double\[\], int\)](TAMath.Donchian.md#TechnicalAnalysis.Functions.TAMath.Donchian(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Donchian\(double\[\], double\[\], int\)') | Donchian Channels: three overlap lines built from rolling price extrema\. The upper band is the highest high and the lower band the lowest low over the period; the middle line is their midpoint\. Richard Donchian's original four\-week rule — generally credited as the first published systematic trend\-following system — buys a break above the high of the preceding weeks and sells a break below their low\. |
| [Donchian\(int, int, double\[\], double\[\], int\)](TAMath.Donchian.md#TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Donchian\(int, int, double\[\], double\[\], int\)') | Donchian Channels: three overlap lines built from rolling price extrema\. The upper band is the highest high and the lower band the lowest low over the period; the middle line is their midpoint\. Richard Donchian's original four\-week rule — generally credited as the first published systematic trend\-following system — buys a break above the high of the preceding weeks and sells a break below their low\. |
| [Donchian\(int, int, float\[\], float\[\], int\)](TAMath.Donchian.md#TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Donchian\(int, int, float\[\], float\[\], int\)') | Donchian Channels: three overlap lines built from rolling price extrema\. The upper band is the highest high and the lower band the lowest low over the period; the middle line is their midpoint\. Richard Donchian's original four\-week rule — generally credited as the first published systematic trend\-following system — buys a break above the high of the preceding weeks and sells a break below their low\. |

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(double[],double[],int)'></a>

## TAMath\.Donchian\(double\[\], double\[\], int\) Method

Donchian Channels: three overlap lines built from rolling price extrema\. The upper band is the highest high and the lower band the lowest low over the period; the middle line is their midpoint\. Richard Donchian's original four\-week rule — generally credited as the first published systematic trend\-following system — buys a break above the high of the preceding weeks and sells a break below their low\.

```csharp
public static TechnicalAnalysis.Functions.DonchianResult Donchian(double[] high, double[] low, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the extrema window \(default 20; range 2\.\.100000\)\.

#### Returns
[DonchianResult](DonchianResult.md 'TechnicalAnalysis\.Functions\.DonchianResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int)'></a>

## TAMath\.Donchian\(int, int, double\[\], double\[\], int\) Method

Donchian Channels: three overlap lines built from rolling price extrema\. The upper band is the highest high and the lower band the lowest low over the period; the middle line is their midpoint\. Richard Donchian's original four\-week rule — generally credited as the first published systematic trend\-following system — buys a break above the high of the preceding weeks and sells a break below their low\.

```csharp
public static TechnicalAnalysis.Functions.DonchianResult Donchian(int startIdx, int endIdx, double[] high, double[] low, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the extrema window \(default 20; range 2\.\.100000\)\.

#### Returns
[DonchianResult](DonchianResult.md 'TechnicalAnalysis\.Functions\.DonchianResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int)'></a>

## TAMath\.Donchian\(int, int, float\[\], float\[\], int\) Method

Donchian Channels: three overlap lines built from rolling price extrema\. The upper band is the highest high and the lower band the lowest low over the period; the middle line is their midpoint\. Richard Donchian's original four\-week rule — generally credited as the first published systematic trend\-following system — buys a break above the high of the preceding weeks and sells a break below their low\.

```csharp
public static TechnicalAnalysis.Functions.DonchianResult Donchian(int startIdx, int endIdx, float[] high, float[] low, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Donchian(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the extrema window \(default 20; range 2\.\.100000\)\.

#### Returns
[DonchianResult](DonchianResult.md 'TechnicalAnalysis\.Functions\.DonchianResult')  
The values, from the bar `BegIdx`\.