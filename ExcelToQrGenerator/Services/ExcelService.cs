using ClosedXML.Excel;
using ExcelToQrGenerator.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ExcelToQrGenerator.Services
{
    public class ExcelService
    {
        public List<ProductItem> ReadExcel(string filePath)
        {
            var items = new List<ProductItem>();

            using var workbook = new XLWorkbook(filePath);
            var worksheet = workbook.Worksheets.First();

            int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
            if (lastRow == 0) return items;

            // Scan up to the first 20 rows to locate the header
            int headerRow = -1;
            int nameCol = -1, sizeCol = -1, urlCol = -1;
            int searchLimit = Math.Min(lastRow, 20);

            for (int r = 1; r <= searchLimit; r++)
            {
                int n = -1, s = -1, u = -1;

                foreach (var cell in worksheet.Row(r).CellsUsed())
                {
                    var val = cell.GetString().Trim();
                    int col = cell.Address.ColumnNumber;

                    if (val.Equals("Name", StringComparison.OrdinalIgnoreCase))
                        n = col;
                    else if (val.Equals("Size", StringComparison.OrdinalIgnoreCase))
                        s = col;
                    else if (val.Equals("Urls", StringComparison.OrdinalIgnoreCase) ||
                             val.Equals("Url", StringComparison.OrdinalIgnoreCase))
                        u = col;
                }

                if (n != -1 && s != -1 && u != -1)
                {
                    headerRow = r;
                    nameCol = n; sizeCol = s; urlCol = u;
                    break;
                }
            }

            if (headerRow == -1) return items;

            for (int r = headerRow + 1; r <= lastRow; r++)
            {
                string url = worksheet.Cell(r, urlCol).GetString().Trim();

                if (string.IsNullOrWhiteSpace(url) ||
                    !url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    continue;

                items.Add(new ProductItem
                {
                    Name = worksheet.Cell(r, nameCol).GetString().Trim(),
                    Size = worksheet.Cell(r, sizeCol).GetString().Trim(),
                    Url = url
                });
            }

            return items;
        }

        /// <summary>
        /// Generates a sample Excel template with the required columns and example rows.
        /// </summary>
        public void SaveTemplate(string filePath)
        {
            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Import Template");

            // ── Header row ──
            ws.Cell(1, 1).Value = "Name";
            ws.Cell(1, 2).Value = "Size";
            ws.Cell(1, 3).Value = "Urls";

            var headerRange = ws.Range("A1:C1");
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#0078D4");
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            // ── Sample rows ──
            ws.Cell(2, 1).Value = "Product A";
            ws.Cell(2, 2).Value = "Large";
            ws.Cell(2, 3).Value = "https://example.com/product-a";

            ws.Cell(3, 1).Value = "Product B";
            ws.Cell(3, 2).Value = "Medium";
            ws.Cell(3, 3).Value = "https://example.com/product-b";

            ws.Cell(4, 1).Value = "Product C";
            ws.Cell(4, 2).Value = "Small";
            ws.Cell(4, 3).Value = "https://example.com/product-c";

            // ── Auto-fit & borders ──
            ws.Columns().AdjustToContents();
            ws.Column(1).Width = Math.Max(ws.Column(1).Width, 20);
            ws.Column(3).Width = Math.Max(ws.Column(3).Width, 35);

            var dataRange = ws.RangeUsed();
            dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            workbook.SaveAs(filePath);
        }
    }
}