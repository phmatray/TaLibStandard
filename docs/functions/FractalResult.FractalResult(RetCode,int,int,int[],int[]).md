#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[FractalResult](FractalResult.md 'TechnicalAnalysis\.Functions\.FractalResult')

## FractalResult\(RetCode, int, int, int\[\], int\[\]\) Constructor

Creates the result\.

```csharp
public FractalResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, int[] swingHigh, int[] swingLow);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.FractalResult.FractalResult(TechnicalAnalysis.Common.RetCode,int,int,int[],int[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.FractalResult.FractalResult(TechnicalAnalysis.Common.RetCode,int,int,int[],int[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.FractalResult.FractalResult(TechnicalAnalysis.Common.RetCode,int,int,int[],int[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.FractalResult.FractalResult(TechnicalAnalysis.Common.RetCode,int,int,int[],int[]).swingHigh'></a>

`swingHigh` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

100 when the bar `rightBars` back is a strict swing high, 0 otherwise\.

<a name='TechnicalAnalysis.Functions.FractalResult.FractalResult(TechnicalAnalysis.Common.RetCode,int,int,int[],int[]).swingLow'></a>

`swingLow` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

100 when the bar `rightBars` back is a strict swing low, 0 otherwise\.