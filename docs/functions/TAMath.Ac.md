#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Ac Method

| Overloads | |
| :--- | :--- |
| [Ac\(double\[\], double\[\], int, int, int\)](TAMath.Ac.md#TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ac\(double\[\], double\[\], int, int, int\)') | Bill Williams' Accelerator/Decelerator Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): the rate at which market momentum is itself speeding up or slowing down\. Where the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) measures momentum, this measures the change in that momentum, by taking the oscillator's distance above or below its own moving average\. Because acceleration turns before speed does, the reading changes sign ahead of the oscillator it is built from — it is meant as the early half of a pair, not as a signal on its own\. Above zero acceleration is with the bulls, below zero with the bears, and it is drawn as a zero\-centred histogram whose colour convention is the bar\-to\-bar change: rising bars accelerating, falling bars decelerating\. Williams' rule of thumb is that two same\-coloured bars are what confirms the turn, which is why the sign and the direction matter more than the level\. The oscillator is one leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Alligator\. |
| [Ac\(int, int, double\[\], double\[\], int, int, int\)](TAMath.Ac.md#TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ac\(int, int, double\[\], double\[\], int, int, int\)') | Bill Williams' Accelerator/Decelerator Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): the rate at which market momentum is itself speeding up or slowing down\. Where the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) measures momentum, this measures the change in that momentum, by taking the oscillator's distance above or below its own moving average\. Because acceleration turns before speed does, the reading changes sign ahead of the oscillator it is built from — it is meant as the early half of a pair, not as a signal on its own\. Above zero acceleration is with the bulls, below zero with the bears, and it is drawn as a zero\-centred histogram whose colour convention is the bar\-to\-bar change: rising bars accelerating, falling bars decelerating\. Williams' rule of thumb is that two same\-coloured bars are what confirms the turn, which is why the sign and the direction matter more than the level\. The oscillator is one leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Alligator\. |
| [Ac\(int, int, float\[\], float\[\], int, int, int\)](TAMath.Ac.md#TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ac\(int, int, float\[\], float\[\], int, int, int\)') | Bill Williams' Accelerator/Decelerator Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): the rate at which market momentum is itself speeding up or slowing down\. Where the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) measures momentum, this measures the change in that momentum, by taking the oscillator's distance above or below its own moving average\. Because acceleration turns before speed does, the reading changes sign ahead of the oscillator it is built from — it is meant as the early half of a pair, not as a signal on its own\. Above zero acceleration is with the bulls, below zero with the bears, and it is drawn as a zero\-centred histogram whose colour convention is the bar\-to\-bar change: rising bars accelerating, falling bars decelerating\. Williams' rule of thumb is that two same\-coloured bars are what confirms the turn, which is why the sign and the direction matter more than the level\. The oscillator is one leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Alligator\. |

<a name='TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int)'></a>

## TAMath\.Ac\(double\[\], double\[\], int, int, int\) Method

Bill Williams' Accelerator/Decelerator Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): the rate at which market momentum is itself speeding up or slowing down\. Where the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) measures momentum, this measures the change in that momentum, by taking the oscillator's distance above or below its own moving average\. Because acceleration turns before speed does, the reading changes sign ahead of the oscillator it is built from — it is meant as the early half of a pair, not as a signal on its own\. Above zero acceleration is with the bulls, below zero with the bears, and it is drawn as a zero\-centred histogram whose colour convention is the bar\-to\-bar change: rising bars accelerating, falling bars decelerating\. Williams' rule of thumb is that two same\-coloured bars are what confirms the turn, which is why the sign and the direction matter more than the level\. The oscillator is one leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Alligator\.

```csharp
public static TechnicalAnalysis.Functions.AcResult Ac(double[] high, double[] low, int fastPeriod=5, int slowPeriod=34, int signalPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average of the median price \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average of the median price \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the moving average taken over the oscillator \(default 5; range 2\.\.100000\)\.

#### Returns
[AcResult](AcResult.md 'TechnicalAnalysis\.Functions\.AcResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int)'></a>

## TAMath\.Ac\(int, int, double\[\], double\[\], int, int, int\) Method

Bill Williams' Accelerator/Decelerator Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): the rate at which market momentum is itself speeding up or slowing down\. Where the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) measures momentum, this measures the change in that momentum, by taking the oscillator's distance above or below its own moving average\. Because acceleration turns before speed does, the reading changes sign ahead of the oscillator it is built from — it is meant as the early half of a pair, not as a signal on its own\. Above zero acceleration is with the bulls, below zero with the bears, and it is drawn as a zero\-centred histogram whose colour convention is the bar\-to\-bar change: rising bars accelerating, falling bars decelerating\. Williams' rule of thumb is that two same\-coloured bars are what confirms the turn, which is why the sign and the direction matter more than the level\. The oscillator is one leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Alligator\.

```csharp
public static TechnicalAnalysis.Functions.AcResult Ac(int startIdx, int endIdx, double[] high, double[] low, int fastPeriod=5, int slowPeriod=34, int signalPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average of the median price \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average of the median price \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the moving average taken over the oscillator \(default 5; range 2\.\.100000\)\.

#### Returns
[AcResult](AcResult.md 'TechnicalAnalysis\.Functions\.AcResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int)'></a>

## TAMath\.Ac\(int, int, float\[\], float\[\], int, int, int\) Method

Bill Williams' Accelerator/Decelerator Oscillator \(\<i\>New Trading Dimensions\</i\>, 1998\): the rate at which market momentum is itself speeding up or slowing down\. Where the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) measures momentum, this measures the change in that momentum, by taking the oscillator's distance above or below its own moving average\. Because acceleration turns before speed does, the reading changes sign ahead of the oscillator it is built from — it is meant as the early half of a pair, not as a signal on its own\. Above zero acceleration is with the bulls, below zero with the bears, and it is drawn as a zero\-centred histogram whose colour convention is the bar\-to\-bar change: rising bars accelerating, falling bars decelerating\. Williams' rule of thumb is that two same\-coloured bars are what confirms the turn, which is why the sign and the direction matter more than the level\. The oscillator is one leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Alligator\.

```csharp
public static TechnicalAnalysis.Functions.AcResult Ac(int startIdx, int endIdx, float[] high, float[] low, int fastPeriod=5, int slowPeriod=34, int signalPeriod=5);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the short moving average of the median price \(default 5; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the long moving average of the median price \(default 34; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Ac(int,int,float[],float[],int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the moving average taken over the oscillator \(default 5; range 2\.\.100000\)\.

#### Returns
[AcResult](AcResult.md 'TechnicalAnalysis\.Functions\.AcResult')  
The values, from the bar `BegIdx`\.