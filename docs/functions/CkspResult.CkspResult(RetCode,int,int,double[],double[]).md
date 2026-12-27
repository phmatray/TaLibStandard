#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[CkspResult](CkspResult.md 'TechnicalAnalysis\.Functions\.CkspResult')

## CkspResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public CkspResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] highStop, double[] lowStop);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.CkspResult.CkspResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.CkspResult.CkspResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.CkspResult.CkspResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.CkspResult.CkspResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).highStop'></a>

`highStop` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Highest of the recent first high stops; usually plotted as the short stop\.

<a name='TechnicalAnalysis.Functions.CkspResult.CkspResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).lowStop'></a>

`lowStop` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Lowest of the recent first low stops; usually plotted as the long stop\.