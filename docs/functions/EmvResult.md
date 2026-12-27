#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## EmvResult Class

The result of [Emv\(int, int, double\[\], double\[\], double\[\], int, double\)](TAMath.Emv.md#TechnicalAnalysis.Functions.TAMath.Emv(int,int,double[],double[],double[],int,double) 'TechnicalAnalysis\.Functions\.TAMath\.Emv\(int, int, double\[\], double\[\], double\[\], int, double\)')\.

```csharp
public record EmvResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.EmvResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → EmvResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[EmvResult](EmvResult.md 'TechnicalAnalysis\.Functions\.EmvResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [EmvResult\(RetCode, int, int, double\[\]\)](EmvResult.EmvResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.EmvResult\.EmvResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Real](EmvResult.Real.md 'TechnicalAnalysis\.Functions\.EmvResult\.Real') | Ease of Movement, averaged over the window\. |
