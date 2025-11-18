using System.Net.NetworkInformation;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using InnerData;
using InnerData.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using WbOzonWorkerUi.Views;

namespace WbOzonWorkerUi;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly string _connectionString;
    private Station? _attachedStation;
    private Shift? _currentShift;
    private CancellationTokenSource? _timerCancellation;

    public MainWindow()
    {
        InitializeComponent();

        // Загрузка connectionString из appsettings.json
        var config = new ConfigurationBuilder()
            .AddJsonFile("appsettings.json")
            .Build();

        _connectionString = config.GetConnectionString("Default")!;

        CheckDatabaseConnection();
    }

    private void CheckDatabaseConnection()
    {
        try
        {
            var options = new DbContextOptionsBuilder<AdminDbContext>()
                .UseSqlite(_connectionString)
                .Options;

            using var db = new AdminDbContext(options);

            if (!db.Database.CanConnect())
            {
                MessageBox.Show("База данных не найдена или недоступна.", "Ошибка", MessageBoxButton.OK,
                    MessageBoxImage.Error);
                Application.Current.Shutdown();
                return;
            }

            LoadAttachedStation();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка подключения к базе данных: {ex.Message}", "Ошибка", MessageBoxButton.OK,
                MessageBoxImage.Error);
            Application.Current.Shutdown();
        }
    }

    private void LoadAttachedStation()
    {
        var options = new DbContextOptionsBuilder<AdminDbContext>()
            .UseSqlite(_connectionString)
            .Options;

        using var db = new AdminDbContext(options);

        var mac = GetMacAddress();
        _attachedStation = db.MachineStationMappings.Include(m => m.Station).FirstOrDefault(m => m.MacAddress == mac)
            ?.Station;

        if (_attachedStation == null)
        {
            // Нет закрепления за станцией
            NotAttachedText.Visibility = Visibility.Visible;
            OpenShiftButton.Visibility = Visibility.Collapsed;
            CloseShiftButton.Visibility = Visibility.Collapsed;
            CreateDeliveryButton.Visibility = Visibility.Collapsed;
        }
        else
        {
            NotAttachedText.Visibility = Visibility.Collapsed;
            CheckCurrentShift();
        }
    }

    private void CheckCurrentShift()
    {
        var options = new DbContextOptionsBuilder<AdminDbContext>()
            .UseSqlite(_connectionString)
            .Options;

        using var db = new AdminDbContext(options);

        _currentShift = db.Shifts
            .Where(s => s.EndTime == null)
            .OrderByDescending(s => s.StartTime)
            .FirstOrDefault();

        if (_currentShift == null)
        {
            // Смена закрыта
            _timerCancellation?.Cancel();
            ShiftTimerText.Text = "";
            OpenShiftButton.Visibility = Visibility.Visible;
            CloseShiftButton.Visibility = Visibility.Collapsed;
            CreateDeliveryButton.Visibility = Visibility.Collapsed;
            AdminButton.Visibility = Visibility.Visible;
        }
        else
        {
            // Смена открыта
            OpenShiftButton.Visibility = Visibility.Collapsed;
            CloseShiftButton.Visibility = Visibility.Visible;
            CreateDeliveryButton.Visibility = Visibility.Visible;
            AdminButton.Visibility = Visibility.Collapsed;
            StartShiftTimer(_currentShift.StartTime);
        }
    }

    private void StartShiftTimer(DateTime startTime)
    {
        _timerCancellation?.Cancel();
        _timerCancellation = new CancellationTokenSource();

        var token = _timerCancellation.Token;

        Task.Run(async () =>
        {
            while (!token.IsCancellationRequested)
            {
                var elapsed = DateTime.Now - startTime;
                var timerStr = $"{elapsed:hh\\:mm\\:ss}";
                Dispatcher.Invoke(() => ShiftTimerText.Text = timerStr);
                await Task.Delay(1000, token);
            }
        }, token);
    }

    private string GetMacAddress()
    {
        var nic = NetworkInterface.GetAllNetworkInterfaces()
            .FirstOrDefault(n =>
                n.OperationalStatus == OperationalStatus.Up && n.NetworkInterfaceType != NetworkInterfaceType.Loopback);

        return nic?.GetPhysicalAddress().ToString() ?? "UNKNOWN";
    }

    private void AdminButton_Click(object sender, RoutedEventArgs e)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
        optionsBuilder.UseSqlite(_connectionString);
        using var db = new AdminDbContext(optionsBuilder.Options);

        var config = db.AppConfigs.FirstOrDefault();

        if (config == null)
            throw new Exception("Не найдена конфигурация приложения");

        var pwdWindow = new PasswordPromptWindow(config.PasswordHash, config.PasswordSalt);
        if (pwdWindow.ShowDialog() == true && pwdWindow.IsAuthenticated)
        {
            var stations = db.Stations.ToList();
            var stationSelect = new StationSelectionWindow(stations);
            if (stationSelect.ShowDialog() == true)
            {
                // Сохраняем закрепление за станцией в базу
                SaveAttachedStation(stationSelect.SelectedStation.Id);
                LoadAttachedStation();
            }
        }
    }

    private void SaveAttachedStation(int stationId)
    {
        var mac = GetMacAddress();
        var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
        optionsBuilder.UseSqlite(_connectionString);
        using var db = new AdminDbContext(optionsBuilder.Options);

        var existing = db.MachineStationMappings.FirstOrDefault(m => m.MacAddress == mac);
        if (existing == null)
        {
            db.MachineStationMappings.Add(new MachineStationMapping { MacAddress = mac, StationId = stationId });
        }
        else
        {
            existing.StationId = stationId;
            db.MachineStationMappings.Update(existing);
        }

        db.SaveChanges();
    }

    private void OpenShiftButton_Click(object sender, RoutedEventArgs e)
    {
        if (_attachedStation == null)
        {
            MessageBox.Show("Не выбрана станция для смены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        var res = MessageBox.Show("Открыть смену?", "Подтверждение", MessageBoxButton.YesNo);
        if (res == MessageBoxResult.Yes)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseSqlite(_connectionString);
            using var db = new AdminDbContext(optionsBuilder.Options);
            var shift = new Shift
                { Name = $"Смена: {_attachedStation?.Name} {DateTime.Now}", StartTime = DateTime.Now };
            db.Shifts.Add(shift);
            db.SaveChanges();
            CheckCurrentShift();
        }
    }

    private void CloseShiftButton_Click(object sender, RoutedEventArgs e)
    {
        var res = MessageBox.Show("Закончить смену?", "Подтверждение", MessageBoxButton.YesNo);
        if (res == MessageBoxResult.Yes)
        {
            if (_currentShift == null) return;

            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseSqlite(_connectionString);
            using var db = new AdminDbContext(optionsBuilder.Options);

            var shift = db.Shifts.FirstOrDefault(s => s.Id == _currentShift.Id);
            if (shift != null)
            {
                shift.EndTime = DateTime.Now;
                db.SaveChanges();
            }

            CheckCurrentShift();
        }
    }

    private void CreateDeliveryButton_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Создать поставку — сюда вставляйте вашу логику.");
    }
}