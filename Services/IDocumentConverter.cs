using DocConverter.Models;

namespace DocConverter.Services;

public interface IDocumentConverter
{
  Task<ConversionResult> ConvertDocxToPdfAsync(Stream fileStream, string fileName);
  Task<ConversionResult> ConvertPdfToDocxAsync(Stream fileStream, string fileName);
}