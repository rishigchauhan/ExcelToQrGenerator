using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;

namespace ExcelToQrGenerator.Models
{
    public partial class ProductItem : ObservableObject
    {
        [ObservableProperty]
        private bool isSelected;

        [ObservableProperty]
        private string name = string.Empty;

        [ObservableProperty]
        private string size = string.Empty;

        [ObservableProperty]
        private string url = string.Empty;

        [ObservableProperty]
        private byte[]? qrImageBytes;
    }
}
