#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Fractal Method

| Overloads | |
| :--- | :--- |
| [Fractal\(double\[\], double\[\], int, int\)](TAMath.Fractal.md#TechnicalAnalysis.Functions.TAMath.Fractal(double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Fractal\(double\[\], double\[\], int, int\)') | Williams Fractal: a causal swing\-pivot detector\. A bar is a swing high when its high strictly exceeds the highs of the `leftBars` bars before it and the `rightBars` bars after it; a swing low is the mirror on the lows\. Bill Williams' original is the symmetric five\-candle case; independent left and right arms generalise it\. The right arm cannot be known until it has closed, so the value is written on the bar that completes the pivot, `rightBars` bars after the pivot itself\. Each output value therefore describes the bar `rightBars` back, not the bar it is written at: a flag at output index `k` names input bar `BegIdx + k - rightBars`, whose price is `inHigh[...]` / `inLow[...]` at that index\. The display shift both outputs report, `-rightBars`, is that offset: a chart draws each flag that many bars to the left\. The two outputs are independent flags rather than one signed value, because an outside bar can be a swing high and a swing low at once\. |
| [Fractal\(int, int, double\[\], double\[\], int, int\)](TAMath.Fractal.md#TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Fractal\(int, int, double\[\], double\[\], int, int\)') | Williams Fractal: a causal swing\-pivot detector\. A bar is a swing high when its high strictly exceeds the highs of the `leftBars` bars before it and the `rightBars` bars after it; a swing low is the mirror on the lows\. Bill Williams' original is the symmetric five\-candle case; independent left and right arms generalise it\. The right arm cannot be known until it has closed, so the value is written on the bar that completes the pivot, `rightBars` bars after the pivot itself\. Each output value therefore describes the bar `rightBars` back, not the bar it is written at: a flag at output index `k` names input bar `BegIdx + k - rightBars`, whose price is `inHigh[...]` / `inLow[...]` at that index\. The display shift both outputs report, `-rightBars`, is that offset: a chart draws each flag that many bars to the left\. The two outputs are independent flags rather than one signed value, because an outside bar can be a swing high and a swing low at once\. |
| [Fractal\(int, int, float\[\], float\[\], int, int\)](TAMath.Fractal.md#TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Fractal\(int, int, float\[\], float\[\], int, int\)') | Williams Fractal: a causal swing\-pivot detector\. A bar is a swing high when its high strictly exceeds the highs of the `leftBars` bars before it and the `rightBars` bars after it; a swing low is the mirror on the lows\. Bill Williams' original is the symmetric five\-candle case; independent left and right arms generalise it\. The right arm cannot be known until it has closed, so the value is written on the bar that completes the pivot, `rightBars` bars after the pivot itself\. Each output value therefore describes the bar `rightBars` back, not the bar it is written at: a flag at output index `k` names input bar `BegIdx + k - rightBars`, whose price is `inHigh[...]` / `inLow[...]` at that index\. The display shift both outputs report, `-rightBars`, is that offset: a chart draws each flag that many bars to the left\. The two outputs are independent flags rather than one signed value, because an outside bar can be a swing high and a swing low at once\. |

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(double[],double[],int,int)'></a>

## TAMath\.Fractal\(double\[\], double\[\], int, int\) Method

Williams Fractal: a causal swing\-pivot detector\. A bar is a swing high when its high strictly exceeds the highs of the `leftBars` bars before it and the `rightBars` bars after it; a swing low is the mirror on the lows\. Bill Williams' original is the symmetric five\-candle case; independent left and right arms generalise it\. The right arm cannot be known until it has closed, so the value is written on the bar that completes the pivot, `rightBars` bars after the pivot itself\. Each output value therefore describes the bar `rightBars` back, not the bar it is written at: a flag at output index `k` names input bar `BegIdx + k - rightBars`, whose price is `inHigh[...]` / `inLow[...]` at that index\. The display shift both outputs report, `-rightBars`, is that offset: a chart draws each flag that many bars to the left\. The two outputs are independent flags rather than one signed value, because an outside bar can be a swing high and a swing low at once\.

```csharp
public static TechnicalAnalysis.Functions.FractalResult Fractal(double[] high, double[] low, int leftBars=2, int rightBars=2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(double[],double[],int,int).leftBars'></a>

`leftBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars before the pivot that it must strictly dominate \(default 2; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(double[],double[],int,int).rightBars'></a>

`rightBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars after the pivot that it must strictly dominate, and the delay before the verdict is reported \(default 2; range 1\.\.100000\)\.

#### Returns
[FractalResult](FractalResult.md 'TechnicalAnalysis\.Functions\.FractalResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int)'></a>

## TAMath\.Fractal\(int, int, double\[\], double\[\], int, int\) Method

Williams Fractal: a causal swing\-pivot detector\. A bar is a swing high when its high strictly exceeds the highs of the `leftBars` bars before it and the `rightBars` bars after it; a swing low is the mirror on the lows\. Bill Williams' original is the symmetric five\-candle case; independent left and right arms generalise it\. The right arm cannot be known until it has closed, so the value is written on the bar that completes the pivot, `rightBars` bars after the pivot itself\. Each output value therefore describes the bar `rightBars` back, not the bar it is written at: a flag at output index `k` names input bar `BegIdx + k - rightBars`, whose price is `inHigh[...]` / `inLow[...]` at that index\. The display shift both outputs report, `-rightBars`, is that offset: a chart draws each flag that many bars to the left\. The two outputs are independent flags rather than one signed value, because an outside bar can be a swing high and a swing low at once\.

```csharp
public static TechnicalAnalysis.Functions.FractalResult Fractal(int startIdx, int endIdx, double[] high, double[] low, int leftBars=2, int rightBars=2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int).leftBars'></a>

`leftBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars before the pivot that it must strictly dominate \(default 2; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int).rightBars'></a>

`rightBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars after the pivot that it must strictly dominate, and the delay before the verdict is reported \(default 2; range 1\.\.100000\)\.

#### Returns
[FractalResult](FractalResult.md 'TechnicalAnalysis\.Functions\.FractalResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int)'></a>

## TAMath\.Fractal\(int, int, float\[\], float\[\], int, int\) Method

Williams Fractal: a causal swing\-pivot detector\. A bar is a swing high when its high strictly exceeds the highs of the `leftBars` bars before it and the `rightBars` bars after it; a swing low is the mirror on the lows\. Bill Williams' original is the symmetric five\-candle case; independent left and right arms generalise it\. The right arm cannot be known until it has closed, so the value is written on the bar that completes the pivot, `rightBars` bars after the pivot itself\. Each output value therefore describes the bar `rightBars` back, not the bar it is written at: a flag at output index `k` names input bar `BegIdx + k - rightBars`, whose price is `inHigh[...]` / `inLow[...]` at that index\. The display shift both outputs report, `-rightBars`, is that offset: a chart draws each flag that many bars to the left\. The two outputs are independent flags rather than one signed value, because an outside bar can be a swing high and a swing low at once\.

```csharp
public static TechnicalAnalysis.Functions.FractalResult Fractal(int startIdx, int endIdx, float[] high, float[] low, int leftBars=2, int rightBars=2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int).leftBars'></a>

`leftBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars before the pivot that it must strictly dominate \(default 2; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Fractal(int,int,float[],float[],int,int).rightBars'></a>

`rightBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars after the pivot that it must strictly dominate, and the delay before the verdict is reported \(default 2; range 1\.\.100000\)\.

#### Returns
[FractalResult](FractalResult.md 'TechnicalAnalysis\.Functions\.FractalResult')  
The values, from the bar `BegIdx`\.