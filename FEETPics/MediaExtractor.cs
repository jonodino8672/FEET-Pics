using System.IO;
using System.Windows.Media.Imaging;

namespace FEETPics
{
    internal static class MediaExtractor
    {
        public static void Extract(MediaItem item)
        {
            string path = item.FilePath;

            item.FileDateCreated = File.GetCreationTime(path);
            item.FileDateModified = File.GetLastWriteTime(path);

            using FileStream Stream = File.OpenRead(path);
            BitmapDecoder decoder = BitmapDecoder.Create(Stream, BitmapCreateOptions.None, BitmapCacheOption.None);
            BitmapFrame frame = decoder.Frames[0];

            item.FileWidth = frame.PixelWidth;
            item.FileHeight = frame.PixelHeight;
            BitmapMetadata? metadata = frame.Metadata as BitmapMetadata;

            if (metadata != null)
            {
                if (metadata.ContainsQuery("/app1/ifd/{ushort=274}"))
                {
                    item.FileRotation = Convert.ToInt32(
                        metadata.GetQuery("/app1/ifd/{ushort=274}"));

                }
                if (DateTime.TryParse(metadata.DateTaken, out DateTime date))
                {
                    item.FileDateTaken = date;
                }
            }
            item.FileDateEffective = item.FileDateTaken ?? item.FileDateCreated ?? item.FileDateModified ?? null;
            item.MetadataExtracted = true;
        }
    }
}
