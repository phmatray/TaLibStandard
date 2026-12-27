#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Vwap Method

| Overloads | |
| :--- | :--- |
| [Vwap\(double\[\], double\[\], double\[\], double\[\]\)](TAMath.Vwap.md#TechnicalAnalysis.Functions.TAMath.Vwap(double[],double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Vwap\(double\[\], double\[\], double\[\], double\[\]\)') | Volume Weighted Average Price: the average price paid per unit of volume traded, accumulated from the first bar of the range onward\. Because every bar is weighted by the volume that traded on it, VWAP tracks where the bulk of the money actually changed hands rather than where the last trade printed\. Price above VWAP is read as buyers paying up relative to the session's average cost, price below it as the reverse, which is why execution desks quote fills against it\. VWAP is a running mean, not a moving average: it has no window and no decay, so each new bar carries a smaller share of the total and the line grows steadily more sluggish the further it runs from its anchor\. It stays within the range of the typical prices it averages, but over a long trending range it can sit far from the current price\. |
| [Vwap\(int, int, double\[\], double\[\], double\[\], double\[\]\)](TAMath.Vwap.md#TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Vwap\(int, int, double\[\], double\[\], double\[\], double\[\]\)') | Volume Weighted Average Price: the average price paid per unit of volume traded, accumulated from the first bar of the range onward\. Because every bar is weighted by the volume that traded on it, VWAP tracks where the bulk of the money actually changed hands rather than where the last trade printed\. Price above VWAP is read as buyers paying up relative to the session's average cost, price below it as the reverse, which is why execution desks quote fills against it\. VWAP is a running mean, not a moving average: it has no window and no decay, so each new bar carries a smaller share of the total and the line grows steadily more sluggish the further it runs from its anchor\. It stays within the range of the typical prices it averages, but over a long trending range it can sit far from the current price\. |
| [Vwap\(int, int, float\[\], float\[\], float\[\], float\[\]\)](TAMath.Vwap.md#TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Vwap\(int, int, float\[\], float\[\], float\[\], float\[\]\)') | Volume Weighted Average Price: the average price paid per unit of volume traded, accumulated from the first bar of the range onward\. Because every bar is weighted by the volume that traded on it, VWAP tracks where the bulk of the money actually changed hands rather than where the last trade printed\. Price above VWAP is read as buyers paying up relative to the session's average cost, price below it as the reverse, which is why execution desks quote fills against it\. VWAP is a running mean, not a moving average: it has no window and no decay, so each new bar carries a smaller share of the total and the line grows steadily more sluggish the further it runs from its anchor\. It stays within the range of the typical prices it averages, but over a long trending range it can sit far from the current price\. |

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(double[],double[],double[],double[])'></a>

## TAMath\.Vwap\(double\[\], double\[\], double\[\], double\[\]\) Method

Volume Weighted Average Price: the average price paid per unit of volume traded, accumulated from the first bar of the range onward\. Because every bar is weighted by the volume that traded on it, VWAP tracks where the bulk of the money actually changed hands rather than where the last trade printed\. Price above VWAP is read as buyers paying up relative to the session's average cost, price below it as the reverse, which is why execution desks quote fills against it\. VWAP is a running mean, not a moving average: it has no window and no decay, so each new bar carries a smaller share of the total and the line grows steadily more sluggish the further it runs from its anchor\. It stays within the range of the typical prices it averages, but over a long trending range it can sit far from the current price\.

```csharp
public static TechnicalAnalysis.Functions.VwapResult Vwap(double[] high, double[] low, double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(double[],double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(double[],double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(double[],double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(double[],double[],double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[VwapResult](VwapResult.md 'TechnicalAnalysis\.Functions\.VwapResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[])'></a>

## TAMath\.Vwap\(int, int, double\[\], double\[\], double\[\], double\[\]\) Method

Volume Weighted Average Price: the average price paid per unit of volume traded, accumulated from the first bar of the range onward\. Because every bar is weighted by the volume that traded on it, VWAP tracks where the bulk of the money actually changed hands rather than where the last trade printed\. Price above VWAP is read as buyers paying up relative to the session's average cost, price below it as the reverse, which is why execution desks quote fills against it\. VWAP is a running mean, not a moving average: it has no window and no decay, so each new bar carries a smaller share of the total and the line grows steadily more sluggish the further it runs from its anchor\. It stays within the range of the typical prices it averages, but over a long trending range it can sit far from the current price\.

```csharp
public static TechnicalAnalysis.Functions.VwapResult Vwap(int startIdx, int endIdx, double[] high, double[] low, double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,double[],double[],double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[VwapResult](VwapResult.md 'TechnicalAnalysis\.Functions\.VwapResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[])'></a>

## TAMath\.Vwap\(int, int, float\[\], float\[\], float\[\], float\[\]\) Method

Volume Weighted Average Price: the average price paid per unit of volume traded, accumulated from the first bar of the range onward\. Because every bar is weighted by the volume that traded on it, VWAP tracks where the bulk of the money actually changed hands rather than where the last trade printed\. Price above VWAP is read as buyers paying up relative to the session's average cost, price below it as the reverse, which is why execution desks quote fills against it\. VWAP is a running mean, not a moving average: it has no window and no decay, so each new bar carries a smaller share of the total and the line grows steadily more sluggish the further it runs from its anchor\. It stays within the range of the typical prices it averages, but over a long trending range it can sit far from the current price\.

```csharp
public static TechnicalAnalysis.Functions.VwapResult Vwap(int startIdx, int endIdx, float[] high, float[] low, float[] close, float[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Vwap(int,int,float[],float[],float[],float[]).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[VwapResult](VwapResult.md 'TechnicalAnalysis\.Functions\.VwapResult')  
The values, from the bar `BegIdx`\.