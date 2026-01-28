using BooksSochnevNovikov.model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace BooksSochnevNovikov
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static BooksSochnevNovikovEntities context = new BooksSochnevNovikovEntities();
    }
}
