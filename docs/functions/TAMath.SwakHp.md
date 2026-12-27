#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.SwakHp Method

| Overloads | |
| :--- | :--- |
| [SwakHp\(double\[\], int\)](TAMath.SwakHp.md#TechnicalAnalysis.Functions.TAMath.SwakHp(double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakHp\(double\[\], int\)') | The high\-pass row of John Ehlers' Swiss Army Knife filter: a one\-pole detrender that removes what is slower than the cutoff period and keeps what is faster\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trending one returns the trend's departure from itself rather than its level\. That is the point of a detrender: what remains is the cyclic part of the series, centred on zero, which can then be measured or compared across instruments whose price levels differ by orders of magnitude\. The alpha is the cutoff\-period one\. Ehlers notes that it "is computed exactly the same as it is for the EMA", meaning the same construction, not `TA_EMA`'s `2/(n+1)`\. |
| [SwakHp\(int, int, double\[\], int\)](TAMath.SwakHp.md#TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakHp\(int, int, double\[\], int\)') | The high\-pass row of John Ehlers' Swiss Army Knife filter: a one\-pole detrender that removes what is slower than the cutoff period and keeps what is faster\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trending one returns the trend's departure from itself rather than its level\. That is the point of a detrender: what remains is the cyclic part of the series, centred on zero, which can then be measured or compared across instruments whose price levels differ by orders of magnitude\. The alpha is the cutoff\-period one\. Ehlers notes that it "is computed exactly the same as it is for the EMA", meaning the same construction, not `TA_EMA`'s `2/(n+1)`\. |
| [SwakHp\(int, int, float\[\], int\)](TAMath.SwakHp.md#TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,float[],int) 'TechnicalAnalysis\.Functions\.TAMath\.SwakHp\(int, int, float\[\], int\)') | The high\-pass row of John Ehlers' Swiss Army Knife filter: a one\-pole detrender that removes what is slower than the cutoff period and keeps what is faster\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trending one returns the trend's departure from itself rather than its level\. That is the point of a detrender: what remains is the cyclic part of the series, centred on zero, which can then be measured or compared across instruments whose price levels differ by orders of magnitude\. The alpha is the cutoff\-period one\. Ehlers notes that it "is computed exactly the same as it is for the EMA", meaning the same construction, not `TA_EMA`'s `2/(n+1)`\. |

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(double[],int)'></a>

## TAMath\.SwakHp\(double\[\], int\) Method

The high\-pass row of John Ehlers' Swiss Army Knife filter: a one\-pole detrender that removes what is slower than the cutoff period and keeps what is faster\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trending one returns the trend's departure from itself rather than its level\. That is the point of a detrender: what remains is the cyclic part of the series, centred on zero, which can then be measured or compared across instruments whose price levels differ by orders of magnitude\. The alpha is the cutoff\-period one\. Ehlers notes that it "is computed exactly the same as it is for the EMA", meaning the same construction, not `TA_EMA`'s `2/(n+1)`\.

```csharp
public static TechnicalAnalysis.Functions.SwakHpResult SwakHp(double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to detrend; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; cycles longer than it are removed, cycles shorter pass \(default 20; range 5\.\.100000\)\.

#### Returns
[SwakHpResult](SwakHpResult.md 'TechnicalAnalysis\.Functions\.SwakHpResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,double[],int)'></a>

## TAMath\.SwakHp\(int, int, double\[\], int\) Method

The high\-pass row of John Ehlers' Swiss Army Knife filter: a one\-pole detrender that removes what is slower than the cutoff period and keeps what is faster\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trending one returns the trend's departure from itself rather than its level\. That is the point of a detrender: what remains is the cyclic part of the series, centred on zero, which can then be measured or compared across instruments whose price levels differ by orders of magnitude\. The alpha is the cutoff\-period one\. Ehlers notes that it "is computed exactly the same as it is for the EMA", meaning the same construction, not `TA_EMA`'s `2/(n+1)`\.

```csharp
public static TechnicalAnalysis.Functions.SwakHpResult SwakHp(int startIdx, int endIdx, double[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,double[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,double[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,double[],int).real'></a>

`real` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to detrend; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,double[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; cycles longer than it are removed, cycles shorter pass \(default 20; range 5\.\.100000\)\.

#### Returns
[SwakHpResult](SwakHpResult.md 'TechnicalAnalysis\.Functions\.SwakHpResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,float[],int)'></a>

## TAMath\.SwakHp\(int, int, float\[\], int\) Method

The high\-pass row of John Ehlers' Swiss Army Knife filter: a one\-pole detrender that removes what is slower than the cutoff period and keeps what is faster\. Read it as an oscillator, not as price\. Its DC gain is 0, so a flat market returns zero and a trending one returns the trend's departure from itself rather than its level\. That is the point of a detrender: what remains is the cyclic part of the series, centred on zero, which can then be measured or compared across instruments whose price levels differ by orders of magnitude\. The alpha is the cutoff\-period one\. Ehlers notes that it "is computed exactly the same as it is for the EMA", meaning the same construction, not `TA_EMA`'s `2/(n+1)`\.

```csharp
public static TechnicalAnalysis.Functions.SwakHpResult SwakHp(int startIdx, int endIdx, float[] real, int timePeriod=20);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,float[],int).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,float[],int).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,float[],int).real'></a>

`real` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The series to detrend; Ehlers' default is the bar midpoint `(H+L)/2`, which the caller passes as `TA_MEDPRICE` output\.

<a name='TechnicalAnalysis.Functions.TAMath.SwakHp(int,int,float[],int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Cutoff period; cycles longer than it are removed, cycles shorter pass \(default 20; range 5\.\.100000\)\.

#### Returns
[SwakHpResult](SwakHpResult.md 'TechnicalAnalysis\.Functions\.SwakHpResult')  
The values, from the bar `BegIdx`\.