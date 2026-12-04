using System.Xml.Linq;
using System.Linq;
using Nmapsie.Core.Models;

namespace Nmapsie.Core.Parsing;

public class NmapVersionParser
{
    public static ScanResult Parse(string xml)
    {
        ScanResult result = new ScanResult();
        XDocument doc = XDocument.Parse(xml);
        List<Host> hosts = new List<Host>();
        XElement root = doc.Root!;
        foreach (XElement? host in root.Elements("host"))
        {
            Host hostObj = new Host();
            
            hostObj.Hostname = host.Element("hostnames")?.Element("hostname")?.Attribute("name")?.Value ?? "inconnu";
            hostObj.StateBi = host.Element("status")?.Attribute("state")?.Value ?? "inconnu";
            hostObj.StateReason = host.Element("status")?.Attribute("reason")?.Value ?? "inconnu";
            hostObj.AdresseIP =
                host.Elements("address")?.FirstOrDefault(a => (string?)a.Attribute("addrtype") == "ipv4")
                    ?.Attribute("addr")?.Value ?? "inconnu";
            hostObj.AdresseMAC =
                host.Elements("address")?.FirstOrDefault(a => (string?)a.Attribute("addrtype") == "mac")
                    ?.Attribute("addr")?.Value ?? "inconnu";
            foreach (var port in host.Element("ports")?.Elements("port") ?? Enumerable.Empty<XElement>())
            {
                Port portObj = new Port();
                portObj.PortID = port.Attribute("portid")?.Value ?? "inconnu";
                portObj.Protocole = port.Attribute("protocol")?.Value ?? "inconnu";
                portObj.Ouvert = port.Element("state")?.Attribute("state")?.Value ?? "inconnu";
                portObj.Infoservice.ServiceName = port.Element("service")?.Attribute("name")?.Value ?? "inconnu";
                portObj.Infoservice.ServiceProduct = port.Element("service")?.Attribute("product")?.Value ?? "inconnu";
                portObj.Infoservice.ServiceVersion = port.Element("service")?.Attribute("version")?.Value ?? "inconnu";
                hostObj.lstPorts.Add(portObj);
            }
            hosts.Add(hostObj);
            
        }
        result.lstHosts = hosts;
        return result;
    }
}