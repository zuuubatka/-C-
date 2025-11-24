using System;
using System.Windows;
using System.Windows.Media.Animation;
using System.Windows.Media.Media3D;

namespace WpfApp1
{
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Window_Loaded(object sender, RoutedEventArgs e)
    {
        TranslateTransform3D verticalTransform = new TranslateTransform3D();
        VerticalPart.Transform = verticalTransform;
        DoubleAnimation verticalAnimation = new DoubleAnimation
        {
            From = -0.5,
            To = 0.5,
            Duration = new Duration(TimeSpan.FromSeconds(2)),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        verticalTransform.BeginAnimation(TranslateTransform3D.OffsetYProperty, verticalAnimation);
        TranslateTransform3D horizontalTransform = new TranslateTransform3D();
        HorizontalPart.Transform = horizontalTransform;
        DoubleAnimation horizontalAnimation = new DoubleAnimation
        {
            From = -0.5,
            To = 0.5,
            Duration = new Duration(TimeSpan.FromSeconds(2)),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        horizontalTransform.BeginAnimation(TranslateTransform3D.OffsetYProperty, horizontalAnimation);
        TranslateTransform3D textTransform = new TranslateTransform3D();
        TextModel.Transform = textTransform;
        DoubleAnimation textAnimation = new DoubleAnimation
        {
            From = -0.5,
            To = 0.5,
            Duration = new Duration(TimeSpan.FromSeconds(2)),
            AutoReverse = true,
            RepeatBehavior = RepeatBehavior.Forever
        };
        textTransform.BeginAnimation(TranslateTransform3D.OffsetYProperty, textAnimation);
    }
}
}