using ChudoObuv.Models;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
namespace ChudoObuv;
public partial class ProductOrderWindow : Window
{
    public SizeStock? SelectedSize => SizeComboBox.SelectedItem as SizeStock;
    public int Quantity { get; private set; }
    public ProductOrderWindow(Product product, List<SizeStock> sizes)
    {
        InitializeComponent(); UiAssets.ApplyWindowIcon(this);
        ProductNameLabel.Text = product.ProductName; ManufacturerLabel.Text = "Производство: " + product.ManufacturerName;
        CategoryLabel.Text = "Категория: " + product.CategoryName; PriceLabel.Text = $"Цена со скидкой: {product.FinalPrice:N2} ₽";
        CompositionLabel.Text = string.IsNullOrWhiteSpace(product.Composition) ? "Не указан" : product.Composition;
        DescriptionLabel.Text = string.IsNullOrWhiteSpace(product.Description) ? "Описание отсутствует" : product.Description;
        if (!string.IsNullOrWhiteSpace(product.ImagePath) && System.IO.File.Exists(product.ImagePath))
        { try { ProductImage.Source = new BitmapImage(new Uri(product.ImagePath, UriKind.Absolute)); } catch { } }
        SizeComboBox.ItemsSource = sizes; if (SizeComboBox.Items.Count > 0) SizeComboBox.SelectedIndex = 0;
    }
    private void SizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    { if (SelectedSize != null) { AvailableLabel.Text = $"Доступно: {SelectedSize.AvailableQuantity} пар."; QuantityTextBox.Text = "1"; } }
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedSize == null) { MessageBox.Show("Нет доступных размеров.", "Нет остатков", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        if (!int.TryParse(QuantityTextBox.Text, out int q) || q <= 0 || q > SelectedSize.AvailableQuantity) { MessageBox.Show($"Введите количество от 1 до {SelectedSize.AvailableQuantity}.", "Некорректное количество", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        Quantity = q; DialogResult = true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
