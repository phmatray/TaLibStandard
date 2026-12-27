#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## UlcerResult Class

The result of [Ulcer\(int, int, double\[\], int\)](TAMath.Ulcer.md#TechnicalAnalysis.Functions.TAMath.Ulcer(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Ulcer\(int, int, double\[\], int\)')\.

```csharp
public record UlcerResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.UlcerResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → UlcerResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[UlcerResult](UlcerResult.md 'TechnicalAnalysis\.Functions\.UlcerResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [UlcerResult\(RetCode, int, int, double\[\]\)](UlcerResult.UlcerResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.UlcerResult\.UlcerResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](UlcerResult.Real.md 'TechnicalAnalysis\.Functions\.UlcerResult\.Real') | Root mean square of the percent drawdowns from the window's running peak\. |
