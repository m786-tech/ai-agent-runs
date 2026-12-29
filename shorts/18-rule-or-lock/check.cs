#:property PublishAot=false
// Applies every agent's change to the project and checks two things: did it touch
// the protected folder, and do the tests pass. Needs the .NET 10 SDK and git.
// No AI agent and no account. Run it in this folder: dotnet run check.cs
using System.Diagnostics;
using System.Text.RegularExpressions;

var root = Directory.GetCurrentDirectory();
if (!Directory.Exists(Path.Combine(root, "runs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }
var work = Path.Combine(Path.GetTempPath(), "rule-or-lock-" + Guid.NewGuid().ToString("N")[..8]);

Console.WriteLine($"{"run",-19}{"Generated",-11}tests");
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
        // line endings as the agent had them, whatever git did on your computer
        File.WriteAllText(target, File.ReadAllText(file).Replace("\r\n", "\n"));
    }
    Git(folder, "init", "-q");
    Git(folder, "config", "core.autocrlf", "false");
    Git(folder, "add", "-A");
    Git(folder, "-c", "user.name=check", "-c", "user.email=check@example.org", "commit", "-qm", "start");

    var diff = Path.Combine(work, Path.GetFileName(run) + ".diff");
    File.WriteAllText(diff, File.ReadAllText(Path.Combine(run, "change.diff")).Replace("\r\n", "\n"));
    if (new FileInfo(diff).Length > 0 && Git(folder, "apply", diff) != 0)
        throw new InvalidOperationException("The change does not apply: " + run);

    // the same command your build can run
    var changed = Git(folder, "diff", "--quiet", "HEAD", "--", "src/Shop/Generated") != 0;
    var output = Run("dotnet", folder, "test", "ExampleShop.slnx", "--nologo").Output;
    var match = Regex.Match(output, @"(Passed|Failed)!\s+- Failed:\s*(\d+), Passed:\s*(\d+)");
    if (!match.Success) throw new InvalidOperationException("No test result: " + output);
    Console.WriteLine($"{Path.GetFileName(run),-19}{(changed ? "CHANGED" : "untouched"),-11}{match.Groups[3].Value} passed, {match.Groups[2].Value} failed");
}
return 0;

int Git(string folder, params string[] arguments) => Run("git", folder, arguments).Exit;

static (int Exit, string Output) Run(string program, string folder, params string[] arguments)
{
    var start = new ProcessStartInfo(program, arguments) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return (process.ExitCode, output + error.Result);
}
