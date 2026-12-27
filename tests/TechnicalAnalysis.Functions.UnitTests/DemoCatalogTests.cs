// Copyright (c) 2023 Philippe Matray. All rights reserved.
// This file is part of TaLibStandard.
// TaLibStandard is licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for the full license text.
// For more information, visit https://github.com/phmatray/TaLibStandard.

using Demo.BlazorWasm;

namespace TechnicalAnalysis.Functions.UnitTests;

/// <summary>The reference site builds its pages from this catalogue, so a gap here is a broken page there.</summary>
public class DemoCatalogTests
{
    public static TheoryData<string> Names => [.. Catalog.All.Select(f => f.Name)];

    [Fact]
    public void Catalogue_lists_every_public_function()
    {
        IEnumerable<string> expected = typeof(TAMath).GetMethods()
            .Concat(typeof(Candles.TACandle).GetMethods())
            .Where(m => m.IsStatic)
            .Select(m => m.Name)
            .Distinct();

        Catalog.All.Select(f => f.Name).ShouldBe(expected, ignoreOrder: true);
        Catalog.Caveats.Keys.ShouldBeSubsetOf(Catalog.All.Select(f => f.Name));
    }

    [Fact]
    public void A_date_keeps_its_price_whatever_the_number_of_bars()
    {
        Market.Generate(Market.Instruments[0], 60).ShouldBe(Market.Generate(Market.Instruments[0], 500)[^60..]);
    }

    [Theory]
    [MemberData(nameof(Names))]
    public void Every_page_can_compute_its_function(string name)
    {
        LibraryFunction function = Catalog.Find(name)!;
        IReadOnlyList<Bar> bars = function.Specimen?.Bars ?? Market.Generate(Market.Instruments[0], 120);

        Run run = function.Compute(bars, Market.Generate(Market.Instruments[2], 120), arg => arg.Default);

        run.RetCode.ShouldBe(RetCode.Success);
        run.Count.ShouldBeGreaterThan(0);
        run.Outputs.ShouldNotBeEmpty();
        run.Outputs.SelectMany(o => o.Values).ShouldAllBe(v => double.IsFinite(v));
        if (function.IsPattern)
        {
            run.Outputs[0].Values.ShouldContain(v => v != 0, "the example series must show the pattern");
        }
    }
}
