#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Hma Method

| Overloads | |
| :--- | :--- |
| [Hma\(double\[\], int\)](TAMath.Hma.md#TechnicalAnalysis.Functions.TAMath.Hma(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Hma\(double\[\], int\)') | Hull Moving Average, published by Alan Hull in 2005: a moving average built to track price with far less lag than an [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') or [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') of the same length while staying smooth\. It first removes lag by doubling a half\-period [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') and subtracting the full\-period one — extrapolating the average toward current price — then smooths that de\-lagged series with a final WMA over the square root of the period\. HMA is also selectable as a moving\-average type \(`TA_MAType_HMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. |
| [Hma\(int, int, double\[\], int\)](TAMath.Hma.md#TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Hma\(int, int, double\[\], int\)') | Hull Moving Average, published by Alan Hull in 2005: a moving average built to track price with far less lag than an [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') or [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') of the same length while staying smooth\. It first removes lag by doubling a half\-period [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') and subtracting the full\-period one — extrapolating the average toward current price — then smooths that de\-lagged series with a final WMA over the square root of the period\. HMA is also selectable as a moving\-average type \(`TA_MAType_HMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. |
| [Hma\(int, int, float\[\], int\)](TAMath.Hma.md#TechnicalAnalysis.Functions.TAMath.Hma(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Hma\(int, int, float\[\], int\)') | Hull Moving Average, published by Alan Hull in 2005: a moving average built to track price with far less lag than an [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') or [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') of the same length while staying smooth\. It first removes lag by doubling a half\-period [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') and subtracting the full\-period one — extrapolating the average toward current price — then smooths that de\-lagged series with a final WMA over the square root of the period\. HMA is also selectable as a moving\-average type \(`TA_MAType_HMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Hma(double[],int)'></a>

## TAMath\.Hma\(double\[\], int\) Method

Hull Moving Average, published by Alan Hull in 2005: a moving average built to track price with far less lag than an [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') or [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') of the same length while staying smooth\. It first removes lag by doubling a half\-period [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') and subtracting the full\-period one — extrapolating the average toward current price — then smooths that de\-lagged series with a final WMA over the square root of the period\. HMA is also selectable as a moving\-average type \(`TA_MAType_HMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\.

```csharp
public static TechnicalAnalysis.Functions.HmaResult Hma(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Hma(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the full\-period WMA; the half and square\-root periods derive from it \(default 20; range 1\.\.100000\)\.

#### Returns
[HmaResult](HmaResult.md 'TechnicalAnalysis\.Functions\.HmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int)'></a>

## TAMath\.Hma\(int, int, double\[\], int\) Method

Hull Moving Average, published by Alan Hull in 2005: a moving average built to track price with far less lag than an [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') or [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') of the same length while staying smooth\. It first removes lag by doubling a half\-period [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') and subtracting the full\-period one — extrapolating the average toward current price — then smooths that de\-lagged series with a final WMA over the square root of the period\. HMA is also selectable as a moving\-average type \(`TA_MAType_HMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\.

```csharp
public static TechnicalAnalysis.Functions.HmaResult Hma(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the full\-period WMA; the half and square\-root periods derive from it \(default 20; range 1\.\.100000\)\.

#### Returns
[HmaResult](HmaResult.md 'TechnicalAnalysis\.Functions\.HmaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,float[],int)'></a>

## TAMath\.Hma\(int, int, float\[\], int\) Method

Hull Moving Average, published by Alan Hull in 2005: a moving average built to track price with far less lag than an [SMA](https://ta-lib.org/functions/sma 'https://ta\-lib\.org/functions/sma'), [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') or [EMA](https://ta-lib.org/functions/ema 'https://ta\-lib\.org/functions/ema') of the same length while staying smooth\. It first removes lag by doubling a half\-period [WMA](https://ta-lib.org/functions/wma 'https://ta\-lib\.org/functions/wma') and subtracting the full\-period one — extrapolating the average toward current price — then smooths that de\-lagged series with a final WMA over the square root of the period\. HMA is also selectable as a moving\-average type \(`TA_MAType_HMA`\) wherever an `maType` parameter is accepted \([MA](https://ta-lib.org/functions/ma 'https://ta\-lib\.org/functions/ma'), [BBANDS](https://ta-lib.org/functions/bbands 'https://ta\-lib\.org/functions/bbands'), [STOCH](https://ta-lib.org/functions/stoch 'https://ta\-lib\.org/functions/stoch'), [MACDEXT](https://ta-lib.org/functions/macdext 'https://ta\-lib\.org/functions/macdext'), \.\.\.\)\.

```csharp
public static TechnicalAnalysis.Functions.HmaResult Hma(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price series, close by convention\.

<a name='TechnicalAnalysis.Functions.TAMath.Hma(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the full\-period WMA; the half and square\-root periods derive from it \(default 20; range 1\.\.100000\)\.

#### Returns
[HmaResult](HmaResult.md 'TechnicalAnalysis\.Functions\.HmaResult')  
The values, from the bar `BegIdx`\.