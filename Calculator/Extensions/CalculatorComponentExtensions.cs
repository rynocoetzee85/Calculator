using Calculator.App.Models.ViewModels;
using Calculator.Repositories.Models;

namespace Calculator.App.Extensions
{
    public static class CalculatorComponentExtensions
    {
        public static CalculatorViewModel? ToViewModel(this CalculatorComponentModel? model)
        {
            if (model == null)
                return default;

            return new CalculatorViewModel
            {
                FunctionButtons = model.FunctionButtons,
                MemoryButtons = model.MemoryButtons,
                NumericButtons = model.NumericButtons,
                OperatorButtons = model.OperatorButtons
            };
        }
    }
}
