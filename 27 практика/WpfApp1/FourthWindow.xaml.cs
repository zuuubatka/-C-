using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfApp
{
    public partial class FourthWindow : Window
    {
        string filePath = "listItems.txt";

        public FourthWindow()
        {
            InitializeComponent();
            LoadListItems();
        }

        private void LoadListItems()
        {
            if (File.Exists(filePath))
            {
                var items = File.ReadAllLines(filePath);
                foreach (var item in items)
                {
                    listBox1.Items.Add(item);
                }
            }
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                listBox1.Items.Add(textBox1.Text);
                textBox1.Clear();
            }
        }

        private void Button2_Click(object sender, RoutedEventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный элемент?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    listBox1.Items.Remove(listBox1.SelectedItem);
                    File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
                }
            }
            else
            {
                MessageBox.Show("Пожалуйста, выберите элемент для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void Button3_Click(object sender, RoutedEventArgs e)
        {
            if (button3.Content.ToString() == "Изменить")
            {
                if (listBox1.SelectedItem != null)
                {
                    int index = listBox1.SelectedIndex;
                    textBox1.Text = listBox1.Items[index].ToString();
                    button3.Content = "Сохранить";
                    button2.Content = "Отменить";
                    button3.Tag = index;
                }
            }
            else if (button3.Content.ToString() == "Сохранить" && button3.Tag is int savedIndex)
            {
                if (savedIndex >= 0 && savedIndex < listBox1.Items.Count)
                {
                    listBox1.Items[savedIndex] = textBox1.Text;
                    File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
                    textBox1.Clear();
                    button3.Content = "Изменить";
                }
            }
        }
    }
}