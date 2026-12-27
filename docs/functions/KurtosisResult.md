#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## KurtosisResult Class

The result of [Kurtosis\(int, int, double\[\], int\)](TAMath.Kurtosis.md#TechnicalAnalysis.Functions.TAMath.Kurtosis(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Kurtosis\(int, int, double\[\], int\)')\.

```csharp
public record KurtosisResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.KurtosisResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → KurtosisResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[KurtosisResult](KurtosisResult.md 'TechnicalAnalysis\.Functions\.KurtosisResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [KurtosisResult\(RetCode, int, int, double\[\]\)](KurtosisResult.KurtosisResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.KurtosisResult\.KurtosisResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](KurtosisResult.Real.md 'TechnicalAnalysis\.Functions\.KurtosisResult\.Real') | Excess kurtosis of the trailing window, or NaN where the window has no spread\. |
