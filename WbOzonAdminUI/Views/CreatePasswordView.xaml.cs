using System.Windows;
using System.Windows.Controls;
using InnerData;
using InnerData.Entity;
using Microsoft.EntityFrameworkCore;
using WbOzonAdminUI.Helpers;

namespace WbOzonAdminUI.Views;

public partial class CreatePasswordView : UserControl
{
    private readonly string _connectionString;
    public event EventHandler? PasswordCreated;

    public CreatePasswordView(string connectionString)
    {
        InitializeComponent();
        _connectionString = connectionString;
    }

    private void Create_Click(object sender, RoutedEventArgs e)
    {
        var pass = PwdBox.Password;
        var pass2 = PwdConfirmBox.Password;
        if (string.IsNullOrEmpty(pass))
        {
            MessageBox.Show("Пароль не может быть пустым.");
            return;
        }
        if (pass != pass2)
        {
            MessageBox.Show("Пароли не совпадают.");
            return;
        }

        var (hash, salt) = PasswordHelper.HashPassword(pass);

        var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
        optionsBuilder.UseSqlite(_connectionString);
        using var db = new AdminDbContext(optionsBuilder.Options);
        var cfg = db.AppConfigs.Find(1);
        if (cfg == null)
        {
            cfg = new AppConfig { Id = 1, PasswordHash = hash, PasswordSalt = salt };
            db.AppConfigs.Add(cfg);
        }
        else
        {
            cfg.PasswordHash = hash;
            cfg.PasswordSalt = salt;
            db.AppConfigs.Update(cfg);
        }
        db.SaveChanges();

        PasswordCreated?.Invoke(this, EventArgs.Empty);
    }
}