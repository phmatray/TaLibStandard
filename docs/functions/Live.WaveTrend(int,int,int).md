#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.WaveTrend\(int, int, int\) Method

WaveTrend oscillator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.WaveTrend\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,(double Wave,double Signal)> WaveTrend(int channelPeriod=10, int averagePeriod=21, int signalPeriod=4);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.WaveTrend(int,int,int).channelPeriod'></a>

`channelPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the channel \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.WaveTrend(int,int,int).averagePeriod'></a>

`averagePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the average \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.WaveTrend(int,int,int).signalPeriod'></a>

`signalPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the signal \(from 1 to 100000\)\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.