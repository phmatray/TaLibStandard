#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common').[IndicatorResult](IndicatorResult.md 'TechnicalAnalysis\.Common\.IndicatorResult')

## IndicatorResult\.Align\(double\[\]\) Method

Places an output of this result on the bars of the input: the value of bar `i` is at index `i`\.

```csharp
public double[] Align(double[] output);
```
#### Parameters

<a name='TechnicalAnalysis.Common.IndicatorResult.Align(double[]).output'></a>

`output` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An output of this result, such as `Real`\.

#### Returns
[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A new array, with [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') for each bar that has no value\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The array is too short to be an output of this result\.