using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace FirstApp
{
    public partial class Korzina : Page
    {
        List<Cart> carts;
        int user_id;


        public Korzina(List<Cart> cart, int userId)
        {
            InitializeComponent();
            carts = cart;
            user_id = userId;
            DataContext = carts;
        }

        public void RemoveFromCart_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            int productId = (int)button.Tag;

            using (ApplicationContext db = new ApplicationContext())
            {
                var cartItem = db.Carts.Where(b => b.id == productId).FirstOrDefault();
                if (cartItem != null)
                {
                    db.Carts.Remove(cartItem);
                    db.SaveChanges();
                }

                carts = db.Carts.Where(b => b.userid == user_id).ToList();
                DataContext = carts; 
            }
        }

        public async void OrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (carts == null || !carts.Any())
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string date = DeliveryDatePicker.SelectedDate.ToString().Trim();
            string address = AddressTextBox.Text.Trim();
            string phoneNumber = PhoneNumberTB.Text.Trim();
            string info = string.Join("\n", carts.Select(carts => carts.Name));

            if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(phoneNumber) || DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            using (ApplicationContext db = new ApplicationContext())
            {
                try
                {

                    var order = new Order(date, address, phoneNumber, user_id, info);

                    await Task.Run(() => { db.Orders.Add(order); db.Carts.RemoveRange(db.Carts.Where(c => c.userid == user_id)); db.SaveChanges(); });

                    MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    carts = new List<Cart>();
                    DataContext = carts;
                }
                catch (Exception ex) 
                {
                    MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}
