using System;
using System.Collections.Generic;
using System.Text;

namespace Nmapsie.Core.Models;

public class Service
{
    public string ServiceName { get; set; } = "";
    public string ServiceProduct { get; set; } = "";
    public string ServiceVersion { get; set; } = "";
    public string ServiceOSType { get; set; } = "";
    public void AfficherInfos()
    {
        Console.WriteLine($"Service : {ServiceName} | Produit : {ServiceProduct} | Version : {ServiceVersion} | OS : {ServiceOSType}");
    }
}