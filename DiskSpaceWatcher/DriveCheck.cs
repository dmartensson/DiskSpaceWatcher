namespace DiskSpaceWatcher
{
    public record DriveCheck
    {
        public required string DriveName { get; init; }
        public long FreeSpace { get; init; }
        public long TotalSpace { get; init; }
    }
}