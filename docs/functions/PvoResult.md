#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## PvoResult Class

The result of [Pvo\(int, int, double\[\], int, int, MAType\)](TAMath.Pvo.md#TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Pvo\(int, int, double\[\], int, int, TechnicalAnalysis\.Common\.MAType\)')\.

```csharp
public record PvoResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.PvoResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → PvoResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[PvoResult](PvoResult.md 'TechnicalAnalysis\.Functions\.PvoResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [PvoResult\(RetCode, int, int, double\[\]\)](PvoResult.PvoResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.PvoResult\.PvoResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](PvoResult.Real.md 'TechnicalAnalysis\.Functions\.PvoResult\.Real') | PVO value in percent\. |
