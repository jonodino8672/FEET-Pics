using System.Windows;

namespace FEETPics
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            SceneHost.Navigate(new Pages.Setup());
        }
        bool FullScreenStatus = false;
        WindowState PreviousWindowState;
        public void FullScreenToggle()
        {
            
            if (!FullScreenStatus)
            {
                PreviousWindowState = WindowState;
                FullScreenStatus = true;
                WindowState = WindowState.Normal;
                WindowStyle = WindowStyle.None;
                ResizeMode = ResizeMode.NoResize;
                Topmost = true;
                WindowState = WindowState.Maximized;
            }
            else
            {
                WindowState = WindowState.Normal;
                FullScreenStatus = false;
                Topmost =false;
                WindowStyle = WindowStyle.SingleBorderWindow;
                ResizeMode = ResizeMode.CanResize;
                WindowState = PreviousWindowState;
            }
        }
        public void GoToSetup()
        {
            SceneHost.Navigate(new Pages.Setup());
            if (FullScreenStatus)
            {
                FullScreenToggle();
            }
        }
        public void GoToSlideshow()
        {
            if (AppState.MediaItems.Count < 1)
            {
                MessageBox.Show("Error code 2. No media has been loaded.");
                return;
            }
            if (!FullScreenStatus)
            {
                FullScreenToggle();
            }
            SceneHost.Navigate(new Pages.Slideshow());
        }
    }
}