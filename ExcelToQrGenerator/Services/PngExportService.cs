using ExcelToQrGenerator.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ExcelToQrGenerator.Services
{
    public class PngExportService
    {
        // Replace anything that is not alphanumeric, underscore, or dash
        private static readonly Regex _unsafeChars =
            new(@"[^\w\-]", RegexOptions.Compiled);

        // Collapse consecutive underscores into one
        private static readonly Regex _multiUnderscore =
            new(@"_{2,}", RegexOptions.Compiled);

        public async Task ExportToPngAsync(List<ProductItem> items, string folderPath)
        {
            Directory.CreateDirectory(folderPath);

            foreach (var item in items)
            {
                if (item.QrImageBytes is null || item.QrImageBytes.Length == 0)
                    continue;

                string safeName  = SanitizeFileName($"{item.Name}_{item.Size}");
                string filePath  = Path.Combine(folderPath, $"{safeName}.png");

                await File.WriteAllBytesAsync(filePath, item.QrImageBytes);
            }
        }

        private static string SanitizeFileName(string input)
        {
            string result = _unsafeChars.Replace(input, "_");
            return _multiUnderscore.Replace(result, "_").Trim('_');
        }
    }
}