using System;
using System.ComponentModel.DataAnnotations;

namespace PruebaSSR.Data.Models
{
  public class MaintenanceLog
  {
    public int Id { get; set; }

    [Required]
    public string Message { get; set; } = string.Empty;

    public DateTime Timestamp { get; set; } = DateTime.Now;
  }
}
