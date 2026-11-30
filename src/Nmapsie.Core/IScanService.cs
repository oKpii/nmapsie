using Nmapsie.Core.Models;

namespace Nmapsie.Core;

public interface IScanService
{
    Task<ScanResult> ScanAsync(string target, ScanType type, CancellationToken ct = default);
}