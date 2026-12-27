#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Kc\(int, int, double\) Method

Keltner channels\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kc\.

```csharp
public static TechnicalAnalysis.Functions.LiveIndicator<TechnicalAnalysis.Functions.LiveBar,(double Upper,double Middle,double Lower)> Kc(int timePeriod=20, int atrPeriod=10, double nbDev=2.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Kc(int,int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the average \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Kc(int,int,double).atrPeriod'></a>

`atrPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the average true range \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Kc(int,int,double).nbDev'></a>

`nbDev` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The number of average ranges between the average and a band\.

#### Returns
[TechnicalAnalysis\.Functions\.LiveIndicator&lt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[LiveBar](LiveBar.md 'TechnicalAnalysis\.Functions\.LiveBar')[,](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
A number of bars is out of its range\.