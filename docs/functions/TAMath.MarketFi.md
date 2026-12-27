#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.MarketFi Method

| Overloads | |
| :--- | :--- |
| [MarketFi\(double\[\], double\[\], double\[\]\)](TAMath.MarketFi.md#TechnicalAnalysis.Functions.TAMath.MarketFi(double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.MarketFi\(double\[\], double\[\], double\[\]\)') | Bill Williams' Market Facilitation Index \(\<i\>Trading Chaos\</i\>, 1995\): the price range a bar travelled per unit of volume traded — how much movement the market "facilitated" per tick\. A rising index on rising volume is read as a move the market is absorbing; a rising index on falling volume as one it is not\. Retail material commonly abbreviates this "MFI" or "BW MFI"\. TA\-Lib already ships `TA_MFI` for the Money Flow Index, so this carries the `MARKETFI` name used by Tulip and pandas\-ta\-classic\. Charting packages often overlay a four\-state colour code \(green / fade / fake / squat\) derived from the signs of the bar\-to\-bar change in this index and in volume\. That is an interpretive layer on top of the series, not part of it; `Real` is the scalar only\. |
| [MarketFi\(int, int, double\[\], double\[\], double\[\]\)](TAMath.MarketFi.md#TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.MarketFi\(int, int, double\[\], double\[\], double\[\]\)') | Bill Williams' Market Facilitation Index \(\<i\>Trading Chaos\</i\>, 1995\): the price range a bar travelled per unit of volume traded — how much movement the market "facilitated" per tick\. A rising index on rising volume is read as a move the market is absorbing; a rising index on falling volume as one it is not\. Retail material commonly abbreviates this "MFI" or "BW MFI"\. TA\-Lib already ships `TA_MFI` for the Money Flow Index, so this carries the `MARKETFI` name used by Tulip and pandas\-ta\-classic\. Charting packages often overlay a four\-state colour code \(green / fade / fake / squat\) derived from the signs of the bar\-to\-bar change in this index and in volume\. That is an interpretive layer on top of the series, not part of it; `Real` is the scalar only\. |
| [MarketFi\(int, int, float\[\], float\[\], float\[\]\)](TAMath.MarketFi.md#TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.MarketFi\(int, int, float\[\], float\[\], float\[\]\)') | Bill Williams' Market Facilitation Index \(\<i\>Trading Chaos\</i\>, 1995\): the price range a bar travelled per unit of volume traded — how much movement the market "facilitated" per tick\. A rising index on rising volume is read as a move the market is absorbing; a rising index on falling volume as one it is not\. Retail material commonly abbreviates this "MFI" or "BW MFI"\. TA\-Lib already ships `TA_MFI` for the Money Flow Index, so this carries the `MARKETFI` name used by Tulip and pandas\-ta\-classic\. Charting packages often overlay a four\-state colour code \(green / fade / fake / squat\) derived from the signs of the bar\-to\-bar change in this index and in volume\. That is an interpretive layer on top of the series, not part of it; `Real` is the scalar only\. |

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(double[],double[],double[])'></a>

## TAMath\.MarketFi\(double\[\], double\[\], double\[\]\) Method

Bill Williams' Market Facilitation Index \(\<i\>Trading Chaos\</i\>, 1995\): the price range a bar travelled per unit of volume traded — how much movement the market "facilitated" per tick\. A rising index on rising volume is read as a move the market is absorbing; a rising index on falling volume as one it is not\. Retail material commonly abbreviates this "MFI" or "BW MFI"\. TA\-Lib already ships `TA_MFI` for the Money Flow Index, so this carries the `MARKETFI` name used by Tulip and pandas\-ta\-classic\. Charting packages often overlay a four\-state colour code \(green / fade / fake / squat\) derived from the signs of the bar\-to\-bar change in this index and in volume\. That is an interpretive layer on top of the series, not part of it; `Real` is the scalar only\.

```csharp
public static TechnicalAnalysis.Functions.MarketFiResult MarketFi(double[] high, double[] low, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(double[],double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[MarketFiResult](MarketFiResult.md 'TechnicalAnalysis\.Functions\.MarketFiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[])'></a>

## TAMath\.MarketFi\(int, int, double\[\], double\[\], double\[\]\) Method

Bill Williams' Market Facilitation Index \(\<i\>Trading Chaos\</i\>, 1995\): the price range a bar travelled per unit of volume traded — how much movement the market "facilitated" per tick\. A rising index on rising volume is read as a move the market is absorbing; a rising index on falling volume as one it is not\. Retail material commonly abbreviates this "MFI" or "BW MFI"\. TA\-Lib already ships `TA_MFI` for the Money Flow Index, so this carries the `MARKETFI` name used by Tulip and pandas\-ta\-classic\. Charting packages often overlay a four\-state colour code \(green / fade / fake / squat\) derived from the signs of the bar\-to\-bar change in this index and in volume\. That is an interpretive layer on top of the series, not part of it; `Real` is the scalar only\.

```csharp
public static TechnicalAnalysis.Functions.MarketFiResult MarketFi(int startIdx, int endIdx, double[] high, double[] low, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,double[],double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[MarketFiResult](MarketFiResult.md 'TechnicalAnalysis\.Functions\.MarketFiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[])'></a>

## TAMath\.MarketFi\(int, int, float\[\], float\[\], float\[\]\) Method

Bill Williams' Market Facilitation Index \(\<i\>Trading Chaos\</i\>, 1995\): the price range a bar travelled per unit of volume traded — how much movement the market "facilitated" per tick\. A rising index on rising volume is read as a move the market is absorbing; a rising index on falling volume as one it is not\. Retail material commonly abbreviates this "MFI" or "BW MFI"\. TA\-Lib already ships `TA_MFI` for the Money Flow Index, so this carries the `MARKETFI` name used by Tulip and pandas\-ta\-classic\. Charting packages often overlay a four\-state colour code \(green / fade / fake / squat\) derived from the signs of the bar\-to\-bar change in this index and in volume\. That is an interpretive layer on top of the series, not part of it; `Real` is the scalar only\.

```csharp
public static TechnicalAnalysis.Functions.MarketFiResult MarketFi(int startIdx, int endIdx, float[] high, float[] low, float[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[]).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[]).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.MarketFi(int,int,float[],float[],float[]).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[MarketFiResult](MarketFiResult.md 'TechnicalAnalysis\.Functions\.MarketFiResult')  
The values, from the bar `BegIdx`\.