using ChudoObuv.Data;
using System.Windows;
namespace ChudoObuv;
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        try { Db.Initialize(); }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось подключиться к SQL Server или создать базу данных.\n\n" + ex.Message, "Ошибка базы данных", MessageBoxButton.OK, MessageBoxImage.Error);
            Shutdown();
        }
    }
}
