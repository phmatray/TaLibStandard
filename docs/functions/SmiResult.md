#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SmiResult Class

The result of [Smi\(int, int, double\[\], double\[\], double\[\], int, int, int, int\)](TAMath.Smi.md#TechnicalAnalysis.Functions.TAMath.Smi(int,int,double[],double[],double[],int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Smi\(int, int, double\[\], double\[\], double\[\], int, int, int, int\)')\.

```csharp
public record SmiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SmiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SmiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SmiResult](SmiResult.md 'TechnicalAnalysis\.Functions\.SmiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SmiResult\(RetCode, int, int, double\[\], double\[\]\)](SmiResult.SmiResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.SmiResult\.SmiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [SMI](SmiResult.SMI.md 'TechnicalAnalysis\.Functions\.SmiResult\.SMI') | Stochastic Momentum Index, \-100 to \+100\. |
| [SMISignal](SmiResult.SMISignal.md 'TechnicalAnalysis\.Functions\.SmiResult\.SMISignal') | Exponential average of the SMI line\. |
