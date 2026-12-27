#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## LinearRegAngleResult Class

Represents the result of the Linear Regression Angle \(LINEARREG\_ANGLE\) calculation\.
This indicator calculates the angle of the linear regression line in degrees, providing insight
into the strength and direction of the trend over a specified period\.

```csharp
public record LinearRegAngleResult : TechnicalAnalysis.Common.SingleOutputResult, System.IEquatable<TechnicalAnalysis.Functions.LinearRegAngleResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → [TechnicalAnalysis\.Common\.SingleOutputResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.singleoutputresult 'TechnicalAnalysis\.Common\.SingleOutputResult') → LinearRegAngleResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[LinearRegAngleResult](LinearRegAngleResult.md 'TechnicalAnalysis\.Functions\.LinearRegAngleResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

### Remarks
Gets the array of linear regression angle values in degrees\.
Positive angles indicate an upward trend, negative angles indicate a downward trend\.
The magnitude of the angle reflects the steepness of the trend\.

| Constructors | |
| :--- | :--- |
| [LinearRegAngleResult\(RetCode, int, int, double\[\]\)](LinearRegAngleResult.LinearRegAngleResult(RetCode,int,int,double[]).md 'TechnicalAnalysis\.Functions\.LinearRegAngleResult\.LinearRegAngleResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\]\)') | Initializes a new instance of the [LinearRegAngleResult](LinearRegAngleResult.md 'TechnicalAnalysis\.Functions\.LinearRegAngleResult') class\. |
