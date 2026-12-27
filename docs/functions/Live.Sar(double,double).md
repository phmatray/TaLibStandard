#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Sar\(double, double\) Method

Parabolic stop and reverse\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Sar\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,double> Sar(double acceleration=0.02, double maximum=0.2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Sar(double,double).acceleration'></a>

`acceleration` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The step of the acceleration, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.Sar(double,double).maximum'></a>

`maximum` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The highest acceleration, 0 or more\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.