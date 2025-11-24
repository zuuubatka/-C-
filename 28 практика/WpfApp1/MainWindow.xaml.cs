using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Media;

namespace InkCanvasExample
{
    public partial class MainWindow : Window
    {
        private Color currentColor = Colors.Black; 

        public MainWindow()
        {
            InitializeComponent();
            SetDrawingAttributes(currentColor);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            StrokeCollection strokes = inkCanvas.Strokes;
            using (FileStream fs = new FileStream("drawing.isf", FileMode.Create))
            {
                strokes.Save(fs);
            }
        }

        private void LoadButton_Click(object sender, RoutedEventArgs e)
        {
            if (File.Exists("drawing.isf"))
            {
                StrokeCollection strokes;
                using (FileStream fs = new FileStream("drawing.isf", FileMode.Open))
                {
                    strokes = new StrokeCollection(fs);
                }

                inkCanvas.Strokes.Clear();
                inkCanvas.Strokes.Add(strokes);
            }
            else
            {
                MessageBox.Show("Файл не найден.");
            }
        }
        private void SetDrawingAttributes(Color color)
        {
            DrawingAttributes drawingAttributes = new DrawingAttributes
            {
                Color = color,
                Width = 2, 
                Height = 2 
            };
            inkCanvas.DefaultDrawingAttributes = drawingAttributes;
        }
        private void ColorPicker_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (colorPicker.SelectedItem is ComboBoxItem selectedItem && selectedItem.Tag is string colorName)
            {
                currentColor = (Color)ColorConverter.ConvertFromString(colorName);
                SetDrawingAttributes(currentColor);
            }
        }
    }
}