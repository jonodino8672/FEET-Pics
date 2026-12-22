namespace FEETPics
{
    public class MediaItem
    {
        public bool MetadataExtracted { get; set; } = false;
        public int FileWidth { get; set; }
        public int FileHeight { get; set; }
        public string FilePath { get; set; } = "";
        public string FileName { get; set; } = "";
        public int FileRotation { get; set; } = 1;
        public DateTime? FileDateCreated { get; set; }
        public DateTime? FileDateTaken { get; set; }
        public DateTime? FileDateModified { get; set; }
        public DateTime? FileDateEffective { get; set; }
    }
}
