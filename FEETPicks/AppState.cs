using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Ink;
using System.Windows.Media.Imaging;

namespace FEETPicks
{
	public static class AppState
	{
		public static List<string> ImagePaths = new List<string>();
		public static int CurrentIndex = 0;
        public static BitmapImage? GetCurrentImage()
        {
            BitmapImage? Photo = null;
            if (CurrentIndex >= 0 && CurrentIndex < ImagePaths.Count)
            {
                Photo = new BitmapImage(new Uri(ImagePaths[CurrentIndex]));
                return (Photo);
            }
            else
            {
                MessageBox.Show("Error code 1. Please check that folder exists and is not empty");
                return null;
            }
        }
        public static void NextImage()
        {
            if (CurrentIndex >= 0 && (CurrentIndex + 1)  < ImagePaths.Count)
            {
                CurrentIndex++;
            }

        }

    }
}
