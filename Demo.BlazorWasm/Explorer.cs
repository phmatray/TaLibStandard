using System.Collections.Immutable;
using Ducky;

namespace Demo.BlazorWasm;

/// <summary>What the visitor has set. It survives moving from one function to another.</summary>
/// <param name="Symbol">The instrument every function is computed on.</param>
/// <param name="Bars">How many daily bars.</param>
/// <param name="ShowSpecimen">Whether pattern pages show their own example instead of the instrument.</param>
/// <param name="Args">Edited arguments, keyed by "Function.argument". Anything absent keeps its default.</param>
public sealed record ExplorerState(string Symbol, int Bars, bool ShowSpecimen, ImmutableDictionary<string, object> Args)
{
    public object Value(LibraryFunction function, Arg arg) => Args.GetValueOrDefault($"{function.Name}.{arg.Name}", arg.Default);
}

[DuckyAction]
public sealed record ShowInstrument(string Symbol);

[DuckyAction]
public sealed record ShowSpecimen;

[DuckyAction]
public sealed record ShowBars(int Count);

[DuckyAction]
public sealed record SetArg(string Function, string Arg, object Value);

[DuckyAction]
public sealed record ResetArgs(string Function);

public sealed class ExplorerSlice : Slice<ExplorerState>
{
    public ExplorerSlice()
    {
        On<ShowInstrument>((state, action) => state with { Symbol = action.Symbol, ShowSpecimen = false });
        On<ShowSpecimen>((state, _) => state with { ShowSpecimen = true });
        On<ShowBars>((state, action) => state with { Bars = action.Count });
        On<SetArg>((state, action) => state with { Args = state.Args.SetItem($"{action.Function}.{action.Arg}", action.Value) });
        On<ResetArgs>((state, action) => state with
        {
            Args = state.Args.RemoveRange(state.Args.Keys.Where(k => k.StartsWith(action.Function + ".", StringComparison.Ordinal))),
        });
    }

    protected override ExplorerState Initial { get; } =
        new("ARC", 120, true, []);
}
