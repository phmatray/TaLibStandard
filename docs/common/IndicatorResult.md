#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common')

## IndicatorResult Class

Represents an abstract base class for technical indicators\.

```csharp
public abstract record IndicatorResult : System.IEquatable<TechnicalAnalysis.Common.IndicatorResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → IndicatorResult

Derived  
↳ [CandleIndicatorResult](CandleIndicatorResult.md 'TechnicalAnalysis\.Common\.CandleIndicatorResult')  
↳ [DualOutputResult](DualOutputResult.md 'TechnicalAnalysis\.Common\.DualOutputResult')  
↳ [SingleOutputResult](SingleOutputResult.md 'TechnicalAnalysis\.Common\.SingleOutputResult')  
↳ [TripleOutputResult](TripleOutputResult.md 'TechnicalAnalysis\.Common\.TripleOutputResult')

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[IndicatorResult](IndicatorResult.md 'TechnicalAnalysis\.Common\.IndicatorResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [IndicatorResult\(RetCode, int, int\)](IndicatorResult.IndicatorResult(RetCode,int,int).md 'TechnicalAnalysis\.Common\.IndicatorResult\.IndicatorResult\(TechnicalAnalysis\.Common\.RetCode, int, int\)') | Initializes a new instance of the IndicatorBase class\. |

| Properties | |
| :--- | :--- |
| [BegIdx](IndicatorResult.BegIdx.md 'TechnicalAnalysis\.Common\.IndicatorResult\.BegIdx') | Gets the beginning index of the calculated output series\. |
| [NBElement](IndicatorResult.NBElement.md 'TechnicalAnalysis\.Common\.IndicatorResult\.NBElement') | Gets the number of elements in the calculated output series\. |
| [RetCode](IndicatorResult.RetCode.md 'TechnicalAnalysis\.Common\.IndicatorResult\.RetCode') | Gets the return code indicating the status of the indicator calculation\. |

| Methods | |
| :--- | :--- |
| [Align\(double\[\]\)](IndicatorResult.Align.md#TechnicalAnalysis.Common.IndicatorResult.Align(double[]) 'TechnicalAnalysis\.Common\.IndicatorResult\.Align\(double\[\]\)') | Places an output of this result on the bars of the input: the value of bar `i` is at index `i`\. |
| [Align\(int\[\]\)](IndicatorResult.Align.md#TechnicalAnalysis.Common.IndicatorResult.Align(int[]) 'TechnicalAnalysis\.Common\.IndicatorResult\.Align\(int\[\]\)') | Places an output of this result on the bars of the input: the value of bar `i` is at index `i`\. |
