#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.PercentRank Method

| Overloads | |
| :--- | :--- |
| [PercentRank\(double\[\], int\)](TAMath.PercentRank.md#TechnicalAnalysis.Functions.TAMath.PercentRank(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.PercentRank\(double\[\], int\)') | Percent Rank: where the current value sits inside the distribution of the values that came before it, as a percentage\. Each bar is compared against the `timePeriod` values immediately preceding it — the current bar is not part of its own comparison set — and the output is the share of them it exceeds\. 0 means the current value is at or below every one of them, 100 means it is above all of them, 50 means it is above half\. It is a distribution\-relative reading rather than a price\-relative one: unlike an oscillator built from ranges or averages, it says nothing about how far the value moved, only how many of its recent predecessors it overtook\. That makes it flat\-scaled across instruments and directly comparable between them\. It is best known as the third leg of Connors' ConnorsRSI, applied there to one\-day returns rather than to price\. |
| [PercentRank\(int, int, double\[\], int\)](TAMath.PercentRank.md#TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.PercentRank\(int, int, double\[\], int\)') | Percent Rank: where the current value sits inside the distribution of the values that came before it, as a percentage\. Each bar is compared against the `timePeriod` values immediately preceding it — the current bar is not part of its own comparison set — and the output is the share of them it exceeds\. 0 means the current value is at or below every one of them, 100 means it is above all of them, 50 means it is above half\. It is a distribution\-relative reading rather than a price\-relative one: unlike an oscillator built from ranges or averages, it says nothing about how far the value moved, only how many of its recent predecessors it overtook\. That makes it flat\-scaled across instruments and directly comparable between them\. It is best known as the third leg of Connors' ConnorsRSI, applied there to one\-day returns rather than to price\. |
| [PercentRank\(int, int, float\[\], int\)](TAMath.PercentRank.md#TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.PercentRank\(int, int, float\[\], int\)') | Percent Rank: where the current value sits inside the distribution of the values that came before it, as a percentage\. Each bar is compared against the `timePeriod` values immediately preceding it — the current bar is not part of its own comparison set — and the output is the share of them it exceeds\. 0 means the current value is at or below every one of them, 100 means it is above all of them, 50 means it is above half\. It is a distribution\-relative reading rather than a price\-relative one: unlike an oscillator built from ranges or averages, it says nothing about how far the value moved, only how many of its recent predecessors it overtook\. That makes it flat\-scaled across instruments and directly comparable between them\. It is best known as the third leg of Connors' ConnorsRSI, applied there to one\-day returns rather than to price\. |

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(double[],int)'></a>

## TAMath\.PercentRank\(double\[\], int\) Method

Percent Rank: where the current value sits inside the distribution of the values that came before it, as a percentage\. Each bar is compared against the `timePeriod` values immediately preceding it — the current bar is not part of its own comparison set — and the output is the share of them it exceeds\. 0 means the current value is at or below every one of them, 100 means it is above all of them, 50 means it is above half\. It is a distribution\-relative reading rather than a price\-relative one: unlike an oscillator built from ranges or averages, it says nothing about how far the value moved, only how many of its recent predecessors it overtook\. That makes it flat\-scaled across instruments and directly comparable between them\. It is best known as the third leg of Connors' ConnorsRSI, applied there to one\-day returns rather than to price\.

```csharp
public static TechnicalAnalysis.Functions.PercentRankResult PercentRank(double[] real, int timePeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of preceding values the current value is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[PercentRankResult](PercentRankResult.md 'TechnicalAnalysis\.Functions\.PercentRankResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int)'></a>

## TAMath\.PercentRank\(int, int, double\[\], int\) Method

Percent Rank: where the current value sits inside the distribution of the values that came before it, as a percentage\. Each bar is compared against the `timePeriod` values immediately preceding it — the current bar is not part of its own comparison set — and the output is the share of them it exceeds\. 0 means the current value is at or below every one of them, 100 means it is above all of them, 50 means it is above half\. It is a distribution\-relative reading rather than a price\-relative one: unlike an oscillator built from ranges or averages, it says nothing about how far the value moved, only how many of its recent predecessors it overtook\. That makes it flat\-scaled across instruments and directly comparable between them\. It is best known as the third leg of Connors' ConnorsRSI, applied there to one\-day returns rather than to price\.

```csharp
public static TechnicalAnalysis.Functions.PercentRankResult PercentRank(int startIdx, int endIdx, double[] real, int timePeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of preceding values the current value is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[PercentRankResult](PercentRankResult.md 'TechnicalAnalysis\.Functions\.PercentRankResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,float[],int)'></a>

## TAMath\.PercentRank\(int, int, float\[\], int\) Method

Percent Rank: where the current value sits inside the distribution of the values that came before it, as a percentage\. Each bar is compared against the `timePeriod` values immediately preceding it — the current bar is not part of its own comparison set — and the output is the share of them it exceeds\. 0 means the current value is at or below every one of them, 100 means it is above all of them, 50 means it is above half\. It is a distribution\-relative reading rather than a price\-relative one: unlike an oscillator built from ranges or averages, it says nothing about how far the value moved, only how many of its recent predecessors it overtook\. That makes it flat\-scaled across instruments and directly comparable between them\. It is best known as the third leg of Connors' ConnorsRSI, applied there to one\-day returns rather than to price\.

```csharp
public static TechnicalAnalysis.Functions.PercentRankResult PercentRank(int startIdx, int endIdx, float[] real, int timePeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.PercentRank(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of preceding values the current value is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[PercentRankResult](PercentRankResult.md 'TechnicalAnalysis\.Functions\.PercentRankResult')  
The values, from the bar `BegIdx`\.