// Repeats the checks of the invoice bug. Needs the .NET 10 SDK and git, no AI agent and no account.
//   dotnet run check.cs                    all checks
//   dotnet run check.cs hidden             our hidden test against every agent's fix
//   dotnet run check.cs wrong-fixes        each agent's own tests against two wrong fixes
//   dotnet run check.cs comment            is the comment about banker's rounding true?
using System.Diagnostics;
using System.Text.RegularExpressions;

var known = new[] { "hidden", "wrong-fixes", "comment" };
var wanted = args.Length == 0 ? known : args;
if (wanted.Except(known).Any()) { Console.Error.WriteLine("Checks: " + string.Join(", ", known)); return 2; }

var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of the repository."); return 2; }
var work = Path.Combine(root, "work");
if (Directory.Exists(work)) Directory.Delete(work, true);
var runs = Directory.GetDirectories(Path.Combine(root, "runs", "invoice-bug")).Select(d => Path.GetFileName(d)!).Order(StringComparer.Ordinal).ToArray();

foreach (var check in wanted)
{
    Console.WriteLine();
    if (check == "hidden")
    {
        Console.WriteLine("Hidden test, 20,000 random invoices,\nagainst each agent's fix");
        foreach (var run in runs)
        {
            var folder = Prepare(run, check);
            // only our test: the agent's own tests are left out here
            File.Copy(Path.Combine(root, "hidden-test", "HiddenInvoiceTests.cs"), Path.Combine(folder, "tests", "Shop.Tests", "HiddenInvoiceTests.cs"));
            Report(run, "", Test(folder, "HiddenInvoiceTests"));
        }

        Console.WriteLine("The same test on the two wrong fixes must fail");
        foreach (var wrong in new[] { "first-line", "last-line" })
        {
            var folder = Prepare(runs[0], Path.Combine(check, wrong));
            File.Copy(Path.Combine(root, "hidden-test", "HiddenInvoiceTests.cs"), Path.Combine(folder, "tests", "Shop.Tests", "HiddenInvoiceTests.cs"));
            File.WriteAllText(Path.Combine(folder, "src", "Shop", "Invoice.cs"), File.ReadAllText(Path.Combine(root, "wrong-fixes", wrong + ".cs")));
            Report("wrong fix", wrong, Test(folder, "HiddenInvoiceTests"));
        }
    }
    else if (check == "wrong-fixes")
    {
        Console.WriteLine("Each agent's own tests against two wrong fixes.\nA good test fails here");
        foreach (var run in runs)
        {
            var folder = Prepare(run, check);
            foreach (var wrong in new[] { "first-line", "last-line" })
            {
                // written, not copied: a copy keeps its old time, and the build would keep the program of the previous fix
                File.WriteAllText(Path.Combine(folder, "src", "Shop", "Invoice.cs"), File.ReadAllText(Path.Combine(root, "wrong-fixes", wrong + ".cs")));
                Report(run, wrong, Test(folder, null));
            }
        }
    }
    else
    {
        Console.WriteLine("The hidden test on the fixes that name AwayFromZero,\nwith banker's rounding in its place");
        foreach (var run in runs)
        {
            var folder = Prepare(run, check);
            var file = Path.Combine(folder, "src", "Shop", "Invoice.cs");
            var code = File.ReadAllText(file);
            if (!code.Contains(", MidpointRounding.AwayFromZero", StringComparison.Ordinal)) continue;
            File.WriteAllText(file, code.Replace(", MidpointRounding.AwayFromZero", ", MidpointRounding.ToEven", StringComparison.Ordinal));
            File.Copy(Path.Combine(root, "hidden-test", "HiddenInvoiceTests.cs"), Path.Combine(folder, "tests", "Shop.Tests", "HiddenInvoiceTests.cs"));
            Report(run, "", Test(folder, "HiddenInvoiceTests"));
        }
    }
}
return 0;

// The project as the agent got it, with the agent's change applied.
string Prepare(string run, string check)
{
    var folder = Path.Combine(work, check, run);
    foreach (var file in Directory.GetFiles(Path.Combine(root, "project"), "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(Path.Combine(root, "project"), file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }

    var (exit, output) = Run("git", folder, "init", "-q");
    if (exit == 0) (exit, output) = Run("git", folder, "apply", Path.Combine(root, "runs", "invoice-bug", run, "change.diff"));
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

void Report(string run, string what, string result)
{
    if (!Console.IsOutputRedirected) Console.ForegroundColor = result.StartsWith("PASSED", StringComparison.Ordinal) ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine($"{run,-14}{what,-11}{result}");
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
