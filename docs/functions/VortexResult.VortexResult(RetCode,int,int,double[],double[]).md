#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[VortexResult](VortexResult.md 'TechnicalAnalysis\.Functions\.VortexResult')

## VortexResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public VortexResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] plusVI, double[] minusVI);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.VortexResult.VortexResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.VortexResult.VortexResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.VortexResult.VortexResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.VortexResult.VortexResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).plusVI'></a>

`plusVI` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Positive vortex line \(\+VI\)

<a name='TechnicalAnalysis.Functions.VortexResult.VortexResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).minusVI'></a>

`minusVI` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Negative vortex line \(−VI\)