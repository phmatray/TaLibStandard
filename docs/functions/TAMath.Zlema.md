#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Zlema Method

| Overloads | |
| :--- | :--- |
| [Zlema\(double\[\], int\)](TAMath.Zlema.md#TechnicalAnalysis.Functions.TAMath.Zlema(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Zlema\(double\[\], int\)') | Zero\-Lag Exponential Moving Average: an [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') applied not to price but to a de\-lagged series that extrapolates price forward by the EMA's own lag, cancelling that lag to first order\. It tracks a trend far more closely than an EMA of the same length, at the cost of overshooting sharp reversals — the extrapolation keeps pushing in the old direction for a bar or two\. Read it as an EMA that turns sooner: crossings of price and average, and changes in its slope, arrive earlier than the equivalent EMA signal, and its overshoot after a spike is a property of the filter rather than a move in the market\. ZLEMA is also selectable as a moving\-average type \(`TA_MAType_ZLEMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. |
| [Zlema\(int, int, double\[\], int\)](TAMath.Zlema.md#TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Zlema\(int, int, double\[\], int\)') | Zero\-Lag Exponential Moving Average: an [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') applied not to price but to a de\-lagged series that extrapolates price forward by the EMA's own lag, cancelling that lag to first order\. It tracks a trend far more closely than an EMA of the same length, at the cost of overshooting sharp reversals — the extrapolation keeps pushing in the old direction for a bar or two\. Read it as an EMA that turns sooner: crossings of price and average, and changes in its slope, arrive earlier than the equivalent EMA signal, and its overshoot after a spike is a property of the filter rather than a move in the market\. ZLEMA is also selectable as a moving\-average type \(`TA_MAType_ZLEMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. |
| [Zlema\(int, int, float\[\], int\)](TAMath.Zlema.md#TechnicalAnalysis.Functions.TAMath.Zlema(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Zlema\(int, int, float\[\], int\)') | Zero\-Lag Exponential Moving Average: an [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') applied not to price but to a de\-lagged series that extrapolates price forward by the EMA's own lag, cancelling that lag to first order\. It tracks a trend far more closely than an EMA of the same length, at the cost of overshooting sharp reversals — the extrapolation keeps pushing in the old direction for a bar or two\. Read it as an EMA that turns sooner: crossings of price and average, and changes in its slope, arrive earlier than the equivalent EMA signal, and its overshoot after a spike is a property of the filter rather than a move in the market\. ZLEMA is also selectable as a moving\-average type \(`TA_MAType_ZLEMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(double[],int)'></a>

## TAMath\.Zlema\(double\[\], int\) Method

Zero\-Lag Exponential Moving Average: an [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') applied not to price but to a de\-lagged series that extrapolates price forward by the EMA's own lag, cancelling that lag to first order\. It tracks a trend far more closely than an EMA of the same length, at the cost of overshooting sharp reversals — the extrapolation keeps pushing in the old direction for a bar or two\. Read it as an EMA that turns sooner: crossings of price and average, and changes in its slope, arrive earlier than the equivalent EMA signal, and its overshoot after a spike is a property of the filter rather than a move in the market\. ZLEMA is also selectable as a moving\-average type \(`TA_MAType_ZLEMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\.

```csharp
public static TechnicalAnalysis.Functions.ZlemaResult Zlema(double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average; the de\-lag distance derives from it \(default 30; range 1\.\.100000\)\.

#### Returns
[ZlemaResult](ZlemaResult.md 'TechnicalAnalysis\.Functions\.ZlemaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int)'></a>

## TAMath\.Zlema\(int, int, double\[\], int\) Method

Zero\-Lag Exponential Moving Average: an [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') applied not to price but to a de\-lagged series that extrapolates price forward by the EMA's own lag, cancelling that lag to first order\. It tracks a trend far more closely than an EMA of the same length, at the cost of overshooting sharp reversals — the extrapolation keeps pushing in the old direction for a bar or two\. Read it as an EMA that turns sooner: crossings of price and average, and changes in its slope, arrive earlier than the equivalent EMA signal, and its overshoot after a spike is a property of the filter rather than a move in the market\. ZLEMA is also selectable as a moving\-average type \(`TA_MAType_ZLEMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\.

```csharp
public static TechnicalAnalysis.Functions.ZlemaResult Zlema(int startIdx, int endIdx, double[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average; the de\-lag distance derives from it \(default 30; range 1\.\.100000\)\.

#### Returns
[ZlemaResult](ZlemaResult.md 'TechnicalAnalysis\.Functions\.ZlemaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,float[],int)'></a>

## TAMath\.Zlema\(int, int, float\[\], int\) Method

Zero\-Lag Exponential Moving Average: an [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') applied not to price but to a de\-lagged series that extrapolates price forward by the EMA's own lag, cancelling that lag to first order\. It tracks a trend far more closely than an EMA of the same length, at the cost of overshooting sharp reversals — the extrapolation keeps pushing in the old direction for a bar or two\. Read it as an EMA that turns sooner: crossings of price and average, and changes in its slope, arrive earlier than the equivalent EMA signal, and its overshoot after a spike is a property of the filter rather than a move in the market\. ZLEMA is also selectable as a moving\-average type \(`TA_MAType_ZLEMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\.

```csharp
public static TechnicalAnalysis.Functions.ZlemaResult Zlema(int startIdx, int endIdx, float[] real, int timePeriod=30);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Zlema(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the exponential average; the de\-lag distance derives from it \(default 30; range 1\.\.100000\)\.

#### Returns
[ZlemaResult](ZlemaResult.md 'TechnicalAnalysis\.Functions\.ZlemaResult')  
The values, from the bar `BegIdx`\.