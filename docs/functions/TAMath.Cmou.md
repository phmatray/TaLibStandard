#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Cmou Method

| Overloads | |
| :--- | :--- |
| [Cmou\(double\[\], int\)](TAMath.Cmou.md#TechnicalAnalysis.Functions.TAMath.Cmou(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmou\(double\[\], int\)') | Chande Momentum Oscillator: Tushar Chande's original momentum oscillator, computed from \<b\>plain moving\-window sums\</b\> of the up\-moves and down\-moves over the period\. Bounded in \[\-100,\+100\]; positive = net upward momentum, negative = net downward\. CMOU is the version as defined by Chande in his book \<i\>The New Technical Trader\</i\> \(1994\), and is the more common implementation used by TradingView \(`ta.cmo`\) and pandas\-ta's default\. See [CMO](https://ta-lib.org/functions/cmo 'https://ta\-lib\.org/functions/cmo') for a smoothed variant of CMOU\. |
| [Cmou\(int, int, double\[\], int\)](TAMath.Cmou.md#TechnicalAnalysis.Functions.TAMath.Cmou(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmou\(int, int, double\[\], int\)') | Chande Momentum Oscillator: Tushar Chande's original momentum oscillator, computed from \<b\>plain moving\-window sums\</b\> of the up\-moves and down\-moves over the period\. Bounded in \[\-100,\+100\]; positive = net upward momentum, negative = net downward\. CMOU is the version as defined by Chande in his book \<i\>The New Technical Trader\</i\> \(1994\), and is the more common implementation used by TradingView \(`ta.cmo`\) and pandas\-ta's default\. See [CMO](https://ta-lib.org/functions/cmo 'https://ta\-lib\.org/functions/cmo') for a smoothed variant of CMOU\. |
| [Cmou\(int, int, float\[\], int\)](TAMath.Cmou.md#TechnicalAnalysis.Functions.TAMath.Cmou(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Cmou\(int, int, float\[\], int\)') | Chande Momentum Oscillator: Tushar Chande's original momentum oscillator, computed from \<b\>plain moving\-window sums\</b\> of the up\-moves and down\-moves over the period\. Bounded in \[\-100,\+100\]; positive = net upward momentum, negative = net downward\. CMOU is the version as defined by Chande in his book \<i\>The New Technical Trader\</i\> \(1994\), and is the more common implementation used by TradingView \(`ta.cmo`\) and pandas\-ta's default\. See [CMO](https://ta-lib.org/functions/cmo 'https://ta\-lib\.org/functions/cmo') for a smoothed variant of CMOU\. |

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(double[],int)'></a>

## TAMath\.Cmou\(double\[\], int\) Method

Chande Momentum Oscillator: Tushar Chande's original momentum oscillator, computed from \<b\>plain moving\-window sums\</b\> of the up\-moves and down\-moves over the period\. Bounded in \[\-100,\+100\]; positive = net upward momentum, negative = net downward\. CMOU is the version as defined by Chande in his book \<i\>The New Technical Trader\</i\> \(1994\), and is the more common implementation used by TradingView \(`ta.cmo`\) and pandas\-ta's default\. See [CMO](https://ta-lib.org/functions/cmo 'https://ta\-lib\.org/functions/cmo') for a smoothed variant of CMOU\.

```csharp
public static TechnicalAnalysis.Functions.CmouResult Cmou(double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes summed \(default 14; range 2\.\.100000\)\.

#### Returns
[CmouResult](CmouResult.md 'TechnicalAnalysis\.Functions\.CmouResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,double[],int)'></a>

## TAMath\.Cmou\(int, int, double\[\], int\) Method

Chande Momentum Oscillator: Tushar Chande's original momentum oscillator, computed from \<b\>plain moving\-window sums\</b\> of the up\-moves and down\-moves over the period\. Bounded in \[\-100,\+100\]; positive = net upward momentum, negative = net downward\. CMOU is the version as defined by Chande in his book \<i\>The New Technical Trader\</i\> \(1994\), and is the more common implementation used by TradingView \(`ta.cmo`\) and pandas\-ta's default\. See [CMO](https://ta-lib.org/functions/cmo 'https://ta\-lib\.org/functions/cmo') for a smoothed variant of CMOU\.

```csharp
public static TechnicalAnalysis.Functions.CmouResult Cmou(int startIdx, int endIdx, double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes summed \(default 14; range 2\.\.100000\)\.

#### Returns
[CmouResult](CmouResult.md 'TechnicalAnalysis\.Functions\.CmouResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,float[],int)'></a>

## TAMath\.Cmou\(int, int, float\[\], int\) Method

Chande Momentum Oscillator: Tushar Chande's original momentum oscillator, computed from \<b\>plain moving\-window sums\</b\> of the up\-moves and down\-moves over the period\. Bounded in \[\-100,\+100\]; positive = net upward momentum, negative = net downward\. CMOU is the version as defined by Chande in his book \<i\>The New Technical Trader\</i\> \(1994\), and is the more common implementation used by TradingView \(`ta.cmo`\) and pandas\-ta's default\. See [CMO](https://ta-lib.org/functions/cmo 'https://ta\-lib\.org/functions/cmo') for a smoothed variant of CMOU\.

```csharp
public static TechnicalAnalysis.Functions.CmouResult Cmou(int startIdx, int endIdx, float[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Source price/value series\.

<a name='TechnicalAnalysis.Functions.TAMath.Cmou(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of trailing price changes summed \(default 14; range 2\.\.100000\)\.

#### Returns
[CmouResult](CmouResult.md 'TechnicalAnalysis\.Functions\.CmouResult')  
The values, from the bar `BegIdx`\.