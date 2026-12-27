#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Eri Method

| Overloads | |
| :--- | :--- |
| [Eri\(double\[\], double\[\], double\[\], int\)](TAMath.Eri.md#TechnicalAnalysis.Functions.TAMath.Eri(double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Eri\(double\[\], double\[\], double\[\], int\)') | Elder Ray Index: Alexander Elder's Bull Power / Bear Power pair from \<i\>Trading for a Living\</i\> \(1993\) — how far the bar's high and low sit from an EMA of the close\. Bulls strong enough to push the high above the average read as positive Bull Power; bears dragging the low below it read as negative Bear Power\. |
| [Eri\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.Eri.md#TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Eri\(int, int, double\[\], double\[\], double\[\], int\)') | Elder Ray Index: Alexander Elder's Bull Power / Bear Power pair from \<i\>Trading for a Living\</i\> \(1993\) — how far the bar's high and low sit from an EMA of the close\. Bulls strong enough to push the high above the average read as positive Bull Power; bears dragging the low below it read as negative Bear Power\. |
| [Eri\(int, int, float\[\], float\[\], float\[\], int\)](TAMath.Eri.md#TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Eri\(int, int, float\[\], float\[\], float\[\], int\)') | Elder Ray Index: Alexander Elder's Bull Power / Bear Power pair from \<i\>Trading for a Living\</i\> \(1993\) — how far the bar's high and low sit from an EMA of the close\. Bulls strong enough to push the high above the average read as positive Bull Power; bears dragging the low below it read as negative Bear Power\. |

<a name='TechnicalAnalysis.Functions.TAMath.Eri(double[],double[],double[],int)'></a>

## TAMath\.Eri\(double\[\], double\[\], double\[\], int\) Method

Elder Ray Index: Alexander Elder's Bull Power / Bear Power pair from \<i\>Trading for a Living\</i\> \(1993\) — how far the bar's high and low sit from an EMA of the close\. Bulls strong enough to push the high above the average read as positive Bull Power; bears dragging the low below it read as negative Bear Power\.

```csharp
public static TechnicalAnalysis.Functions.EriResult Eri(double[] high, double[] low, double[] close, int timePeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Eri(double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the EMA of close \(default 13; range 1\.\.100000\)\.

#### Returns
[EriResult](EriResult.md 'TechnicalAnalysis\.Functions\.EriResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int)'></a>

## TAMath\.Eri\(int, int, double\[\], double\[\], double\[\], int\) Method

Elder Ray Index: Alexander Elder's Bull Power / Bear Power pair from \<i\>Trading for a Living\</i\> \(1993\) — how far the bar's high and low sit from an EMA of the close\. Bulls strong enough to push the high above the average read as positive Bull Power; bears dragging the low below it read as negative Bear Power\.

```csharp
public static TechnicalAnalysis.Functions.EriResult Eri(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the EMA of close \(default 13; range 1\.\.100000\)\.

#### Returns
[EriResult](EriResult.md 'TechnicalAnalysis\.Functions\.EriResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int)'></a>

## TAMath\.Eri\(int, int, float\[\], float\[\], float\[\], int\) Method

Elder Ray Index: Alexander Elder's Bull Power / Bear Power pair from \<i\>Trading for a Living\</i\> \(1993\) — how far the bar's high and low sit from an EMA of the close\. Bulls strong enough to push the high above the average read as positive Bull Power; bears dragging the low below it read as negative Bear Power\.

```csharp
public static TechnicalAnalysis.Functions.EriResult Eri(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Eri(int,int,float[],float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the EMA of close \(default 13; range 1\.\.100000\)\.

#### Returns
[EriResult](EriResult.md 'TechnicalAnalysis\.Functions\.EriResult')  
The values, from the bar `BegIdx`\.