#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[KvoResult](KvoResult.md 'TechnicalAnalysis\.Functions\.KvoResult')

## KvoResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public KvoResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] kvo, double[] kvoSignal);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.KvoResult.KvoResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.KvoResult.KvoResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.KvoResult.KvoResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.KvoResult.KvoResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).kvo'></a>

`kvo` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Klinger Volume Oscillator\.

<a name='TechnicalAnalysis.Functions.KvoResult.KvoResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).kvoSignal'></a>

`kvoSignal` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Trigger line, an exponential average of the oscillator\.