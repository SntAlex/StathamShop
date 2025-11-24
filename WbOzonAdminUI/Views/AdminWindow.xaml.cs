using System.IO;
using System.Windows;
using InnerData;
using InnerData.Entity;
using MarketplaceData;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using WbOzonAdminUI.Helpers;

namespace WbOzonAdminUI.Views;

public partial class AdminWindow : Window
{
  private readonly string _connectionString;
  private readonly string? _excelPath;

        // local caches to allow collecting changes and then saving
        private List<Category> _categories = new();
        private List<Station> _stations = new();
        private AppConfig _config = new();

        public AdminWindow(string connectionString, string excelPath)
        {
            InitializeComponent();
            FromDatePicker.SelectedDate = DateTime.Today;
            FromTimeBox.Text = "00:00";

            ToDatePicker.SelectedDate = DateTime.Today;
            ToTimeBox.Text = "23:59";
            
            _connectionString = connectionString;
            _excelPath = excelPath;
            LoadFromDb();
        }

        private void LoadFromDb()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseSqlite(_connectionString);
            using var db = new AdminDbContext(optionsBuilder.Options);
            _config = db.AppConfigs.AsNoTracking().FirstOrDefault(a => a.Id == 1) ?? new AppConfig { Id = 1 };
            _categories = db.Categories.AsNoTracking().ToList();
            _stations = db.Stations
                          .Include(s => s.StationCategories)
                          .ThenInclude(sc => sc.Category)
                          .AsNoTracking()
                          .ToList();

            // populate UI
            WbTokenBox.Text = _config.WildberriesToken ?? "";
            OzonTokenBox.Text = _config.OzonToken ?? "";
            CategoriesList.ItemsSource = _categories;
            StationsList.ItemsSource = _stations;
        }

        private async void CheckWb_Click(object sender, RoutedEventArgs e)
        {
            var wildberriesRepository = new WildberriesRepository();
            var token = WbTokenBox.Text;
            var isValid = await wildberriesRepository.IsTokenValid(token);
     
            MessageBox.Show(isValid ? "Токен Wildberries действителен." : "Токен Wildberries недействителен.");
        }

        private async void CheckOzon_Click(object sender, RoutedEventArgs e)
        {
            var ozonRepository = new OzonRepository();
            var token = OzonTokenBox.Text;
            var isValid = await ozonRepository.IsTokenValid(token);
            
            MessageBox.Show(isValid ? "Токен Ozon действителен." : "Токен Ozon недействителен.");
        }

        private void SaveTokens_Click(object sender, RoutedEventArgs e)
        {
            _config.WildberriesToken = WbTokenBox.Text;
            _config.OzonToken = OzonTokenBox.Text;
            MessageBox.Show("Токены изменены локально. Нажмите 'Сохранить изменения' чтобы записать в БД.");
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            var p1 = NewPwdBox.Password;
            var p2 = NewPwdConfirmBox.Password;
            if (string.IsNullOrEmpty(p1))
            {
                MessageBox.Show("Пароль не может быть пустым.");
                return;
            }
            if (p1 != p2)
            {
                MessageBox.Show("Пароли не совпадают.");
                return;
            }

            var (hash, salt) = PasswordHelper.HashPassword(p1);
            _config.PasswordHash = hash;
            _config.PasswordSalt = salt;
            MessageBox.Show("Пароль изменён локально. Нажмите 'Сохранить изменения' чтобы записать в БД.");
        }

        // Category operations (local)
        private void AddCategory_Click(object sender, RoutedEventArgs e)
        {
            var win = new CategoryEditorWindow();
            if (win.ShowDialog() == true)
            {
                var cat = win.Result!;
                // mark temporary Id = 0 (EF will assign on save)
                _categories.Add(cat);
                RefreshLists();
            }
        }

        private void EditCategory_Click(object sender, RoutedEventArgs e)
        {
            var sel = (Category?)CategoriesList.SelectedItem;
            if (sel == null) { MessageBox.Show("Выберите категорию."); return; }

            // clone to edit
            var cloned = new Category { Id = sel.Id, Name = sel.Name, Filters = new List<string>(sel.Filters) };
            var win = new CategoryEditorWindow(cloned);
            if (win.ShowDialog() == true)
            {
                var updated = win.Result!;
                // replace in local list
                var idx = _categories.FindIndex(c => c.Id == sel.Id);
                if (idx >= 0) _categories[idx] = updated;
                RefreshLists();
            }
        }

        private void DeleteCategory_Click(object sender, RoutedEventArgs e)
        {
            var sel = (Category?)CategoriesList.SelectedItem;
            if (sel == null) { MessageBox.Show("Выберите категорию."); return; }
            if (MessageBox.Show("Удалить категорию?", "", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            // remove locally and detach from stations
            _categories.RemoveAll(c => c.Id == sel.Id);
            foreach (var s in _stations)
            {
                s.StationCategories.RemoveAll(sc => sc.CategoryId == sel.Id);
            }
            RefreshLists();
        }

        // Station operations (local)
        private void AddStation_Click(object sender, RoutedEventArgs e)
        {
            var win = new StationEditorWindow(_categories);
            if (win.ShowDialog() == true)
            {
                var st = win.Result!;
                _stations.Add(st);
                RefreshLists();
            }
        }

        private void EditStation_Click(object sender, RoutedEventArgs e)
        {
            var sel = (Station?)StationsList.SelectedItem;
            if (sel == null) { MessageBox.Show("Выберите станцию."); return; }
            // clone including categories
            var clone = new Station
            {
                Id = sel.Id,
                Name = sel.Name,
                UseOzon = sel.UseOzon,
                UseWildberries = sel.UseWildberries,
                StationCategories = sel.StationCategories.Select(sc => new StationCategory { CategoryId = sc.CategoryId }).ToList()
            };
            var win = new StationEditorWindow(_categories, clone);
            if (win.ShowDialog() == true)
            {
                var updated = win.Result!;
                var idx = _stations.FindIndex(s => s.Id == sel.Id);
                if (idx >= 0) _stations[idx] = updated;
                RefreshLists();
            }
        }

        private void DeleteStation_Click(object sender, RoutedEventArgs e)
        {
            var sel = (Station?)StationsList.SelectedItem;
            if (sel == null) { MessageBox.Show("Выберите станцию."); return; }
            if (MessageBox.Show("Удалить станцию?", "", MessageBoxButton.YesNo) != MessageBoxResult.Yes) return;

            _stations.RemoveAll(s => s.Id == sel.Id);
            RefreshLists();
        }

        private void RefreshLists()
        {
            CategoriesList.ItemsSource = null;
            CategoriesList.ItemsSource = _categories;

            StationsList.ItemsSource = null;
            StationsList.ItemsSource = _stations;
        }

        private void GenerateExcel(string filePath, List<Shift> shifts)
        {
            ExcelPackage.License.SetNonCommercialPersonal("Alex Golikov");

            using var package = new ExcelPackage();

            foreach (var shift in shifts)
            {
                var ws = package.Workbook.Worksheets.Add(
                    string.IsNullOrWhiteSpace(shift.Name) ? $"Shift_{shift.Id}" : shift.Name);

                ws.Cells["A1"].Value = "ID";
                ws.Cells["B1"].Value = shift.Id;

                ws.Cells["A2"].Value = "Название";
                ws.Cells["B2"].Value = shift.Name;

                ws.Cells["A3"].Value = "Начало";
                ws.Cells["B3"].Value = shift.StartTime.ToString("yyyy-MM-dd HH:mm:ss");

                ws.Cells["A4"].Value = "Окончание";
                ws.Cells["B4"].Value = shift.EndTime?.ToString("yyyy-MM-dd HH:mm:ss") ?? "Открыта";

                ws.Cells["A1:B4"].AutoFitColumns();
            }

            package.SaveAs(new FileInfo(filePath));
        }
        
        private async void GenerateExcelShifts_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_excelPath == null)
                {
                    MessageBox.Show("Путь к Excel не указан.");
                    return;
                }

                if (FromDatePicker.SelectedDate == null || ToDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Выберите диапазон дат.");
                    return;
                }

                if (!TimeSpan.TryParse(FromTimeBox.Text, out var fromTime) ||
                    !TimeSpan.TryParse(ToTimeBox.Text, out var toTime))
                {
                    MessageBox.Show("Неверный формат времени. Используйте HH:mm.");
                    return;
                }

                var from = FromDatePicker.SelectedDate.Value.Date + fromTime;
                var to = ToDatePicker.SelectedDate.Value.Date + toTime;

                var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
                optionsBuilder.UseSqlite(_connectionString);
                await using var db = new AdminDbContext(optionsBuilder.Options);

                var shifts = await db.Shifts
                    .Where(s => s.StartTime >= from && s.StartTime <= to)
                    .OrderBy(s => s.StartTime)
                    .ToListAsync();

                if (shifts.Count == 0)
                {
                    MessageBox.Show("Нет смен за выбранный период.");
                    return;
                }

                string outputFolder = _excelPath; // читаем из appsettings.json

                string fileName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss") + ".xlsx";
                string fullPath = Path.Combine(outputFolder, fileName);

                // ❗ Формирование файла — в фоновом потоке
                await Task.Run(() => GenerateExcel(fullPath, shifts));

                MessageBox.Show($"Excel сформирован:\n{fullPath}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        
        // Save all changes to DB
        private void SaveAll_Click(object sender, RoutedEventArgs e)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AdminDbContext>();
            optionsBuilder.UseSqlite(_connectionString);
            using var db = new AdminDbContext(optionsBuilder.Options);

            // Save/merge categories
            foreach (var c in _categories)
            {
                if (c.Id == 0)
                {
                    db.Categories.Add(c);
                }
                else
                {
                    db.Categories.Update(c);
                }
            }

            // Remove categories that were deleted locally
            var dbCategoryIds = _categories.Select(x => x.Id).Where(id => id != 0).ToList();
            var toDeleteCats = db.Categories.Where(c => !dbCategoryIds.Contains(c.Id)).ToList();
            if (toDeleteCats.Any())
            {
                db.Categories.RemoveRange(toDeleteCats);
            }

            // Save/merge stations
            // For stations, manage StationCategories join table
            // First persist stations to get Ids for new ones
            foreach (var s in _stations)
            {
                if (s.Id == 0)
                {
                    db.Stations.Add(s);
                }
                else
                {
                    var existing = db.Stations.Include(st => st.StationCategories).FirstOrDefault(st => st.Id == s.Id);
                    if (existing != null)
                    {
                        existing.Name = s.Name;
                        existing.UseOzon = s.UseOzon;
                        existing.UseWildberries = s.UseWildberries;
                        // We'll update categories after SaveChanges to ensure category ids exist
                    }
                }
            }

            db.SaveChanges();

            // Now ensure join table consistent
            // Reload stations from DB and sync StationCategories
            var dbStations = db.Stations.Include(st => st.StationCategories).ToList();
            foreach (var sLocal in _stations)
            {
                // find by name+id
                Station dbStation;
                if (sLocal.Id == 0)
                {
                    dbStation = db.Stations.FirstOrDefault(st => st.Name == sLocal.Name) ?? throw new Exception("Ошибка определения станции");
                }
                else
                {
                    dbStation = dbStations.First(st => st.Id == sLocal.Id);
                }

                // Ensure at least one shop attached
                if (!sLocal.UseOzon && !sLocal.UseWildberries)
                {
                    MessageBox.Show($"Станция '{sLocal.Name}' должна иметь прикреплённый хотя бы один магазин (Ozon или Wildberries). Сохранение отменено.");
                    return;
                }

                // compute desired category ids (some categories might be new and have Id assigned now)
                var desiredCatIds = new List<int>();
                foreach (var sc in sLocal.StationCategories)
                {
                    // find category by Id or by Name
                    int catId = sc.CategoryId;
                    if (catId == 0)
                    {
                        // try find by name in local categories
                        var cat = _categories.FirstOrDefault(c => c.Name == sc.Category?.Name);
                        if (cat != null) catId = cat.Id;
                    }
                    if (catId != 0) desiredCatIds.Add(catId);
                }

                // remove old relations not in desired
                var toRemove = dbStation.StationCategories.Where(sc => !desiredCatIds.Contains(sc.CategoryId)).ToList();
                db.StationCategories.RemoveRange(toRemove);

                // add missing relations
                foreach (var cid in desiredCatIds.Except(dbStation.StationCategories.Select(sc => sc.CategoryId)))
                {
                    db.StationCategories.Add(new StationCategory { StationId = dbStation.Id, CategoryId = cid });
                }

                // update shop flags
                dbStation.UseOzon = sLocal.UseOzon;
                dbStation.UseWildberries = sLocal.UseWildberries;
            }

            // Remove stations deleted locally
            var dbStationIds = _stations.Select(s => s.Id).Where(id => id != 0).ToList();
            var toDeleteStations = db.Stations.Where(s => !dbStationIds.Contains(s.Id)).ToList();
            if (toDeleteStations.Any())
            {
                db.Stations.RemoveRange(toDeleteStations);
            }

            // Save config (tokens/password)
            var cfg = db.AppConfigs.FirstOrDefault(a => a.Id == 1);
            if (cfg == null)
            {
                db.AppConfigs.Add(_config);
            }
            else
            {
                cfg.WildberriesToken = _config.WildberriesToken;
                cfg.OzonToken = _config.OzonToken;
                cfg.PasswordHash = _config.PasswordHash;
                cfg.PasswordSalt = _config.PasswordSalt;
                db.AppConfigs.Update(cfg);
            }

            db.SaveChanges();
            MessageBox.Show("Изменения сохранены.");
            // reload local caches
            LoadFromDb();
            RefreshLists();
        }

        private void MakeSupply_Click(object sender, RoutedEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void ApplyMinMetric_Click(object sender, RoutedEventArgs e)
        {
            throw new NotImplementedException();
        }
}