Project: DocConverter

## Overview

DocConverter is a small ASP.NET Core Web API that converts between Microsoft Word (.docx) and PDF formats using LibreOffice in headless mode. It exposes two endpoints for server-side document conversion and is intended to be run on Linux machines where `libreoffice` is available.

## Prerequisites

- .NET 10 SDK (matches `net10.0` target in the project file)
- LibreOffice (accessible as the `libreoffice` command in PATH)
- Git

## Recommended (for local development)

- A modern Linux distribution (conversion relies on LibreOffice). If using WSL2 on Windows, install LibreOffice within the WSL environment.

## Clone

git clone https://your-repo-url.git
cd doc-converter/DocConverter

## Configuration

The project uses the default ASP.NET Core configuration files: `appsettings.json` and `appsettings.Development.json`. No additional configuration is required for the basic conversion functionality.

## Ports and CORS

- The API listens on the default Kestrel ports configured by .NET (see launch settings when running from an IDE).
- CORS policy `AllowAngular` is configured to allow requests from `http://localhost:4500` (used by the included Angular UI). Update `Program.cs` if you need to allow other origins.

## Available endpoints

- POST /api/convert/docx-to-pdf
  - Description: Accepts a single `multipart/form-data` file field named `file` containing a `.docx` document. Returns `application/pdf` on success.
  - Responses:
    - 200: PDF file stream
    - 400: Bad request (missing file or incorrect extension)
    - 500: Conversion error

- POST /api/convert/pdf-to-docx
  - Description: Accepts a single `multipart/form-data` file field named `file` containing a `.pdf` document. Returns `application/vnd.openxmlformats-officedocument.wordprocessingml.document` on success.
  - Responses:
    - 200: DOCX file stream
    - 400: Bad request (missing file or incorrect extension)
    - 500: Conversion error

## How it works

The API saves uploaded files to a temporary directory and invokes LibreOffice in headless mode to perform conversions. Temporary files are removed after each conversion. The logic is implemented in `Services/DocumentConverterService.cs`.

## Running locally

1. Ensure prerequisites are installed (`dotnet --version` and `libreoffice --version`).
2. From the project folder run:

dotnet run --project DocConverter.csproj

This will start the API. By default, Kestrel will choose ports based on your environment. When running in Development the OpenAPI (Swagger) UI is available via the mapped OpenAPI route.

## Example: converting with curl

- Convert DOCX to PDF:

curl -X POST "http://localhost:5072/api/convert/docx-to-pdf" -F "file=@/path/to/input.docx" --output output.pdf

- Convert PDF to DOCX:

curl -X POST "http://localhost:5072/api/convert/pdf-to-docx" -F "file=@/path/to/input.pdf" --output output.docx

## Notes and troubleshooting

- Ensure the `libreoffice` binary is installed and callable from the account running the API. The service invokes `libreoffice --headless --convert-to ...`.
- If conversion fails, check the application logs and inspect LibreOffice STDERR for details. Logs are emitted to the console by default.
- Temporary files are stored in the system temp directory under a `docconverter` subfolder.

## Contributing

Contributions are welcome. When opening issues or PRs, include reproduction steps and environment details (OS, LibreOffice version, .NET SDK version).

## License

Specify license information here.
