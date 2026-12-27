#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## UlcerRollResult Class

The result of [UlcerRoll\(int, int, double\[\], int\)](TAMath.UlcerRoll.md#TechnicalAnalysis.Functions.TAMath.UlcerRoll(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.UlcerRoll\(int, int, double\[\], int\)')\.

```csharp
public record UlcerRollResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.UlcerRollResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → UlcerRollResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[UlcerRollResult](UlcerRollResult.md 'TechnicalAnalysis\.Functions\.UlcerRollResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [UlcerRollResult\(RetCode, int, int, double\[\]\)](UlcerRollResult.UlcerRollResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.UlcerRollResult\.UlcerRollResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](UlcerRollResult.Real.md 'TechnicalAnalysis\.Functions\.UlcerRollResult\.Real') | Root mean square of the percent drawdowns from the rolling high\. |
