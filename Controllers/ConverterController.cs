using Microsoft.AspNetCore.Mvc;
using DocConverter.Services;

namespace DocConverter.Controllers;

[ApiController]
[Route("api/convert")]
public class ConverterController : ControllerBase
{
  private readonly IDocumentConverter _converter;

  public ConverterController(IDocumentConverter converter)
  {
    _converter = converter;
  }

  [HttpPost("docx-to-pdf")]
  public async Task<IActionResult> ConvertDocxToPdf(IFormFile file)
  {
    if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

    if (!file.FileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
      return BadRequest("Invalid file format. Please upload a .docx file.");

    using var stream = file.OpenReadStream();
    var result = await _converter.ConvertDocxToPdfAsync(stream, file.FileName);

    if (!result.Success) return StatusCode(500, result.Message);

    return File(result.FileBytes!, "application/pdf", result.FileName);
  }

  [HttpPost("pdf-to-docx")]
  public async Task<IActionResult> ConvertPdfToDocx(IFormFile file)
  {
    if (file == null || file.Length == 0) return BadRequest("No file uploaded.");

    if (!file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) return BadRequest("Invalid file format. Please upload a .pdf file.");

    using var stream = file.OpenReadStream();
    var result = await _converter.ConvertPdfToDocxAsync(stream, file.FileName);

    if (!result.Success) return StatusCode(500, result.Message);
    return File(result.FileBytes!, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", result.FileName);
  }
}