#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ao Method

| Overloads | |
| :--- | :--- |
| [Ao\(double\[\], double\[\], int, int\)](TAMath.Ao.md#TechnicalAnalysis.Functions.TAMath.Ao(double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ao\(double\[\], double\[\], int, int\)') | Bill Williams' Awesome Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): market momentum read as the spread between a short and a long simple moving average of the median price\. It contrasts what the recent bars have done against a longer stretch of the same market, using the bar midpoint rather than the close so that intrabar range, not the settle, drives the reading\. Above zero the short window sits higher than the long one and momentum is with the bulls; below zero it is with the bears\. It is drawn as a zero\-centred histogram, and the readings that get traded are the zero\-line crossings, the twin\-peaks divergence, and the run of consecutive same\-side bars — which is why the sign and the bar\-to\-bar change matter more than the level\. The oscillator is the first leg of Williams' Profitunity system, alongside the Alligator and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\. |
| [Ao\(int, int, double\[\], double\[\], int, int\)](TAMath.Ao.md#TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ao\(int, int, double\[\], double\[\], int, int\)') | Bill Williams' Awesome Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): market momentum read as the spread between a short and a long simple moving average of the median price\. It contrasts what the recent bars have done against a longer stretch of the same market, using the bar midpoint rather than the close so that intrabar range, not the settle, drives the reading\. Above zero the short window sits higher than the long one and momentum is with the bulls; below zero it is with the bears\. It is drawn as a zero\-centred histogram, and the readings that get traded are the zero\-line crossings, the twin\-peaks divergence, and the run of consecutive same\-side bars — which is why the sign and the bar\-to\-bar change matter more than the level\. The oscillator is the first leg of Williams' Profitunity system, alongside the Alligator and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\. |
| [Ao\(int, int, float\[\], float\[\], int, int\)](TAMath.Ao.md#TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ao\(int, int, float\[\], float\[\], int, int\)') | Bill Williams' Awesome Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): market momentum read as the spread between a short and a long simple moving average of the median price\. It contrasts what the recent bars have done against a longer stretch of the same market, using the bar midpoint rather than the close so that intrabar range, not the settle, drives the reading\. Above zero the short window sits higher than the long one and momentum is with the bulls; below zero it is with the bears\. It is drawn as a zero\-centred histogram, and the readings that get traded are the zero\-line crossings, the twin\-peaks divergence, and the run of consecutive same\-side bars — which is why the sign and the bar\-to\-bar change matter more than the level\. The oscillator is the first leg of Williams' Profitunity system, alongside the Alligator and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ao(double[],double[],int,int)'></a>

## TAMath\.Ao\(double\[\], double\[\], int, int\) Method

Bill Williams' Awesome Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): market momentum read as the spread between a short and a long simple moving average of the median price\. It contrasts what the recent bars have done against a longer stretch of the same market, using the bar midpoint rather than the close so that intrabar range, not the settle, drives the reading\. Above zero the short window sits higher than the long one and momentum is with the bulls; below zero it is with the bears\. It is drawn as a zero\-centred histogram, and the readings that get traded are the zero\-line crossings, the twin\-peaks divergence, and the run of consecutive same\-side bars — which is why the sign and the bar\-to\-bar change matter more than the level\. The oscillator is the first leg of Williams' Profitunity system, alongside the Alligator and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\.

```csharp
public static TechnicalAnalysis.Functions.AoResult Ao(double[] high, double[] low, int fastPeriod=5, int slowPeriod=34);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ao(double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(double[],double[],int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(double[],double[],int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average \(default 34; range 2\.\.100000\)\.

#### Returns
[AoResult](AoResult.md 'TechnicalAnalysis\.Functions\.AoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int)'></a>

## TAMath\.Ao\(int, int, double\[\], double\[\], int, int\) Method

Bill Williams' Awesome Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): market momentum read as the spread between a short and a long simple moving average of the median price\. It contrasts what the recent bars have done against a longer stretch of the same market, using the bar midpoint rather than the close so that intrabar range, not the settle, drives the reading\. Above zero the short window sits higher than the long one and momentum is with the bulls; below zero it is with the bears\. It is drawn as a zero\-centred histogram, and the readings that get traded are the zero\-line crossings, the twin\-peaks divergence, and the run of consecutive same\-side bars — which is why the sign and the bar\-to\-bar change matter more than the level\. The oscillator is the first leg of Williams' Profitunity system, alongside the Alligator and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\.

```csharp
public static TechnicalAnalysis.Functions.AoResult Ao(int startIdx, int endIdx, double[] high, double[] low, int fastPeriod=5, int slowPeriod=34);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average \(default 34; range 2\.\.100000\)\.

#### Returns
[AoResult](AoResult.md 'TechnicalAnalysis\.Functions\.AoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int)'></a>

## TAMath\.Ao\(int, int, float\[\], float\[\], int, int\) Method

Bill Williams' Awesome Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): market momentum read as the spread between a short and a long simple moving average of the median price\. It contrasts what the recent bars have done against a longer stretch of the same market, using the bar midpoint rather than the close so that intrabar range, not the settle, drives the reading\. Above zero the short window sits higher than the long one and momentum is with the bulls; below zero it is with the bears\. It is drawn as a zero\-centred histogram, and the readings that get traded are the zero\-line crossings, the twin\-peaks divergence, and the run of consecutive same\-side bars — which is why the sign and the bar\-to\-bar change matter more than the level\. The oscillator is the first leg of Williams' Profitunity system, alongside the Alligator and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\.

```csharp
public static TechnicalAnalysis.Functions.AoResult Ao(int startIdx, int endIdx, float[] high, float[] low, int fastPeriod=5, int slowPeriod=34);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ao(int,int,float[],float[],int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average \(default 34; range 2\.\.100000\)\.

#### Returns
[AoResult](AoResult.md 'TechnicalAnalysis\.Functions\.AoResult')  
The values, from the bar `BegIdx`\.