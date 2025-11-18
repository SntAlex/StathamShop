using System.Windows;
using System.Windows.Controls;
using InnerData;
using Microsoft.EntityFrameworkCore;
using WbOzonAdminUI.Helpers;

namespace WbOzonAdminUI.Views;

public partial class LoginView : UserControl
{
    private readonly string _connectionString;
    public event EventHandler? LoginSucceeded;

    public LoginView(string connectionString)
    {
        InitializeComponent();
        _connectionString = connectionString;
    }

    private void Login_Click(object sender, RoutedEventArgs e)
    {
        var pass = PwdBox.Password;
        var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
        optionsBuilder.UseSqlite(_connectionString);
        using var db = new AdminDbContext(optionsBuilder.Options);
        var cfg = db.AppConfigs.Find(1);
        if (cfg == null || string.IsNullOrEmpty(cfg.PasswordHash) || string.IsNullOrEmpty(cfg.PasswordSalt))
        {
            MessageBox.Show("Администратор не настроен.");
            return;
        }

        bool ok = PasswordHelper.VerifyPassword(pass, cfg.PasswordHash, cfg.PasswordSalt);
        if (!ok)
        {
            MessageBox.Show("Пароль не правильный.");
            return;
        }

        LoginSucceeded?.Invoke(this, EventArgs.Empty);
    }
}