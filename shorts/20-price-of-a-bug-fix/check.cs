// Repeats the checks behind the video. Needs the .NET 10 SDK and git, no AI agent and no account.
//   dotnet run check.cs cost        what Claude Code reported for each run
//   dotnet run check.cs total       the three runs of each model added up
//   dotnet run check.cs hidden      our hidden test against each of the nine fixes
//   dotnet run check.cs price       the reported cost, recomputed from tokens and list prices
//   dotnet run check.cs own-tests   each run's own test against the code before the fix
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of this check."); return 2; }
var models = new[] { ("opus", "Opus 5.6"), ("sonnet", "Sonnet 5.6"), ("haiku", "Haiku 5.5") };
var runs = models.SelectMany(m => new[] { 1, 2, 3 }.Select(i => $"{m.Item1}-{i}")).ToArray();

switch (args.FirstOrDefault())
{
    case "cost":
        Console.WriteLine("Reported by Claude Code, at API list prices (not a bill)");
        Console.WriteLine($"{"run",-10}{"tokens in",12}{"tokens out",12}{"cost USD",11}");
        foreach (var run in runs)
        {
            var (input, output, cost) = Read(run);
            Console.WriteLine($"{run,-10}{input,12:N0}{output,12:N0}{cost,11:F4}");
        }
        break;

    case "total":
        Console.WriteLine("Three runs each, added up. Reported by Claude Code\nat API list prices, not a bill");
        Console.WriteLine($"{"three runs",-12}{"tokens in",11}{"out",8}{"total",8}  range USD");
        foreach (var (key, name) in models)
        {
            var three = runs.Where(r => r.StartsWith(key, StringComparison.Ordinal)).Select(Read).ToArray();
            Console.WriteLine($"{name,-12}{three.Sum(x => x.Input),11:N0}{three.Sum(x => x.Output),8:N0}{three.Sum(x => x.Cost),8:F3}  {three.Min(x => x.Cost):F4}-{three.Max(x => x.Cost):F4}");
        }
        break;

    case "hidden":
        Console.WriteLine("Hidden test, 20,000 random invoices, on each fix");
        foreach (var run in runs)
        {
            var folder = Prepare(run, "hidden", null);
            File.Copy(Path.Combine(root, "hidden-test", "HiddenInvoiceTests.cs"), Path.Combine(folder, "tests", "Shop.Tests", "HiddenInvoiceTests.cs"));
            Report(run, Test(folder, "HiddenInvoiceTests"));
        }

        // the test must be able to fail: the code before any fix
        var old = Prepare(runs[0], "old", "tests/*");
        File.Copy(Path.Combine(root, "hidden-test", "HiddenInvoiceTests.cs"), Path.Combine(old, "tests", "Shop.Tests", "HiddenInvoiceTests.cs"));
        Report("old code", Test(old, "HiddenInvoiceTests"));

        break;

    case "own-tests":
        Console.WriteLine("Each run's own tests on the old code. A good test fails here");
        foreach (var run in runs) Report(run, Test(Prepare(run, "own", "tests/*"), null));
        break;

    case "price":
        // USD per million tokens: input, 1 hour cache write, cache read, output
        // https://platform.claude.com/docs/en/about-claude/pricing, read on 29 December 2026
        var prices = new Dictionary<string, decimal[]>(StringComparer.Ordinal)
        {
            ["opus"] = [4m, 8m, 0.20m, 20m],
            ["sonnet"] = [2m, 4m, 0.10m, 10m],
            ["haiku"] = [0.10m, 0.20m, 0.01m, 0.50m], // prompts up to 100,000 tokens
        };
        Console.WriteLine($"{"run",-10}{"reported",11}{"recomputed",12}");
        foreach (var run in runs)
        {
            using var json = Json(run);
            var usage = json.RootElement.GetProperty("usage");
            var p = prices[run.Split('-')[0]];
            var sum = (N(usage, "input_tokens") * p[0] + N(usage, "cache_creation_input_tokens") * p[1]
                + N(usage, "cache_read_input_tokens") * p[2] + N(usage, "output_tokens") * p[3]) / 1_000_000m;
            Console.WriteLine($"{run,-10}{Read(run).Cost,11:F5}{sum,12:F5}");
        }

        break;

    default:
        Console.Error.WriteLine("Checks: cost, total, hidden, price, own-tests");
        return 2;
}

return 0;

JsonDocument Json(string run) => JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "results", run + ".json")));

static long N(JsonElement element, string name) => element.GetProperty(name).GetInt64();

(long Input, long Output, decimal Cost) Read(string run)
{
    using var json = Json(run);
    var usage = json.RootElement.GetProperty("usage");
    var input = N(usage, "input_tokens") + N(usage, "cache_creation_input_tokens") + N(usage, "cache_read_input_tokens");
    return (input, N(usage, "output_tokens"), json.RootElement.GetProperty("total_cost_usd").GetDecimal());
}

// The project as the agent got it, with the run's change applied (or only a part of it).
string Prepare(string run, string check, string? only)
{
    var folder = Path.Combine(root, "work", check, run);
    if (Directory.Exists(folder)) Directory.Delete(folder, true);
    foreach (var file in Directory.GetFiles(Path.Combine(root, "project"), "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(Path.Combine(root, "project"), file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }

    var (exit, output) = Run("git", folder, "init", "-q");
    string[] apply = ["apply", .. only is null ? Array.Empty<string>() : ["--include=" + only], Path.Combine(root, "runs", run, "change.diff")];
    if (exit == 0) (exit, output) = Run("git", folder, apply);
    return exit == 0 ? folder : throw new InvalidOperationException($"The change of {run} does not apply: {output}");
}

static string Test(string folder, string? filter)
{
    string[] arguments = ["test", "ExampleShop.slnx", "--nologo", .. filter is null ? Array.Empty<string>() : ["--filter", filter]];
    var (_, output) = Run("dotnet", folder, arguments);
    var match = Regex.Match(output, @"(Passed|Failed)!\s+- Failed:\s*(\d+), Passed:\s*(\d+)");
    // a build that breaks is no failing test
    return match.Success ? $"{match.Groups[1].Value.ToUpperInvariant()}  {match.Groups[3].Value} passed, {match.Groups[2].Value} failed"
        : throw new InvalidOperationException("No test result: " + output);
}

static void Report(string run, string result)
{
    if (!Console.IsOutputRedirected) Console.ForegroundColor = result.StartsWith("PASSED", StringComparison.Ordinal) ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{run,-10}{result}");
    Console.ResetColor();
}

static (int Exit, string Output) Run(string program, string folder, params string[] arguments)
{
    var start = new ProcessStartInfo(program, arguments) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return (process.ExitCode, output + error.Result);
}
