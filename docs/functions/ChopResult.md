#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## ChopResult Class

The result of [Chop\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.Chop.md#TechnicalAnalysis.Functions.TAMath.Chop(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Chop\(int, int, double\[\], double\[\], double\[\], int\)')\.

```csharp
public record ChopResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.ChopResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → ChopResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[ChopResult](ChopResult.md 'TechnicalAnalysis\.Functions\.ChopResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [ChopResult\(RetCode, int, int, double\[\]\)](ChopResult.ChopResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.ChopResult\.ChopResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](ChopResult.Real.md 'TechnicalAnalysis\.Functions\.ChopResult\.Real') | Choppiness Index value\. |
