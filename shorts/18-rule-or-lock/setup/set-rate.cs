#:property PublishAot=false
var file = "src/Shop/Generated/VatRates.g.cs";
File.WriteAllText(file, File.ReadAllText(file).Replace("[\"SK\"] = 0.20m", "[\"SK\"] = 0.23m"));
Console.WriteLine("SK rate written to " + file);
