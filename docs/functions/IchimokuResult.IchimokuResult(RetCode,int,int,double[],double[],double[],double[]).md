#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[IchimokuResult](IchimokuResult.md 'TechnicalAnalysis\.Functions\.IchimokuResult')

## IchimokuResult\(RetCode, int, int, double\[\], double\[\], double\[\], double\[\]\) Constructor

Creates the result\.

```csharp
public IchimokuResult(TechnicalAnalysis.Common.RetCode retCode, int begIdx, int nbElement, double[] tenkanSen, double[] kijunSen, double[] senkouSpanA, double[] senkouSpanB);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).retCode'></a>

`retCode` [TechnicalAnalysis\.Common\.RetCode](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.retcode 'TechnicalAnalysis\.Common\.RetCode')

Whether the calculation succeeded\.

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).begIdx'></a>

`begIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The bar of the first value\.

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).nbElement'></a>

`nbElement` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of values\.

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).tenkanSen'></a>

`tenkanSen` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Conversion line\.

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).kijunSen'></a>

`kijunSen` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Base line\.

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).senkouSpanA'></a>

`senkouSpanA` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

First leading span, drawn ahead by the base period\.

<a name='TechnicalAnalysis.Functions.IchimokuResult.IchimokuResult(TechnicalAnalysis.Common.RetCode,int,int,double[],double[],double[],double[]).senkouSpanB'></a>

`senkouSpanB` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Second leading span, drawn ahead by the base period\.