# Excel to QR Generator

A **Windows desktop app** that reads a product list from Excel and turns every URL into a QR code. Preview the codes, pick the ones you want, and export them as **PNG files** or a **print-ready PDF** grid.

![Windows](https://img.shields.io/badge/Windows-10%2F11-0078D6) ![WinUI 3](https://img.shields.io/badge/WinUI-3-512BD4) ![.NET 8](https://img.shields.io/badge/.NET-8-512BD4) ![License: MIT](https://img.shields.io/badge/license-MIT-green)

## Features

- Import an `.xlsx` file and find the `Name`, `Size` and `Url` columns automatically
- Download a sample Excel template from the app
- Preview each QR code in a table, select some or all
- Set the QR size in pixels
- Export selected or all codes as PNG images
- Export to PDF with your own number of columns and rows per page, ready for sticker sheets

## Excel format

The first row with these three headers is used (letter case doesn't matter):

| Name | Size | Url |
|---|---|---|
| Product A | Large | https://example.com/product-a |
| Product B | Medium | https://example.com/product-b |

Rows whose URL doesn't start with `http` are skipped. `Urls` also works as the header name.

## Run it

**You need:** Windows 10 (1809) or later, Visual Studio 2022 with the *Windows App SDK / WinUI* workload, .NET 8 SDK.

1. Open `ExcelToQrGenerator.slnx` in Visual Studio.
2. Set `ExcelToQrGenerator` as the startup project.
3. Press **F5**.

## Built with

C# · WinUI 3 (Windows App SDK) · MVVM (CommunityToolkit.Mvvm) · [ClosedXML](https://github.com/ClosedXML/ClosedXML) for Excel · [QRCoder](https://github.com/codebude/QRCoder) for QR codes · [PDFsharp](https://github.com/empira/PDFsharp) for PDF

## License

[MIT](LICENSE)
