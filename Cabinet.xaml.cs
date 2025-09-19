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
    /// Логика взаимодействия для Cabinet.xaml
    /// </summary>
    public partial class Cabinet : Page
    {

        public Cabinet(string login, string email, int counterC, int counterOrders)
        {
            InitializeComponent();
            loginText.Text = login;
            emailText.Text = email;
            int cartCounter = counterC;
            counterCart.Text += cartCounter;
            int countOrders = counterOrders;
            zapisCounter.Text += counterOrders;
            
        }
    }
}
