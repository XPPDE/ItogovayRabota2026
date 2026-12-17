using ChudoObuv.Data;
using ChudoObuv.Models;
using System.Windows;
using System.Windows.Controls;
namespace ChudoObuv;
public partial class ManagedOrderWindow : Window
{
    private readonly UserSession _user;
    private List<Product> _products = new();
    public ManagedOrderWindow(UserSession user)
    {
        InitializeComponent(); UiAssets.ApplyWindowIcon(this); _user = user;
        CustomerCombo.ItemsSource = Db.GetCustomers(); if (CustomerCombo.Items.Count > 0) CustomerCombo.SelectedIndex = 0;
        DatePicker.SelectedDate = DateTime.Today; LoadProducts();
    }
    private void LoadProducts()
    {
        _products = Db.GetProductsForOrder(SearchBox.Text); ProductCombo.ItemsSource = _products;
        if (_products.Count > 0) ProductCombo.SelectedIndex = 0; else { SizeCombo.ItemsSource = null; PriceLabel.Text = ""; }
    }
    private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) { if (IsLoaded) LoadProducts(); }
    private void ProductCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductCombo.SelectedItem is not Product p) return;
        SizeCombo.ItemsSource = Db.GetSizes(p.ProductId); if (SizeCombo.Items.Count > 0) SizeCombo.SelectedIndex = 0;
        PriceLabel.Text = $"Цена: {p.Price:N2} ₽";
    }
    private void Create_Click(object sender, RoutedEventArgs e)
    {
        if (CustomerCombo.SelectedItem is not User customer) { MessageBox.Show("Выберите клиента.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        if (DatePicker.SelectedDate is not DateTime date) { MessageBox.Show("Укажите дату заказа.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        if (ProductCombo.SelectedItem is not Product product || SizeCombo.SelectedItem is not SizeStock size) { MessageBox.Show("Выберите товар и доступный размер.", "Проверка данных", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        if (!int.TryParse(QuantityBox.Text, out int quantity) || quantity <= 0 || quantity > size.AvailableQuantity) { MessageBox.Show($"Количество должно быть от 1 до {size.AvailableQuantity}.", "Некорректное количество", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        try { Db.CreateManagedOrder(_user, customer.UserId, date.Date.Add(DateTime.Now.TimeOfDay), size.ProductSizeId, quantity, product.Price); DialogResult = true; }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Не удалось создать заказ", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
