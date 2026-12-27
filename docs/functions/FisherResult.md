#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## FisherResult Class

The result of [Fisher\(int, int, double\[\], double\[\], int\)](TAMath.Fisher.md#TechnicalAnalysis.Functions.TAMath.Fisher(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Fisher\(int, int, double\[\], double\[\], int\)')\.

```csharp
public record FisherResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.FisherResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → FisherResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[FisherResult](FisherResult.md 'TechnicalAnalysis\.Functions\.FisherResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [FisherResult\(RetCode, int, int, double\[\], double\[\]\)](FisherResult.FisherResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.FisherResult\.FisherResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [FisherValue](FisherResult.FisherValue.md 'TechnicalAnalysis\.Functions\.FisherResult\.FisherValue') | Fisher Transform value\. |
| [Trigger](FisherResult.Trigger.md 'TechnicalAnalysis\.Functions\.FisherResult\.Trigger') | Fisher value of the previous bar\. |
