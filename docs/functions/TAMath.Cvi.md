#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cvi Method

| Overloads | |
| :--- | :--- |
| [Cvi\(double\[\], double\[\], int, int\)](TAMath.Cvi.md#TechnicalAnalysis.Functions.TAMath.Cvi(double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cvi\(double\[\], double\[\], int, int\)') | Chaikin's Volatility: Marc Chaikin's reading of how fast a market's daily trading range is widening or narrowing\. The high\-low spread is smoothed by an exponential moving average, and the indicator reports the percent that average has changed over a lookback of its own\. Read it as a rate of expansion\. Positive means the smoothed range is wider than it was; negative means it has contracted\. Chaikin's own interpretation is contrarian on the fast side: a range that widens sharply over a short span is typical of the panic near a market bottom, while a range that narrows steadily over a long span is typical of a market topping out\. It measures range, not direction, so it says nothing about which way price is heading\. |
| [Cvi\(int, int, double\[\], double\[\], int, int\)](TAMath.Cvi.md#TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cvi\(int, int, double\[\], double\[\], int, int\)') | Chaikin's Volatility: Marc Chaikin's reading of how fast a market's daily trading range is widening or narrowing\. The high\-low spread is smoothed by an exponential moving average, and the indicator reports the percent that average has changed over a lookback of its own\. Read it as a rate of expansion\. Positive means the smoothed range is wider than it was; negative means it has contracted\. Chaikin's own interpretation is contrarian on the fast side: a range that widens sharply over a short span is typical of the panic near a market bottom, while a range that narrows steadily over a long span is typical of a market topping out\. It measures range, not direction, so it says nothing about which way price is heading\. |
| [Cvi\(int, int, float\[\], float\[\], int, int\)](TAMath.Cvi.md#TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Cvi\(int, int, float\[\], float\[\], int, int\)') | Chaikin's Volatility: Marc Chaikin's reading of how fast a market's daily trading range is widening or narrowing\. The high\-low spread is smoothed by an exponential moving average, and the indicator reports the percent that average has changed over a lookback of its own\. Read it as a rate of expansion\. Positive means the smoothed range is wider than it was; negative means it has contracted\. Chaikin's own interpretation is contrarian on the fast side: a range that widens sharply over a short span is typical of the panic near a market bottom, while a range that narrows steadily over a long span is typical of a market topping out\. It measures range, not direction, so it says nothing about which way price is heading\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(double[],double[],int,int)'></a>

## TAMath\.Cvi\(double\[\], double\[\], int, int\) Method

Chaikin's Volatility: Marc Chaikin's reading of how fast a market's daily trading range is widening or narrowing\. The high\-low spread is smoothed by an exponential moving average, and the indicator reports the percent that average has changed over a lookback of its own\. Read it as a rate of expansion\. Positive means the smoothed range is wider than it was; negative means it has contracted\. Chaikin's own interpretation is contrarian on the fast side: a range that widens sharply over a short span is typical of the panic near a market bottom, while a range that narrows steadily over a long span is typical of a market topping out\. It measures range, not direction, so it says nothing about which way price is heading\.

```csharp
public static TechnicalAnalysis.Functions.CviResult Cvi(double[] high, double[] low, int timePeriod=10, int rocPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(double[],double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average of the high\-low spread \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(double[],double[],int,int).rocPeriod'></a>

`rocPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many bars back the percent change reaches \(default 10; range 1\.\.100000\)\.

#### Returns
[CviResult](CviResult.md 'TechnicalAnalysis\.Functions\.CviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int)'></a>

## TAMath\.Cvi\(int, int, double\[\], double\[\], int, int\) Method

Chaikin's Volatility: Marc Chaikin's reading of how fast a market's daily trading range is widening or narrowing\. The high\-low spread is smoothed by an exponential moving average, and the indicator reports the percent that average has changed over a lookback of its own\. Read it as a rate of expansion\. Positive means the smoothed range is wider than it was; negative means it has contracted\. Chaikin's own interpretation is contrarian on the fast side: a range that widens sharply over a short span is typical of the panic near a market bottom, while a range that narrows steadily over a long span is typical of a market topping out\. It measures range, not direction, so it says nothing about which way price is heading\.

```csharp
public static TechnicalAnalysis.Functions.CviResult Cvi(int startIdx, int endIdx, double[] high, double[] low, int timePeriod=10, int rocPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average of the high\-low spread \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,double[],double[],int,int).rocPeriod'></a>

`rocPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many bars back the percent change reaches \(default 10; range 1\.\.100000\)\.

#### Returns
[CviResult](CviResult.md 'TechnicalAnalysis\.Functions\.CviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int)'></a>

## TAMath\.Cvi\(int, int, float\[\], float\[\], int, int\) Method

Chaikin's Volatility: Marc Chaikin's reading of how fast a market's daily trading range is widening or narrowing\. The high\-low spread is smoothed by an exponential moving average, and the indicator reports the percent that average has changed over a lookback of its own\. Read it as a rate of expansion\. Positive means the smoothed range is wider than it was; negative means it has contracted\. Chaikin's own interpretation is contrarian on the fast side: a range that widens sharply over a short span is typical of the panic near a market bottom, while a range that narrows steadily over a long span is typical of a market topping out\. It measures range, not direction, so it says nothing about which way price is heading\.

```csharp
public static TechnicalAnalysis.Functions.CviResult Cvi(int startIdx, int endIdx, float[] high, float[] low, int timePeriod=10, int rocPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average of the high\-low spread \(default 10; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Cvi(int,int,float[],float[],int,int).rocPeriod'></a>

`rocPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

How many bars back the percent change reaches \(default 10; range 1\.\.100000\)\.

#### Returns
[CviResult](CviResult.md 'TechnicalAnalysis\.Functions\.CviResult')  
The values, from the bar `BegIdx`\.