#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## FractalResult Class

The result of [Fractal\(int, int, double\[\], double\[\], int, int\)](TAMath.Fractal.md#TechnicalAnalysis.Functions.TAMath.Fractal(int,int,double[],double[],int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Fractal\(int, int, double\[\], double\[\], int, int\)')\.

```csharp
public record FractalResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.FractalResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → FractalResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[FractalResult](FractalResult.md 'TechnicalAnalysis\.Functions\.FractalResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [FractalResult\(RetCode, int, int, int\[\], int\[\]\)](FractalResult.FractalResult(RetCode,int,int,int[],int[]).md 'TechnicalAnalysis\.Functions\.FractalResult\.FractalResult\(TechnicalAnalysis\.Common\.RetCode, int, int, int\[\], int\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [SwingHigh](FractalResult.SwingHigh.md 'TechnicalAnalysis\.Functions\.FractalResult\.SwingHigh') | 100 when the bar `rightBars` back is a strict swing high, 0 otherwise\. |
| [SwingLow](FractalResult.SwingLow.md 'TechnicalAnalysis\.Functions\.FractalResult\.SwingLow') | 100 when the bar `rightBars` back is a strict swing low, 0 otherwise\. |
