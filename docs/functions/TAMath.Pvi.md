#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Pvi Method

| Overloads | |
| :--- | :--- |
| [Pvi\(double\[\], double\[\]\)](TAMath.Pvi.md#TechnicalAnalysis.Functions.TAMath.Pvi(double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvi\(double\[\], double\[\]\)') | Positive Volume Index: a running cumulative index that changes only on days when volume rises versus the prior day, compounding that day's percentage price change\. The premise is that active, high\-volume days reflect the actions of the less\-informed "crowd", so PVI is read as a proxy for that cohort's positioning\. |
| [Pvi\(int, int, double\[\], double\[\]\)](TAMath.Pvi.md#TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvi\(int, int, double\[\], double\[\]\)') | Positive Volume Index: a running cumulative index that changes only on days when volume rises versus the prior day, compounding that day's percentage price change\. The premise is that active, high\-volume days reflect the actions of the less\-informed "crowd", so PVI is read as a proxy for that cohort's positioning\. |
| [Pvi\(int, int, float\[\], float\[\]\)](TAMath.Pvi.md#TechnicalAnalysis.Functions.TAMath.Pvi(int,int,float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvi\(int, int, float\[\], float\[\]\)') | Positive Volume Index: a running cumulative index that changes only on days when volume rises versus the prior day, compounding that day's percentage price change\. The premise is that active, high\-volume days reflect the actions of the less\-informed "crowd", so PVI is read as a proxy for that cohort's positioning\. |

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(double[],double[])'></a>

## TAMath\.Pvi\(double\[\], double\[\]\) Method

Positive Volume Index: a running cumulative index that changes only on days when volume rises versus the prior day, compounding that day's percentage price change\. The premise is that active, high\-volume days reflect the actions of the less\-informed "crowd", so PVI is read as a proxy for that cohort's positioning\.

```csharp
public static TechnicalAnalysis.Functions.PviResult Pvi(double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[PviResult](PviResult.md 'TechnicalAnalysis\.Functions\.PviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[])'></a>

## TAMath\.Pvi\(int, int, double\[\], double\[\]\) Method

Positive Volume Index: a running cumulative index that changes only on days when volume rises versus the prior day, compounding that day's percentage price change\. The premise is that active, high\-volume days reflect the actions of the less\-informed "crowd", so PVI is read as a proxy for that cohort's positioning\.

```csharp
public static TechnicalAnalysis.Functions.PviResult Pvi(int startIdx, int endIdx, double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[PviResult](PviResult.md 'TechnicalAnalysis\.Functions\.PviResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,float[],float[])'></a>

## TAMath\.Pvi\(int, int, float\[\], float\[\]\) Method

Positive Volume Index: a running cumulative index that changes only on days when volume rises versus the prior day, compounding that day's percentage price change\. The premise is that active, high\-volume days reflect the actions of the less\-informed "crowd", so PVI is read as a proxy for that cohort's positioning\.

```csharp
public static TechnicalAnalysis.Functions.PviResult Pvi(int startIdx, int endIdx, float[] close, float[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvi(int,int,float[],float[]).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[PviResult](PviResult.md 'TechnicalAnalysis\.Functions\.PviResult')  
The values, from the bar `BegIdx`\.