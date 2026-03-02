using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using PruebaSSR.Data.Models;

namespace PruebaSSR.Services
{
  public class LogService
  {
    private readonly List<MaintenanceLog> _logs = new()
        {
            new MaintenanceLog { Id = 1, Message = "System initialized.", Timestamp = DateTime.Now.AddHours(-2) },
            new MaintenanceLog { Id = 2, Message = "Checking disk space: 85% free.", Timestamp = DateTime.Now.AddHours(-1) }
        };

    private int _nextId = 3;

    public Task<List<MaintenanceLog>> GetLogsAsync()
    {
      return Task.FromResult(_logs.OrderByDescending(l => l.Timestamp).ToList());
    }

    public Task AddLogAsync(string message)
    {
      _logs.Add(new MaintenanceLog
      {
        Id = _nextId++,
        Message = message,
        Timestamp = DateTime.Now
      });
      return Task.CompletedTask;
    }

    public Task DeleteLogAsync(int id)
    {
      var log = _logs.FirstOrDefault(l => l.Id == id);
      if (log != null)
      {
        _logs.Remove(log);
      }
      return Task.CompletedTask;
    }
  }
}
