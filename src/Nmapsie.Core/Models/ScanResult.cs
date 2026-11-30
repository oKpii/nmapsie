namespace Nmapsie.Core.Models;

public class ScanResult
{
    public List<Host> lstHosts = new List<Host>();
    public string xml;
    
    
    public void Afficher()
    {
        foreach (Host host in lstHosts)
        {
            host.AfficherInfos();
        }
    }
}