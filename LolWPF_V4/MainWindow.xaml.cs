using LolCLI_V4;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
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

namespace LolWPF_V4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ObservableCollection<Hos> hosokOC;
        ObservableCollection<Hos> eredeti;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Program.Beolvas();
            hosokOC = new ObservableCollection<Hos>(Program.hosokList);
            eredeti = new ObservableCollection<Hos>(Program.hosokList);
            dgrHosok.ItemsSource = hosokOC;
            MessageBox.Show($"Beolvasva {hosokOC.Count} hős.");
        }

        private void cmbValasztas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbValasztas.SelectedItem is ComboBoxItem item &&
                item.Content is string propertyName)
            {
                var view = CollectionViewSource.GetDefaultView(dgrHosok.ItemsSource);
                view.SortDescriptions.Clear();
                view.SortDescriptions.Add(new SortDescription(propertyName, ListSortDirection.Ascending));
            }
        }

        private void btnBetoltes_Click(object sender, RoutedEventArgs e)
        {
            dgrHosok.ItemsSource = null;
            dgrHosok.ItemsSource = eredeti;
            dgrHosok.Items.Refresh();
            MessageBox.Show("Eredeti lista visszaállítva.");
        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var rendezesiMezo = (cmbValasztas.SelectedItem as ComboBoxItem)?.Content?.ToString();
                var fajlNev = string.IsNullOrWhiteSpace(rendezesiMezo)
                    ? "eredeti.txt"
                    : $"rendezett_{rendezesiMezo}.txt";

                var view = CollectionViewSource.GetDefaultView(dgrHosok.ItemsSource);
                var mentendoHosok = view.Cast<Hos>();

                using (StreamWriter sw = new(fajlNev))
                {
                    foreach (var hos in mentendoHosok)
                    {
                        sw.WriteLine($"{hos.Name};{hos.Title};{hos.Category};{hos.Tag};{hos.HP};{hos.AttackDamage};{hos.AttackDamagePerLevel}");
                    }
                    MessageBox.Show($"Sikeresen mentve: {fajlNev}");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a mentés során: {ex.Message}");
            }
        }
    }
}