using System;
using System.Collections.Generic;
using System.Text;

namespace Nmapsie.Core.Models;


public class Port
{
    public string PortID { get; set; } = "";
    public string Protocole { get; set; } = "";
    //public string ServiceName { get; set; } = "";
    //public string ServiceOSType { get; set; } = "";
    public string Ouvert { get; set; } = "";
    public Service Infoservice { get; set; } = new Service(); 
    public void AfficherInfos()
    {
        Console.WriteLine($"Port {PortID}/{Protocole} | Service: {Infoservice.ServiceName} | OS: {Infoservice.ServiceOSType}");
    }
}