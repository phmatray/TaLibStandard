#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ssf Method

| Overloads | |
| :--- | :--- |
| [Ssf\(double\[\], int\)](TAMath.Ssf.md#TechnicalAnalysis.Functions.TAMath.Ssf(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ssf\(double\[\], int\)') | John Ehlers' SuperSmoother: a two\-pole low\-pass smoother with a zero at Nyquist, which he recommends for use instead of an EMA and builds most of his later indicators on\. Read it as a smoothed price line with less lag than an EMA of comparable smoothness\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The critical period is the wavelength that divides the pass band from the reject band: cycles longer than it pass, shorter ones fall off at 12 dB per octave, and a two\-bar alternation is removed entirely\. The poles are a complex pair, which no EMA of an EMA, `SWAK_BUTTER` or `SWAK_GAUSS` can place\. |
| [Ssf\(int, int, double\[\], int\)](TAMath.Ssf.md#TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ssf\(int, int, double\[\], int\)') | John Ehlers' SuperSmoother: a two\-pole low\-pass smoother with a zero at Nyquist, which he recommends for use instead of an EMA and builds most of his later indicators on\. Read it as a smoothed price line with less lag than an EMA of comparable smoothness\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The critical period is the wavelength that divides the pass band from the reject band: cycles longer than it pass, shorter ones fall off at 12 dB per octave, and a two\-bar alternation is removed entirely\. The poles are a complex pair, which no EMA of an EMA, `SWAK_BUTTER` or `SWAK_GAUSS` can place\. |
| [Ssf\(int, int, float\[\], int\)](TAMath.Ssf.md#TechnicalAnalysis.Functions.TAMath.Ssf(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ssf\(int, int, float\[\], int\)') | John Ehlers' SuperSmoother: a two\-pole low\-pass smoother with a zero at Nyquist, which he recommends for use instead of an EMA and builds most of his later indicators on\. Read it as a smoothed price line with less lag than an EMA of comparable smoothness\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The critical period is the wavelength that divides the pass band from the reject band: cycles longer than it pass, shorter ones fall off at 12 dB per octave, and a two\-bar alternation is removed entirely\. The poles are a complex pair, which no EMA of an EMA, `SWAK_BUTTER` or `SWAK_GAUSS` can place\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(double[],int)'></a>

## TAMath\.Ssf\(double\[\], int\) Method

John Ehlers' SuperSmoother: a two\-pole low\-pass smoother with a zero at Nyquist, which he recommends for use instead of an EMA and builds most of his later indicators on\. Read it as a smoothed price line with less lag than an EMA of comparable smoothness\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The critical period is the wavelength that divides the pass band from the reject band: cycles longer than it pass, shorter ones fall off at 12 dB per octave, and a two\-bar alternation is removed entirely\. The poles are a complex pair, which no EMA of an EMA, `SWAK_BUTTER` or `SWAK_GAUSS` can place\.

```csharp
public static TechnicalAnalysis.Functions.SsfResult Ssf(double[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to smooth; Ehlers' examples use the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Critical period: the wavelength that divides the pass band and the reject band \(default 10; range 1\.\.10000\)\.

#### Returns
[SsfResult](SsfResult.md 'TechnicalAnalysis\.Functions\.SsfResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int)'></a>

## TAMath\.Ssf\(int, int, double\[\], int\) Method

John Ehlers' SuperSmoother: a two\-pole low\-pass smoother with a zero at Nyquist, which he recommends for use instead of an EMA and builds most of his later indicators on\. Read it as a smoothed price line with less lag than an EMA of comparable smoothness\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The critical period is the wavelength that divides the pass band from the reject band: cycles longer than it pass, shorter ones fall off at 12 dB per octave, and a two\-bar alternation is removed entirely\. The poles are a complex pair, which no EMA of an EMA, `SWAK_BUTTER` or `SWAK_GAUSS` can place\.

```csharp
public static TechnicalAnalysis.Functions.SsfResult Ssf(int startIdx, int endIdx, double[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to smooth; Ehlers' examples use the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Critical period: the wavelength that divides the pass band and the reject band \(default 10; range 1\.\.10000\)\.

#### Returns
[SsfResult](SsfResult.md 'TechnicalAnalysis\.Functions\.SsfResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,float[],int)'></a>

## TAMath\.Ssf\(int, int, float\[\], int\) Method

John Ehlers' SuperSmoother: a two\-pole low\-pass smoother with a zero at Nyquist, which he recommends for use instead of an EMA and builds most of his later indicators on\. Read it as a smoothed price line with less lag than an EMA of comparable smoothness\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The critical period is the wavelength that divides the pass band from the reject band: cycles longer than it pass, shorter ones fall off at 12 dB per octave, and a two\-bar alternation is removed entirely\. The poles are a complex pair, which no EMA of an EMA, `SWAK_BUTTER` or `SWAK_GAUSS` can place\.

```csharp
public static TechnicalAnalysis.Functions.SsfResult Ssf(int startIdx, int endIdx, float[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to smooth; Ehlers' examples use the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Ssf(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Critical period: the wavelength that divides the pass band and the reject band \(default 10; range 1\.\.10000\)\.

#### Returns
[SsfResult](SsfResult.md 'TechnicalAnalysis\.Functions\.SsfResult')  
The values, from the bar `BegIdx`\.