using System.Diagnostics;
using DocConverter.Models;

namespace DocConverter.Services;

public class DocumentConverterService : IDocumentConverter
{
  private readonly string _tempDir;

  public DocumentConverterService()
  {
    _tempDir = Path.Combine(Path.GetTempPath(), "docconverter");
    Directory.CreateDirectory(_tempDir);
  }

  public async Task<ConversionResult> ConvertDocxToPdfAsync(Stream fileStream, string fileName)
  {
    var inputPath = Path.Combine(_tempDir, fileName);
    var outputPath = Path.ChangeExtension(inputPath, ".pdf");

    try
    {
      // Save uploaded bytes to disk
      await using (var fs = File.Create(inputPath))
        await fileStream.CopyToAsync(fs);

      var result = await RunProcessAsync(
          "libreoffice",
          $"--headless --convert-to pdf --outdir \"{_tempDir}\" \"{inputPath}\""
      );

      if (!result.Success)
        return new ConversionResult { Success = false, Message = result.Error };

      if (!File.Exists(outputPath))
        return new ConversionResult { Success = false, Message = "Conversion produced no output file." };

      var fileBytes = await File.ReadAllBytesAsync(outputPath);

      return new ConversionResult
      {
        Success = true,
        FileName = Path.GetFileName(outputPath),
        FileBytes = fileBytes
      };
    }
    finally
    {
      if (File.Exists(inputPath)) File.Delete(inputPath);
      if (File.Exists(outputPath)) File.Delete(outputPath);
    }
  }

  public async Task<ConversionResult> ConvertPdfToDocxAsync(Stream fileStream, string fileName)
  {
    var inputPath = Path.Combine(_tempDir, fileName);
    var outputPath = Path.ChangeExtension(inputPath, ".docx");

    try
    {
      await using (var fs = File.Create(inputPath))
        await fileStream.CopyToAsync(fs);

      var result = await RunProcessAsync(
          "libreoffice",
          $"--headless --convert-to docx --outdir \"{_tempDir}\" \"{inputPath}\""
      );

      if (!result.Success)
        return new ConversionResult { Success = false, Message = result.Error };

      if (!File.Exists(outputPath))
        return new ConversionResult { Success = false, Message = "Conversion produced no output file." };

      var fileBytes = await File.ReadAllBytesAsync(outputPath);

      return new ConversionResult
      {
        Success = true,
        FileName = Path.GetFileName(outputPath),
        FileBytes = fileBytes
      };
    }
    finally
    {
      if (File.Exists(inputPath)) File.Delete(inputPath);
      if (File.Exists(outputPath)) File.Delete(outputPath);
    }
  }

  private Task<(bool Success, string Error)> RunProcessAsync(string command, string arguments)
  {
    var tcs = new TaskCompletionSource<(bool, string)>();

    var process = new Process
    {
      StartInfo = new ProcessStartInfo
      {
        FileName = command,
        Arguments = arguments,
        RedirectStandardOutput = true,
        RedirectStandardError = true,
        UseShellExecute = false,
        CreateNoWindow = true
      },
      EnableRaisingEvents = true
    };

    process.Exited += (sender, args) =>
    {
      var error = process.StandardError.ReadToEnd();
      tcs.SetResult((process.ExitCode == 0, error));
      process.Dispose();
    };

    process.Start();
    return tcs.Task;
  }
}