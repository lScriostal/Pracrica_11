using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Pracrica_11.Pages
{
    /// <summary>
    /// Логика взаимодействия для PageCatalog.xaml
    /// </summary>
    public partial class PageCatalog : Page
    {
        public PageCatalog()
        {
            InitializeComponent();
            LoadFilters();
            LoadParts();
        }

        private void LoadFilters()
        {
            using (var db = new Practica_11Entities())
            {
                foreach (var type in db.parttype_.ToList())
                    CbType.Items.Add(new ComboBoxItem { Content = type.name, Tag = type.id });

                foreach (var man in db.manufacturer_.ToList())
                    CbManufacturer.Items.Add(new ComboBoxItem { Content = man.name, Tag = man.id });
            }
        }

        private void LoadParts()
        {
            if (PartsList == null) return; 

            using (var db = new Practica_11Entities())
            {
                var query = db.basepart_.Include("manufacturer_").AsQueryable();

                if (!string.IsNullOrWhiteSpace(TbSearch.Text))
                    query = query.Where(p => p.name.Contains(TbSearch.Text));

                if (CbType.SelectedItem is ComboBoxItem typeItem && typeItem.Tag != null)
                    query = query.Where(p => p.parttypeid == (int)typeItem.Tag);

                if (CbManufacturer.SelectedItem is ComboBoxItem manItem && manItem.Tag != null)
                    query = query.Where(p => p.manufacturerid == (int)manItem.Tag);

                PartsList.ItemsSource = query.ToList();
            }
        }

        private void TbSearch_TextChanged(object sender, TextChangedEventArgs e) => LoadParts();

        private void CbType_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadParts();
        }

        private void CbManufacturer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (IsLoaded) LoadParts();
        }

        private void AddToAssembly_OnClick(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var part = btn?.Tag as basepart_;

            if (part == null) return;

            if (App.CurrentAssembly.Any(p => p.parttypeid == part.parttypeid))
            {
                MessageBox.Show("Деталь этого типа уже добавлена в сборку!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            App.CurrentAssembly.Add(part);
            MessageBox.Show($"{part.name} добавлен в сборку!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
