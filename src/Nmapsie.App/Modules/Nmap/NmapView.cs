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
            results.DataSource = sr.lstHosts;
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
    
    private void run_Click(object sender, EventArgs e)
    {
        if (!IPAddress.TryParse(target.Text, out IPAddress? ipAddr) ||
            ipAddr.AddressFamily != System.Net.Sockets.AddressFamily.InterNetwork)
        {
            MessageBox.Show("Invalid IPv4 Address.");
        }
        else
        {
            run_Scan();
        }
    }

    private void stop_Click(object sender, EventArgs e)
    {
        statusLabel.Text = "Cancelling...";
        _cts?.Cancel();
    }

    private void clear_Click(object sender, EventArgs e)
    {
        raw.Text = "";
        results.DataSource = null;
        target.Text = "";
        options.Text = "";
    }
}