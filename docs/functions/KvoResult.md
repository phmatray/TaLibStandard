#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## KvoResult Class

The result of [Kvo\(int, int, double\[\], double\[\], double\[\], double\[\], int, int, int\)](TAMath.Kvo.md#TechnicalAnalysis.Functions.TAMath.Kvo(int,int,double[],double[],double[],double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kvo\(int, int, double\[\], double\[\], double\[\], double\[\], int, int, int\)')\.

```csharp
public record KvoResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.KvoResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → KvoResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[KvoResult](KvoResult.md 'TechnicalAnalysis\.Functions\.KvoResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [KvoResult\(RetCode, int, int, double\[\], double\[\]\)](KvoResult.KvoResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.KvoResult\.KvoResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [KVO](KvoResult.KVO.md 'TechnicalAnalysis\.Functions\.KvoResult\.KVO') | Klinger Volume Oscillator\. |
| [KVOSignal](KvoResult.KVOSignal.md 'TechnicalAnalysis\.Functions\.KvoResult\.KVOSignal') | Trigger line, an exponential average of the oscillator\. |
