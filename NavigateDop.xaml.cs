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

namespace FirstApp
{
    /// <summary>
    /// Логика взаимодействия для NavigateDop.xaml
    /// </summary>
    public partial class NavigateDop : Page
    {
        ApplicationContext db;

        int user_id;

        public static int counterZapis;

        private GeneralWindow _generalWindow;

        public NavigateDop(int id, GeneralWindow generalWindow)
        {

            InitializeComponent();
            db = new ApplicationContext();
            user_id = id;
            _generalWindow = generalWindow;
        }

        public void OtkrButton_Click(object sender, RoutedEventArgs e)
        {
            _generalWindow.MainFrame.Navigate(new Men(user_id));
        }

        public void SladButton_Click(Object sender, RoutedEventArgs e) 
        {
            _generalWindow.MainFrame.Navigate(new Women(user_id));
        }
    }
}
