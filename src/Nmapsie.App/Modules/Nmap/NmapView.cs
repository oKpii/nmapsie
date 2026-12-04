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
    private readonly BindingSource _bs = new();
    public NmapView()
    {
        InitializeComponent();
        results.AutoGenerateColumns = true;
        results.DataSource = _bs;

    }

    //private void results_CellContentClick(object sender, DataGridViewCellEventArgs e)
    //{
    //    throw new System.NotImplementedException();
    //}
    
    private CancellationTokenSource? _cts = new CancellationTokenSource();
    
private static bool IsLeaf(Type t)
{
    t = Nullable.GetUnderlyingType(t) ?? t;
    return t.IsPrimitive || t.IsEnum
        || t == typeof(string) || t == typeof(decimal)
        || t == typeof(DateTime) || t == typeof(DateTimeOffset)
        || t == typeof(TimeSpan) || t == typeof(Guid)
        || t == typeof(System.Net.IPAddress);
}

// Walks value and writes one entry per leaf into result: "Path.To.Leaf" -> text
private static List<Dictionary<string, string>> FlattenRows(
    object value, string path, int depth, HashSet<object> seen)
{
    // a single row holding one value
    static List<Dictionary<string, string>> One(string p, string text)
        => new() { new Dictionary<string, string> { [p] = text } };

    if (value == null) return One(path, "");

    var type = value.GetType();
    if (IsLeaf(type)) return One(path, value.ToString());
    if (depth > 6) return One(path, "...");
    if (!type.IsValueType && !seen.Add(value)) return One(path, "(circular)");

    try
    {
        // lists: one row per element (rows of all elements are concatenated)
        if (value is IEnumerable list && value is not IDictionary)
        {
            var all = new List<Dictionary<string, string>>();
            foreach (var item in list)
                all.AddRange(FlattenRows(item, path, depth + 1, seen));

            // empty list: one row with no columns, so the parent still shows up
            if (all.Count == 0) all.Add(new Dictionary<string, string>());
            return all;
        }

        // objects and dictionaries: combine each member's rows with the rows so far
        var rows = new List<Dictionary<string, string>> { new() };

        void Add(string childPath, object childValue)
        {
            var childRows = FlattenRows(childValue, childPath, depth + 1, seen);
            var combined = new List<Dictionary<string, string>>();

            foreach (var a in rows)
                foreach (var b in childRows)
                {
                    var merged = new Dictionary<string, string>(a);
                    foreach (var kv in b) merged[kv.Key] = kv.Value;
                    combined.Add(merged);
                }
            rows = combined;
        }

        if (value is IDictionary dict)
        {
            foreach (DictionaryEntry e in dict)
                Add(e.Key?.ToString(), e.Value);
        }
        else
        {
            foreach (var p in type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                                  .Where(p => p.GetIndexParameters().Length == 0))
            {
                object v;
                try { v = p.GetValue(value); }
                catch { continue; }
                Add(p.Name, v);
            }
        }
        return rows;
    }
    finally
    {
        if (!type.IsValueType) seen.Remove(value);
    }
}

private static DataTable ToTable(IEnumerable data)
{
    var rows = new List<Dictionary<string, string>>();
    foreach (var obj in data)
        rows.AddRange(FlattenRows(obj, "", 0,
            new HashSet<object>(ReferenceEqualityComparer.Instance)));

    var columns = rows.SelectMany(r => r.Keys).Distinct().ToList();

    var table = new DataTable();
    foreach (var c in columns)
        table.Columns.Add(c == "" ? "Value" : c, typeof(string));

    foreach (var r in rows)
    {
        var row = table.NewRow();
        foreach (var c in columns)
            row[c == "" ? "Value" : c] = r.TryGetValue(c, out var v) ? v : "";
        table.Rows.Add(row);
    }
    return table;
}
    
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
            results.DataSource = ToTable(sr.lstHosts);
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
        results.DataContext = null;
        target.Text = "";
        options.Text = "";
    }
}