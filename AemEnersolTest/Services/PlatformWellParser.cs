using AemEnersolTest.Interfaces;
using AemEnersolTest.Models.Dtos;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AemEnersolTest.Services
{
    public class PlatformWellParser : IPlatformWellParser
    {
        private const string WellsPropertyName = "well";

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString,
            UnmappedMemberHandling = JsonUnmappedMemberHandling.Skip
        };

        private readonly ILogger<PlatformWellParser> _logger;

        public PlatformWellParser(ILogger<PlatformWellParser> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public List<DTOPlatform> Parse(string json)
        {
            List<DTOPlatform> result = new List<DTOPlatform>();

            using JsonDocument document = JsonDocument.Parse(json);

            if (document.RootElement.ValueKind != JsonValueKind.Array)
            {
                throw new JsonException($"Expected a JSON array of platforms but got {document.RootElement.ValueKind}.");
            }

            int index = 0;
            foreach (JsonElement platformElement in document.RootElement.EnumerateArray())
            {
                DTOPlatform? platform = TryDeserialize<DTOPlatform>(platformElement, $"platform[{index}]");

                if (platform != null)
                {
                    platform.Wells = ParseWells(platformElement, index);
                    result.Add(platform);
                }

                index++;
            }

            return result;
        }

        private List<DTOWell> ParseWells(JsonElement platformElement, int platformIndex)
        {
            List<DTOWell> result = new List<DTOWell>();

            if (!TryGetPropertyIgnoreCase(platformElement, WellsPropertyName, out JsonElement wellsElement) || wellsElement.ValueKind != JsonValueKind.Array)
            {
                return result;
            }

            int index = 0;
            foreach (JsonElement wellElement in wellsElement.EnumerateArray())
            {
                DTOWell? well = TryDeserialize<DTOWell>(wellElement, $"platform[{platformIndex}].well[{index}]");

                if (well != null)
                {
                    result.Add(well);
                }

                index++;
            }

            return result;
        }

        private T? TryDeserialize<T>(JsonElement element, string path) where T : class
        {
            if (element.ValueKind != JsonValueKind.Object)
            {
                _logger.LogWarning("Skipping {Path}: expected a JSON object but got {Kind}.", path, element.ValueKind);
                return null;
            }

            try
            {
                return element.Deserialize<T>(JsonOptions);
            }
            catch (JsonException ex)
            {
                _logger.LogWarning("Skipping {Path}: it could not be read ({Message}).", path, ex.Message);
                return null;
            }
        }

        private static bool TryGetPropertyIgnoreCase(JsonElement element, string name, out JsonElement value)
        {
            foreach (JsonProperty property in element.EnumerateObject())
            {
                if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    value = property.Value;
                    return true;
                }
            }

            value = default;
            return false;
        }
    }
}
