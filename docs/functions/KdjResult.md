#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## KdjResult Class

The result of [Kdj\(int, int, double\[\], double\[\], double\[\], int, int, MAType, int, MAType\)](TAMath.Kdj.md#TechnicalAnalysis.Functions.TAMath.Kdj(int,int,double[],double[],double[],int,int,TechnicalAnalysis.Common.MAType,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Kdj\(int, int, double\[\], double\[\], double\[\], int, int, TechnicalAnalysis\.Common\.MAType, int, TechnicalAnalysis\.Common\.MAType\)')\.

```csharp
public record KdjResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.KdjResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → KdjResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[KdjResult](KdjResult.md 'TechnicalAnalysis\.Functions\.KdjResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [KdjResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](KdjResult.KdjResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.KdjResult\.KdjResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [D](KdjResult.D.md 'TechnicalAnalysis\.Functions\.KdjResult\.D') | Signal line: K smoothed by SlowD\_Period MA\. |
| [J](KdjResult.J.md 'TechnicalAnalysis\.Functions\.KdjResult\.J') | Divergence line, three parts K less two parts D\. |
| [K](KdjResult.K.md 'TechnicalAnalysis\.Functions\.KdjResult\.K') | Raw stochastic smoothed by SlowK\_Period MA\. |
