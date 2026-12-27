#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.AccBands Method

| Overloads | |
| :--- | :--- |
| [AccBands\(double\[\], double\[\], double\[\], int\)](TAMath.AccBands.md#TechnicalAnalysis.Functions.TAMath.AccBands(double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AccBands\(double\[\], double\[\], double\[\], int\)') | Acceleration Bands: three overlap lines around price\. The middle band is an SMA of the close; the upper/lower bands are SMAs of the high/low scaled by an intraday\-range factor\. |
| [AccBands\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.AccBands.md#TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AccBands\(int, int, double\[\], double\[\], double\[\], int\)') | Acceleration Bands: three overlap lines around price\. The middle band is an SMA of the close; the upper/lower bands are SMAs of the high/low scaled by an intraday\-range factor\. |
| [AccBands\(int, int, float\[\], float\[\], float\[\], int\)](TAMath.AccBands.md#TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AccBands\(int, int, float\[\], float\[\], float\[\], int\)') | Acceleration Bands: three overlap lines around price\. The middle band is an SMA of the close; the upper/lower bands are SMAs of the high/low scaled by an intraday\-range factor\. |

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(double[],double[],double[],int)'></a>

## TAMath\.AccBands\(double\[\], double\[\], double\[\], int\) Method

Acceleration Bands: three overlap lines around price\. The middle band is an SMA of the close; the upper/lower bands are SMAs of the high/low scaled by an intraday\-range factor\.

```csharp
public static TechnicalAnalysis.Functions.AccBandsResult AccBands(double[] high, double[] low, double[] close, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

SMA smoothing period for all three bands \(default 20; range 2\.\.100000\)\.

#### Returns
[AccBandsResult](AccBandsResult.md 'TechnicalAnalysis\.Functions\.AccBandsResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int)'></a>

## TAMath\.AccBands\(int, int, double\[\], double\[\], double\[\], int\) Method

Acceleration Bands: three overlap lines around price\. The middle band is an SMA of the close; the upper/lower bands are SMAs of the high/low scaled by an intraday\-range factor\.

```csharp
public static TechnicalAnalysis.Functions.AccBandsResult AccBands(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

SMA smoothing period for all three bands \(default 20; range 2\.\.100000\)\.

#### Returns
[AccBandsResult](AccBandsResult.md 'TechnicalAnalysis\.Functions\.AccBandsResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int)'></a>

## TAMath\.AccBands\(int, int, float\[\], float\[\], float\[\], int\) Method

Acceleration Bands: three overlap lines around price\. The middle band is an SMA of the close; the upper/lower bands are SMAs of the high/low scaled by an intraday\-range factor\.

```csharp
public static TechnicalAnalysis.Functions.AccBandsResult AccBands(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.AccBands(int,int,float[],float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

SMA smoothing period for all three bands \(default 20; range 2\.\.100000\)\.

#### Returns
[AccBandsResult](AccBandsResult.md 'TechnicalAnalysis\.Functions\.AccBandsResult')  
The values, from the bar `BegIdx`\.