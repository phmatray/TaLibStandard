#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.SwakButter Method

| Overloads | |
| :--- | :--- |
| [SwakButter\(double\[\], int\)](TAMath.SwakButter.md#TechnicalAnalysis.Functions.TAMath.SwakButter(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakButter\(double\[\], int\)') | The Butterworth row of John Ehlers' Swiss Army Knife filter: the Gaussian row's double real pole with two zeros added at Nyquist, giving a two\-pole low\-pass that cuts the shortest cycles harder than the Gaussian does while keeping the same pole placement\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The two Nyquist zeros are what separate it from `TA_SWAK_GAUSS`: a bar\-to\-bar alternation, the fastest motion a sampled series can carry, is removed outright rather than merely attenuated, which is why the numerator weights three consecutive bars 1, 2, 1\. The name keeps the `SWAK` prefix on purpose\. This is the Swiss Army Knife's Butterworth row, not the Butterworth filters of Ehlers' separate article, and not the SuperSmoother, which is a third two\-pole low\-pass with complex poles\. |
| [SwakButter\(int, int, double\[\], int\)](TAMath.SwakButter.md#TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakButter\(int, int, double\[\], int\)') | The Butterworth row of John Ehlers' Swiss Army Knife filter: the Gaussian row's double real pole with two zeros added at Nyquist, giving a two\-pole low\-pass that cuts the shortest cycles harder than the Gaussian does while keeping the same pole placement\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The two Nyquist zeros are what separate it from `TA_SWAK_GAUSS`: a bar\-to\-bar alternation, the fastest motion a sampled series can carry, is removed outright rather than merely attenuated, which is why the numerator weights three consecutive bars 1, 2, 1\. The name keeps the `SWAK` prefix on purpose\. This is the Swiss Army Knife's Butterworth row, not the Butterworth filters of Ehlers' separate article, and not the SuperSmoother, which is a third two\-pole low\-pass with complex poles\. |
| [SwakButter\(int, int, float\[\], int\)](TAMath.SwakButter.md#TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakButter\(int, int, float\[\], int\)') | The Butterworth row of John Ehlers' Swiss Army Knife filter: the Gaussian row's double real pole with two zeros added at Nyquist, giving a two\-pole low\-pass that cuts the shortest cycles harder than the Gaussian does while keeping the same pole placement\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The two Nyquist zeros are what separate it from `TA_SWAK_GAUSS`: a bar\-to\-bar alternation, the fastest motion a sampled series can carry, is removed outright rather than merely attenuated, which is why the numerator weights three consecutive bars 1, 2, 1\. The name keeps the `SWAK` prefix on purpose\. This is the Swiss Army Knife's Butterworth row, not the Butterworth filters of Ehlers' separate article, and not the SuperSmoother, which is a third two\-pole low\-pass with complex poles\. |

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(double[],int)'></a>

## TAMath\.SwakButter\(double\[\], int\) Method

The Butterworth row of John Ehlers' Swiss Army Knife filter: the Gaussian row's double real pole with two zeros added at Nyquist, giving a two\-pole low\-pass that cuts the shortest cycles harder than the Gaussian does while keeping the same pole placement\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The two Nyquist zeros are what separate it from `TA_SWAK_GAUSS`: a bar\-to\-bar alternation, the fastest motion a sampled series can carry, is removed outright rather than merely attenuated, which is why the numerator weights three consecutive bars 1, 2, 1\. The name keeps the `SWAK` prefix on purpose\. This is the Swiss Army Knife's Butterworth row, not the Butterworth filters of Ehlers' separate article, and not the SuperSmoother, which is a third two\-pole low\-pass with complex poles\.

```csharp
public static TechnicalAnalysis.Functions.SwakButterResult SwakButter(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more \(default 20; range 2\.\.10000\)\.

#### Returns
[SwakButterResult](SwakButterResult.md 'TechnicalAnalysis\.Functions\.SwakButterResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,double[],int)'></a>

## TAMath\.SwakButter\(int, int, double\[\], int\) Method

The Butterworth row of John Ehlers' Swiss Army Knife filter: the Gaussian row's double real pole with two zeros added at Nyquist, giving a two\-pole low\-pass that cuts the shortest cycles harder than the Gaussian does while keeping the same pole placement\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The two Nyquist zeros are what separate it from `TA_SWAK_GAUSS`: a bar\-to\-bar alternation, the fastest motion a sampled series can carry, is removed outright rather than merely attenuated, which is why the numerator weights three consecutive bars 1, 2, 1\. The name keeps the `SWAK` prefix on purpose\. This is the Swiss Army Knife's Butterworth row, not the Butterworth filters of Ehlers' separate article, and not the SuperSmoother, which is a third two\-pole low\-pass with complex poles\.

```csharp
public static TechnicalAnalysis.Functions.SwakButterResult SwakButter(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more \(default 20; range 2\.\.10000\)\.

#### Returns
[SwakButterResult](SwakButterResult.md 'TechnicalAnalysis\.Functions\.SwakButterResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,float[],int)'></a>

## TAMath\.SwakButter\(int, int, float\[\], int\) Method

The Butterworth row of John Ehlers' Swiss Army Knife filter: the Gaussian row's double real pole with two zeros added at Nyquist, giving a two\-pole low\-pass that cuts the shortest cycles harder than the Gaussian does while keeping the same pole placement\. Read it as a smoothed price line\. Its DC gain is 1, so a flat market returns the price itself and the line sits on the chart with price\. The two Nyquist zeros are what separate it from `TA_SWAK_GAUSS`: a bar\-to\-bar alternation, the fastest motion a sampled series can carry, is removed outright rather than merely attenuated, which is why the numerator weights three consecutive bars 1, 2, 1\. The name keeps the `SWAK` prefix on purpose\. This is the Swiss Army Knife's Butterworth row, not the Butterworth filters of Ehlers' separate article, and not the SuperSmoother, which is a third two\-pole low\-pass with complex poles\.

```csharp
public static TechnicalAnalysis.Functions.SwakButterResult SwakButter(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakButter(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; shorter keeps more of the fast motion, longer smooths harder and lags more \(default 20; range 2\.\.10000\)\.

#### Returns
[SwakButterResult](SwakButterResult.md 'TechnicalAnalysis\.Functions\.SwakButterResult')  
The values, from the bar `BegIdx`\.