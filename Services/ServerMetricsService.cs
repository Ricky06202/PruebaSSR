using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace PruebaSSR.Services
{
  public class ServerMetricsService
  {
    public ServerMetrics GetMetrics()
    {
      if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
      {
        return GetLinuxMetrics();
      }
      return GetMockMetrics();
    }

    private ServerMetrics GetLinuxMetrics()
    {
      try
      {
        var cpuUsage = ReadLinuxCpuUsage();
        var memInfo = ReadLinuxMemoryInfo();
        return new ServerMetrics
        {
          CpuUsage = cpuUsage,
          RamUsage = memInfo.usage,
          TotalRam = memInfo.total,
          IsLinux = true
        };
      }
      catch
      {
        return GetMockMetrics();
      }
    }

    private double ReadLinuxCpuUsage()
    {
      // Simplified: Read /proc/loadavg or similar
      // Real implementation would compare /proc/stat snapshots
      var output = RunCommand("top -bn1 | grep \"Cpu(s)\" | sed \"s/.*, *\\([0-9.]*\\)%* id.*/\\1/\" | awk '{print 100 - $1}'");
      if (double.TryParse(output.Trim(), out double usage)) return usage;
      return 0;
    }

    private (double usage, double total) ReadLinuxMemoryInfo()
    {
      var output = RunCommand("free -m | awk 'NR==2{printf \"%.2f %%\", $3*100/$2 }'");
      // Parsing simple % output
      var cleanOutput = output.Replace("%", "").Trim();
      if (double.TryParse(cleanOutput, out double usage)) return (usage, 100); // Percentage vs Total simplification
      return (0, 0);
    }

    private string RunCommand(string command)
    {
      var psi = new ProcessStartInfo
      {
        FileName = "/bin/bash",
        Arguments = $"-c \"{command}\"",
        RedirectStandardOutput = true,
        UseShellExecute = false,
        CreateNoWindow = true
      };
      using var process = Process.Start(psi);
      return process?.StandardOutput.ReadToEnd() ?? "";
    }

    private ServerMetrics GetMockMetrics()
    {
      var rnd = new Random();
      return new ServerMetrics
      {
        CpuUsage = rnd.NextDouble() * 100,
        RamUsage = rnd.NextDouble() * 100,
        TotalRam = 16.0,
        IsLinux = false
      };
    }
  }

  public class ServerMetrics
  {
    public double CpuUsage { get; set; }
    public double RamUsage { get; set; }
    public double TotalRam { get; set; }
    public bool IsLinux { get; set; }
  }
}
