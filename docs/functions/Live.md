#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions')

## Live Class

Indicators for bars that arrive one at a time\. Each new bar costs the same, however many came before\.

```csharp
public static class Live
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Live

### Remarks

The values are those of [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath') on the whole series, with its default settings: no unstable period, and
            `Compatibility.Default`.

To start from a history, give its bars to [TechnicalAnalysis\.Common\.LiveIndicator&lt;&gt;\.Update\(@0\)](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.liveindicator-2.update#technicalanalysis-common-liveindicator-2-update(-0) 'TechnicalAnalysis\.Common\.LiveIndicator\`2\.Update\(\`0\)') first.

| Methods | |
| :--- | :--- |
| [Ad\(\)](Live.Ad().md 'TechnicalAnalysis\.Functions\.Live\.Ad\(\)') | Accumulation/distribution line\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ad\. |
| [Adx\(int\)](Live.Adx(int).md 'TechnicalAnalysis\.Functions\.Live\.Adx\(int\)') | Average directional movement index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Adx\. |
| [Atr\(int\)](Live.Atr(int).md 'TechnicalAnalysis\.Functions\.Live\.Atr\(int\)') | Average true range\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Atr\. |
| [BollingerBands\(int, double, double\)](Live.BollingerBands(int,double,double).md 'TechnicalAnalysis\.Functions\.Live\.BollingerBands\(int, double, double\)') | Bollinger bands, around a simple moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.BollingerBands\. |
| [Cci\(int\)](Live.Cci(int).md 'TechnicalAnalysis\.Functions\.Live\.Cci\(int\)') | Commodity channel index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cci\. |
| [Dema\(int\)](Live.Dema(int).md 'TechnicalAnalysis\.Functions\.Live\.Dema\(int\)') | Double exponential moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dema\. |
| [Donchian\(int\)](Live.Donchian(int).md 'TechnicalAnalysis\.Functions\.Live\.Donchian\(int\)') | Donchian channels\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Donchian\. |
| [Dx\(int\)](Live.Dx(int).md 'TechnicalAnalysis\.Functions\.Live\.Dx\(int\)') | Directional movement index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dx\. |
| [Ema\(int\)](Live.Ema(int).md 'TechnicalAnalysis\.Functions\.Live\.Ema\(int\)') | Exponential moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ema\. |
| [Kc\(int, int, double\)](Live.Kc(int,int,double).md 'TechnicalAnalysis\.Functions\.Live\.Kc\(int, int, double\)') | Keltner channels\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kc\. |
| [Macd\(int, int, int\)](Live.Macd(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Macd\(int, int, int\)') | Moving average convergence/divergence\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Macd\. |
| [Max\(int\)](Live.Max(int).md 'TechnicalAnalysis\.Functions\.Live\.Max\(int\)') | Highest value over a window\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Max\. |
| [Mfi\(int\)](Live.Mfi(int).md 'TechnicalAnalysis\.Functions\.Live\.Mfi\(int\)') | Money flow index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mfi\. |
| [Min\(int\)](Live.Min(int).md 'TechnicalAnalysis\.Functions\.Live\.Min\(int\)') | Lowest value over a window\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Min\. |
| [MinusDI\(int\)](Live.MinusDI(int).md 'TechnicalAnalysis\.Functions\.Live\.MinusDI\(int\)') | Minus directional indicator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDI\. |
| [Mom\(int\)](Live.Mom(int).md 'TechnicalAnalysis\.Functions\.Live\.Mom\(int\)') | Momentum\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mom\. |
| [Natr\(int\)](Live.Natr(int).md 'TechnicalAnalysis\.Functions\.Live\.Natr\(int\)') | Average true range, in percent of the price\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Natr\. |
| [Obv\(\)](Live.Obv().md 'TechnicalAnalysis\.Functions\.Live\.Obv\(\)') | On balance volume\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Obv\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\],double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\],double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,double\[\]&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,double[]_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,double\[\]\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [PlusDI\(int\)](Live.PlusDI(int).md 'TechnicalAnalysis\.Functions\.Live\.PlusDI\(int\)') | Plus directional indicator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDI\. |
| [Roc\(int\)](Live.Roc(int).md 'TechnicalAnalysis\.Functions\.Live\.Roc\(int\)') | Rate of change, in percent\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Roc\. |
| [Rsi\(int\)](Live.Rsi(int).md 'TechnicalAnalysis\.Functions\.Live\.Rsi\(int\)') | Relative strength index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rsi\. |
| [Sma\(int\)](Live.Sma(int).md 'TechnicalAnalysis\.Functions\.Live\.Sma\(int\)') | Simple moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Sma\. |
| [StdDev\(int, double\)](Live.StdDev(int,double).md 'TechnicalAnalysis\.Functions\.Live\.StdDev\(int, double\)') | Standard deviation\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StdDev\. |
| [Stoch\(int, int, int\)](Live.Stoch(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Stoch\(int, int, int\)') | Slow stochastic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Stoch\. |
| [StochF\(int, int\)](Live.StochF(int,int).md 'TechnicalAnalysis\.Functions\.Live\.StochF\(int, int\)') | Fast stochastic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StochF\. |
| [StochRsi\(int, int, int\)](Live.StochRsi(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.StochRsi\(int, int, int\)') | Stochastic of the relative strength index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StochRsi\. |
| [Supertrend\(int, double\)](Live.Supertrend(int,double).md 'TechnicalAnalysis\.Functions\.Live\.Supertrend\(int, double\)') | Supertrend: the line, and 1 above it or \-1 below\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Supertrend\. |
| [Tema\(int\)](Live.Tema(int).md 'TechnicalAnalysis\.Functions\.Live\.Tema\(int\)') | Triple exponential moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Tema\. |
| [TrueRange\(\)](Live.TrueRange().md 'TechnicalAnalysis\.Functions\.Live\.TrueRange\(\)') | True range\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.TrueRange\. |
| [Vwap\(\)](Live.Vwap().md 'TechnicalAnalysis\.Functions\.Live\.Vwap\(\)') | Volume weighted average price, from the first bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Vwap\. |
| [WillR\(int\)](Live.WillR(int).md 'TechnicalAnalysis\.Functions\.Live\.WillR\(int\)') | Williams' %R\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.WillR\. |
| [Wma\(int\)](Live.Wma(int).md 'TechnicalAnalysis\.Functions\.Live\.Wma\(int\)') | Weighted moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Wma\. |
