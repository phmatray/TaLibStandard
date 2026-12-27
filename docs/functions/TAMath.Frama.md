#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Frama Method

| Overloads | |
| :--- | :--- |
| [Frama\(double\[\], double\[\], int\)](TAMath.Frama.md#TechnicalAnalysis.Functions.TAMath.Frama(double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Frama\(double\[\], double\[\], int\)') | Fractal Adaptive Moving Average \(John Ehlers\): an EMA whose smoothing factor adapts each bar to the fractal dimension of the window, estimated from the high\-low ranges of the window and of its two halves\. A straight run gives dimension 1 and the output follows the price; dense congestion gives dimension 2 and very slow smoothing\. |
| [Frama\(int, int, double\[\], double\[\], int\)](TAMath.Frama.md#TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Frama\(int, int, double\[\], double\[\], int\)') | Fractal Adaptive Moving Average \(John Ehlers\): an EMA whose smoothing factor adapts each bar to the fractal dimension of the window, estimated from the high\-low ranges of the window and of its two halves\. A straight run gives dimension 1 and the output follows the price; dense congestion gives dimension 2 and very slow smoothing\. |
| [Frama\(int, int, float\[\], float\[\], int\)](TAMath.Frama.md#TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Frama\(int, int, float\[\], float\[\], int\)') | Fractal Adaptive Moving Average \(John Ehlers\): an EMA whose smoothing factor adapts each bar to the fractal dimension of the window, estimated from the high\-low ranges of the window and of its two halves\. A straight run gives dimension 1 and the output follows the price; dense congestion gives dimension 2 and very slow smoothing\. |

<a name='TechnicalAnalysis.Functions.TAMath.Frama(double[],double[],int)'></a>

## TAMath\.Frama\(double\[\], double\[\], int\) Method

Fractal Adaptive Moving Average \(John Ehlers\): an EMA whose smoothing factor adapts each bar to the fractal dimension of the window, estimated from the high\-low ranges of the window and of its two halves\. A straight run gives dimension 1 and the output follows the price; dense congestion gives dimension 2 and very slow smoothing\.

```csharp
public static TechnicalAnalysis.Functions.FramaResult Frama(double[] high, double[] low, int timePeriod=16);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Frama(double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window, split into two equal halves \(default 16; range 2\.\.100000\)\.

#### Returns
[FramaResult](FramaResult.md 'TechnicalAnalysis\.Functions\.FramaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int)'></a>

## TAMath\.Frama\(int, int, double\[\], double\[\], int\) Method

Fractal Adaptive Moving Average \(John Ehlers\): an EMA whose smoothing factor adapts each bar to the fractal dimension of the window, estimated from the high\-low ranges of the window and of its two halves\. A straight run gives dimension 1 and the output follows the price; dense congestion gives dimension 2 and very slow smoothing\.

```csharp
public static TechnicalAnalysis.Functions.FramaResult Frama(int startIdx, int endIdx, double[] high, double[] low, int timePeriod=16);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,double[],double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window, split into two equal halves \(default 16; range 2\.\.100000\)\.

#### Returns
[FramaResult](FramaResult.md 'TechnicalAnalysis\.Functions\.FramaResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int)'></a>

## TAMath\.Frama\(int, int, float\[\], float\[\], int\) Method

Fractal Adaptive Moving Average \(John Ehlers\): an EMA whose smoothing factor adapts each bar to the fractal dimension of the window, estimated from the high\-low ranges of the window and of its two halves\. A straight run gives dimension 1 and the output follows the price; dense congestion gives dimension 2 and very slow smoothing\.

```csharp
public static TechnicalAnalysis.Functions.FramaResult Frama(int startIdx, int endIdx, float[] high, float[] low, int timePeriod=16);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int).high'></a>

`high` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int).low'></a>

`low` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low price of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Frama(int,int,float[],float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the window, split into two equal halves \(default 16; range 2\.\.100000\)\.

#### Returns
[FramaResult](FramaResult.md 'TechnicalAnalysis\.Functions\.FramaResult')  
The values, from the bar `BegIdx`\.