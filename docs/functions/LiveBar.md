#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## LiveBar Struct

One bar of a market, for the indicators of [Live](Live.md 'TechnicalAnalysis\.Functions\.Live')\.

```csharp
public readonly record struct LiveBar : System.IEquatable<TechnicalAnalysis.Functions.LiveBar>
```

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[LiveBar](LiveBar.md 'TechnicalAnalysis\.Functions\.LiveBar')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [LiveBar\(double, double, double, double, double\)](LiveBar.LiveBar(double,double,double,double,double).md 'TechnicalAnalysis\.Functions\.LiveBar\.LiveBar\(double, double, double, double, double\)') | One bar of a market, for the indicators of [Live](Live.md 'TechnicalAnalysis\.Functions\.Live')\. |

| Properties | |
| :--- | :--- |
| [Close](LiveBar.Close.md 'TechnicalAnalysis\.Functions\.LiveBar\.Close') | The last price\. |
| [High](LiveBar.High.md 'TechnicalAnalysis\.Functions\.LiveBar\.High') | The highest price\. |
| [Low](LiveBar.Low.md 'TechnicalAnalysis\.Functions\.LiveBar\.Low') | The lowest price\. |
| [Open](LiveBar.Open.md 'TechnicalAnalysis\.Functions\.LiveBar\.Open') | The first price\. |
| [Volume](LiveBar.Volume.md 'TechnicalAnalysis\.Functions\.LiveBar\.Volume') | The volume, if the indicator needs it\. |
