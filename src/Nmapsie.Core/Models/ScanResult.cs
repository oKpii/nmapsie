namespace Nmapsie.Core.Models;

public class ScanResult
{
    public List<Host> lstHosts;
    
    
    public void Afficher()
    {
        foreach (Host host in lstHosts)
        {
            host.AfficherInfos();
        }
    }
}