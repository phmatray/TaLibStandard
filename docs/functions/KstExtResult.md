#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## KstExtResult Class

The result of [KstExt\(int, int, double\[\], int, int, int, int, int, int, int, int, int, MAType, MAType\)](TAMath.KstExt.md#TechnicalAnalysis.Functions.TAMath.KstExt(int,int,double[],int,int,int,int,int,int,int,int,int,TechnicalAnalysis.Common.MAType,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.KstExt\(int, int, double\[\], int, int, int, int, int, int, int, int, int, TechnicalAnalysis\.Common\.MAType, TechnicalAnalysis\.Common\.MAType\)')\.

```csharp
public record KstExtResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.KstExtResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → KstExtResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[KstExtResult](KstExtResult.md 'TechnicalAnalysis\.Functions\.KstExtResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [KstExtResult\(RetCode, int, int, double\[\], double\[\]\)](KstExtResult.KstExtResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.KstExtResult\.KstExtResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [KST](KstExtResult.KST.md 'TechnicalAnalysis\.Functions\.KstExtResult\.KST') | Know Sure Thing line\. |
| [KSTSignal](KstExtResult.KSTSignal.md 'TechnicalAnalysis\.Functions\.KstExtResult\.KSTSignal') | Signal line: MA of the line\. |
