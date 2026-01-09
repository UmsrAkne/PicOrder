using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace PicOrder.Converters
{
    /// <summary>
    /// Converts a PNG file path (string) to a BitmapSource.
    /// - Loads image data fully into memory to avoid locking the source file.
    /// - Returns null if the file does not exist or cannot be decoded.
    /// </summary>
    public class PngPathToBitmapSourceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value is not string path || string.IsNullOrWhiteSpace(path))
                {
                    return null;
                }

                if (!File.Exists(path))
                {
                    return null;
                }

                // Read all bytes to avoid locking the original file
                byte[] bytes;
                try
                {
                    bytes = File.ReadAllBytes(path);
                }
                catch
                {
                    return null;
                }

                try
                {
                    using var ms = new MemoryStream(bytes);
                    var bmp = new BitmapImage();
                    bmp.BeginInit();
                    bmp.CacheOption = BitmapCacheOption.OnLoad; // ensure the stream can be closed without locking the file
                    bmp.StreamSource = ms;
                    bmp.EndInit();
                    bmp.Freeze(); // make it cross-thread safe and immutable
                    return bmp;
                }
                catch
                {
                    // Decoding failed or invalid format
                    return null;
                }
            }
            catch
            {
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}