using System.Text.Json.Serialization;

namespace RahilCore.Application.Common.DTOs
{
    public class InspectionItemOptionDto
    {
        [JsonPropertyName("label")]
        public string Label { get; set; } = null!;

        [JsonPropertyName("value")]
        public string Value { get; set; } = null!;

        [JsonPropertyName("sortNo")]
        public int SortNo { get; set; }
    }
}
