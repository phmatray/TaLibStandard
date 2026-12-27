#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[SmiResult](SmiResult.md 'TechnicalAnalysis\.Functions\.SmiResult')

## SmiResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public SmiResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] smi, double[] smiSignal);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.SmiResult.SmiResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.SmiResult.SmiResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.SmiResult.SmiResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.SmiResult.SmiResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).smi'></a>

`smi` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Stochastic Momentum Index, \-100 to \+100\.

<a name='TechnicalAnalysis.Functions.SmiResult.SmiResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).smiSignal'></a>

`smiSignal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Exponential average of the SMI line\.