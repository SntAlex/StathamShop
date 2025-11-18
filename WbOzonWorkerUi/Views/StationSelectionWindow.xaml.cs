using System.Windows;
using InnerData.Entity;

namespace WbOzonWorkerUi.Views;

public partial class StationSelectionWindow : Window
{
    public Station? SelectedStation { get; private set; }

    public StationSelectionWindow(List<Station> stations)
    {
        InitializeComponent();
        StationsListBox.ItemsSource = stations;
    }

    private void Select_Click(object sender, RoutedEventArgs e)
    {
        if (StationsListBox.SelectedItem is Station station)
        {
            SelectedStation = station;
            DialogResult = true;
            Close();
        }
        else
        {
            MessageBox.Show("Выберите станцию.");
        }
    }
}