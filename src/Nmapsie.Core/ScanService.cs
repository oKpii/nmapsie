using System.Diagnostics;
using Nmapsie.Core.Execution;
using Nmapsie.Core.Models;
using Nmapsie.Core.Parsing;

namespace Nmapsie.Core;

public class ScanService : IScanService
{
    public async Task<ScanResult> ScanAsync(string target, ScanType type, CancellationToken ct = default)
    {
        
        
        
        if (type == ScanType.FastTest)
            return CreateScanResult();

        string[] options;
        Func<string, ScanResult> parse;
        switch (type)
        {
            case ScanType.Fast:
                options = ["-F"];
                if(target.Contains("/"))
                    parse = NmapVersionParser.Parse;
                else
                    parse = NmapXmlParser.Parse;
                break;
            case ScanType.Standard:
                options = [];
                if(target.Contains("/"))
                    parse = NmapVersionParser.Parse;
                else
                    parse = NmapXmlParser.Parse;
                break;
            case ScanType.AllPorts:
                options = ["-p", "-"];
                if(target.Contains("/"))
                    parse = NmapVersionParser.Parse;
                else
                    parse = NmapXmlParser.Parse;
                break;
            case ScanType.FastVersion:
                options = ["-F","-sV"];
                parse = NmapVersionParser.Parse;
                break;
            case ScanType.StandardVersion:
                options = ["-sV"];
                parse = NmapVersionParser.Parse;
                break;
            case ScanType.AllPortsVersion:
                options = ["-p", "-","-sV"];
                parse = NmapVersionParser.Parse;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "Type de scan inconnu");
        }

        string[] arguments = [.. options, "-T4", target, "-oX", "-"];

        var runner = new NmapRunner();
        NmapReturn result = await runner.RunAsync(arguments, ct);
        ScanResult sr = parse(result.Output);
        sr.xml = result.Output;
        return sr;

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
        Host h = new Host();
        
        h.lstPorts = new List<Port>();
        foreach (var (id, service) in ports)
        {
            h.lstPorts.Add(new Port
            {
                PortID        = id,
                Protocole     = "tcp",
                Ouvert        = "open",
                
            });
        }
        sr.lstHosts.Add(h);
        return sr;
    }
}