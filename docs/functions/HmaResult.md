#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## HmaResult Class

The result of [Hma\(int, int, double\[\], int\)](TAMath.Hma.md#TechnicalAnalysis.Functions.TAMath.Hma(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Hma\(int, int, double\[\], int\)')\.

```csharp
public record HmaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.HmaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → HmaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[HmaResult](HmaResult.md 'TechnicalAnalysis\.Functions\.HmaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [HmaResult\(RetCode, int, int, double\[\]\)](HmaResult.HmaResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.HmaResult\.HmaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](HmaResult.Real.md 'TechnicalAnalysis\.Functions\.HmaResult\.Real') | Hull moving average of the input\. |
