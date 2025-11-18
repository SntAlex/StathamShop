using System.Windows;
using WbOzonAdminUI.Entity;

namespace WbOzonAdminUI.Views;

public partial class CategoryEditorWindow : Window
{
    public Category? Result { get; private set; }

    public CategoryEditorWindow(Category? existing = null)
    {
        InitializeComponent();

        if (existing != null)
        {
            NameBox.Text = existing.Name;
            FiltersBox.Text = string.Join("\n", existing.Filters);
            Result = new Category { Id = existing.Id, Name = existing.Name, Filters = existing.Filters.ToList() };
        }
    }

    private void Ok_Click(object sender, RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show("Name обязателен.");
            return;
        }
        var filters = FiltersBox.Text
            .Split(new[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .ToList();

        if (Result == null) Result = new Category();
        Result.Name = name;
        Result.Filters = filters;
        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}