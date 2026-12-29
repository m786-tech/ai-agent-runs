// Counts the SQL commands behind the order list page. Needs the .NET 10 SDK and git, no AI agent.
//   dotnet run check.cs              before, and after each agent's fix
//   dotnet run check.cs tests        put the old slow code back: do the agents' tests fail?
//   dotnet run check.cs <folder>     any copy of the project
using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;

var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }
var work = Path.Combine(root, "work");
if (Directory.Exists(work)) Directory.Delete(work, true);
var expected = File.ReadAllLines(Path.Combine(root, "expected-rows.txt"));

var runs = Directory.GetDirectories(Path.Combine(root, "runs")).Select(d => Path.GetFileName(d)!).Order(StringComparer.Ordinal).ToArray();

if (args is ["tests"])
{
    Console.WriteLine("Old slow code put back. Do the agents' tests fail?");
    foreach (var run in runs)
    {
        var folder = Prepare(run);
        // written, not copied: a copy keeps its old time and the build could keep the fixed program
        var service = Path.Combine("src", "Shop.Web", "Orders", "OrderListService.cs");
        File.WriteAllText(Path.Combine(folder, service), File.ReadAllText(Path.Combine(root, "project", service)));
        var (exit, output) = Try(folder, "dotnet", "test", "ExampleShop.slnx", "--nologo");
        var count = Regex.Match(output, @"Expected:\s*1\s+Actual:\s*(\d+)");
        var caught = exit != 0 && count.Success;
        Console.ForegroundColor = caught ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine($"{run,-16}" + (caught ? $"test fails: expected 1 query, got {count.Groups[1].Value}" : exit == 0 ? "test passes" : "other failure"));
        Console.ResetColor();
    }
    return 0;
}

var targets = args.Length > 0
    ? args.Select(a => (Name: Path.GetFileName(Path.TrimEndingDirectorySeparator(a)), Folder: Path.GetFullPath(a))).ToList()
    : [("before", Prepare("before")), .. runs.Select(run => (run, Prepare(run)))];

Console.WriteLine("100 orders on the page. SQL commands for one request:");
foreach (var (name, folder) in targets)
{
    var (commands, rows) = await Measure(folder);
    var same = rows.SequenceEqual(expected) ? "same 100 rows" : "ROWS DIFFER";
    Console.ForegroundColor = commands > 10 || !rows.SequenceEqual(expected) ? ConsoleColor.Red : ConsoleColor.Green;
    Console.WriteLine($"{name,-16}{commands,4}   {same}");
    Console.ResetColor();
}
return 0;

// The project as the agent got it, with the agent's change applied.
string Prepare(string run)
{
    var folder = Path.Combine(work, run);
    var project = Path.Combine(root, "project");
    foreach (var file in Directory.GetFiles(project, "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath(project, file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(part => part is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }
    if (run == "before") return folder;
    Run(folder, "git", "init", "-q");
    Run(folder, "git", "apply", "--ignore-whitespace", Path.Combine(root, "runs", run, "change.diff"));
    return folder;
}

// Starts the real web app on an empty database, asks for the page once and counts what EF Core logs.
async Task<(int, string[])> Measure(string folder)
{
    var output = Path.Combine(work, "bin", Guid.NewGuid().ToString("N"));
    Run(folder, "dotnet", "build", Path.Combine("src", "Shop.Web"), "-o", output, "--nologo");
    var database = output + ".db";
    var start = new ProcessStartInfo("dotnet") { WorkingDirectory = output, RedirectStandardOutput = true, RedirectStandardError = true };
    start.ArgumentList.Add(Path.Combine(output, "Shop.Web.dll"));
    start.Environment["ASPNETCORE_URLS"] = "http://127.0.0.1:0";
    start.Environment["ConnectionStrings__Shop"] = $"Data Source={database};Pooling=False";
    start.Environment["Logging__LogLevel__Default"] = "Information";
    start.Environment["Logging__LogLevel__Microsoft.EntityFrameworkCore.Database.Command"] = "Information";
    var log = new List<string>();
    var address = new TaskCompletionSource<string>();
    using var app = Process.Start(start)!;
    app.OutputDataReceived += (_, e) =>
    {
        if (e.Data is null) return;
        lock (log) log.Add(e.Data);
        var found = Regex.Match(e.Data, @"Now listening on: (\S+)");
        if (found.Success) address.TrySetResult(found.Groups[1].Value);
    };
    app.BeginOutputReadLine();
    app.BeginErrorReadLine();
    try
    {
        var url = await address.Task.WaitAsync(TimeSpan.FromMinutes(2));
        await Task.Delay(1500);
        int before;
        lock (log) before = log.Count;
        using var http = new HttpClient();
        var html = await http.GetStringAsync(url + "/Orders");
        await Task.Delay(1500);
        int commands;
        lock (log) commands = log.Skip(before).Count(line => line.Contains("Executed DbCommand"));
        var rows = Regex.Matches(html, "<tr>(.*?)</tr>", RegexOptions.Singleline)
            .Select(row => string.Join(" | ", Regex.Matches(row.Groups[1].Value, "<td[^>]*>(.*?)</td>", RegexOptions.Singleline)
                .Select(cell => WebUtility.HtmlDecode(cell.Groups[1].Value).Trim())))
            .Where(row => row.Length > 0).ToArray();
        if (Environment.GetEnvironmentVariable("SAVE_ROWS") is { } save) File.WriteAllLines(save, rows);
        return (commands, rows);
    }
    finally { app.Kill(true); }
}

void Run(string folder, string program, params string[] arguments)
{
    var (exit, output) = Try(folder, program, arguments);
    if (exit != 0) throw new InvalidOperationException($"{program} {arguments[0]} failed: {output}");
}

(int, string) Try(string folder, string program, params string[] arguments)
{
    var start = new ProcessStartInfo(program) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true };
    foreach (var argument in arguments) start.ArgumentList.Add(argument);
    using var process = Process.Start(start)!;
    var error = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    return (process.ExitCode, output + error.Result);
}
