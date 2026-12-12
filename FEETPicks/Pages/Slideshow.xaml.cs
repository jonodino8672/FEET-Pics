using System;
using System.Collections.Generic;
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
using System.Windows.Threading;

namespace FEETPicks.Pages
{
    public partial class Slideshow : Page
    {
        public Slideshow()
        {
            InitializeComponent();
            DisplayCurrentImage();
            SlideshowTimer.Interval = TimeSpan.FromSeconds(5);
            SlideshowTimer.Tick += NextImage;
            SlideshowTimer.Start();
        }
        DispatcherTimer SlideshowTimer = new DispatcherTimer();
        private void DisplayCurrentImage()
        {
            PhotoDisplay.Source = AppState.GetCurrentImage();
        }
        private void NarwhalRepelent(object sender, RoutedEventArgs e)
        {
            MainWindow? Main = Window.GetWindow(this) as MainWindow;
            Main?.GoToSetup();
            SlideshowTimer.Stop();
        }
        private void NextImage(object? sender, EventArgs e)
        {
            if (AppState.CurrentIndex == (AppState.ImagePaths.Count - 1))
            {
                AppState.CurrentIndex = 0;
            }
            else
            {
                AppState.NextImage();
            }
            DisplayCurrentImage();
        }
    }
}
