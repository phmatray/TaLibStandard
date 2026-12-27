#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Nvi Method

| Overloads | |
| :--- | :--- |
| [Nvi\(double\[\], double\[\]\)](TAMath.Nvi.md#TechnicalAnalysis.Functions.TAMath.Nvi(double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Nvi\(double\[\], double\[\]\)') | Negative Volume Index: a running cumulative index that changes only on days when volume falls versus the prior day, compounding that day's percentage price change\. The premise is that quiet, low\-volume days reflect the actions of well\-informed "smart money", so NVI is read as a proxy for that cohort's positioning\. |
| [Nvi\(int, int, double\[\], double\[\]\)](TAMath.Nvi.md#TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Nvi\(int, int, double\[\], double\[\]\)') | Negative Volume Index: a running cumulative index that changes only on days when volume falls versus the prior day, compounding that day's percentage price change\. The premise is that quiet, low\-volume days reflect the actions of well\-informed "smart money", so NVI is read as a proxy for that cohort's positioning\. |
| [Nvi\(int, int, float\[\], float\[\]\)](TAMath.Nvi.md#TechnicalAnalysis.Functions.TAMath.Nvi(int,int,float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Nvi\(int, int, float\[\], float\[\]\)') | Negative Volume Index: a running cumulative index that changes only on days when volume falls versus the prior day, compounding that day's percentage price change\. The premise is that quiet, low\-volume days reflect the actions of well\-informed "smart money", so NVI is read as a proxy for that cohort's positioning\. |

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(double[],double[])'></a>

## TAMath\.Nvi\(double\[\], double\[\]\) Method

Negative Volume Index: a running cumulative index that changes only on days when volume falls versus the prior day, compounding that day's percentage price change\. The premise is that quiet, low\-volume days reflect the actions of well\-informed "smart money", so NVI is read as a proxy for that cohort's positioning\.

```csharp
public static TechnicalAnalysis.Functions.NviResult Nvi(double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[NviResult](NviResult.md 'TechnicalAnalysis\.Functions\.NviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[])'></a>

## TAMath\.Nvi\(int, int, double\[\], double\[\]\) Method

Negative Volume Index: a running cumulative index that changes only on days when volume falls versus the prior day, compounding that day's percentage price change\. The premise is that quiet, low\-volume days reflect the actions of well\-informed "smart money", so NVI is read as a proxy for that cohort's positioning\.

```csharp
public static TechnicalAnalysis.Functions.NviResult Nvi(int startIdx, int endIdx, double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[NviResult](NviResult.md 'TechnicalAnalysis\.Functions\.NviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,float[],float[])'></a>

## TAMath\.Nvi\(int, int, float\[\], float\[\]\) Method

Negative Volume Index: a running cumulative index that changes only on days when volume falls versus the prior day, compounding that day's percentage price change\. The premise is that quiet, low\-volume days reflect the actions of well\-informed "smart money", so NVI is read as a proxy for that cohort's positioning\.

```csharp
public static TechnicalAnalysis.Functions.NviResult Nvi(int startIdx, int endIdx, float[] close, float[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Nvi(int,int,float[],float[]).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[NviResult](NviResult.md 'TechnicalAnalysis\.Functions\.NviResult')  
The values, from the bar `BegIdx`\.