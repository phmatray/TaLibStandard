#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[WaveTrendResult](WaveTrendResult.md 'TechnicalAnalysis\.Functions\.WaveTrendResult')

## WaveTrendResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public WaveTrendResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] wt1, double[] wt2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.WaveTrendResult.WaveTrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.WaveTrendResult.WaveTrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.WaveTrendResult.WaveTrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.WaveTrendResult.WaveTrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).wt1'></a>

`wt1` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

WaveTrend oscillator line\.

<a name='TechnicalAnalysis.Functions.WaveTrendResult.WaveTrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).wt2'></a>

`wt2` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Simple average of the oscillator line\.