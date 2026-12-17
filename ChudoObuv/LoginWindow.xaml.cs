using ChudoObuv.Data;
using ChudoObuv.Models;
using System.Windows;
namespace ChudoObuv;
public partial class LoginWindow : Window
{
    public LoginWindow() { InitializeComponent(); UiAssets.ApplyWindowIcon(this); LoginTextBox.Focus(); }
    private void Guest_Click(object sender, RoutedEventArgs e)
    {
        var guest = new UserSession { UserId = 0, Login = "guest", FullName = "Гость", RoleName = "Гость" };
        var window = new MainWindow(guest); Application.Current.MainWindow = window; window.Show(); Close();
    }
    private void Login_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(LoginTextBox.Text)) {
            MessageBox.Show("Введите логин.", "Не указан логин", MessageBoxButton.OK, MessageBoxImage.Warning); return;
        }
        try {
            var user = Db.Authenticate(LoginTextBox.Text);
            if (user is null) { MessageBox.Show("Пользователь не найден или отключён. Проверьте логин.", "Ошибка авторизации", MessageBoxButton.OK, MessageBoxImage.Error); return; }
            var window = new MainWindow(user);
            Application.Current.MainWindow = window;
            window.Show();
            Close();
        }
        catch (Exception ex) {
            MessageBox.Show("Не удалось подключиться к базе данных. Проверьте SQL Server, создание БД и строку подключения.\n\n" + ex.Message,
                "Ошибка подключения", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
