#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.BollingerBands\(int, double, double\) Method

Bollinger bands, around a simple moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.BollingerBands\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<double,(double Upper,double Middle,double Lower)> BollingerBands(int timePeriod=5, double nbDevUp=2.0, double nbDevDn=2.0);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.BollingerBands(int,double,double).timePeriod'></a>

`timePeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the window \(from 2 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.BollingerBands(int,double,double).nbDevUp'></a>

`nbDevUp` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The number of deviations up to the upper band\.

<a name='TechnicalAnalysis.Functions.Live.BollingerBands(int,double,double).nbDevDn'></a>

`nbDevDn` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The number of deviations down to the lower band\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
A number of bars is out of its range\.