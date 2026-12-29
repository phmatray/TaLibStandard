// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the MIT License.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Reflection;
using TechnicalAnalysis.Common;

namespace TechnicalAnalysis.Functions.UnitTests;

// The setting is shared by the whole process: no other test may run at the same time.
[CollectionDefinition(nameof(LiveSettingsTests), DisableParallelization = true)]
[Collection(nameof(LiveSettingsTests))]
public class LiveSettingsTests
{
    [Fact]
    public void Update_WithMetastockCompatibility_GivesTheUsualValues()
    {
        Dictionary<string, string> usual = Values();
        TACore.Globals.Compatibility = Compatibility.Metastock;
        try
        {
            TAMath.Ema(0, 2, [1.0, 2.0, 9.0], 3).Real[0].ShouldNotBe(4.0);
            Values().ShouldBe(usual);
        }
        finally
        {
            TACore.Globals.Compatibility = Compatibility.Default;
        }
    }

    private static Dictionary<string, string> Values()
    {
        Random random = new(1);
        LiveBar[] bars = [.. Enumerable.Range(0, 200).Select(_ => 100 * (1 + random.NextDouble())).Select(price => new LiveBar(price, price + 2, price - 1, price + 1, 10 * price))];
        return typeof(Live).GetMethods(BindingFlags.Public | BindingFlags.Static).Where(method => method.Name != nameof(Live.Of)).ToDictionary(method => method.Name, method =>
        {
            object indicator = method.Invoke(null, [.. method.GetParameters().Select(parameter => parameter.DefaultValue)])!;
            MethodInfo update = indicator.GetType().GetMethod("Update")!;
            bool readsPrices = indicator.GetType().GenericTypeArguments[1] == typeof(double);
            return string.Join(' ', bars.Select(bar => update.Invoke(indicator, [readsPrices ? bar.Close : bar])));
        });
    }
}
