using System;
using System.Collections.Generic;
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
using System.Windows.Threading;

namespace FEETPicks.Pages
{
    public partial class Setup : Page
    {
        public Setup()
        {
            InitializeComponent();
            if (AppState.ImagePaths.Count > 0) 
                DisplayCurrentImage();
        }
        public void NarwhalButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow? Main = Window.GetWindow(this) as MainWindow;
            Main?.GoToSlideshow();
        }
        public void DisplayCurrentImage()
        {
            PhotoDisplay.Source = AppState.GetCurrentImage();
        }
        public void ChickenButton_Click(object sender, RoutedEventArgs e)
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
            AppState.CurrentIndex = 0;
            AppState.ImagePaths.Clear();
            if (Files.Length > 0)
            {

                string Message = "";
                string[] SupportedExtensions = { ".png", ".jpg", ".jpeg", ".bmp" };
                foreach (FileInfo file in Files)
                {
                    if (SupportedExtensions.Contains(file.Extension))
                    {
                        AppState.ImagePaths.Add(file.FullName);
                        Message += "Name: ";
                        Message += file.Name;
                        Message += " Type:";
                        Message += file.Extension;
                        Message += "\n";
                    }
                }
                if (AppState.ImagePaths.Count > 0)
                {
                    MessageBox.Show(Message);
                    DisplayCurrentImage();
                }
            }
            else
            {
                MessageBox.Show("Error code 1. Please check that folder exists and is not empty");
            }
        }
        public void Next_ButtonClick(object sender, RoutedEventArgs e)
        {
            if ((AppState.CurrentIndex + 1) < AppState.ImagePaths.Count)
            {
                AppState.CurrentIndex++;
                DisplayCurrentImage();
            }
        }
        public void Back_ButtonClick(object sender, RoutedEventArgs e)
        {
            if (AppState.CurrentIndex > 0)
            {
                AppState.CurrentIndex--;
                DisplayCurrentImage();
            }
        }
    }
}
