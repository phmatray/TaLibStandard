#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Alligator Method

| Overloads | |
| :--- | :--- |
| [Alligator\(double\[\], double\[\], int, int, int, int, int, int\)](TAMath.Alligator.md#TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Alligator\(double\[\], double\[\], int, int, int, int, int, int\)') | Bill Williams' Alligator \(\<i\>Trading Chaos\</i\>, 1995\): three smoothed moving averages of the median price\. The Jaw, Teeth and Lips are each drawn a few bars ahead of the bar that computed it\. When the three lines are intertwined the alligator sleeps and the market has no trend; when they fan out in order, Lips above Teeth above Jaw or the reverse, it is feeding and a trend is under way\. Price crossing back into the lines is read as the trend tiring\. The Alligator is a leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\. |
| [Alligator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)](TAMath.Alligator.md#TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Alligator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)') | Bill Williams' Alligator \(\<i\>Trading Chaos\</i\>, 1995\): three smoothed moving averages of the median price\. The Jaw, Teeth and Lips are each drawn a few bars ahead of the bar that computed it\. When the three lines are intertwined the alligator sleeps and the market has no trend; when they fan out in order, Lips above Teeth above Jaw or the reverse, it is feeding and a trend is under way\. Price crossing back into the lines is read as the trend tiring\. The Alligator is a leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\. |
| [Alligator\(int, int, float\[\], float\[\], int, int, int, int, int, int\)](TAMath.Alligator.md#TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Alligator\(int, int, float\[\], float\[\], int, int, int, int, int, int\)') | Bill Williams' Alligator \(\<i\>Trading Chaos\</i\>, 1995\): three smoothed moving averages of the median price\. The Jaw, Teeth and Lips are each drawn a few bars ahead of the bar that computed it\. When the three lines are intertwined the alligator sleeps and the market has no trend; when they fan out in order, Lips above Teeth above Jaw or the reverse, it is feeding and a trend is under way\. Price crossing back into the lines is read as the trend tiring\. The Alligator is a leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int)'></a>

## TAMath\.Alligator\(double\[\], double\[\], int, int, int, int, int, int\) Method

Bill Williams' Alligator \(\<i\>Trading Chaos\</i\>, 1995\): three smoothed moving averages of the median price\. The Jaw, Teeth and Lips are each drawn a few bars ahead of the bar that computed it\. When the three lines are intertwined the alligator sleeps and the market has no trend; when they fan out in order, Lips above Teeth above Jaw or the reverse, it is feeding and a trend is under way\. Price crossing back into the lines is read as the trend tiring\. The Alligator is a leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\.

```csharp
public static TechnicalAnalysis.Functions.AlligatorResult Alligator(double[] high, double[] low, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(double[],double[],int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[AlligatorResult](AlligatorResult.md 'TechnicalAnalysis\.Functions\.AlligatorResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int)'></a>

## TAMath\.Alligator\(int, int, double\[\], double\[\], int, int, int, int, int, int\) Method

Bill Williams' Alligator \(\<i\>Trading Chaos\</i\>, 1995\): three smoothed moving averages of the median price\. The Jaw, Teeth and Lips are each drawn a few bars ahead of the bar that computed it\. When the three lines are intertwined the alligator sleeps and the market has no trend; when they fan out in order, Lips above Teeth above Jaw or the reverse, it is feeding and a trend is under way\. Price crossing back into the lines is read as the trend tiring\. The Alligator is a leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\.

```csharp
public static TechnicalAnalysis.Functions.AlligatorResult Alligator(int startIdx, int endIdx, double[] high, double[] low, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[AlligatorResult](AlligatorResult.md 'TechnicalAnalysis\.Functions\.AlligatorResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int)'></a>

## TAMath\.Alligator\(int, int, float\[\], float\[\], int, int, int, int, int, int\) Method

Bill Williams' Alligator \(\<i\>Trading Chaos\</i\>, 1995\): three smoothed moving averages of the median price\. The Jaw, Teeth and Lips are each drawn a few bars ahead of the bar that computed it\. When the three lines are intertwined the alligator sleeps and the market has no trend; when they fan out in order, Lips above Teeth above Jaw or the reverse, it is feeding and a trend is under way\. Price crossing back into the lines is read as the trend tiring\. The Alligator is a leg of Williams' Profitunity system, alongside the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) and the Accelerator/Decelerator \([AC](https://ta-lib.org/functions/ac 'https://ta\-lib\.org/functions/ac')\)\.

```csharp
public static TechnicalAnalysis.Functions.AlligatorResult Alligator(int startIdx, int endIdx, float[] high, float[] low, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Alligator(int,int,float[],float[],int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[AlligatorResult](AlligatorResult.md 'TechnicalAnalysis\.Functions\.AlligatorResult')  
The values, from the bar `BegIdx`\.