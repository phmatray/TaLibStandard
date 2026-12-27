#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.T3\(int, double\) Method

Triple exponential moving average of Tillson\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.T3\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<double,double> T3(int timePeriod=5, double vFactor=0.7);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.T3(int,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the window \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.T3(int,double).vFactor'></a>

`vFactor` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How much of the overshoot to keep, from 0 to 1\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.