#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[AlligatorResult](AlligatorResult.md 'TechnicalAnalysis\.Functions\.AlligatorResult')

## AlligatorResult\(RetCode, int, int, double\[\], double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public AlligatorResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] jaw, double[] teeth, double[] lips);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.AlligatorResult.AlligatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.AlligatorResult.AlligatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.AlligatorResult.AlligatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.AlligatorResult.AlligatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).jaw'></a>

`jaw` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Jaw: the slowest line, drawn ahead by the jaw shift\.

<a name='TechnicalAnalysis.Functions.AlligatorResult.AlligatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).teeth'></a>

`teeth` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Teeth: the middle line, drawn ahead by the teeth shift\.

<a name='TechnicalAnalysis.Functions.AlligatorResult.AlligatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).lips'></a>

`lips` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Lips: the fastest line, drawn ahead by the lips shift\.