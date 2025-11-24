using System.Text.Json.Serialization;

namespace Calculator.App.Models.ResponseModels
{
    public sealed class CalculationResponseModel
    {
        [JsonPropertyName("calculationResult")]
        public double CalculationResult { get; set; }

        public CalculationResponseModel(double calculationResult)
        {
            CalculationResult = calculationResult;
        }
    }
}
