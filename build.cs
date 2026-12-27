#:package Isotope.DotNet
#:property GenerateDocumentationFile=true
#:property NoWarn=$(NoWarn);CS1591;CA1822
// TaLibStandard's build (docs/adr/0039): CI and the release run `dotnet run build.cs -- <targets>`,
// e.g. `dotnet run build.cs -- test pack`. `dotnet run build.cs` lists the targets.
// The two properties above: IDE0005 needs the documentation file, and a target that reads no option stays an instance method.
// The version comes from the git tag, through MinVer: no target takes one.
using Isotope;

return await new RepoBuild(args).Run();

internal partial class RepoBuild(string[] args) : IsotopeBuild(args)
{
    private const string Solution = "TaLibStandard.sln";
    private const string Packages = "artifacts/pkg";

    private string Configuration => Option("Release");   // --configuration

    [Target]
    private Cmd Restore() => DotNet.Restore(Solution);

    [Target, After(nameof(Restore))]
    private Cmd Compile() => DotNet.Build(Solution, Configuration, noRestore: true);

    [Target, After(nameof(Compile))]
    private Cmd Test() => DotNet.Test(Solution, Configuration, noBuild: true, extra: ["--logger", "trx;LogFileName=test-results.trx"]);

    // Compares each package with the last release on nuget.org (docs/adr/0044).
    [Target, After(nameof(Compile))]
    private Cmd[] Pack()
    {
        if (Directory.Exists(Packages))
        {
            Directory.Delete(Packages, recursive: true); // the release pushes every package in it
        }

        return [PackOne("Common"), PackOne("Functions"), PackOne("Candles")];
    }

    // The Blazor demo, for GitHub Pages.
    [Target, After(nameof(Compile))]
    private Cmd PublishDemo() => DotNet.Publish("Demo.BlazorWasm", Configuration, output: "artifacts/demo", extra: ["-p:GHPages=true"]);

    private Cmd PackOne(string name) => DotNet.Pack($"src/TechnicalAnalysis.{name}", Configuration, noBuild: true, output: Packages);
}
