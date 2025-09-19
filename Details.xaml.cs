//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows;
//using System.Windows.Controls;
//using System.Windows.Data;
//using System.Windows.Documents;
//using System.Windows.Input;
//using System.Windows.Media;
//using System.Windows.Media.Imaging;
//using System.Windows.Navigation;
//using System.Windows.Shapes;

//namespace FirstApp
//{
//    public partial class Details : Page
//    {
//        private string _bouquetName;
//        private string _bouquetImage;
//        private string _bouquetPrice;

//        public Details(string name, string imagePath, string price)
//        {
//            InitializeComponent();
//            _bouquetName = name;
//            _bouquetImage = imagePath;
//            _bouquetPrice = price;

//            BouquetName.Text = _bouquetName;
//            BouquetImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(imagePath, UriKind.Relative));
//            BouquetPrice.Text = price;
//        }

//        private void BackButton_Click(object sender, RoutedEventArgs e)
//        {
//            NavigationService.GoBack();
//        }

//        private async void AddToCart_Click(object sender, RoutedEventArgs e)
//        {
//            try
//            {
//                if (sender is Button button && button.Tag is string productName)
//                {
//                    var cart = new Cart(user_id, productName);

//                    db.Carts.Add(cart);
//                    await db.SaveChangesAsync();

//                    MessageBox.Show($"{productName} добавлен в корзину!", "Корзина");
//                }
//            }
//            catch (Exception ex)
//            {
//                MessageBox.Show($"Ошибка при добавлении в корзину: {ex.Message}", "Ошибка");
//            }
//        }
//    }
//}