#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## VortexResult Class

The result of [Vortex\(int, int, double\[\], double\[\], double\[\], int\)](TAMath.Vortex.md#TechnicalAnalysis.Functions.TAMath.Vortex(int,int,double[],double[],double[],int) 'TechnicalAnalysis\.Functions\.TAMath\.Vortex\(int, int, double\[\], double\[\], double\[\], int\)')\.

```csharp
public record VortexResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.VortexResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → VortexResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[VortexResult](VortexResult.md 'TechnicalAnalysis\.Functions\.VortexResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [VortexResult\(RetCode, int, int, double\[\], double\[\]\)](VortexResult.VortexResult(RetCode,int,int,double[],double[]).md 'TechnicalAnalysis\.Functions\.VortexResult\.VortexResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [MinusVI](VortexResult.MinusVI.md 'TechnicalAnalysis\.Functions\.VortexResult\.MinusVI') | Negative vortex line \(−VI\) |
| [PlusVI](VortexResult.PlusVI.md 'TechnicalAnalysis\.Functions\.VortexResult\.PlusVI') | Positive vortex line \(\+VI\) |
