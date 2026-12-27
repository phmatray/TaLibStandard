#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## GatorResult Class

The result of [Gator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)](TAMath.Gator.md#TechnicalAnalysis.Functions.TAMath.Gator(int,int,double[],double[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Gator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)')\.

```csharp
public record GatorResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.GatorResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → GatorResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[GatorResult](GatorResult.md 'TechnicalAnalysis\.Functions\.GatorResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [GatorResult\(RetCode, int, int, double\[\], double\[\]\)](GatorResult.GatorResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.GatorResult\.GatorResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Lower](GatorResult.Lower.md 'TechnicalAnalysis\.Functions\.GatorResult\.Lower') | Gap between the Teeth and the Lips, zero or below\. |
| [Upper](GatorResult.Upper.md 'TechnicalAnalysis\.Functions\.GatorResult\.Upper') | Gap between the Jaw and the Teeth, zero or above\. |
