#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[AccBandsResult](AccBandsResult.md 'TechnicalAnalysis\.Functions\.AccBandsResult')

## AccBandsResult\(RetCode, int, int, double\[\], double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public AccBandsResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] realUpperBand, double[] realMiddleBand, double[] realLowerBand);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.AccBandsResult.AccBandsResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.AccBandsResult.AccBandsResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.AccBandsResult.AccBandsResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.AccBandsResult.AccBandsResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).realUpperBand'></a>

`realUpperBand` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

SMA of the range\-scaled high band\.

<a name='TechnicalAnalysis.Functions.AccBandsResult.AccBandsResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).realMiddleBand'></a>

`realMiddleBand` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

SMA of the close\.

<a name='TechnicalAnalysis.Functions.AccBandsResult.AccBandsResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).realLowerBand'></a>

`realLowerBand` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

SMA of the range\-scaled low band\.