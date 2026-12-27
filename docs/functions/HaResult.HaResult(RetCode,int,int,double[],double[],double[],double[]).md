#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[HaResult](HaResult.md 'TechnicalAnalysis\.Functions\.HaResult')

## HaResult\(RetCode, int, int, double\[\], double\[\], double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public HaResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] haOpen, double[] haHigh, double[] haLow, double[] haClose);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).haOpen'></a>

`haOpen` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Heikin\-Ashi open\.

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).haHigh'></a>

`haHigh` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Heikin\-Ashi high\.

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).haLow'></a>

`haLow` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Heikin\-Ashi low\.

<a name='TechnicalAnalysis.Functions.HaResult.HaResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).haClose'></a>

`haClose` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Heikin\-Ashi close\.