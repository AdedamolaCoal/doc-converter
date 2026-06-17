
namespace DocConverter.Models;

public class ConversionResult
{
  public bool Success { get; set; }
  public string? FileName { get; set; }
  public string? Message { get; set; }
  public string? FilePath { get; set; }
  public byte[]? FileBytes { get; set; }
}