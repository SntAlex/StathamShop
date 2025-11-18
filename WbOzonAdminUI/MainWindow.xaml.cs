
using System.IO;
using System.Windows;
using InnerData;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WbOzonAdminUI.Models;

namespace WbOzonAdminUI;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly string _connectionString;
    
    private readonly AppSettings?  _appSettings;
        public MainWindow()
        {
            InitializeComponent();

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)
                .Build();

            _connectionString = config.GetConnectionString("Default") ?? "Data Source=adminpanel.db";
            _appSettings = config.GetSection("AppSettings").Get<AppSettings>()!;
            
            if(_appSettings == null)
                throw new Exception("AppSettings not found in appsettings.json");
            
            EnsureDatabase();
            
            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseSqlite(_connectionString);
            using var db = new AdminDbContext(optionsBuilder.Options);
         
            var cfg = db.AppConfigs.Find(1);
            if (cfg == null || string.IsNullOrEmpty(cfg.PasswordHash) || string.IsNullOrEmpty(cfg.PasswordSalt))
            {
                var create = new Views.CreatePasswordView(_connectionString);
                create.PasswordCreated += OnPasswordCreated;
                HostContent.Content = create;
            }
            else
            {
                var login = new Views.LoginView(_connectionString);
                login.LoginSucceeded += OnLoginSucceeded;
                HostContent.Content = login;
            }
        }

        private void OnPasswordCreated(object? sender, System.EventArgs e)
        {
            OpenAdminWindow();
        }

        private void OnLoginSucceeded(object? sender, System.EventArgs e)
        {
            OpenAdminWindow();
        }

        private void OpenAdminWindow()
        {
            var admin = new Views.AdminWindow(_connectionString, _appSettings.ExcelOutputFolder);
            admin.Show();
            this.Close();
        }

        private void EnsureDatabase()
        {
            // If file exists, try migrations; if not, create DB
            // If migration assembly not present, Migrate may do nothing — fallback to EnsureCreated
            try
            {
                var csParts = _connectionString.Split("Data Source=");
                string path = csParts.Length > 1 ? csParts[1].Trim() : "adminpanel.db";
                bool exists = File.Exists(path);

                var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
                optionsBuilder.UseSqlite(_connectionString);
                using var db = new AdminDbContext(optionsBuilder.Options);
                if (exists)
                {
                    // try apply migrations if any
                    try
                    {
                        db.Database.Migrate();
                    }
                    catch(Exception e)
                    {
                        // if migrations not available, ensure created
                        db.Database.EnsureCreated();
                    }
                }
                else
                {
                    db.Database.EnsureCreated();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка инициализации базы данных: {ex.Message}");
                Application.Current.Shutdown();
            }
        }
}