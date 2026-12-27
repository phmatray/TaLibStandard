#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## ImiResult Class

The result of [Imi\(int, int, double\[\], double\[\], int\)](TAMath.Imi.md#TechnicalAnalysis.Functions.TAMath.Imi(int,int,double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Imi\(int, int, double\[\], double\[\], int\)')\.

```csharp
public record ImiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.ImiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → ImiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[ImiResult](ImiResult.md 'TechnicalAnalysis\.Functions\.ImiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [ImiResult\(RetCode, int, int, double\[\]\)](ImiResult.ImiResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.ImiResult\.ImiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](ImiResult.Real.md 'TechnicalAnalysis\.Functions\.ImiResult\.Real') | IMI oscillator value, 0\-100\. |
