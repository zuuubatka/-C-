using System.Windows;

namespace WpfApp
{
    public partial class SecondWindow : Window
    {
        public SecondWindow()
        {
            InitializeComponent();
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            var form = new ThirdWindow();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            var form = new FourthWindow();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            var form = new FifthWindow();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}