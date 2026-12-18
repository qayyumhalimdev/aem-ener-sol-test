using System.Text.Json.Serialization;

namespace AemEnersolTest.Models.Dtos
{
    public class DTOPlatform
    {
        public int? Id { get; set; }
        public string? UniqueName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        [JsonIgnore]
        public List<DTOWell> Wells { get; set; } = new List<DTOWell>();
    }

    public class DTOWell
    {
        public int? Id { get; set; }
        public int? PlatformId { get; set; }
        public string? UniqueName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class DTOPlatformList
    {
        public int Id { get; set; }
        public string? UniqueName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<DTOWellList> Wells { get; set; } = new List<DTOWellList>();
    }

    public class DTOWellList
    {
        public int Id { get; set; }
        public int PlatformId { get; set; }
        public string? UniqueName { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
