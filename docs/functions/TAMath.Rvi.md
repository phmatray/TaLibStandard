#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Rvi Method

| Overloads | |
| :--- | :--- |
| [Rvi\(double\[\], int, int\)](TAMath.Rvi.md#TechnicalAnalysis.Functions.TAMath.Rvi(double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvi\(double\[\], int, int\)') | Relative Volatility Index: Donald Dorsey's volatility oscillator, built exactly like RSI except that the quantity routed to the up and down buckets is the rolling standard deviation of price rather than the size of the move\. The direction of the close\-to\-close change still decides which bucket a bar feeds\. Bounded in 0\.\.100\. High values mean the recent volatility arrived mostly on up bars, low values that it arrived mostly on down bars\. Dorsey proposed it as a confirming filter rather than a stand\-alone signal: take a long entry only while RVI is above 50, a short only while it is below\. |
| [Rvi\(int, int, double\[\], int, int\)](TAMath.Rvi.md#TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvi\(int, int, double\[\], int, int\)') | Relative Volatility Index: Donald Dorsey's volatility oscillator, built exactly like RSI except that the quantity routed to the up and down buckets is the rolling standard deviation of price rather than the size of the move\. The direction of the close\-to\-close change still decides which bucket a bar feeds\. Bounded in 0\.\.100\. High values mean the recent volatility arrived mostly on up bars, low values that it arrived mostly on down bars\. Dorsey proposed it as a confirming filter rather than a stand\-alone signal: take a long entry only while RVI is above 50, a short only while it is below\. |
| [Rvi\(int, int, float\[\], int, int\)](TAMath.Rvi.md#TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvi\(int, int, float\[\], int, int\)') | Relative Volatility Index: Donald Dorsey's volatility oscillator, built exactly like RSI except that the quantity routed to the up and down buckets is the rolling standard deviation of price rather than the size of the move\. The direction of the close\-to\-close change still decides which bucket a bar feeds\. Bounded in 0\.\.100\. High values mean the recent volatility arrived mostly on up bars, low values that it arrived mostly on down bars\. Dorsey proposed it as a confirming filter rather than a stand\-alone signal: take a long entry only while RVI is above 50, a short only while it is below\. |

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(double[],int,int)'></a>

## TAMath\.Rvi\(double\[\], int, int\) Method

Relative Volatility Index: Donald Dorsey's volatility oscillator, built exactly like RSI except that the quantity routed to the up and down buckets is the rolling standard deviation of price rather than the size of the move\. The direction of the close\-to\-close change still decides which bucket a bar feeds\. Bounded in 0\.\.100\. High values mean the recent volatility arrived mostly on up bars, low values that it arrived mostly on down bars\. Dorsey proposed it as a confirming filter rather than a stand\-alone signal: take a long entry only while RVI is above 50, a short only while it is below\.

```csharp
public static TechnicalAnalysis.Functions.RviResult Rvi(double[] real, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(double[],int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(double[],int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values the standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[RviResult](RviResult.md 'TechnicalAnalysis\.Functions\.RviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int)'></a>

## TAMath\.Rvi\(int, int, double\[\], int, int\) Method

Relative Volatility Index: Donald Dorsey's volatility oscillator, built exactly like RSI except that the quantity routed to the up and down buckets is the rolling standard deviation of price rather than the size of the move\. The direction of the close\-to\-close change still decides which bucket a bar feeds\. Bounded in 0\.\.100\. High values mean the recent volatility arrived mostly on up bars, low values that it arrived mostly on down bars\. Dorsey proposed it as a confirming filter rather than a stand\-alone signal: take a long entry only while RVI is above 50, a short only while it is below\.

```csharp
public static TechnicalAnalysis.Functions.RviResult Rvi(int startIdx, int endIdx, double[] real, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,double[],int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values the standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[RviResult](RviResult.md 'TechnicalAnalysis\.Functions\.RviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int)'></a>

## TAMath\.Rvi\(int, int, float\[\], int, int\) Method

Relative Volatility Index: Donald Dorsey's volatility oscillator, built exactly like RSI except that the quantity routed to the up and down buckets is the rolling standard deviation of price rather than the size of the move\. The direction of the close\-to\-close change still decides which bucket a bar feeds\. Bounded in 0\.\.100\. High values mean the recent volatility arrived mostly on up bars, low values that it arrived mostly on down bars\. Dorsey proposed it as a confirming filter rather than a stand\-alone signal: take a long entry only while RVI is above 50, a short only while it is below\.

```csharp
public static TechnicalAnalysis.Functions.RviResult Rvi(int startIdx, int endIdx, float[] real, int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Wilder smoothing period applied to both legs \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvi(int,int,float[],int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing values the standard deviation spans \(default 10; range 2\.\.100000\)\.

#### Returns
[RviResult](RviResult.md 'TechnicalAnalysis\.Functions\.RviResult')  
The values, from the bar `BegIdx`\.