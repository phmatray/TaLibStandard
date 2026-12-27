#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AoResult Class

The result of [Ao\(int, int, double\[\], double\[\], int, int\)](TAMath.Ao.md#TechnicalAnalysis.Functions.TAMath.Ao(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ao\(int, int, double\[\], double\[\], int, int\)')\.

```csharp
public record AoResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AoResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AoResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AoResult](AoResult.md 'TechnicalAnalysis\.Functions\.AoResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AoResult\(RetCode, int, int, double\[\]\)](AoResult.AoResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.AoResult\.AoResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](AoResult.Real.md 'TechnicalAnalysis\.Functions\.AoResult\.Real') | Spread between the two moving averages, centred on zero\. |
