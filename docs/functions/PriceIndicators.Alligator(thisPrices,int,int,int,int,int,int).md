#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators')

## PriceIndicators\.Alligator\(this Prices, int, int, int, int, int, int\) Method

Alligator, for each bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Alligator\.

```csharp
public static (double[] Jaw,double[] Teeth,double[] Lips) Alligator(this TechnicalAnalysis.Common.Prices prices, int jawPeriod=13, int jawShift=8, int teethPeriod=8, int teethShift=5, int lipsPeriod=5, int lipsShift=3);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).prices'></a>

`prices` [TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')

The bars\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).jawPeriod'></a>

`jawPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the jaw's smoothed moving average \(default 13; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).jawShift'></a>

`jawShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the jaw \(default 8; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).teethPeriod'></a>

`teethPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the teeth's smoothed moving average \(default 8; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).teethShift'></a>

`teethShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the teeth \(default 5; range 0\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).lipsPeriod'></a>

`lipsPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Number of bars in the lips' smoothed moving average \(default 5; range 1\.\.100000\)\.

<a name='TechnicalAnalysis.Functions.PriceIndicators.Alligator(thisTechnicalAnalysis.Common.Prices,int,int,int,int,int,int).lipsShift'></a>

`lipsShift` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Bars ahead of the computing bar at which a chart draws the lips \(default 3; range 0\.\.100000\)\.

#### Returns
[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')  
One value for each bar, in each output\.