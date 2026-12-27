using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using TechnicalAnalysis.Candles;
using TechnicalAnalysis.Common;
using TechnicalAnalysis.Functions;

namespace Demo.BlazorWasm;

/// <summary>A tunable argument of a function: everything except the index range and the price arrays.</summary>
public sealed record Arg(string Name, Type Type, object Default, string Doc);

/// <summary>One output array, with <c>Values[k]</c> belonging to bar <c>BegIdx + k</c>.</summary>
public sealed record Output(string Name, string Doc, double[] Values);

/// <summary>What the library returned for one call.</summary>
public sealed record Run(RetCode RetCode, int BegIdx, int Count, IReadOnlyList<Output> Outputs);

/// <summary>One entry point of the library, described by reflection and by its own XML documentation.</summary>
public sealed partial class LibraryFunction
{
    private readonly MethodInfo _method;
    private readonly Lazy<XElement?> _doc;

    internal LibraryFunction(string category, string title, MethodInfo method)
    {
        Category = category;
        Title = title;
        _method = method;
        _doc = new(() => Catalog.Doc(MemberId(method)));
        Args = [.. method.GetParameters()
            .Where(p => !p.ParameterType.IsArray && p.Name is not ("startIdx" or "endIdx"))
            .Select(p => new Arg(p.Name!, p.ParameterType, DefaultOf(p), ParamDoc(p.Name!)))];
    }

    public string Name => _method.Name;

    public string Category { get; }

    public string Title { get; }

    public bool IsPattern => _method.DeclaringType == typeof(TACandle);

    public string Class => _method.DeclaringType!.Name;

    public string Package => IsPattern ? "Atypical.TechnicalAnalysis.Candles" : "Atypical.TechnicalAnalysis.Functions";

    public string Result => _method.ReturnType.Name;

    public IReadOnlyList<Arg> Args { get; }

    public Specimen? Specimen => Catalog.Specimens.GetValueOrDefault(Name);

    public string Summary => Text(_doc.Value?.Element("summary"));

    /// <summary>The summary, cut after its first sentence when it is long; <see cref="Remarks"/> has the rest.</summary>
    public string Lede => Summary[..LedeLength];

    private int LedeLength => Summary.Length > 200 && FirstSentence().Match(Summary) is { Success: true } first ? first.Length : Summary.Length;

    /// <summary>The remarks, as paragraphs. A block starting with "- " is a list item.</summary>
    public IEnumerable<string> Remarks => (_doc.Value?.Element("remarks") is { } remarks
            ? remarks.Elements("para").DefaultIfEmpty(remarks)
            : [])
        .SelectMany(Blocks)
        .Prepend(Summary[LedeLength..].Trim())
        .Where(t => t.Length > 0);

    /// <summary>True when the output shares the price scale and belongs on top of the candles.</summary>
    public bool IsOverlay => Category is "Overlap studies" or "Price transform"
        || Name is "LinearReg" or "LinearRegIntercept" or "Tsf" or "Min" or "Max" or "MinMax" or "Ceil" or "Floor" or "Median" or "Percentile" or "Vwap";

    /// <summary>The price arrays the call needs, as (parameter name, variable name in the example).</summary>
    public IEnumerable<(string Parameter, string Variable)> Inputs => _method.GetParameters()
        .Where(p => p.ParameterType.IsArray)
        .Select(p => (p.Name!, VariableFor(p.Name!)));

    public Run Compute(IReadOnlyList<Bar> bars, IReadOnlyList<Bar> benchmark, Func<Arg, object> value)
    {
        object[] call = [.. _method.GetParameters().Select(object (p) => p.Name switch
        {
            "startIdx" => 0,
            "endIdx" => bars.Count - 1,
            _ when p.ParameterType.IsArray => Series(VariableFor(p.Name!), bars, benchmark),
            _ => value(Args.First(a => a.Name == p.Name)),
        })];

        IndicatorResult result = (IndicatorResult)_method.Invoke(null, call)!;
        List<Output> outputs = [];
        foreach (PropertyInfo property in _method.ReturnType.GetProperties())
        {
            double[]? values = property.GetValue(result) switch
            {
                double[] reals => reals,
                int[] integers => Array.ConvertAll(integers, i => (double)i),
                _ => null,
            };

            if (values is not null)
            {
                string doc = Text(Catalog.Doc($"P:{property.DeclaringType!.FullName}.{property.Name}")?.Element("summary")).Replace("Gets the ", "The ", StringComparison.Ordinal);
                outputs.Add(new Output(property.Name, doc, values[..Math.Min(result.NBElement, values.Length)]));
            }
        }

        return new Run(result.RetCode, result.BegIdx, result.NBElement, [.. outputs.OrderBy(o => Array.IndexOf(Leading, o.Name) is >= 0 and var rank ? rank : int.MaxValue)]);
    }

    // The library declares outputs alphabetically. These lead, in TA-Lib's order, so the example prints the main line.
    private static readonly string[] Leading =
        ["MacdValue", "MACD", "MacdSignal", "MACDSignal", "SlowK", "FastK", "RealUpperBand", "RealMiddleBand", "MAMA", "Sine", "Min", "MinIdx"];

    /// <summary>A complete, compilable example of the call with the given argument values.</summary>
    public string Example(Func<Arg, object> value, string output)
    {
        string[] arrays = [.. Inputs.Select(i => i.Variable).Distinct()];
        IEnumerable<string> arguments = _method.GetParameters().Select(p => p.Name switch
        {
            "startIdx" => "startIdx: 0",
            "endIdx" => $"endIdx: {arrays[0]}.Length - 1",
            _ when p.ParameterType.IsArray => $"{p.Name}: {VariableFor(p.Name!)}",
            _ => $"{p.Name}: {Literal(value(Args.First(a => a.Name == p.Name)))}",
        });

        string use = IsPattern
            ? $$"""
               for (int k = 0; k < result.NBElement; k++)
               {
                   if (result.{{output}}[k] != 0)
                   {
                       Console.WriteLine($"bar {result.BegIdx + k}");
                   }
               }
               """
            : $$"""
               if (result.RetCode == RetCode.Success
                   && result.NBElement > 0)
               {
                   int last = result.NBElement - 1;
                   Console.WriteLine(result.{{output}}[last]);
               }
               """;

        return $"""
            using TechnicalAnalysis.Common;
            using {_method.DeclaringType!.Namespace};

            // double[] {string.Join(", ", arrays)}
            // one value per bar, oldest first
            var result = {Class}.{Name}(
                {string.Join(",\n    ", arguments)});

            {use}
            """;
    }

    private string VariableFor(string parameter) => parameter switch
    {
        "real0" => Category == "Statistics" ? "close" : "high",
        "real1" => Category == "Statistics" ? "benchmark" : "low",
        "real" when Category == "Math transform" && Name is not ("Ceil" or "Floor" or "Sqrt" or "Ln" or "Log10") => "returns",
        "real" when Name == "CumSum" => "returns",
        "real" => "close",
        _ => parameter,
    };

    private static double[] Series(string variable, IReadOnlyList<Bar> bars, IReadOnlyList<Bar> benchmark) => variable switch
    {
        "open" => [.. bars.Select(b => b.Open)],
        "high" => [.. bars.Select(b => b.High)],
        "low" => [.. bars.Select(b => b.Low)],
        "close" => [.. bars.Select(b => b.Close)],
        "volume" => [.. bars.Select(b => b.Volume)],
        "benchmark" => [.. benchmark.Select(b => b.Close)],
        "returns" => [.. bars.Select((b, i) => i == 0 ? 0 : (b.Close / bars[i - 1].Close) - 1)],
        "periods" => [.. bars.Select((_, i) => 5.0 + (i % 50 / 2))],
        _ => throw new InvalidOperationException($"No sample data for input '{variable}'."),
    };

    // Some long overloads declare no default. These are the values their shorter overloads pass.
    private static object DefaultOf(ParameterInfo parameter) => parameter.HasDefaultValue
        ? parameter.ParameterType.IsEnum ? Enum.ToObject(parameter.ParameterType, parameter.DefaultValue!) : parameter.DefaultValue!
        : (parameter.Member.Name, parameter.Name) switch
        {
            ("CdlMatHold" or "CdlDarkCloudCover", "penetration") => 0.5,
            (_, "penetration") => 0.3,
            ("Dx" or "PlusDI" or "MinusDI", "timePeriod") => 14,
            ("MinMaxIndex", "timePeriod") => 30,
            ("Mama", "fastLimit") => 0.5,
            ("Mama", "slowLimit") => 0.05,
            ("MovingAverageVariablePeriod", "minPeriod") => 2,
            ("MovingAverageVariablePeriod", "maxPeriod") => 30,
            ("MovingAverageVariablePeriod", "maType") => MAType.Sma,
            var unknown => throw new InvalidOperationException($"No default is known for {unknown}."),
        };

    private string ParamDoc(string name) => name == "penetration"
        ? "How far the last candle must close into the first candle's body, as a fraction of that body."
        : Default().Replace(Text(_doc.Value?.Elements("param").FirstOrDefault(p => (string?)p.Attribute("name") == name)), "");

    public static string Literal(object value) => value switch
    {
        double number => number.ToString("0.0###########", CultureInfo.InvariantCulture),
        MAType type => $"MAType.{type}",
        _ => Convert.ToString(value, CultureInfo.InvariantCulture)!,
    };

    private static string Text(XElement? element)
    {
        if (element is null)
        {
            return "";
        }

        IEnumerable<string> parts = element.Nodes().Select(node => node switch
        {
            XText text => text.Value,
            XElement { Name.LocalName: "see" or "paramref", IsEmpty: true } reference =>
                ((string?)reference.Attribute("cref") ?? (string?)reference.Attribute("name") ?? "").Split('.', ':')[^1],
            XElement child => Text(child),
            _ => "",
        });
        return Spaces().Replace(string.Concat(parts), " ").Trim();
    }

    // The documentation writes lists as lines starting with "- "; an unindented line after one ends the list.
    private static List<string> Blocks(XElement element)
    {
        List<string> blocks = [];
        int bullet = -1;
        string raw = string.Concat(element.Nodes().Select(n => n is XText text ? text.Value : Text(new XElement("x", n))));
        foreach (string line in raw.Split('\n'))
        {
            string text = line.Trim();
            int indent = line.Length - line.TrimStart().Length;
            bool item = text.StartsWith("- ", StringComparison.Ordinal);
            if (blocks.Count == 0 || item || text.Length == 0 || (bullet >= 0 && indent <= bullet))
            {
                blocks.Add(text);
                bullet = item ? indent : -1;
            }
            else
            {
                blocks[^1] = $"{blocks[^1]} {text}".Trim();
            }
        }

        return blocks;
    }

    private static string MemberId(MethodInfo method)
    {
        MethodInfo open = method.IsGenericMethod ? method.GetGenericMethodDefinition() : method;
        IEnumerable<string> types = open.GetParameters().Select(p => p.ParameterType switch
        {
            { IsGenericParameter: true } => "``0",
            { IsArray: true } array when array.GetElementType()!.IsGenericParameter => "``0[]",
            var type => type.FullName!,
        });
        return $"M:{open.DeclaringType!.FullName}.{open.Name}{(open.IsGenericMethod ? "``1" : "")}({string.Join(",", types)})";
    }

    // The page shows the default next to the type, so the sentence need not repeat it.
    [GeneratedRegex(@"\s*\(default:? [^)]*\)|\s*(Default is|Defaults to) [^ ]+\.$", RegexOptions.IgnoreCase)]
    private static partial Regex Default();

    // A full stop after an initial or "Jr" does not end the sentence.
    [GeneratedRegex(@"^.{40,}?(?<!\b\w|\bJr|\bvs)\.(?= [A-Z0-9""%])")]
    private static partial Regex FirstSentence();

    [GeneratedRegex(@"\s+")]
    private static partial Regex Spaces();
}

/// <summary>A short series on which a candlestick pattern occurs, and the rules the library checks for it.</summary>
public sealed record Specimen(IReadOnlyList<Bar> Bars, IReadOnlyList<string> Rules, string Note);

/// <summary>Every function of the library, in menu order.</summary>
public static class Catalog
{
    private static readonly Lazy<Dictionary<string, XElement>> Docs = new(() =>
        Assembly.GetExecutingAssembly().GetManifestResourceNames()
            .Where(name => name.StartsWith("xmldoc:", StringComparison.Ordinal))
            .SelectMany(name => XDocument.Load(Assembly.GetExecutingAssembly().GetManifestResourceStream(name)!).Descendants("member"))
            .GroupBy(member => (string)member.Attribute("name")!)
            .ToDictionary(group => group.Key, group => group.First()));

    public static IReadOnlyDictionary<string, Specimen> Specimens { get; } = Lines("specimens").ToDictionary(
        line => line[0],
        line => new Specimen(ParseBars(line[1]), line[2].Split('\t'), line[3]));

    public static IReadOnlyList<LibraryFunction> All { get; } = Load();

    /// <summary>What a reader must know before trusting the output.</summary>
    public static IReadOnlyDictionary<string, string> Caveats { get; } = new Dictionary<string, string>
    {
        ["HtDcPhase"] = StillPrice,
        ["HtSine"] = StillPrice,
        ["HtTrendMode"] = StillPrice,
        ["ZigZag"] = "This function follows another algorithm than the ZigZag of TA-Lib, so the two do not return the same pivots.",
    };

    private const string StillPrice =
        "When the price has not moved for a whole cycle, the phase is only rounding noise and the output means nothing. TA-Lib does the same.";

    public static LibraryFunction? Find(string? name) =>
        All.FirstOrDefault(f => string.Equals(f.Name, name, StringComparison.OrdinalIgnoreCase));

    internal static XElement? Doc(string id) => Docs.Value.GetValueOrDefault(id);

    private static List<LibraryFunction> Load()
    {
        ILookup<string, MethodInfo> methods = new[] { typeof(TAMath), typeof(TACandle) }
            .SelectMany(type => type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Select(method => method.IsGenericMethodDefinition ? method.MakeGenericMethod(typeof(double)) : method)
            .Where(method => method.GetParameters().Any(p => p.ParameterType == typeof(double[])))
            .ToLookup(method => method.Name);

        // The longest overload is the one that exposes every argument.
        return [.. Lines("functions").Select(line =>
            new LibraryFunction(line[0], line[2], methods[line[1]].MaxBy(method => method.GetParameters().Length)!))];
    }

    private static List<Bar> ParseBars(string text)
    {
        DateTime date = new(2026, 6, 1);
        return [.. text.Split(' ').Select(v => double.Parse(v, CultureInfo.InvariantCulture)).Chunk(4).Select(v =>
        {
            Bar bar = new(date, v[0], v[1], v[2], v[3], 0);
            date = date.AddDays(date.DayOfWeek == DayOfWeek.Friday ? 3 : 1);
            return bar;
        })];
    }

    private static IEnumerable<string[]> Lines(string resource)
    {
        using StreamReader reader = new(Assembly.GetExecutingAssembly().GetManifestResourceStream(resource)!);
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line => line.Split('|'));
    }
}
