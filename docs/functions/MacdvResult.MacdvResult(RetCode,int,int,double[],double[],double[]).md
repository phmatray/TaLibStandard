#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[MacdvResult](MacdvResult.md 'TechnicalAnalysis\.Functions\.MacdvResult')

## MacdvResult\(RetCode, int, int, double\[\], double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public MacdvResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] macdv, double[] macdvSignal, double[] macdvHist);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.MacdvResult.MacdvResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.MacdvResult.MacdvResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.MacdvResult.MacdvResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.MacdvResult.MacdvResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).macdv'></a>

`macdv` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Fast EMA minus slow EMA, divided by the Average True Range, times 100\.

<a name='TechnicalAnalysis.Functions.MacdvResult.MacdvResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).macdvSignal'></a>

`macdvSignal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

EMA of the MACD\-V line\.

<a name='TechnicalAnalysis.Functions.MacdvResult.MacdvResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[]).macdvHist'></a>

`macdvHist` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

MACD\-V minus signal line\.