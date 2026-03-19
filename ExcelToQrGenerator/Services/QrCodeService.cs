using QRCoder;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

namespace ExcelToQrGenerator.Services
{
    public class QrCodeService
    {
        private const int NameLabelHeight = 24;
        private const int SizeLabelHeight = 20;
        private const int TotalLabelHeight = NameLabelHeight + SizeLabelHeight;
        private const float NameFontSize = 9f;
        private const float SizeFontSize = 8f;

        public byte[] GenerateQrPng(string url, int sizePx, string name, string size)
        {
            // 1. Generate raw QR PNG (10 px per module; will be scaled below)
            var qrGenerator = new QRCodeGenerator();
            var qrData = qrGenerator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);

            using var pngQrCode = new PngByteQRCode(qrData);
            byte[] rawPng = pngQrCode.GetGraphic(10);

            // 2. Scale QR to sizePx × sizePx and append label rows
            using var qrStream = new MemoryStream(rawPng);
            using var qrBitmap = new Bitmap(qrStream);

            int totalHeight = sizePx + TotalLabelHeight;
            using var canvas = new Bitmap(sizePx, totalHeight, PixelFormat.Format32bppArgb);
            using var g = Graphics.FromImage(canvas);

            g.Clear(Color.White);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // Draw QR scaled to target size
            g.DrawImage(qrBitmap, new Rectangle(0, 0, sizePx, sizePx));

            using var format = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.EllipsisCharacter
            };

            // Draw name centred beneath the QR
            using var nameFont = new Font("Arial", NameFontSize, FontStyle.Bold, GraphicsUnit.Point);
            g.DrawString(
                name, nameFont, Brushes.Black,
                new RectangleF(0, sizePx, sizePx, NameLabelHeight),
                format);

            // Draw size centred beneath the name
            using var sizeFont = new Font("Arial", SizeFontSize, FontStyle.Regular, GraphicsUnit.Point);
            g.DrawString(
                size, sizeFont, Brushes.Gray,
                new RectangleF(0, sizePx + NameLabelHeight, sizePx, SizeLabelHeight),
                format);

            // 3. Return as PNG byte array
            using var output = new MemoryStream();
            canvas.Save(output, ImageFormat.Png);
            return output.ToArray();
        }
    }
}