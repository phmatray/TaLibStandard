#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[LiveIndicator&lt;TInput,TOutput&gt;](LiveIndicator_TInput,TOutput_.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>')

## LiveIndicator\<TInput,TOutput\>\.Peek\(TInput\) Method

Gives the value at a bar that is still forming, without adding it\. Call it again each time the bar changes\.

```csharp
public abstract TOutput Peek(TInput input);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.Peek(TInput).input'></a>

`input` [TInput](LiveIndicator_TInput,TOutput_.md#TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.TInput 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.TInput')

The bar as it is now\.

#### Returns
[TOutput](LiveIndicator_TInput,TOutput_.md#TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.TOutput 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.TOutput')  
What [Update\(TInput\)](LiveIndicator_TInput,TOutput_.Update(TInput).md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.Update\(TInput\)') would return\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
A number is not finite\.