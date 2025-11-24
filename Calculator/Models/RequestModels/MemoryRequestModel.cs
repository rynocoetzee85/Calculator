using Calculator.Repositories.Enums;
using System.Text.Json.Serialization;

namespace Calculator.App.Models.RequestModels
{
    public sealed class MemoryRequestModel
    {
        [JsonPropertyName("value")]
        public double Value { get; set; }

        [JsonPropertyName("buttonType")]
        public MemoryButtonType ButtonType { get; set; }
    }
}
