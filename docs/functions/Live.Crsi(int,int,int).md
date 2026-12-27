#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Crsi\(int, int, int\) Method

Relative strength index of Connors\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Crsi\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<double,double> Crsi(int timePeriod=3, int streakPeriod=2, int rankPeriod=100);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Crsi(int,int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the window \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Crsi(int,int,int).streakPeriod'></a>

`streakPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the index of the streaks \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Crsi(int,int,int).rankPeriod'></a>

`rankPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of changes among which the last one is ranked \(from 2 to 10000\)\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.