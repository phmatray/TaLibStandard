#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[LiveIndicator&lt;TInput,TOutput&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')

## LiveIndicator\<TInput,TOutput\>\.Update\(TInput\) Method

Adds a closed bar\.

```csharp
public abstract TOutput Update(TInput input);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.Update(TInput).input'></a>

`input` [TInput](LiveIndicator_TInput,TOutput_.md#TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.TInput 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.TInput')

The bar that follows the last one\.

#### Returns
[TOutput](LiveIndicator_TInput,TOutput_.md#TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.TOutput 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.TOutput')  
The value at this bar: [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') until there are enough bars\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
A number is not finite\. The bar does not count, and the indicator is as before\.