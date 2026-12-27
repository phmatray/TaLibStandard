#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Fractal\(int, int\) Method

Fractals of Williams: 100 at the bar that confirms a high or a low, else 0\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Fractal\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,(int High,int Low)> Fractal(int leftBars=2, int rightBars=2);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Fractal(int,int).leftBars'></a>

`leftBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars before the extreme \(from 1 to 100000\)\.

<a name='TechnicalAnalysis.Functions.Live.Fractal(int,int).rightBars'></a>

`rightBars` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bars that confirm it \(from 1 to 100000\)\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
An option is out of its range\.