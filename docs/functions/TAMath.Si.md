#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Si Method

| Overloads | |
| :--- | :--- |
| [Si\(double\[\], double\[\], double\[\], double\[\], double\)](TAMath.Si.md#TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Si\(double\[\], double\[\], double\[\], double\[\], double\)') | Wilder's Swing Index: one number rating each bar against the bar before it, from both bars' open and close and the current bar's high and low, signed by the direction of the swing\. A strong close above the prior close on a wide range reads high and positive, a strong down swing reads high and negative\. It is scaled against the limit move, the largest one\-bar move the market allows, and stays between \-100 and \+100 while every move is within that limit\. J\. Welles Wilder Jr\. introduced it in 1978 and trades its running total, ASI\. |
| [Si\(int, int, double\[\], double\[\], double\[\], double\[\], double\)](TAMath.Si.md#TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Si\(int, int, double\[\], double\[\], double\[\], double\[\], double\)') | Wilder's Swing Index: one number rating each bar against the bar before it, from both bars' open and close and the current bar's high and low, signed by the direction of the swing\. A strong close above the prior close on a wide range reads high and positive, a strong down swing reads high and negative\. It is scaled against the limit move, the largest one\-bar move the market allows, and stays between \-100 and \+100 while every move is within that limit\. J\. Welles Wilder Jr\. introduced it in 1978 and trades its running total, ASI\. |
| [Si\(int, int, float\[\], float\[\], float\[\], float\[\], double\)](TAMath.Si.md#TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double) 'TechnicalAnalysis\.Functions\.TAMath\.Si\(int, int, float\[\], float\[\], float\[\], float\[\], double\)') | Wilder's Swing Index: one number rating each bar against the bar before it, from both bars' open and close and the current bar's high and low, signed by the direction of the swing\. A strong close above the prior close on a wide range reads high and positive, a strong down swing reads high and negative\. It is scaled against the limit move, the largest one\-bar move the market allows, and stays between \-100 and \+100 while every move is within that limit\. J\. Welles Wilder Jr\. introduced it in 1978 and trades its running total, ASI\. |

<a name='TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double)'></a>

## TAMath\.Si\(double\[\], double\[\], double\[\], double\[\], double\) Method

Wilder's Swing Index: one number rating each bar against the bar before it, from both bars' open and close and the current bar's high and low, signed by the direction of the swing\. A strong close above the prior close on a wide range reads high and positive, a strong down swing reads high and negative\. It is scaled against the limit move, the largest one\-bar move the market allows, and stays between \-100 and \+100 while every move is within that limit\. J\. Welles Wilder Jr\. introduced it in 1978 and trades its running total, ASI\.

```csharp
public static TechnicalAnalysis.Functions.SiResult Si(double[] open, double[] high, double[] low, double[] close, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(double[],double[],double[],double[],double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[SiResult](SiResult.md 'TechnicalAnalysis\.Functions\.SiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double)'></a>

## TAMath\.Si\(int, int, double\[\], double\[\], double\[\], double\[\], double\) Method

Wilder's Swing Index: one number rating each bar against the bar before it, from both bars' open and close and the current bar's high and low, signed by the direction of the swing\. A strong close above the prior close on a wide range reads high and positive, a strong down swing reads high and negative\. It is scaled against the limit move, the largest one\-bar move the market allows, and stays between \-100 and \+100 while every move is within that limit\. J\. Welles Wilder Jr\. introduced it in 1978 and trades its running total, ASI\.

```csharp
public static TechnicalAnalysis.Functions.SiResult Si(int startIdx, int endIdx, double[] open, double[] high, double[] low, double[] close, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,double[],double[],double[],double[],double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[SiResult](SiResult.md 'TechnicalAnalysis\.Functions\.SiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double)'></a>

## TAMath\.Si\(int, int, float\[\], float\[\], float\[\], float\[\], double\) Method

Wilder's Swing Index: one number rating each bar against the bar before it, from both bars' open and close and the current bar's high and low, signed by the direction of the swing\. A strong close above the prior close on a wide range reads high and positive, a strong down swing reads high and negative\. It is scaled against the limit move, the largest one\-bar move the market allows, and stays between \-100 and \+100 while every move is within that limit\. J\. Welles Wilder Jr\. introduced it in 1978 and trades its running total, ASI\.

```csharp
public static TechnicalAnalysis.Functions.SiResult Si(int startIdx, int endIdx, float[] open, float[] high, float[] low, float[] close, double limitMove=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).open'></a>

`open` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Si(int,int,float[],float[],float[],float[],double).limitMove'></a>

`limitMove` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Limit move, the largest one\-bar price move the index is scaled against, in price units \(default 3; minimum 0\.00000001\)\.

#### Returns
[SiResult](SiResult.md 'TechnicalAnalysis\.Functions\.SiResult')  
The values, from the bar `BegIdx`\.