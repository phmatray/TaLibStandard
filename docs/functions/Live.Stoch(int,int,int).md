#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Stoch\(int, int, int\) Method

Slow stochastic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Stoch\.

```csharp
public static TechnicalAnalysis.Functions.LiveIndicator<TechnicalAnalysis.Functions.LiveBar,(double K,double D)> Stoch(int fastKPeriod=5, int slowKPeriod=3, int slowDPeriod=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Stoch(int,int,int).fastKPeriod'></a>

`fastKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the raw %K \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Stoch(int,int,int).slowKPeriod'></a>

`slowKPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars that smooth %K \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Stoch(int,int,int).slowDPeriod'></a>

`slowDPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars that smooth %D \(from 1 to 100000\)\.

#### Returns
[TechnicalAnalysis\.Functions\.LiveIndicator&lt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[LiveBar](LiveBar.md 'TechnicalAnalysis\.Functions\.LiveBar')[,](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
A number of bars is out of its range\.