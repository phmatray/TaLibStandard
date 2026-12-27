#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common')

## Prices Class

The bars of a market, oldest first: the input of every function that is called as `prices.Rsi(14)`\.

```csharp
public sealed class Prices
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Prices

### Remarks
These functions return one value for each bar: index `i` of the output is bar `i`\. A bar without a value,
such as the first ones, holds [System\.Double\.NaN](https://learn.microsoft.com/en-us/dotnet/api/system.double.nan 'System\.Double\.NaN'), for which every comparison is false, or 0 in the outputs of
type [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')\.

| Constructors | |
| :--- | :--- |
| [Prices\(double\[\]\)](Prices.Prices.md#TechnicalAnalysis.Common.Prices.Prices(double[]) 'TechnicalAnalysis\.Common\.Prices\.Prices\(double\[\]\)') | Bars of which only one price is known\. A function that needs another one throws\. |
| [Prices\(double\[\], double\[\], double\[\], double\[\], double\[\]\)](Prices.Prices.md#TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]) 'TechnicalAnalysis\.Common\.Prices\.Prices\(double\[\], double\[\], double\[\], double\[\], double\[\]\)') | Bars with their four prices\. The arrays are not copied\. |

| Properties | |
| :--- | :--- |
| [Close](Prices.Close.md 'TechnicalAnalysis\.Common\.Prices\.Close') | Gets the last price of each bar\. |
| [Count](Prices.Count.md 'TechnicalAnalysis\.Common\.Prices\.Count') | Gets the number of bars\. |
| [High](Prices.High.md 'TechnicalAnalysis\.Common\.Prices\.High') | Gets the highest price of each bar\. |
| [Low](Prices.Low.md 'TechnicalAnalysis\.Common\.Prices\.Low') | Gets the lowest price of each bar\. |
| [Open](Prices.Open.md 'TechnicalAnalysis\.Common\.Prices\.Open') | Gets the first price of each bar\. |
| [Volume](Prices.Volume.md 'TechnicalAnalysis\.Common\.Prices\.Volume') | Gets the volume of each bar\. |

| Methods | |
| :--- | :--- |
| [From&lt;T&gt;\(IEnumerable&lt;T&gt;, Func&lt;T,decimal&gt;, Func&lt;T,decimal&gt;, Func&lt;T,decimal&gt;, Func&lt;T,decimal&gt;, Func&lt;T,decimal&gt;\)](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)') | Reads the bars from your own type\. |
