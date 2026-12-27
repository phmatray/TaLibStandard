#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common').[Prices](Prices.md 'TechnicalAnalysis\.Common\.Prices')

## Prices\.From\<T\>\(IEnumerable\<T\>, Func\<T,decimal\>, Func\<T,decimal\>, Func\<T,decimal\>, Func\<T,decimal\>, Func\<T,decimal\>\) Method

Reads the bars from your own type\.

```csharp
public static TechnicalAnalysis.Common.Prices From<T>(System.Collections.Generic.IEnumerable<T> bars, System.Func<T,decimal> open, System.Func<T,decimal> high, System.Func<T,decimal> low, System.Func<T,decimal> close, System.Func<T,decimal>? volume=null);
```
#### Type parameters

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T'></a>

`T`

The type of a bar\.
#### Parameters

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).bars'></a>

`bars` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[T](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md#TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)\.T')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The bars, oldest first\.

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).open'></a>

`open` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[T](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md#TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)\.T')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Decimal](https://learn.microsoft.com/en-us/dotnet/api/system.decimal 'System\.Decimal')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Gives the first price of a bar\.

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).high'></a>

`high` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[T](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md#TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)\.T')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Decimal](https://learn.microsoft.com/en-us/dotnet/api/system.decimal 'System\.Decimal')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Gives the highest price of a bar\.

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).low'></a>

`low` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[T](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md#TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)\.T')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Decimal](https://learn.microsoft.com/en-us/dotnet/api/system.decimal 'System\.Decimal')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Gives the lowest price of a bar\.

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).close'></a>

`close` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[T](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md#TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)\.T')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Decimal](https://learn.microsoft.com/en-us/dotnet/api/system.decimal 'System\.Decimal')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Gives the last price of a bar\.

<a name='TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).volume'></a>

`volume` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[T](Prices.From_T_(IEnumerable_T_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_,Func_T,decimal_).md#TechnicalAnalysis.Common.Prices.From_T_(System.Collections.Generic.IEnumerable_T_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_,System.Func_T,decimal_).T 'TechnicalAnalysis\.Common\.Prices\.From\<T\>\(System\.Collections\.Generic\.IEnumerable\<T\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>, System\.Func\<T,decimal\>\)\.T')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Decimal](https://learn.microsoft.com/en-us/dotnet/api/system.decimal 'System\.Decimal')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

Gives the volume of a bar, if it is known\.

#### Returns
[Prices](Prices.md 'TechnicalAnalysis\.Common\.Prices')  
The bars\.