#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## DxResult Class

Represents the result of the Directional Movement Index \(DX\) indicator calculation\.
DX measures the strength of a trend regardless of its direction, derived from comparing directional movements\.

```csharp
public record DxResult : TechnicalAnalysis.Common.SingleOutputResult, System.IEquatable<TechnicalAnalysis.Functions.DxResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → [TechnicalAnalysis\.Common\.SingleOutputResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.singleoutputresult 'TechnicalAnalysis\.Common\.SingleOutputResult') → DxResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[DxResult](DxResult.md 'TechnicalAnalysis\.Functions\.DxResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

### Remarks
The [TechnicalAnalysis\.Common\.SingleOutputResult\.Real](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.singleoutputresult.real 'TechnicalAnalysis\.Common\.SingleOutputResult\.Real') array holds the Directional Movement Index values\.
Values range from 0 to 100, where higher values indicate stronger trends \(either up or down\)\.
Values below 20 typically indicate weak trends, while values above 40 suggest strong trends\.

| Constructors | |
| :--- | :--- |
| [DxResult\(RetCode, int, int, double\[\]\)](DxResult.DxResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.DxResult\.DxResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Initializes a new instance of the [DxResult](DxResult.md 'TechnicalAnalysis\.Functions\.DxResult') class\. |
