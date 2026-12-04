using System;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        int count = 1;

        private void main_btn_Click(object sender, RoutedEventArgs e)
        {
            int den, mesic;
            if (!int.TryParse(den_txtbox.Text, out den) || !int.TryParse(mesic_txtbox.Text, out mesic))
            {
                main_text.Text = "Spatny vstup";
                return;
            }

            if (mesic == 12 && den >= 1 && den <= 24)
            {
                main_text.Text = "Je advent!";
            }
            else
            {
                main_text.Text = "Advent neni";
            }
        }

        private void main_txtbox_TextChanged(object sender, TextChangedEventArgs e)
        {
            main_text.Text = main_txtbox.Text;
        }

        private void main_checkbox_Checked(object sender, RoutedEventArgs e)
        {
            if (main_checkbox.IsChecked == true)
            {
                pokracovat_btn.IsEnabled = true;

                main_img.Width = 237;
                main_img.Height = 342;
            }
            else if (main_checkbox.IsChecked == false)
            {
                pokracovat_btn.IsEnabled = false;

                main_img.Width = 0;
                main_img.Height = 0;
            }

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}