using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FirstApp
{
    /// <summary>
    /// Логика взаимодействия для Men.xaml
    /// </summary>
    public partial class Men : Page
    {
        int user_id;
        ApplicationContext db;

        public Men(int id)
        {
            InitializeComponent();
            user_id = id;
            db = new ApplicationContext();
        }

        private async void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is string productName)
                {
                    var cart = new Cart(user_id, productName);
                    db.Carts.Add(cart);

                    await db.SaveChangesAsync();

                    MessageBox.Show($"{productName} добавлен в корзину!", "Корзина");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении в корзину: {ex.Message}", "Ошибка");
            }
        }
    }
}
