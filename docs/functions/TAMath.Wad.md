#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Wad Method

| Overloads | |
| :--- | :--- |
| [Wad\(double\[\], double\[\], double\[\]\)](TAMath.Wad.md#TechnicalAnalysis.Functions.TAMath.Wad(double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Wad\(double\[\], double\[\], double\[\]\)') | Williams' Accumulation/Distribution: a cumulative line meant to expose whether a security is quietly under accumulation \(informed buying\) or distribution \(informed selling\) beneath the surface of price\. Larry Williams built it to catch that shift before price confirms it — traders watch for the line to diverge from price, since a line that keeps rising while price stalls or falls points to accumulation, and one that stalls while price pushes to a new high points to distribution\. \<b\>It consumes no volume\.\</b\> Larry Williams' original multiplies each move by that bar's volume; Steven Achelis published the modification that drops the multiplier \(\<i\>Technical Analysis from A to Z\</i\>, 2nd ed\., p\.368\), and the industry kept Williams' name on that no\-volume form\. That industry\-wide decision is enough for TA\-Lib to ship the same form under the same name\. What remains once the multiplier is dropped is a signed close\-to\-close move measured on the true range, so it is grouped as a momentum indicator, not a volume one\. |
| [Wad\(int, int, double\[\], double\[\], double\[\]\)](TAMath.Wad.md#TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[]) 'TechnicalAnalysis\.Functions\.TAMath\.Wad\(int, int, double\[\], double\[\], double\[\]\)') | Williams' Accumulation/Distribution: a cumulative line meant to expose whether a security is quietly under accumulation \(informed buying\) or distribution \(informed selling\) beneath the surface of price\. Larry Williams built it to catch that shift before price confirms it — traders watch for the line to diverge from price, since a line that keeps rising while price stalls or falls points to accumulation, and one that stalls while price pushes to a new high points to distribution\. \<b\>It consumes no volume\.\</b\> Larry Williams' original multiplies each move by that bar's volume; Steven Achelis published the modification that drops the multiplier \(\<i\>Technical Analysis from A to Z\</i\>, 2nd ed\., p\.368\), and the industry kept Williams' name on that no\-volume form\. That industry\-wide decision is enough for TA\-Lib to ship the same form under the same name\. What remains once the multiplier is dropped is a signed close\-to\-close move measured on the true range, so it is grouped as a momentum indicator, not a volume one\. |
| [Wad\(int, int, float\[\], float\[\], float\[\]\)](TAMath.Wad.md#TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[]) 'TechnicalAnalysis\.Functions\.TAMath\.Wad\(int, int, float\[\], float\[\], float\[\]\)') | Williams' Accumulation/Distribution: a cumulative line meant to expose whether a security is quietly under accumulation \(informed buying\) or distribution \(informed selling\) beneath the surface of price\. Larry Williams built it to catch that shift before price confirms it — traders watch for the line to diverge from price, since a line that keeps rising while price stalls or falls points to accumulation, and one that stalls while price pushes to a new high points to distribution\. \<b\>It consumes no volume\.\</b\> Larry Williams' original multiplies each move by that bar's volume; Steven Achelis published the modification that drops the multiplier \(\<i\>Technical Analysis from A to Z\</i\>, 2nd ed\., p\.368\), and the industry kept Williams' name on that no\-volume form\. That industry\-wide decision is enough for TA\-Lib to ship the same form under the same name\. What remains once the multiplier is dropped is a signed close\-to\-close move measured on the true range, so it is grouped as a momentum indicator, not a volume one\. |

<a name='TechnicalAnalysis.Functions.TAMath.Wad(double[],double[],double[])'></a>

## TAMath\.Wad\(double\[\], double\[\], double\[\]\) Method

Williams' Accumulation/Distribution: a cumulative line meant to expose whether a security is quietly under accumulation \(informed buying\) or distribution \(informed selling\) beneath the surface of price\. Larry Williams built it to catch that shift before price confirms it — traders watch for the line to diverge from price, since a line that keeps rising while price stalls or falls points to accumulation, and one that stalls while price pushes to a new high points to distribution\. \<b\>It consumes no volume\.\</b\> Larry Williams' original multiplies each move by that bar's volume; Steven Achelis published the modification that drops the multiplier \(\<i\>Technical Analysis from A to Z\</i\>, 2nd ed\., p\.368\), and the industry kept Williams' name on that no\-volume form\. That industry\-wide decision is enough for TA\-Lib to ship the same form under the same name\. What remains once the multiplier is dropped is a signed close\-to\-close move measured on the true range, so it is grouped as a momentum indicator, not a volume one\.

```csharp
public static TechnicalAnalysis.Functions.WadResult Wad(double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Wad(double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[WadResult](WadResult.md 'TechnicalAnalysis\.Functions\.WadResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[])'></a>

## TAMath\.Wad\(int, int, double\[\], double\[\], double\[\]\) Method

Williams' Accumulation/Distribution: a cumulative line meant to expose whether a security is quietly under accumulation \(informed buying\) or distribution \(informed selling\) beneath the surface of price\. Larry Williams built it to catch that shift before price confirms it — traders watch for the line to diverge from price, since a line that keeps rising while price stalls or falls points to accumulation, and one that stalls while price pushes to a new high points to distribution\. \<b\>It consumes no volume\.\</b\> Larry Williams' original multiplies each move by that bar's volume; Steven Achelis published the modification that drops the multiplier \(\<i\>Technical Analysis from A to Z\</i\>, 2nd ed\., p\.368\), and the industry kept Williams' name on that no\-volume form\. That industry\-wide decision is enough for TA\-Lib to ship the same form under the same name\. What remains once the multiplier is dropped is a signed close\-to\-close move measured on the true range, so it is grouped as a momentum indicator, not a volume one\.

```csharp
public static TechnicalAnalysis.Functions.WadResult Wad(int startIdx, int endIdx, double[] high, double[] low, double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[WadResult](WadResult.md 'TechnicalAnalysis\.Functions\.WadResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[])'></a>

## TAMath\.Wad\(int, int, float\[\], float\[\], float\[\]\) Method

Williams' Accumulation/Distribution: a cumulative line meant to expose whether a security is quietly under accumulation \(informed buying\) or distribution \(informed selling\) beneath the surface of price\. Larry Williams built it to catch that shift before price confirms it — traders watch for the line to diverge from price, since a line that keeps rising while price stalls or falls points to accumulation, and one that stalls while price pushes to a new high points to distribution\. \<b\>It consumes no volume\.\</b\> Larry Williams' original multiplies each move by that bar's volume; Steven Achelis published the modification that drops the multiplier \(\<i\>Technical Analysis from A to Z\</i\>, 2nd ed\., p\.368\), and the industry kept Williams' name on that no\-volume form\. That industry\-wide decision is enough for TA\-Lib to ship the same form under the same name\. What remains once the multiplier is dropped is a signed close\-to\-close move measured on the true range, so it is grouped as a momentum indicator, not a volume one\.

```csharp
public static TechnicalAnalysis.Functions.WadResult Wad(int startIdx, int endIdx, float[] high, float[] low, float[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[]).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[]).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[]).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[]).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Wad(int,int,float[],float[],float[]).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

#### Returns
[WadResult](WadResult.md 'TechnicalAnalysis\.Functions\.WadResult')  
The values, from the bar `BegIdx`\.