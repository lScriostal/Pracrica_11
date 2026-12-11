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
    /// Логика взаимодействия для PageSaved.xaml
    /// </summary>
    public partial class PageSaved : Page
    {
        public PageSaved()
        {
            InitializeComponent();
            LoadSavedAssemblies();
        }

        private void LoadSavedAssemblies()
        {
            using (var db = new Practica_11Entities())
            {
                var assemblies = db.assembly_
                    .Include("partassembly_.basepart_")
                    .ToList();

                SavedList.ItemsSource = assemblies;
            }
        }
    }
}
