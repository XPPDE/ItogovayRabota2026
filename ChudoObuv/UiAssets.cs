using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ChudoObuv;

public static class UiAssets
{
    public static string ResourcePath(string fileName) =>
        Path.Combine(AppContext.BaseDirectory, "Resources", fileName);

    public static void ApplyWindowIcon(Window window)
    {
        string path = ResourcePath("app.ico");
        if (!File.Exists(path)) return;
        try
        {
            window.Icon = BitmapFrame.Create(new Uri(path, UriKind.Absolute));
        }
        catch
        {
        }
    }

    public static void LoadMainLogo(System.Windows.Controls.Image image)
    {
        string path = ResourcePath("logo.png");
        if (!File.Exists(path)) return;
        try
        {
            image.Source = new BitmapImage(new Uri(path, UriKind.Absolute));
            image.Visibility = Visibility.Visible;
        }
        catch
        {
            image.Visibility = Visibility.Collapsed;
        }
    }

    public static string ProductImagePath(string? fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return ResourcePath("picture.png");

        string path = Path.Combine(
            AppContext.BaseDirectory,
            "Resources",
            "ProductImages",
            Path.GetFileName(fileName)
        );

        return File.Exists(path)
            ? path
            : ResourcePath("picture.png");
    }
}
