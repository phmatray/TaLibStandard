#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[GatorResult](GatorResult.md 'TechnicalAnalysis\.Functions\.GatorResult')

## GatorResult\(RetCode, int, int, double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public GatorResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] upper, double[] lower);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.GatorResult.GatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.GatorResult.GatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.GatorResult.GatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.GatorResult.GatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).upper'></a>

`upper` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Gap between the Jaw and the Teeth, zero or above\.

<a name='TechnicalAnalysis.Functions.GatorResult.GatorResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[]).lower'></a>

`lower` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Gap between the Teeth and the Lips, zero or below\.