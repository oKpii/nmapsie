namespace Nmapsie.Core.Models;

public class Host
{
    public string Hostname { get; set; } = "";
    public string StateBi { get; set; } = "";
    public string StateReason { get; set; } = "";
    public string AdresseIP { get; set; } = "";
    public string AdresseMAC { get; set; } = "";
    public List<Port> lstPorts { get; set; } = new List<Port>();
    public void AfficherInfos()
    {
        Console.WriteLine($"Hostname: {Hostname} | IP: {AdresseIP} | MAC: {AdresseMAC} | État: {StateBi} ({StateReason})");
    }
}