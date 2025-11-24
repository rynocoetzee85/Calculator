using System.Text.Json.Serialization;

namespace Calculator.App.Models.ResponseModels
{
    public sealed class MemoryResponseModel
    {
        [JsonPropertyName("value")]
        public double Value { get; set; }

        public MemoryResponseModel()
        {
         
        }

        public MemoryResponseModel(double? value)
        {
            Value = value ?? 0;
        }
    }
}
