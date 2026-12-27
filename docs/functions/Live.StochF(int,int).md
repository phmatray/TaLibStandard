#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.StochF\(int, int\) Method

Fast stochastic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StochF\.

```csharp
public static TechnicalAnalysis.Functions.LiveIndicator<TechnicalAnalysis.Functions.LiveBar,(double K,double D)> StochF(int fastKPeriod=5, int fastDPeriod=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.StochF(int,int).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of %K \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.StochF(int,int).fastDPeriod'></a>

`fastDPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars that smooth %D \(from 1 to 100000\)\.

#### Returns
[TechnicalAnalysis\.Functions\.LiveIndicator&lt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[LiveBar](LiveBar.md 'TechnicalAnalysis\.Functions\.LiveBar')[,](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
A number of bars is out of its range\.