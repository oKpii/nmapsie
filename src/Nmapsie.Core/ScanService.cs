using System.Diagnostics;
using Nmapsie.Core.Execution;
using Nmapsie.Core.Models;

namespace Nmapsie.Core;

public class ScanService : IScanService
{
    public async Task<ScanResult> ScanAsync(string target, string type, CancellationToken ct = default)
    {
        switch (type)
        {
            case "fast":
                string[] arguments = { "-F", "-T4", target, "-oX", "-" };
                NmapRunner runner = new  NmapRunner();
                NmapReturn result = await runner.RunAsync(arguments, ct);
                string xml = result.Output;
                
                ScanResult sr = new ScanResult();
                return sr;
                
            default:
                throw new Exception($"Unknown ScanType: {type}");
        }
        
    }
}