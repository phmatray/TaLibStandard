#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ibs Method

| Overloads | |
| :--- | :--- |
| [Ibs\(double\[\], double\[\], double\[\]\)](TAMath.Ibs.md#TechnicalAnalysis.Functions.TAMath.Ibs(double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ibs\(double\[\], double\[\], double\[\]\)') | Internal Bar Strength: where the close sits inside its own bar's range\. It is 0 when the bar closes at its low, 1 at its high and 0\.5 at the midpoint, and it reads one bar only, with no window and no state\. It is the closing half of a stochastic oscillator taken over a single bar, which is how the paper that named the effect describes it\. Low readings say the session ended on weakness, high readings on strength, and the published use is mean reversion on the next bar rather than trend confirmation\. |
| [Ibs\(int, int, double\[\], double\[\], double\[\]\)](TAMath.Ibs.md#TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ibs\(int, int, double\[\], double\[\], double\[\]\)') | Internal Bar Strength: where the close sits inside its own bar's range\. It is 0 when the bar closes at its low, 1 at its high and 0\.5 at the midpoint, and it reads one bar only, with no window and no state\. It is the closing half of a stochastic oscillator taken over a single bar, which is how the paper that named the effect describes it\. Low readings say the session ended on weakness, high readings on strength, and the published use is mean reversion on the next bar rather than trend confirmation\. |
| [Ibs\(int, int, float\[\], float\[\], float\[\]\)](TAMath.Ibs.md#TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Ibs\(int, int, float\[\], float\[\], float\[\]\)') | Internal Bar Strength: where the close sits inside its own bar's range\. It is 0 when the bar closes at its low, 1 at its high and 0\.5 at the midpoint, and it reads one bar only, with no window and no state\. It is the closing half of a stochastic oscillator taken over a single bar, which is how the paper that named the effect describes it\. Low readings say the session ended on weakness, high readings on strength, and the published use is mean reversion on the next bar rather than trend confirmation\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(double[],double[],double[])'></a>

## TAMath\.Ibs\(double\[\], double\[\], double\[\]\) Method

Internal Bar Strength: where the close sits inside its own bar's range\. It is 0 when the bar closes at its low, 1 at its high and 0\.5 at the midpoint, and it reads one bar only, with no window and no state\. It is the closing half of a stochastic oscillator taken over a single bar, which is how the paper that named the effect describes it\. Low readings say the session ended on weakness, high readings on strength, and the published use is mean reversion on the next bar rather than trend confirmation\.

```csharp
public static TechnicalAnalysis.Functions.IbsResult Ibs(double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[IbsResult](IbsResult.md 'TechnicalAnalysis\.Functions\.IbsResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[])'></a>

## TAMath\.Ibs\(int, int, double\[\], double\[\], double\[\]\) Method

Internal Bar Strength: where the close sits inside its own bar's range\. It is 0 when the bar closes at its low, 1 at its high and 0\.5 at the midpoint, and it reads one bar only, with no window and no state\. It is the closing half of a stochastic oscillator taken over a single bar, which is how the paper that named the effect describes it\. Low readings say the session ended on weakness, high readings on strength, and the published use is mean reversion on the next bar rather than trend confirmation\.

```csharp
public static TechnicalAnalysis.Functions.IbsResult Ibs(int startIdx, int endIdx, double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[IbsResult](IbsResult.md 'TechnicalAnalysis\.Functions\.IbsResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[])'></a>

## TAMath\.Ibs\(int, int, float\[\], float\[\], float\[\]\) Method

Internal Bar Strength: where the close sits inside its own bar's range\. It is 0 when the bar closes at its low, 1 at its high and 0\.5 at the midpoint, and it reads one bar only, with no window and no state\. It is the closing half of a stochastic oscillator taken over a single bar, which is how the paper that named the effect describes it\. Low readings say the session ended on weakness, high readings on strength, and the published use is mean reversion on the next bar rather than trend confirmation\.

```csharp
public static TechnicalAnalysis.Functions.IbsResult Ibs(int startIdx, int endIdx, float[] high, float[] low, float[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[]).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[]).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ibs(int,int,float[],float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[IbsResult](IbsResult.md 'TechnicalAnalysis\.Functions\.IbsResult')  
The values, from the bar `BegIdx`\.