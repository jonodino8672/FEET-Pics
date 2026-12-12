using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Channels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace FEETPicks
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
            
            if (FullScreenStatus == false)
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
            if (FullScreenStatus == true)
            {
                FullScreenToggle();
            }
        }
        public void GoToSlideshow()
        {
            if (AppState.ImagePaths.Count == 0)
            {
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