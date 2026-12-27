#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Gator\(int, int, int, int, int, int\) Method

Gator oscillator of Williams\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Gator\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,(double Upper,double Lower)> Gator(int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Gator(int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the jaw \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Gator(int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars by which the jaw is shifted \(from 0 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Gator(int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the teeth \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Gator(int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars by which the teeth are shifted \(from 0 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Gator(int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars of the lips \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Gator(int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars by which the lips are shifted \(from 0 to 100000\)\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.