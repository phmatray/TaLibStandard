#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[EriResult](EriResult.md 'TechnicalAnalysis\.Functions\.EriResult')

## EriResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public EriResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] bullPower, double[] bearPower);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.EriResult.EriResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.EriResult.EriResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.EriResult.EriResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.EriResult.EriResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).bullPower'></a>

`bullPower` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

High minus the EMA of close\.

<a name='TechnicalAnalysis.Functions.EriResult.EriResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).bearPower'></a>

`bearPower` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Low minus the EMA of close\.