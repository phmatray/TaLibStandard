#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Crsi Method

| Overloads | |
| :--- | :--- |
| [Crsi\(double\[\], int, int, int\)](TAMath.Crsi.md#TechnicalAnalysis.Functions.TAMath.Crsi(double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Crsi\(double\[\], int, int, int\)') | Connors RSI: a 0 to 100 oscillator, the plain average of three short\-term momentum readings on that same scale\. The first is Wilder's RSI of the closes over `timePeriod` bars\. The second is an RSI over `streakPeriod` bars of the up/down streak, the signed length of the current run of higher or lower closes \(\+3 after three higher closes in a row, \-2 after two lower ones\); an unchanged close resets the streak to 0\. The third is the percent rank of the bar's one\-bar return, \(close \- previous close\) / previous close, among the `rankPeriod` returns before it: the percentage of them strictly below it\. High readings mark a short\-term overbought market and low readings an oversold one\. |
| [Crsi\(int, int, double\[\], int, int, int\)](TAMath.Crsi.md#TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Crsi\(int, int, double\[\], int, int, int\)') | Connors RSI: a 0 to 100 oscillator, the plain average of three short\-term momentum readings on that same scale\. The first is Wilder's RSI of the closes over `timePeriod` bars\. The second is an RSI over `streakPeriod` bars of the up/down streak, the signed length of the current run of higher or lower closes \(\+3 after three higher closes in a row, \-2 after two lower ones\); an unchanged close resets the streak to 0\. The third is the percent rank of the bar's one\-bar return, \(close \- previous close\) / previous close, among the `rankPeriod` returns before it: the percentage of them strictly below it\. High readings mark a short\-term overbought market and low readings an oversold one\. |
| [Crsi\(int, int, float\[\], int, int, int\)](TAMath.Crsi.md#TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Crsi\(int, int, float\[\], int, int, int\)') | Connors RSI: a 0 to 100 oscillator, the plain average of three short\-term momentum readings on that same scale\. The first is Wilder's RSI of the closes over `timePeriod` bars\. The second is an RSI over `streakPeriod` bars of the up/down streak, the signed length of the current run of higher or lower closes \(\+3 after three higher closes in a row, \-2 after two lower ones\); an unchanged close resets the streak to 0\. The third is the percent rank of the bar's one\-bar return, \(close \- previous close\) / previous close, among the `rankPeriod` returns before it: the percentage of them strictly below it\. High readings mark a short\-term overbought market and low readings an oversold one\. |

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(double[],int,int,int)'></a>

## TAMath\.Crsi\(double\[\], int, int, int\) Method

Connors RSI: a 0 to 100 oscillator, the plain average of three short\-term momentum readings on that same scale\. The first is Wilder's RSI of the closes over `timePeriod` bars\. The second is an RSI over `streakPeriod` bars of the up/down streak, the signed length of the current run of higher or lower closes \(\+3 after three higher closes in a row, \-2 after two lower ones\); an unchanged close resets the streak to 0\. The third is the percent rank of the bar's one\-bar return, \(close \- previous close\) / previous close, among the `rankPeriod` returns before it: the percentage of them strictly below it\. High readings mark a short\-term overbought market and low readings an oversold one\.

```csharp
public static TechnicalAnalysis.Functions.CrsiResult Crsi(double[] real, int timePeriod=3, int streakPeriod=2, int rankPeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(double[],int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(double[],int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the closes \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(double[],int,int,int).streakPeriod'></a>

`streakPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the up/down streak \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(double[],int,int,int).rankPeriod'></a>

`rankPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of earlier one\-bar returns each return is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[CrsiResult](CrsiResult.md 'TechnicalAnalysis\.Functions\.CrsiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int)'></a>

## TAMath\.Crsi\(int, int, double\[\], int, int, int\) Method

Connors RSI: a 0 to 100 oscillator, the plain average of three short\-term momentum readings on that same scale\. The first is Wilder's RSI of the closes over `timePeriod` bars\. The second is an RSI over `streakPeriod` bars of the up/down streak, the signed length of the current run of higher or lower closes \(\+3 after three higher closes in a row, \-2 after two lower ones\); an unchanged close resets the streak to 0\. The third is the percent rank of the bar's one\-bar return, \(close \- previous close\) / previous close, among the `rankPeriod` returns before it: the percentage of them strictly below it\. High readings mark a short\-term overbought market and low readings an oversold one\.

```csharp
public static TechnicalAnalysis.Functions.CrsiResult Crsi(int startIdx, int endIdx, double[] real, int timePeriod=3, int streakPeriod=2, int rankPeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the closes \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int).streakPeriod'></a>

`streakPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the up/down streak \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int).rankPeriod'></a>

`rankPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of earlier one\-bar returns each return is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[CrsiResult](CrsiResult.md 'TechnicalAnalysis\.Functions\.CrsiResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int)'></a>

## TAMath\.Crsi\(int, int, float\[\], int, int, int\) Method

Connors RSI: a 0 to 100 oscillator, the plain average of three short\-term momentum readings on that same scale\. The first is Wilder's RSI of the closes over `timePeriod` bars\. The second is an RSI over `streakPeriod` bars of the up/down streak, the signed length of the current run of higher or lower closes \(\+3 after three higher closes in a row, \-2 after two lower ones\); an unchanged close resets the streak to 0\. The third is the percent rank of the bar's one\-bar return, \(close \- previous close\) / previous close, among the `rankPeriod` returns before it: the percentage of them strictly below it\. High readings mark a short\-term overbought market and low readings an oversold one\.

```csharp
public static TechnicalAnalysis.Functions.CrsiResult Crsi(int startIdx, int endIdx, float[] real, int timePeriod=3, int streakPeriod=2, int rankPeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price series\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the closes \(default 3; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int).streakPeriod'></a>

`streakPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the RSI of the up/down streak \(default 2; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Crsi(int,int,float[],int,int,int).rankPeriod'></a>

`rankPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of earlier one\-bar returns each return is ranked against \(default 100; range 2\.\.10000\)\.

#### Returns
[CrsiResult](CrsiResult.md 'TechnicalAnalysis\.Functions\.CrsiResult')  
The values, from the bar `BegIdx`\.