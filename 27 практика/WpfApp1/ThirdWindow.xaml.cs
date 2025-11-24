using System.Windows;

namespace WpfApp
{
    public partial class ThirdWindow : Window
    {
        public ThirdWindow()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var form = new SecondWindow();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            var form = new MainWindow();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}