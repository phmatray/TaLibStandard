#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.SarExt\(double, double, double, double, double, double, double, double\) Method

Parabolic stop and reverse with its options for each side, negative for a short position\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SarExt\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,double> SarExt(double startValue=0.0, double offsetOnReverse=0.0, double accelerationInitLong=0.02, double accelerationLong=0.02, double accelerationMaxLong=0.2, double accelerationInitShort=0.02, double accelerationShort=0.02, double accelerationMaxShort=0.2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).startValue'></a>

`startValue` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The first stop: above 0 for a long position, below 0 for a short one, 0 to find out\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).offsetOnReverse'></a>

`offsetOnReverse` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

How far to move the stop when the position turns, as a part of it, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).accelerationInitLong'></a>

`accelerationInitLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The first acceleration of a long position, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).accelerationLong'></a>

`accelerationLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The step of that acceleration, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).accelerationMaxLong'></a>

`accelerationMaxLong` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The highest acceleration of a long position, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).accelerationInitShort'></a>

`accelerationInitShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The first acceleration of a short position, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).accelerationShort'></a>

`accelerationShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The step of that acceleration, 0 or more\.

<a name='TechnicalAnalysis.Functions.Live.SarExt(double,double,double,double,double,double,double,double).accelerationMaxShort'></a>

`accelerationMaxShort` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')

The highest acceleration of a short position, 0 or more\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.