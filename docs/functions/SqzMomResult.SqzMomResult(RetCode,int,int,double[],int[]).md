#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[SqzMomResult](SqzMomResult.md 'TechnicalAnalysis\.Functions\.SqzMomResult')

## SqzMomResult\(RetCode, int, int, double\[\], int\[\]\) Constructor

Creates the result\.

```csharp
public SqzMomResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] momentum, int[] squeeze);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.SqzMomResult.SqzMomResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.SqzMomResult.SqzMomResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.SqzMomResult.SqzMomResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.SqzMomResult.SqzMomResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).momentum'></a>

`momentum` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Linear regression of the close against the Donchian/SMA anchor\.

<a name='TechnicalAnalysis.Functions.SqzMomResult.SqzMomResult(TechnicalAnalysis.Common.RetCode,int,int,double[],int[]).squeeze'></a>

`squeeze` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Compression level: 3 narrow, 2 normal, 1 wide, \-1 released, 0 otherwise\.