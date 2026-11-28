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
    
    
    private async void run_Click(object sender, EventArgs e)
    {
        run.Enabled = false;
        try
        {
            ScanService service = new ScanService();
            ScanResult sr;
            sr = await service.ScanAsync(target.Text, (profile.Text).ToLower());
            results.DataSource = sr.lstPorts;
        }
        catch
        {
            MessageBox.Show("Something went wrong");
        }
        run.Enabled = true;
        
    }
}