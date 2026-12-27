#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Dpo Method

| Overloads | |
| :--- | :--- |
| [Dpo\(double\[\], int\)](TAMath.Dpo.md#TechnicalAnalysis.Functions.TAMath.Dpo(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Dpo\(double\[\], int\)') | Detrended Price Oscillator: the price a half\-cycle back, less the moving average that spans the cycle\. Removing the average removes the trend, leaving the shorter oscillation that the trend was hiding\. It crosses zero as price crosses its own average, so peaks and troughs mark the cycle rather than the direction of the market\. The distance between successive peaks estimates the cycle length, and the amplitude is in price units, so it is comparable across time only for one instrument\. |
| [Dpo\(int, int, double\[\], int\)](TAMath.Dpo.md#TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Dpo\(int, int, double\[\], int\)') | Detrended Price Oscillator: the price a half\-cycle back, less the moving average that spans the cycle\. Removing the average removes the trend, leaving the shorter oscillation that the trend was hiding\. It crosses zero as price crosses its own average, so peaks and troughs mark the cycle rather than the direction of the market\. The distance between successive peaks estimates the cycle length, and the amplitude is in price units, so it is comparable across time only for one instrument\. |
| [Dpo\(int, int, float\[\], int\)](TAMath.Dpo.md#TechnicalAnalysis.Functions.TAMath.Dpo(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Dpo\(int, int, float\[\], int\)') | Detrended Price Oscillator: the price a half\-cycle back, less the moving average that spans the cycle\. Removing the average removes the trend, leaving the shorter oscillation that the trend was hiding\. It crosses zero as price crosses its own average, so peaks and troughs mark the cycle rather than the direction of the market\. The distance between successive peaks estimates the cycle length, and the amplitude is in price units, so it is comparable across time only for one instrument\. |

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(double[],int)'></a>

## TAMath\.Dpo\(double\[\], int\) Method

Detrended Price Oscillator: the price a half\-cycle back, less the moving average that spans the cycle\. Removing the average removes the trend, leaving the shorter oscillation that the trend was hiding\. It crosses zero as price crosses its own average, so peaks and troughs mark the cycle rather than the direction of the market\. The distance between successive peaks estimates the cycle length, and the amplitude is in price units, so it is comparable across time only for one instrument\.

```csharp
public static TechnicalAnalysis.Functions.DpoResult Dpo(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars spanned by the moving average being removed; the displacement is derived from it \(default 20; range 2\.\.100000\)\.

#### Returns
[DpoResult](DpoResult.md 'TechnicalAnalysis\.Functions\.DpoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int)'></a>

## TAMath\.Dpo\(int, int, double\[\], int\) Method

Detrended Price Oscillator: the price a half\-cycle back, less the moving average that spans the cycle\. Removing the average removes the trend, leaving the shorter oscillation that the trend was hiding\. It crosses zero as price crosses its own average, so peaks and troughs mark the cycle rather than the direction of the market\. The distance between successive peaks estimates the cycle length, and the amplitude is in price units, so it is comparable across time only for one instrument\.

```csharp
public static TechnicalAnalysis.Functions.DpoResult Dpo(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars spanned by the moving average being removed; the displacement is derived from it \(default 20; range 2\.\.100000\)\.

#### Returns
[DpoResult](DpoResult.md 'TechnicalAnalysis\.Functions\.DpoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,float[],int)'></a>

## TAMath\.Dpo\(int, int, float\[\], int\) Method

Detrended Price Oscillator: the price a half\-cycle back, less the moving average that spans the cycle\. Removing the average removes the trend, leaving the shorter oscillation that the trend was hiding\. It crosses zero as price crosses its own average, so peaks and troughs mark the cycle rather than the direction of the market\. The distance between successive peaks estimates the cycle length, and the amplitude is in price units, so it is comparable across time only for one instrument\.

```csharp
public static TechnicalAnalysis.Functions.DpoResult Dpo(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Dpo(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars spanned by the moving average being removed; the displacement is derived from it \(default 20; range 2\.\.100000\)\.

#### Returns
[DpoResult](DpoResult.md 'TechnicalAnalysis\.Functions\.DpoResult')  
The values, from the bar `BegIdx`\.