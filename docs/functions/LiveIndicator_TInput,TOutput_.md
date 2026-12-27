#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## LiveIndicator\<TInput,TOutput\> Class

An indicator that advances one bar at a time\. [Live](Live.md 'TechnicalAnalysis\.Functions\.Live') creates them\.

```csharp
public abstract class LiveIndicator<TInput,TOutput>
```
#### Type parameters

<a name='TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.TInput'></a>

`TInput`

What it reads of a bar: a price, or a [LiveBar](LiveBar.md 'TechnicalAnalysis\.Functions\.LiveBar')\.

<a name='TechnicalAnalysis.Functions.LiveIndicator_TInput,TOutput_.TOutput'></a>

`TOutput`

Its value at a bar\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → LiveIndicator\<TInput,TOutput\>

### Remarks
An indicator is not made for several threads at once, [Peek\(TInput\)](LiveIndicator_TInput,TOutput_.Peek(TInput).md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.Peek\(TInput\)') included\.

| Properties | |
| :--- | :--- |
| [Value](LiveIndicator_TInput,TOutput_.Value.md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.Value') | Gets the value at the last bar given to [Update\(TInput\)](LiveIndicator_TInput,TOutput_.Update(TInput).md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.Update\(TInput\)'): [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN') until there are enough bars\. |

| Methods | |
| :--- | :--- |
| [Peek\(TInput\)](LiveIndicator_TInput,TOutput_.Peek(TInput).md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.Peek\(TInput\)') | Gives the value at a bar that is still forming, without adding it\. Call it again each time the bar changes\. |
| [Update\(TInput\)](LiveIndicator_TInput,TOutput_.Update(TInput).md 'TechnicalAnalysis\.Functions\.LiveIndicator\<TInput,TOutput\>\.Update\(TInput\)') | Adds a closed bar\. |
