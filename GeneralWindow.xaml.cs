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
using System.Windows.Shapes;

namespace FirstApp
{
    /// <summary>
    /// Логика взаимодействия для GeneralWindow.xaml
    /// </summary>
    public partial class GeneralWindow : Window
    {
        User user = new User();

        List<Cart> cartList = new List<Cart>();
        List<Service> serviceList = new List<Service>();

        public GeneralWindow(int id, string login, string email)
        {
            InitializeComponent();
            MainFrame.Navigate(new MainPage());
            user.id = id;
            user.Login = login;
            user.Email = email;
        }

        private void ExitButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void Window_Move(object sender, MouseButtonEventArgs e)
        {
            if(e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void Main_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MainPage());
        }

        private void DopButton_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new NavigateDop(user.id, this));
        }

        private void MyOrdersButton_Click(Object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MyOrders(user.id));
        }

        private async void Korzina_Click(object sender, RoutedEventArgs e)
        {

            using (ApplicationContext db = new ApplicationContext())
            {
                cartList = await Task.Run(() => db.Carts.Where(b => b.userid == user.id).ToList());
            }

            MainFrame.Navigate(new Korzina(cartList, user.id));
        }

        private async void Cabinet_Click(object sender, RoutedEventArgs e)
        {
            int counterOrders = 0;

            using (ApplicationContext db = new ApplicationContext())
            {
                cartList = await Task.Run(() => db.Carts.Where(b => b.userid == user.id).ToList());
            }

            using (ApplicationContext db = new ApplicationContext())

            {
                var orderList = await Task.Run(() => db.Orders.Where(b => b.user_id == user.id).ToList());
                counterOrders = orderList.Count();
            }

            MainFrame.Navigate(new Cabinet(user.Login, user.Email, cartList.Count(), counterOrders));
        }

        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
        {

        }
    }
}
