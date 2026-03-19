using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace ExcelToQrGenerator;

/// <summary>Converts a <c>bool</c> to <see cref="Visibility"/>.</summary>
public sealed class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, string language) =>
        value is true ? Visibility.Visible : Visibility.Collapsed;

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        value is Visibility.Visible;
}