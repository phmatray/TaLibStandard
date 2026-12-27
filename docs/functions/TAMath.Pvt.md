#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Pvt Method

| Overloads | |
| :--- | :--- |
| [Pvt\(double\[\], double\[\]\)](TAMath.Pvt.md#TechnicalAnalysis.Functions.TAMath.Pvt(double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvt\(double\[\], double\[\]\)') | Price Volume Trend: a running cumulative total of each bar's volume weighted by that bar's fractional price change\. It is the On Balance Volume idea with partial credit — where OBV adds or subtracts a bar's whole volume on the sign of the move, PVT adds only the fraction of that volume proportional to the size of the move\. Read the slope and the divergences, not the level: the total's zero point is arbitrary, so only the shape of the curve carries information\. A rising PVT while price is flat says volume is accumulating on the up moves; a falling PVT while price rises is the classic bearish divergence\. |
| [Pvt\(int, int, double\[\], double\[\]\)](TAMath.Pvt.md#TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvt\(int, int, double\[\], double\[\]\)') | Price Volume Trend: a running cumulative total of each bar's volume weighted by that bar's fractional price change\. It is the On Balance Volume idea with partial credit — where OBV adds or subtracts a bar's whole volume on the sign of the move, PVT adds only the fraction of that volume proportional to the size of the move\. Read the slope and the divergences, not the level: the total's zero point is arbitrary, so only the shape of the curve carries information\. A rising PVT while price is flat says volume is accumulating on the up moves; a falling PVT while price rises is the classic bearish divergence\. |
| [Pvt\(int, int, float\[\], float\[\]\)](TAMath.Pvt.md#TechnicalAnalysis.Functions.TAMath.Pvt(int,int,float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Pvt\(int, int, float\[\], float\[\]\)') | Price Volume Trend: a running cumulative total of each bar's volume weighted by that bar's fractional price change\. It is the On Balance Volume idea with partial credit — where OBV adds or subtracts a bar's whole volume on the sign of the move, PVT adds only the fraction of that volume proportional to the size of the move\. Read the slope and the divergences, not the level: the total's zero point is arbitrary, so only the shape of the curve carries information\. A rising PVT while price is flat says volume is accumulating on the up moves; a falling PVT while price rises is the classic bearish divergence\. |

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(double[],double[])'></a>

## TAMath\.Pvt\(double\[\], double\[\]\) Method

Price Volume Trend: a running cumulative total of each bar's volume weighted by that bar's fractional price change\. It is the On Balance Volume idea with partial credit — where OBV adds or subtracts a bar's whole volume on the sign of the move, PVT adds only the fraction of that volume proportional to the size of the move\. Read the slope and the divergences, not the level: the total's zero point is arbitrary, so only the shape of the curve carries information\. A rising PVT while price is flat says volume is accumulating on the up moves; a falling PVT while price rises is the classic bearish divergence\.

```csharp
public static TechnicalAnalysis.Functions.PvtResult Pvt(double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[PvtResult](PvtResult.md 'TechnicalAnalysis\.Functions\.PvtResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[])'></a>

## TAMath\.Pvt\(int, int, double\[\], double\[\]\) Method

Price Volume Trend: a running cumulative total of each bar's volume weighted by that bar's fractional price change\. It is the On Balance Volume idea with partial credit — where OBV adds or subtracts a bar's whole volume on the sign of the move, PVT adds only the fraction of that volume proportional to the size of the move\. Read the slope and the divergences, not the level: the total's zero point is arbitrary, so only the shape of the curve carries information\. A rising PVT while price is flat says volume is accumulating on the up moves; a falling PVT while price rises is the classic bearish divergence\.

```csharp
public static TechnicalAnalysis.Functions.PvtResult Pvt(int startIdx, int endIdx, double[] close, double[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[PvtResult](PvtResult.md 'TechnicalAnalysis\.Functions\.PvtResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,float[],float[])'></a>

## TAMath\.Pvt\(int, int, float\[\], float\[\]\) Method

Price Volume Trend: a running cumulative total of each bar's volume weighted by that bar's fractional price change\. It is the On Balance Volume idea with partial credit — where OBV adds or subtracts a bar's whole volume on the sign of the move, PVT adds only the fraction of that volume proportional to the size of the move\. Read the slope and the divergences, not the level: the total's zero point is arbitrary, so only the shape of the curve carries information\. A rising PVT while price is flat says volume is accumulating on the up moves; a falling PVT while price rises is the classic bearish divergence\.

```csharp
public static TechnicalAnalysis.Functions.PvtResult Pvt(int startIdx, int endIdx, float[] close, float[] volume);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvt(int,int,float[],float[]).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

#### Returns
[PvtResult](PvtResult.md 'TechnicalAnalysis\.Functions\.PvtResult')  
The values, from the bar `BegIdx`\.