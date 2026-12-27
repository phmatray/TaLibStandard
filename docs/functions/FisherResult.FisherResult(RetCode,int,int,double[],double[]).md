#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[FisherResult](FisherResult.md 'TechnicalAnalysis\.Functions\.FisherResult')

## FisherResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public FisherResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] fisherValue, double[] trigger);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.FisherResult.FisherResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.FisherResult.FisherResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.FisherResult.FisherResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.FisherResult.FisherResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).fisherValue'></a>

`fisherValue` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Fisher Transform value\.

<a name='TechnicalAnalysis.Functions.FisherResult.FisherResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).trigger'></a>

`trigger` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Fisher value of the previous bar\.