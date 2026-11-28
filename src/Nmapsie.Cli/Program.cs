using Nmapsie.Core;
using Nmapsie.Core.Execution;
using Nmapsie.Core.Models;

var service = new ScanService();
string ip = "172.19.0.3";
string[] arguments = { "-F", "-T4", ip, "-oX", "-" };

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };


ScanResult sr = await service.ScanAsync(ip,"fastTest", cts.Token);
Console.WriteLine("qqqqqqqqq");
