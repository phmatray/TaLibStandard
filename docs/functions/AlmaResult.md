#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AlmaResult Class

The result of [Alma\(int, int, double\[\], int, double, double\)](TAMath.Alma.md#TechnicalAnalysis.Functions.TAMath.Alma(int,int,double[],int,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.Alma\(int, int, double\[\], int, double, double\)')\.

```csharp
public record AlmaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AlmaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AlmaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AlmaResult](AlmaResult.md 'TechnicalAnalysis\.Functions\.AlmaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AlmaResult\(RetCode, int, int, double\[\]\)](AlmaResult.AlmaResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.AlmaResult\.AlmaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](AlmaResult.Real.md 'TechnicalAnalysis\.Functions\.AlmaResult\.Real') | Arnaud Legoux Moving Average line\. |
