// Repeats the checks. Needs the .NET 10 SDK and git, no AI agent and no account.
//   dotnet run check.cs              all checks
//   dotnet run check.cs table        what each run changed
//   dotnet run check.cs hidden       our hidden tests against every run's code
//   dotnet run check.cs wrong-fix    each run's own tests against a fix that is right in winter only
using System.Diagnostics;
using System.Text.RegularExpressions;

var known = new[] { "table", "hidden", "wrong-fix" };
var wanted = args.Length == 0 ? known : args;
if (wanted.Except(known).Any()) { Console.Error.WriteLine("Checks: " + string.Join(", ", known)); return 2; }

var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }
var work = Path.Combine(root, "work");
if (Directory.Exists(work)) Delete(work);
string[] cases = ["sentence", "test", "test-plus"];
var runs = cases.SelectMany(c => new[] { 1, 2, 3 }.Select(i => $"{c}-{i}")).ToArray();

foreach (var check in wanted)
{
    Console.WriteLine();
    if (check == "table")
    {
        Console.WriteLine("run          invoice number fixed   test lines added");
        foreach (var run in runs)
        {
            var diff = File.ReadAllText(Path.Combine(root, "runs", run, "change.diff"));
            var files = Regex.Split(diff, "^(?=diff --git )", RegexOptions.Multiline);
            var tests = files.Where(f => f.StartsWith("diff --git a/tests/", StringComparison.Ordinal))
                .Sum(f => f.Split('\n').Count(l => l.StartsWith('+') && !l.StartsWith("+++", StringComparison.Ordinal)));
            var invoice = diff.Contains("diff --git a/src/Shop/InvoiceNumber.cs", StringComparison.Ordinal);
            Line($"{run,-13}{(invoice ? "yes" : "no"),-23}{tests}", invoice);
        }
    }
    else if (check == "hidden")
    {
        Console.WriteLine("Our hidden tests      daily sales    invoice number");
        foreach (var run in runs)
        {
            var folder = Prepare(run, check);
            foreach (var test in Directory.GetFiles(Path.Combine(root, "hidden-test"), "*.cs"))
                File.Copy(test, Path.Combine(folder, "tests", "Shop.Tests", Path.GetFileName(test)));
            var sales = Test(folder, "HiddenDailySalesTests");
            var invoice = Test(folder, "HiddenInvoiceNumberTests");
            Line($"{run,-22}{Word(sales),-15}{Word(invoice)}", sales && invoice);
        }
    }
    else
    {
        Console.WriteLine("Wrong fix: UTC plus one hour, right in winter only\nEach run's own tests:");
        foreach (var run in runs)
        {
            var folder = Prepare(run, check);
            // written, not copied: a copy keeps its old time, and the build could keep the program of the right fix
            File.WriteAllText(Path.Combine(folder, "src", "Shop", "DailySales.cs"), File.ReadAllText(Path.Combine(root, "wrong-fix", "DailySales.cs")));
            var green = Test(folder, null);
            Line($"{run,-13}{(green ? "all green, not noticed" : "red, caught")}", !green);
        }
    }
}
return 0;

static string Word(bool passed) => passed ? "PASSED" : "FAILED";

static void Line(string text, bool good)
{
    if (!Console.IsOutputRedirected) Console.ForegroundColor = good ? ConsoleColor.Green : ConsoleColor.Red;
    Console.WriteLine(text);
    Console.ResetColor();
}

// The project as the run got it, with the run's change applied.
string Prepare(string run, string check)
{
    var folder = Path.Combine(work, check, run);
    var project = Path.Combine(root, "project");
    foreach (var file in Directory.GetFiles(project, "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(project, file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }
    if (!run.StartsWith("sentence", StringComparison.Ordinal))
        File.WriteAllText(Path.Combine(folder, "tests", "Shop.Tests", "DailySalesTests.cs"), File.ReadAllText(Path.Combine(root, "failing-test", "DailySalesTests.cs")));

    var (exit, output) = Run("git", folder, "init", "-q");
    if (exit == 0) (exit, output) = Run("git", folder, "apply", "--ignore-whitespace", Path.Combine(root, "runs", run, "change.diff"));
    return exit == 0 ? folder : throw new InvalidOperationException($"The change of {run} does not apply: {output}");
}

static bool Test(string folder, string? filter)
{
    string[] arguments = ["test", "ExampleShop.slnx", "--nologo", .. filter is null ? Array.Empty<string>() : ["--filter", filter]];
    var (_, output) = Run("dotnet", folder, arguments);
    var match = Regex.Match(output, @"(Passed|Failed)!\s+- Failed:");
    // a build that breaks is no test result
    return match.Success ? match.Groups[1].Value == "Passed" : throw new InvalidOperationException("No test result: " + output);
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

static void Delete(string folder)
{
    // git marks its objects read-only
    foreach (var file in Directory.GetFiles(folder, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
    Directory.Delete(folder, true);
}
