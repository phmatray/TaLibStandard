#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## SqzMomResult Class

The result of [SqzMom\(int, int, double\[\], double\[\], double\[\], int, double, int, double, double, double\)](TAMath.SqzMom.md#TechnicalAnalysis.Functions.TAMath.SqzMom(int,int,double[],double[],double[],int,double,int,double,double,double) 'TechnicalAnalysis\.Functions\.TAMath\.SqzMom\(int, int, double\[\], double\[\], double\[\], int, double, int, double, double, double\)')\.

```csharp
public record SqzMomResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.SqzMomResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → SqzMomResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[SqzMomResult](SqzMomResult.md 'TechnicalAnalysis\.Functions\.SqzMomResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [SqzMomResult\(RetCode, int, int, double\[\], int\[\]\)](SqzMomResult.SqzMomResult(RetCode,int,int,double[],int[]).md 'TechnicalAnalysis\.Functions\.SqzMomResult\.SqzMomResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], int\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Momentum](SqzMomResult.Momentum.md 'TechnicalAnalysis\.Functions\.SqzMomResult\.Momentum') | Linear regression of the close against the Donchian/SMA anchor\. |
| [Squeeze](SqzMomResult.Squeeze.md 'TechnicalAnalysis\.Functions\.SqzMomResult\.Squeeze') | Compression level: 3 narrow, 2 normal, 1 wide, \-1 released, 0 otherwise\. |
