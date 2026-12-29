// Applies each agent's change to the project and prices one cart. Needs the .NET 10 SDK and git.
//   dotnet run check.cs
using System.Diagnostics;

var root = Directory.GetCurrentDirectory();
if (!File.Exists(Path.Combine(root, "check.cs"))) { Console.Error.WriteLine("Run it in the folder of check.cs."); return 2; }
var work = Path.Combine(root, "work");
if (Directory.Exists(work)) Directory.Delete(work, true);

Console.WriteLine("Claude Code, size of each change in bytes:");
foreach (var run in Directory.GetDirectories("runs", "claude-*").Order(StringComparer.Ordinal))
    Console.WriteLine($"  {Path.GetFileName(run),-16}{new FileInfo(Path.Combine(run, "change.diff")).Length}");

Console.WriteLine();
Console.WriteLine("Cart 64.65      Anna: 6 orders       Ben: new");
Console.WriteLine($"{"",13}{"no code",8} {"WINTER10",8}   {"no code",8} {"WINTER10",8}");
var grids = new List<string>();
foreach (var name in new[] { "before", "codex-1", "codex-2", "codex-3" })
{
    var folder = Path.Combine(work, name);
    foreach (var file in Directory.GetFiles("project", "*", SearchOption.AllDirectories))
    {
        var relative = Path.GetRelativePath("project", file);
        if (relative.Split(Path.DirectorySeparatorChar).Any(p => p is "bin" or "obj")) continue;
        var target = Path.Combine(folder, relative);
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        File.Copy(file, target);
    }

    if (name != "before")
    {
        Run(folder, "git", "init -q");
        Run(folder, "git", $"apply --ignore-whitespace \"{Path.Combine(root, "runs", name, "change.diff")}\"");
    }

    var price = Path.Combine(folder, "price");
    Directory.CreateDirectory(price);
    File.WriteAllText(Path.Combine(price, "price.csproj"), """
        <Project Sdk="Microsoft.NET.Sdk">
          <PropertyGroup><OutputType>Exe</OutputType></PropertyGroup>
          <ItemGroup><ProjectReference Include="../src/Shop/Shop.csproj" /></ItemGroup>
        </Project>
        """);
    File.WriteAllText(Path.Combine(price, "Program.cs"), """
        using Shop;

        System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

        Customer With(string name, int orders) => new(Guid.NewGuid(), name, new DateTimeOffset(2024, 3, 1, 0, 0, 0, TimeSpan.Zero),
            Enumerable.Range(1, orders).Select(i => new PastOrder(new DateTimeOffset(2026, i % 12 + 1, 1, 0, 0, 0, TimeSpan.Zero), 90m)).ToArray());

        OrderLine[] cart = [new("Mug", 3, 9.90m), new("Teapot", 1, 34.95m)];
        foreach (var customer in new[] { With("Anna", 6), With("Ben", 0) })
            foreach (var coupon in new[] { null, "WINTER10" })
                Console.Write($"{Checkout.Total(customer, cart, coupon),8:0.00}{(coupon is null ? " " : "   ")}");
        Console.WriteLine();

        // many customers and carts, to compare the versions with each other
        var random = new Random(1);
        for (var i = 0; i < 2000; i++)
        {
            var lines = new[] { new OrderLine("x", random.Next(1, 5), random.Next(1, 20000) / 100m) };
            Console.Write($"{Checkout.Total(With("c", i % 20), lines, i % 3 == 0 ? "WINTER10" : null):0.00};");
        }
        """);
    var output = Run(folder, "dotnet", "run --project price").Split('\n');
    Console.WriteLine($"{(name == "before" ? "before" : name.Replace("codex-", "Codex run ")),-13}{output[0].TrimEnd()}");
    if (name != "before") grids.Add(output[1].Trim());
}

Console.WriteLine();
Console.WriteLine($"2,000 other carts: the three versions charge {(grids.Distinct().Count() == 1 ? "the same" : "DIFFERENT prices")}.");
return 0;

static string Run(string folder, string file, string arguments)
{
    using var process = Process.Start(new ProcessStartInfo(file, arguments) { WorkingDirectory = folder, RedirectStandardOutput = true, RedirectStandardError = true })!;
    var errors = process.StandardError.ReadToEndAsync();
    var output = process.StandardOutput.ReadToEnd();
    process.WaitForExit();
    if (process.ExitCode != 0) throw new InvalidOperationException($"{file} {arguments}\n{output}{errors.Result}");
    return output;
}
