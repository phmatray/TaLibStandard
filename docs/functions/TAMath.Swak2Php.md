#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Swak2Php Method

| Overloads | |
| :--- | :--- |
| [Swak2Php\(double\[\], int\)](TAMath.Swak2Php.md#TechnicalAnalysis.Functions.TAMath.Swak2Php(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Swak2Php\(double\[\], int\)') | The two\-pole high\-pass row of John Ehlers' Swiss Army Knife filter: the same double real pole the Gaussian and Butterworth rows use, with a detrending numerator instead of a smoothing one\. It removes what is slower than the cutoff period and rolls off twice as steeply as the one\-pole row\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trend returns its departure from itself\. Against `TA_SWAK_HP` the difference is the slope of the transition: the second pole buys a sharper separation between what is kept and what is removed\. |
| [Swak2Php\(int, int, double\[\], int\)](TAMath.Swak2Php.md#TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Swak2Php\(int, int, double\[\], int\)') | The two\-pole high\-pass row of John Ehlers' Swiss Army Knife filter: the same double real pole the Gaussian and Butterworth rows use, with a detrending numerator instead of a smoothing one\. It removes what is slower than the cutoff period and rolls off twice as steeply as the one\-pole row\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trend returns its departure from itself\. Against `TA_SWAK_HP` the difference is the slope of the transition: the second pole buys a sharper separation between what is kept and what is removed\. |
| [Swak2Php\(int, int, float\[\], int\)](TAMath.Swak2Php.md#TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Swak2Php\(int, int, float\[\], int\)') | The two\-pole high\-pass row of John Ehlers' Swiss Army Knife filter: the same double real pole the Gaussian and Butterworth rows use, with a detrending numerator instead of a smoothing one\. It removes what is slower than the cutoff period and rolls off twice as steeply as the one\-pole row\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trend returns its departure from itself\. Against `TA_SWAK_HP` the difference is the slope of the transition: the second pole buys a sharper separation between what is kept and what is removed\. |

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(double[],int)'></a>

## TAMath\.Swak2Php\(double\[\], int\) Method

The two\-pole high\-pass row of John Ehlers' Swiss Army Knife filter: the same double real pole the Gaussian and Butterworth rows use, with a detrending numerator instead of a smoothing one\. It removes what is slower than the cutoff period and rolls off twice as steeply as the one\-pole row\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trend returns its departure from itself\. Against `TA_SWAK_HP` the difference is the slope of the transition: the second pole buys a sharper separation between what is kept and what is removed\.

```csharp
public static TechnicalAnalysis.Functions.Swak2PhpResult Swak2Php(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to detrend; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; cycles longer than it are removed, cycles shorter pass \(default 20; range 2\.\.10000\)\.

#### Returns
[Swak2PhpResult](Swak2PhpResult.md 'TechnicalAnalysis\.Functions\.Swak2PhpResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,double[],int)'></a>

## TAMath\.Swak2Php\(int, int, double\[\], int\) Method

The two\-pole high\-pass row of John Ehlers' Swiss Army Knife filter: the same double real pole the Gaussian and Butterworth rows use, with a detrending numerator instead of a smoothing one\. It removes what is slower than the cutoff period and rolls off twice as steeply as the one\-pole row\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trend returns its departure from itself\. Against `TA_SWAK_HP` the difference is the slope of the transition: the second pole buys a sharper separation between what is kept and what is removed\.

```csharp
public static TechnicalAnalysis.Functions.Swak2PhpResult Swak2Php(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to detrend; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; cycles longer than it are removed, cycles shorter pass \(default 20; range 2\.\.10000\)\.

#### Returns
[Swak2PhpResult](Swak2PhpResult.md 'TechnicalAnalysis\.Functions\.Swak2PhpResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,float[],int)'></a>

## TAMath\.Swak2Php\(int, int, float\[\], int\) Method

The two\-pole high\-pass row of John Ehlers' Swiss Army Knife filter: the same double real pole the Gaussian and Butterworth rows use, with a detrending numerator instead of a smoothing one\. It removes what is slower than the cutoff period and rolls off twice as steeply as the one\-pole row\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trend returns its departure from itself\. Against `TA_SWAK_HP` the difference is the slope of the transition: the second pole buys a sharper separation between what is kept and what is removed\.

```csharp
public static TechnicalAnalysis.Functions.Swak2PhpResult Swak2Php(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to detrend; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.Swak2Php(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; cycles longer than it are removed, cycles shorter pass \(default 20; range 2\.\.10000\)\.

#### Returns
[Swak2PhpResult](Swak2PhpResult.md 'TechnicalAnalysis\.Functions\.Swak2PhpResult')  
The values, from the bar `BegIdx`\.