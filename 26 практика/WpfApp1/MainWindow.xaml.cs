using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace WpfApp
{
    public partial class MainWindow : Window
    {
        private string filePath = "listItems.txt";

        public MainWindow()
        {
            InitializeComponent();
            LoadListItems();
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
            if (button2.Content.ToString() == "Удалить")
            {
                var selectedItems = listBox1.SelectedItems.Cast<string>().ToList();
                foreach (var item in selectedItems)
                {
                    listBox1.Items.Remove(item);
                }
            }
            else if (button2.Content.ToString() == "Отменить")
            {
                textBox1.Clear();
                button2.Content = "Удалить";
            }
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

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            File.WriteAllLines(filePath, listBox1.Items.Cast<string>());
            base.OnClosing(e);
        }

       
    }
}