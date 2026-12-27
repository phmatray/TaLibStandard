#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Adr Method

| Overloads | |
| :--- | :--- |
| [Adr\(double\[\], double\[\], int\)](TAMath.Adr.md#TechnicalAnalysis.Functions.TAMath.Adr(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Adr\(double\[\], double\[\], int\)') | Average Day Range: the arithmetic mean of the last `timePeriod` bar ranges, high minus low\. It answers how far price travels \<i\>within\</i\> a bar, and is read as a volatility budget — a stop or a target much smaller than ADR is inside the noise the instrument produces on an ordinary bar, one much larger asks for a move that rarely happens\. Same family as ATR, and deliberately the narrower member: the range excludes the overnight gap, so on a gapping instrument ADR is systematically smaller than ATR\. Having both is the point\. |
| [Adr\(int, int, double\[\], double\[\], int\)](TAMath.Adr.md#TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Adr\(int, int, double\[\], double\[\], int\)') | Average Day Range: the arithmetic mean of the last `timePeriod` bar ranges, high minus low\. It answers how far price travels \<i\>within\</i\> a bar, and is read as a volatility budget — a stop or a target much smaller than ADR is inside the noise the instrument produces on an ordinary bar, one much larger asks for a move that rarely happens\. Same family as ATR, and deliberately the narrower member: the range excludes the overnight gap, so on a gapping instrument ADR is systematically smaller than ATR\. Having both is the point\. |
| [Adr\(int, int, float\[\], float\[\], int\)](TAMath.Adr.md#TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Adr\(int, int, float\[\], float\[\], int\)') | Average Day Range: the arithmetic mean of the last `timePeriod` bar ranges, high minus low\. It answers how far price travels \<i\>within\</i\> a bar, and is read as a volatility budget — a stop or a target much smaller than ADR is inside the noise the instrument produces on an ordinary bar, one much larger asks for a move that rarely happens\. Same family as ATR, and deliberately the narrower member: the range excludes the overnight gap, so on a gapping instrument ADR is systematically smaller than ATR\. Having both is the point\. |

<a name='TechnicalAnalysis.Functions.TAMath.Adr(double[],double[],int)'></a>

## TAMath\.Adr\(double\[\], double\[\], int\) Method

Average Day Range: the arithmetic mean of the last `timePeriod` bar ranges, high minus low\. It answers how far price travels \<i\>within\</i\> a bar, and is read as a volatility budget — a stop or a target much smaller than ADR is inside the noise the instrument produces on an ordinary bar, one much larger asks for a move that rarely happens\. Same family as ATR, and deliberately the narrower member: the range excludes the overnight gap, so on a gapping instrument ADR is systematically smaller than ATR\. Having both is the point\.

```csharp
public static TechnicalAnalysis.Functions.AdrResult Adr(double[] high, double[] low, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Adr(double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bar ranges averaged\. Published conventions differ and none is authoritative: TradingView's ADR indicator page works its example over 7 bars, TC2000's over 10, and the Qullamaggie screener community reads "ADR" as 20\. The value shipped here is ATR's, so the two volatility measures are comparable out of the box \(default 14; range 1\.\.100000\)\.

#### Returns
[AdrResult](AdrResult.md 'TechnicalAnalysis\.Functions\.AdrResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int)'></a>

## TAMath\.Adr\(int, int, double\[\], double\[\], int\) Method

Average Day Range: the arithmetic mean of the last `timePeriod` bar ranges, high minus low\. It answers how far price travels \<i\>within\</i\> a bar, and is read as a volatility budget — a stop or a target much smaller than ADR is inside the noise the instrument produces on an ordinary bar, one much larger asks for a move that rarely happens\. Same family as ATR, and deliberately the narrower member: the range excludes the overnight gap, so on a gapping instrument ADR is systematically smaller than ATR\. Having both is the point\.

```csharp
public static TechnicalAnalysis.Functions.AdrResult Adr(int startIdx, int endIdx, double[] high, double[] low, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bar ranges averaged\. Published conventions differ and none is authoritative: TradingView's ADR indicator page works its example over 7 bars, TC2000's over 10, and the Qullamaggie screener community reads "ADR" as 20\. The value shipped here is ATR's, so the two volatility measures are comparable out of the box \(default 14; range 1\.\.100000\)\.

#### Returns
[AdrResult](AdrResult.md 'TechnicalAnalysis\.Functions\.AdrResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int)'></a>

## TAMath\.Adr\(int, int, float\[\], float\[\], int\) Method

Average Day Range: the arithmetic mean of the last `timePeriod` bar ranges, high minus low\. It answers how far price travels \<i\>within\</i\> a bar, and is read as a volatility budget — a stop or a target much smaller than ADR is inside the noise the instrument produces on an ordinary bar, one much larger asks for a move that rarely happens\. Same family as ATR, and deliberately the narrower member: the range excludes the overnight gap, so on a gapping instrument ADR is systematically smaller than ATR\. Having both is the point\.

```csharp
public static TechnicalAnalysis.Functions.AdrResult Adr(int startIdx, int endIdx, float[] high, float[] low, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Adr(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bar ranges averaged\. Published conventions differ and none is authoritative: TradingView's ADR indicator page works its example over 7 bars, TC2000's over 10, and the Qullamaggie screener community reads "ADR" as 20\. The value shipped here is ATR's, so the two volatility measures are comparable out of the box \(default 14; range 1\.\.100000\)\.

#### Returns
[AdrResult](AdrResult.md 'TechnicalAnalysis\.Functions\.AdrResult')  
The values, from the bar `BegIdx`\.