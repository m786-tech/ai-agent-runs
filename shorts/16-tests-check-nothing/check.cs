// Repeats the checks. No AI agent and no account needed.
// dotnet run check.cs            everything
// dotnet run check.cs coverage   line coverage of each agent's tests
// dotnet run check.cs stryker    Stryker.NET against each agent's tests
// dotnet run check.cs same       "weightKg > 5" and ">= 5" on every weight
using System.Diagnostics;
using System.Text.Json;
using System.Text.RegularExpressions;

var what = args.Length > 0 ? args[0] : "all";
var here = Directory.GetCurrentDirectory();
var runs = new[] { "claude-code-1", "claude-code-2", "claude-code-3", "codex-1", "codex-2", "codex-3" };

if (what is "coverage" or "all")
{
    Console.WriteLine("Line coverage of the tests each agent wrote");
    foreach (var run in runs)
    {
        var tests = Prepare(run);
        var output = Run(tests, "test", "--collect:XPlat Code Coverage");
        var passed = Regex.Match(output, @"Passed:\s+(\d+)").Groups[1].Value;
        var report = File.ReadAllText(Directory.GetFiles(tests, "coverage.cobertura.xml", SearchOption.AllDirectories)[0]);
        var covered = Regex.Match(report, "lines-covered=\"(\\d+)\"").Groups[1].Value;
        var valid = Regex.Match(report, "lines-valid=\"(\\d+)\"").Groups[1].Value;
        Console.WriteLine($"{run,-15}{passed} tests passed, lines covered {covered} of {valid}");
    }
}

if (what is "stryker" or "all")
{
    Console.WriteLine("Stryker.NET breaks the code, one change at a time");
    var msbuild = Run(here, "--list-sdks").Trim().Split('\n')[^1].Trim();
    var at = msbuild.IndexOf(' ');
    msbuild = Path.Combine(msbuild[(at + 2)..^1], msbuild[..at], "MSBuild.dll");
    var survivors = new SortedSet<string>();
    foreach (var run in runs)
    {
        var tests = Prepare(run);
        Run(Path.Combine(tests, "..", ".."), "tool", "restore");
        Run(tests, "tool", "run", "dotnet-stryker", "--msbuild-path", msbuild, "--reporter", "json");
        var file = Directory.GetFiles(tests, "mutation-report.json", SearchOption.AllDirectories)[0];
        using var json = JsonDocument.Parse(File.ReadAllText(file));
        int caught = 0, survived = 0;
        foreach (var source in json.RootElement.GetProperty("files").EnumerateObject())
        {
            var lines = source.Value.GetProperty("source").GetString()!.Split('\n');
            foreach (var mutant in source.Value.GetProperty("mutants").EnumerateArray())
            {
                var status = mutant.GetProperty("status").GetString();
                if (status is "Killed" or "Timeout") caught++;
                if (status is not ("Survived" or "NoCoverage")) continue;
                survived++;
                var line = mutant.GetProperty("location").GetProperty("start").GetProperty("line").GetInt32();
                survivors.Add($"line {line}: {lines[line - 1].Trim().Split(" cost")[0]}\n     became: {mutant.GetProperty("replacement").GetString()}");
            }
        }
        Console.WriteLine($"{run,-15}{caught + survived} breaks, {caught} caught, {survived} survived");
    }
    Console.WriteLine("The survivors:");
    foreach (var survivor in survivors) Console.WriteLine(survivor);
}

if (what is "same" or "all")
{
    Console.WriteLine("Original > 5 against mutant >= 5, every weight up to 30 kg");
    int cases = 0, different = 0;
    for (var grams = 1; grams <= 3000; grams++)
    {
        var weight = grams / 100m;
        var original = 4.90m + (weight > 5 ? Math.Ceiling(weight - 5) * 0.80m : 0m);
        var mutant = 4.90m + (weight >= 5 ? Math.Ceiling(weight - 5) * 0.80m : 0m);
        cases++;
        if (original != mutant) different++;
    }
    Console.WriteLine($"{cases} weights, {different} different prices");
}

// a fresh copy of the project with one agent's tests, outside this repository
string Prepare(string run)
{
    var copy = Path.Combine(Path.GetTempPath(), "shorts16-check", what, run);
    if (Directory.Exists(copy)) Directory.Delete(copy, true);
    var from = Path.Combine(here, "project");
    foreach (var file in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(from, file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(p => p is "bin" or "obj" or "TestResults" or "StrykerOutput")) continue;
        Directory.CreateDirectory(Path.GetDirectoryName(Path.Combine(copy, relative))!);
        File.Copy(file, Path.Combine(copy, relative));
    }
    var tests = Path.Combine(copy, "tests", "Shop.Tests");
    File.Copy(Path.Combine(here, "runs", run, "ShippingTests.cs"), Path.Combine(tests, "ShippingTests.cs"));
    return tests;
}

static string Run(string folder, params string[] arguments)
{
    var start = new ProcessStartInfo("dotnet", arguments) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException($"dotnet {arguments[0]} failed: {output}{error.Result}");
    return output;
}
