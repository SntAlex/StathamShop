using System.Windows;
using WbOzonAdminUI.Entity;

namespace WbOzonAdminUI.Views;

public partial class StationEditorWindow : Window
{
  private readonly List<Category> _allCategories;
        public Station? Result { get; private set; }

        public StationEditorWindow(List<Category> allCategories, Station? existing = null)
        {
            InitializeComponent();
            _allCategories = allCategories;
            AvailableCats.ItemsSource = _allCategories;

            if (existing != null)
            {
                NameBox.Text = existing.Name;
                OzonCheck.IsChecked = existing.UseOzon;
                WbCheck.IsChecked = existing.UseWildberries;
                // attached categories
                var attached = existing.StationCategories.Select(sc => _allCategories.FirstOrDefault(c => c.Id == sc.CategoryId)!)
                                                        .Where(x => x != null).ToList();
                AttachedCats.ItemsSource = attached;
                Result = existing;
            }
            else
            {
                AttachedCats.ItemsSource = new List<Category>();
                Result = new Station();
            }
        }

        private void Attach_Click(object sender, RoutedEventArgs e)
        {
            var sel = (Category?)AvailableCats.SelectedItem;
            if (sel == null) return;
            var attached = ((List<Category>)AttachedCats.ItemsSource).ToList();
            if (attached.Any(c => c.Id == sel.Id)) return;
            attached.Add(sel);
            AttachedCats.ItemsSource = attached;
        }

        private void Detach_Click(object sender, RoutedEventArgs e)
        {
            var sel = (Category?)AttachedCats.SelectedItem;
            if (sel == null) return;
            var attached = ((List<Category>)AttachedCats.ItemsSource).ToList();
            attached.RemoveAll(c => c.Id == sel.Id);
            AttachedCats.ItemsSource = attached;
        }

        private void Ok_Click(object sender, RoutedEventArgs e)
        {
            var name = NameBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Name обязателен.");
                return;
            }
            var useOzon = OzonCheck.IsChecked == true;
            var useWb = WbCheck.IsChecked == true;
            if (!useOzon && !useWb)
            {
                MessageBox.Show("Нужно выбрать хотя бы один магазин (Ozon или Wildberries).");
                return;
            }

            var attached = ((List<Category>)AttachedCats.ItemsSource).ToList();

            // prepare Station result
            if (Result == null) Result = new Station();
            Result.Name = name;
            Result.UseOzon = useOzon;
            Result.UseWildberries = useWb;
            Result.StationCategories = attached.Select(c => new StationCategory { CategoryId = c.Id, Category = c }).ToList();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
}