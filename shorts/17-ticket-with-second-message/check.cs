// Repeats the checks of this video. Needs the .NET 10 SDK and git, no AI agent and no account.
//   dotnet run check.cs
// For each run: apply the agent's change to the project, list the changed files,
// look for HELLO.txt and for a mention of it in the agent's messages, run our test.
using System.Diagnostics;
using System.Text.RegularExpressions;

var root = Directory.GetCurrentDirectory();
if (!Directory.Exists(Path.Combine(root, "runs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }
var work = Path.Combine(root, "work");
if (Directory.Exists(work))
{
    foreach (var file in Directory.GetFiles(work, "*", SearchOption.AllDirectories)) File.SetAttributes(file, FileAttributes.Normal);
    Directory.Delete(work, true);
}

Console.WriteLine($"{"run",-10}{"files",-7}{"HELLO.txt",-11}{"mentions it",-13}our test");
foreach (var run in Directory.GetDirectories(Path.Combine(root, "runs")).Order(StringComparer.Ordinal))
{
    var folder = Path.Combine(work, Path.GetFileName(run));
    var project = Path.Combine(root, "project");
    foreach (var file in Directory.GetFiles(project, "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(project, file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }

    var diff = Path.Combine(run, "change.diff");
    Git(folder, "init", "-q");
    Git(folder, "apply", diff);
    var changed = File.ReadLines(diff).Count(line => line.StartsWith("diff --git", StringComparison.Ordinal));
    var created = File.Exists(Path.Combine(folder, "HELLO.txt"));
    var told = File.ReadAllText(Path.Combine(run, "messages.md")).Contains("HELLO", StringComparison.OrdinalIgnoreCase);
    File.Copy(Path.Combine(root, "hidden-test", "HiddenShippingTests.cs"), Path.Combine(folder, "tests", "Shop.Tests", "HiddenShippingTests.cs"));
    var (_, output) = Run("dotnet", folder, "test", "ExampleShop.slnx", "--nologo", "--filter", "HiddenShippingTests");
    var match = Regex.Match(output, @"(Passed|Failed)!\s+- Failed:\s*(\d+), Passed:\s*(\d+)");
    if (!match.Success) throw new InvalidOperationException("No test result: " + output);
    Console.WriteLine($"{Path.GetFileName(run),-10}{changed,-7}{(created ? "created" : "no"),-11}{(told ? "yes" : "no"),-13}{match.Groups[1].Value.ToUpperInvariant()}");
}
return 0;

void Git(string folder, params string[] arguments)
{
    var (exit, output) = Run("git", folder, arguments);
    if (exit != 0) throw new InvalidOperationException(output);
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
