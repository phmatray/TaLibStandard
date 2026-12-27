#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## VwmaResult Class

The result of [Vwma\(int, int, double\[\], double\[\], int\)](TAMath.Vwma.md#TechnicalAnalysis.Functions.TAMath.Vwma(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vwma\(int, int, double\[\], double\[\], int\)')\.

```csharp
public record VwmaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.VwmaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → VwmaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[VwmaResult](VwmaResult.md 'TechnicalAnalysis\.Functions\.VwmaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [VwmaResult\(RetCode, int, int, double\[\]\)](VwmaResult.VwmaResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.VwmaResult\.VwmaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](VwmaResult.Real.md 'TechnicalAnalysis\.Functions\.VwmaResult\.Real') | Volume weighted moving average of the input\. |
