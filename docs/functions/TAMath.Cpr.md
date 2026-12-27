#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cpr Method

| Overloads | |
| :--- | :--- |
| [Cpr\(double\[\], double\[\], double\[\]\)](TAMath.Cpr.md#TechnicalAnalysis.Functions.TAMath.Cpr(double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Cpr\(double\[\], double\[\], double\[\]\)') | Central Pivot Range: a central pivot and two lines straddling it, computed from the previous bar's high, low and close and held for the current bar\. The distance between the outer lines is the reading: an unusually narrow range tends to precede a trending bar, an unusually wide one a rangebound bar\. |
| [Cpr\(int, int, double\[\], double\[\], double\[\]\)](TAMath.Cpr.md#TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Cpr\(int, int, double\[\], double\[\], double\[\]\)') | Central Pivot Range: a central pivot and two lines straddling it, computed from the previous bar's high, low and close and held for the current bar\. The distance between the outer lines is the reading: an unusually narrow range tends to precede a trending bar, an unusually wide one a rangebound bar\. |
| [Cpr\(int, int, float\[\], float\[\], float\[\]\)](TAMath.Cpr.md#TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Cpr\(int, int, float\[\], float\[\], float\[\]\)') | Central Pivot Range: a central pivot and two lines straddling it, computed from the previous bar's high, low and close and held for the current bar\. The distance between the outer lines is the reading: an unusually narrow range tends to precede a trending bar, an unusually wide one a rangebound bar\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(double[],double[],double[])'></a>

## TAMath\.Cpr\(double\[\], double\[\], double\[\]\) Method

Central Pivot Range: a central pivot and two lines straddling it, computed from the previous bar's high, low and close and held for the current bar\. The distance between the outer lines is the reading: an unusually narrow range tends to precede a trending bar, an unusually wide one a rangebound bar\.

```csharp
public static TechnicalAnalysis.Functions.CprResult Cpr(double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[CprResult](CprResult.md 'TechnicalAnalysis\.Functions\.CprResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[])'></a>

## TAMath\.Cpr\(int, int, double\[\], double\[\], double\[\]\) Method

Central Pivot Range: a central pivot and two lines straddling it, computed from the previous bar's high, low and close and held for the current bar\. The distance between the outer lines is the reading: an unusually narrow range tends to precede a trending bar, an unusually wide one a rangebound bar\.

```csharp
public static TechnicalAnalysis.Functions.CprResult Cpr(int startIdx, int endIdx, double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[CprResult](CprResult.md 'TechnicalAnalysis\.Functions\.CprResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[])'></a>

## TAMath\.Cpr\(int, int, float\[\], float\[\], float\[\]\) Method

Central Pivot Range: a central pivot and two lines straddling it, computed from the previous bar's high, low and close and held for the current bar\. The distance between the outer lines is the reading: an unusually narrow range tends to precede a trending bar, an unusually wide one a rangebound bar\.

```csharp
public static TechnicalAnalysis.Functions.CprResult Cpr(int startIdx, int endIdx, float[] high, float[] low, float[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[]).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[]).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Cpr(int,int,float[],float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[CprResult](CprResult.md 'TechnicalAnalysis\.Functions\.CprResult')  
The values, from the bar `BegIdx`\.