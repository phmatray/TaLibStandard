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
| [AdOsc\(int, int\)](Live.AdOsc(int,int).md 'TechnicalAnalysis\.Functions\.Live\.AdOsc\(int, int\)') | Oscillator of Chaikin\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.AdOsc\. |
| [Adx\(int\)](Live.Adx(int).md 'TechnicalAnalysis\.Functions\.Live\.Adx\(int\)') | Average directional movement index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Adx\. |
| [Adxr\(int\)](Live.Adxr(int).md 'TechnicalAnalysis\.Functions\.Live\.Adxr\(int\)') | Average directional index, averaged with its value some bars ago\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Adxr\. |
| [Alligator\(int, int, int\)](Live.Alligator(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Alligator\(int, int, int\)') | Alligator of Williams, not shifted\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Alligator\. |
| [Asi\(double\)](Live.Asi(double).md 'TechnicalAnalysis\.Functions\.Live\.Asi\(double\)') | Accumulative swing index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Asi\. |
| [Atr\(int\)](Live.Atr(int).md 'TechnicalAnalysis\.Functions\.Live\.Atr\(int\)') | Average true range\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Atr\. |
| [BollingerBands\(int, double, double\)](Live.BollingerBands(int,double,double).md 'TechnicalAnalysis\.Functions\.Live\.BollingerBands\(int, double, double\)') | Bollinger bands, around a simple moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.BollingerBands\. |
| [Cci\(int\)](Live.Cci(int).md 'TechnicalAnalysis\.Functions\.Live\.Cci\(int\)') | Commodity channel index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cci\. |
| [Ce\(int, double\)](Live.Ce(int,double).md 'TechnicalAnalysis\.Functions\.Live\.Ce\(int, double\)') | Chandelier exits, for a long and for a short position\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ce\. |
| [Cksp\(int, double, int\)](Live.Cksp(int,double,int).md 'TechnicalAnalysis\.Functions\.Live\.Cksp\(int, double, int\)') | Stops of Chande and Kroll\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cksp\. |
| [Cmo\(int\)](Live.Cmo(int).md 'TechnicalAnalysis\.Functions\.Live\.Cmo\(int\)') | Chande momentum oscillator, smoothed as Wilder does\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cmo\. |
| [Crsi\(int, int, int\)](Live.Crsi(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Crsi\(int, int, int\)') | Relative strength index of Connors\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Crsi\. |
| [CumSum\(\)](Live.CumSum().md 'TechnicalAnalysis\.Functions\.Live\.CumSum\(\)') | Sum of every price since the first one\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.CumSum\. |
| [Cvi\(int, int\)](Live.Cvi(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Cvi\(int, int\)') | Volatility of Chaikin\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Cvi\. |
| [Dema\(int\)](Live.Dema(int).md 'TechnicalAnalysis\.Functions\.Live\.Dema\(int\)') | Double exponential moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dema\. |
| [Donchian\(int\)](Live.Donchian(int).md 'TechnicalAnalysis\.Functions\.Live\.Donchian\(int\)') | Donchian channels\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Donchian\. |
| [Dosc\(int, int, int, int\)](Live.Dosc(int,int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Dosc\(int, int, int, int\)') | Derivative oscillator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dosc\. |
| [Dx\(int\)](Live.Dx(int).md 'TechnicalAnalysis\.Functions\.Live\.Dx\(int\)') | Directional movement index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Dx\. |
| [Efi\(int\)](Live.Efi(int).md 'TechnicalAnalysis\.Functions\.Live\.Efi\(int\)') | Force index of Elder\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Efi\. |
| [Ema\(int\)](Live.Ema(int).md 'TechnicalAnalysis\.Functions\.Live\.Ema\(int\)') | Exponential moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ema\. |
| [Eri\(int\)](Live.Eri(int).md 'TechnicalAnalysis\.Functions\.Live\.Eri\(int\)') | Bull and bear power of Elder\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Eri\. |
| [Fisher\(int\)](Live.Fisher(int).md 'TechnicalAnalysis\.Functions\.Live\.Fisher\(int\)') | Fisher transform of the price\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Fisher\. |
| [Fractal\(int, int\)](Live.Fractal(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Fractal\(int, int\)') | Fractals of Williams: 100 at the bar that confirms a high or a low, else 0\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Fractal\. |
| [Frama\(int\)](Live.Frama(int).md 'TechnicalAnalysis\.Functions\.Live\.Frama\(int\)') | Fractal adaptive moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Frama\. |
| [Gator\(int, int, int, int, int, int\)](Live.Gator(int,int,int,int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Gator\(int, int, int, int, int, int\)') | Gator oscillator of Williams\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Gator\. |
| [Ha\(\)](Live.Ha().md 'TechnicalAnalysis\.Functions\.Live\.Ha\(\)') | Heikin\-Ashi candles\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ha\. |
| [HtDcPeriod\(\)](Live.HtDcPeriod().md 'TechnicalAnalysis\.Functions\.Live\.HtDcPeriod\(\)') | Length of the dominant cycle, in bars\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.HtDcPeriod\. |
| [HtDcPhase\(\)](Live.HtDcPhase().md 'TechnicalAnalysis\.Functions\.Live\.HtDcPhase\(\)') | Phase of the dominant cycle, in degrees\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.HtDcPhase\. |
| [HtPhasor\(\)](Live.HtPhasor().md 'TechnicalAnalysis\.Functions\.Live\.HtPhasor\(\)') | Two components of the dominant cycle\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.HtPhasor\. |
| [HtSine\(\)](Live.HtSine().md 'TechnicalAnalysis\.Functions\.Live\.HtSine\(\)') | Sine of the phase of the dominant cycle, and the same 45 degrees ahead\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.HtSine\. |
| [HtTrendline\(\)](Live.HtTrendline().md 'TechnicalAnalysis\.Functions\.Live\.HtTrendline\(\)') | Mean price over the dominant cycle, smoothed\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.HtTrendline\. |
| [HtTrendMode\(\)](Live.HtTrendMode().md 'TechnicalAnalysis\.Functions\.Live\.HtTrendMode\(\)') | Whether the market follows a trend: 1, or 0 in a cycle\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.HtTrendMode\. |
| [Kama\(int\)](Live.Kama(int).md 'TechnicalAnalysis\.Functions\.Live\.Kama\(int\)') | Kaufman adaptive moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kama\. |
| [Kc\(int, int, double\)](Live.Kc(int,int,double).md 'TechnicalAnalysis\.Functions\.Live\.Kc\(int, int, double\)') | Keltner channels\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kc\. |
| [Kdj\(int, int, int\)](Live.Kdj(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Kdj\(int, int, int\)') | Stochastic with its J line, smoothed as Wilder does\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kdj\. |
| [Kvo\(int, int, int\)](Live.Kvo(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Kvo\(int, int, int\)') | Volume oscillator of Klinger\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Kvo\. |
| [Macd\(int, int, int\)](Live.Macd(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Macd\(int, int, int\)') | Moving average convergence/divergence\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Macd\. |
| [MacdFix\(int\)](Live.MacdFix(int).md 'TechnicalAnalysis\.Functions\.Live\.MacdFix\(int\)') | Moving average convergence divergence, 12 and 26 bars with their historical factors\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MacdFix\. |
| [Macdv\(int, int, int\)](Live.Macdv(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Macdv\(int, int, int\)') | Convergence divergence measured in average ranges\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Macdv\. |
| [Mama\(double, double\)](Live.Mama(double,double).md 'TechnicalAnalysis\.Functions\.Live\.Mama\(double, double\)') | Average that follows the phase of the cycle, and the average that follows it\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mama\. |
| [Massi\(int, int\)](Live.Massi(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Massi\(int, int\)') | Mass index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Massi\. |
| [Max\(int\)](Live.Max(int).md 'TechnicalAnalysis\.Functions\.Live\.Max\(int\)') | Highest value over a window\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Max\. |
| [Mcgd\(int\)](Live.Mcgd(int).md 'TechnicalAnalysis\.Functions\.Live\.Mcgd\(int\)') | McGinley dynamic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mcgd\. |
| [Mfi\(int\)](Live.Mfi(int).md 'TechnicalAnalysis\.Functions\.Live\.Mfi\(int\)') | Money flow index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mfi\. |
| [Min\(int\)](Live.Min(int).md 'TechnicalAnalysis\.Functions\.Live\.Min\(int\)') | Lowest value over a window\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Min\. |
| [MinusDI\(int\)](Live.MinusDI(int).md 'TechnicalAnalysis\.Functions\.Live\.MinusDI\(int\)') | Minus directional indicator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDI\. |
| [MinusDM\(int\)](Live.MinusDM(int).md 'TechnicalAnalysis\.Functions\.Live\.MinusDM\(int\)') | Downward directional movement\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.MinusDM\. |
| [Mom\(int\)](Live.Mom(int).md 'TechnicalAnalysis\.Functions\.Live\.Mom\(int\)') | Momentum\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Mom\. |
| [Natr\(int\)](Live.Natr(int).md 'TechnicalAnalysis\.Functions\.Live\.Natr\(int\)') | Average true range, in percent of the price\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Natr\. |
| [Nvi\(\)](Live.Nvi().md 'TechnicalAnalysis\.Functions\.Live\.Nvi\(\)') | Negative volume index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Nvi\. |
| [Obv\(\)](Live.Obv().md 'TechnicalAnalysis\.Functions\.Live\.Obv\(\)') | On balance volume\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Obv\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,\(double\[\],double\[\],double\[\],double\[\]\)&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,(double[],double[],double[],double[])_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,\(double\[\],double\[\],double\[\],double\[\]\)\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [Of\(Func&lt;Prices,double\[\]&gt;\)](Live.Of.md#TechnicalAnalysis.Functions.Live.Of(System.Func_TechnicalAnalysis.Common.Prices,double[]_) 'TechnicalAnalysis\.Functions\.Live\.Of\(System\.Func\<TechnicalAnalysis\.Common\.Prices,double\[\]\>\)') | Follows an indicator that has no method of its own here, if it depends only on the last bars\. |
| [PlusDI\(int\)](Live.PlusDI(int).md 'TechnicalAnalysis\.Functions\.Live\.PlusDI\(int\)') | Plus directional indicator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDI\. |
| [PlusDM\(int\)](Live.PlusDM(int).md 'TechnicalAnalysis\.Functions\.Live\.PlusDM\(int\)') | Upward directional movement\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.PlusDM\. |
| [Pso\(int, int\)](Live.Pso(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Pso\(int, int\)') | Premier stochastic oscillator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Pso\. |
| [Pvi\(\)](Live.Pvi().md 'TechnicalAnalysis\.Functions\.Live\.Pvi\(\)') | Positive volume index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Pvi\. |
| [Pvo\(int, int\)](Live.Pvo(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Pvo\(int, int\)') | Percentage volume oscillator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Pvo\. |
| [Pvt\(\)](Live.Pvt().md 'TechnicalAnalysis\.Functions\.Live\.Pvt\(\)') | Price volume trend\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Pvt\. |
| [Rma\(int\)](Live.Rma(int).md 'TechnicalAnalysis\.Functions\.Live\.Rma\(int\)') | Wilder moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rma\. |
| [Roc\(int\)](Live.Roc(int).md 'TechnicalAnalysis\.Functions\.Live\.Roc\(int\)') | Rate of change, in percent\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Roc\. |
| [Rsi\(int\)](Live.Rsi(int).md 'TechnicalAnalysis\.Functions\.Live\.Rsi\(int\)') | Relative strength index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rsi\. |
| [Rvi\(int, int\)](Live.Rvi(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Rvi\(int, int\)') | Relative volatility index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rvi\. |
| [Rvir\(int, int\)](Live.Rvir(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Rvir\(int, int\)') | Relative volatility index of the highs and the lows\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Rvir\. |
| [Sar\(double, double\)](Live.Sar(double,double).md 'TechnicalAnalysis\.Functions\.Live\.Sar\(double, double\)') | Parabolic stop and reverse\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Sar\. |
| [SarExt\(double, double, double, double, double, double, double, double\)](Live.SarExt(double,double,double,double,double,double,double,double).md 'TechnicalAnalysis\.Functions\.Live\.SarExt\(double, double, double, double, double, double, double, double\)') | Parabolic stop and reverse with its options for each side, negative for a short position\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SarExt\. |
| [Sma\(int\)](Live.Sma(int).md 'TechnicalAnalysis\.Functions\.Live\.Sma\(int\)') | Simple moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Sma\. |
| [Smi\(int, int, int, int\)](Live.Smi(int,int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Smi\(int, int, int, int\)') | Stochastic momentum index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Smi\. |
| [Ssf\(int\)](Live.Ssf(int).md 'TechnicalAnalysis\.Functions\.Live\.Ssf\(int\)') | Super smoother of Ehlers\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Ssf\. |
| [Stc\(int, int, int\)](Live.Stc(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Stc\(int, int, int\)') | Schaff trend cycle\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Stc\. |
| [StdDev\(int, double\)](Live.StdDev(int,double).md 'TechnicalAnalysis\.Functions\.Live\.StdDev\(int, double\)') | Standard deviation\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StdDev\. |
| [Stoch\(int, int, int\)](Live.Stoch(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.Stoch\(int, int, int\)') | Slow stochastic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Stoch\. |
| [StochF\(int, int\)](Live.StochF(int,int).md 'TechnicalAnalysis\.Functions\.Live\.StochF\(int, int\)') | Fast stochastic\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StochF\. |
| [StochRsi\(int, int, int\)](Live.StochRsi(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.StochRsi\(int, int, int\)') | Stochastic of the relative strength index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.StochRsi\. |
| [Supertrend\(int, double\)](Live.Supertrend(int,double).md 'TechnicalAnalysis\.Functions\.Live\.Supertrend\(int, double\)') | Supertrend: the line, and 1 above it or \-1 below\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Supertrend\. |
| [Swak2Php\(int\)](Live.Swak2Php(int).md 'TechnicalAnalysis\.Functions\.Live\.Swak2Php\(int\)') | High\-pass filter of Ehlers, two poles\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Swak2Php\. |
| [SwakBp\(int, double\)](Live.SwakBp(int,double).md 'TechnicalAnalysis\.Functions\.Live\.SwakBp\(int, double\)') | Band\-pass filter of Ehlers\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SwakBp\. |
| [SwakButter\(int\)](Live.SwakButter(int).md 'TechnicalAnalysis\.Functions\.Live\.SwakButter\(int\)') | Butterworth filter of Ehlers, two poles\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SwakButter\. |
| [SwakGauss\(int\)](Live.SwakGauss(int).md 'TechnicalAnalysis\.Functions\.Live\.SwakGauss\(int\)') | Gaussian filter of Ehlers, two poles\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SwakGauss\. |
| [SwakHp\(int\)](Live.SwakHp(int).md 'TechnicalAnalysis\.Functions\.Live\.SwakHp\(int\)') | High\-pass filter of Ehlers, one pole\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.SwakHp\. |
| [T3\(int, double\)](Live.T3(int,double).md 'TechnicalAnalysis\.Functions\.Live\.T3\(int, double\)') | Triple exponential moving average of Tillson\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.T3\. |
| [Tema\(int\)](Live.Tema(int).md 'TechnicalAnalysis\.Functions\.Live\.Tema\(int\)') | Triple exponential moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Tema\. |
| [Trix\(int\)](Live.Trix(int).md 'TechnicalAnalysis\.Functions\.Live\.Trix\(int\)') | Change of a triple exponential average, in percent\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Trix\. |
| [TrueRange\(\)](Live.TrueRange().md 'TechnicalAnalysis\.Functions\.Live\.TrueRange\(\)') | True range\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.TrueRange\. |
| [Tsi\(int, int\)](Live.Tsi(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Tsi\(int, int\)') | True strength index\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Tsi\. |
| [Vidya\(int, int\)](Live.Vidya(int,int).md 'TechnicalAnalysis\.Functions\.Live\.Vidya\(int, int\)') | Exponential moving average that follows the momentum\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Vidya\. |
| [Vwap\(\)](Live.Vwap().md 'TechnicalAnalysis\.Functions\.Live\.Vwap\(\)') | Volume weighted average price, from the first bar\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Vwap\. |
| [Wad\(\)](Live.Wad().md 'TechnicalAnalysis\.Functions\.Live\.Wad\(\)') | Accumulation and distribution of Williams\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Wad\. |
| [WaveTrend\(int, int, int\)](Live.WaveTrend(int,int,int).md 'TechnicalAnalysis\.Functions\.Live\.WaveTrend\(int, int, int\)') | WaveTrend oscillator\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.WaveTrend\. |
| [WillR\(int\)](Live.WillR(int).md 'TechnicalAnalysis\.Functions\.Live\.WillR\(int\)') | Williams' %R\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.WillR\. |
| [Wma\(int\)](Live.Wma(int).md 'TechnicalAnalysis\.Functions\.Live\.Wma\(int\)') | Weighted moving average\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Wma\. |
| [Zlema\(int\)](Live.Zlema(int).md 'TechnicalAnalysis\.Functions\.Live\.Zlema\(int\)') | Exponential moving average with its lag removed\. See [TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')\.Zlema\. |
