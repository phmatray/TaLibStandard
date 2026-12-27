#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## MaEnvResult Class

The result of [MaEnv\(int, int, double\[\], int, double, double, MAType\)](TAMath.MaEnv.md#TechnicalAnalysis.Functions.TAMath.MaEnv(int,int,double[],int,double,double,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.MaEnv\(int, int, double\[\], int, double, double, TechnicalAnalysis\.Common\.MAType\)')\.

```csharp
public record MaEnvResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.MaEnvResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → MaEnvResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[MaEnvResult](MaEnvResult.md 'TechnicalAnalysis\.Functions\.MaEnvResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [MaEnvResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](MaEnvResult.MaEnvResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.MaEnvResult\.MaEnvResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [RealLowerBand](MaEnvResult.RealLowerBand.md 'TechnicalAnalysis\.Functions\.MaEnvResult\.RealLowerBand') | The moving average minus the lower percentage of it\. |
| [RealMiddleBand](MaEnvResult.RealMiddleBand.md 'TechnicalAnalysis\.Functions\.MaEnvResult\.RealMiddleBand') | The moving average\. |
| [RealUpperBand](MaEnvResult.RealUpperBand.md 'TechnicalAnalysis\.Functions\.MaEnvResult\.RealUpperBand') | The moving average plus the upper percentage of it\. |
