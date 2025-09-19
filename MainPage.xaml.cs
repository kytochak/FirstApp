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
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        private List<string> images = new List<string>
    {
        "/images/цветы1.jpg",
        "/images/цветы2.jpg",
        "/images/цветы3.jpg"
    };

        private int currentIndex = 0;

        public MainPage()
        {
            InitializeComponent();
            ImageSlider.ItemsSource = images;
            ImageSlider.ScrollIntoView(images[currentIndex]);
        }

        private void PreviousImageButton_Click(object sender, RoutedEventArgs e)
        {
            currentIndex = (currentIndex > 0) ? currentIndex - 1 : images.Count - 1;
            ImageSlider.ScrollIntoView(images[currentIndex]);
        }

        // Галерея изображений
        private void NextImageButton_Click(object sender, RoutedEventArgs e)
        {
            currentIndex = (currentIndex < images.Count - 1) ? currentIndex + 1 : 0;
            ImageSlider.ScrollIntoView(images[currentIndex]);
        }
    }
}

