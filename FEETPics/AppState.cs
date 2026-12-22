using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FEETPics
{
    public static class AppState
    {
        private static readonly SemaphoreSlim McDonalds = new SemaphoreSlim(2, 2);
        static HashSet<int> Waitlist = new HashSet<int>();
        public static int MaxImageWidth = 1920;
        public static int MaxImageHeight = 1080;
        private static Dictionary<int, BitmapSource> ImageRAM = new();
        private static CancellationTokenSource? MetadataCancellation = null;
        public static int CollectionVersion = 0;
        private static Task? MetadataTask = null;
        public static int MetadataLoadedCount = 0;
        public static List<MediaItem> MediaItems = new List<MediaItem>();
        public static int CurrentIndex = 0;
        private static BitmapSource? LoadImage(int Index)
        {
            if (Index >= 0 && Index < MediaItems.Count)
            {
                MediaItem Metadata = MediaItems[Index];
                if (!Metadata.MetadataExtracted)
                {
                    MediaExtractor.Extract(Metadata);
                    UpdateMetadataLoadedCount();
                }
                return VeryGoodMethodNameHashtagBestMethodEver(Metadata.FilePath, Metadata.FileWidth, Metadata.FileHeight, Metadata.FileRotation, MaxImageWidth, MaxImageHeight);
            }
            else
            {
                MessageBox.Show("Error code 3. The current image index is invalid.");
                return null;
            }
        }
        public static void NextImage(bool Loop)
        {
            if (CurrentIndex >= 0 && (CurrentIndex + 1) < MediaItems.Count)
            {
                CurrentIndex++;
                CheckMetadataBuffer();
            }
            else if (Loop && MediaItems.Count > 0)
            {
                CurrentIndex = 0;
            }

        }
        public static void PreviousImage(bool Loop)
        {
            if (CurrentIndex > 0)
            {
                CurrentIndex--;
            }
            else if (Loop && CurrentIndex == 0 && MediaItems.Count > 0)
            {
                CurrentIndex = (MediaItems.Count - 1);
            }
        }
        public static void LoadMetadata(int StartIndex, int Count)
        {
            for (int i = 0; i < Count && (StartIndex + i) < MediaItems.Count; i++)
            {
                MediaItem item = MediaItems[StartIndex + i];
                if (!item.MetadataExtracted)
                {
                    MediaExtractor.Extract(item);
                }
            }
            UpdateMetadataLoadedCount();
        }
        public static void CheckMetadataBuffer()
        {
            if ((MetadataLoadedCount - CurrentIndex - 1) <= 25 && MetadataLoadedCount < MediaItems.Count)
            {
                if (MetadataTask == null || MetadataTask.IsCompleted == true)
                {
                    StartMetadataLoading(MetadataLoadedCount, 25);
                }
            }
        }
        private static async Task LoadMetadataAsync(int StartIndex, int Count, CancellationToken Token)
        {
            int OriginalVersion = CollectionVersion;
            List<(int Index, MediaItem Item)> Batch = new();
            for (int i = 0; i < Count && (StartIndex + i) < MediaItems.Count; i++)
            {
                MediaItem Item = MediaItems[StartIndex + i];
                if (!Item.MetadataExtracted)
                {
                    MediaItem Copy = new MediaItem();
                    Copy.FilePath = Item.FilePath;
                    Copy.FileName = Item.FileName;
                    Batch.Add((StartIndex + i, Copy));
                }
            }
            try
            {
                await Task.Run(() =>
                {
                    foreach (var item in Batch)
                    {
                        if (Token.IsCancellationRequested)
                        {
                            return;
                        }

                        MediaExtractor.Extract(item.Item);
                    }
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Metadata extraction failed: {ex}");
                return;
            }

            if (OriginalVersion != CollectionVersion || Token.IsCancellationRequested)
                return;
            foreach (var item in Batch)
            {
                MediaItems[item.Index] = item.Item;
            }
            UpdateMetadataLoadedCount();
        }
        private static void UpdateMetadataLoadedCount()
        {
            while (MetadataLoadedCount < MediaItems.Count && MediaItems[MetadataLoadedCount].MetadataExtracted != false)
            {
                MetadataLoadedCount++;
            }
        }
        public static void CancelMetadataLoading()
        {
            MetadataCancellation?.Cancel();
        }
        public static void StartMetadataLoading(int StartIndex, int Count)
        {
            MetadataCancellation?.Dispose();
            MetadataCancellation = new CancellationTokenSource();

            MetadataTask = LoadMetadataAsync(StartIndex, Count, MetadataCancellation.Token);
        }
        public static async Task LoadInitialMetadataAsync()
        {
            int ChaosCubed = CollectionVersion;
            while (MetadataTask != null && !MetadataTask.IsCompleted)
            {
                await MetadataTask;
                if (CollectionVersion != ChaosCubed)
                    return;
            }
            StartMetadataLoading(0, 50);
        }
        public static BitmapSource? GetCurrentImage()
        {
            UnrealEngine();
            _ = PreviousImageLoaderThingy86722026Edition(CurrentIndex - 1);
            _ = PreviousImageLoaderThingy86722026Edition(CurrentIndex + 1);
            if (ImageRAM.ContainsKey(CurrentIndex))
            {
                return ImageRAM[CurrentIndex];
            }
            BitmapSource? ReturnImageThingyWhateverYouCallItTM = LoadImage(CurrentIndex);
            if (ReturnImageThingyWhateverYouCallItTM != null)
            {
                ImageRAM.Add(CurrentIndex, ReturnImageThingyWhateverYouCallItTM);
                return ReturnImageThingyWhateverYouCallItTM;
            }
            return null;
        }
        public static void ClearImageRAM()
        {
            ImageRAM.Clear();
            Waitlist.Clear();
        }
        private static void UnrealEngine()
        {
            foreach (var item in ImageRAM)
            {
                if (item.Key != CurrentIndex && item.Key != CurrentIndex - 1 && item.Key != CurrentIndex + 1)
                {
                    ImageRAM.Remove(item.Key);
                }
            }
        }
        private static async Task PreviousImageLoaderThingy86722026Edition(int Index)
        {
            if (Index >= 0 && Index < MediaItems.Count && !ImageRAM.ContainsKey(Index) && !Waitlist.Contains(Index))
            {
                if (!McDonalds.Wait(0))
                {
                    return;
                }
                Waitlist.Add(Index);
                int LatestUpdate = CollectionVersion;
                try
                {
                    MediaItem Item = MediaItems[Index];
                    if (!Item.MetadataExtracted)
                    {
                        MediaExtractor.Extract(Item);
                        UpdateMetadataLoadedCount();
                    }
                    string Path = Item.FilePath;
                    int Width = Item.FileWidth;
                    int Height = Item.FileHeight;
                    int Rotation = Item.FileRotation;
                    int MaximumWidth = MaxImageWidth;
                    int MaximumHeight = MaxImageHeight;
                    BitmapSource? Value = await Task.Run(() =>
                    {
                        BitmapSource? ReturnValue = VeryGoodMethodNameHashtagBestMethodEver(Path, Width, Height, Rotation, MaximumWidth, MaximumHeight);
                        return ReturnValue;
                    });
                    if (LatestUpdate != CollectionVersion)
                    {
                        return;
                    }
                    if (Value != null && !ImageRAM.ContainsKey(Index) && Math.Abs(Index - CurrentIndex) < 2)
                    {
                        ImageRAM.Add(Index, Value);
                    }
                }
                catch(Exception ex)
                {
                    
                    System.Diagnostics.Debug.WriteLine($"Image preloading failed: {ex}");
                }
                finally
                {
                    McDonalds.Release();
                    if (LatestUpdate == CollectionVersion)
                        Waitlist.Remove(Index);
                }
            }
        }
        private static BitmapSource VeryGoodMethodNameHashtagBestMethodEver(string Path, int Width, int Height, int Rotation, int MaxWidth, int MaxHeight)
        {
            BitmapSource? Photo = null;
            Transform? Orientation = null;

            bool Swapped = Rotation is 5 or 6 or 7 or 8;

            double WidthRatio = (double)MaxWidth / (Swapped ? Height : Width);

            double HeightRatio = (double)MaxHeight / (Swapped ? Width : Height);

            double Scale = Math.Min(1.0, Math.Min(WidthRatio, HeightRatio));

            BitmapImage Image = new BitmapImage();

            Image.BeginInit();
            Image.UriSource = new Uri(Path);
            Image.CacheOption = BitmapCacheOption.OnLoad;

            if (Scale < 1.0)
            {
                Image.DecodePixelWidth = Math.Max(1, (int)(Width * Scale));
            }

            Image.EndInit();

            Photo = Image;
            switch (Rotation)
            {
                case 6:
                    Orientation = new RotateTransform(90);
                    break;
                case 3:
                    Orientation = new RotateTransform(180);
                    break;
                case 2:
                    Orientation = new ScaleTransform(-1, 1);
                    break;
                case 4:
                    Orientation = new ScaleTransform(1, -1);
                    break;
                case 5:
                case 7:
                    {
                        TransformGroup Group = new TransformGroup();

                        Group.Children.Add(new ScaleTransform(-1, 1));
                        Group.Children.Add(new RotateTransform(Rotation == 5 ? 270 : 90));

                        Orientation = Group;
                        break;
                    }
                case 8:
                    Orientation = new RotateTransform(270);
                    break;
            }
            if (Orientation != null)
            {
                Photo = new TransformedBitmap(Photo, Orientation);
            }
            Photo.Freeze();
            return Photo;
        }
    }
}
