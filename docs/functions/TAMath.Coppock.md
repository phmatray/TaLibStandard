#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Coppock Method

| Overloads | |
| :--- | :--- |
| [Coppock\(double\[\], int, int, int\)](TAMath.Coppock.md#TechnicalAnalysis.Functions.TAMath.Coppock(double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Coppock\(double\[\], int, int, int\)') | Coppock Curve: Edwin S\. "Sedge" Coppock's long\-term momentum oscillator \(\<i\>Barron's\</i\>, originally published as the "Trendex Model"\), computed as a weighted moving average of the \<b\>sum\</b\> of two rates of change\. Unbounded; positive turns from below zero are the signal the indicator was designed for \(long\-term buying opportunities on monthly index data\)\. |
| [Coppock\(int, int, double\[\], int, int, int\)](TAMath.Coppock.md#TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Coppock\(int, int, double\[\], int, int, int\)') | Coppock Curve: Edwin S\. "Sedge" Coppock's long\-term momentum oscillator \(\<i\>Barron's\</i\>, originally published as the "Trendex Model"\), computed as a weighted moving average of the \<b\>sum\</b\> of two rates of change\. Unbounded; positive turns from below zero are the signal the indicator was designed for \(long\-term buying opportunities on monthly index data\)\. |
| [Coppock\(int, int, float\[\], int, int, int\)](TAMath.Coppock.md#TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Coppock\(int, int, float\[\], int, int, int\)') | Coppock Curve: Edwin S\. "Sedge" Coppock's long\-term momentum oscillator \(\<i\>Barron's\</i\>, originally published as the "Trendex Model"\), computed as a weighted moving average of the \<b\>sum\</b\> of two rates of change\. Unbounded; positive turns from below zero are the signal the indicator was designed for \(long\-term buying opportunities on monthly index data\)\. |

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(double[],int,int,int)'></a>

## TAMath\.Coppock\(double\[\], int, int, int\) Method

Coppock Curve: Edwin S\. "Sedge" Coppock's long\-term momentum oscillator \(\<i\>Barron's\</i\>, originally published as the "Trendex Model"\), computed as a weighted moving average of the \<b\>sum\</b\> of two rates of change\. Unbounded; positive turns from below zero are the signal the indicator was designed for \(long\-term buying opportunities on monthly index data\)\.

```csharp
public static TechnicalAnalysis.Functions.CoppockResult Coppock(double[] real, int wmaPeriod=10, int roc1Period=11, int roc2Period=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(double[],int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series \(canonically a monthly close\)

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(double[],int,int,int).wmaPeriod'></a>

`wmaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the ROC sum \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(double[],int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Short rate\-of\-change period \(default 11; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(double[],int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Long rate\-of\-change period \(default 14; range 1\.\.100000\)\.

#### Returns
[CoppockResult](CoppockResult.md 'TechnicalAnalysis\.Functions\.CoppockResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int)'></a>

## TAMath\.Coppock\(int, int, double\[\], int, int, int\) Method

Coppock Curve: Edwin S\. "Sedge" Coppock's long\-term momentum oscillator \(\<i\>Barron's\</i\>, originally published as the "Trendex Model"\), computed as a weighted moving average of the \<b\>sum\</b\> of two rates of change\. Unbounded; positive turns from below zero are the signal the indicator was designed for \(long\-term buying opportunities on monthly index data\)\.

```csharp
public static TechnicalAnalysis.Functions.CoppockResult Coppock(int startIdx, int endIdx, double[] real, int wmaPeriod=10, int roc1Period=11, int roc2Period=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series \(canonically a monthly close\)

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int).wmaPeriod'></a>

`wmaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the ROC sum \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Short rate\-of\-change period \(default 11; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,double[],int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Long rate\-of\-change period \(default 14; range 1\.\.100000\)\.

#### Returns
[CoppockResult](CoppockResult.md 'TechnicalAnalysis\.Functions\.CoppockResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int)'></a>

## TAMath\.Coppock\(int, int, float\[\], int, int, int\) Method

Coppock Curve: Edwin S\. "Sedge" Coppock's long\-term momentum oscillator \(\<i\>Barron's\</i\>, originally published as the "Trendex Model"\), computed as a weighted moving average of the \<b\>sum\</b\> of two rates of change\. Unbounded; positive turns from below zero are the signal the indicator was designed for \(long\-term buying opportunities on monthly index data\)\.

```csharp
public static TechnicalAnalysis.Functions.CoppockResult Coppock(int startIdx, int endIdx, float[] real, int wmaPeriod=10, int roc1Period=11, int roc2Period=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series \(canonically a monthly close\)

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int).wmaPeriod'></a>

`wmaPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period for the ROC sum \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int).roc1Period'></a>

`roc1Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Short rate\-of\-change period \(default 11; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Coppock(int,int,float[],int,int,int).roc2Period'></a>

`roc2Period` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Long rate\-of\-change period \(default 14; range 1\.\.100000\)\.

#### Returns
[CoppockResult](CoppockResult.md 'TechnicalAnalysis\.Functions\.CoppockResult')  
The values, from the bar `BegIdx`\.