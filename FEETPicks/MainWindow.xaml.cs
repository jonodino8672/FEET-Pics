using System.Text;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Security.Cryptography.X509Certificates;

namespace FEETPicks
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        List<string> ImagePaths = new List<string>();
        int CurrentIndex = 0;

        private void ChickenButton_Click(object sender, RoutedEventArgs e)
        {

            Microsoft.Win32.OpenFolderDialog Dialog = new Microsoft.Win32.OpenFolderDialog();

            bool? Cancel = Dialog.ShowDialog();

            if (Cancel != true)
            {
                return;
            }
            DirectoryInfo Folder = new DirectoryInfo(Dialog.FolderName);
            if (Folder.Exists != true)
            {
                return;
            }
            FileInfo[] Files = Folder.GetFiles();
            CurrentIndex = 0;
            ImagePaths.Clear();
            if (Files.Length > 0)
            {

                string Message = "";
                string[] SupportedExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };
                foreach (FileInfo file in Files)
                {
                    if (SupportedExtensions.Contains(file.Extension))
                    {
                        ImagePaths.Add(file.FullName);
                        Message += "Name: ";
                        Message += file.Name;
                        Message += " Type:";
                        Message += file.Extension;
                        Message += "\n";
                    }
                }
                if (ImagePaths.Count > 0)
                {
                    MessageBox.Show(Message);
                    BitmapImage Photo = new BitmapImage(new Uri(ImagePaths[0]));
                    PhotoDisplay.Source = Photo;
                }
            }
            else
            {
                MessageBox.Show("Nothing was found. Make sure folder is not empty");
            }
        }
        private void Next_ButtonClick(object sender, RoutedEventArgs e)
        {
            if ((CurrentIndex + 1)  < ImagePaths.Count)
            {
                CurrentIndex++;
                BitmapImage Photo = new BitmapImage(new Uri(ImagePaths[CurrentIndex]));
                PhotoDisplay.Source = Photo;
            }
        }
        private void Back_ButtonClick(object sender, RoutedEventArgs e)
        {
            if (CurrentIndex > 0)
            {
                CurrentIndex--;
                BitmapImage Photo = new BitmapImage(new Uri(ImagePaths[CurrentIndex]));
                PhotoDisplay.Source = Photo;
            }
        }
    }
}