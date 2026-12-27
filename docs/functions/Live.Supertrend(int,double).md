#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Supertrend\(int, double\) Method

Supertrend: the line, and 1 above it or \-1 below\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Supertrend\.

```csharp
public static TechnicalAnalysis.Functions.LiveIndicator<TechnicalAnalysis.Functions.LiveBar,(double Value,int Trend)> Supertrend(int timePeriod=10, double multiplier=3.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Supertrend(int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the average true range \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Supertrend(int,double).multiplier'></a>

`multiplier` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The number of average ranges between the price and the line\.

#### Returns
[TechnicalAnalysis\.Functions\.LiveIndicator&lt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[LiveBar](LiveBar.md 'TechnicalAnalysis\.Functions\.LiveBar')[,](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
A number of bars is out of its range\.