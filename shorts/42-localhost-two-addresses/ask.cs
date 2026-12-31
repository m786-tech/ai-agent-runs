using var http = new HttpClient(new SocketsHttpHandler { UseProxy = false });
http.DefaultRequestHeaders.Add("token", "demo-123");
try { Console.Write(await http.GetStringAsync(args[0])); }
catch (Exception e) { Console.WriteLine("failed: " + e.Message); }
