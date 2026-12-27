#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common').[Prices](Prices.md 'TechnicalAnalysis\.Common\.Prices')

## Prices Constructors

| Overloads | |
| :--- | :--- |
| [Prices\(double\[\]\)](Prices.Prices.md#TechnicalAnalysis.Common.Prices.Prices(double[]) 'TechnicalAnalysis\.Common\.Prices\.Prices\(double\[\]\)') | Bars of which only one price is known\. A function that needs another one throws\. |
| [Prices\(double\[\], double\[\], double\[\], double\[\], double\[\]\)](Prices.Prices.md#TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]) 'TechnicalAnalysis\.Common\.Prices\.Prices\(double\[\], double\[\], double\[\], double\[\], double\[\]\)') | Bars with their four prices\. The arrays are not copied\. |

<a name='TechnicalAnalysis.Common.Prices.Prices(double[])'></a>

## Prices\(double\[\]\) Constructor

Bars of which only one price is known\. A function that needs another one throws\.

```csharp
public Prices(double[] close);
```
#### Parameters

<a name='TechnicalAnalysis.Common.Prices.Prices(double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The price of each bar, or any other series\.

<a name='TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[])'></a>

## Prices\(double\[\], double\[\], double\[\], double\[\], double\[\]\) Constructor

Bars with their four prices\. The arrays are not copied\.

```csharp
public Prices(double[] open, double[] high, double[] low, double[] close, double[]? volume=null);
```
#### Parameters

<a name='TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]).open'></a>

`open` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The first price of each bar\.

<a name='TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]).high'></a>

`high` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The highest price of each bar\.

<a name='TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]).low'></a>

`low` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The lowest price of each bar\.

<a name='TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]).close'></a>

`close` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The last price of each bar\.

<a name='TechnicalAnalysis.Common.Prices.Prices(double[],double[],double[],double[],double[]).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

The volume of each bar, if it is known\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The arrays do not all have the same length\.