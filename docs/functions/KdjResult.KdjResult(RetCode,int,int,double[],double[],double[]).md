#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[KdjResult](KdjResult.md 'TechnicalAnalysis\.Functions\.KdjResult')

## KdjResult\(RetCode, int, int, double\[\], double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public KdjResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] k, double[] d, double[] j);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.KdjResult.KdjResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.KdjResult.KdjResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.KdjResult.KdjResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.KdjResult.KdjResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).k'></a>

`k` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Raw stochastic smoothed by SlowK\_Period MA\.

<a name='TechnicalAnalysis.Functions.KdjResult.KdjResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).d'></a>

`d` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Signal line: K smoothed by SlowD\_Period MA\.

<a name='TechnicalAnalysis.Functions.KdjResult.KdjResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).j'></a>

`j` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Divergence line, three parts K less two parts D\.