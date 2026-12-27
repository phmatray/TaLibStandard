#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common').[LiveIndicator&lt;TInput,TOutput&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Common\.LiveIndicator\<TInput,TOutput\>')

## LiveIndicator\<TInput,TOutput\>\.Value Property

Gets the value at the last bar given to [Update\(TInput\)](LiveIndicator_TInput,TOutput_.Update(TInput).md 'TechnicalAnalysis\.Common\.LiveIndicator\<TInput,TOutput\>\.Update\(TInput\)'): [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') until there are enough bars, or 0 for a pattern\.

```csharp
public TOutput Value { get; }
```

#### Property Value
[TOutput](LiveIndicator_TInput,TOutput_.md#TechnicalAnalysis.Common.LiveIndicator_TInput,TOutput_.TOutput 'TechnicalAnalysis\.Common\.LiveIndicator\<TInput,TOutput\>\.TOutput')