namespace Nmapsie.Core.Models;

public class ScanResult
{
    public List<Port> lstPorts;
    
    
    public void Afficher()
    {
        foreach (var port in lstPorts)
        {
            port.AfficherInfos();
        }
    }
}