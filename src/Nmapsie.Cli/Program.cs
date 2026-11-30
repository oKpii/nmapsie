using Nmapsie.Core;
using Nmapsie.Core.Execution;
using Nmapsie.Core.Models;

var service = new ScanService();
string ip = "192.168.1.0/24";
string[] arguments = { "-F", "-T4", ip, "-oX", "-" };

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };


ScanResult sr = await service.ScanAsync(ip,ScanType.FastVersion, cts.Token);
Console.WriteLine("qqqqqqqqq");
