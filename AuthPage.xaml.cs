using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
using System.Windows.Threading;

namespace FirstApp
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        DispatcherTimer timer;

        public AuthPage()
        {
            InitializeComponent();
            authLog.Visibility = Visibility.Hidden;
            timer = new DispatcherTimer();
        }

        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                    builder.Append(b.ToString("x2")); // hex string
                return builder.ToString();
            }
        }
        public async void Button_Auth(object sender, RoutedEventArgs e)
        {
            User authUser = null;

            string login = loginTextBox.Text.Trim();
            string password = passTextBox.Password.Trim();
            string hashpass = HashPassword(password);

            using (ApplicationContext db = new ApplicationContext())
            {
                authUser = await Task.Run(() => (db.Users.Where(b => b.Login == login && b.Password == hashpass).FirstOrDefault()));



                if (authUser != null)
                {
                    GeneralWindow general = new GeneralWindow(authUser.id,authUser.Login ,authUser.Email);
                    general.Show();
                    db.Database.Connection.Close();

                    ((MainWindow)Application.Current.MainWindow).Close();

                }
                else
                {
                    timer.Interval = TimeSpan.FromSeconds(10);

                    timer.Tick += (s, args) => { authLog.Visibility = Visibility.Visible; timer.Stop(); };

                    timer.Start();
                }
            }

        }

        private void Button_Perehod_RegPage(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).MainFrame.Navigate(new RegPage());
        }
    }
}
