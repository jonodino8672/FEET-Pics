using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace FEETPics.Pages
{
    public partial class Setup : Page
    {
        public Setup()
        {
            InitializeComponent();
            if (AppState.MediaItems.Count > 0)
                DisplayCurrentImage();
        }
        public void NarwhalButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow? Main = Window.GetWindow(this) as MainWindow;
            Main?.GoToSlideshow();
        }
        public void DisplayCurrentImage()
        {
            if (AppState.MediaItems.Count > 0)
            {
                PhotoDisplay.Source = AppState.GetCurrentImage();
            }
        }
        public async void ChickenButton_Click(object sender, RoutedEventArgs e)
        {
            Microsoft.Win32.OpenFolderDialog Dialog = new Microsoft.Win32.OpenFolderDialog();

            bool? Cancel = Dialog.ShowDialog();

            if (Cancel != true)
            {
                return;
            }

            DirectoryInfo Folder = new DirectoryInfo(Dialog.FolderName);

            if (!Folder.Exists)
            {
                MessageBox.Show("Error code 6. The selected folder does not exist or is unavailable.");
                return;
            }

            FileInfo[] Files = Folder.GetFiles();
            AppState.CurrentIndex = 0;
            AppState.MetadataLoadedCount = 0;
            AppState.CancelMetadataLoading();
            AppState.MediaItems.Clear();
            AppState.ClearImageRAM();
            AppState.CollectionVersion++;
            PhotoDisplay.Source = null;

            if (Files.Length == 0)
            {
                MessageBox.Show("Error code 1. The selected folder is empty");
                return;
            }
            string[] SupportedExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };

            foreach (FileInfo file in Files)
            {
                if (SupportedExtensions.Contains(file.Extension.ToLowerInvariant()))
                {
                    MediaItem item = new MediaItem();
                    item.FilePath = file.FullName;
                    item.FileName = file.Name;
                    AppState.MediaItems.Add(item);
                }
            }

            if (AppState.MediaItems.Count > 0)
            {
                DisplayCurrentImage();
                await AppState.LoadInitialMetadataAsync();
            }
            else
            {
                MessageBox.Show("Error code 1. The selected folder contains no supported media.");
            }
        }
        public void Next_ButtonClick(object sender, RoutedEventArgs e)
        {
            AppState.NextImage(false);
            DisplayCurrentImage();
        }
        public void Back_ButtonClick(object sender, RoutedEventArgs e)
        {
            AppState.PreviousImage(false);
            DisplayCurrentImage();
        }
    }
}
