using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExcelToQrGenerator.Models;
using ExcelToQrGenerator.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ExcelToQrGenerator.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly ExcelService _excelService = new();
        private readonly QrCodeService _qrCodeService = new();
        private readonly PngExportService _pngExportService = new();
        private readonly PdfExportService _pdfExportService = new();

        public ObservableCollection<ProductItem> Products { get; } = new();

        [ObservableProperty] private int qrSizePx = 250;
        [ObservableProperty] private int pdfGridColumns = 3;
        [ObservableProperty] private int pdfGridRows = 3;
        [ObservableProperty] private bool isLoading;
        [ObservableProperty] private string statusMessage = string.Empty;

        /// <summary>True when at least one product has a generated QR code.</summary>
        [ObservableProperty] private bool hasAnyQrCodes;

        // ── Excel ────────────────────────────────────────────────────────────

        [RelayCommand]
        private async Task UploadExcelAsync(string filePath)
        {
            try
            {
                IsLoading = true;

                if (string.IsNullOrEmpty(filePath)) return;

                var loaded = await Task.Run(() => _excelService.ReadExcel(filePath));

                Products.Clear();
                foreach (var item in loaded)
                    Products.Add(item);

                HasAnyQrCodes = false;
                StatusMessage = $"Loaded {Products.Count} item(s) from Excel.";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Excel error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ── Selection ────────────────────────────────────────────────────────

        [RelayCommand]
        private void SelectAll()
        {
            if (HasAnyQrCodes)
            {
                // Only select items that already have QR codes
                foreach (var item in Products)
                    item.IsSelected = item.QrImageBytes?.Length > 0;

                var count = Products.Count(p => p.IsSelected);
                StatusMessage = $"{count} item(s) with QR codes selected.";
            }
            else
            {
                // No QR codes yet — select all (for "Generate Selected" workflow)
                foreach (var item in Products)
                    item.IsSelected = true;

                StatusMessage = $"{Products.Count} item(s) selected. Generate QR codes first.";
            }
        }

        [RelayCommand]
        private void DeselectAll()
        {
            foreach (var item in Products)
                item.IsSelected = false;

            StatusMessage = "All items deselected.";
        }

        // ── QR Generation ────────────────────────────────────────────────────

        [RelayCommand]
        private async Task GenerateSelectedAsync()
        {
            try
            {
                IsLoading = true;
                var targets = Products.Where(p => p.IsSelected).ToList();

                if (targets.Count == 0) { StatusMessage = "No items selected."; return; }

                var results = await Task.Run(() =>
                    targets.Select(p => (p, bytes: _qrCodeService.GenerateQrPng(p.Url, QrSizePx, p.Name, p.Size)))
                           .ToList());

                foreach (var (item, bytes) in results)
                    item.QrImageBytes = bytes;

                HasAnyQrCodes = Products.Any(p => p.QrImageBytes?.Length > 0);
                StatusMessage = $"Generated QR codes for {results.Count} selected item(s).";
            }
            catch (Exception ex)
            {
                StatusMessage = $"QR generation error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task GenerateAllAsync()
        {
            try
            {
                IsLoading = true;
                var targets = Products.ToList();

                if (targets.Count == 0) { StatusMessage = "No items loaded."; return; }

                var results = await Task.Run(() =>
                    targets.Select(p => (p, bytes: _qrCodeService.GenerateQrPng(p.Url, QrSizePx, p.Name, p.Size)))
                           .ToList());

                foreach (var (item, bytes) in results)
                    item.QrImageBytes = bytes;

                HasAnyQrCodes = true;
                StatusMessage = $"Generated QR codes for all {results.Count} item(s).";
            }
            catch (Exception ex)
            {
                StatusMessage = $"QR generation error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ── PNG Export ───────────────────────────────────────────────────────

        [RelayCommand]
        private async Task ExportPngSelectedAsync(string folderPath)
        {
            try
            {
                IsLoading = true;
                var targets = Products.Where(p => p.IsSelected && p.QrImageBytes?.Length > 0).ToList();

                if (targets.Count == 0) { StatusMessage = "No selected items with QR codes."; return; }
                if (string.IsNullOrEmpty(folderPath)) return;

                await _pngExportService.ExportToPngAsync(targets, folderPath);
                StatusMessage = $"Exported {targets.Count} PNG(s) to: {folderPath}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"PNG export error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task ExportPngAllAsync(string folderPath)
        {
            try
            {
                IsLoading = true;
                var targets = Products.Where(p => p.QrImageBytes?.Length > 0).ToList();

                if (targets.Count == 0) { StatusMessage = "No items with QR codes to export."; return; }
                if (string.IsNullOrEmpty(folderPath)) return;

                await _pngExportService.ExportToPngAsync(targets, folderPath);
                StatusMessage = $"Exported {targets.Count} PNG(s) to: {folderPath}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"PNG export error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        // ── PDF Export ───────────────────────────────────────────────────────

        [RelayCommand]
        private async Task ExportPdfSelectedAsync(string filePath)
        {
            try
            {
                IsLoading = true;
                var targets = Products.Where(p => p.IsSelected && p.QrImageBytes?.Length > 0).ToList();

                if (targets.Count == 0) { StatusMessage = "No selected items with QR codes."; return; }
                if (string.IsNullOrEmpty(filePath)) return;

                await Task.Run(() =>
                    _pdfExportService.ExportToPdf(targets, filePath, PdfGridColumns, PdfGridRows));

                StatusMessage = $"Exported PDF ({targets.Count} item(s)) to: {filePath}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"PDF export error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task ExportPdfAllAsync(string filePath)
        {
            try
            {
                IsLoading = true;
                var targets = Products.Where(p => p.QrImageBytes?.Length > 0).ToList();

                if (targets.Count == 0) { StatusMessage = "No items with QR codes to export."; return; }
                if (string.IsNullOrEmpty(filePath)) return;

                await Task.Run(() =>
                    _pdfExportService.ExportToPdf(targets, filePath, PdfGridColumns, PdfGridRows));

                StatusMessage = $"Exported PDF ({targets.Count} item(s)) to: {filePath}";
            }
            catch (Exception ex)
            {
                StatusMessage = $"PDF export error: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}