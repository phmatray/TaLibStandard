#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AvgDevResult Class

The result of [AvgDev\(int, int, double\[\], int\)](TAMath.AvgDev.md#TechnicalAnalysis.Functions.TAMath.AvgDev(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.AvgDev\(int, int, double\[\], int\)')\.

```csharp
public record AvgDevResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AvgDevResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AvgDevResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AvgDevResult](AvgDevResult.md 'TechnicalAnalysis\.Functions\.AvgDevResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AvgDevResult\(RetCode, int, int, double\[\]\)](AvgDevResult.AvgDevResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.AvgDevResult\.AvgDevResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](AvgDevResult.Real.md 'TechnicalAnalysis\.Functions\.AvgDevResult\.Real') | mean absolute deviation over the window\. |
