#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Tsi Method

| Overloads | |
| :--- | :--- |
| [Tsi\(double\[\], int, int\)](TAMath.Tsi.md#TechnicalAnalysis.Functions.TAMath.Tsi(double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Tsi\(double\[\], int, int\)') | True Strength Index: William Blau's double\-smoothed momentum oscillator\. The one\-bar price change is smoothed twice with exponential averages, and the same pair of averages is applied to the magnitude of that change; the ratio of the two is scaled by 100\. Dividing the smoothed signed momentum by the smoothed absolute momentum normalises the reading, so the result is bounded by \-100 and \+100 and comparable across instruments\. The double smoothing is what separates it from a raw momentum plot: the curve is smooth enough to read while keeping far less lag than a single average of the same total length\. Zero is the reference line — positive means the smoothed momentum is net upward, negative net downward — and its crossings are the usual trade trigger\. Extreme readings mark overbought and oversold conditions, and divergence against price is the classic Blau reading\. A signal line is not part of the output; apply `EMA` to `Real` to obtain one, since no source agrees on its period\. |
| [Tsi\(int, int, double\[\], int, int\)](TAMath.Tsi.md#TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Tsi\(int, int, double\[\], int, int\)') | True Strength Index: William Blau's double\-smoothed momentum oscillator\. The one\-bar price change is smoothed twice with exponential averages, and the same pair of averages is applied to the magnitude of that change; the ratio of the two is scaled by 100\. Dividing the smoothed signed momentum by the smoothed absolute momentum normalises the reading, so the result is bounded by \-100 and \+100 and comparable across instruments\. The double smoothing is what separates it from a raw momentum plot: the curve is smooth enough to read while keeping far less lag than a single average of the same total length\. Zero is the reference line — positive means the smoothed momentum is net upward, negative net downward — and its crossings are the usual trade trigger\. Extreme readings mark overbought and oversold conditions, and divergence against price is the classic Blau reading\. A signal line is not part of the output; apply `EMA` to `Real` to obtain one, since no source agrees on its period\. |
| [Tsi\(int, int, float\[\], int, int\)](TAMath.Tsi.md#TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Tsi\(int, int, float\[\], int, int\)') | True Strength Index: William Blau's double\-smoothed momentum oscillator\. The one\-bar price change is smoothed twice with exponential averages, and the same pair of averages is applied to the magnitude of that change; the ratio of the two is scaled by 100\. Dividing the smoothed signed momentum by the smoothed absolute momentum normalises the reading, so the result is bounded by \-100 and \+100 and comparable across instruments\. The double smoothing is what separates it from a raw momentum plot: the curve is smooth enough to read while keeping far less lag than a single average of the same total length\. Zero is the reference line — positive means the smoothed momentum is net upward, negative net downward — and its crossings are the usual trade trigger\. Extreme readings mark overbought and oversold conditions, and divergence against price is the classic Blau reading\. A signal line is not part of the output; apply `EMA` to `Real` to obtain one, since no source agrees on its period\. |

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(double[],int,int)'></a>

## TAMath\.Tsi\(double\[\], int, int\) Method

True Strength Index: William Blau's double\-smoothed momentum oscillator\. The one\-bar price change is smoothed twice with exponential averages, and the same pair of averages is applied to the magnitude of that change; the ratio of the two is scaled by 100\. Dividing the smoothed signed momentum by the smoothed absolute momentum normalises the reading, so the result is bounded by \-100 and \+100 and comparable across instruments\. The double smoothing is what separates it from a raw momentum plot: the curve is smooth enough to read while keeping far less lag than a single average of the same total length\. Zero is the reference line — positive means the smoothed momentum is net upward, negative net downward — and its crossings are the usual trade trigger\. Extreme readings mark overbought and oversold conditions, and divergence against price is the classic Blau reading\. A signal line is not part of the output; apply `EMA` to `Real` to obtain one, since no source agrees on its period\.

```csharp
public static TechnicalAnalysis.Functions.TsiResult Tsi(double[] real, int firstPeriod=25, int secondPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(double[],int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(double[],int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(double[],int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 13; range 2\.\.100000\)\.

#### Returns
[TsiResult](TsiResult.md 'TechnicalAnalysis\.Functions\.TsiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int)'></a>

## TAMath\.Tsi\(int, int, double\[\], int, int\) Method

True Strength Index: William Blau's double\-smoothed momentum oscillator\. The one\-bar price change is smoothed twice with exponential averages, and the same pair of averages is applied to the magnitude of that change; the ratio of the two is scaled by 100\. Dividing the smoothed signed momentum by the smoothed absolute momentum normalises the reading, so the result is bounded by \-100 and \+100 and comparable across instruments\. The double smoothing is what separates it from a raw momentum plot: the curve is smooth enough to read while keeping far less lag than a single average of the same total length\. Zero is the reference line — positive means the smoothed momentum is net upward, negative net downward — and its crossings are the usual trade trigger\. Extreme readings mark overbought and oversold conditions, and divergence against price is the classic Blau reading\. A signal line is not part of the output; apply `EMA` to `Real` to obtain one, since no source agrees on its period\.

```csharp
public static TechnicalAnalysis.Functions.TsiResult Tsi(int startIdx, int endIdx, double[] real, int firstPeriod=25, int secondPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,double[],int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 13; range 2\.\.100000\)\.

#### Returns
[TsiResult](TsiResult.md 'TechnicalAnalysis\.Functions\.TsiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int)'></a>

## TAMath\.Tsi\(int, int, float\[\], int, int\) Method

True Strength Index: William Blau's double\-smoothed momentum oscillator\. The one\-bar price change is smoothed twice with exponential averages, and the same pair of averages is applied to the magnitude of that change; the ratio of the two is scaled by 100\. Dividing the smoothed signed momentum by the smoothed absolute momentum normalises the reading, so the result is bounded by \-100 and \+100 and comparable across instruments\. The double smoothing is what separates it from a raw momentum plot: the curve is smooth enough to read while keeping far less lag than a single average of the same total length\. Zero is the reference line — positive means the smoothed momentum is net upward, negative net downward — and its crossings are the usual trade trigger\. Extreme readings mark overbought and oversold conditions, and divergence against price is the classic Blau reading\. A signal line is not part of the output; apply `EMA` to `Real` to obtain one, since no source agrees on its period\.

```csharp
public static TechnicalAnalysis.Functions.TsiResult Tsi(int startIdx, int endIdx, float[] real, int firstPeriod=25, int secondPeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int).firstPeriod'></a>

`firstPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the first smoothing, applied to the raw momentum \(default 25; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Tsi(int,int,float[],int,int).secondPeriod'></a>

`secondPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second smoothing, applied to the first \(default 13; range 2\.\.100000\)\.

#### Returns
[TsiResult](TsiResult.md 'TechnicalAnalysis\.Functions\.TsiResult')  
The values, from the bar `BegIdx`\.