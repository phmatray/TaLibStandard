#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AcResult Class

The result of [Ac\(int, int, double\[\], double\[\], int, int, int\)](TAMath.Ac.md#TechnicalAnalysis.Functions.TAMath.Ac(int,int,double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Ac\(int, int, double\[\], double\[\], int, int, int\)')\.

```csharp
public record AcResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AcResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AcResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AcResult](AcResult.md 'TechnicalAnalysis\.Functions\.AcResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AcResult\(RetCode, int, int, double\[\]\)](AcResult.AcResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.AcResult\.AcResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](AcResult.Real.md 'TechnicalAnalysis\.Functions\.AcResult\.Real') | Distance of the Awesome Oscillator \([AO](https://ta-lib.org/functions/ao 'https://ta\-lib\.org/functions/ao')\) from its own moving average, centred on zero\. |
