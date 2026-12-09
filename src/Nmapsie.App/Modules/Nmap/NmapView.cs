using System.Net;
using System.Xml.Linq;
using System.Xml.Serialization;
using Nmapsie.Core;
using Nmapsie.Core.Models;
using System.Data;
using System.Reflection;
using System.Collections;

namespace Nmapsie.App.Modules.Nmap;

public partial class NmapView : UserControl
{
    public NmapView()
    {
        InitializeComponent();
    }
    
    private CancellationTokenSource? _cts = new CancellationTokenSource();
    
    
#region Code issue de Claude Sonnet 5.5 Medium
// Claude m'a grandement aidé sur cette partie
// Grossièrement il va boucler sur chaque élément, si il n'est pas une simple valeur,
// le programme va récursivement parcourir ses éléments afin de l'applatir en une ligne héritant du parent

// La valeur est-elle simple (et donc affichable directement dans une cellule) ?
private static bool IsSimpleValue(object value)
{
    return value is string
        || value is System.Net.IPAddress
        || value.GetType().IsValueType;   // int, bool, double, DateTime, enum...
}

// Transforme n'importe quelle valeur en une collection de lignes.
// Chaque ligne est un dictionnaire de la forme { nom_colonne : texte }
private static List<Dictionary<string, string>> Flatten(object value, string path)
{
    var rows = new List<Dictionary<string, string>>();

    // Cas 1 : valeur simple (ou null) -> une ligne, une cellule
    if (value == null || IsSimpleValue(value))
    {
        var row = new Dictionary<string, string>();
        row[path] = value?.ToString() ?? "";
        rows.Add(row);
        return rows;
    }

    // Cas 2 : liste -> ajouter les lignes de chaque élément
    if (value is IEnumerable list)
    {
        foreach (var item in list)
            rows.AddRange(Flatten(item, path));

        // Liste vide : garder une ligne vide, sinon le parent disparaît
        if (rows.Count == 0)
        {
            rows.Add(new Dictionary<string, string>());
        }
        return rows;
    }

    // Cas 3 : objet -> combiner les lignes de chaque propriété
    rows.Add(new Dictionary<string, string>());

    foreach (var prop in value.GetType().GetProperties())
    {
        string columnName = prop.Name;
        var childRows = Flatten(prop.GetValue(value), columnName);
        rows = Combine(rows, childRows);
    }
    return rows;
}

// Combine les données parentes avec les données enfants (une ligne par enfant)
private static List<Dictionary<string, string>> Combine(
    List<Dictionary<string, string>> a, List<Dictionary<string, string>> b)
{
    var result = new List<Dictionary<string, string>>();

    foreach (var rowA in a)
    {
        foreach (var rowB in b)
        {
            var merged = new Dictionary<string, string>(rowA);   // copie du parent
            foreach (var cell in rowB)
            {
                merged[cell.Key] = cell.Value;                   // + cellules de l'enfant
            }
            result.Add(merged);
        }
    }
    return result;
}

// Construit la table que le DataGridView affichera
private static DataTable ToDataTable(IEnumerable hosts)
{
    // Aplatir les hôtes
    var allRows = new List<Dictionary<string, string>>();
    foreach (var host in hosts)
    {
        allRows.AddRange(Flatten(host, ""));
    }

    var table = new DataTable();

    // Construire les colonnes : seulement si au moins une cellule est renseignée
    foreach (var row in allRows)
    {
        foreach (var cell in row)
        {
            if (!string.IsNullOrEmpty(cell.Value) && !table.Columns.Contains(cell.Key))
            {
                table.Columns.Add(cell.Key);
            }
        }
    }
    
    // Remplir les lignes : les cellules dont la colonne n'existe pas sont ignorées
    foreach (var row in allRows)
    {
        var dataRow = table.NewRow();
        foreach (var cell in row)
        {
            if (table.Columns.Contains(cell.Key))
            {
                dataRow[cell.Key] = cell.Value;
            }
        }
        table.Rows.Add(dataRow);
    }
    return table;
}
#endregion
    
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
            results.DataSource = ToDataTable(sr.lstHosts);
            raw.Text = sr.xml;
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
        results.DataSource = null;
        target.Text = "";
        options.Text = "";
        raw.Text = "";
    }

    private void export_Click(object sender, EventArgs e)
    {
        // pas encore implémenté...
    }
}