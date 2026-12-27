#### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md 'Atypical\.TechnicalAnalysis\.Common')
### [TechnicalAnalysis\.Common](Atypical.TechnicalAnalysis.Common.md#TechnicalAnalysis.Common 'TechnicalAnalysis\.Common')

## LiveBar Struct

One bar of a market, for the indicators that advance one bar at a time\.

```csharp
public readonly record struct LiveBar : System.IEquatable<TechnicalAnalysis.Common.LiveBar>
```

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[LiveBar](LiveBar.md 'TechnicalAnalysis\.Common\.LiveBar')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [LiveBar\(double, double, double, double, double\)](LiveBar.LiveBar(double,double,double,double,double).md 'TechnicalAnalysis\.Common\.LiveBar\.LiveBar\(double, double, double, double, double\)') | One bar of a market, for the indicators that advance one bar at a time\. |

| Properties | |
| :--- | :--- |
| [Close](LiveBar.Close.md 'TechnicalAnalysis\.Common\.LiveBar\.Close') | The last price\. |
| [High](LiveBar.High.md 'TechnicalAnalysis\.Common\.LiveBar\.High') | The highest price\. |
| [Low](LiveBar.Low.md 'TechnicalAnalysis\.Common\.LiveBar\.Low') | The lowest price\. |
| [Open](LiveBar.Open.md 'TechnicalAnalysis\.Common\.LiveBar\.Open') | The first price\. |
| [Volume](LiveBar.Volume.md 'TechnicalAnalysis\.Common\.LiveBar\.Volume') | The volume, if the indicator needs it\. |
