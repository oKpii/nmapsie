using Nmapsie.Core.Models;

namespace Nmapsie.Core;

public interface IScanService
{
    Task<ScanResult> ScanAsync(string target, string type, CancellationToken ct = default);
}