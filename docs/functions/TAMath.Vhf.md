#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Vhf Method

| Overloads | |
| :--- | :--- |
| [Vhf\(double\[\], int\)](TAMath.Vhf.md#TechnicalAnalysis.Functions.TAMath.Vhf(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vhf\(double\[\], int\)') | Vertical Horizontal Filter: Adam White's trend\-versus\-range filter, the range a window covered divided by the path it actually travelled\. Bounded in \[0,1\]\. Values near 1 mean the market covered most of its path in one direction \(trending\); values near 0 mean it retraced repeatedly and went nowhere \(choppy\)\. Like ADX it measures trend \<i\>strength\</i\>, not direction, but it uses no smoothing and carries no recursion\. A common use is regime selection: run trend\-following logic while VHF is high, oscillator logic while it is low\. |
| [Vhf\(int, int, double\[\], int\)](TAMath.Vhf.md#TechnicalAnalysis.Functions.TAMath.Vhf(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vhf\(int, int, double\[\], int\)') | Vertical Horizontal Filter: Adam White's trend\-versus\-range filter, the range a window covered divided by the path it actually travelled\. Bounded in \[0,1\]\. Values near 1 mean the market covered most of its path in one direction \(trending\); values near 0 mean it retraced repeatedly and went nowhere \(choppy\)\. Like ADX it measures trend \<i\>strength\</i\>, not direction, but it uses no smoothing and carries no recursion\. A common use is regime selection: run trend\-following logic while VHF is high, oscillator logic while it is low\. |
| [Vhf\(int, int, float\[\], int\)](TAMath.Vhf.md#TechnicalAnalysis.Functions.TAMath.Vhf(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vhf\(int, int, float\[\], int\)') | Vertical Horizontal Filter: Adam White's trend\-versus\-range filter, the range a window covered divided by the path it actually travelled\. Bounded in \[0,1\]\. Values near 1 mean the market covered most of its path in one direction \(trending\); values near 0 mean it retraced repeatedly and went nowhere \(choppy\)\. Like ADX it measures trend \<i\>strength\</i\>, not direction, but it uses no smoothing and carries no recursion\. A common use is regime selection: run trend\-following logic while VHF is high, oscillator logic while it is low\. |

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(double[],int)'></a>

## TAMath\.Vhf\(double\[\], int\) Method

Vertical Horizontal Filter: Adam White's trend\-versus\-range filter, the range a window covered divided by the path it actually travelled\. Bounded in \[0,1\]\. Values near 1 mean the market covered most of its path in one direction \(trending\); values near 0 mean it retraced repeatedly and went nowhere \(choppy\)\. Like ADX it measures trend \<i\>strength\</i\>, not direction, but it uses no smoothing and carries no recursion\. A common use is regime selection: run trend\-following logic while VHF is high, oscillator logic while it is low\.

```csharp
public static TechnicalAnalysis.Functions.VhfResult Vhf(double[] real, int timePeriod=28);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing closes spanned by the range \(default 28; range 2\.\.100000\)\.

#### Returns
[VhfResult](VhfResult.md 'TechnicalAnalysis\.Functions\.VhfResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,double[],int)'></a>

## TAMath\.Vhf\(int, int, double\[\], int\) Method

Vertical Horizontal Filter: Adam White's trend\-versus\-range filter, the range a window covered divided by the path it actually travelled\. Bounded in \[0,1\]\. Values near 1 mean the market covered most of its path in one direction \(trending\); values near 0 mean it retraced repeatedly and went nowhere \(choppy\)\. Like ADX it measures trend \<i\>strength\</i\>, not direction, but it uses no smoothing and carries no recursion\. A common use is regime selection: run trend\-following logic while VHF is high, oscillator logic while it is low\.

```csharp
public static TechnicalAnalysis.Functions.VhfResult Vhf(int startIdx, int endIdx, double[] real, int timePeriod=28);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing closes spanned by the range \(default 28; range 2\.\.100000\)\.

#### Returns
[VhfResult](VhfResult.md 'TechnicalAnalysis\.Functions\.VhfResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,float[],int)'></a>

## TAMath\.Vhf\(int, int, float\[\], int\) Method

Vertical Horizontal Filter: Adam White's trend\-versus\-range filter, the range a window covered divided by the path it actually travelled\. Bounded in \[0,1\]\. Values near 1 mean the market covered most of its path in one direction \(trending\); values near 0 mean it retraced repeatedly and went nowhere \(choppy\)\. Like ADX it measures trend \<i\>strength\</i\>, not direction, but it uses no smoothing and carries no recursion\. A common use is regime selection: run trend\-following logic while VHF is high, oscillator logic while it is low\.

```csharp
public static TechnicalAnalysis.Functions.VhfResult Vhf(int startIdx, int endIdx, float[] real, int timePeriod=28);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series, canonically the close\.

<a name='TechnicalAnalysis.Functions.TAMath.Vhf(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing closes spanned by the range \(default 28; range 2\.\.100000\)\.

#### Returns
[VhfResult](VhfResult.md 'TechnicalAnalysis\.Functions\.VhfResult')  
The values, from the bar `BegIdx`\.