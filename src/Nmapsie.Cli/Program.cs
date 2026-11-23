using Nmapsie.Core.Execution;

var runner = new NmapRunner();
string ip = "172.19.0.2";
string[] arguments = { "-F", "-T4", ip, "-oX", "-" };

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var result = await runner.RunAsync(arguments, cts.Token);

Console.WriteLine($"Code de retour : {result.exitCode}");
Console.WriteLine(result.Output);
if (!string.IsNullOrWhiteSpace(result.Error))
    Console.Error.WriteLine(result.Error);