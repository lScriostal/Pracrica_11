using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Pracrica_11
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static List<basepart_> CurrentAssembly = new List<basepart_>();
        public static List<basepart_> AllParts = new List<basepart_>();
    }
}
