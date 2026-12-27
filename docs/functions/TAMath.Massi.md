#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Massi Method

| Overloads | |
| :--- | :--- |
| [Massi\(double\[\], double\[\], int, int\)](TAMath.Massi.md#TechnicalAnalysis.Functions.TAMath.Massi(double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Massi\(double\[\], double\[\], int, int\)') | Mass Index: Donald Dorsey's non\-directional measure of how the trading range itself is expanding or contracting\. The high\-low range is smoothed by an exponential moving average, that average is smoothed again by a second one of the same length, and the ratio of the first to the second is summed over a trailing window\. Read it as a bulge detector, not a direction\. A ratio above one means the range is widening faster than its own smoothing can absorb, so the sum rises; a narrowing range pulls it back down\. Dorsey's own rule is the "reversal bulge": the index rising above 27, then falling back under 26\.5, warns that the prevailing trend is about to reverse\. Which way it reverses has to come from a trend indicator, because the Mass Index has no sign of its own\. |
| [Massi\(int, int, double\[\], double\[\], int, int\)](TAMath.Massi.md#TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Massi\(int, int, double\[\], double\[\], int, int\)') | Mass Index: Donald Dorsey's non\-directional measure of how the trading range itself is expanding or contracting\. The high\-low range is smoothed by an exponential moving average, that average is smoothed again by a second one of the same length, and the ratio of the first to the second is summed over a trailing window\. Read it as a bulge detector, not a direction\. A ratio above one means the range is widening faster than its own smoothing can absorb, so the sum rises; a narrowing range pulls it back down\. Dorsey's own rule is the "reversal bulge": the index rising above 27, then falling back under 26\.5, warns that the prevailing trend is about to reverse\. Which way it reverses has to come from a trend indicator, because the Mass Index has no sign of its own\. |
| [Massi\(int, int, float\[\], float\[\], int, int\)](TAMath.Massi.md#TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Massi\(int, int, float\[\], float\[\], int, int\)') | Mass Index: Donald Dorsey's non\-directional measure of how the trading range itself is expanding or contracting\. The high\-low range is smoothed by an exponential moving average, that average is smoothed again by a second one of the same length, and the ratio of the first to the second is summed over a trailing window\. Read it as a bulge detector, not a direction\. A ratio above one means the range is widening faster than its own smoothing can absorb, so the sum rises; a narrowing range pulls it back down\. Dorsey's own rule is the "reversal bulge": the index rising above 27, then falling back under 26\.5, warns that the prevailing trend is about to reverse\. Which way it reverses has to come from a trend indicator, because the Mass Index has no sign of its own\. |

<a name='TechnicalAnalysis.Functions.TAMath.Massi(double[],double[],int,int)'></a>

## TAMath\.Massi\(double\[\], double\[\], int, int\) Method

Mass Index: Donald Dorsey's non\-directional measure of how the trading range itself is expanding or contracting\. The high\-low range is smoothed by an exponential moving average, that average is smoothed again by a second one of the same length, and the ratio of the first to the second is summed over a trailing window\. Read it as a bulge detector, not a direction\. A ratio above one means the range is widening faster than its own smoothing can absorb, so the sum rises; a narrowing range pulls it back down\. Dorsey's own rule is the "reversal bulge": the index rising above 27, then falling back under 26\.5, warns that the prevailing trend is about to reverse\. Which way it reverses has to come from a trend indicator, because the Mass Index has no sign of its own\.

```csharp
public static TechnicalAnalysis.Functions.MassiResult Massi(double[] high, double[] low, int fastPeriod=9, int slowPeriod=25);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Massi(double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(double[],double[],int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in each of the two exponential averages of the high\-low range \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(double[],double[],int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars the ratio is summed over \(default 25; range 2\.\.100000\)\.

#### Returns
[MassiResult](MassiResult.md 'TechnicalAnalysis\.Functions\.MassiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int)'></a>

## TAMath\.Massi\(int, int, double\[\], double\[\], int, int\) Method

Mass Index: Donald Dorsey's non\-directional measure of how the trading range itself is expanding or contracting\. The high\-low range is smoothed by an exponential moving average, that average is smoothed again by a second one of the same length, and the ratio of the first to the second is summed over a trailing window\. Read it as a bulge detector, not a direction\. A ratio above one means the range is widening faster than its own smoothing can absorb, so the sum rises; a narrowing range pulls it back down\. Dorsey's own rule is the "reversal bulge": the index rising above 27, then falling back under 26\.5, warns that the prevailing trend is about to reverse\. Which way it reverses has to come from a trend indicator, because the Mass Index has no sign of its own\.

```csharp
public static TechnicalAnalysis.Functions.MassiResult Massi(int startIdx, int endIdx, double[] high, double[] low, int fastPeriod=9, int slowPeriod=25);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in each of the two exponential averages of the high\-low range \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,double[],double[],int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars the ratio is summed over \(default 25; range 2\.\.100000\)\.

#### Returns
[MassiResult](MassiResult.md 'TechnicalAnalysis\.Functions\.MassiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int)'></a>

## TAMath\.Massi\(int, int, float\[\], float\[\], int, int\) Method

Mass Index: Donald Dorsey's non\-directional measure of how the trading range itself is expanding or contracting\. The high\-low range is smoothed by an exponential moving average, that average is smoothed again by a second one of the same length, and the ratio of the first to the second is summed over a trailing window\. Read it as a bulge detector, not a direction\. A ratio above one means the range is widening faster than its own smoothing can absorb, so the sum rises; a narrowing range pulls it back down\. Dorsey's own rule is the "reversal bulge": the index rising above 27, then falling back under 26\.5, warns that the prevailing trend is about to reverse\. Which way it reverses has to come from a trend indicator, because the Mass Index has no sign of its own\.

```csharp
public static TechnicalAnalysis.Functions.MassiResult Massi(int startIdx, int endIdx, float[] high, float[] low, int fastPeriod=9, int slowPeriod=25);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in each of the two exponential averages of the high\-low range \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Massi(int,int,float[],float[],int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars the ratio is summed over \(default 25; range 2\.\.100000\)\.

#### Returns
[MassiResult](MassiResult.md 'TechnicalAnalysis\.Functions\.MassiResult')  
The values, from the bar `BegIdx`\.