#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[Live](Live.md 'TechnicalAnalysis\.Functions\.Live')

## Live\.Of Method

| Overloads | |
| :--- | :--- |
| [Of\(Func&lt;Prices,\(double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\],double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\],double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,double\[\]&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,double[]_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,double\[\]\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[])_)'></a>

## Live\.Of\(Func\<Prices,\(double\[\],double\[\]\)\>\) Method

Follows an indicator that has no method of its own here, if it depends only on the last bars\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,(double,double)> Of(System.Func<TechnicalAnalysis.Common.Prices,(double[],double[])> indicator);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[])_).indicator'></a>

`indicator` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

A function of [PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators') with its options, such as `prices => prices.LinearReg(14)`\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\. Its value is that of the function on the whole series\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The indicator depends on every bar since the first one, gives no value, or refuses its options\.

### Remarks
The function reads the last bars again for each new one, as many as it needs\. It is tried here on made\-up bars: one that
depends on every bar since the first, such as an exponential average, is refused\.

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[])_)'></a>

## Live\.Of\(Func\<Prices,\(double\[\],double\[\],double\[\]\)\>\) Method

Follows an indicator that has no method of its own here, if it depends only on the last bars\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,(double,double,double)> Of(System.Func<TechnicalAnalysis.Common.Prices,(double[],double[],double[])> indicator);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[])_).indicator'></a>

`indicator` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

A function of [PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators') with its options, such as `prices => prices.LinearReg(14)`\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\. Its value is that of the function on the whole series\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The indicator depends on every bar since the first one, gives no value, or refuses its options\.

### Remarks
The function reads the last bars again for each new one, as many as it needs\. It is tried here on made\-up bars: one that
depends on every bar since the first, such as an exponential average, is refused\.

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[],double[])_)'></a>

## Live\.Of\(Func\<Prices,\(double\[\],double\[\],double\[\],double\[\]\)\>\) Method

Follows an indicator that has no method of its own here, if it depends only on the last bars\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,(double,double,double,double)> Of(System.Func<TechnicalAnalysis.Common.Prices,(double[],double[],double[],double[])> indicator);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[],double[])_).indicator'></a>

`indicator` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

A function of [PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators') with its options, such as `prices => prices.LinearReg(14)`\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[,](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.valuetuple 'System\.ValueTuple')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\. Its value is that of the function on the whole series\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The indicator depends on every bar since the first one, gives no value, or refuses its options\.

### Remarks
The function reads the last bars again for each new one, as many as it needs\. It is tried here on made\-up bars: one that
depends on every bar since the first, such as an exponential average, is refused\.

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,double[]_)'></a>

## Live\.Of\(Func\<Prices,double\[\]\>\) Method

Follows an indicator that has no method of its own here, if it depends only on the last bars\.

```csharp
public static TechnicalAnalysis.Common.LiveIndicator<TechnicalAnalysis.Common.LiveBar,double> Of(System.Func<TechnicalAnalysis.Common.Prices,double[]> indicator);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,double[]_).indicator'></a>

`indicator` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TechnicalAnalysis\.Common\.Prices](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.prices 'TechnicalAnalysis\.Common\.Prices')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

A function of [PriceIndicators](PriceIndicators.md 'TechnicalAnalysis\.Functions\.PriceIndicators') with its options, such as `prices => prices.LinearReg(14)`\.

#### Returns
[TechnicalAnalysis\.Common\.LiveIndicator&lt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[TechnicalAnalysis\.Common\.LiveBar](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.livebar 'TechnicalAnalysis\.Common\.LiveBar')[,](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')[System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2 'TechnicalAnalysis\.Common\.LiveIndicator\`2')  
The indicator, before its first bar\. Its value is that of the function on the whole series\.

#### Exceptions

[System\.ArgumentException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentexception 'System\.ArgumentException')  
The indicator depends on every bar since the first one, gives no value, or refuses its options\.

### Remarks
The function reads the last bars again for each new one, as many as it needs\. It is tried here on made\-up bars: one that
depends on every bar since the first, such as an exponential average, is refused\.