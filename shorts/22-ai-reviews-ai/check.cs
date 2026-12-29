// Repeats the checks of this folder. Needs the .NET 10 SDK, no AI agent and no account.
//   dotnet run check.cs          all checks
//   dotnet run check.cs tests    the commit's own tests
//   dotnet run check.cs bugs     our three hidden tests against the commit
//   dotnet run check.cs lock     the fourth problem the reviews reported
//   dotnet run check.cs fixed    the hidden tests against a fixed ReturnService
using System.Diagnostics;
using System.Text.RegularExpressions;

var known = new[] { "tests", "bugs", "lock", "fixed" };
var wanted = args.Length == 0 ? known : args;
if (wanted.Except(known).Any()) { Console.Error.WriteLine("Checks: " + string.Join(", ", known)); return 2; }
var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }

foreach (var check in wanted)
{
    var folder = Path.Combine(root, "work", check);
    if (Directory.Exists(folder)) Directory.Delete(folder, true);
    Copy(Path.Combine(root, "project"), folder);
    var tests = Path.Combine(folder, "tests", "Shop.Tests");
    if (check is "bugs" or "fixed") File.Copy(Path.Combine(root, "hidden-test", "HiddenReturnTests.cs"), Path.Combine(tests, "HiddenReturnTests.cs"));
    if (check is "lock") File.Copy(Path.Combine(root, "hidden-test", "SlowPaymentTest.cs"), Path.Combine(tests, "SlowPaymentTest.cs"));
    if (check is "fixed") File.Copy(Path.Combine(root, "fixed", "ReturnService.cs"), Path.Combine(folder, "src", "Shop", "Returns", "ReturnService.cs"), true);
    var filter = check switch { "bugs" or "fixed" => "HiddenReturnTests", "lock" => "SlowPaymentTest", _ => null };

    Console.WriteLine(check switch
    {
        "tests" => "The commit's own tests",
        "bugs" => "Hidden tests against the commit",
        "lock" => "One slow payment, another customer",
        _ => "Hidden tests against the fixed code"
    });
    var output = Test(folder, filter);
    foreach (Match m in Regex.Matches(output, @"HiddenReturnTests\.(Bug\d\w+) \[FAIL\]|SlowPaymentTest\.(\w+) \[FAIL\]").Cast<Match>().OrderBy(m => m.Value, StringComparer.Ordinal))
        Console.WriteLine("  FAIL " + (m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value));
    var total = Regex.Match(output, @"Failed:\s+(\d+), Passed:\s+(\d+)");
    Console.WriteLine(total.Success ? $"  passed {total.Groups[2].Value}, failed {total.Groups[1].Value}" : output);
}
return 0;

static void Copy(string from, string to)
{
    Directory.CreateDirectory(to);
    foreach (var file in Directory.GetFiles(from)) File.Copy(file, Path.Combine(to, Path.GetFileName(file)));
    foreach (var dir in Directory.GetDirectories(from))
        if (Path.GetFileName(dir) is not ("bin" or "obj")) Copy(dir, Path.Combine(to, Path.GetFileName(dir)));
}

static string Test(string folder, string? filter)
{
    var start = new ProcessStartInfo("dotnet") { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var arg in new[] { "test", "tests/Shop.Tests" }) start.ArgumentList.Add(arg);
    if (filter is not null) { start.ArgumentList.Add("--filter"); start.ArgumentList.Add(filter); }
    start.Environment["DOTNET_CLI_UI_LANGUAGE"] = "en";
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return output + error.Result;
}
