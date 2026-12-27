#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## EriResult Class

The result of [Eri\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.Eri.md#TechnicalAnalysis.Functions.TAMath.Eri(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Eri\(int, int, double\[\], double\[\], double\[\], int\)')\.

```csharp
public record EriResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.EriResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → EriResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[EriResult](EriResult.md 'TechnicalAnalysis\.Functions\.EriResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [EriResult\(RetCode, int, int, double\[\], double\[\]\)](EriResult.EriResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.EriResult\.EriResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [BearPower](EriResult.BearPower.md 'TechnicalAnalysis\.Functions\.EriResult\.BearPower') | Low minus the EMA of close\. |
| [BullPower](EriResult.BullPower.md 'TechnicalAnalysis\.Functions\.EriResult\.BullPower') | High minus the EMA of close\. |
