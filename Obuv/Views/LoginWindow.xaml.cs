using System.Windows;
using Obuv.Data;
using Obuv.Services;

namespace Obuv.Views;

/// <summary>Окно входа — первое окно приложения.</summary>
public partial class LoginWindow : Window
{
    /// <summary>
    /// Создаёт окно и подготавливает его к работе.
    /// </summary>
    public LoginWindow()
    {
        InitializeComponent();
        Session.CurrentUser = null;
        LoginTextBox.Focus();
    }

    
    private void LoginButtonClick(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = PasswordBox.Password;

        if (login.Length == 0 || password.Length == 0)
        {
            Dialogs.Warning("Введите логин и пароль. Если учётной записи нет, воспользуйтесь кнопкой «Войти как гость».",
                "Не заполнены данные для входа");
            return;
        }

        try
        {
            var user = Database.GetUser(login, password);
            if (user == null)
            {
                Dialogs.Error("Неверный логин или пароль. Проверьте раскладку клавиатуры и регистр символов "
                    + "и повторите ввод.", "Ошибка входа");
                PasswordBox.Clear();
                PasswordBox.Focus();
                return;
            }

            DebugLog.Info($"Вход выполнен: {user.FullName} ({user.RoleName})");
            Session.CurrentUser = user;
            OpenProductList();
        }
        catch (Exception exception)
        {
            Dialogs.DatabaseError(exception);
        }
    }

    
    private void GuestButtonClick(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        OpenProductList();
    }

    /// <summary>
    /// Открывает окно списка товаров и закрывает окно входа.
    /// </summary>
    private void OpenProductList()
    {
        var productList = new ProductListWindow();
        Application.Current.MainWindow = productList;
        productList.Show();
        Close();
    }
}
