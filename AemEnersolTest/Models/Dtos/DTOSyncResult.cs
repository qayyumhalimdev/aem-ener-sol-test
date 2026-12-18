using System.Text.Json.Serialization;

namespace AemEnersolTest.Models.Dtos
{
    [JsonConverter(typeof(JsonStringEnumConverter<PlatformWellSource>))]
    public enum PlatformWellSource
    {
        Actual,
        Dummy
    }

    public class DTOSyncResult
    {
        public PlatformWellSource Source { get; set; }
        public DTOSyncCount Platforms { get; set; } = new DTOSyncCount();
        public DTOSyncCount Wells { get; set; } = new DTOSyncCount();
    }

    public class DTOSyncCount
    {
        public int Inserted { get; set; }
        public int Updated { get; set; }
        public int Unchanged { get; set; }
        public int Skipped { get; set; }
    }
}
