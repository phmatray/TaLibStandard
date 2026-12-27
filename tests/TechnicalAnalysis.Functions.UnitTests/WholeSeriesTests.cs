// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using System.Reflection;

namespace TechnicalAnalysis.Functions.UnitTests;

public class WholeSeriesTests
{
    private static readonly double[] s_close = [1, 5, 3, 8, 2, 9];

    [Fact]
    public void AnAlignedValueIsAtTheIndexOfItsBar()
    {
        MaxResult result = TAMath.Max(s_close, 3);

        result.Align(result.Real).ShouldBe([double.NaN, double.NaN, 5, 8, 8, 9]);
    }

    [Fact]
    public void ASeriesShorterThanTheWarmUpHasNoValue()
    {
        MaxResult result = TAMath.Max([1, 2], 3);

        result.Align(result.Real).ShouldBe([double.NaN, double.NaN]);
    }

    [Fact]
    public void AStartIndexKeepsTheBars()
    {
        MaxResult result = TAMath.Max(4, 5, s_close, 3);

        result.Align(result.Real).ShouldBe([double.NaN, double.NaN, double.NaN, double.NaN, 8, 9]);
    }

    /// <summary>Each overload gives its arguments in the right order: same result as the one with indexes.</summary>
    [Fact]
    public void EveryFunctionHasAnOverloadWithoutIndexes()
    {
        MethodInfo[] all = typeof(TAMath).GetMethods(BindingFlags.Public | BindingFlags.Static);
        MethodInfo[] indexed = [.. all.Where(m => m.GetParameters() is [{ Name: "startIdx" }, { Name: "endIdx" }, ..]
            && m.GetParameters().All(p => p.ParameterType != typeof(float[])))];
        indexed.Length.ShouldBeGreaterThan(90);

        foreach (MethodInfo method in indexed)
        {
            ParameterInfo[] parameters = method.GetParameters()[2..];
            MethodInfo whole = typeof(TAMath).GetMethod(method.Name, [.. parameters.Select(p => p.ParameterType)])
                .ShouldNotBeNull(method.Name);
            whole.GetParameters().Select(p => (p.Name, p.RawDefaultValue))
                .ShouldBe(parameters.Select(p => (p.Name, p.RawDefaultValue)), method.Name);

            // Every series and every option is different, so that two swapped arguments show.
            object?[] arguments = [.. parameters.Select((p, i) => p.ParameterType == typeof(double[])
                ? Enumerable.Range(0, 300).Select(bar => 50 + (10 * Math.Sin(bar * (i + 1) / 7.0)) + i).ToArray()
                : p.HasDefaultValue ? p.DefaultValue
                : p.ParameterType == typeof(int) ? 3 + i
                : p.ParameterType == typeof(double) ? 0.1 * (i + 1)
                : Activator.CreateInstance(p.ParameterType))];
            object expected = method.Invoke(null, [0, 299, .. arguments])!;
            object actual = whole.Invoke(null, arguments)!;

            foreach (PropertyInfo property in expected.GetType().GetProperties())
            {
                property.GetValue(actual).ShouldBeEquivalentTo(property.GetValue(expected), $"{method.Name}.{property.Name}");
            }
        }
    }
}
