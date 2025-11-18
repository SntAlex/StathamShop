using System.Windows;
using WbOzonAdminUI.Helpers;

namespace WbOzonWorkerUi.Views;

public partial class PasswordPromptWindow : Window
{
    private readonly string _passwordHash;
    private readonly string _passwordSalt;

    public bool IsAuthenticated { get; private set; } = false;

    public PasswordPromptWindow(string passwordHash, string passwordSalt)
    {
        InitializeComponent();
        _passwordHash = passwordHash;
        _passwordSalt = passwordSalt;
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        var enteredPwd = PasswordBox.Password;

        if (string.IsNullOrEmpty(enteredPwd))
        {
            MessageBox.Show("Введите пароль.");
            return;
        }

        if (PasswordHelper.VerifyPassword(enteredPwd, _passwordHash, _passwordSalt))
        {
            IsAuthenticated = true;
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show("Неправильный пароль.");
            PasswordBox.Clear();
        }
    }
}