using System.Net;
using System.Xml.Linq;
using System.Xml.Serialization;
using Nmapsie.Core;
using Nmapsie.Core.Models;

namespace Nmapsie.App.Modules.Nmap;

public partial class NmapView : UserControl
{
    public NmapView()
    {
        InitializeComponent();
        
    }

    //private void results_CellContentClick(object sender, DataGridViewCellEventArgs e)
    //{
    //    throw new System.NotImplementedException();
    //}
    
    private CancellationTokenSource? _cts = new CancellationTokenSource();
    
    private async void run_Scan()
    {
        try
        {
            run.Enabled = false;
            stop.Enabled = true;
            statusLabel.Text = "Scanning...";
            ScanService service = new ScanService();
            ScanResult sr;
            sr = await service.ScanAsync(target.Text, (ScanType)profile.SelectedValue,_cts.Token);
            AfficherResultats(sr);
        }
        catch (OperationCanceledException)
        {
            MessageBox.Show("Operation cancelled.");
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Data.ToString(), "Error");
        }
        finally
        {
            _cts.Dispose();
            _cts = new CancellationTokenSource();
            statusLabel.Text = "Ready !";
            stop.Enabled = false;
            run.Enabled = true;
        }
    }
    
    // Un groupe par hôte (en-tête repliable), une ligne par port en dessous
    private void AfficherResultats(ScanResult sr)
    {
        results.BeginUpdate();
        results.Items.Clear();
        results.Groups.Clear();

        foreach (Host h in sr.lstHosts)
        {
            var groupe = new ListViewGroup($"{h.AdresseIP}  ·  {h.Hostname}  ·  {h.StateBi}")
            {
                Subtitle = $"MAC : {h.AdresseMAC}  ·  raison : {h.StateReason}",
                CollapsedState = ListViewGroupCollapsedState.Expanded
            };
            results.Groups.Add(groupe);

            // Un groupe vide n'est pas affiché : sans cette ligne, l'hôte disparaîtrait
            if (h.lstPorts.Count == 0)
            {
                results.Items.Add(new ListViewItem("(aucun port ouvert)", groupe));
                continue;
            }

            foreach (Port p in h.lstPorts)
            {
                var item = new ListViewItem(new[]
                {
                    p.PortID,
                    p.Protocole,
                    p.Ouvert,
                    p.Infoservice.ServiceName,
                    p.Infoservice.ServiceProduct,
                    p.Infoservice.ServiceVersion
                }, groupe);
                item.Tag = p; // garde l'objet Port (utile pour l'export CSV)
                results.Items.Add(item);
            }
        }

        results.EndUpdate();
    }

    private void run_Click(object sender, EventArgs e)
    {
        
            run_Scan();
        
    }

    private void stop_Click(object sender, EventArgs e)
    {
        statusLabel.Text = "Cancelling...";
        _cts?.Cancel();
    }

    private void clear_Click(object sender, EventArgs e)
    {
        raw.Text = "";
        results.Items.Clear();
        results.Groups.Clear();
        target.Text = "";
        options.Text = "";
    }
}