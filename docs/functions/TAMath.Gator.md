#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Gator Method

| Overloads | |
| :--- | :--- |
| [Gator\(double\[\], double\[\], int, int, int, int, int, int\)](TAMath.Gator.md#TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Gator\(double\[\], double\[\], int, int, int, int, int, int\)') | Bill Williams' Gator Oscillator: how far apart the three Alligator lines are, as two histograms\. The upper bars are the gap between Jaw and Teeth, the lower bars the gap between Teeth and Lips drawn below zero\. Both growing is the alligator eating, a trend under way; both shrinking toward zero is it falling asleep, the lines converging in a range\. One side growing while the other shrinks is it waking or sated, the turn from one state into the other\. It is read under the Alligator \([ALLIGATOR](https://ta-lib.org/functions/alligator 'https://ta\-lib\.org/functions/alligator')\), the Profitunity leg it measures\. |
| [Gator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)](TAMath.Gator.md#TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Gator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)') | Bill Williams' Gator Oscillator: how far apart the three Alligator lines are, as two histograms\. The upper bars are the gap between Jaw and Teeth, the lower bars the gap between Teeth and Lips drawn below zero\. Both growing is the alligator eating, a trend under way; both shrinking toward zero is it falling asleep, the lines converging in a range\. One side growing while the other shrinks is it waking or sated, the turn from one state into the other\. It is read under the Alligator \([ALLIGATOR](https://ta-lib.org/functions/alligator 'https://ta\-lib\.org/functions/alligator')\), the Profitunity leg it measures\. |
| [Gator\(int, int, float\[\], float\[\], int, int, int, int, int, int\)](TAMath.Gator.md#TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Gator\(int, int, float\[\], float\[\], int, int, int, int, int, int\)') | Bill Williams' Gator Oscillator: how far apart the three Alligator lines are, as two histograms\. The upper bars are the gap between Jaw and Teeth, the lower bars the gap between Teeth and Lips drawn below zero\. Both growing is the alligator eating, a trend under way; both shrinking toward zero is it falling asleep, the lines converging in a range\. One side growing while the other shrinks is it waking or sated, the turn from one state into the other\. It is read under the Alligator \([ALLIGATOR](https://ta-lib.org/functions/alligator 'https://ta\-lib\.org/functions/alligator')\), the Profitunity leg it measures\. |

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int)'></a>

## TAMath\.Gator\(double\[\], double\[\], int, int, int, int, int, int\) Method

Bill Williams' Gator Oscillator: how far apart the three Alligator lines are, as two histograms\. The upper bars are the gap between Jaw and Teeth, the lower bars the gap between Teeth and Lips drawn below zero\. Both growing is the alligator eating, a trend under way; both shrinking toward zero is it falling asleep, the lines converging in a range\. One side growing while the other shrinks is it waking or sated, the turn from one state into the other\. It is read under the Alligator \([ALLIGATOR](https://ta-lib.org/functions/alligator 'https://ta\-lib\.org/functions/alligator')\), the Profitunity leg it measures\.

```csharp
public static TechnicalAnalysis.Functions.GatorResult Gator(double[] high, double[] low, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(double[],double[],int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[GatorResult](GatorResult.md 'TechnicalAnalysis\.Functions\.GatorResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int)'></a>

## TAMath\.Gator\(int, int, double\[\], double\[\], int, int, int, int, int, int\) Method

Bill Williams' Gator Oscillator: how far apart the three Alligator lines are, as two histograms\. The upper bars are the gap between Jaw and Teeth, the lower bars the gap between Teeth and Lips drawn below zero\. Both growing is the alligator eating, a trend under way; both shrinking toward zero is it falling asleep, the lines converging in a range\. One side growing while the other shrinks is it waking or sated, the turn from one state into the other\. It is read under the Alligator \([ALLIGATOR](https://ta-lib.org/functions/alligator 'https://ta\-lib\.org/functions/alligator')\), the Profitunity leg it measures\.

```csharp
public static TechnicalAnalysis.Functions.GatorResult Gator(int startIdx, int endIdx, double[] high, double[] low, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[GatorResult](GatorResult.md 'TechnicalAnalysis\.Functions\.GatorResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int)'></a>

## TAMath\.Gator\(int, int, float\[\], float\[\], int, int, int, int, int, int\) Method

Bill Williams' Gator Oscillator: how far apart the three Alligator lines are, as two histograms\. The upper bars are the gap between Jaw and Teeth, the lower bars the gap between Teeth and Lips drawn below zero\. Both growing is the alligator eating, a trend under way; both shrinking toward zero is it falling asleep, the lines converging in a range\. One side growing while the other shrinks is it waking or sated, the turn from one state into the other\. It is read under the Alligator \([ALLIGATOR](https://ta-lib.org/functions/alligator 'https://ta\-lib\.org/functions/alligator')\), the Profitunity leg it measures\.

```csharp
public static TechnicalAnalysis.Functions.GatorResult Gator(int startIdx, int endIdx, float[] high, float[] low, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Gator(int,int,float[],float[],int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[GatorResult](GatorResult.md 'TechnicalAnalysis\.Functions\.GatorResult')  
The values, from the bar `BegIdx`\.