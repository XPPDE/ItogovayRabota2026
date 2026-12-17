using ChudoObuv.Data;
using ChudoObuv.Models;
using System.Windows;
using System.Windows.Controls;
namespace ChudoObuv;
public partial class AddOrderItemWindow : Window
{
    private List<Product> _products = new();
    public SizeStock? SelectedSize => SizeCombo.SelectedItem as SizeStock;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public AddOrderItemWindow(UserSession user)
    {
        InitializeComponent(); UiAssets.ApplyWindowIcon(this); LoadProducts();
    }
    private void LoadProducts() { _products = Db.GetProductsForOrder(SearchBox.Text); ProductCombo.ItemsSource = _products; if (_products.Count > 0) ProductCombo.SelectedIndex = 0; }
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { if (IsLoaded) LoadProducts(); }
    private void ProductCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductCombo.SelectedItem is not Product p) return;
        SizeCombo.ItemsSource = Db.GetSizes(p.ProductId); if (SizeCombo.Items.Count > 0) SizeCombo.SelectedIndex = 0; UnitPrice = p.Price; PriceLabel.Text = $"{p.Price:N2} ₽";
    }
    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedSize == null) { MessageBox.Show("Нет доступных размеров.", "Нет остатков", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        if (!int.TryParse(QuantityBox.Text, out int q) || q <= 0 || q > SelectedSize.AvailableQuantity) { MessageBox.Show($"Введите количество от 1 до {SelectedSize.AvailableQuantity}.", "Некорректное количество", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        Quantity = q; DialogResult = true;
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
