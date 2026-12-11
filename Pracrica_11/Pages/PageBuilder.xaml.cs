using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// Логика взаимодействия для PageBuilder.xaml
    /// </summary>
    public partial class PageBuilder : Page
    {
        public PageBuilder()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            SelectedList.ItemsSource = null;
            SelectedList.ItemsSource = App.CurrentAssembly;

            decimal total = App.CurrentAssembly.Sum(p => p.price);
            TbTotalPrice.Text = total.ToString("C");

            CheckCompatibility();
        }

        private void CheckCompatibility()
        {
            TbErrors.Text = "";
            using (var db = new Practica_11Entities())
            {
                var cpu = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 1); 
                var gpu = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 2); 
                var ram = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 3); 
                var mobo = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 4); 
                var casePart = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 5); 
                var psu = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 6); 
                var cooler = App.CurrentAssembly.FirstOrDefault(p => p.parttypeid == 7); 

                // Сокет процессора и материнской платы
                if (cpu != null && mobo != null)
                {
                    var cpuDb = db.cpu_.Find(cpu.id);
                    var moboDb = db.motherboard_.Find(mobo.id);
                    if (cpuDb.socketid != moboDb.socketid)
                        TbErrors.Text += "Сокет процессора не совпадает с материнской платой!\n";
                }

                // Кулер и сокет
                if (cooler != null && cpu != null)
                {
                    var cpuDb = db.cpu_.Find(cpu.id);
                    bool compatible = db.socketprocessorcooler_.Any(s => s.processorcoolerid == cooler.id && s.socketid == cpuDb.socketid);
                    if (!compatible) TbErrors.Text += "Кулер не поддерживает сокет процессора!\n";
                }

                // Память и материнская плата
                if (ram != null && mobo != null)
                {
                    var ramDb = db.ram_.Find(ram.id);
                    var moboDb = db.motherboard_.Find(mobo.id);
                    if (ramDb.memorytypeid != moboDb.memorytypeid)
                        TbErrors.Text += "Тип памяти не совпадает с материнской платой!\n";
                }

                // Форм-фактор материнской платы и корпуса
                if (mobo != null && casePart != null)
                {
                    var moboDb = db.motherboard_.Find(mobo.id);
                    bool compatible = db.boardformfactorcase_.Any(b => b.caseid == casePart.id && b.formfactorid == moboDb.formfactorid);
                    if (!compatible) TbErrors.Text += "Материнская плата не подходит к корпусу!\n";
                }

                // Мощность БП
                if (gpu != null && psu != null)
                {
                    var gpuDb = db.gpu_.Find(gpu.id);
                    var psuDb = db.powersupply_.Find(psu.id);
                    if (gpuDb.recommendpower > psuDb.power)
                        TbErrors.Text += "Мощности БП не хватает для видеокарты!\n";
                }
            }

            if (string.IsNullOrEmpty(TbErrors.Text))
                TbErrors.Text = "Все компоненты совместимы!";
        }

        private void SaveAssembly_OnClick(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TbAssemblyName.Text) || App.CurrentAssembly.Count == 0)
            {
                MessageBox.Show("Заполните название и добавьте детали!");
                return;
            }

            using (var db = new Practica_11Entities())
            {
                var assembly = new assembly_
                {
                    name = TbAssemblyName.Text,
                    author = TbAuthor.Text
                };
                db.assembly_.Add(assembly);
                db.SaveChanges(); 

                foreach (var part in App.CurrentAssembly)
                {
                    db.partassembly_.Add(new partassembly_
                    {
                        assemblyid = assembly.id,
                        partid = part.id
                    });
                }
                db.SaveChanges();
            }

            MessageBox.Show("Сборка сохранена!");
        }

        private void ClearAssembly_OnClick(object sender, RoutedEventArgs e)
        {
            App.CurrentAssembly.Clear();
            LoadData();
        }
    }
}
