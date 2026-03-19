using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExcelToQrGenerator.Services;
using ExcelToQrGenerator.ViewModels;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace ExcelToQrGenerator;

public sealed partial class MainWindow : Window
{
    private readonly MainViewModel _vm;

    public MainWindow()
    {
        InitializeComponent();

        // Mica backdrop — follows system light / dark theme automatically
        SystemBackdrop = new MicaBackdrop();

        _vm = new MainViewModel();
        RootGrid.DataContext = _vm;
    }

    // ── Picker helpers ────────────────────────────────────────────────────

    /// <summary>Opens a FileOpenPicker filtered to .xlsx / .xls.</summary>
    public async Task<string?> OpenExcelFilePicker()
    {
        var picker = new FileOpenPicker();
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
        picker.SuggestedStartLocation = PickerLocationId.Desktop;
        picker.FileTypeFilter.Add(".xlsx");
        picker.FileTypeFilter.Add(".xls");

        var file = await picker.PickSingleFileAsync();
        return file?.Path;
    }

    /// <summary>Opens a FolderPicker.</summary>
    public async Task<string?> OpenFolderPicker()
    {
        var picker = new FolderPicker();
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
        picker.SuggestedStartLocation = PickerLocationId.Desktop;
        picker.FileTypeFilter.Add("*");

        var folder = await picker.PickSingleFolderAsync();
        return folder?.Path;
    }

    /// <summary>Opens a FileSavePicker filtered to .pdf.</summary>
    public async Task<string?> OpenSavePdfPicker()
    {
        var picker = new FileSavePicker();
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
        picker.SuggestedStartLocation = PickerLocationId.Desktop;
        picker.FileTypeChoices.Add("PDF Document", new List<string> { ".pdf" });
        picker.SuggestedFileName = "QRExport";

        var file = await picker.PickSaveFileAsync();
        return file?.Path;
    }

    /// <summary>Opens a FileSavePicker filtered to .xlsx for the template.</summary>
    public async Task<string?> OpenSaveExcelPicker()
    {
        var picker = new FileSavePicker();
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(this));
        picker.SuggestedStartLocation = PickerLocationId.Desktop;
        picker.FileTypeChoices.Add("Excel Workbook", new List<string> { ".xlsx" });
        picker.SuggestedFileName = "QR_Import_Template";

        var file = await picker.PickSaveFileAsync();
        return file?.Path;
    }

    // ── Button Click handlers ─────────────────────────────────────────────

    private async void DownloadTemplateBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = await OpenSaveExcelPicker();
            if (path is null) return;

            var excelService = new ExcelService();
            await Task.Run(() => excelService.SaveTemplate(path));

            _vm.StatusMessage = $"Template saved to: {path}";
        }
        catch (Exception ex) { await ShowErrorAsync(ex.Message); }
    }

    private async void UploadExcelBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = await OpenExcelFilePicker();
            if (path is null) return;
            await _vm.UploadExcelCommand.ExecuteAsync(path);
        }
        catch (Exception ex) { await ShowErrorAsync(ex.Message); }
    }

    private async void ExportPngSelectedBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = await OpenFolderPicker();
            if (path is null) return;
            await _vm.ExportPngSelectedCommand.ExecuteAsync(path);
        }
        catch (Exception ex) { await ShowErrorAsync(ex.Message); }
    }

    private async void ExportPngAllBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = await OpenFolderPicker();
            if (path is null) return;
            await _vm.ExportPngAllCommand.ExecuteAsync(path);
        }
        catch (Exception ex) { await ShowErrorAsync(ex.Message); }
    }

    private async void ExportPdfSelectedBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = await OpenSavePdfPicker();
            if (path is null) return;
            await _vm.ExportPdfSelectedCommand.ExecuteAsync(path);
        }
        catch (Exception ex) { await ShowErrorAsync(ex.Message); }
    }

    private async void ExportPdfAllBtn_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var path = await OpenSavePdfPicker();
            if (path is null) return;
            await _vm.ExportPdfAllCommand.ExecuteAsync(path);
        }
        catch (Exception ex) { await ShowErrorAsync(ex.Message); }
    }

    // ── Error dialog ──────────────────────────────────────────────────────

    private async Task ShowErrorAsync(string message)
    {
        await new ContentDialog
        {
            Title = "Error",
            Content = message,
            CloseButtonText = "OK",
            XamlRoot = RootGrid.XamlRoot
        }.ShowAsync();
    }
}