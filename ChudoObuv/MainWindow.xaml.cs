using ChudoObuv.Data;
using ChudoObuv.Models;
using System.Collections.ObjectModel;
using System.Windows;
namespace ChudoObuv;

public partial class MainWindow : Window
{
    private readonly UserSession _user;
    private bool _loading;
    private readonly ObservableCollection<CartLine> _cart = new();
    public MainWindow(UserSession user)
    {
        InitializeComponent(); UiAssets.ApplyWindowIcon(this);
        UiAssets.LoadMainLogo(LogoImage); _user = user;
        UserLabel.Text = $"{user.FullName} ({user.RoleName})";
        _loading = true;
        bool guest = user.RoleName == "Гость";
        SearchTextBox.IsEnabled = !guest; CategoryComboBox.IsEnabled = !guest; SortComboBox.IsEnabled = !guest;
        CreateOrderButton.Visibility = guest ? Visibility.Collapsed : Visibility.Visible;
        CheckoutButton.Visibility = guest ? Visibility.Collapsed : Visibility.Visible;
        RemoveCartLineButton.Visibility = guest ? Visibility.Collapsed : Visibility.Visible;
        OrdersButton.Visibility = guest ? Visibility.Collapsed : Visibility.Visible;
        CartGrid.ItemsSource = _cart;
        OrdersButton.Content = user.CanManageOrders ? "Управление заказами" : "Мои заказы";
        CategoryComboBox.Items.Add("Все категории");
        foreach (var category in Db.GetCategories()) CategoryComboBox.Items.Add(category);
        CategoryComboBox.SelectedIndex = 0;
        SortComboBox.ItemsSource = new[] { "Без сортировки", "Цена по возрастанию", "Цена по убыванию" };
        SortComboBox.SelectedIndex = 0;
        _loading = false; LoadProducts();
    }
    private void LoadProducts()
    {
        try
        {
            string? category = CategoryComboBox.SelectedIndex <= 0 ? null : CategoryComboBox.SelectedItem?.ToString();
            string sort = SortComboBox.SelectedItem?.ToString() ?? "Без сортировки";
            var products = Db.GetProducts(SearchTextBox.Text, category, sort);
            ProductsGrid.ItemsSource = products;
            StatusLabel.Text = $"Найдено моделей: {products.Count}.";
        }
        catch (Exception ex) { MessageBox.Show("Ошибка загрузки каталога:\n\n" + ex.Message, "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
    private void Filters_Changed(object sender, EventArgs e) { if (!_loading && IsLoaded) LoadProducts(); }
    private void Refresh_Click(object sender, RoutedEventArgs e)
    {
        LoadProducts();
    }

    private void CreateOrder_Click(object sender, RoutedEventArgs e)
    {
        if (ProductsGrid.SelectedItem is not Product product)
        {
            MessageBox.Show("Выберите товар в каталоге.", "Товар не выбран", MessageBoxButton.OK, MessageBoxImage.Information); return;
        }
        try
        {
            var sizes = Db.GetSizes(product.ProductId);
            if (sizes.Count == 0) { MessageBox.Show("Нет доступных размеров этой модели.", "Нет остатков", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
            var dialog = new ProductOrderWindow(product, sizes) { Owner = this };
            if (dialog.ShowDialog() == true && dialog.SelectedSize != null)
            {
                var existing = _cart.FirstOrDefault(x => x.ProductSizeId == dialog.SelectedSize.ProductSizeId);
                if (existing != null)
                {
                    if (existing.Quantity + dialog.Quantity > dialog.SelectedSize.AvailableQuantity) { MessageBox.Show("В корзине уже есть это количество. Превышен доступный остаток.", "Недостаточно товара", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
                    existing.Quantity += dialog.Quantity;
                }
                else _cart.Add(new CartLine { ProductSizeId = dialog.SelectedSize.ProductSizeId, ProductName = product.DisplayName, SizeName = dialog.SelectedSize.SizeName, Quantity = dialog.Quantity, AvailableQuantity = dialog.SelectedSize.AvailableQuantity, UnitPrice = product.FinalPrice });
                CartGrid.Items.Refresh(); StatusLabel.Text = $"В корзине позиций: {_cart.Count}; пар: {_cart.Sum(x => x.Quantity)}.";
            }
        }
        catch (Exception ex) { MessageBox.Show("Не удалось оформить заказ:\n\n" + ex.Message, "Ошибка заказа", MessageBoxButton.OK, MessageBoxImage.Error); }
    }
    private void RemoveCartLine_Click(object sender, RoutedEventArgs e)
    {
        if (CartGrid.SelectedItem is not CartLine line) { MessageBox.Show("Выберите позицию в корзине.", "Позиция не выбрана", MessageBoxButton.OK, MessageBoxImage.Information); return; }
        _cart.Remove(line); StatusLabel.Text = $"В корзине позиций: {_cart.Count}; пар: {_cart.Sum(x => x.Quantity)}.";
    }
    private void Checkout_Click(object sender, RoutedEventArgs e)
    {
        if (_cart.Count == 0) 
        { 
            MessageBox.Show(
                "Добавьте товары в корзину.", 
                "Корзина пуста", 
                MessageBoxButton.OK, 
                MessageBoxImage.Information); 
            return; 
        }

        if (MessageBox.Show($"Оформить заказ на {_cart.Sum(x => x.Quantity)} пар(ы) обуви на сумму {_cart.Sum(x => x.LineTotal):N2} ₽?", "Подтверждение заказа", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes) return;
        try 
        { 
            Db.CreateOrder(_user, _cart.ToList()); 
            _cart.Clear(); CartGrid.Items.Refresh(); 
            LoadProducts(); 
            MessageBox.Show("Заказ успешно оформлен. Остатки обновлены.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information); 
        }
        catch (Exception ex) 
        { 
            MessageBox.Show("Не удалось оформить заказ:\n" + ex.Message, "Ошибка заказа", MessageBoxButton.OK, MessageBoxImage.Error); 
        }
    }
    private void Orders_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            new OrdersWindow(_user)
            {
                Owner = this
            }
            .ShowDialog();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void Logout_Click(object sender, RoutedEventArgs e)
    {
        var login = new LoginWindow(); Application.Current.MainWindow = login; login.Show();
        Close();
    }
}
