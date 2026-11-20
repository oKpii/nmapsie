using System.Diagnostics;

namespace Nmapsie.Core.Execution;

public class NmapRunner
{
    public string FastScan(string targetIp)
    {
        try
        {
            using (Process process = new Process())
            {
                Prepare(process);
                process.StartInfo.ArgumentList.Add("-F");
                process.StartInfo.ArgumentList.Add("-T4");
                process.StartInfo.ArgumentList.Add(targetIp);
                process.StartInfo.ArgumentList.Add("-oX");
                process.StartInfo.ArgumentList.Add("-");
                Console.WriteLine("Running...");
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();
                process.Close();
                Console.WriteLine(output);
                Console.WriteLine(error);
                return output;
                
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    public void Prepare(Process process)
    {
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.CreateNoWindow = true;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;
        process.StartInfo.FileName = "nmap";
    }
}
