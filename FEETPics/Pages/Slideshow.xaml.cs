using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace FEETPics.Pages
{
    public partial class Slideshow : Page
    {
        public Slideshow()
        {
            InitializeComponent();
            Unloaded += Slideshow_Unloaded;
            DisplayCurrentImage();
            SlideshowTimer.Interval = TimeSpan.FromSeconds(5);
            SlideshowTimer.Tick += NextImage;
            SlideshowTimer.Start();
        }

        private void Slideshow_Unloaded(object sender, RoutedEventArgs e)
        {
            SlideshowTimer.Stop();
        }

        DispatcherTimer SlideshowTimer = new DispatcherTimer();
        private void DisplayCurrentImage()
        {
            PhotoDisplay.Source = AppState.GetCurrentImage();
        }
        private void NarwhalRepelent(object sender, RoutedEventArgs e)
        {
            SlideshowTimer.Stop();
            MainWindow? Main = Window.GetWindow(this) as MainWindow;
            Main?.GoToSetup();
        }
        private void NextImage(object? sender, EventArgs e)
        {
            AppState.NextImage(true);
            DisplayCurrentImage();
        }
    }
}
