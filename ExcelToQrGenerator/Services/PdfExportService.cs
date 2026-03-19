using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;
using ExcelToQrGenerator.Models;
using System.IO;
using System;
using System.Collections.Generic;

namespace ExcelToQrGenerator.Services
{
    public class PdfExportService
    {
        private const double Margin = 20.0; // pt
        private const double NameHeight = 14.0; // pt
        private const double SizeHeight = 12.0; // pt
        private const double TotalLabel = NameHeight + SizeHeight; // 26 pt
        private const double CellPadding = 4.0; // pt

        static PdfExportService()
        {
            // PDFsharp 6.x requires an explicit font resolver on .NET 6+
            GlobalFontSettings.FontResolver ??= new WindowsFontResolver();
        }

        public void ExportToPdf(
            List<ProductItem> items,
            string outputPath,
            int gridColumns,
            int gridRows)
        {
            // Streams and XImages must stay alive until document.Save()
            var streams = new List<MemoryStream>();
            var xImages = new List<XImage>();

            try
            {
                using var document = new PdfDocument();
                document.Info.Title = "QR Code Export";

                int cellsPerPage = gridColumns * gridRows;
                int itemIndex = 0;

                while (itemIndex < items.Count)
                {
                    var page = document.AddPage();
                    page.Size = PageSize.A4;

                    double availW = page.Width.Point - 2 * Margin;
                    double availH = page.Height.Point - 2 * Margin;
                    double cellW = availW / gridColumns;
                    double cellH = availH / gridRows;

                    using var gfx = XGraphics.FromPdfPage(page);

                    var borderPen = new XPen(XColors.LightGray, 0.5);
                    var nameFont = new XFont("Arial", 7, XFontStyleEx.Bold);
                    var sizeFont = new XFont("Arial", 6, XFontStyleEx.Regular);
                    var labelFmt = new XStringFormat
                    {
                        Alignment = XStringAlignment.Center,
                        LineAlignment = XLineAlignment.Center
                    };

                    for (int cell = 0; cell < cellsPerPage && itemIndex < items.Count; cell++, itemIndex++)
                    {
                        int col = cell % gridColumns;
                        int row = cell / gridColumns;

                        double cellX = Margin + col * cellW;
                        double cellY = Margin + row * cellH;

                        // Thin border around the cell
                        gfx.DrawRectangle(borderPen, new XRect(cellX, cellY, cellW, cellH));

                        var item = items[itemIndex];

                        // QR image — centred horizontally, padded from top
                        if (item.QrImageBytes is { Length: > 0 })
                        {
                            double qrSize = Math.Min(
                                cellW - 2 * CellPadding,
                                cellH - TotalLabel - 3 * CellPadding);

                            double qrX = cellX + (cellW - qrSize) / 2.0;
                            double qrY = cellY + CellPadding;

                            var ms = new MemoryStream(item.QrImageBytes);
                            streams.Add(ms);

                            var xImage = XImage.FromStream(ms);
                            xImages.Add(xImage);

                            gfx.DrawImage(xImage, qrX, qrY, qrSize, qrSize);
                        }

                        // Name label centred above size
                        gfx.DrawString(
                            item.Name,
                            nameFont,
                            XBrushes.Black,
                            new XRect(cellX, cellY + cellH - TotalLabel - CellPadding,
                                      cellW, NameHeight),
                            labelFmt);

                        // Size label centred at the bottom
                        gfx.DrawString(
                            item.Size,
                            sizeFont,
                            XBrushes.DarkGray,
                            new XRect(cellX, cellY + cellH - SizeHeight - CellPadding,
                                      cellW, SizeHeight),
                            labelFmt);
                    }
                }

                document.Save(outputPath);
            }
            finally
            {
                foreach (var img in xImages) img.Dispose();
                foreach (var s in streams) s.Dispose();
            }
        }
    }
}