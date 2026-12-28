#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Rvir\(int, int\) Method

Relative volatility index of the highs and the lows\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rvir\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,double> Rvir(int timePeriod=14, int stdDevPeriod=10);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Rvir(int,int).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the window \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Rvir(int,int).stdDevPeriod'></a>

`stdDevPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the standard deviation \(from 2 to 100000\)\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.