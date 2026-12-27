#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Emv Method

| Overloads | |
| :--- | :--- |
| [Emv\(double\[\], double\[\], double\[\], int, double\)](TAMath.Emv.md#TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Emv\(double\[\], double\[\], double\[\], int, double\)') | Ease of Movement: the bar\-to\-bar move of the high\-low midpoint divided by a box ratio of volume to range, averaged over a trailing window\. It is the numeric form of Richard W\. Arms, Jr\.'s Equivolume box\. The box ratio is positive whenever the bar traded and has a range, so the sign follows the midpoint move\. A large positive value means price rose easily, on light volume relative to its range; a large negative value means it fell easily\. Values near zero mean volume was heavy for the distance travelled, or price hardly moved\. The output scales with the instrument's volume and with the volume divisor, so its level is comparable only within one instrument at one divisor\. Traders mostly watch its sign and its zero crossings\. |
| [Emv\(int, int, double\[\], double\[\], double\[\], int, double\)](TAMath.Emv.md#TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Emv\(int, int, double\[\], double\[\], double\[\], int, double\)') | Ease of Movement: the bar\-to\-bar move of the high\-low midpoint divided by a box ratio of volume to range, averaged over a trailing window\. It is the numeric form of Richard W\. Arms, Jr\.'s Equivolume box\. The box ratio is positive whenever the bar traded and has a range, so the sign follows the midpoint move\. A large positive value means price rose easily, on light volume relative to its range; a large negative value means it fell easily\. Values near zero mean volume was heavy for the distance travelled, or price hardly moved\. The output scales with the instrument's volume and with the volume divisor, so its level is comparable only within one instrument at one divisor\. Traders mostly watch its sign and its zero crossings\. |
| [Emv\(int, int, float\[\], float\[\], float\[\], int, double\)](TAMath.Emv.md#TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Emv\(int, int, float\[\], float\[\], float\[\], int, double\)') | Ease of Movement: the bar\-to\-bar move of the high\-low midpoint divided by a box ratio of volume to range, averaged over a trailing window\. It is the numeric form of Richard W\. Arms, Jr\.'s Equivolume box\. The box ratio is positive whenever the bar traded and has a range, so the sign follows the midpoint move\. A large positive value means price rose easily, on light volume relative to its range; a large negative value means it fell easily\. Values near zero mean volume was heavy for the distance travelled, or price hardly moved\. The output scales with the instrument's volume and with the volume divisor, so its level is comparable only within one instrument at one divisor\. Traders mostly watch its sign and its zero crossings\. |

<a name='TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double)'></a>

## TAMath\.Emv\(double\[\], double\[\], double\[\], int, double\) Method

Ease of Movement: the bar\-to\-bar move of the high\-low midpoint divided by a box ratio of volume to range, averaged over a trailing window\. It is the numeric form of Richard W\. Arms, Jr\.'s Equivolume box\. The box ratio is positive whenever the bar traded and has a range, so the sign follows the midpoint move\. A large positive value means price rose easily, on light volume relative to its range; a large negative value means it fell easily\. Values near zero mean volume was heavy for the distance travelled, or price hardly moved\. The output scales with the instrument's volume and with the volume divisor, so its level is comparable only within one instrument at one divisor\. Traders mostly watch its sign and its zero crossings\.

```csharp
public static TechnicalAnalysis.Functions.EmvResult Emv(double[] high, double[] low, double[] volume, int timePeriod=14, double volumeDivisor=10000.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar values in the simple moving average \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(double[],double[],double[],int,double).volumeDivisor'></a>

`volumeDivisor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Volume is divided by this before it forms the box ratio \(default 10000; minimum 1\)\.

#### Returns
[EmvResult](EmvResult.md 'TechnicalAnalysis\.Functions\.EmvResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double)'></a>

## TAMath\.Emv\(int, int, double\[\], double\[\], double\[\], int, double\) Method

Ease of Movement: the bar\-to\-bar move of the high\-low midpoint divided by a box ratio of volume to range, averaged over a trailing window\. It is the numeric form of Richard W\. Arms, Jr\.'s Equivolume box\. The box ratio is positive whenever the bar traded and has a range, so the sign follows the midpoint move\. A large positive value means price rose easily, on light volume relative to its range; a large negative value means it fell easily\. Values near zero mean volume was heavy for the distance travelled, or price hardly moved\. The output scales with the instrument's volume and with the volume divisor, so its level is comparable only within one instrument at one divisor\. Traders mostly watch its sign and its zero crossings\.

```csharp
public static TechnicalAnalysis.Functions.EmvResult Emv(int startIdx, int endIdx, double[] high, double[] low, double[] volume, int timePeriod=14, double volumeDivisor=10000.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar values in the simple moving average \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double).volumeDivisor'></a>

`volumeDivisor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Volume is divided by this before it forms the box ratio \(default 10000; minimum 1\)\.

#### Returns
[EmvResult](EmvResult.md 'TechnicalAnalysis\.Functions\.EmvResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double)'></a>

## TAMath\.Emv\(int, int, float\[\], float\[\], float\[\], int, double\) Method

Ease of Movement: the bar\-to\-bar move of the high\-low midpoint divided by a box ratio of volume to range, averaged over a trailing window\. It is the numeric form of Richard W\. Arms, Jr\.'s Equivolume box\. The box ratio is positive whenever the bar traded and has a range, so the sign follows the midpoint move\. A large positive value means price rose easily, on light volume relative to its range; a large negative value means it fell easily\. Values near zero mean volume was heavy for the distance travelled, or price hardly moved\. The output scales with the instrument's volume and with the volume divisor, so its level is comparable only within one instrument at one divisor\. Traders mostly watch its sign and its zero crossings\.

```csharp
public static TechnicalAnalysis.Functions.EmvResult Emv(int startIdx, int endIdx, float[] high, float[] low, float[] volume, int timePeriod=14, double volumeDivisor=10000.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of one\-bar values in the simple moving average \(default 14; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Emv(int,int,float[],float[],float[],int,double).volumeDivisor'></a>

`volumeDivisor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Volume is divided by this before it forms the box ratio \(default 10000; minimum 1\)\.

#### Returns
[EmvResult](EmvResult.md 'TechnicalAnalysis\.Functions\.EmvResult')  
The values, from the bar `BegIdx`\.