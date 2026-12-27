#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## CrsiResult Class

The result of [Crsi\(int, int, double\[\], int, int, int\)](TAMath.Crsi.md#TechnicalAnalysis.Functions.TAMath.Crsi(int,int,double[],int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Crsi\(int, int, double\[\], int, int, int\)')\.

```csharp
public record CrsiResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.CrsiResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → CrsiResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[CrsiResult](CrsiResult.md 'TechnicalAnalysis\.Functions\.CrsiResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [CrsiResult\(RetCode, int, int, double\[\]\)](CrsiResult.CrsiResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.CrsiResult\.CrsiResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](CrsiResult.Real.md 'TechnicalAnalysis\.Functions\.CrsiResult\.Real') | The averaged reading, 0 to 100\. |
