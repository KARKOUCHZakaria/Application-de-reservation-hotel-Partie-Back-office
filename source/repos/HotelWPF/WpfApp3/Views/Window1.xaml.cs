using System;
using System.Windows;
using System.Windows.Controls;

namespace HotelApi
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();

            // Set the default page to HomeView.xaml when the window is initialized
            MainContentFrame.Source = new Uri("HomeView.xaml", UriKind.Relative);
        }

        private void NavigateButton_Click(object sender, RoutedEventArgs e)
        {
            Button clickedButton = sender as Button;

            // Get the page path from the Tag property
            string pagePath = clickedButton?.Tag.ToString();

            if (!string.IsNullOrEmpty(pagePath))
            {
                // Navigate to the specified page
                MainContentFrame.Source = new Uri(pagePath, UriKind.Relative);
            }
        }
    }
}
