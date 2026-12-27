#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Kc Method

| Overloads | |
| :--- | :--- |
| [Kc\(double\[\], double\[\], double\[\], int, int, double\)](TAMath.Kc.md#TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Kc\(double\[\], double\[\], double\[\], int, int, double\)') | Keltner Channels: three overlap lines around price\. The centre line is an exponential moving average of the typical price; the outer bands sit a multiple of the Average True Range above and below it\. The band width tracks volatility, so the channel widens in fast markets and narrows in quiet ones\. |
| [Kc\(int, int, double\[\], double\[\], double\[\], int, int, double\)](TAMath.Kc.md#TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Kc\(int, int, double\[\], double\[\], double\[\], int, int, double\)') | Keltner Channels: three overlap lines around price\. The centre line is an exponential moving average of the typical price; the outer bands sit a multiple of the Average True Range above and below it\. The band width tracks volatility, so the channel widens in fast markets and narrows in quiet ones\. |
| [Kc\(int, int, float\[\], float\[\], float\[\], int, int, double\)](TAMath.Kc.md#TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Kc\(int, int, float\[\], float\[\], float\[\], int, int, double\)') | Keltner Channels: three overlap lines around price\. The centre line is an exponential moving average of the typical price; the outer bands sit a multiple of the Average True Range above and below it\. The band width tracks volatility, so the channel widens in fast markets and narrows in quiet ones\. |

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double)'></a>

## TAMath\.Kc\(double\[\], double\[\], double\[\], int, int, double\) Method

Keltner Channels: three overlap lines around price\. The centre line is an exponential moving average of the typical price; the outer bands sit a multiple of the Average True Range above and below it\. The band width tracks volatility, so the channel widens in fast markets and narrows in quiet ones\.

```csharp
public static TechnicalAnalysis.Functions.KcResult Kc(double[] high, double[] low, double[] close, int timePeriod=20, int atrPeriod=10, double nbDev=2.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the typical price moving average \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double).atrPeriod'></a>

`atrPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(double[],double[],double[],int,int,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range \(default 2\)\.

#### Returns
[KcResult](KcResult.md 'TechnicalAnalysis\.Functions\.KcResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double)'></a>

## TAMath\.Kc\(int, int, double\[\], double\[\], double\[\], int, int, double\) Method

Keltner Channels: three overlap lines around price\. The centre line is an exponential moving average of the typical price; the outer bands sit a multiple of the Average True Range above and below it\. The band width tracks volatility, so the channel widens in fast markets and narrows in quiet ones\.

```csharp
public static TechnicalAnalysis.Functions.KcResult Kc(int startIdx, int endIdx, double[] high, double[] low, double[] close, int timePeriod=20, int atrPeriod=10, double nbDev=2.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the typical price moving average \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).atrPeriod'></a>

`atrPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,double[],double[],double[],int,int,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range \(default 2\)\.

#### Returns
[KcResult](KcResult.md 'TechnicalAnalysis\.Functions\.KcResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double)'></a>

## TAMath\.Kc\(int, int, float\[\], float\[\], float\[\], int, int, double\) Method

Keltner Channels: three overlap lines around price\. The centre line is an exponential moving average of the typical price; the outer bands sit a multiple of the Average True Range above and below it\. The band width tracks volatility, so the channel widens in fast markets and narrows in quiet ones\.

```csharp
public static TechnicalAnalysis.Functions.KcResult Kc(int startIdx, int endIdx, float[] high, float[] low, float[] close, int timePeriod=20, int atrPeriod=10, double nbDev=2.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).close'></a>

`close` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Close price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the typical price moving average \(default 20; range 2\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).atrPeriod'></a>

`atrPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Smoothing period of the Average True Range \(default 10; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Kc(int,int,float[],float[],float[],int,int,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

Multiplier applied to the Average True Range \(default 2\)\.

#### Returns
[KcResult](KcResult.md 'TechnicalAnalysis\.Functions\.KcResult')  
The values, from the bar `BegIdx`\.