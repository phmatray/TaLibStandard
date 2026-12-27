#### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md 'Atypical\.TechnicalAnalysis\.Functions')
### [TechnicalAnalysis\.Functions](Atypical.TechnicalAnalysis.Functions.md#TechnicalAnalysis.Functions 'TechnicalAnalysis\.Functions').[TAMath](TAMath.md 'TechnicalAnalysis\.Functions\.TAMath')

## TAMath\.Pvo Method

| Overloads | |
| :--- | :--- |
| [Pvo\(double\[\], int, int, MAType\)](TAMath.Pvo.md#TechnicalAnalysis.Functions.TAMath.Pvo(double[],int,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Pvo\(double\[\], int, int, TechnicalAnalysis\.Common\.MAType\)') | Percentage Volume Oscillator: a variation of the [Percentage Price Oscillator](https://ta-lib.org/functions/ppo 'https://ta\-lib\.org/functions/ppo') \(PPO, created by Gerald Appel\) applied to the \<b\>volume\</b\> series instead of price\. It is the difference between a fast and slow moving average of volume, expressed as a percentage of the slow MA\. Positive when short\-term volume is above its longer\-term average \(rising participation\), negative when below\. The default periods \(12, 26\) match MACD and PPO\. |
| [Pvo\(int, int, double\[\], int, int, MAType\)](TAMath.Pvo.md#TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Pvo\(int, int, double\[\], int, int, TechnicalAnalysis\.Common\.MAType\)') | Percentage Volume Oscillator: a variation of the [Percentage Price Oscillator](https://ta-lib.org/functions/ppo 'https://ta\-lib\.org/functions/ppo') \(PPO, created by Gerald Appel\) applied to the \<b\>volume\</b\> series instead of price\. It is the difference between a fast and slow moving average of volume, expressed as a percentage of the slow MA\. Positive when short\-term volume is above its longer\-term average \(rising participation\), negative when below\. The default periods \(12, 26\) match MACD and PPO\. |
| [Pvo\(int, int, float\[\], int, int, MAType\)](TAMath.Pvo.md#TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType) 'TechnicalAnalysis\.Functions\.TAMath\.Pvo\(int, int, float\[\], int, int, TechnicalAnalysis\.Common\.MAType\)') | Percentage Volume Oscillator: a variation of the [Percentage Price Oscillator](https://ta-lib.org/functions/ppo 'https://ta\-lib\.org/functions/ppo') \(PPO, created by Gerald Appel\) applied to the \<b\>volume\</b\> series instead of price\. It is the difference between a fast and slow moving average of volume, expressed as a percentage of the slow MA\. Positive when short\-term volume is above its longer\-term average \(rising participation\), negative when below\. The default periods \(12, 26\) match MACD and PPO\. |

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(double[],int,int,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.Pvo\(double\[\], int, int, MAType\) Method

Percentage Volume Oscillator: a variation of the [Percentage Price Oscillator](https://ta-lib.org/functions/ppo 'https://ta\-lib\.org/functions/ppo') \(PPO, created by Gerald Appel\) applied to the \<b\>volume\</b\> series instead of price\. It is the difference between a fast and slow moving average of volume, expressed as a percentage of the slow MA\. Positive when short\-term volume is above its longer\-term average \(rising participation\), negative when below\. The default periods \(12, 26\) match MACD and PPO\.

```csharp
public static TechnicalAnalysis.Functions.PvoResult Pvo(double[] volume, int fastPeriod=12, int slowPeriod=26, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Ema);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(double[],int,int,TechnicalAnalysis.Common.MAType).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(double[],int,int,TechnicalAnalysis.Common.MAType).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast MA \(default 12; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(double[],int,int,TechnicalAnalysis.Common.MAType).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow MA \(default 26; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(double[],int,int,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving average type used for both MAs \(default 1 = EMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[PvoResult](PvoResult.md 'TechnicalAnalysis\.Functions\.PvoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.Pvo\(int, int, double\[\], int, int, MAType\) Method

Percentage Volume Oscillator: a variation of the [Percentage Price Oscillator](https://ta-lib.org/functions/ppo 'https://ta\-lib\.org/functions/ppo') \(PPO, created by Gerald Appel\) applied to the \<b\>volume\</b\> series instead of price\. It is the difference between a fast and slow moving average of volume, expressed as a percentage of the slow MA\. Positive when short\-term volume is above its longer\-term average \(rising participation\), negative when below\. The default periods \(12, 26\) match MACD and PPO\.

```csharp
public static TechnicalAnalysis.Functions.PvoResult Pvo(int startIdx, int endIdx, double[] volume, int fastPeriod=12, int slowPeriod=26, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Ema);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType).volume'></a>

`volume` [System\.Double](https://learn.microsoft.com/en-us/dotnet/api/system.double 'System\.Double')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast MA \(default 12; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow MA \(default 26; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,double[],int,int,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving average type used for both MAs \(default 1 = EMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[PvoResult](PvoResult.md 'TechnicalAnalysis\.Functions\.PvoResult')  
The values, from the bar `BegIdx`\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType)'></a>

## TAMath\.Pvo\(int, int, float\[\], int, int, MAType\) Method

Percentage Volume Oscillator: a variation of the [Percentage Price Oscillator](https://ta-lib.org/functions/ppo 'https://ta\-lib\.org/functions/ppo') \(PPO, created by Gerald Appel\) applied to the \<b\>volume\</b\> series instead of price\. It is the difference between a fast and slow moving average of volume, expressed as a percentage of the slow MA\. Positive when short\-term volume is above its longer\-term average \(rising participation\), negative when below\. The default periods \(12, 26\) match MACD and PPO\.

```csharp
public static TechnicalAnalysis.Functions.PvoResult Pvo(int startIdx, int endIdx, float[] volume, int fastPeriod=12, int slowPeriod=26, TechnicalAnalysis.Common.MAType maType=TechnicalAnalysis.Common.MAType.Ema);
```
#### Parameters

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType).startIdx'></a>

`startIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The first bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType).endIdx'></a>

`endIdx` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The last bar to calculate\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType).volume'></a>

`volume` [System\.Single](https://learn.microsoft.com/en-us/dotnet/api/system.single 'System\.Single')[\[\]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System\.Array')

Volume of each bar\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType).fastPeriod'></a>

`fastPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the fast MA \(default 12; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType).slowPeriod'></a>

`slowPeriod` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

Period of the slow MA \(default 26; range 2\.\.10000\)\.

<a name='TechnicalAnalysis.Functions.TAMath.Pvo(int,int,float[],int,int,TechnicalAnalysis.Common.MAType).maType'></a>

`maType` [TechnicalAnalysis\.Common\.MAType](https://learn.microsoft.com/en-us/dotnet/api/technicalanalysis.common.matype 'TechnicalAnalysis\.Common\.MAType')

Moving average type used for both MAs \(default 1 = EMA; values: 0=SMA, 1=EMA, 2=WMA, 3=DEMA, 4=TEMA, 5=TRIMA, 6=KAMA, 7=MAMA, 8=T3, 9=HMA, 10=DISABLED, 11=DEFAULT, 12=ZLEMA, 13=RMA, 14=VIDYA, 15=ALMA, 16=SSF; `MAType.DEFAULT` \(or `(MAType)int.MinValue`\) selects the default\)\.

#### Returns
[PvoResult](PvoResult.md 'TechnicalAnalysis\.Functions\.PvoResult')  
The values, from the bar `BegIdx`\.