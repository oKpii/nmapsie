using System.Diagnostics;
using System.Text;
using Nmapsie.Core.Models;

namespace Nmapsie.Core.Execution;

public class NmapRunner
{
    public async Task<NmapReturn> RunAsync(IEnumerable<string> arguments, CancellationToken ct)
    {
        using var process = new Process();
        Prepare(process);

        foreach (var arg in arguments)
            process.StartInfo.ArgumentList.Add(arg);

        process.Start();

        try
        {
            Task<string> outputTask = process.StandardOutput.ReadToEndAsync(ct);
            Task<string> errorTask  = process.StandardError.ReadToEndAsync(ct);

            await process.WaitForExitAsync(ct);

            return new NmapReturn
            {
                Output = await outputTask,
                Error = await errorTask,
                exitCode = process.ExitCode
            };
        }
        catch (OperationCanceledException)
        {
            try { process.Kill(entireProcessTree: true); }
            catch (InvalidOperationException) { }
            throw;
        }
    }
    public void Prepare(Process process)
    {
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.StandardOutputEncoding = Encoding.UTF8;
        process.StartInfo.CreateNoWindow = true;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        string nmap = OperatingSystem.IsWindows() ? "nmap.exe" : "nmap";
        process.StartInfo.FileName = nmap;
    }
}
