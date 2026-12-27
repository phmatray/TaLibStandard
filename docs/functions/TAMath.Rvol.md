#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Rvol Method

| Overloads | |
| :--- | :--- |
| [Rvol\(double\[\], int\)](TAMath.Rvol.md#TechnicalAnalysis.Functions.TAMath.Rvol(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvol\(double\[\], int\)') | Relative Volume: today's volume as a ratio to the average volume of the bars that came before it\. A value of 1 means the bar traded exactly its recent average, above 1 means unusual participation, below 1 means the move is thin\. Because the current bar is excluded from its own baseline, a volume spike shows up at full size instead of being diluted by the average it is compared against\. Read it as a confirmation filter rather than a direction signal: it says how much conviction is behind a price move, not which way\. Breakouts on a high ratio are the ones that tend to follow through; the same breakout near 1 is the one to distrust\. |
| [Rvol\(int, int, double\[\], int\)](TAMath.Rvol.md#TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvol\(int, int, double\[\], int\)') | Relative Volume: today's volume as a ratio to the average volume of the bars that came before it\. A value of 1 means the bar traded exactly its recent average, above 1 means unusual participation, below 1 means the move is thin\. Because the current bar is excluded from its own baseline, a volume spike shows up at full size instead of being diluted by the average it is compared against\. Read it as a confirmation filter rather than a direction signal: it says how much conviction is behind a price move, not which way\. Breakouts on a high ratio are the ones that tend to follow through; the same breakout near 1 is the one to distrust\. |
| [Rvol\(int, int, float\[\], int\)](TAMath.Rvol.md#TechnicalAnalysis.Functions.TAMath.Rvol(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Rvol\(int, int, float\[\], int\)') | Relative Volume: today's volume as a ratio to the average volume of the bars that came before it\. A value of 1 means the bar traded exactly its recent average, above 1 means unusual participation, below 1 means the move is thin\. Because the current bar is excluded from its own baseline, a volume spike shows up at full size instead of being diluted by the average it is compared against\. Read it as a confirmation filter rather than a direction signal: it says how much conviction is behind a price move, not which way\. Breakouts on a high ratio are the ones that tend to follow through; the same breakout near 1 is the one to distrust\. |

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(double[],int)'></a>

## TAMath\.Rvol\(double\[\], int\) Method

Relative Volume: today's volume as a ratio to the average volume of the bars that came before it\. A value of 1 means the bar traded exactly its recent average, above 1 means unusual participation, below 1 means the move is thin\. Because the current bar is excluded from its own baseline, a volume spike shows up at full size instead of being diluted by the average it is compared against\. Read it as a confirmation filter rather than a direction signal: it says how much conviction is behind a price move, not which way\. Breakouts on a high ratio are the ones that tend to follow through; the same breakout near 1 is the one to distrust\.

```csharp
public static TechnicalAnalysis.Functions.RvolResult Rvol(double[] volume, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of preceding bars averaged to form the baseline \(default 20; range 1\.\.100000\)\.

#### Returns
[RvolResult](RvolResult.md 'TechnicalAnalysis\.Functions\.RvolResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int)'></a>

## TAMath\.Rvol\(int, int, double\[\], int\) Method

Relative Volume: today's volume as a ratio to the average volume of the bars that came before it\. A value of 1 means the bar traded exactly its recent average, above 1 means unusual participation, below 1 means the move is thin\. Because the current bar is excluded from its own baseline, a volume spike shows up at full size instead of being diluted by the average it is compared against\. Read it as a confirmation filter rather than a direction signal: it says how much conviction is behind a price move, not which way\. Breakouts on a high ratio are the ones that tend to follow through; the same breakout near 1 is the one to distrust\.

```csharp
public static TechnicalAnalysis.Functions.RvolResult Rvol(int startIdx, int endIdx, double[] volume, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of preceding bars averaged to form the baseline \(default 20; range 1\.\.100000\)\.

#### Returns
[RvolResult](RvolResult.md 'TechnicalAnalysis\.Functions\.RvolResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,float[],int)'></a>

## TAMath\.Rvol\(int, int, float\[\], int\) Method

Relative Volume: today's volume as a ratio to the average volume of the bars that came before it\. A value of 1 means the bar traded exactly its recent average, above 1 means unusual participation, below 1 means the move is thin\. Because the current bar is excluded from its own baseline, a volume spike shows up at full size instead of being diluted by the average it is compared against\. Read it as a confirmation filter rather than a direction signal: it says how much conviction is behind a price move, not which way\. Breakouts on a high ratio are the ones that tend to follow through; the same breakout near 1 is the one to distrust\.

```csharp
public static TechnicalAnalysis.Functions.RvolResult Rvol(int startIdx, int endIdx, float[] volume, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,float[],int).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Rvol(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of preceding bars averaged to form the baseline \(default 20; range 1\.\.100000\)\.

#### Returns
[RvolResult](RvolResult.md 'TechnicalAnalysis\.Functions\.RvolResult')  
The values, from the bar `BegIdx`\.