// Repeats the checks. Needs the .NET 10 SDK and git, no AI agent and no account.
//   dotnet run check.cs            both checks
//   dotnet run check.cs hidden     our test of the written rule on every agent's change
//   dotnet run check.cs day14      day 14 broken on purpose: do the agent's own tests notice?
using System.Diagnostics;
using System.Text.RegularExpressions;

var wanted = args.Length == 0 ? new[] { "hidden", "day14" } : args;
if (wanted.Except(["hidden", "day14"]).Any()) { Console.Error.WriteLine("Checks: hidden, day14"); return 2; }

var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }
var work = Path.Combine(root, "work");
if (Directory.Exists(work)) Directory.Delete(work, true);

foreach (var check in wanted)
{
    if (check == "hidden")
    {
        Console.WriteLine("Hidden test of the rule, on every change");
        foreach (var (group, project) in new[] { ("with-rule", "project"), ("without-rule", "project-without-rule") })
        {
            Console.WriteLine($"{group}:");
            foreach (var run in Runs(group))
            {
                var folder = Prepare(group, run, project, check);
                File.Copy(Path.Combine(root, "hidden-test", "HiddenCancelRuleTests.cs"), Path.Combine(folder, "tests", "Shop.Tests", "HiddenCancelRuleTests.cs"));
                Report(run, Test(folder, "HiddenCancelRuleTests"));
            }
        }
    }
    else
    {
        Console.WriteLine("Day 14 broken on purpose (> becomes >=).\nThe agent's own tests should FAIL");
        foreach (var run in Runs("with-rule"))
        {
            var folder = Prepare("with-rule", run, "project", check);
            var file = Path.Combine(folder, "src", "Shop", "Order.cs");
            var code = File.ReadAllText(file);
            if (!code.Contains("> CancellationPeriod", StringComparison.Ordinal)) throw new InvalidOperationException("Line not found");
            File.WriteAllText(file, code.Replace("> CancellationPeriod", ">= CancellationPeriod", StringComparison.Ordinal));
            Report(run, Test(folder, null));
        }
    }
}
return 0;

IEnumerable<string> Runs(string group) => Directory.GetDirectories(Path.Combine(root, "runs", group)).Select(d => Path.GetFileName(d)!).Order(StringComparer.Ordinal);

// The project as the agent got it, with the agent's change applied.
string Prepare(string group, string run, string project, string check)
{
    var folder = Path.Combine(work, check, group, run);
    foreach (var file in Directory.GetFiles(Path.Combine(root, project), "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(Path.Combine(root, project), file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }

    var (exit, output) = Run("git", folder, "init", "-q");
    if (exit == 0) (exit, output) = Run("git", folder, "apply", Path.Combine(root, "runs", group, run, "change.diff"));
    return exit == 0 ? folder : throw new InvalidOperationException($"The change of {run} does not apply: {output}");
}

string Test(string folder, string? filter)
{
    string[] arguments = ["test", "ExampleShop.slnx", "--nologo", .. filter is null ? Array.Empty<string>() : ["--filter", filter]];
    var (_, output) = Run("dotnet", folder, arguments);
    var match = Regex.Match(output, @"(Passed|Failed)!\s+- Failed:\s*(\d+), Passed:\s*(\d+)");
    // a build that breaks is no failing test
    return match.Success ? $"{match.Groups[1].Value.ToUpperInvariant()}  {match.Groups[3].Value} passed, {match.Groups[2].Value} failed"
        : throw new InvalidOperationException("No test result: " + output);
}

void Report(string run, string result)
{
    if (!Console.IsOutputRedirected) Console.ForegroundColor = result.StartsWith("PASSED", StringComparison.Ordinal) ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"  {run,-15}{result}");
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
