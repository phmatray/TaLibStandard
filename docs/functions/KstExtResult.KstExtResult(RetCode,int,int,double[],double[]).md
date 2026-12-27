#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[KstExtResult](KstExtResult.md 'TechnicalAnalysis\.Functions\.KstExtResult')

## KstExtResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public KstExtResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] kst, double[] kstSignal);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.KstExtResult.KstExtResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.KstExtResult.KstExtResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.KstExtResult.KstExtResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.KstExtResult.KstExtResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).kst'></a>

`kst` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Know Sure Thing line\.

<a name='TechnicalAnalysis.Functions.KstExtResult.KstExtResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).kstSignal'></a>

`kstSignal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Signal line: MA of the line\.