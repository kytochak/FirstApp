using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace FirstApp
{
    public partial class MyOrders : Page
    {
        List<Order> orders;
        int user_id;
        Order currentOrder; // Текущий выбранный заказ

        public MyOrders(int userId)
        {
            InitializeComponent();
            user_id = userId;
            LoadOrders();
           
        }

        private void LoadOrders()
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                orders = db.Orders
                    .Where(o => o.user_id == user_id)
                    .OrderByDescending(o => o.date)
                    .ToList();

                Console.WriteLine($"Loaded {orders.Count} orders:");
                foreach (var order in orders)
                {
                    Console.WriteLine($"Order {order.id}: {order.address}");
                }

                DataContext = orders;
            }
        }

        public void ShowOrderDetails_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var order = GetOrderFromVisualTree(button);

            if (order != null)
            {
                ShowOrderDetails(order.id);
            }
            else
            {
                MessageBox.Show("Не удалось определить заказ", "Ошибка");
            }
        }

        private Order GetOrderFromVisualTree(DependencyObject element)
        {
            while (element != null)
            {
                if (element is FrameworkElement frameworkElement &&
                    frameworkElement.DataContext is Order order)
                {
                    return order;
                }
                element = VisualTreeHelper.GetParent(element);
            }
            return null;
        }

        private void ShowOrderDetails(int orderId)
        {
            using (ApplicationContext db = new ApplicationContext())
            {
                var order = db.Orders.FirstOrDefault(o => o.id == orderId);

                if (order != null)
                {
                    string formattedInfo = FormatOrderInfo(order.info);

                    MessageBox.Show($"Информация о заказе №{order.id}\n\n" +
                                  $"Дата: {order.date}\n" +
                                  $"Адрес: {order.address}\n" +
                                  $"Телефон: {order.phoneNumber}\n\n" +
                                  $"Состав заказа:\n{formattedInfo}",
                                  "Детали заказа");
                }
                else
                {
                    MessageBox.Show("Заказ не найден в базе данных", "Ошибка");
                }
            }
        }

        private string FormatOrderInfo(string info)
        {
            if (string.IsNullOrEmpty(info))
                return "Информация о составе заказа отсутствует";

            string[] items = info.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join("\n", items.Select((item, index) => $"{index + 1}. {item}"));
        }

        public void CancelOrder_Click(object sender, RoutedEventArgs e)
        {
            // Получаем заказ через визуальное дерево
            var order = GetOrderFromVisualTree(sender as DependencyObject);

            if (order == null)
            {
                MessageBox.Show("Не удалось определить заказ для отмены", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Подтверждение от пользователя
            var confirmResult = MessageBox.Show(
                $"Вы действительно хотите отменить заказ №{order.id} от {order.date}?",
                "Подтверждение отмены заказа",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmResult != MessageBoxResult.Yes)
                return;

            // Удаление заказа из БД
            try
            {
                using (var db = new ApplicationContext())
                {
                    var orderToDelete = db.Orders.FirstOrDefault(o => o.id == order.id);
                    if (orderToDelete != null)
                    {
                        db.Orders.Remove(orderToDelete);
                        db.SaveChanges();

                        // Обновляем список заказов
                        LoadOrders();

                        MessageBox.Show("Заказ успешно отменён", "Успех",
                                      MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отмене заказа: {ex.Message}", "Ошибка",
                              MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

       
    }
}