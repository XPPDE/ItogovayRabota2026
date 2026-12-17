using ChudoObuv.Data;
using ChudoObuv.Models;
using System.Windows;
using System.Windows.Controls;
namespace ChudoObuv;
public partial class OrdersWindow : Window
{
    private readonly UserSession _user;
    private bool _changingSelection;
    public OrdersWindow(UserSession user)
    {
        InitializeComponent(); UiAssets.ApplyWindowIcon(this); _user = user;
        HeaderText.Text = user.IsAdmin ? "Управление заказами — Администратор" : user.IsManager ? "Управление заказами — Менеджер" : "Мои заказы";
        RoleHint.Text = user.IsAdmin ? "Администратор: просмотр, создание, удаление заказов, изменение даты и удаление позиций." : user.IsManager ? "Менеджер: просмотр состава, создание и удаление заказов, добавление позиций." : "Вы можете просматривать только собственные заказы.";
        DeleteOrderButton.Visibility = user.CanManageOrders ? Visibility.Visible : Visibility.Collapsed;
        NewOrderButton.Visibility = user.CanManageOrders ? Visibility.Visible : Visibility.Collapsed; AddItemButton.Visibility = user.CanManageOrders ? Visibility.Visible : Visibility.Collapsed;
        RemoveItemButton.Visibility = user.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        OrderDatePicker.Visibility = user.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        SaveDateButton.Visibility = user.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        LoadOrders();
    }
    private int? SelectedOrderId => (OrdersGrid.SelectedItem as OrderSummary)?.OrderId;
    private void LoadOrders()
    {
        _changingSelection = true; OrdersGrid.ItemsSource = Db.GetOrders(_user); _changingSelection = false;
        if (OrdersGrid.Items.Count > 0) OrdersGrid.SelectedIndex = 0; else { ItemsGrid.ItemsSource = null; OrderDatePicker.SelectedDate = null; }
    }
    private void LoadItems()
    {
        if (SelectedOrderId is not int id) { ItemsGrid.ItemsSource = null; return; }
        ItemsGrid.ItemsSource = Db.GetOrderItems(id, _user);
        if (OrdersGrid.SelectedItem is OrderSummary order) OrderDatePicker.SelectedDate = order.OrderDate.Date;
    }
    private void OrdersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) { if (!_changingSelection && IsLoaded) LoadItems(); }
    private void Refresh_Click(object sender, RoutedEventArgs e) { try { LoadOrders(); } catch (Exception ex) { ShowError(ex); } }
    private void NewOrder_Click(object sender, RoutedEventArgs e)
    {
        if (!_user.CanManageOrders) return;
        var dlg = new ManagedOrderWindow(_user) { Owner = this };
        if (dlg.ShowDialog() == true) LoadOrders();
    }
    private void AddItem_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOrderId is not int id) { MessageBox.Show("Сначала выберите заказ.", "Заказ не выбран", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        var dlg = new AddOrderItemWindow(_user) { Owner = this };
        if (dlg.ShowDialog() == true && dlg.SelectedSize != null)
        {
            try { Db.AddOrderItem(id, dlg.SelectedSize.ProductSizeId, dlg.Quantity, dlg.UnitPrice, _user); LoadOrders(); SelectOrder(id); }
            catch (Exception ex) { ShowError(ex); }
        }
    }
    private void SelectOrder(int id) { foreach (var item in OrdersGrid.Items) if (item is OrderSummary o && o.OrderId == id) { OrdersGrid.SelectedItem = item; break; } }
    private void DeleteOrder_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOrderId is not int id) return;
        if (MessageBox.Show($"Удалить заказ №{id}? Остатки товаров будут возвращены на склад.", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { Db.DeleteOrder(id, _user); LoadOrders(); } catch (Exception ex) { ShowError(ex); }
    }
    private void RemoveItem_Click(object sender, RoutedEventArgs e)
    {
        if (ItemsGrid.SelectedItem is not OrderItemView item) { MessageBox.Show("Выберите позицию заказа.", "Позиция не выбрана", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        if (MessageBox.Show("Удалить выбранную позицию? Количество вернётся на склад.", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { int id = SelectedOrderId ?? 0; Db.RemoveOrderItem(item.OrderItemId, _user); LoadOrders(); SelectOrder(id); } catch (Exception ex) { ShowError(ex); }
    }
    private void SaveDate_Click(object sender, RoutedEventArgs e)
    {
        if (SelectedOrderId is not int id || OrderDatePicker.SelectedDate is not DateTime date) { MessageBox.Show("Выберите заказ и дату.", "Не указана дата", MessageBoxButton.OK, MessageBoxImage.Warning); return; }
        try { Db.UpdateOrderDate(id, date.Date.Add(DateTime.Now.TimeOfDay), _user); LoadOrders(); SelectOrder(id); MessageBox.Show("Дата заказа изменена.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information); } catch (Exception ex) { ShowError(ex); }
    }
    private static void ShowError(Exception ex) => MessageBox.Show("Операция не выполнена:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
}
