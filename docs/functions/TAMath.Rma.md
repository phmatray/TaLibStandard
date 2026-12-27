#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Rma Method

| Overloads | |
| :--- | :--- |
| [Rma\(double\[\], int\)](TAMath.Rma.md#TechnicalAnalysis.Functions.TAMath.Rma(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rma\(double\[\], int\)') | Wilder's smoothed moving average: an exponential average whose smoothing factor is the reciprocal of the period rather than the `2/(n+1)` of a classic EMA, seeded with a simple average of the first window\. J\. Welles Wilder Jr\. introduced it in 1978 as the smoothing inside RSI, ATR and the directional\-movement family; this exposes it as a moving average in its own right\. Because the smoothing factor is smaller than an EMA's at the same period, RMA reacts more slowly and gives noticeably more weight to old data: it takes about twice the period to shed the influence of a bar\. Read it as a slow trend line — direction and slope matter, individual crossings much less than on a faster average\. RMA is also selectable as a moving\-average type \(`TA_MAType_RMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. It travels under five names for one object: RMA \(TradingView, pandas\-ta\), SMMA \(MetaTrader\), Wilder's Smoothing or Wilder's Average \(thinkorswim\), `wilders` \(Tulip\), WilderMA \(Wealth\-Lab\)\. |
| [Rma\(int, int, double\[\], int\)](TAMath.Rma.md#TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rma\(int, int, double\[\], int\)') | Wilder's smoothed moving average: an exponential average whose smoothing factor is the reciprocal of the period rather than the `2/(n+1)` of a classic EMA, seeded with a simple average of the first window\. J\. Welles Wilder Jr\. introduced it in 1978 as the smoothing inside RSI, ATR and the directional\-movement family; this exposes it as a moving average in its own right\. Because the smoothing factor is smaller than an EMA's at the same period, RMA reacts more slowly and gives noticeably more weight to old data: it takes about twice the period to shed the influence of a bar\. Read it as a slow trend line — direction and slope matter, individual crossings much less than on a faster average\. RMA is also selectable as a moving\-average type \(`TA_MAType_RMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. It travels under five names for one object: RMA \(TradingView, pandas\-ta\), SMMA \(MetaTrader\), Wilder's Smoothing or Wilder's Average \(thinkorswim\), `wilders` \(Tulip\), WilderMA \(Wealth\-Lab\)\. |
| [Rma\(int, int, float\[\], int\)](TAMath.Rma.md#TechnicalAnalysis.Functions.TAMath.Rma(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rma\(int, int, float\[\], int\)') | Wilder's smoothed moving average: an exponential average whose smoothing factor is the reciprocal of the period rather than the `2/(n+1)` of a classic EMA, seeded with a simple average of the first window\. J\. Welles Wilder Jr\. introduced it in 1978 as the smoothing inside RSI, ATR and the directional\-movement family; this exposes it as a moving average in its own right\. Because the smoothing factor is smaller than an EMA's at the same period, RMA reacts more slowly and gives noticeably more weight to old data: it takes about twice the period to shed the influence of a bar\. Read it as a slow trend line — direction and slope matter, individual crossings much less than on a faster average\. RMA is also selectable as a moving\-average type \(`TA_MAType_RMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. It travels under five names for one object: RMA \(TradingView, pandas\-ta\), SMMA \(MetaTrader\), Wilder's Smoothing or Wilder's Average \(thinkorswim\), `wilders` \(Tulip\), WilderMA \(Wealth\-Lab\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Rma(double[],int)'></a>

## TAMath\.Rma\(double\[\], int\) Method

Wilder's smoothed moving average: an exponential average whose smoothing factor is the reciprocal of the period rather than the `2/(n+1)` of a classic EMA, seeded with a simple average of the first window\. J\. Welles Wilder Jr\. introduced it in 1978 as the smoothing inside RSI, ATR and the directional\-movement family; this exposes it as a moving average in its own right\. Because the smoothing factor is smaller than an EMA's at the same period, RMA reacts more slowly and gives noticeably more weight to old data: it takes about twice the period to shed the influence of a bar\. Read it as a slow trend line — direction and slope matter, individual crossings much less than on a faster average\. RMA is also selectable as a moving\-average type \(`TA_MAType_RMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. It travels under five names for one object: RMA \(TradingView, pandas\-ta\), SMMA \(MetaTrader\), Wilder's Smoothing or Wilder's Average \(thinkorswim\), `wilders` \(Tulip\), WilderMA \(Wealth\-Lab\)\.

```csharp
public static TechnicalAnalysis.Functions.RmaResult Rma(double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rma(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the seed window, and the reciprocal of the smoothing factor \(default 30; range 1\.\.100000\)\.

#### Returns
[RmaResult](RmaResult.md 'TechnicalAnalysis\.Functions\.RmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int)'></a>

## TAMath\.Rma\(int, int, double\[\], int\) Method

Wilder's smoothed moving average: an exponential average whose smoothing factor is the reciprocal of the period rather than the `2/(n+1)` of a classic EMA, seeded with a simple average of the first window\. J\. Welles Wilder Jr\. introduced it in 1978 as the smoothing inside RSI, ATR and the directional\-movement family; this exposes it as a moving average in its own right\. Because the smoothing factor is smaller than an EMA's at the same period, RMA reacts more slowly and gives noticeably more weight to old data: it takes about twice the period to shed the influence of a bar\. Read it as a slow trend line — direction and slope matter, individual crossings much less than on a faster average\. RMA is also selectable as a moving\-average type \(`TA_MAType_RMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. It travels under five names for one object: RMA \(TradingView, pandas\-ta\), SMMA \(MetaTrader\), Wilder's Smoothing or Wilder's Average \(thinkorswim\), `wilders` \(Tulip\), WilderMA \(Wealth\-Lab\)\.

```csharp
public static TechnicalAnalysis.Functions.RmaResult Rma(int startIdx, int endIdx, double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the seed window, and the reciprocal of the smoothing factor \(default 30; range 1\.\.100000\)\.

#### Returns
[RmaResult](RmaResult.md 'TechnicalAnalysis\.Functions\.RmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,float[],int)'></a>

## TAMath\.Rma\(int, int, float\[\], int\) Method

Wilder's smoothed moving average: an exponential average whose smoothing factor is the reciprocal of the period rather than the `2/(n+1)` of a classic EMA, seeded with a simple average of the first window\. J\. Welles Wilder Jr\. introduced it in 1978 as the smoothing inside RSI, ATR and the directional\-movement family; this exposes it as a moving average in its own right\. Because the smoothing factor is smaller than an EMA's at the same period, RMA reacts more slowly and gives noticeably more weight to old data: it takes about twice the period to shed the influence of a bar\. Read it as a slow trend line — direction and slope matter, individual crossings much less than on a faster average\. RMA is also selectable as a moving\-average type \(`TA_MAType_RMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. It travels under five names for one object: RMA \(TradingView, pandas\-ta\), SMMA \(MetaTrader\), Wilder's Smoothing or Wilder's Average \(thinkorswim\), `wilders` \(Tulip\), WilderMA \(Wealth\-Lab\)\.

```csharp
public static TechnicalAnalysis.Functions.RmaResult Rma(int startIdx, int endIdx, float[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Rma(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the seed window, and the reciprocal of the smoothing factor \(default 30; range 1\.\.100000\)\.

#### Returns
[RmaResult](RmaResult.md 'TechnicalAnalysis\.Functions\.RmaResult')  
The values, from the bar `BegIdx`\.