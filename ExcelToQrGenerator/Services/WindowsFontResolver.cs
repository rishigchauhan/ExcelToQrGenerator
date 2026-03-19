using PdfSharp.Fonts;
using System;
using System.Collections.Generic;
using System.IO;

namespace ExcelToQrGenerator.Services;

/// <summary>
/// Resolves fonts from the Windows Fonts directory for PDFsharp 6.x.
/// </summary>
public sealed class WindowsFontResolver : IFontResolver
{
    private static readonly Dictionary<string, string> FontFiles =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["Arial#Regular"]       = "arial.ttf",
            ["Arial#Bold"]          = "arialbd.ttf",
            ["Arial#Italic"]        = "ariali.ttf",
            ["Arial#BoldItalic"]    = "arialbi.ttf",
            ["Segoe UI#Regular"]    = "segoeui.ttf",
            ["Segoe UI#Bold"]       = "segoeuib.ttf",
            ["Segoe UI#Italic"]     = "segoeuii.ttf",
            ["Segoe UI#BoldItalic"] = "segoeuiz.ttf",
        };

    public FontResolverInfo? ResolveTypeface(
        string familyName, bool isBold, bool isItalic)
    {
        string suffix = (isBold, isItalic) switch
        {
            (true, true)   => "#BoldItalic",
            (true, false)  => "#Bold",
            (false, true)  => "#Italic",
            _              => "#Regular"
        };

        string faceName = familyName + suffix;

        if (FontFiles.ContainsKey(faceName))
            return new FontResolverInfo(faceName);

        // Fallback — simulate style from Arial Regular
        return new FontResolverInfo("Arial#Regular", isBold, isItalic);
    }

    public byte[]? GetFont(string faceName)
    {
        string fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);

        if (FontFiles.TryGetValue(faceName, out var fileName))
        {
            string path = Path.Combine(fontsDir, fileName);
            if (File.Exists(path))
                return File.ReadAllBytes(path);
        }

        // Absolute fallback
        string fallback = Path.Combine(fontsDir, "arial.ttf");
        return File.Exists(fallback) ? File.ReadAllBytes(fallback) : null;
    }
}