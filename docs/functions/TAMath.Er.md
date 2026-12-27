#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Er Method

| Overloads | |
| :--- | :--- |
| [Er\(double\[\], int\)](TAMath.Er.md#TechnicalAnalysis.Functions.TAMath.Er(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Er\(double\[\], int\)') | Kaufman Efficiency Ratio \(also searched as "KER"\): Perry Kaufman's noise measure from \<i\>Smarter Trading\</i\> \(1995\) — the net directional movement over the period divided by the total path travelled to get there\. 1\.0 is a perfectly efficient \(straight\-line\) move; values near 0 are churn\. This is exactly the efficiency ratio [KAMA](https://ta-lib.org/functions/kama 'https://ta\-lib\.org/functions/kama') computes internally to set its adaptive smoothing constant, exposed standalone and kept bit\-identical to it\. |
| [Er\(int, int, double\[\], int\)](TAMath.Er.md#TechnicalAnalysis.Functions.TAMath.Er(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Er\(int, int, double\[\], int\)') | Kaufman Efficiency Ratio \(also searched as "KER"\): Perry Kaufman's noise measure from \<i\>Smarter Trading\</i\> \(1995\) — the net directional movement over the period divided by the total path travelled to get there\. 1\.0 is a perfectly efficient \(straight\-line\) move; values near 0 are churn\. This is exactly the efficiency ratio [KAMA](https://ta-lib.org/functions/kama 'https://ta\-lib\.org/functions/kama') computes internally to set its adaptive smoothing constant, exposed standalone and kept bit\-identical to it\. |
| [Er\(int, int, float\[\], int\)](TAMath.Er.md#TechnicalAnalysis.Functions.TAMath.Er(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Er\(int, int, float\[\], int\)') | Kaufman Efficiency Ratio \(also searched as "KER"\): Perry Kaufman's noise measure from \<i\>Smarter Trading\</i\> \(1995\) — the net directional movement over the period divided by the total path travelled to get there\. 1\.0 is a perfectly efficient \(straight\-line\) move; values near 0 are churn\. This is exactly the efficiency ratio [KAMA](https://ta-lib.org/functions/kama 'https://ta\-lib\.org/functions/kama') computes internally to set its adaptive smoothing constant, exposed standalone and kept bit\-identical to it\. |

<a name='TechnicalAnalysis.Functions.TAMath.Er(double[],int)'></a>

## TAMath\.Er\(double\[\], int\) Method

Kaufman Efficiency Ratio \(also searched as "KER"\): Perry Kaufman's noise measure from \<i\>Smarter Trading\</i\> \(1995\) — the net directional movement over the period divided by the total path travelled to get there\. 1\.0 is a perfectly efficient \(straight\-line\) move; values near 0 are churn\. This is exactly the efficiency ratio [KAMA](https://ta-lib.org/functions/kama 'https://ta\-lib\.org/functions/kama') computes internally to set its adaptive smoothing constant, exposed standalone and kept bit\-identical to it\.

```csharp
public static TechnicalAnalysis.Functions.ErResult Er(double[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Er(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series \(canonically close\)

<a name='TechnicalAnalysis.Functions.TAMath.Er(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar changes in the path sum \(`KAMA`'s `timePeriod` is the same window, under its own default\) \(default 10; range 2\.\.100000\)\.

#### Returns
[ErResult](ErResult.md 'TechnicalAnalysis\.Functions\.ErResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,double[],int)'></a>

## TAMath\.Er\(int, int, double\[\], int\) Method

Kaufman Efficiency Ratio \(also searched as "KER"\): Perry Kaufman's noise measure from \<i\>Smarter Trading\</i\> \(1995\) — the net directional movement over the period divided by the total path travelled to get there\. 1\.0 is a perfectly efficient \(straight\-line\) move; values near 0 are churn\. This is exactly the efficiency ratio [KAMA](https://ta-lib.org/functions/kama 'https://ta\-lib\.org/functions/kama') computes internally to set its adaptive smoothing constant, exposed standalone and kept bit\-identical to it\.

```csharp
public static TechnicalAnalysis.Functions.ErResult Er(int startIdx, int endIdx, double[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series \(canonically close\)

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar changes in the path sum \(`KAMA`'s `timePeriod` is the same window, under its own default\) \(default 10; range 2\.\.100000\)\.

#### Returns
[ErResult](ErResult.md 'TechnicalAnalysis\.Functions\.ErResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,float[],int)'></a>

## TAMath\.Er\(int, int, float\[\], int\) Method

Kaufman Efficiency Ratio \(also searched as "KER"\): Perry Kaufman's noise measure from \<i\>Smarter Trading\</i\> \(1995\) — the net directional movement over the period divided by the total path travelled to get there\. 1\.0 is a perfectly efficient \(straight\-line\) move; values near 0 are churn\. This is exactly the efficiency ratio [KAMA](https://ta-lib.org/functions/kama 'https://ta\-lib\.org/functions/kama') computes internally to set its adaptive smoothing constant, exposed standalone and kept bit\-identical to it\.

```csharp
public static TechnicalAnalysis.Functions.ErResult Er(int startIdx, int endIdx, float[] real, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series \(canonically close\)

<a name='TechnicalAnalysis.Functions.TAMath.Er(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar changes in the path sum \(`KAMA`'s `timePeriod` is the same window, under its own default\) \(default 10; range 2\.\.100000\)\.

#### Returns
[ErResult](ErResult.md 'TechnicalAnalysis\.Functions\.ErResult')  
The values, from the bar `BegIdx`\.