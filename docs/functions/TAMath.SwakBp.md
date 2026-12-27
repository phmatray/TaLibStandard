#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.SwakBp Method

| Overloads | |
| :--- | :--- |
| [SwakBp\(double\[\], int, double\)](TAMath.SwakBp.md#TechnicalAnalysis.Functions.TAMath.SwakBp(double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.SwakBp\(double\[\], int, double\)') | The band\-pass row of John Ehlers' Swiss Army Knife filter: a cycle extractor that keeps a band of periods around a chosen centre and removes everything on both sides of it\. Read it as an oscillator, not as price\. It answers zero on a constant, zero on a bar\-to\-bar alternation, and exactly the input, with the same amplitude and no phase shift, on a sine wave at the centre period\. Between those it tapers, with the half\-power points near `P(1 ± delta)`: at a centre of 20 bars and a delta of 0\.1 the band is roughly 20 ± 2 bars\. What separates it from the high\-pass rows is that it rejects the fast end too\. A detrender keeps everything above its cutoff, including the bar\-to\-bar noise; this keeps only the band asked for\. |
| [SwakBp\(int, int, double\[\], int, double\)](TAMath.SwakBp.md#TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.SwakBp\(int, int, double\[\], int, double\)') | The band\-pass row of John Ehlers' Swiss Army Knife filter: a cycle extractor that keeps a band of periods around a chosen centre and removes everything on both sides of it\. Read it as an oscillator, not as price\. It answers zero on a constant, zero on a bar\-to\-bar alternation, and exactly the input, with the same amplitude and no phase shift, on a sine wave at the centre period\. Between those it tapers, with the half\-power points near `P(1 ± delta)`: at a centre of 20 bars and a delta of 0\.1 the band is roughly 20 ± 2 bars\. What separates it from the high\-pass rows is that it rejects the fast end too\. A detrender keeps everything above its cutoff, including the bar\-to\-bar noise; this keeps only the band asked for\. |
| [SwakBp\(int, int, float\[\], int, double\)](TAMath.SwakBp.md#TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.SwakBp\(int, int, float\[\], int, double\)') | The band\-pass row of John Ehlers' Swiss Army Knife filter: a cycle extractor that keeps a band of periods around a chosen centre and removes everything on both sides of it\. Read it as an oscillator, not as price\. It answers zero on a constant, zero on a bar\-to\-bar alternation, and exactly the input, with the same amplitude and no phase shift, on a sine wave at the centre period\. Between those it tapers, with the half\-power points near `P(1 ± delta)`: at a centre of 20 bars and a delta of 0\.1 the band is roughly 20 ± 2 bars\. What separates it from the high\-pass rows is that it rejects the fast end too\. A detrender keeps everything above its cutoff, including the bar\-to\-bar noise; this keeps only the band asked for\. |

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(double[],int,double)'></a>

## TAMath\.SwakBp\(double\[\], int, double\) Method

The band\-pass row of John Ehlers' Swiss Army Knife filter: a cycle extractor that keeps a band of periods around a chosen centre and removes everything on both sides of it\. Read it as an oscillator, not as price\. It answers zero on a constant, zero on a bar\-to\-bar alternation, and exactly the input, with the same amplitude and no phase shift, on a sine wave at the centre period\. Between those it tapers, with the half\-power points near `P(1 ± delta)`: at a centre of 20 bars and a delta of 0\.1 the band is roughly 20 ± 2 bars\. What separates it from the high\-pass rows is that it rejects the fast end too\. A detrender keeps everything above its cutoff, including the bar\-to\-bar noise; this keeps only the band asked for\.

```csharp
public static TechnicalAnalysis.Functions.SwakBpResult SwakBp(double[] real, int timePeriod=20, double delta=0.1);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(double[],int,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Centre period of the band; the filter passes this one untouched \(default 20; range 5\.\.2000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(double[],int,double).delta'></a>

`delta` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Half\-bandwidth as a fraction of the centre period; smaller is a narrower band and a longer settling transient \(default 0\.1; range 0\.05\.\.0\.5\)\.

#### Returns
[SwakBpResult](SwakBpResult.md 'TechnicalAnalysis\.Functions\.SwakBpResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double)'></a>

## TAMath\.SwakBp\(int, int, double\[\], int, double\) Method

The band\-pass row of John Ehlers' Swiss Army Knife filter: a cycle extractor that keeps a band of periods around a chosen centre and removes everything on both sides of it\. Read it as an oscillator, not as price\. It answers zero on a constant, zero on a bar\-to\-bar alternation, and exactly the input, with the same amplitude and no phase shift, on a sine wave at the centre period\. Between those it tapers, with the half\-power points near `P(1 ± delta)`: at a centre of 20 bars and a delta of 0\.1 the band is roughly 20 ± 2 bars\. What separates it from the high\-pass rows is that it rejects the fast end too\. A detrender keeps everything above its cutoff, including the bar\-to\-bar noise; this keeps only the band asked for\.

```csharp
public static TechnicalAnalysis.Functions.SwakBpResult SwakBp(int startIdx, int endIdx, double[] real, int timePeriod=20, double delta=0.1);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Centre period of the band; the filter passes this one untouched \(default 20; range 5\.\.2000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,double[],int,double).delta'></a>

`delta` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Half\-bandwidth as a fraction of the centre period; smaller is a narrower band and a longer settling transient \(default 0\.1; range 0\.05\.\.0\.5\)\.

#### Returns
[SwakBpResult](SwakBpResult.md 'TechnicalAnalysis\.Functions\.SwakBpResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double)'></a>

## TAMath\.SwakBp\(int, int, float\[\], int, double\) Method

The band\-pass row of John Ehlers' Swiss Army Knife filter: a cycle extractor that keeps a band of periods around a chosen centre and removes everything on both sides of it\. Read it as an oscillator, not as price\. It answers zero on a constant, zero on a bar\-to\-bar alternation, and exactly the input, with the same amplitude and no phase shift, on a sine wave at the centre period\. Between those it tapers, with the half\-power points near `P(1 ± delta)`: at a centre of 20 bars and a delta of 0\.1 the band is roughly 20 ± 2 bars\. What separates it from the high\-pass rows is that it rejects the fast end too\. A detrender keeps everything above its cutoff, including the bar\-to\-bar noise; this keeps only the band asked for\.

```csharp
public static TechnicalAnalysis.Functions.SwakBpResult SwakBp(int startIdx, int endIdx, float[] real, int timePeriod=20, double delta=0.1);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to filter; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Centre period of the band; the filter passes this one untouched \(default 20; range 5\.\.2000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakBp(int,int,float[],int,double).delta'></a>

`delta` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Half\-bandwidth as a fraction of the centre period; smaller is a narrower band and a longer settling transient \(default 0\.1; range 0\.05\.\.0\.5\)\.

#### Returns
[SwakBpResult](SwakBpResult.md 'TechnicalAnalysis\.Functions\.SwakBpResult')  
The values, from the bar `BegIdx`\.