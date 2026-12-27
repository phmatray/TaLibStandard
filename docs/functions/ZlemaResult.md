#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## ZlemaResult Class

The result of [Zlema\(int, int, double\[\], int\)](TAMath.Zlema.md#TechnicalAnalysis.Functions.TAMath.Zlema(int,int,double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Zlema\(int, int, double\[\], int\)')\.

```csharp
public record ZlemaResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.ZlemaResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → ZlemaResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[ZlemaResult](ZlemaResult.md 'TechnicalAnalysis\.Functions\.ZlemaResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [ZlemaResult\(RetCode, int, int, double\[\]\)](ZlemaResult.ZlemaResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.ZlemaResult\.ZlemaResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](ZlemaResult.Real.md 'TechnicalAnalysis\.Functions\.ZlemaResult\.Real') | Zero\-lag exponential moving average of the input\. |
