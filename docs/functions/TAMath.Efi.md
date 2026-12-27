#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Efi Method

| Overloads | |
| :--- | :--- |
| [Efi\(double\[\], double\[\], int\)](TAMath.Efi.md#TechnicalAnalysis.Functions.TAMath.Efi(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Efi\(double\[\], double\[\], int\)') | Alexander Elder's Force Index \(\<i\>Trading for a Living\</i\>, 1993\): volume\-weighted momentum\. Each bar's close\-to\-close move is weighted by that bar's volume, and the result is smoothed with an exponential moving average\. The sign is the direction of the move; the size combines how far price travelled with how much volume stood behind it\. Elder reads two settings — 2 for the short term, which he pairs with a 22\-period EMA of price to mark corrections against an established trend, and 13 for the intermediate term, the default here\. A divergence against price can be confirmed by a zero\-line cross\. Beyond Elder, much longer settings are also in use, 100 or so, for the longer\-term balance between buyers and sellers\. Nothing normalises the result, so it scales with the instrument's own volume: read its sign and its shape over time, not its level against another instrument\. |
| [Efi\(int, int, double\[\], double\[\], int\)](TAMath.Efi.md#TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Efi\(int, int, double\[\], double\[\], int\)') | Alexander Elder's Force Index \(\<i\>Trading for a Living\</i\>, 1993\): volume\-weighted momentum\. Each bar's close\-to\-close move is weighted by that bar's volume, and the result is smoothed with an exponential moving average\. The sign is the direction of the move; the size combines how far price travelled with how much volume stood behind it\. Elder reads two settings — 2 for the short term, which he pairs with a 22\-period EMA of price to mark corrections against an established trend, and 13 for the intermediate term, the default here\. A divergence against price can be confirmed by a zero\-line cross\. Beyond Elder, much longer settings are also in use, 100 or so, for the longer\-term balance between buyers and sellers\. Nothing normalises the result, so it scales with the instrument's own volume: read its sign and its shape over time, not its level against another instrument\. |
| [Efi\(int, int, float\[\], float\[\], int\)](TAMath.Efi.md#TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Efi\(int, int, float\[\], float\[\], int\)') | Alexander Elder's Force Index \(\<i\>Trading for a Living\</i\>, 1993\): volume\-weighted momentum\. Each bar's close\-to\-close move is weighted by that bar's volume, and the result is smoothed with an exponential moving average\. The sign is the direction of the move; the size combines how far price travelled with how much volume stood behind it\. Elder reads two settings — 2 for the short term, which he pairs with a 22\-period EMA of price to mark corrections against an established trend, and 13 for the intermediate term, the default here\. A divergence against price can be confirmed by a zero\-line cross\. Beyond Elder, much longer settings are also in use, 100 or so, for the longer\-term balance between buyers and sellers\. Nothing normalises the result, so it scales with the instrument's own volume: read its sign and its shape over time, not its level against another instrument\. |

<a name='TechnicalAnalysis.Functions.TAMath.Efi(double[],double[],int)'></a>

## TAMath\.Efi\(double\[\], double\[\], int\) Method

Alexander Elder's Force Index \(\<i\>Trading for a Living\</i\>, 1993\): volume\-weighted momentum\. Each bar's close\-to\-close move is weighted by that bar's volume, and the result is smoothed with an exponential moving average\. The sign is the direction of the move; the size combines how far price travelled with how much volume stood behind it\. Elder reads two settings — 2 for the short term, which he pairs with a 22\-period EMA of price to mark corrections against an established trend, and 13 for the intermediate term, the default here\. A divergence against price can be confirmed by a zero\-line cross\. Beyond Elder, much longer settings are also in use, 100 or so, for the longer\-term balance between buyers and sellers\. Nothing normalises the result, so it scales with the instrument's own volume: read its sign and its shape over time, not its level against another instrument\.

```csharp
public static TechnicalAnalysis.Functions.EfiResult Efi(double[] close, double[] volume, int timePeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Efi(double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(double[],double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

EMA period applied to the force series \(default 13; range 1\.\.100000\)\.

#### Returns
[EfiResult](EfiResult.md 'TechnicalAnalysis\.Functions\.EfiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int)'></a>

## TAMath\.Efi\(int, int, double\[\], double\[\], int\) Method

Alexander Elder's Force Index \(\<i\>Trading for a Living\</i\>, 1993\): volume\-weighted momentum\. Each bar's close\-to\-close move is weighted by that bar's volume, and the result is smoothed with an exponential moving average\. The sign is the direction of the move; the size combines how far price travelled with how much volume stood behind it\. Elder reads two settings — 2 for the short term, which he pairs with a 22\-period EMA of price to mark corrections against an established trend, and 13 for the intermediate term, the default here\. A divergence against price can be confirmed by a zero\-line cross\. Beyond Elder, much longer settings are also in use, 100 or so, for the longer\-term balance between buyers and sellers\. Nothing normalises the result, so it scales with the instrument's own volume: read its sign and its shape over time, not its level against another instrument\.

```csharp
public static TechnicalAnalysis.Functions.EfiResult Efi(int startIdx, int endIdx, double[] close, double[] volume, int timePeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

EMA period applied to the force series \(default 13; range 1\.\.100000\)\.

#### Returns
[EfiResult](EfiResult.md 'TechnicalAnalysis\.Functions\.EfiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int)'></a>

## TAMath\.Efi\(int, int, float\[\], float\[\], int\) Method

Alexander Elder's Force Index \(\<i\>Trading for a Living\</i\>, 1993\): volume\-weighted momentum\. Each bar's close\-to\-close move is weighted by that bar's volume, and the result is smoothed with an exponential moving average\. The sign is the direction of the move; the size combines how far price travelled with how much volume stood behind it\. Elder reads two settings — 2 for the short term, which he pairs with a 22\-period EMA of price to mark corrections against an established trend, and 13 for the intermediate term, the default here\. A divergence against price can be confirmed by a zero\-line cross\. Beyond Elder, much longer settings are also in use, 100 or so, for the longer\-term balance between buyers and sellers\. Nothing normalises the result, so it scales with the instrument's own volume: read its sign and its shape over time, not its level against another instrument\.

```csharp
public static TechnicalAnalysis.Functions.EfiResult Efi(int startIdx, int endIdx, float[] close, float[] volume, int timePeriod=13);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Efi(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

EMA period applied to the force series \(default 13; range 1\.\.100000\)\.

#### Returns
[EfiResult](EfiResult.md 'TechnicalAnalysis\.Functions\.EfiResult')  
The values, from the bar `BegIdx`\.