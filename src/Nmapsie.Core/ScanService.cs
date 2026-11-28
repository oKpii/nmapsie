using System.Diagnostics;
using Nmapsie.Core.Execution;
using Nmapsie.Core.Models;
using Nmapsie.Core.Parsing;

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

                ScanResult sr = NmapXmlParser.Parse(xml);
                sr.Afficher();
                return sr;
            
            case "fastTest":
                ScanResult srTest = CreateScanResult();
                srTest.Afficher();
                return srTest;
                
            default:
                throw new Exception($"Unknown ScanType: {type}");
        }
        
    }
    public static ScanResult CreateScanResult()
    {
        var ports = new (string Id, string Service)[]
        {
            ("21",   "ftp"),
            ("22",   "ssh"),
            ("23",   "telnet"),
            ("25",   "smtp"),
            ("80",   "http"),
            ("111",  "rpcbind"),
            ("139",  "netbios-ssn"),
            ("445",  "microsoft-ds"),
            ("513",  "login"),
            ("514",  "shell"),
            ("2121", "ccproxy-ftp"),
            ("3306", "mysql"),
            ("5432", "postgresql"),
        };
 
        var sr = new ScanResult();
        sr.lstPorts = new List<Port>();
        foreach (var (id, service) in ports)
        {
            sr.lstPorts.Add(new Port
            {
                PortID        = id,
                Protocole     = "tcp",
                Ouvert        = "open",
                ServiceName   = service,
                ServiceOSType = "non précisé"
            });
        }
        return sr;
    }
}