#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## KstResult Class

The result of [Kst\(int, int, double\[\], int, int, int, int, int, int, int, int, int\)](TAMath.Kst.md#TechnicalAnalysis.Functions.TAMath.Kst(int,int,double[],int,int,int,int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Kst\(int, int, double\[\], int, int, int, int, int, int, int, int, int\)')\.

```csharp
public record KstResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.KstResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → KstResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[KstResult](KstResult.md 'TechnicalAnalysis\.Functions\.KstResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [KstResult\(RetCode, int, int, double\[\], double\[\]\)](KstResult.KstResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.KstResult\.KstResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [KST](KstResult.KST.md 'TechnicalAnalysis\.Functions\.KstResult\.KST') | Know Sure Thing line\. |
| [KSTSignal](KstResult.KSTSignal.md 'TechnicalAnalysis\.Functions\.KstResult\.KSTSignal') | Simple moving average of the line\. |
