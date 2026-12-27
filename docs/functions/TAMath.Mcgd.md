#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Mcgd Method

| Overloads | |
| :--- | :--- |
| [Mcgd\(double\[\], int\)](TAMath.Mcgd.md#TechnicalAnalysis.Functions.TAMath.Mcgd(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Mcgd\(double\[\], int\)') | McGinley Dynamic \(John R\. McGinley, Jr\.\): a moving average whose speed adjusts to the market\. Each bar closes a fraction `1 / (N * (x/MD)^4)` of the gap to the price: less than `RMA`'s `1/N` while the price is above the line, more while it is below, so the line tracks falling prices faster than rising ones\. McGinley suggests a period of about 60% of the simple moving average being emulated: a Dynamic of 12 to follow a 20\-bar average\. |
| [Mcgd\(int, int, double\[\], int\)](TAMath.Mcgd.md#TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Mcgd\(int, int, double\[\], int\)') | McGinley Dynamic \(John R\. McGinley, Jr\.\): a moving average whose speed adjusts to the market\. Each bar closes a fraction `1 / (N * (x/MD)^4)` of the gap to the price: less than `RMA`'s `1/N` while the price is above the line, more while it is below, so the line tracks falling prices faster than rising ones\. McGinley suggests a period of about 60% of the simple moving average being emulated: a Dynamic of 12 to follow a 20\-bar average\. |
| [Mcgd\(int, int, float\[\], int\)](TAMath.Mcgd.md#TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Mcgd\(int, int, float\[\], int\)') | McGinley Dynamic \(John R\. McGinley, Jr\.\): a moving average whose speed adjusts to the market\. Each bar closes a fraction `1 / (N * (x/MD)^4)` of the gap to the price: less than `RMA`'s `1/N` while the price is above the line, more while it is below, so the line tracks falling prices faster than rising ones\. McGinley suggests a period of about 60% of the simple moving average being emulated: a Dynamic of 12 to follow a 20\-bar average\. |

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(double[],int)'></a>

## TAMath\.Mcgd\(double\[\], int\) Method

McGinley Dynamic \(John R\. McGinley, Jr\.\): a moving average whose speed adjusts to the market\. Each bar closes a fraction `1 / (N * (x/MD)^4)` of the gap to the price: less than `RMA`'s `1/N` while the price is above the line, more while it is below, so the line tracks falling prices faster than rising ones\. McGinley suggests a period of about 60% of the simple moving average being emulated: a Dynamic of 12 to follow a 20\-bar average\.

```csharp
public static TechnicalAnalysis.Functions.McgdResult Mcgd(double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The N of the step's denominator \(default 14; range 2\.\.100000\)\.

#### Returns
[McgdResult](McgdResult.md 'TechnicalAnalysis\.Functions\.McgdResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,double[],int)'></a>

## TAMath\.Mcgd\(int, int, double\[\], int\) Method

McGinley Dynamic \(John R\. McGinley, Jr\.\): a moving average whose speed adjusts to the market\. Each bar closes a fraction `1 / (N * (x/MD)^4)` of the gap to the price: less than `RMA`'s `1/N` while the price is above the line, more while it is below, so the line tracks falling prices faster than rising ones\. McGinley suggests a period of about 60% of the simple moving average being emulated: a Dynamic of 12 to follow a 20\-bar average\.

```csharp
public static TechnicalAnalysis.Functions.McgdResult Mcgd(int startIdx, int endIdx, double[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The N of the step's denominator \(default 14; range 2\.\.100000\)\.

#### Returns
[McgdResult](McgdResult.md 'TechnicalAnalysis\.Functions\.McgdResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,float[],int)'></a>

## TAMath\.Mcgd\(int, int, float\[\], int\) Method

McGinley Dynamic \(John R\. McGinley, Jr\.\): a moving average whose speed adjusts to the market\. Each bar closes a fraction `1 / (N * (x/MD)^4)` of the gap to the price: less than `RMA`'s `1/N` while the price is above the line, more while it is below, so the line tracks falling prices faster than rising ones\. McGinley suggests a period of about 60% of the simple moving average being emulated: a Dynamic of 12 to follow a 20\-bar average\.

```csharp
public static TechnicalAnalysis.Functions.McgdResult Mcgd(int startIdx, int endIdx, float[] real, int timePeriod=14);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Data on which to compute the average\.

<a name='TechnicalAnalysis.Functions.TAMath.Mcgd(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The N of the step's denominator \(default 14; range 2\.\.100000\)\.

#### Returns
[McgdResult](McgdResult.md 'TechnicalAnalysis\.Functions\.McgdResult')  
The values, from the bar `BegIdx`\.