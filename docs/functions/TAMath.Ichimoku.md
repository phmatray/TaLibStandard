#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ichimoku Method

| Overloads | |
| :--- | :--- |
| [Ichimoku\(double\[\], double\[\], int, int, int\)](TAMath.Ichimoku.md#TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ichimoku\(double\[\], double\[\], int, int, int\)') | Ichimoku Kinko Hyo, "one glance equilibrium chart": four lines built from highs and lows alone\. Goichi Hosoda's reading is that a market's balance is visible without any smoothing — each line is the midpoint of a window, the mean of its highest high and its lowest low, so it marks the level at which that stretch of trading was evenly divided\. The conversion line turns fastest, the base line is the reference, and the two leading spans are drawn ahead of price, where the band between them is read as support or resistance before it is reached\. |
| [Ichimoku\(int, int, double\[\], double\[\], int, int, int\)](TAMath.Ichimoku.md#TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ichimoku\(int, int, double\[\], double\[\], int, int, int\)') | Ichimoku Kinko Hyo, "one glance equilibrium chart": four lines built from highs and lows alone\. Goichi Hosoda's reading is that a market's balance is visible without any smoothing — each line is the midpoint of a window, the mean of its highest high and its lowest low, so it marks the level at which that stretch of trading was evenly divided\. The conversion line turns fastest, the base line is the reference, and the two leading spans are drawn ahead of price, where the band between them is read as support or resistance before it is reached\. |
| [Ichimoku\(int, int, float\[\], float\[\], int, int, int\)](TAMath.Ichimoku.md#TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ichimoku\(int, int, float\[\], float\[\], int, int, int\)') | Ichimoku Kinko Hyo, "one glance equilibrium chart": four lines built from highs and lows alone\. Goichi Hosoda's reading is that a market's balance is visible without any smoothing — each line is the midpoint of a window, the mean of its highest high and its lowest low, so it marks the level at which that stretch of trading was evenly divided\. The conversion line turns fastest, the base line is the reference, and the two leading spans are drawn ahead of price, where the band between them is read as support or resistance before it is reached\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int)'></a>

## TAMath\.Ichimoku\(double\[\], double\[\], int, int, int\) Method

Ichimoku Kinko Hyo, "one glance equilibrium chart": four lines built from highs and lows alone\. Goichi Hosoda's reading is that a market's balance is visible without any smoothing — each line is the midpoint of a window, the mean of its highest high and its lowest low, so it marks the level at which that stretch of trading was evenly divided\. The conversion line turns fastest, the base line is the reference, and the two leading spans are drawn ahead of price, where the band between them is read as support or resistance before it is reached\.

```csharp
public static TechnicalAnalysis.Functions.IchimokuResult Ichimoku(double[] high, double[] low, int tenkanPeriod=9, int kijunPeriod=26, int senkouBPeriod=52);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int).tenkanPeriod'></a>

`tenkanPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the conversion line \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int).kijunPeriod'></a>

`kijunPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the base line, and the forward shift of the two spans \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(double[],double[],int,int,int).senkouBPeriod'></a>

`senkouBPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second leading span \(default 52; range 2\.\.100000\)\.

#### Returns
[IchimokuResult](IchimokuResult.md 'TechnicalAnalysis\.Functions\.IchimokuResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int)'></a>

## TAMath\.Ichimoku\(int, int, double\[\], double\[\], int, int, int\) Method

Ichimoku Kinko Hyo, "one glance equilibrium chart": four lines built from highs and lows alone\. Goichi Hosoda's reading is that a market's balance is visible without any smoothing — each line is the midpoint of a window, the mean of its highest high and its lowest low, so it marks the level at which that stretch of trading was evenly divided\. The conversion line turns fastest, the base line is the reference, and the two leading spans are drawn ahead of price, where the band between them is read as support or resistance before it is reached\.

```csharp
public static TechnicalAnalysis.Functions.IchimokuResult Ichimoku(int startIdx, int endIdx, double[] high, double[] low, int tenkanPeriod=9, int kijunPeriod=26, int senkouBPeriod=52);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).tenkanPeriod'></a>

`tenkanPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the conversion line \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).kijunPeriod'></a>

`kijunPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the base line, and the forward shift of the two spans \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,double[],double[],int,int,int).senkouBPeriod'></a>

`senkouBPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second leading span \(default 52; range 2\.\.100000\)\.

#### Returns
[IchimokuResult](IchimokuResult.md 'TechnicalAnalysis\.Functions\.IchimokuResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int)'></a>

## TAMath\.Ichimoku\(int, int, float\[\], float\[\], int, int, int\) Method

Ichimoku Kinko Hyo, "one glance equilibrium chart": four lines built from highs and lows alone\. Goichi Hosoda's reading is that a market's balance is visible without any smoothing — each line is the midpoint of a window, the mean of its highest high and its lowest low, so it marks the level at which that stretch of trading was evenly divided\. The conversion line turns fastest, the base line is the reference, and the two leading spans are drawn ahead of price, where the band between them is read as support or resistance before it is reached\.

```csharp
public static TechnicalAnalysis.Functions.IchimokuResult Ichimoku(int startIdx, int endIdx, float[] high, float[] low, int tenkanPeriod=9, int kijunPeriod=26, int senkouBPeriod=52);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).tenkanPeriod'></a>

`tenkanPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the conversion line \(default 9; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).kijunPeriod'></a>

`kijunPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the base line, and the forward shift of the two spans \(default 26; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ichimoku(int,int,float[],float[],int,int,int).senkouBPeriod'></a>

`senkouBPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the second leading span \(default 52; range 2\.\.100000\)\.

#### Returns
[IchimokuResult](IchimokuResult.md 'TechnicalAnalysis\.Functions\.IchimokuResult')  
The values, from the bar `BegIdx`\.