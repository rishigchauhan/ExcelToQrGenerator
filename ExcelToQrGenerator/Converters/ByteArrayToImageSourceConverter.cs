using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using Windows.Storage.Streams;

namespace ExcelToQrGenerator;

/// <summary>Converts a <c>byte[]</c> QR PNG payload to a <see cref="BitmapImage"/>.</summary>
public sealed class ByteArrayToImageSourceConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, string language)
    {
        if (value is not byte[] { Length: > 0 } bytes)
            return null;

        try
        {
            var bitmap = new BitmapImage();
            using var stream = new InMemoryRandomAccessStream();

            // Write bytes into the stream synchronously via DataWriter
            var writer = new DataWriter(stream);
            writer.WriteBytes(bytes);
            writer.StoreAsync().GetResults();
            writer.DetachStream(); // prevent writer from closing the stream on GC

            stream.Seek(0);
            bitmap.SetSource(stream);
            return bitmap;
        }
        catch
        {
            // Return null so the Image simply shows nothing on bad data
            return null;
        }
    }

    public object ConvertBack(object value, Type targetType, object parameter, string language) =>
        throw new NotSupportedException($"{nameof(ByteArrayToImageSourceConverter)} is one-way only.");
}