#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[SupertrendResult](SupertrendResult.md 'TechnicalAnalysis\.Functions\.SupertrendResult')

## SupertrendResult\(RetCode, int, int, double\[\], int\[\]\) Constructor

Creates the result\.

```csharp
public SupertrendResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] supertrendValue, int[] trend);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.SupertrendResult.SupertrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.SupertrendResult.SupertrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.SupertrendResult.SupertrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.SupertrendResult.SupertrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).supertrendValue'></a>

`supertrendValue` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The SuperTrend line: the band the trend is currently riding\.

<a name='TechnicalAnalysis.Functions.SupertrendResult.SupertrendResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).trend'></a>

`trend` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Trend direction: \+1 while the trend rides the lower band, \-1 while it rides the upper one\.