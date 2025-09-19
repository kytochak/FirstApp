using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Text;


namespace FirstApp
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        ApplicationContext db;
        DispatcherTimer timer;

        public RegPage()
        {
            InitializeComponent();

            db = new ApplicationContext();
            timer = new DispatcherTimer();
            regLog.Visibility = Visibility.Hidden;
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
        public async void Button_Registration(object sender, RoutedEventArgs e)
        {
            string emailPattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            string login = loginTextBox.Text.Trim();
            string password = passTextBox.Password.Trim();
            string password2 = pass2TextBox.Password.Trim();
            string email = emailTextBox.Text.Trim();

            bool isValid = true;

            if (login.Length > 12 || login.Length < 6)
            {
                loginTextBox.ToolTip = "Введённый логин не соответсвует требованиям";
                loginTextBox.Foreground = Brushes.Red;

                isValid = false;
            }
            else
            {
                loginTextBox.ToolTip = "";
                loginTextBox.Foreground = Brushes.Black;
            }

            if (password.Length > 15 || password.Length < 8)
            {
                passTextBox.ToolTip = "Введёный пароль не соответсвует требованиям";
                passTextBox.Foreground = Brushes.Red;

                isValid = false;
            }
            else
            {
                passTextBox.ToolTip = "";
                passTextBox.Foreground = Brushes.Black;
            }

            if (password2 != password || string.IsNullOrEmpty(password2))
            {
                pass2TextBox.ToolTip = "Пароль введён неверно";
                pass2TextBox.Foreground = Brushes.Red;

                isValid = false;
            }
            else
            {
                pass2TextBox.ToolTip = "";
                pass2TextBox.Foreground = Brushes.Black;
            }

            if (!Regex.IsMatch(email, emailPattern))
            {
                emailTextBox.ToolTip = "Email введён некорректно";
                emailTextBox.Foreground = Brushes.Red;

                isValid = false;
            }
            else
            {
                emailTextBox.ToolTip = "";
                emailTextBox.Foreground = Brushes.Black;
            }
            
            

            if (isValid)
            {
                regLog.Visibility = Visibility.Visible;

                string hashedPass = HashPassword(password);

                var user = new User(login, hashedPass, email);

                await Task.Run(() => { db.Users.Add(user); db.SaveChanges(); });

                timer.Interval = TimeSpan.FromSeconds(10);

                timer.Tick += (s, args) => { regLog.Visibility = Visibility.Hidden; timer.Stop(); };

                timer.Start();
            }


        }

        private void Button_Perehod_AuthPage(object sender, RoutedEventArgs e)
        {
            ((MainWindow)Application.Current.MainWindow).MainFrame.Navigate(new AuthPage());
        }
    }
}
