#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common').[IndicatorResult](IndicatorResult.md 'TechnicalAnalysis\.Common\.IndicatorResult')

## IndicatorResult\.Align Method

| Overloads | |
| :--- | :--- |
| [Align\(double\[\]\)](IndicatorResult.Align.md#TechnicalAnalysis.Common.IndicatorResult.Align(double[]) 'TechnicalAnalysis\.Common\.IndicatorResult\.Align\(double\[\]\)') | Places an output of this result on the bars of the input: the value of bar `i` is at index `i`\. |
| [Align\(int\[\]\)](IndicatorResult.Align.md#TechnicalAnalysis.Common.IndicatorResult.Align(int[]) 'TechnicalAnalysis\.Common\.IndicatorResult\.Align\(int\[\]\)') | Places an output of this result on the bars of the input: the value of bar `i` is at index `i`\. |

<a name='TechnicalAnalysis.Common.IndicatorResult.Align(double[])'></a>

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

<a name='TechnicalAnalysis.Common.IndicatorResult.Align(int[])'></a>

## IndicatorResult\.Align\(int\[\]\) Method

Places an output of this result on the bars of the input: the value of bar `i` is at index `i`\.

```csharp
public int[] Align(int[] output);
```
#### Parameters

<a name='TechnicalAnalysis.Common.IndicatorResult.Align(int[]).output'></a>

`output` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

An output of this result, such as `Integers`\.

#### Returns
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')  
A new array, with 0 for each bar that has no value\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The array is too short to be an output of this result\.