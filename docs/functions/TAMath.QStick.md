#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.QStick Method

| Overloads | |
| :--- | :--- |
| [QStick\(double\[\], double\[\], int\)](TAMath.QStick.md#TechnicalAnalysis.Functions.TAMath.QStick(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.QStick\(double\[\], double\[\], int\)') | Tushar Chande and Stanley Kroll's Qstick \(\<i\>The New Technical Trader\</i\>, 1994\): a simple moving average of the candle body, close minus open\. It measures how bullish or bearish the bodies have been over the window, independently of the wicks — above zero the bodies closed up on balance, below zero they closed down, and the zero\-line crossings are the signal\. |
| [QStick\(int, int, double\[\], double\[\], int\)](TAMath.QStick.md#TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.QStick\(int, int, double\[\], double\[\], int\)') | Tushar Chande and Stanley Kroll's Qstick \(\<i\>The New Technical Trader\</i\>, 1994\): a simple moving average of the candle body, close minus open\. It measures how bullish or bearish the bodies have been over the window, independently of the wicks — above zero the bodies closed up on balance, below zero they closed down, and the zero\-line crossings are the signal\. |
| [QStick\(int, int, float\[\], float\[\], int\)](TAMath.QStick.md#TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.QStick\(int, int, float\[\], float\[\], int\)') | Tushar Chande and Stanley Kroll's Qstick \(\<i\>The New Technical Trader\</i\>, 1994\): a simple moving average of the candle body, close minus open\. It measures how bullish or bearish the bodies have been over the window, independently of the wicks — above zero the bodies closed up on balance, below zero they closed down, and the zero\-line crossings are the signal\. |

<a name='TechnicalAnalysis.Functions.TAMath.QStick(double[],double[],int)'></a>

## TAMath\.QStick\(double\[\], double\[\], int\) Method

Tushar Chande and Stanley Kroll's Qstick \(\<i\>The New Technical Trader\</i\>, 1994\): a simple moving average of the candle body, close minus open\. It measures how bullish or bearish the bodies have been over the window, independently of the wicks — above zero the bodies closed up on balance, below zero they closed down, and the zero\-line crossings are the signal\.

```csharp
public static TechnicalAnalysis.Functions.QStickResult QStick(double[] open, double[] close, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.QStick(double[],double[],int).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars averaged\. Default 10, matching Tulip Indicators and pandas\-ta\-classic\. Other packages differ: TraderEvolution documents 1, and AmiBroker community code commonly uses 8 \(default 10; range 1\.\.100000\)\.

#### Returns
[QStickResult](QStickResult.md 'TechnicalAnalysis\.Functions\.QStickResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int)'></a>

## TAMath\.QStick\(int, int, double\[\], double\[\], int\) Method

Tushar Chande and Stanley Kroll's Qstick \(\<i\>The New Technical Trader\</i\>, 1994\): a simple moving average of the candle body, close minus open\. It measures how bullish or bearish the bodies have been over the window, independently of the wicks — above zero the bodies closed up on balance, below zero they closed down, and the zero\-line crossings are the signal\.

```csharp
public static TechnicalAnalysis.Functions.QStickResult QStick(int startIdx, int endIdx, double[] open, double[] close, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars averaged\. Default 10, matching Tulip Indicators and pandas\-ta\-classic\. Other packages differ: TraderEvolution documents 1, and AmiBroker community code commonly uses 8 \(default 10; range 1\.\.100000\)\.

#### Returns
[QStickResult](QStickResult.md 'TechnicalAnalysis\.Functions\.QStickResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int)'></a>

## TAMath\.QStick\(int, int, float\[\], float\[\], int\) Method

Tushar Chande and Stanley Kroll's Qstick \(\<i\>The New Technical Trader\</i\>, 1994\): a simple moving average of the candle body, close minus open\. It measures how bullish or bearish the bodies have been over the window, independently of the wicks — above zero the bodies closed up on balance, below zero they closed down, and the zero\-line crossings are the signal\.

```csharp
public static TechnicalAnalysis.Functions.QStickResult QStick(int startIdx, int endIdx, float[] open, float[] close, int timePeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int).open'></a>

`open` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Open price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.QStick(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars averaged\. Default 10, matching Tulip Indicators and pandas\-ta\-classic\. Other packages differ: TraderEvolution documents 1, and AmiBroker community code commonly uses 8 \(default 10; range 1\.\.100000\)\.

#### Returns
[QStickResult](QStickResult.md 'TechnicalAnalysis\.Functions\.QStickResult')  
The values, from the bar `BegIdx`\.