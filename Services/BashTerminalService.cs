using System.Diagnostics;

namespace PruebaSSR.Services
{
  public class BashTerminalService
  {
    public async Task<string> ExecuteCommandAsync(string command)
    {
      return await Task.Run(() =>
      {
        try
        {
          var psi = new ProcessStartInfo
          {
            FileName = "bash", // Expecting bash in path (Linux or WSL)
            Arguments = $"-c \"{command}\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
          };

          if (System.Runtime.InteropServices.RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Windows))
          {
            psi.FileName = "cmd.exe";
            psi.Arguments = $"/c {command}";
          }

          using var process = Process.Start(psi);
          if (process == null) return "Error: Could not start process.";

          string output = process.StandardOutput.ReadToEnd();
          string error = process.StandardError.ReadToEnd();
          process.WaitForExit();

          return !string.IsNullOrEmpty(error) ? $"Error: {error}" : output;
        }
        catch (Exception ex)
        {
          return $"Exception: {ex.Message}";
        }
      });
    }
  }
}
