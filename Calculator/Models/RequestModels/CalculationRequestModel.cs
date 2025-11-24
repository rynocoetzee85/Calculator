using Calculator.Repositories.Enums;
using System.Text.Json.Serialization;

namespace Calculator.App.Models.RequestModels
{
    public sealed class CalculationRequestModel
    {
        [JsonPropertyName("leftOperand")]
        public double LeftOperand { get; set; }

        [JsonPropertyName("rightOperand")]
        public double RightOperand { get; set; }

        [JsonPropertyName("operation")]
        public OperatorButtonType Operation { get; set; }
    }
}