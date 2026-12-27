#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## AlligatorResult Class

The result of [Alligator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)](TAMath.Alligator.md#TechnicalAnalysis.Functions.TAMath.Alligator(int,int,double[],double[],int,int,int,int,int,int) 'TechnicalAnalysis\.Functions\.TAMath\.Alligator\(int, int, double\[\], double\[\], int, int, int, int, int, int\)')\.

```csharp
public record AlligatorResult : TechnicalAnalysis.Common.IndicatorResult, System.IEquatable<TechnicalAnalysis.Functions.AlligatorResult>
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [TechnicalAnalysis\.Common\.IndicatorResult](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.indicatorresult 'TechnicalAnalysis\.Common\.IndicatorResult') → AlligatorResult

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[AlligatorResult](AlligatorResult.md 'TechnicalAnalysis\.Functions\.AlligatorResult')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

| Constructors | |
| :--- | :--- |
| [AlligatorResult\(RetCode, int, int, double\[\], double\[\], double\[\]\)](AlligatorResult.AlligatorResult(RetCode,int,int,double[],double[],double[]).md 'TechnicalAnalysis\.Functions\.AlligatorResult\.AlligatorResult\(TechnicalAnalysis\.Common\.RetCode, int, int, double\[\], double\[\], double\[\]\)') | Creates the result\. |

| Properties | |
| :--- | :--- |
| [Jaw](AlligatorResult.Jaw.md 'TechnicalAnalysis\.Functions\.AlligatorResult\.Jaw') | Jaw: the slowest line, drawn ahead by the jaw shift\. |
| [Lips](AlligatorResult.Lips.md 'TechnicalAnalysis\.Functions\.AlligatorResult\.Lips') | Lips: the fastest line, drawn ahead by the lips shift\. |
| [Teeth](AlligatorResult.Teeth.md 'TechnicalAnalysis\.Functions\.AlligatorResult\.Teeth') | Teeth: the middle line, drawn ahead by the teeth shift\. |
