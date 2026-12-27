#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[CeResult](CeResult.md 'TechnicalAnalysis\.Functions\.CeResult')

## CeResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public CeResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] realLong, double[] realShort);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.CeResult.CeResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.CeResult.CeResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.CeResult.CeResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.CeResult.CeResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).realLong'></a>

`realLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Highest high less the multiple of the Average True Range; the stop for a long position\.

<a name='TechnicalAnalysis.Functions.CeResult.CeResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).realShort'></a>

`realShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Lowest low plus the multiple of the Average True Range; the stop for a short position\.