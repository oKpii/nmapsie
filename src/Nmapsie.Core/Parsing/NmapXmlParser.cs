using Nmapsie.Core.Models;
using System.Xml.Linq;

namespace Nmapsie.Core.Parsing;

public class NmapXmlParser
{
    public static ScanResult Parse(string xml)
    {
        XDocument? doc = null;
        // 1. Chargement du document xml dans un lecteur XML + vérif de son chargement
        // Loading the XML document in a XML Reader + check
        try
        {
            doc = XDocument.Parse(xml);
            Console.WriteLine("Fichier XML chargé !");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Fichier XML non chargé !");
        }

        // 2. On verifie la structure du fichier host pour ne pas planter dès le départ
        var host = doc.Root?.Element("host");
        if (host == null)
        {
            Console.WriteLine("Aucune balise <host> trouvée.");
            throw new Exception("Aucune balise");
        }

        // 3.1 recherche dans la structure xml les differents éléments qui nous intéressent
        string etat = host
            .Element("status")?
            .Attribute("state")?.Value ?? "inconnu";

        string raisonEtat = host
            .Element("status")?
            .Attribute("reason")?.Value ?? "inconnu";

        string hostname = host
            .Element("hostnames")?
            .Element("hostname")?
            .Attribute("name")?.Value ?? "non trouvé";

        // 3.2 Valeurs par défaut avant la boucle
        string adresseIp = "non trouvée";
        string adresseMac = "non trouvée";

        // 3.3 On récupère toutes les balises <address> de l'hôte
        var addresses = host.Elements("address");

        // 3.4 On parcourt les balises <address> pour trouver et ranger l'IPv4 et la MAC
        if (addresses != null)
        {
            foreach (var addrElement in addresses)
            {
                var attrType = addrElement.Attribute("addrtype");
                var attrAddr = addrElement.Attribute("addr");

                if (attrType != null && attrAddr != null)
                {
                    if (attrType.Value == "ipv4")
                    {
                        adresseIp = attrAddr.Value;
                    }
                    else if (attrType.Value == "mac")
                    {
                        adresseMac = attrAddr.Value;
                    }
                }
            }
        }

        // 4. On attribue les variables à l'object /!\ machine /!\
        Host machine = new Host();
        machine.StateBi = etat;
        machine.StateReason = raisonEtat;
        machine.AdresseIP = adresseIp;
        machine.AdresseMAC = adresseMac;
        machine.Hostname = hostname;

        // 5. On affiche les infos pertinantes pour s'assurer que les variables sont remplies comme il faut
        machine.AfficherInfos();


        // 6. On attribue les variables à l'object /!\ Port /!\
        // On récupère la balise <ports> à l'intérieur de <host>
        var ports = host
                    .Element("ports")?
                    .Elements("port") ?? Enumerable.Empty<XElement>();

        // On prépare une liste pour stocker tous les ports ouverts trouvés
        List<Port> portsOuverts = new List<Port>();

        // On parcourt chaque balise <port>
        foreach (var port in ports)
        {
            // 6.1 On vérifie l'état du port (<state state="open" .../>)
            string etatPort = port
                .Element("state")?
                .Attribute("state")?.Value ?? "";

            // 6.2 On récupère les infos sur la balise <port>
            string portId = port
                .Attribute("portid")?.Value ?? "inconnu";
            string protocole = port
                .Attribute("protocol")?.Value ?? "inconnu";
            //string osType = port
            //    .Element("service")?
            //  .Attribute("ostype")?.Value ?? "non précisé";

            // 6.3. On récupère les infos sur la sous-balise <service>
            string serviceName = port
                .Element("service")?
                .Attribute("name")?.Value ?? "inconnu";
            string serviceProduit = port
                .Element("service")?
                .Attribute("product")?.Value ?? "inconnu";
            string serviceVersion = port
                .Element("service")?
                .Attribute("version")?.Value ?? "inconnu";
            string serviceOSType = port
                .Element("service")?
                .Attribute("ostype")?.Value ?? "inconnu";

            // 4. On remplit un objet Port
            Port portActuel = new Port();
            portActuel.PortID = portId;
            portActuel.Protocole = protocole;
            //portActuel.ServiceName = serviceName;
            //portActuel.ServiceOSType = serviceOSType;
            portActuel.Ouvert = etatPort;

            // 

            portActuel.Infoservice.ServiceName = serviceName;
            portActuel.Infoservice.ServiceProduct = serviceProduit;
            portActuel.Infoservice.ServiceVersion = serviceVersion;
            portActuel.Infoservice.ServiceOSType = serviceOSType;

            // 5. On l'ajoute à la liste et on l'affiche
            portsOuverts.Add(portActuel);
            portActuel.AfficherInfos();
            portActuel.Infoservice.AfficherInfos();
        }



        // Test sur les différentes écritures pour comprendre comment faire appels aux infos de mon XML
        //var hostHint = doc.Root.Element("hosthint");

        ScanResult sc = new ScanResult();
        Host h = new Host();
        h.lstPorts = portsOuverts;
        sc.lstHosts.Add(h);
        return sc;

    }
}